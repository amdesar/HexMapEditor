using System;
using System.Collections.Generic;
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
        internal static List<string> Archive(string path,MapData map,string mapName,byte[] serializedMap,string library)
        {
            string ignored;
            var icons=ReadLocal(()=>IconLibrary.Load(System.IO.Path.Combine(library,"Icons"),out ignored,false))
                .ToLookup(item=>item.Asset.Id,item=>item.Asset);
            var objects=ReadLocal(()=>ObjectLibrary.Load(System.IO.Path.Combine(library,"Objects"),out ignored,false))
                .ToLookup(item=>item.Asset.Id,item=>item.Asset);
            var warnings=new List<string>();
            var written=new HashSet<string>();
            var occupied=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using(var file=new FileStream(path,FileMode.Truncate))
            using(var zip=new ZipArchive(file,ZipArchiveMode.Create))
            {
                if(serializedMap!=null)WriteEntry(zip,mapName,serializedMap,CompressionLevel.Optimal);
                foreach(var category in FolderImport.Categories)zip.CreateEntry("Library/"+category+"/");
                foreach(var item in OpenMapGraphics.Applied(map,true).GroupBy(entry=>entry.Category+"\n"+entry.Key).Select(group=>group.First()))
                {
                    var source=item.Terrain!=null?item.Terrain.Source:item.Background!=null?item.Background.Source:item.Square.LibrarySource;
                    if(item.Square!=null&&source==null)
                        source=LocalOriginal(item.Category==ImportCategory.Icons?icons[item.Square.Id]:objects[item.Square.Id]);
                    string description=FolderImportDialog.CategoryName(item.Category)+" — "+item.Name;
                    byte[] data=null;
                    bool rendered=false;
                    try
                    {
                        if(source!=null)
                        {
                            data=Convert.FromBase64String(source.Data);
                            if(GraphicSources.Id(data)!=source.Id)throw new InvalidDataException("Treść źródła się zmieniła.");
                        }
                    }
                    catch(Exception error) { data=null;warnings.Add(description+": "+error.Message); }
                    if(data==null&&item.Square!=null)
                    {
                        data=Convert.FromBase64String(item.Square.Png);rendered=true;
                        warnings.Add(description+": dołączono gotowy obraz PNG. Pełne źródło nie jest dostępne.");
                    }
                    if(data==null){warnings.Add(description+": brak źródła.");continue;}
                    string id=GraphicSources.Id(data);
                    if(!written.Add(item.Category+"\n"+id))continue;
                    string stem=PresetFiles.Shorten(PresetFiles.Stem(item.Name),100)+(rendered?"-gotowy":"-original");
                    string extension=LibraryImageStore.Extension(data),prefix="Library/"+item.Category+"/";
                    string filename=prefix+stem+extension;
                    for(int suffix=2;!occupied.Add(filename);suffix++)filename=prefix+stem+"-"+suffix+extension;
                    WriteEntry(zip,filename,data,CompressionLevel.NoCompression);
                }
                string text="Paczka grafik zastosowanych w dokumencie. Folder Library zawiera obrazy do ręcznego importu.\r\n"+
                    "Mapę można otworzyć niezależnie od zawartości folderu. Kadry i efekty są zapisane w mapie.\r\n"+
                    "Liczba dołączonych grafik: "+written.Count+"\r\n\r\n"+String.Join("\r\n",warnings.Distinct());
                WriteEntry(zip,"Grafiki.txt",Encoding.UTF8.GetBytes(text),CompressionLevel.Optimal);
            }
            return warnings.Distinct().ToList();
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

        void RunExport(Action export)
        {
            if(!CanExport())return;
            try { export(); }
            catch(Exception error) { ShowEditorMessage(error.Message,"Eksport nie powiódł się",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }
        void ExportProject(bool archive,bool includeMap)
        {
            RunExport(()=>{
                var destination=ChooseExport("Eksport projektu",archive?"zip":"hexmap",LibraryPaths.Hexmaps,archive?"Archiwum ZIP":"Mapa HexMapEditor");
                if(destination==null)return;
                var doc=activeDocument;
                byte[] serialized=includeMap?PrepareProjectBytes(doc.Map,PresetsForSave(doc)):null;
                List<string> warnings=null;
                destination.Write(temp=>{
                    if(archive)warnings=ProjectExport.Archive(temp,doc.Map,ProjectFileName(doc.Map.Name),serialized,LibraryPaths.Root);
                    else File.WriteAllBytes(temp,serialized);
                });
                statusLabel.Text="Zakończono eksport: "+destination.Path;
                if(warnings!=null&&warnings.Count!=0)
                    using(var report=new LibraryTextReport("Podsumowanie eksportu grafik",String.Join(Environment.NewLine,warnings)))RunModal(()=>report.ShowDialog(this));
            });
        }
    }
}
