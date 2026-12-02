using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace HexMapEditor.Tests
{
    static class StabilizationE1
    {
        static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;

        static void Check(bool success,string detail)
        {
            if(!success)throw new InvalidOperationException(detail);
        }

        static object Call(MainWindow window,string name,params object[] args)
        {
            return typeof(MainWindow).GetMethods(Private).Single(m=>m.Name==name&&m.GetParameters().Length==args.Length)
                .Invoke(window,args);
        }

        static string Hash(string path)
        {
            using(var file=File.OpenRead(path))
            using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(file)).Replace("-","");
        }

        static MapData Fixture()
        {
            byte[] png;
            using(var bitmap=new Bitmap(96,64))
            using(var stream=new MemoryStream())
            {
                using(var graphics=Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.Teal);
                    graphics.FillEllipse(Brushes.Goldenrod,4,8,50,32);
                }
                bitmap.Save(stream,ImageFormat.Png);
                png=stream.ToArray();
            }
            var source=GraphicSources.Import(png);
            var graphic=new GraphicDefinition{Source=source,Name="Tekstura E1",Linked=false};
            CropMath.Zoom(graphic,false,1.3);
            CropMath.Rotate(graphic,true,17);
            graphic.Seal();
            var texture=new FillVariant{Id="e1-textured",Graphic=graphic,GraphicId=graphic.Id,Weight=7};
            var solid=new FillVariant{Id="e1-solid",Color="#877859",Weight=3};
            var preset=PresetCatalog.Default();
            preset.Id="e1-preset";preset.Name="Paleta E1";
            FillRules.SetPool(preset.Terrains[0],new List<FillVariant>{texture,solid});
            PresetCatalog.Write(preset,LibraryPaths.Presets,false);

            var map=MainWindow.CreateProjectData(9,8,"PointyTop","E1 Dane kontrolne",preset);
            MapLogic.ApplyTerrain(map.Cells[0],preset.Terrains[0],texture);
            MapLogic.ApplyTerrain(map.Cells[1],preset.Terrains[0],solid);
            var icon=preset.Icons[1];
            map.IconAssets.Add(icon.Asset);
            map.Cells[0].IconId=icon.AssetId;
            map.Cells[0].IconEntryId=icon.Id;
            map.Cells[0].IconName=icon.Name;
            map.Cells[0].Name="Żółw";
            var note=new RichDocument();
            note.Blocks.Add(new RichNode{Kind="paragraph",Children=new List<RichNode>{
                new RichNode{Kind="run",Text="Zażółć gęślą jaźń",Bold=true},NoteImages.FromBytes(png)}});
            map.Cells[0].RichDescription=MapLogic.Serializer().Serialize(note);
            map.Cells[0].Description=NoteCodec.Plain(map.Cells[0].RichDescription);
            map.Cells[0].NotesFormat="richDocument1";
            map.Ink.Add(new InkStroke{Width=10,Points={new InkPoint(new PointF(-18,10)),
                new InkPoint(new PointF(35,45)),new InkPoint(new PointF(61,33))}});
            map.Background=new MapBackground{Source=source,SourceId=source.Id,Left=.05,Top=.1,
                Width=.8,Height=.85,Opacity=63,Saturation=82,Blur=4};
            var fog=FillRules.FogDefault();
            fog.Weight=11;
            var dark=FillRules.DarkDefault();
            dark.Weight=13;
            map.FogPalette.Add(texture.Copy());map.FogPalette[0]=fog;
            map.DarkPalette.Add(solid.Copy());map.DarkPalette[0]=dark;
            map.Cells[2].Fog=true;map.Cells[2].FogFill=FillRules.Painted(texture);
            map.Cells[3].Darkness=true;map.Cells[3].DarkFill=FillRules.Painted(solid);
            map.Cells[42].Darkness=true;

            var unit=preset.Objects[1];
            map.IconAssets.Add(unit.Asset);
            foreach(int col in new[]{3,5})
            {
                var pos=BrushGeometry.Center(map,col,4);
                map.Objects.Add(new MapObject{Id="e1-object-"+col,TemplateId=unit.Id,AssetId=unit.AssetId,
                    Name="Straż "+col,X=pos.X,Y=pos.Y,Size=24+col,RevealRadius=2,LightRadius=1});
            }
            var group=new ObjectGroup{Id="e1-group",Name="Straż E1",StateId="Ally",FrameEnabled=true,
                SizeMode="Offset",SizeValue=8,RevealsFog=true,RevealRadius=2,LightEnabled=true,LightRadius=2};
            group.Members.AddRange(map.Objects.Select(obj=>obj.Id));
            GroupRules.Set(group,group.Members[0],GroupProperty.State|GroupProperty.Size|GroupProperty.Fog|GroupProperty.Sight,true);
            map.Groups.Add(group);
            return map;
        }

        static object Graphic(GraphicDefinition graphic)
        {
            return new { Definition=graphic,graphic.Source.Data,graphic.Source.Width,graphic.Source.Height };
        }

        static Dictionary<string,string> Snapshot(MapData map)
        {
            var json=MapLogic.Serializer();
            var preset=map.Presets.Single(p=>p.Id==map.ActivePresetId);
            return new Dictionary<string,string>{
                {"map_and_cells",json.Serialize(new{map.FormatVersion,map.Name,map.Columns,map.Rows,map.Orientation,
                    map.Cells,map.ActivePresetId})},
                {"graphic_bytes_and_transform",json.Serialize(new{Terrain=Graphic(map.Cells[0].Texture),
                    Mask=Graphic(map.Cells[2].FogFill.Graphic),Background=map.Background,BackgroundBytes=map.Background.Source.Data,
                    Icon=map.IconAssets.Single(a=>a.Id==map.Cells[0].IconId).Png,
                    Object=map.IconAssets.Single(a=>a.Id==map.Objects[0].AssetId).Png})},
                {"formatted_note_and_inline_image",map.Cells[0].RichDescription},
                {"ink",json.Serialize(map.Ink)},
                {"objects_groups_and_effective_properties",json.Serialize(new{map.Objects,map.Groups,map.ObjectStates,
                    Effective=map.Objects.Select(o=>GroupRules.Effective(map,o)).ToArray()})},
                {"masks_and_sight_coverage",json.Serialize(new{map.FogPalette,map.DarkPalette,
                    Fog=map.Cells.Select(c=>c.Fog).ToArray(),Dark=map.Cells.Select(c=>c.Darkness).ToArray(),
                    Sight=LightGeometry.Coverage(map).OrderBy(i=>i).ToArray()})},
                {"preset_and_weights",json.Serialize(preset)}
            };
        }

        static void Compare(Dictionary<string,string> expected,MapData actual,string stage)
        {
            var snapshot=Snapshot(actual);
            File.WriteAllText(Path.Combine(Root,stage+".json"),MapLogic.Serializer().Serialize(snapshot));
            foreach(var pair in expected)
            {
                Check(snapshot[pair.Key]==pair.Value,stage+": changed "+pair.Key);
                Console.WriteLine(stage+" "+pair.Key+" PASS");
            }
            Check(actual.LastSavedAppVersion=="0.15.1",stage+": version of successful save");
        }

        [STAThread]
        static int Main()
        {
            try
            {
                Check(MainWindow.Version=="0.15.1","E1 baseline version");
                var storage=AppStorage.Current;
                string root=Root.TrimEnd(Path.DirectorySeparatorChar);
                Check(!storage.Installed&&storage.DataRoot.TrimEnd(Path.DirectorySeparatorChar)==root&&
                    storage.LibraryRoot==Path.Combine(root,"Library"),"Unexpected storage or installed mode");
                Console.WriteLine("Library="+LibraryPaths.Root+" MRU="+storage.RecentProjectsPath);
                LibraryPaths.EnsureDirectories();
                Application.EnableVisualStyles();
                var map=Fixture();
                var expected=Snapshot(map);
                File.WriteAllText(Path.Combine(Root,"expected.json"),MapLogic.Serializer().Serialize(expected));
                var created=ProjectCreation.CreateInHexmaps(map);
                string original=created.Path,baseline=Hash(original);
                File.WriteAllText(Path.Combine(Root,"original.sha256"),baseline);
                Console.WriteLine("Original SHA-256="+baseline);
                var loaded=MainWindow.ReadProjectData(original);
                Compare(expected,loaded,"first-read");
                string folder=Directory.CreateDirectory(Path.Combine(Root,"Copies")).FullName;
                string copy=Path.Combine(folder,"E1 Kopia.hexmap");
                using(var window=new MainWindow(loaded,original,true,null))
                {
                    Check((bool)Call(window,"SaveAsTo",copy,new Func<string,DialogResult>(_=>DialogResult.Cancel)),"Save As failed");
                    Check(Hash(original)==baseline,"Save As altered original file");
                    Compare(expected,MainWindow.ReadProjectData(copy),"copy-read");
                    string copyHash=Hash(copy);
                    bool asked=false;
                    Check(!(bool)Call(window,"SaveAsTo",original,new Func<string,DialogResult>(_=>{asked=true;return DialogResult.No;}))&&asked,
                        "Existing destination was not protected by confirmation");
                    Check(Hash(original)==baseline&&Hash(copy)==copyHash,"Declined overwrite modified an existing file");
                    var invalid=Path.Combine(folder,"Missing directory","E1 Nie powstanie.hexmap");
                    object[] save={invalid,false,null};
                    Check(!(bool)Call(window,"TrySaveTo",save)&&save[2] is string&&!File.Exists(invalid),"Invalid destination reported success");
                    Check(Hash(original)==baseline&&Hash(copy)==copyHash,"Failed write modified an existing file");
                    Console.WriteLine("Declined overwrite and failed write PASS");
                    Console.WriteLine("Copy SHA-256="+copyHash);
                }
                Console.WriteLine("E1 roundtrip PASS");
                return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
