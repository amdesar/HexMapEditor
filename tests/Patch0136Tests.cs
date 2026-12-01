using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace HexMapEditor.Tests
{
    internal static class Patch0136Tests
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
        static void Check(bool success,string detail){if(!success)throw new InvalidOperationException(detail);}
        static T Get<T>(object instance,string member){return (T)instance.GetType().GetField(member,Private).GetValue(instance);}
        static void Set(object instance,string member,object value){instance.GetType().GetField(member,Private).SetValue(instance,value);}
        static object Call(object instance,string member,params object[] args)
        { return instance.GetType().GetMethods(Private).Single(m=>m.Name==member&&m.GetParameters().Length==args.Length).Invoke(instance,args); }
        static string Json(object value){return MapLogic.Serializer().Serialize(value);}
        static GraphicSource Source(Color color)
        {
            using(var bitmap=new Bitmap(48,32))using(var stream=new MemoryStream())
            {using(var g=Graphics.FromImage(bitmap)){g.Clear(color);g.FillEllipse(Brushes.Goldenrod,4,8,25,10);}bitmap.Save(stream,ImageFormat.Png);return GraphicSources.Import(stream.ToArray());}
        }
        static string Fixture(string folder,string name)
        {
            Directory.CreateDirectory(folder);
            var source=Source(Color.Teal);
            var first=new GraphicDefinition{Source=source,Name="Kadr podstawowy"};first.Seal();
            var second=first.Copy();second.Name="Kadr obrócony";CropMath.Rotate(second,false,35);second.Seal();
            var preset=PresetCatalog.Default();preset.Id="fixture-embedded";preset.Name="Domyślny Kopia";
            preset.Icons.Clear();preset.Objects.Clear();
            FillRules.SetPool(preset.Terrains[0],new List<FillVariant>{new FillVariant{Id="fixture-preset",Graphic=first,GraphicId=first.Id,Weight=77}});
            var map=MainWindow.CreateProjectData(5,4,"PointyTop","Próba 0.13.6",preset);
            MapLogic.ApplyTerrain(map.Cells[0],preset.Terrains[0]);
            map.Cells[0].Name="Próba heksa";map.Cells[0].Description="Treść opisu";
            var asset=IconAssets.FromPng(source,"Próba PNG");map.IconAssets.Add(asset);
            map.Cells[0].IconId=asset.Id;map.Cells[0].IconEntryId="fixture-icon";map.Cells[0].IconName="Ikona z mapy";
            var pose=BrushGeometry.Center(map,1,1);
            map.Objects.Add(new MapObject{TemplateId="fixture",AssetId=asset.Id,Name="Obiekt z mapy",X=pose.X,Y=pose.Y});
            map.FogPalette.Add(new FillVariant{Id="fixture-fog",Graphic=second,GraphicId=second.Id,Weight=8});
            map.DarkPalette.Add(new FillVariant{Id="fixture-dark",Graphic=first,GraphicId=first.Id,Weight=9});
            map.Background=new MapBackground{Source=source,SourceId=source.Id,Opacity=63,Blur=4,Left=.2,Width=.6};
            string path=Path.Combine(folder,name+".hexmap");MainWindow.WriteProjectData(map,path,false);return path;
        }
        static string Snapshot(string directory)
        {
            if(!Directory.Exists(directory))return "";
            var dirs=Directory.GetDirectories(directory,"*",SearchOption.AllDirectories).OrderBy(path=>path);
            var files=Directory.GetFiles(directory,"*",SearchOption.AllDirectories).OrderBy(path=>path).Select(path=>path+":"+GraphicSources.Id(File.ReadAllBytes(path)));
            return String.Join("\n",dirs.Concat(files));
        }
        static void GraphicsCase()
        {
            string path=Fixture(Path.Combine(Root,"maps"),"Mapa z grafikami");
            string second=Fixture(Path.Combine(Root,"maps","other"),"Mapa z grafikami");
            var model=MainWindow.ReadProjectData(path);string before=Json(model);
            var firstMap=new OpenMapGraphics("A",model);var secondMap=new OpenMapGraphics("B",MainWindow.ReadProjectData(second));
            Check(firstMap.Entries.Count==5&&firstMap.Entries.Count(e=>e.Category==ImportCategory.Terrains)==2,"Map categories or distinct crops lost");
            Check(firstMap.Entries.Any(e=>e.Origins.Contains("Pula ograniczenia widoczności"))&&firstMap.Entries.Any(e=>e.Origins.Contains("Pula mgły")),"Mask assets absent");
            Check(firstMap.Entries.Count(e=>e.SourceDescription=="Gotowy obraz")==2,"Map PNG presented as recovered original");
            string root=Path.Combine(Root,"Library");string start=Snapshot(root);
            using(var dialog=new MapGraphicImportDialog(new[]{firstMap,secondMap},1,root))
            {
                var maps=Get<CheckedListBox>(dialog,"sources");Check(maps.CheckedIndices.Count==1&&maps.CheckedIndices[0]==1,"Active map is not checked");
                Check(Get<TabControl>(dialog,"categories").TabPages.Count==4,"Wrong category count");
            }
            Check(Snapshot(root)==start,"Opening and canceling import wrote Library");
            var importer=new MapGraphicImport(root);
            var attempt=importer.Save(firstMap.Entries.Concat(secondMap.Entries));
            Check(attempt.Count(m=>m.StartsWith("Dodano"))==5&&attempt.Count(m=>m.StartsWith("Pominięto"))==5,String.Join("\n",attempt));
            var old=Snapshot(root);
            Check(importer.Save(firstMap.Entries).All(m=>m.StartsWith("Pominięto"))&&Snapshot(root)==old,"Repeat import modified the catalog");
            Check(before==Json(model)&&MainWindow.ReadProjectData(path).FogPalette[1].Weight==8,"Import touched the map or weight");
            string warning;var terrainDir=MapGraphicImport.GraphicCatalogPath(root,ImportCategory.Terrains);
            var output=TerrainGraphicLibrary.Load(terrainDir,out warning);
            Check(output.Count==2&&output[0].SourceFile==output[1].SourceFile&&output.Any(t=>t.Asset.Pointy.Angle==35),"Terrain file/crop roundtrip");
            Check(File.ReadAllBytes(Path.Combine(terrainDir,output[0].SourceFile)).SequenceEqual(Convert.FromBase64String(model.FogPalette[1].Graphic.Source.Data)),"Original bytes changed");
            var backgrounds=BackgroundLibrary.Load(MapGraphicImport.GraphicCatalogPath(root,ImportCategory.Backgrounds),out warning);
            Check(backgrounds.Single().Settings.Blur==4&&backgrounds[0].Settings.Opacity==63&&backgrounds[0].Settings.Left==.2,"Background settings lost");
            string blocked=Path.Combine(Root,"Blocked"),blockedDir=MapGraphicImport.GraphicCatalogPath(blocked,ImportCategory.Backgrounds);
            Directory.CreateDirectory(blockedDir);File.WriteAllText(Path.Combine(blockedDir,"Metadata"),"plik blokujący katalog");
            Check(new MapGraphicImport(blocked).Save(firstMap.Entries.Where(e=>e.Category==ImportCategory.Backgrounds)).Single().StartsWith("Błąd")&&
                !Directory.GetFiles(blockedDir,"*.json").Any(),"Failed write created a metadata record");
        }
        static void AuditCase()
        {
            string root=Path.Combine(Root,"AuditLibrary");
            string icons=Path.Combine(root,"Icons"),meta=Path.Combine(icons,"Metadata"),sources=Path.Combine(root,"Sources");
            string objects=Path.Combine(root,"Objects");
            foreach(string path in new[]{meta,sources,objects})Directory.CreateDirectory(path);
            var pixels=Source(Color.MediumPurple);
            string original=Path.Combine(icons,"Wspólny-original.png"),free=Path.Combine(icons,"Luźny-original.png"),legacy=Path.Combine(sources,pixels.Id+".png");
            foreach(string path in new[]{original,free,legacy})File.WriteAllBytes(path,Convert.FromBase64String(pixels.Data));
            var current=Json(new{IconFormatVersion=3,Id="shared1",Name="Kadr",SourceId=pixels.Id,SourceFile=Path.GetFileName(original)});
            File.WriteAllText(Path.Combine(meta,"icon-1.json"),current);
            File.WriteAllText(Path.Combine(icons,"icon-2.json"),current.Replace("shared1","shared2"));
            File.WriteAllText(Path.Combine(objects,"object-legacy.json"),Json(new{ObjectFormatVersion=2,Id="legacy",Name="Stary",SourceId=pixels.Id}));
            string before=Snapshot(root);var report=LibrarySourceAudit.Scan(root);
            Check(report.Warnings.Count==0&&report.References[original]==2&&report.References[legacy]==1&&report.WithoutReference.SequenceEqual(new[]{free}),report.Text());
            Check(before==Snapshot(root),"Report migrated or wrote metadata");
            File.WriteAllText(Path.Combine(meta,"icon-bad.json"),"niepoprawny JSON");before=Snapshot(root);report=LibrarySourceAudit.Scan(root);
            Check(report.References[original]==2&&report.WithoutReference.Count()==0&&report.Uncertain.SequenceEqual(new[]{free})&&report.Warnings.Count==1,report.Text());
            Check(before==Snapshot(root),"Report modified a library containing unreadable metadata");
        }
        static void WithEditor(string path,Action<MainWindow,MapData> action)
        {
            using(var window=new MainWindow(MainWindow.ReadProjectData(path),path))
            {
                Exception failure=null;
                window.Shown+=(s,e)=>window.BeginInvoke(new Action(()=>{
                    try{action(window,(MapData)Call(window,"get_map"));}
                    catch(Exception error){failure=error;}
                    finally{window.ConfirmPresetForTest=p=>DialogResult.No;window.ConfirmUnsavedForTest=()=>DialogResult.No;window.Close();}
                }));
                Application.Run(window);
                if(failure!=null)throw failure;
            }
        }
        static void PresetCase()
        {
            var stored=PresetCatalog.Default();stored.Id="library-copy";stored.Name="Domyślny Kopia";
            Directory.CreateDirectory(LibraryPaths.Presets);PresetCatalog.Write(stored,LibraryPaths.Presets,false);
            string path=Fixture(Path.Combine(Root,"maps"),"Kolizja");
            WithEditor(path,(window,map)=>{
                var preset=(TerrainPreset)Call(window,"ActivePreset");
                Check(preset.Id!=stored.Id,"The embedded palette was replaced by name alone");
                var owner=Get<object>(window,"activeDocument");var workspace=Get<object>(owner,"Panel");
                Check((string)Call(window,"SuggestPresetName",workspace,preset,LibraryPaths.Presets)=="Domyślny Kopia 2","Name suggestion did not account for Library collision");
                Check(MainWindow.FirstFreePresetName("Domyślny Kopia",new[]{"domyślny kopia","  Domyślny KOPIA 2  "})=="Domyślny Kopia 3","Name normalization");
                preset.Terrains[0].Variants[0].Weight=51;
                string before=Snapshot(LibraryPaths.Root);
                Func<bool> rejected=()=>!(bool)Call(window,"TrySaveWorkingPreset",LibraryPaths.Presets,true," DOMYŚLNY KOPIA ",null);
                Check(rejected()&&Snapshot(LibraryPaths.Root)==before&&preset.Name=="Domyślny Kopia","Manual collision changed Library or palette");
                Set(window,"leftCollapsed",true);Call(window,"PositionOverlays");
                map.Cells[0].Name="Niezapisana zmiana";Call(window,"MarkDirty");window.ConfirmUnsavedForTest=()=>DialogResult.No;
                window.ConfirmPresetForTest=p=>p.Id==preset.Id?DialogResult.Yes:DialogResult.No;
                window.SavePresetAllForTest=p=>!rejected();
                Check(!(bool)Call(window,"ReviewWindowExit",false),"Failed closing write did not cancel close");
                Call(window,"HidePresetReview");
                Check(ReferenceEquals(owner,Get<object>(window,"activeDocument"))&&Get<bool>(window,"leftCollapsed")&&
                    ((TerrainPreset)Call(window,"ActivePreset")).Terrains[0].Variants[0].Weight==51,"Cancelled close lost the active card, panel state, or weights");
                Check(Snapshot(LibraryPaths.Root)==before,"Closing collision touched Library");
                Check((bool)Call(window,"TrySaveWorkingPreset",LibraryPaths.Presets,true,"Domyślny Kopia 2",null),"Retry under suggested name failed");
            });
        }
        static void EraserCase()
        {
            string path=Fixture(Path.Combine(Root,"maps"),"Gumka");
            WithEditor(path,(window,map)=>{
                Set(window,"scale",1f);Set(window,"pan",new PointF(80,100));Set(window,"inkToolSize",80f);
                var point=new Point(80,100);
                var first=map.Cells[0];first.Fog=true;
                map.Ink.Add(new InkStroke{Width=7,Points=new List<InkPoint>{new InkPoint(new PointF(-15,0)),new InkPoint(new PointF(15,0))}});
                var obj=map.Objects[0];obj.X=obj.Y=0;
                Call(window,"CaptureSavedState");string before=Json(map);
                Action begin=()=>{
                    Set(window,"eraserTargets",EraserTargets.Terrain|EraserTargets.Name|EraserTargets.Description|EraserTargets.Icons|EraserTargets.Fog|EraserTargets.Objects|EraserTargets.Ink);
                    Set(window,"gestureTool",EditorTool.Eraser);Set(window,"gestureButton",MouseButtons.Left);
                    Call(window,"BeginInk",new MouseEventArgs(MouseButtons.Left,1,point.X,point.Y,0));
                };
                begin();var projected=(CellData)Call(window,"EraserDrawingCell",0);
                Check(Json(map)==before&&MapLogic.IsUnpainted(projected)&&projected.Name==""&&projected.Description==""&&projected.IconId==null&&!projected.Fog,"Model or layer preview invalid before mouse-up");
                Check((bool)Call(window,"EraserDrawingObject",obj)&&!(bool)Call(window,"AutoSafe"),"Projected fog affected object eligibility or allowed autosave");
                Call(window,"EndCanvasGesture",false);Check(Json(map)==before&&ReferenceEquals(Call(window,"EraserDrawingCell",0),first),"Cancel left a preview or changes");
                using(var gate=new ManualResetEventSlim())
                {
                    var worker=window.RunInkWork;window.RunInkWork=(work,token)=>{gate.Wait(token);return worker(work,token);};
                    begin();Call(window,"EndCanvasGesture",true);
                    Check(Json(map)==before&&!((CellData)Call(window,"EraserDrawingCell",0)).Fog&&!(bool)Call(window,"AutoSafe"),"Mouse-up flashed old layers or saved the preview");
                    gate.Set();WaitFor(window);
                    Check(!first.Fog&&first.IconId==null&&map.Objects.Count==1&&map.Ink.Count==0,"Committed gesture diverged from preview");
                }
                Check((bool)Call(window,"TryHistory",false,null)&&Json(map)==before,"A single Undo did not restore the entire gesture");
            });
        }
        static void WaitFor(MainWindow window)
        {
            DateTime end=DateTime.UtcNow.AddSeconds(5);
            while((bool)Call(window,"get_InkCommitBusy")&&DateTime.UtcNow<end){Application.DoEvents();Thread.Sleep(10);}
            Check(!(bool)Call(window,"get_InkCommitBusy"),"Ink worker timeout");
        }
        static void ControlsCase()
        {
            string path=Fixture(Path.Combine(Root,"maps"),"Widok");
            WithEditor(path,(window,map)=>{
                var buttons=Get<Dictionary<EditorTool,Button>>(window,"toolButtons");
                foreach(var tool in new[]{EditorTool.FogBrush,EditorTool.FogBucket,EditorTool.DarkBrush,EditorTool.DarkBucket})
                {
                    var menu=buttons[tool].ContextMenuStrip;
                    Check(menu.Renderer is FitMenuRenderer&&!menu.ShowImageMargin&&!menu.ShowCheckMargin&&menu.Items.Count==1,"Wrong appearance menu");
                }
                using(var tool=new AppearancePoolDialog("Wagi",null,map.FogPalette,true,false,"Zastosuj"))
                {
                    var tiles=Get<FlowLayoutPanel>(tool,"tiles");
                    var tile=tiles.Controls.OfType<Panel>().Last();var preview=tile.Controls.OfType<TerrainChoiceButton>().Single();
                    Check(preview.WeightCaption.StartsWith("×8")&&preview.FillImage!=null&&preview.FlatAppearance.BorderColor==Color.WhiteSmoke&&
                        preview.Dock==DockStyle.Fill&&!tile.Controls.OfType<Label>().Any(),"Weight caption displaced the artwork or border");
                }
            });
        }
        [STAThread]static int Main(string[] args)
        {
            try
            {
                Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
                switch(args.Single())
                {
                    case "graphics":GraphicsCase();break;
                    case "audit":AuditCase();break;
                    case "preset":PresetCase();break;
                    case "eraser":EraserCase();break;
                    case "controls":ControlsCase();break;
                    default:throw new ArgumentException("Unknown Case.");
                }
                Console.WriteLine(args[0]+" PASS");return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
