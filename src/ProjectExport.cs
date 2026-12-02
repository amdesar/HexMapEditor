using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HexMapEditor
{
    internal sealed class ExportDestination
    {
        internal readonly string Path;
        readonly ProjectFileVersion expected;

        internal ExportDestination(string path,bool overwrite)
        {
            Path=System.IO.Path.GetFullPath(path);
            if(overwrite)expected=ProjectFileVersion.Read(Path);
        }

        internal void Write(Action<string> produce)
        {
            string directory=System.IO.Path.GetDirectoryName(Path);
            string staged=System.IO.Path.Combine(directory,".hexmap-export-"+Guid.NewGuid().ToString("N")+".tmp");
            try
            {
                using(var reservation=new FileStream(staged,FileMode.CreateNew,FileAccess.Write,FileShare.None)){ }
                produce(staged);
                using(var file=new FileStream(staged,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
                {
                    if(file.Length==0)throw new IOException("Nie utworzono treści eksportu.");
                    file.Flush(true);
                }
                if(expected==null)File.Move(staged,Path);
                else
                {
                    if(!expected.Matches(Path))throw new IOException("Plik docelowy zmienił się podczas eksportu.");
                    File.Replace(staged,Path,null);
                }
            }
            finally
            {
                if(File.Exists(staged))
                    try{File.Delete(staged);}catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
    }

    internal static class ProjectExport
    {
        internal sealed class ArchiveResult
        {
            internal int Originals,Factory,Rendered,Missing;
            internal readonly List<string> Warnings=new List<string>();
            internal string Summary
            {
                get{return String.Format("Oryginały: {0} · fabryczne: {1} · gotowe: {2} · brak: {3}\r\nSzczegóły: Grafiki.txt",Originals,Factory,Rendered,Missing);}
            }
        }

        internal static ArchiveResult Archive(string path,MapData map,string mapName,byte[] serializedMap,string library)
        {
            string ignored;
            var icons=ReadLocal(()=>IconLibrary.Load(System.IO.Path.Combine(library,"Icons"),out ignored,false))
                .ToLookup(item=>item.Asset.Id,item=>item.Asset);
            var objects=ReadLocal(()=>ObjectLibrary.Load(System.IO.Path.Combine(library,"Objects"),out ignored,false))
                .ToLookup(item=>item.Asset.Id,item=>item.Asset);
            var factoryIcons=StarterSets.Icons().ToDictionary(item=>item.Id,item=>item.Asset.Id);
            var factoryObjects=StarterSets.Objects().ToDictionary(item=>item.Id,item=>item.Asset.Id);
            Func<MapGraphic,bool> factory=item=>{
                string assetId;
                return item.Square!=null&&item.LibraryEntryId!=null&&
                    (item.Category==ImportCategory.Icons?factoryIcons:factoryObjects).TryGetValue(item.LibraryEntryId,out assetId)&&
                    assetId==item.Square.Id;
            };
            var result=new ArchiveResult();
            var details=new List<string>();
            var written=new HashSet<string>();
            var occupied=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using(var file=new FileStream(path,FileMode.Truncate))
            using(var zip=new ZipArchive(file,ZipArchiveMode.Create))
            {
                if(serializedMap!=null)WriteEntry(zip,mapName,serializedMap,CompressionLevel.Optimal);
                foreach(var category in FolderImport.Categories)zip.CreateEntry("Library/"+category+"/");
                foreach(var item in OpenMapGraphics.Applied(map,true).GroupBy(entry=>entry.Category+"\n"+entry.Key)
                    .Select(group=>group.FirstOrDefault(factory)??group.First()))
                {
                    bool builtIn=factory(item);
                    var source=item.Terrain!=null?item.Terrain.Source:item.Background!=null?item.Background.Source:item.Square.LibrarySource;
                    if(item.Square!=null&&source==null&&!builtIn)
                        source=LocalOriginal(item.Category==ImportCategory.Icons?icons[item.Square.Id]:objects[item.Square.Id]);
                    string description=FolderImportDialog.CategoryName(item.Category)+" — "+item.Name;
                    byte[] data=null;
                    bool rendered=false;
                    try
                    {
                        if(builtIn)data=Convert.FromBase64String(item.Square.Png);
                        else if(source!=null)
                        {
                            data=Convert.FromBase64String(source.Data);
                            if(GraphicSources.Id(data)!=source.Id)throw new InvalidDataException("Treść źródła się zmieniła.");
                        }
                    }
                    catch(FormatException error){data=null;result.Warnings.Add(description+": "+error.Message);}
                    catch(InvalidDataException error){data=null;result.Warnings.Add(description+": "+error.Message);}
                    if(data==null&&item.Square!=null)
                    {
                        data=Convert.FromBase64String(item.Square.Png);rendered=true;
                        result.Warnings.Add(description+": dołączono gotowy obraz PNG. Pełne źródło nie jest dostępne.");
                    }
                    if(data==null){result.Missing++;result.Warnings.Add(description+": brak źródła.");continue;}
                    string id=GraphicSources.Id(data);
                    if(!written.Add(item.Category+"\n"+id))continue;
                    string stem=PresetFiles.Shorten(PresetFiles.Stem(item.Name),100)+(builtIn?"-fabryczna":rendered?"-gotowy":"-original");
                    string extension=LibraryImageStore.Extension(data),prefix="Library/"+item.Category+"/";
                    string filename=prefix+stem+extension;
                    for(int suffix=2;!occupied.Add(filename);suffix++)filename=prefix+stem+"-"+suffix+extension;
                    WriteEntry(zip,filename,data,CompressionLevel.NoCompression);
                    if(builtIn){result.Factory++;details.Add(description+": Grafika fabryczna (PNG).");}
                    else if(rendered)result.Rendered++;
                    else result.Originals++;
                }
                string text="Paczka grafik zastosowanych w dokumencie. Folder Library zawiera obrazy do ręcznego importu.\r\n"+
                    "Mapę można otworzyć niezależnie od zawartości folderu. Kadry i efekty są zapisane w mapie.\r\n"+
                    "Liczba dołączonych grafik: "+written.Count+"\r\n\r\n"+String.Join("\r\n",details.Concat(result.Warnings).Distinct());
                WriteEntry(zip,"Grafiki.txt",Encoding.UTF8.GetBytes(text),CompressionLevel.Optimal);
            }
            return result;
        }

        static IEnumerable<T> ReadLocal<T>(Func<IEnumerable<T>> load)
        {
            try{return load();}catch(IOException){return Enumerable.Empty<T>();}
            catch(UnauthorizedAccessException){return Enumerable.Empty<T>();}
        }
        static GraphicSource LocalOriginal(IEnumerable<IconAsset> match)
        {
            // The rendered SHA identifies the used image. Ambiguous source files stay unclaimed.
            var sources=match.Select(item=>item.LibrarySource).Where(source=>source!=null)
                .GroupBy(source=>source.Id).Select(group=>group.First()).Take(2).ToArray();
            return sources.Length==1?sources[0]:null;
        }
        internal static void WriteEntry(ZipArchive zip,string name,byte[] bytes,CompressionLevel level)
        {
            using(var entry=zip.CreateEntry(name,level).Open())entry.Write(bytes,0,bytes.Length);
        }
    }

    internal sealed class ExportResultDialog : DarkForm
    {
        internal ExportResultDialog(string kind,string path,string summary)
        {
            Text="Eksport zakończony";ClientSize=new Size(448,summary==null?191:231);
            Font=new Font("Segoe UI",9);FormBorderStyle=FormBorderStyle.FixedDialog;
            StartPosition=FormStartPosition.CenterParent;MaximizeBox=MinimizeBox=false;
            var body=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(14),ColumnCount=1,RowCount=summary==null?5:6};
            Controls.Add(body);
            body.RowStyles.Add(new RowStyle(SizeType.Absolute,26));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute,31));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute,28));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute,26));
            body.Controls.Add(new Label{Text="Poprawnie wyeksportowano: "+kind,Dock=DockStyle.Fill,UseMnemonic=false},0,0);
            var file=new Label{Text=Path.GetFileName(path),Dock=DockStyle.Fill,AutoEllipsis=true,UseMnemonic=false,AccessibleDescription=path};
            var nameFont=new Font(Font.FontFamily,12,FontStyle.Bold);
            file.Font=nameFont;Disposed+=(s,e)=>nameFont.Dispose();
            var tip=new ToolTip();tip.SetToolTip(file,file.Text);Disposed+=(s,e)=>tip.Dispose();
            body.Controls.Add(file,0,1);
            var location=new DarkTextBox{Text=path,ReadOnly=true,Dock=DockStyle.Fill,AccessibleName="Pełna ścieżka zapisanego pliku"};
            body.Controls.Add(location,0,2);
            body.Controls.Add(new Label{Text="Rozmiar pliku: "+FileSizeText(new FileInfo(path).Length),Dock=DockStyle.Fill},0,3);
            if(summary!=null)
            {
                body.RowStyles.Add(new RowStyle(SizeType.Absolute,40));
                body.Controls.Add(new Label{Text=summary,Dock=DockStyle.Fill},0,4);
            }
            var actions=new FlowLayoutPanel{Anchor=AnchorStyles.None,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,WrapContents=false};
            body.Controls.Add(actions,0,body.RowCount-1);
            var open=new EditorButton{Text="Otwórz plik",Width=118,Height=32};
            ChoiceStyle.Apply(open,true);
            var folder=new EditorButton{Text="Otwórz folder",Width=118,Height=32,
                BackColor=Color.FromArgb(86,57,32),ForeColor=Color.FromArgb(255,215,164)};
            folder.FlatAppearance.BorderColor=Color.FromArgb(208,135,65);
            folder.FlatAppearance.MouseOverBackColor=Color.FromArgb(114,72,37);
            folder.FlatAppearance.MouseDownBackColor=Color.FromArgb(135,80,40);
            var close=new EditorButton{Text="Zamknij",Width=118,Height=32,Destructive=true,DialogResult=DialogResult.Cancel};
            actions.Controls.AddRange(new Control[]{open,folder,close});
            CancelButton=close;
            Shown+=(s,e)=>close.Focus();
            open.Click+=(s,e)=>Open(path);
            folder.Click+=(s,e)=>Open(Path.GetDirectoryName(path));
        }

        internal static string FileSizeText(long bytes)
        {
            string[] units={"B","KB","MB","GB"};
            int unit=0;
            decimal amount=bytes;
            while(unit<units.Length-1 && (amount>=1024 || Decimal.Round(amount,1,MidpointRounding.AwayFromZero)>=1024))
            {
                amount/=1024;
                unit++;
            }
            return amount.ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("pl-PL"))+" "+units[unit];
        }

        void Open(string path)
        {
            try{using(var started=Process.Start(new ProcessStartInfo(path){UseShellExecute=true,Verb="open"})){}}
            catch(Exception error){MessageBox.Show(this,error.Message,"Nie można otworzyć",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
    }

    public sealed partial class MainWindow
    {
        ToolStripMenuItem exportMenu;
        void AddExportMenu(ToolStripMenuItem file)
        {
            exportMenu=new ToolStripMenuItem("Eksportuj");
            file.DropDownItems.Add(exportMenu);
            exportMenu.DropDownItems.Add(new ToolStripMenuItem("Mapa (.hexmap)…",null,(s,e)=>ExportProject(false,true)));
            exportMenu.DropDownItems.Add(new ToolStripMenuItem("Mapa i użyte grafiki (.zip)…",null,(s,e)=>ExportProject(true,true)));
            exportMenu.DropDownItems.Add(new ToolStripMenuItem("Użyte grafiki (.zip)…",null,(s,e)=>ExportProject(true,false)));
            Sep(exportMenu);
            exportMenu.DropDownItems.Add(new ToolStripMenuItem("Obraz mapy…",null,(s,e)=>ExportMapImage()));
            exportMenu.DropDownItems.Add(new ToolStripMenuItem("Informacje o heksach…",null,(s,e)=>ExportHexInformation()));
        }

        bool CanExport()
        {
            return HasDocuments&&!BlockInkCommit()&&gestureButton==MouseButtons.None;
        }

        ExportDestination ChooseExport(string title,string extension,string folder,string description)
        {
            Directory.CreateDirectory(folder);
            using(var dialog=new SaveFileDialog { Title=title,Filter=description+" (*."+extension+")|*."+extension,
                DefaultExt=extension,AddExtension=true,OverwritePrompt=false,RestoreDirectory=true,
                InitialDirectory=Directory.Exists(folder)?folder:null,FileName=PresetFiles.Stem(map.Name)+"."+extension })
            {
                if(RunModal(()=>dialog.ShowDialog(this))!=DialogResult.OK)return null;
                string path=dialog.FileName;
                if(!String.Equals(System.IO.Path.GetExtension(path),"."+extension,StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Wybierz nazwę pliku z rozszerzeniem ."+extension+".");
                if(FindDocument(path)!=null)throw new IOException("Ten plik jest otwarty w edytorze. Wybierz inną ścieżkę.");
                var existing=File.Exists(path);
                if(existing&&ShowEditorMessage("Zastąpić istniejący plik?\n"+path,"Eksport",MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return null;
                return new ExportDestination(path,existing);
            }
        }
        void ExportSucceeded(string kind,string path,string summary=null)
        {
            statusLabel.Text="Zakończono eksport: "+path;
            using(var dialog=new ExportResultDialog(kind,path,summary))RunModal(()=>dialog.ShowDialog(this));
        }

        void RunExport(Action export)
        {
            if(!CanExport())return;
            try { export(); }
            catch(Exception error) { ShowEditorMessage(error.Message,"Eksport nie powiódł się",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }
        void ExportProject(bool archive,bool includeMap)
        {
            RunExport(()=>{
                var destination=ChooseExport("Eksport projektu",archive?"zip":"hexmap",
                    Path.Combine(LibraryPaths.Root,"Exports",includeMap?"Maps":"Images"),archive?"Archiwum ZIP":"Mapa HexMapEditor");
                if(destination==null)return;
                var doc=activeDocument;
                byte[] serialized=includeMap?PrepareProjectBytes(doc.Map,PresetsForSave(doc)):null;
                ProjectExport.ArchiveResult result=null;
                destination.Write(temp=>{
                    if(archive)result=ProjectExport.Archive(temp,doc.Map,ProjectFileName(doc.Map.Name),serialized,LibraryPaths.Root);
                    else File.WriteAllBytes(temp,serialized);
                });
                ExportSucceeded(!archive?"Mapa (.hexmap)":includeMap?"Mapa i użyte grafiki (ZIP)":"Użyte grafiki (ZIP)",
                    destination.Path,result==null?null:result.Summary);
            });
        }
    }
}
