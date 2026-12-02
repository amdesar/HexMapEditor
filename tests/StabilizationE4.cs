using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

namespace HexMapEditor.Tests
{
    static class StabilizationE4
    {
        static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
        static readonly Assembly App=typeof(MainWindow).Assembly;
        const BindingFlags Static=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
        const BindingFlags Instance=BindingFlags.Instance|BindingFlags.NonPublic;

        static void Check(bool success,string detail)
        {
            if(!success)throw new InvalidDataException(detail);
        }

        static object Call(string type,string method,params object[] args)
        {
            return App.GetType("HexMapEditor."+type,true).GetMethod(method,Static).Invoke(null,args);
        }

        static MapData Read(string path)
        { return (MapData)Call("MainWindow","ReadProjectData",path); }

        static void Write(MapData map,string path)
        { Call("MainWindow","WriteProjectData",map,path,false); }

        static T Field<T>(object host,string name)
        { return (T)host.GetType().GetField(name,Instance).GetValue(host); }

        static string Hash(string path)
        {
            using(var file=File.OpenRead(path))
            using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(file)).Replace("-","");
        }

        static void Roundtrip(MapData map,string name)
        {
            string path=Path.Combine(Root,name+"-roundtrip.hexmap");
            var before=(byte[])Call("MainWindow","PrepareProjectBytes",map,null);
            Write(map,path);
            var after=(byte[])Call("MainWindow","PrepareProjectBytes",Read(path),null);
            Check(before.SequenceEqual(after),"Roundtrip changed "+name);
            Console.WriteLine(name+" read, copy write and reread PASS");
        }

        static void BuildLibrary(MapData map,TerrainPreset preset)
        {
            string presets=Directory.CreateDirectory(Path.Combine(Root,"Library","Presets")).FullName;
            string terrains=Directory.CreateDirectory(Path.Combine(Root,"Library","Terrains")).FullName;
            Directory.CreateDirectory(Path.Combine(terrains,"Metadata"));
            Call("PresetCatalog","Write",preset,presets,false);
            var texture=Field<GraphicDefinition>(map.Cells[0],"Texture");
            var asset=Call("TerrainGraphicLibrary","Prepare",terrains,null,"Reference terrain",
                texture,new TerrainGraphic[0],true,"Reference terrain");
            var type=App.GetType("HexMapEditor.TerrainGraphicChange",true);
            var change=Activator.CreateInstance(type,true);
            type.GetField("After",Instance).SetValue(change,asset);
            type.GetMethod("Write",Instance).Invoke(change,new object[]{true});
            var path=Field<string>(asset,"Path");
            var reloaded=(TerrainGraphic)Call("TerrainGraphicLibrary","Read",path,null);
            Check(Field<GraphicSource>(reloaded.Asset,"Source").Data==Field<GraphicSource>(texture,"Source").Data,
                "Library source differs from the embedded source.");
            Console.WriteLine("Library preset and terrain source PASS");
        }

        [STAThread] static int Main(string[] args)
        {
            try
            {
                Check(args.Length==3&&(args[0]=="seed"||args[0]=="verify"),"Expected case, Flat Top and Pointy Top paths.");
                string flatPath=args[1],pointyPath=args[2],flatHash=Hash(flatPath),pointyHash=Hash(pointyPath);
                var flat=Read(flatPath);
                var pointy=Read(pointyPath);
                bool seed=args[0]=="seed";
                if(seed)
                {
                    Check(App.GetName().Version.ToString()=="0.16.0.0","Reference originals require the 0.16.0 binary.");
                    pointy.Name="E4 Pointy Top";
                    string destination=Path.Combine(Root,"pointy-complex.hexmap");
                    Write(pointy,destination);
                    pointy=Read(destination);
                }
                Check(flat.FormatVersion==12&&pointy.FormatVersion==12&&
                    flat.LastSavedAppVersion=="0.16.0"&&pointy.LastSavedAppVersion=="0.16.0","Reference versions differ.");
                Check(flat.Orientation=="FlatTop"&&flat.Columns==15&&flat.Rows==10&&flat.Cells.Count==150&&
                    flat.Cells[32].Terrain=="Woda"&&flat.Cells.Count(c=>c.Terrain=="Woda")==1,"Flat Top or the water tile changed.");
                var preset=pointy.Presets.Single(p=>p.Id==pointy.ActivePresetId);
                var cell=pointy.Cells[0];
                var note=new JavaScriptSerializer().Deserialize<RichDocument>(cell.RichDescription);
                var image=note.Blocks.SelectMany(block=>block.Children).Single(n=>n.Kind=="image");
                var texture=Field<GraphicDefinition>(cell,"Texture");
                Check(pointy.Orientation=="PointyTop"&&pointy.Columns==9&&pointy.Rows==8&&
                    Field<GraphicSource>(texture,"Source").Data.Length>0&&!String.IsNullOrEmpty(cell.IconId)&&
                    cell.NotesFormat=="richDocument1"&&Convert.FromBase64String(image.Png).Length>0&&
                    Field<GraphicSource>(pointy.Background,"Source").Data.Length>0&&pointy.Background.Blur==4,
                    "Terrain, icon, note or background changed.");
                Check(pointy.Ink.Count==1&&pointy.Ink[0].Points.Count==3&&
                    pointy.Objects.Count==2&&pointy.Groups.Count==1&&pointy.Groups[0].Members.Count==2&&
                    pointy.Groups[0].Overrides["e1-object-3"]==15&&pointy.Cells[2].Fog&&
                    pointy.Cells[3].Darkness&&pointy.Cells[42].Darkness,"Ink, objects, groups or masks changed.");
                Check(preset.Id=="e1-preset"&&preset.PresetFormatVersion==5&&
                    preset.Terrains[0].Variants.Select(v=>v.Weight).SequenceEqual(new[]{7,3})&&
                    pointy.FogPalette.Select(v=>v.Weight).SequenceEqual(new[]{11,7})&&
                    pointy.DarkPalette.Select(v=>v.Weight).SequenceEqual(new[]{13,3}),"Preset or weights changed.");
                Roundtrip(flat,"flat");
                Roundtrip(pointy,"pointy");
                if(seed)BuildLibrary(pointy,preset);
                Check(Hash(flatPath)==flatHash&&Hash(pointyPath)==pointyHash,"Reference input was modified.");
                Console.WriteLine("Reference checks PASS using application "+App.GetName().Version);
                return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
