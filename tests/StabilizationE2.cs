using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace HexMapEditor.Tests
{
    static class StabilizationE2
    {
        static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
        const BindingFlags Instance=BindingFlags.Instance|BindingFlags.NonPublic;

        static void Check(bool success,string detail)
        {
            if(!success)throw new InvalidOperationException(detail);
        }

        static T Get<T>(MainWindow window,string name)
        { return (T)typeof(MainWindow).GetField(name,Instance).GetValue(window); }

        static void Set(MainWindow window,string name,object value)
        { typeof(MainWindow).GetField(name,Instance).SetValue(window,value); }

        static bool Dirty(MainWindow window)
        { return (bool)typeof(MainWindow).GetProperty("dirty",Instance).GetValue(window,null); }

        static object Call(MainWindow window,string name,params object[] args)
        {
            return typeof(MainWindow).GetMethods(Instance)
                .Single(m=>m.Name==name&&m.GetParameters().Length==args.Length).Invoke(window,args);
        }

        static Point Screen(MainWindow window,PointF world)
        {
            var pan=Get<PointF>(window,"pan");
            var scale=Get<float>(window,"scale");
            return Point.Round(new PointF(world.X*scale+pan.X,world.Y*scale+pan.Y));
        }

        static void Gesture(MainWindow window,params Point[] route)
        {
            var canvas=Get<Control>(window,"canvas");
            Check(route.All(p=>canvas.ClientRectangle.Contains(p)),"Test route outside the canvas.");
            Action<string,Point> mouse=(name,p)=>Call(window,name,canvas,new MouseEventArgs(MouseButtons.Left,1,p.X,p.Y,0));
            mouse("CanvasMouseDown",route[0]);
            foreach(var p in route.Skip(1))mouse("CanvasMouseMove",p);
            mouse("CanvasMouseUp",route.Last());
        }

        static string Snapshot(MapData map)
        {
            return MapLogic.Serializer().Serialize(new{map.Cells,map.Objects,map.Groups,map.Ink});
        }

        static string Capture(MapData map,string label)
        {
            var state=Snapshot(map);
            File.WriteAllText(Path.Combine(Root,label+".json"),state);
            return state;
        }

        static void CheckHistory(MainWindow window,MapData map,IList<string> expected)
        {
            for(int i=expected.Count-2;i>=0;i--)
            {
                var args=new object[]{false,null};
                Check((bool)Call(window,"TryHistory",args),"Missing Undo for step "+(i+1)+": "+args[1]);
                Check(Capture(map,"undo-"+(i+1))==expected[i],"Undo diverged at step "+(i+1));
            }
            Check(!Dirty(window),"Reverting all edits must restore the saved state.");
            for(int i=1;i<expected.Count;i++)
            {
                var args=new object[]{true,null};
                Check((bool)Call(window,"TryHistory",args),"Missing Redo for step "+i+": "+args[1]);
                Check(Capture(map,"redo-"+i)==expected[i],"Redo diverged at step "+i);
            }
            Check(Dirty(window),"Reapplying changes must mark the document dirty.");
            Console.WriteLine("Undo/Redo content PASS: "+(expected.Count-1)+" ordered steps");
        }

        static void SaveCopy(MainWindow window,MapData map,string input,string inputHash)
        {
            string copy=Path.Combine(LibraryPaths.Hexmaps,"E2 copy.hexmap");
            var args=new object[]{copy,false,null};
            Check((bool)Call(window,"TrySaveTo",args),"Save As failed: "+args[2]);
            Check(!Dirty(window),"Successful save left the document dirty.");
            var reread=MainWindow.ReadProjectData(copy);
            Check(Capture(reread,"copy-read")==Snapshot(map),"Copy lost the final state.");
            Check(reread.LastSavedAppVersion==MainWindow.Version&&reread.FormatVersion==12,"Wrong version metadata.");
            Check(GraphicSources.Id(File.ReadAllBytes(input))==inputHash,"Save As modified the source.");
            Console.WriteLine("Save As and read PASS; unchanged source "+inputHash);
        }

        static MapData Board(bool ink)
        {
            var preset=PresetCatalog.Default();
            var map=MainWindow.CreateProjectData(10,8,"PointyTop","E2 "+(ink?"ink":"edits"),preset);
            if(ink)return map;
            for(int i=0;i<map.Cells.Count;i++)
            {
                var terrain=preset.Terrains[i%map.Columns==4?2:1];
                MapLogic.ApplyTerrain(map.Cells[i],terrain,terrain.Variants[0]);
            }
            var template=preset.Objects[0];
            map.IconAssets.Add(template.Asset);
            foreach(int col in new[]{2,5,8})
            {
                var p=BrushGeometry.Center(map,col,5);
                map.Objects.Add(new MapObject{Id="object-"+col,Name="Unit "+col,AssetId=template.AssetId,
                    TemplateId=template.Id,X=p.X,Y=p.Y,Size=24});
            }
            return map;
        }

        static void Edits(MainWindow window,MapData map,List<string> states)
        {
            Action<string> step=(label)=>{
                var next=Capture(map,label);
                Check(next!=states.Last(),label+" produced no change.");
                states.Add(next);
                Console.WriteLine(label+" PASS");
            };
            Func<int,int,Point> hex=(c,r)=>Screen(window,BrushGeometry.Center(map,c,r));
            var terrains=map.Presets.Single(p=>p.Id==map.ActivePresetId).Terrains;
            int brushCell=map.Columns+1;

            Call(window,"SelectTool",EditorTool.Select);
            Gesture(window,hex(1,1));
            Check(Get<int>(window,"selected")==brushCell,"Hex not selected by canvas gesture.");
            Call(window,"RenameSelectedHex","Wzgórze E2");
            Check(map.Cells[brushCell].Name=="Wzgórze E2","Wrong hex edited.");
            step("01-hex-name");

            Call(window,"SelectTerrain",terrains[2].TerrainId);
            Call(window,"SelectTool",EditorTool.Brush);
            Gesture(window,hex(1,1));
            Check(map.Cells[brushCell].TerrainId==terrains[2].TerrainId&&
                map.Cells.Count(c=>c.TerrainId==terrains[2].TerrainId)==map.Rows+1,"Brush painted outside its point stamp.");
            step("02-brush");

            Call(window,"SelectTerrain",terrains[3].TerrainId);
            Call(window,"SelectTool",EditorTool.Bucket);
            Gesture(window,hex(0,0));
            for(int i=0;i<map.Cells.Count;i++)
            {
                int col=i%map.Columns;
                var expected=terrains[col==4||i==brushCell?2:col<4?3:1];
                Check(map.Cells[i].TerrainId==expected.TerrainId,"Bucket crossed a terrain boundary at "+i);
            }
            step("03-bucket");

            Call(window,"SelectTool",EditorTool.RectangleSelect);
            Gesture(window,hex(1,4),hex(6,6));
            var selected=Get<HashSet<string>>(window,"selectedObjects");
            Check(selected.SetEquals(new[]{"object-2","object-5"}),"Area selection picked the wrong instances.");
            Check(Snapshot(map)==states.Last(),"Selection changed map data.");
            Check((bool)Call(window,"CreateObjectGroup","E2 patrol"),"Could not group the selected instances.");
            Check(map.Groups.Single().Members.SequenceEqual(new[]{"object-2","object-5"}),"Wrong members joined group.");
            step("04-group");

            var positions=map.Objects.ToDictionary(o=>o.Id,o=>new PointF(o.X,o.Y));
            Call(window,"SelectTool",EditorTool.Hand);
            var begin=Screen(window,positions["object-2"]);
            Gesture(window,begin,new Point(begin.X+40,begin.Y+18));
            foreach(var obj in map.Objects)
            {
                var prior=positions[obj.Id];
                var shift=obj.Id=="object-8"?Point.Empty:new Point(40,18);
                Check(Math.Abs(obj.X-prior.X-shift.X)<.001f&&Math.Abs(obj.Y-prior.Y-shift.Y)<.001f,"Hand moved wrong instance or delta: "+obj.Id);
            }
            step("05-group-move");

            var group=map.Groups.Single();
            Check((bool)Call(window,"DetachObjects",group.Id,group.Members.ToDictionary(id=>id,id=>(GroupProperty)0)),
                "Could not dissolve the group.");
            Check(map.Groups.Count==0&&map.Objects.Count==3,"Dissolving should preserve the objects.");
            step("06-dissolve");

            Call(window,"SelectTool",EditorTool.Select);
            var last=map.Objects.Single(o=>o.Id=="object-8");
            Gesture(window,Screen(window,new PointF(last.X,last.Y)));
            Check(selected.SetEquals(new[]{last.Id}),"Selecting the individual object failed.");
            Check(!(bool)Call(window,"DeleteObjectsAfterConfirmation",new Func<string,bool>(message=>false))&&
                Snapshot(map)==states.Last(),"Canceling deletion changed the map.");
            Check((bool)Call(window,"DeleteObjectsAfterConfirmation",new Func<string,bool>(message=>message.Contains(last.Name))),
                "Deletion did not identify the selected instance.");
            Check(map.Objects.Select(o=>o.Id).SequenceEqual(new[]{"object-2","object-5"}),"Deletion changed the wrong instances.");
            step("07-delete");
        }

        static void CheckRenderedInk(MapData map,bool cut,string name)
        {
            using(var bitmap=new Bitmap(400,220,PixelFormat.Format32bppPArgb))
            using(var g=Graphics.FromImage(bitmap))
            {
                g.SmoothingMode=SmoothingMode.AntiAlias;
                InkLayerRenderer.Draw(g,map.Ink,null,new Rectangle(Point.Empty,bitmap.Size));
                Check(bitmap.GetPixel(88,100).A>0&&bitmap.GetPixel(240,100).A>0,"Stroke ends lost: "+name);
                Check((bitmap.GetPixel(160,100).A==0)==cut,"Wrong center coverage: "+name);
                bitmap.Save(Path.Combine(Root,name+".png"),ImageFormat.Png);
            }
        }

        static void Run(bool ink)
        {
            string input=Path.Combine(LibraryPaths.Hexmaps,"E2 input.hexmap");
            MainWindow.WriteProjectData(Board(ink),input,false);
            string inputHash=GraphicSources.Id(File.ReadAllBytes(input));
            var map=MainWindow.ReadProjectData(input);
            using(var window=new MainWindow(map,input,false,null))
            using(var wait=new Timer{Interval=15})
            {
                var states=new List<string>();
                var clock=new Stopwatch();
                Exception failure=null;
                Action finish=()=>{
                    CheckHistory(window,map,states);
                    SaveCopy(window,map,input,inputHash);
                    window.Close();
                };
                window.ClientSize=new Size(1240,880);
                window.Shown+=(s,e)=>window.BeginInvoke(new Action(()=>{
                    try
                    {
                        Set(window,"scale",1f);
                        Set(window,"pan",new PointF(35,40));
                        states.Add(Capture(map,"00-input"));
                        if(!ink){Edits(window,map,states);finish();return;}
                        Call(window,"SelectTool",EditorTool.Stylus);
                        Gesture(window,new Point(115,140),new Point(195,140),new Point(285,140));
                        Check(map.Ink.Count==1,"Stylus did not produce one stroke.");
                        CheckRenderedInk(map,false,"stroke");
                        states.Add(Capture(map,"01-stroke"));

                        Call(window,"SelectTool",EditorTool.Eraser);
                        Gesture(window,new Point(195,125),new Point(195,155));
                        clock.Start();
                        wait.Start();
                    }
                    catch(Exception ex){failure=ex;window.Dispose();}
                }));
                wait.Tick+=(s,e)=>{
                    try
                    {
                        Check(clock.ElapsedMilliseconds<8000,"Eraser commit timed out.");
                        if(Get<object>(window,"pendingInk")!=null)return;
                        wait.Stop();
                        CheckRenderedInk(map,true,"erased");
                        states.Add(Capture(map,"02-erased"));
                        Check(states[2]!=states[1],"Eraser did not change persisted geometry.");
                        finish();
                        CheckRenderedInk(MainWindow.ReadProjectData(Path.Combine(LibraryPaths.Hexmaps,"E2 copy.hexmap")),
                            true,"copy-render");
                    }
                    catch(Exception ex){failure=ex;wait.Stop();window.Dispose();}
                };
                Application.Run(window);
                if(failure!=null)throw failure;
            }
        }

        [STAThread] static int Main(string[] args)
        {
            try
            {
                Check(args.Length==1&&(args[0]=="edits"||args[0]=="ink"),"Select one E2 case.");
                Check(MainWindow.Version=="0.15.1","Wrong baseline.");
                Check(!AppStorage.Current.Installed&&AppStorage.Current.DataRoot.TrimEnd('\\')==Root.TrimEnd('\\')&&
                    LibraryPaths.Root==Path.Combine(Root,"Library"),"Test is outside its isolated Portable.");
                LibraryPaths.EnsureDirectories();
                Console.WriteLine("Portable Library: "+LibraryPaths.Root);
                Application.EnableVisualStyles();
                Run(args[0]=="ink");
                Console.WriteLine(args[0]+" PASS");
                return 0;
            }
            catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
        }
    }
}
