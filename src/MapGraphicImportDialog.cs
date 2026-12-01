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
        readonly CheckedListBox sources=new CheckedListBox{Dock=DockStyle.Fill,CheckOnClick=true,HorizontalScrollbar=true,IntegralHeight=false,BorderStyle=BorderStyle.None,AccessibleName="Otwarte mapy"};
        readonly TabControl categories=new GraphicImportTabs{Dock=DockStyle.Fill};
        readonly SwitchBox hideOwned=new SwitchBox{Dock=DockStyle.Bottom,Height=27,Text="Ukryj już posiadane",Checked=true};
        readonly Dictionary<ImportCategory,ListView> views=new Dictionary<ImportCategory,ListView>();
        Dictionary<MapGraphic,MapGraphicImport.Availability> availability=new Dictionary<MapGraphic,MapGraphicImport.Availability>();
        readonly HashSet<MapGraphic> checkedItems=new HashSet<MapGraphic>();
        readonly EditorButton import=new EditorButton{Text="Importuj",Width=108,Height=30};
        readonly EditorButton close=new EditorButton{Text="Anuluj",Width=108,Height=30,DialogResult=DialogResult.Cancel};
        readonly Label status=new Label{Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
        readonly List<Bitmap> thumbnails=new List<Bitmap>();
        ImageList images;
        bool rebuilding,busy,checking;
        internal bool Saved {get;private set;}

        internal MapGraphicImportDialog(IList<OpenMapGraphics> maps,int active,string root)
        {
            this.maps=maps;importer=new MapGraphicImport(root);
            Text="Importuj grafiki z otwartych map";StartPosition=FormStartPosition.CenterParent;
            ClientSize=new Size(850,580);MinimumSize=new Size(600,415);
            var header=new Panel{Dock=DockStyle.Top,Height=125,Padding=new Padding(8,0,8,6)};
            var tabsHost=new Panel{Dock=DockStyle.Fill,Padding=new Padding(8,0,8,0)};
            header.Controls.Add(sources);header.Controls.Add(new Label{Dock=DockStyle.Top,Height=30,Text="Wybierz otwarte mapy",TextAlign=ContentAlignment.MiddleLeft});
            header.Controls.Add(hideOwned);
            for(int index=0;index<maps.Count;index++)sources.Items.Add(maps[index].Name,index==active);
            foreach(var category in new[]{ImportCategory.Terrains,ImportCategory.Icons,ImportCategory.Objects,ImportCategory.Backgrounds})
            {
                var page=new TabPage(FolderImportDialog.CategoryName(category)){Tag=category};categories.TabPages.Add(page);
                var view=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,HideSelection=false,CheckBoxes=true,ShowItemToolTips=true,
                    BorderStyle=BorderStyle.None,OwnerDraw=true,BackColor=Color.FromArgb(29,33,42),ForeColor=Color.WhiteSmoke};
                view.Columns.Add("Nazwa",215);view.Columns.Add("Postać źródła",113);view.Columns.Add("W bibliotece",135);view.Columns.Add("Pochodzenie",320);
                view.Resize+=(s,e)=>SizeColumns(view);
                view.DrawItem+=(s,e)=>{ };
                view.DrawColumnHeader+=(s,e)=>PaintCell(e.Graphics,e.Bounds,e.Header.Text,Color.FromArgb(49,54,67),ForeColor,6);
                view.DrawSubItem+=(s,e)=>PaintRow(view,e);
                view.GotFocus+=(s,e)=>view.Invalidate();
                view.LostFocus+=(s,e)=>view.Invalidate();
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
            tabsHost.Controls.Add(categories);Controls.Add(tabsHost);Controls.Add(header);Controls.Add(footer);CancelButton=close;
            sources.ItemCheck+=(s,e)=>BeginInvoke(new Action(()=>{if(!IsDisposed)RefreshRows();}));
            categories.SelectedIndexChanged+=(s,e)=>RefreshRows();
            hideOwned.CheckedChanged+=(s,e)=>RefreshRows();
            import.Click+=(s,e)=>RunImport();
            Shown+=async (s,e)=>{
                checking=true;RefreshRows();
                var graphics=maps.SelectMany(map=>map.Entries).ToArray();
                try { availability=await Task.Run(()=>importer.Check(graphics)); }
                finally { checking=false;if(!IsDisposed)RefreshRows(); }
            };
            Disposed+=(s,e)=>ClearRows();
            UpdateStatus();
        }

        void SizeColumns(ListView view)
        {
            int width=view.ClientSize.Width;
            if(width<540)return;
            view.Columns[0].Width=Math.Max(174,width*27/100);
            view.Columns[1].Width=113;
            view.Columns[2].Width=135;
            view.Columns[3].Width=Math.Max(90,width-view.Columns[0].Width-248);
        }

        void PaintCell(Graphics graphics,Rectangle area,string label,Color background,Color text,int padding)
        {
            using(var brush=new SolidBrush(background))graphics.FillRectangle(brush,area);
            area.X+=padding;area.Width-=padding;
            if(area.Width<=0)return;
            TextRenderer.DrawText(graphics,label,Font,area,text,TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|
                TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
        }
        void PaintRow(ListView view,DrawListViewSubItemEventArgs e)
        {
            var bounds=e.Bounds;
            if(e.ColumnIndex==0)bounds.Width=view.Columns[0].Width;
            Color background=e.Item.Selected?ChoiceStyle.ActiveBack:view.BackColor;
            PaintCell(e.Graphics,bounds,e.SubItem.Text,background,ForeColor,e.ColumnIndex==0?91:6);
            if(e.ColumnIndex==0)
            {
                var box=new Rectangle(bounds.Left+4,bounds.Top+(bounds.Height-13)/2,13,13);
                using(var brush=new SolidBrush(e.Item.Checked?ChoiceStyle.ActiveBack:background))e.Graphics.FillRectangle(brush,box);
                using(var pen=new Pen(e.Item.Checked?ChoiceStyle.ActiveBorder:Color.Silver))e.Graphics.DrawRectangle(pen,box);
                if(e.Item.Checked)using(var mark=new Pen(Color.WhiteSmoke,1.5f))
                    e.Graphics.DrawLines(mark,new[]{new Point(box.X+3,box.Y+7),new Point(box.X+6,box.Y+10),new Point(box.X+11,box.Y+3)});
                if(images!=null&&e.Item.ImageIndex>=0)
                    images.Draw(e.Graphics,bounds.Left+22,bounds.Top+Math.Max(0,(bounds.Height-images.ImageSize.Height)/2),e.Item.ImageIndex);
            }
            if(e.Item.Focused&&view.Focused)using(var pen=new Pen(ChoiceStyle.ActiveBorder))
            {
                e.Graphics.DrawLine(pen,bounds.Left,bounds.Top,bounds.Right,bounds.Top);
                e.Graphics.DrawLine(pen,bounds.Left,bounds.Bottom-1,bounds.Right,bounds.Bottom-1);
            }
        }

        MapGraphicImport.Availability Owned(MapGraphic item)
        {
            MapGraphicImport.Availability value;
            return availability.TryGetValue(item,out value)?value:MapGraphicImport.Availability.Unknown;
        }
        bool VisibleEntry(MapGraphic item){return !hideOwned.Checked||Owned(item)!=MapGraphicImport.Availability.Present;}
        IEnumerable<MapGraphic> SelectedVisible()
        {
            return sources.CheckedIndices.Cast<int>().SelectMany(index=>maps[index].Entries)
                .Where(item=>checkedItems.Contains(item)&&VisibleEntry(item));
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
                checkedItems.IntersectWith(activeMaps.SelectMany(index=>maps[index].Entries).Where(VisibleEntry));
                ClearRows();
                images=new ImageList{ImageSize=new Size(64,46),ColorDepth=ColorDepth.Depth32Bit};view.SmallImageList=images;
                foreach(int index in activeMaps.OrderBy(value=>value))foreach(var item in maps[index].Entries.Where(e=>e.Category==category&&VisibleEntry(e)))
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
                    var state=Owned(item);
                    string owned=state==MapGraphicImport.Availability.Present?"Tak":state==MapGraphicImport.Availability.Missing?"Nie":"Nie można sprawdzić";
                    var row=new ListViewItem(new[]{item.Name,item.SourceDescription,owned,origin},image){Tag=item,ToolTipText=item.Name+" — "+origin};
                    view.Items.Add(row);row.Checked=checkedItems.Contains(item);
                }
            }
            finally{view.EndUpdate();rebuilding=false;UpdateStatus();}
        }
        void UpdateStatus()
        {
            var active=categories.SelectedTab==null?null:views[(ImportCategory)categories.SelectedTab.Tag];
            status.Text=checking?"Sprawdzanie aktywnej Library…":
                (active==null||active.Items.Count==0?"Brak grafik w tej kategorii.   ":"")+"Zaznaczono łącznie: "+checkedItems.Count;
            import.Enabled=!busy&&!checking&&checkedItems.Count>0;
        }
        async void RunImport()
        {
            if(busy||checking||checkedItems.Count==0)return;
            var selected=SelectedVisible().ToArray();if(selected.Length==0)return;
            busy=true;
            sources.Enabled=categories.Enabled=import.Enabled=close.Enabled=hideOwned.Enabled=false;status.Text="Trwa zapis w Library…";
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

    internal sealed class GraphicImportTabs : TabControl
    {
        internal GraphicImportTabs()
        {
            SizeMode=TabSizeMode.Fixed;
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);
        }
        protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);FitLabels();}
        protected override void OnFontChanged(EventArgs e){base.OnFontChanged(e);FitLabels();}
        void FitLabels()
        {
            if(!IsHandleCreated||TabCount==0)return;
            int width=TabPages.Cast<TabPage>().Max(page=>TextRenderer.MeasureText(page.Text,Font).Width);
            ItemSize=new Size(width+18,Font.Height+12);
        }
        protected override void OnSelectedIndexChanged(EventArgs e){base.OnSelectedIndexChanged(e);Invalidate();}
        protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
        protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;
            Color shell=Color.FromArgb(34,38,48);
            g.Clear(shell);
            var page=Rectangle.Inflate(DisplayRectangle,1,1);
            using(var border=new Pen(ChoiceStyle.NeutralBorder))
            {
                if(page.Width>0&&page.Height>0)g.DrawRectangle(border,page);
                for(int index=0;index<TabCount;index++)
                {
                    var bounds=GetTabRect(index);
                    bool active=index==SelectedIndex;
                    using(var fill=new SolidBrush(active?ChoiceStyle.ActiveBack:Color.FromArgb(43,48,60)))g.FillRectangle(fill,bounds);
                    g.DrawRectangle(border,bounds);
                    TextRenderer.DrawText(g,TabPages[index].Text,Font,bounds,Enabled?Color.WhiteSmoke:EditorTheme.DisabledText,
                        TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix);
                    if(active&&Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(bounds,-3,-3));
                }
            }
        }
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
