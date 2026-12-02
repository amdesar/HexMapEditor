using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HexMapEditor.Tests
{
    static class Patch0140Tests
    {
        static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static void Check(bool success,string detail){if(!success)throw new InvalidOperationException(detail);}
        static object Call(MainWindow window,string name,params object[] args)
        { return typeof(MainWindow).GetMethods(Private).Single(m=>m.Name==name&&m.GetParameters().Length==args.Length).Invoke(window,args); }
        static void Set(MainWindow window,string field,object value){typeof(MainWindow).GetField(field,Private).SetValue(window,value);}
        static string P(string name){return Path.Combine(Root,name);}
        static string Json(object model){return MapLogic.Serializer().Serialize(model);}
        static string Snapshot(string folder)
        {
            return String.Join("\n",Directory.GetFiles(folder,"*",SearchOption.AllDirectories).OrderBy(path=>path)
                .Select(file=>file+" "+ProjectHash(file)));
        }
        static string ProjectHash(string file){return GraphicSources.Id(File.ReadAllBytes(file));}
        static GraphicSource Source(Color color)
        {
            using(var image=new Bitmap(80,60))using(var stream=new MemoryStream())
            {
                using(var g=Graphics.FromImage(image)){g.Clear(color);g.FillEllipse(Brushes.Goldenrod,4,8,50,32);}
                image.Save(stream,ImageFormat.Png);
                return GraphicSources.Import(stream.ToArray());
            }
        }
        static GraphicDefinition Graphic(string name,GraphicSource source,double angle=0)
        {
            var definition=new GraphicDefinition{Source=source,Name=name};
            if(angle!=0)CropMath.Rotate(definition,false,angle);
            definition.Seal();return definition;
        }
        static MapData Fixture(int count,string orientation)
        {
            var source=Source(Color.Teal);
            var graphic=Graphic("Próbny teren",source);
            var another=Graphic("Niewylosowany",Source(Color.Purple));
            var mask=Graphic("Mgła z próbki",Source(Color.Navy));
            var preset=PresetCatalog.Default();
            preset.Id="fixture";preset.Name="Próba";
            FillRules.SetPool(preset.Terrains[0],new List<FillVariant>{
                new FillVariant{Id="used",Graphic=graphic,GraphicId=graphic.Id,Weight=7},
                new FillVariant{Id="unused",Graphic=another,GraphicId=another.Id}});
            var map=MainWindow.CreateProjectData(count,count,orientation,"Mapa Żółw",preset);
            for(int i=0;i<map.Cells.Count;i++)
            {
                if(i%11==0)MapLogic.ApplyTerrain(map.Cells[i],preset.Terrains[0],preset.Terrains[0].Variants[0]);
                else if(i%11==1)MapLogic.ApplyTerrain(map.Cells[i],preset.Terrains[2]);
                if(i%37==0){map.Cells[i].Fog=true;map.Cells[i].FogFill=new FillVariant{Id="mask",Graphic=mask,GraphicId=mask.Id};}
                if(i%41==0)map.Cells[i].Darkness=true;
            }
            var asset=IconAssets.FromPng(source,"Ikona próbna");map.IconAssets.Add(asset);
            map.Cells[count+1].IconId=asset.Id;map.Cells[count+1].IconEntryId="fixture-icon";map.Cells[count+1].IconName="Żółw";
            var masked=BrushGeometry.Center(map,0,0);var outside=new PointF(-210,-100);
            map.Objects.Add(new MapObject{TemplateId="fixture",AssetId=asset.Id,Name="Źdźbło pod mgłą",X=masked.X,Y=masked.Y,Size=18});
            map.Objects.Add(new MapObject{TemplateId="fixture",AssetId=asset.Id,Name="Poza mapą",X=outside.X,Y=outside.Y,Size=24,Locked=true});
            map.Background=new MapBackground{Source=source,SourceId=source.Id,Opacity=72,Blur=2};
            map.Ink.Add(new InkStroke{Width=7,Points=new List<InkPoint>{new InkPoint(new PointF(-205,50)),new InkPoint(new PointF(10,100))}});
            var rich=new RichDocument();
            rich.Blocks.Add(new RichNode{Kind="paragraph",Children=new List<RichNode>{
                new RichNode{Kind="run",Text="Zażółć gęślą jaźń",Bold=true,Italic=true,Underline=true,Strike=true}}});
            rich.Blocks.Add(new RichNode{Kind="paragraph",Children=new List<RichNode>{
                NoteImages.FromBytes(Convert.FromBase64String(source.Data))}});
            var table=new RichNode{Kind="table"};
            table.Children.Add(new RichNode{Kind="row",Children=new List<RichNode>{
                new RichNode{Kind="cell",Children=new List<RichNode>{new RichNode{Kind="paragraph",Children=new List<RichNode>{new RichNode{Kind="run",Text="Tabela A"}}}}},
                new RichNode{Kind="cell",Children=new List<RichNode>{new RichNode{Kind="paragraph",Children=new List<RichNode>{new RichNode{Kind="run",Text="Tabela B"}}}}}}});
            rich.Blocks.Add(table);
            map.Cells[0].Name="Żółw błotny";
            map.Cells[0].NotesFormat="richDocument1";map.Cells[0].RichDescription=Json(rich);map.Cells[0].Description=NoteCodec.Plain(map.Cells[0].RichDescription);
            for(int i=1;i<Math.Min(10,map.Cells.Count);i++)map.Cells[i].Description="Akapit "+i+"\nDrugi akapit";
            return map;
        }
        static string FixtureFile(int size,string layout)
        {
            string path=P("input.hexmap");
            MainWindow.WriteProjectData(Fixture(size,layout),path,false);
            return path;
        }

        static void LibraryCase()
        {
            string root=P("Library"),terrains=Path.Combine(root,"Terrains"),old=Path.Combine(terrains,"Graphics"),
                presets=Path.Combine(root,"Presets"),oldPresets=Path.Combine(terrains,"Presets");
            foreach(var dir in new[]{old,oldPresets})Directory.CreateDirectory(dir);
            var first=PresetCatalog.Default();first.Id="fixture-weight";first.Name="Ważony";first.Terrains[0].Variants[0].Weight=51;
            PresetCatalog.Write(first,oldPresets,false);
            string originalPreset=Directory.GetFiles(oldPresets).Single(),presetHash=ProjectHash(originalPreset);
            var shared=Source(Color.Turquoise);
            var one=TerrainGraphicLibrary.Prepare(old,null,"Wspólny",Graphic("Wspólny",shared),new TerrainGraphic[0]);
            new TerrainGraphicChange{After=one}.Write(true);
            var two=TerrainGraphicLibrary.Prepare(old,null,"Inny kadr",Graphic("Inny kadr",shared,30),new[]{one});
            new TerrainGraphicChange{After=two}.Write(true);
            string plain=Path.Combine(old,Path.GetFileName(two.Path));File.Move(two.Path,plain);
            string unknown=Path.Combine(old,"user.json");File.WriteAllText(unknown,"{}");
            Directory.CreateDirectory(Path.Combine(root,"Sources"));
            string legacyOriginal=Path.Combine(root,"Sources",shared.Id+".png");
            File.WriteAllBytes(legacyOriginal,Convert.FromBase64String(shared.Data));
            var legacyMeta=Path.Combine(old,"terrain-legacy.json");
            File.WriteAllText(legacyMeta,Json(new {GraphicFormatVersion=2,Id="source-legacy",Name="Dawny",Asset=one.Asset,LibraryOrder=8}));
            var snapshot=Snapshot(root);var audit=LibrarySourceAudit.Scan(root);
            Check(snapshot==Snapshot(root)&&audit.References[Path.Combine(old,one.SourceFile)]==2&&audit.References[legacyOriginal]==1,"Read-only audit did not see legacy references");
            string warning;
            var loaded=PresetCatalog.Load(presets,out warning).Single(p=>p.Id==first.Id);
            Check(loaded.Terrains[0].Variants[0].Weight==51&&ProjectHash(loaded.FilePath)==presetHash&&!File.Exists(originalPreset),"Preset migration changed records");
            var entries=TerrainGraphicLibrary.Load(terrains,out warning);
            Check(entries.Count==3&&entries.Count(e=>e.SourceFile==one.SourceFile)==2&&entries.Any(e=>e.Asset.Pointy.Angle==30),warning);
            Check(entries.All(e=>Path.GetDirectoryName(e.Path)==Path.Combine(terrains,"Metadata"))&&File.Exists(unknown)&&File.Exists(legacyOriginal),"Graphic migration moved unknown or legacy Sources");
            Check(!File.Exists(one.Path)&&!File.Exists(plain)&&File.Exists(Path.Combine(terrains,one.SourceFile)),"Old metadata survived a verified move");
            var fresh=TerrainGraphicLibrary.Prepare(terrains,null,"Odmienny",Graphic("Odmienny",Source(Color.Purple)),entries);
            new TerrainGraphicChange{After=fresh}.Write(true);
            var conflict=TerrainGraphicLibrary.Prepare(old,null,"Odmienny",Graphic("Odmienny",Source(Color.Gold)),new TerrainGraphic[0]);
            new TerrainGraphicChange{After=conflict}.Write(true);
            string before=ProjectHash(fresh.Path);
            entries=TerrainGraphicLibrary.Load(terrains,out warning);
            Check(entries.Count==5&&entries.Any(e=>e.Path==conflict.Path)&&File.Exists(conflict.Path)&&before==ProjectHash(fresh.Path)&&warning.Length>0,"Migration collision erased an entry");
            Check(TerrainGraphicLibrary.Load(terrains,out warning).Count==5,"Mixed restart duplicated entries");

            var icons=IconLibrary.Load(Path.Combine(root,"Icons"),out warning);
            var factory=icons.First();
            var ready=new IconAsset {Id=factory.Asset.Id,Png=factory.Asset.Png,Name="Inna nazwa",Width=factory.Asset.Width,Height=factory.Asset.Height};
            var selection=new MapGraphic{Category=ImportCategory.Icons,Square=ready,Name=ready.Name};
            var different=new MapGraphic{Category=ImportCategory.Icons,Square=IconAssets.FromPng(shared,factory.Name),Name=factory.Name};
            var importer=new MapGraphicImport(root);
            var found=importer.Check(new[]{selection,different});
            Check(found[selection]==MapGraphicImport.Availability.Present&&found[different]==MapGraphicImport.Availability.Missing,"Name and content comparison diverged");
            File.WriteAllText(Path.Combine(root,"Icons","Metadata","broken.json"),"{");
            Check(importer.Check(new[]{different})[different]==MapGraphicImport.Availability.Unknown,"Incomplete lookup hid an item");
        }

        static void Exports()
        {
            var map=MainWindow.ReadProjectData(FixtureFile(10,"PointyTop"));
            string prior=Json(map);
            var known=MainWindow.PrepareProjectBytes(map);
            new ExportDestination(P("copy.hexmap"),false).Write(path=>File.WriteAllBytes(path,known));
            Check(MainWindow.ReadProjectData(P("copy.hexmap")).Cells[0].RichDescription==map.Cells[0].RichDescription,"Copy not readable");
            foreach(bool includeMap in new[]{true,false})
            {
                string path=P(includeMap?"map.zip":"graphics.zip");ProjectExport.ArchiveResult result=null;
                new ExportDestination(path,false).Write(temp=>result=ProjectExport.Archive(temp,map,"Mapa.hexmap",includeMap?known:null,P("OtherLibrary")));
                using(var stream=File.OpenRead(path))using(var archive=new ZipArchive(stream,ZipArchiveMode.Read))
                {
                    Check((archive.GetEntry("Mapa.hexmap")!=null)==includeMap,"Incorrect Map+ZIP contents");
                    var entries=archive.Entries.Where(e=>e.FullName.StartsWith("Library/")&&e.Length>0).ToArray();
                    Check(entries.Length==5&&entries.Count(e=>e.FullName.StartsWith("Library/Terrains/"))==2&&entries.All(e=>!e.FullName.Contains("Niewylosowany")),"Packaged unused, missing or duplicated graphics");
                    Check(result.Warnings.Count==2&&entries.Count(e=>e.FullName.Contains("-gotowy"))==2,"Prepared PNGs should be clearly identified");
                }
            }
            var report=new HexReport(map,HexReportFields.Description,true);
            Check(report.Sections.Count==10,"Descriptions should have exactly ten sections");
            var objects=new HexReport(map,HexReportFields.Objects,false);
            Check(objects.Sections.Count==1&&objects.Sections[0].Objects=="Źdźbło pod mgłą","Object coordinates or hidden data differ");
            var all=new HexReport(map,HexReportFields.Name|HexReportFields.Description|HexReportFields.Objects,true);
            foreach(var extension in new[]{"txt","docx","pdf"})
            {
                new ExportDestination(P("report."+extension),false).Write(path=>{
                    if(extension=="txt")all.WriteText(path);
                    else if(extension=="docx")DocxReport.Save(all,path);
                    else PdfReport.Save(all,path);
                });
            }
            using(var file=File.OpenRead(P("report.docx")))using(var zip=new ZipArchive(file,ZipArchiveMode.Read))
            using(var xml=zip.GetEntry("word/document.xml").Open())
            {
                var doc=XDocument.Load(xml);
                Check(doc.Root.Value.Contains("Zażółć gęślą jaźń")&&doc.Descendants().Any(n=>n.Name.LocalName=="strike")&&
                    doc.Descendants().Any(n=>n.Name.LocalName=="tbl")&&zip.GetEntry("word/media/image1.png")!=null,"Missing native DOCX runs/style/table/media");
            }
            Check(File.ReadAllText(P("report.txt")).Contains("Żółw błotny")&&File.ReadAllText(P("report.txt")).Contains("Drugi akapit"),"TXT lost Unicode or paragraph");
            string target=P("copy.hexmap"),hash=ProjectHash(target);
            foreach(bool overwrite in new[]{true,false})
            {
                try
                {
                    new ExportDestination(target,overwrite).Write(path=>{File.WriteAllText(path,"partial");if(overwrite)throw new IOException("test");});
                    throw new InvalidOperationException("Failed export completed");
                }
                catch(IOException){}
                Check(ProjectHash(target)==hash&&!Directory.GetFiles(Root,".hexmap-export-*.tmp").Any(),"Existing file changed or export left a partial output");
            }
            Check(prior==Json(map),"Export edited the project");
            using(var window=new MainWindow(map,null,false,null))
            {
                var near=(ImageExportGeometry)Call(window,"ExportGeometry",MapImageFrame.Map,32);
                var full=(ImageExportGeometry)Call(window,"ExportGeometry",MapImageFrame.Everything,32);
                var view=(ImageExportGeometry)Call(window,"ExportGeometry",MapImageFrame.Viewport,32);
                var largeView=(ImageExportGeometry)Call(window,"ExportGeometry",MapImageFrame.Viewport,64);
                Check(full.Size.Width>near.Size.Width&&full.Size.Height>near.Size.Height&&Math.Abs(2*view.Size.Width-largeView.Size.Width)<=1,"Frame geometry");
                foreach(var frame in new[]{MapImageFrame.Map,MapImageFrame.Everything,MapImageFrame.Viewport})
                {
                    string imagePath=P(frame+".png");
                    var geometry=(ImageExportGeometry)Call(window,"ExportGeometry",frame,32);
                    Call(window,"WriteMapImage",imagePath,geometry,true,false);
                    using(var image=new Bitmap(imagePath))
                        Check(image.Size==geometry.Size&&image.GetPixel(0,image.Height-1).A==0,"Image frame did not preserve transparent background");
                }
                Call(window,"WriteMapImage",P("Map-neutral.jpg"),near,false,false);
                using(var image=new Bitmap(P("Map-neutral.jpg")))Check(image.GetPixel(0,0).A==255,"JPEG needs neutral fill");
                Check(prior==Json(map),"Image export edited the project");
                Set(window,"hideObjects",true);Set(window,"hideInk",true);
                var hidden=(ImageExportGeometry)Call(window,"ExportGeometry",MapImageFrame.Everything,32);
                Check(hidden.Size==near.Size,"Hidden items affected the Everything frame");
                Set(window,"hideObjects",false);map.Objects[1].X=900000;
                try{Call(window,"ExportGeometry",MapImageFrame.Everything,32);throw new InvalidOperationException("Oversized frame allocated");}
                catch(TargetInvocationException ex){Check(ex.InnerException is InvalidDataException,"Wrong size error");}
            }
        }
        static void Eraser()
        {
            string path=FixtureFile(10,"PointyTop");
            using(var window=new MainWindow(MainWindow.ReadProjectData(path),path,false,null))
            {
                var map=(MapData)Call(window,"get_map");string before=Json(map);
                Set(window,"eraserTargets",EraserTargets.Terrain|EraserTargets.Name|EraserTargets.Description|EraserTargets.Icons|
                    EraserTargets.Objects|EraserTargets.Ink|EraserTargets.Fog|EraserTargets.Darkness);
                var erase=(EditAction)Call(window,"PrepareFullErase");
                Check(Json(map)==before&&erase.Objects.Count==1&&erase.BeforeInk.Count==1,"Erase mutated during prepare or included masked instance");
                Call(window,"CommitSelectiveErase",erase);
                Check(map.Objects.Single().Name=="Źdźbło pod mgłą"&&map.Cells.All(cell=>!cell.Fog&&!cell.Darkness&&MapLogic.IsUnpainted(cell))&&
                    map.Cells[0].RichDescription==null&&map.Ink.Count==0&&map.Background!=null,"Global erase affected wrong layers");
                Check((bool)Call(window,"TryHistory",false,null)&&Json(map)==before,"Undo must restore whole scope");
                Check((bool)Call(window,"TryHistory",true,null)&&map.Objects.Count==1,"Redo diverged");
                Set(window,"eraserTargets",(EraserTargets)0);Check(Call(window,"PrepareFullErase")==null,"Empty scope created action");
            }
        }
        static void Raster(string name)
        {
            bool png=name.EndsWith("png"),flat=name.StartsWith("flat");
            string path=FixtureFile(200,flat?"FlatTop":"PointyTop");
            using(var window=new MainWindow(MainWindow.ReadProjectData(path),path,false,null))
            {
                var geometry=(ImageExportGeometry)Call(window,"ExportGeometry",MapImageFrame.Map,32);
                var timer=Stopwatch.StartNew();
                string output=P(name+(png?".png":".jpg"));
                new ExportDestination(output,false).Write(file=>Call(window,"WriteMapImage",file,geometry,png,true));
                timer.Stop();
                long peak=Process.GetCurrentProcess().PeakWorkingSet64;
                using(var image=new Bitmap(output))
                {
                    Check(image.Size==geometry.Size&&image.GetPixel(image.Width/2,image.Height/2).A==255,"Invalid exported pixels");
                    Console.WriteLine("{0}: 32 px; {1} x {2}; {3:F3} s; {4} bytes; peak working set {5:F1} MiB",
                        name,image.Width,image.Height,timer.Elapsed.TotalSeconds,new FileInfo(output).Length,peak/1048576.0);
                }
            }
        }

        static void Compat()
        {
            var versions=new[]{"0.13.4","0.13.5","0.13.6","0.14.1","0.15.0"};
            foreach(var version in versions)
            {
                string original=P(Path.Combine("legacy-"+version,"original.hexmap"));
                var map=MainWindow.ReadProjectData(original);
                Check(map.LastSavedAppVersion==version,"Original version differs: "+map.LastSavedAppVersion);
                Check(map.Cells[0].RichDescription!=null&&map.Cells[0].Texture!=null&&map.Cells[0].IconId!=null&&
                    map.Cells[1].Fog&&map.Cells[2].Darkness&&map.Objects.Count==1&&map.Background!=null&&map.Ink.Count==1&&
                    map.Presets.Single().Terrains[0].Variants[0].Weight==(version=="0.13.4"?1:39),"Source map missed representative features");
                string hash=ProjectHash(original),copy=P(version+".hexmap");
                MainWindow.WriteProjectData(map,copy,false);
                var after=MainWindow.ReadProjectData(copy);
                Check(after.FormatVersion==12&&Json(map.Cells)==Json(after.Cells)&&Json(map.Ink)==Json(after.Ink)&&Json(map.Background)==Json(after.Background)&&
                    Json(map.Objects)==Json(after.Objects)&&Json(map.DarkPalette)==Json(after.DarkPalette)&&Json(map.FogPalette)==Json(after.FogPalette)&&Json(map.Presets)==Json(after.Presets)&&
                    ProjectHash(original)==hash,"Copy changed stored model");
                Console.WriteLine("{0}: Map12, terrain/icon/background, rich image, masks and object; terrain weight {1}",version,map.Presets.Single().Terrains[0].Variants[0].Weight);
            }
        }
        [STAThread]static int Main(string[] args)
        {
            try
            {
                Application.EnableVisualStyles();
                switch(args[0])
                {
                    case "library":LibraryCase();break;
                    case "exports":Exports();break;
                    case "compat":Compat();break;
                    case "eraser":Eraser();break;
                    default:Raster(args[0]);break;
                }
                Console.WriteLine(args[0]+" PASS");return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
