using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HexMapEditor
{
    internal sealed class LibrarySourceAudit
    {
        internal readonly string Root;
        internal readonly Dictionary<string,int> References=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
        internal readonly HashSet<string> OriginalPaths=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        internal readonly List<string> Warnings=new List<string>();
        internal IEnumerable<string> WithoutReference {get{return Warnings.Count==0?Unmatched():Enumerable.Empty<string>();}}
        internal IEnumerable<string> Uncertain {get{return Warnings.Count==0?Enumerable.Empty<string>():Unmatched();}}
        LibrarySourceAudit(string root){Root=Path.GetFullPath(root);}

        internal static LibrarySourceAudit Scan(string root)
        {
            var report=new LibrarySourceAudit(root);
            if(!report.OrdinaryDirectory(report.Root))return report;
            report.ReadLegacyFolder(Path.Combine(report.Root,"Sources"),false);
            foreach(var category in FolderImport.Categories)report.ReadCategory(category);
            return report;
        }
        IEnumerable<string> Unmatched(){return OriginalPaths.Where(path=>!References.ContainsKey(path));}
        bool OrdinaryDirectory(string path)
        {
            try
            {
                var attributes=File.GetAttributes(path);
                if((attributes&FileAttributes.Directory)==0)throw new IOException("Oczekiwano katalogu.");
                LibraryImageStore.RequireOrdinaryPath(path);return true;
            }
            catch(FileNotFoundException){return false;}
            catch(DirectoryNotFoundException){return false;}
            catch(Exception error){Warn(path,error);return false;}
        }
        void Warn(string path,Exception error){Warnings.Add(Relative(path)+" — "+error.Message);}
        string Relative(string path)
        {
            string prefix=Root.TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
            return path.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)?path.Substring(prefix.Length):path;
        }
        string[] Files(string directory,string pattern)
        {
            try{return Directory.GetFiles(directory,pattern,SearchOption.TopDirectoryOnly);}
            catch(Exception error){Warn(directory,error);return new string[0];}
        }
        void ReadLegacyFolder(string directory,bool json)
        {
            if(!OrdinaryDirectory(directory))return;
            foreach(var path in Files(directory,"source-*").Where(IsLegacyName))
            {
                string extension=Path.GetExtension(path);
                if(json?extension.Equals(".json",StringComparison.OrdinalIgnoreCase):LibraryImageStore.LegacyOriginals(directory,Path.GetFileNameWithoutExtension(path))
                    .Contains(path,StringComparer.OrdinalIgnoreCase))AddOriginal(path);
            }
        }
        static bool IsLegacyName(string path)
        {
            string stem=Path.GetFileNameWithoutExtension(path);
            return stem.Length==71&&stem.StartsWith("source-",StringComparison.OrdinalIgnoreCase)&&stem.Skip(7).All(Uri.IsHexDigit);
        }
        void AddOriginal(string path)
        {
            OriginalPaths.Add(path);
            try{LibraryImageStore.RequireOrdinaryPath(path);}catch(Exception error){Warn(path,error);}
        }
        void ReadCategory(ImportCategory category)
        {
            string directory=MapGraphicImport.GraphicCatalogPath(Root,category);
            if(!OrdinaryDirectory(directory))return;
            var legacy=category==ImportCategory.Terrains?LibraryLayout.LegacyTerrainGraphics(directory):null;
            if(legacy!=null)ReadCatalog(category,legacy);
            ReadCatalog(category,directory);
        }
        void ReadCatalog(ImportCategory category,string directory)
        {
            if(!OrdinaryDirectory(directory))return;
            foreach(var path in Files(directory,"*").Where(path=>LibraryImageStore.IsOriginalName(Path.GetFileName(path))))AddOriginal(path);
            bool terrain=category==ImportCategory.Terrains,background=category==ImportCategory.Backgrounds;
            if(terrain||background)ReadLegacyFolder(Path.Combine(directory,"Sources"),true);
            string pattern=terrain?"terrain-*.json":background?"background-*.json":"*.json";
            foreach(var entry in Files(directory,pattern))ReadEntry(directory,category,entry);
            string metadata=Path.Combine(directory,"Metadata");
            if(OrdinaryDirectory(metadata))foreach(var entry in Files(metadata,pattern))ReadEntry(directory,category,entry);
        }
        void ReadEntry(string directory,ImportCategory category,string path)
        {
            try
            {
                LibraryImageStore.RequireOrdinaryPath(path);
                bool terrain=category==ImportCategory.Terrains,background=category==ImportCategory.Backgrounds;
                if(new FileInfo(path).Length>(terrain||background?1:3)*1024*1024)throw new InvalidDataException("Metadane przekraczają limit odczytu.");
                var raw=MapLogic.Serializer().DeserializeObject(File.ReadAllText(path)) as Dictionary<string,object>;
                if(raw==null||!(Value(raw,"Id") is string)||!(Value(raw,"Name") is string))throw new InvalidDataException("Nie rozpoznano metadanych wpisu.");
                object version=Value(raw,terrain?"GraphicFormatVersion":background?"BackgroundFormatVersion":category==ImportCategory.Icons?"IconFormatVersion":"ObjectFormatVersion");
                bool inline=!terrain&&!background&&(category==ImportCategory.Icons?Equals(version,2)||version==null:Equals(version,1));
                if(inline)
                {
                    var asset=version==null?raw:Value(raw,"Asset") as Dictionary<string,object>;
                    if(!(Value(asset,"Png") is string)||Value(raw,"SourceFile")!=null)throw new InvalidDataException("Nierozpoznana starsza postać obrazu.");
                    return;
                }
                int expected=background?1:category==ImportCategory.Icons?3:2;
                if(!Equals(version,expected))throw new InvalidDataException("Nieobsługiwana wersja metadanych wpisu.");
                var source=terrain||background?Value(raw,terrain?"Asset":"Settings") as Dictionary<string,object>:raw;
                string id=Value(source,"SourceId") as string;
                LibraryImageStore.ValidateId(id);
                string file=LibraryImageStore.ReadReference(raw),target;
                if(file!=null)target=Path.Combine(directory,file);
                else
                {
                    target=LibraryImageStore.LegacyOriginals(LibraryImageStore.Sources(directory),id).FirstOrDefault(OriginalPaths.Contains);
                    if(target==null&&(terrain||background))
                    {
                        target=Path.Combine(directory,"Sources",id+".json");
                        string legacy=terrain?LibraryLayout.LegacyTerrainGraphics(directory):null;
                        if(!OriginalPaths.Contains(target)&&legacy!=null)target=Path.Combine(legacy,"Sources",id+".json");
                    }
                }
                if(target==null||!OriginalPaths.Contains(target))throw new IOException("Nie znaleziono źródła wskazanego przez wpis.");
                int count;References.TryGetValue(target,out count);References[target]=count+1;
            }
            catch(Exception error){Warn(path,error);}
        }
        static object Value(Dictionary<string,object> row,string key)
        {object value;return row!=null&&row.TryGetValue(key,out value)?value:null;}
        internal string Text()
        {
            var lines=new List<string>{"Sprawdzona Library — "+Root,
                "Zakres: Terrains, Icons, Objects i Backgrounds, ich foldery Metadata oraz starszy układ Terrains/Graphics i Sources.",
                "Odczyt odwołań katalogu. Poza zakresem są mapy, pliki presetów, Import i kopie innych bibliotek.",
                "Oryginały z odwołaniem: "+References.Count+". Bez odnalezionego odwołania: "+WithoutReference.Count()+". Niepewne: "+Uncertain.Count()+".",""};
            if(Warnings.Count>0){lines.Add("Ostrzeżenia — skan może być niepełny");lines.AddRange(Warnings.OrderBy(value=>value));lines.Add("");}
            lines.Add("Ze znalezionym odwołaniem");
            lines.AddRange(References.OrderBy(item=>item.Key).Select(item=>Relative(item.Key)+" ("+item.Value+")"));
            lines.Add("");lines.Add("Bez odnalezionego odwołania w sprawdzonym zakresie");
            lines.AddRange(WithoutReference.OrderBy(value=>value).Select(Relative));
            lines.Add("");lines.Add("Niepewne przy niepełnym odczycie metadanych");
            lines.AddRange(Uncertain.OrderBy(value=>value).Select(Relative));
            return String.Join(Environment.NewLine,lines);
        }
    }

    public sealed partial class MainWindow
    {
        bool sourceAuditRunning;
        async void ShowLibrarySourceAudit()
        {
            if(sourceAuditRunning||BlockInkCommit())return;
            string root=LibraryPaths.Root;sourceAuditRunning=true;
            statusLabel.Text="Sprawdzanie odwołań w Library…";
            try
            {
                string results=await Task.Run(()=>LibrarySourceAudit.Scan(root).Text());
                if(!IsDisposed&&Visible)using(var dialog=new LibraryTextReport("Raport odwołań do oryginałów",results))
                    RunModal(()=>dialog.ShowDialog(this));
            }
            finally{sourceAuditRunning=false;}
        }
    }
}
