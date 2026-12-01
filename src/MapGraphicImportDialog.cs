using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HexMapEditor
{
    internal sealed class MapGraphicImportDialog : DarkForm
    {
        readonly IList<OpenMapGraphics> maps;
        readonly MapGraphicImport importer;
        readonly CheckedListBox sources=new CheckedListBox{Dock=DockStyle.Fill,CheckOnClick=true,HorizontalScrollbar=true,IntegralHeight=false,AccessibleName="Otwarte mapy"};
        readonly TabControl categories=new TabControl{Dock=DockStyle.Fill};
        readonly Dictionary<ImportCategory,ListView> views=new Dictionary<ImportCategory,ListView>();
        readonly HashSet<MapGraphic> checkedItems=new HashSet<MapGraphic>();
        readonly EditorButton import=new EditorButton{Text="Importuj",Width=108,Height=30};
        readonly EditorButton close=new EditorButton{Text="Anuluj",Width=108,Height=30,DialogResult=DialogResult.Cancel};
        readonly Label status=new Label{Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
        readonly List<Bitmap> thumbnails=new List<Bitmap>();
        ImageList images;
        bool rebuilding,busy;
        internal bool Saved {get;private set;}

        internal MapGraphicImportDialog(IList<OpenMapGraphics> maps,int active,string root)
        {
            this.maps=maps;importer=new MapGraphicImport(root);
            Text="Importuj grafiki z otwartych map";StartPosition=FormStartPosition.CenterParent;
            ClientSize=new Size(850,580);MinimumSize=new Size(600,415);
            var header=new Panel{Dock=DockStyle.Top,Height=125,Padding=new Padding(8,0,8,6)};
            header.Controls.Add(sources);header.Controls.Add(new Label{Dock=DockStyle.Top,Height=30,Text="Wybierz otwarte mapy",TextAlign=ContentAlignment.MiddleLeft});
            for(int index=0;index<maps.Count;index++)sources.Items.Add(maps[index].Name,index==active);
            foreach(var category in new[]{ImportCategory.Terrains,ImportCategory.Icons,ImportCategory.Objects,ImportCategory.Backgrounds})
            {
                var page=new TabPage(FolderImportDialog.CategoryName(category)){Tag=category};categories.TabPages.Add(page);
                var view=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,HideSelection=false,CheckBoxes=true,ShowItemToolTips=true,
                    BackColor=Color.FromArgb(29,33,42),ForeColor=Color.WhiteSmoke};
                view.Columns.Add("Nazwa",265);view.Columns.Add("Postać źródła",135);view.Columns.Add("Pochodzenie",360);
                view.ItemCheck+=(s,e)=>{
                    if(rebuilding)return;
                    var item=(MapGraphic)view.Items[e.Index].Tag;
                    if(e.NewValue==CheckState.Checked)checkedItems.Add(item);else checkedItems.Remove(item);
                    UpdateStatus();
                };
                page.Controls.Add(view);views.Add(category,view);
            }
            var footer=new Panel{Dock=DockStyle.Bottom,Height=47,Padding=new Padding(8)};
            var buttons=new FlowLayoutPanel{Dock=DockStyle.Right,Width=235,FlowDirection=FlowDirection.RightToLeft,WrapContents=false};
            buttons.Controls.Add(close);buttons.Controls.Add(import);footer.Controls.Add(status);footer.Controls.Add(buttons);
            Controls.Add(categories);Controls.Add(header);Controls.Add(footer);CancelButton=close;
            sources.ItemCheck+=(s,e)=>BeginInvoke(new Action(()=>{if(!IsDisposed)RefreshRows();}));
            categories.SelectedIndexChanged+=(s,e)=>RefreshRows();
            import.Click+=(s,e)=>RunImport();
            Shown+=(s,e)=>RefreshRows();
            Disposed+=(s,e)=>ClearRows();
            UpdateStatus();
        }

        void ClearRows()
        {
            foreach(var view in views.Values)if(!view.IsDisposed){view.SmallImageList=null;view.Items.Clear();}
            if(images!=null){images.Dispose();images=null;}
            foreach(var thumbnail in thumbnails)thumbnail.Dispose();thumbnails.Clear();
        }
        void RefreshRows()
        {
            if(busy||categories.SelectedTab==null)return;
            rebuilding=true;
            var category=(ImportCategory)categories.SelectedTab.Tag;
            var view=views[category];view.BeginUpdate();
            try
            {
                var activeMaps=new HashSet<int>(sources.CheckedIndices.Cast<int>());
                checkedItems.IntersectWith(activeMaps.SelectMany(index=>maps[index].Entries));
                ClearRows();
                images=new ImageList{ImageSize=new Size(64,46),ColorDepth=ColorDepth.Depth32Bit};view.SmallImageList=images;
                foreach(int index in activeMaps.OrderBy(value=>value))foreach(var item in maps[index].Entries.Where(e=>e.Category==category))
                {
                    int image=-1;
                    try
                    {
                        using(var full=item.Thumbnail(maps[index].Flat))
                        {
                            var thumb=new Bitmap(64,46);
                            using(var g=Graphics.FromImage(thumb))
                            {
                                float scale=Math.Min(64f/full.Width,46f/full.Height),width=full.Width*scale,height=full.Height*scale;
                                g.DrawImage(full,(64-width)/2,(46-height)/2,width,height);
                            }
                            thumbnails.Add(thumb);image=images.Images.Count;images.Images.Add(thumb);
                        }
                    }
                    catch(Exception){/* The row remains selectable so validation can report the entry's error. */}
                    string origin=String.Join(", ",item.Origins)+" — "+item.MapName;
                    var row=new ListViewItem(new[]{item.Name,item.SourceDescription,origin},image){Tag=item,ToolTipText=item.Name+" — "+origin};
                    view.Items.Add(row);row.Checked=checkedItems.Contains(item);
                }
            }
            finally{view.EndUpdate();rebuilding=false;UpdateStatus();}
        }
        void UpdateStatus()
        {
            var active=categories.SelectedTab==null?null:views[(ImportCategory)categories.SelectedTab.Tag];
            status.Text=(active==null||active.Items.Count==0?"Brak grafik w tej kategorii.   ":"")+"Zaznaczono łącznie: "+checkedItems.Count;
            import.Enabled=!busy&&checkedItems.Count>0;
        }
        async void RunImport()
        {
            if(busy||checkedItems.Count==0)return;
            var selected=checkedItems.ToArray();busy=true;
            sources.Enabled=categories.Enabled=import.Enabled=close.Enabled=false;status.Text="Trwa zapis w Library…";
            try
            {
                var results=await Task.Run(()=>importer.Save(selected));
                Saved=results.Any(line=>line.StartsWith("Dodano — ",StringComparison.Ordinal));
                using(var dialog=new LibraryTextReport("Wynik importu grafik",String.Join(Environment.NewLine,results)))dialog.ShowDialog(this);
            }
            catch(Exception error){MessageBox.Show(this,error.Message,"Błąd importu",MessageBoxButtons.OK,MessageBoxIcon.Error);}
            finally{busy=false;DialogResult=DialogResult.OK;}
        }
        protected override void OnFormClosing(FormClosingEventArgs e){if(busy)e.Cancel=true;base.OnFormClosing(e);}
    }

    internal sealed class LibraryTextReport : DarkForm
    {
        internal LibraryTextReport(string title,string text)
        {
            Text=title;StartPosition=FormStartPosition.CenterParent;ClientSize=new Size(830,545);MinimumSize=new Size(480,320);
            var body=new DarkTextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Both,WordWrap=false,Text=text};
            var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=42,FlowDirection=FlowDirection.RightToLeft};
            var close=new EditorButton{Text="Zamknij",Width=108,Height=30,DialogResult=DialogResult.Cancel};
            bar.Controls.Add(close);Controls.Add(body);Controls.Add(bar);CancelButton=close;
        }
    }

    public sealed partial class MainWindow
    {
        void ImportOpenMapGraphics()
        {
            if(!HasDocuments||BlockInkCommit())return;
            var maps=documents.Select((doc,index)=>new OpenMapGraphics((index+1)+". "+ProjectTitle(doc.Path,doc.Map.Name)+
                (doc.Path==null?" (niezapisana)":" — "+doc.Path),doc.Map)).ToList();
            using(var dialog=new MapGraphicImportDialog(maps,documents.IndexOf(activeDocument),LibraryPaths.Root))
            {
                RunModal(()=>dialog.ShowDialog(this));
                if(dialog.Saved)RefreshGraphicLibraries();
            }
        }
    }
}
