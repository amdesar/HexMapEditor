using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace HexMapEditor.Tests
{
    static class Patch0150DragProfile
    {
        static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
        const BindingFlags Instance=BindingFlags.Instance|BindingFlags.NonPublic;
        static MethodInfo Method(string name,int count)
        { return typeof(MainWindow).GetMethods(Instance).Single(m=>m.Name==name&&m.GetParameters().Length==count); }
        static FieldInfo Field(string name){return typeof(MainWindow).GetField(name,Instance);}

        static MapData Board()
        {
            var preset=PresetCatalog.Default();
            var map=MainWindow.CreateProjectData(60,60,"PointyTop","Profil 0150",preset);
            for(int i=0;i<map.Cells.Count;i++)
            {
                var cell=map.Cells[i];
                var terrain=preset.Terrains[1+i%3];
                MapLogic.ApplyTerrain(cell,terrain,terrain.Variants[0]);
                cell.Fog=(i*17+i/60*11)%7<5;cell.Darkness=(i*19+i/60*13)%11<8;
            }
            var entry=StarterSets.Objects()[0];
            map.IconAssets.Add(entry.Asset);
            var center=BrushGeometry.Center(map,30,30);
            var mover=new MapObject{Id="mover",TemplateId=entry.Id,Name=entry.Name,AssetId=entry.Asset.Id,
                X=center.X,Y=center.Y,Size=36,RevealsFog=true,RevealRadius=4,LightEnabled=true,LightRadius=4,
                Side=map.ObjectStates.First(state=>state.CanReveal).Id};
            map.Objects.Add(mover);
            foreach(int i in ObjectGeometry.Reveal(map,mover,null))map.Cells[i].Fog=false;
            var other=StarterSets.Objects()[1];map.IconAssets.Add(other.Asset);
            for(int i=0;i<16;i++)
            {
                var p=BrushGeometry.Center(map,22+i%4*4,22+i/4*4);
                map.Objects.Add(new MapObject{Id="static-"+i,TemplateId=other.Id,Name=other.Name,AssetId=other.Asset.Id,X=p.X,Y=p.Y,Size=30});
            }
            var group=new ObjectGroup{Name="Grupa kontrolna",FrameEnabled=true,Members={map.Objects[1].Id,map.Objects[2].Id}};
            map.Groups.Add(group);
            map.Cells[31*60+32].Name="Żółw pod panelem";map.Cells[31*60+32].Description="Próbka edytora opisu.\r\nDrugi akapit.";
            map.Cells[31*60+32].Fog=false;map.Cells[31*60+32].Darkness=false;
            return map;
        }

        static string Number(double value){return value.ToString("0.00",CultureInfo.InvariantCulture);}
        static string Stats(List<double> values)
        {
            values.Sort();
            return String.Join(",",new[]{.5,.95,1}.Select(q=>Number(values[(int)Math.Ceiling(q*values.Count)-1])));
        }
        static void Cost()
        {
            var map=Board();
            using(var window=new MainWindow(map,null,false,null))
            using(var bitmap=new Bitmap(946,780))
            using(var graphics=Graphics.FromImage(bitmap))
            {
                var viewport=new Rectangle(0,0,bitmap.Width,bitmap.Height);
                var origin=new PointF(-235,-230);
                const float zoom=.6f;
                var measure=Method("DrawMapLayers",7);
                var move=Method("DrawObjects",4);
                move.Invoke(window,new object[]{graphics,origin,zoom,false});
                foreach(string part in new[]{"objects","all","without-objects"})
                {
                    if(part=="without-objects")Field("hideObjects").SetValue(window,true);
                    var times=new List<double>();
                    for(int i=0;i<5;i++)
                    {
                        var clock=Stopwatch.StartNew();
                        if(part=="objects")move.Invoke(window,new object[]{graphics,origin,zoom,false});
                        else measure.Invoke(window,new object[]{graphics,viewport,viewport,origin,zoom,false,null});
                        graphics.Flush();times.Add(clock.Elapsed.TotalMilliseconds);
                    }
                    Console.WriteLine(part+","+Stats(times));
                }
            }
        }
        static void ClipMasks()
        {
            foreach(var orientation in new[]{"PointyTop","FlatTop"})
            {
                var map=MainWindow.CreateProjectData(9,8,orientation,"Próba obrysu",PresetCatalog.Default());
                for(int i=0;i<map.Cells.Count;i++)
                {
                    map.Cells[i].Darkness=i%3==0;map.Cells[i].Fog=i%2==0;
                }
                using(var window=new MainWindow(map,null,false,null))
                using(var transform=new Matrix())
                foreach(bool fog in new[]{true,false})
                foreach(bool dark in new[]{true,false})
                {
                    Field("previewWithoutFog").SetValue(window,!fog);
                    Field("hideDarkness").SetValue(window,!dark);
                    foreach(var bounds in new[]{new RectangleF(-45,-20,85,69),new RectangleF(103,46,89,80),
                        new RectangleF(350,288,360,451),new RectangleF(-918,-65,51,81)})
                    using(var original=new Region())
                    using(var actual=(Region)Method("VisibleObjectRegion",2).Invoke(window,new object[]{bounds,false}))
                    {
                        for(int i=0;i<map.Cells.Count;i++)if(fog&&map.Cells[i].Fog||dark&&map.Cells[i].Darkness)
                            using(var hex=ObjectGeometry.Hex(map,BrushGeometry.Center(map,i%map.Columns,i/map.Columns),28.03f))
                                original.Exclude(hex);
                        original.Intersect(bounds);original.Xor(actual);
                        if(original.GetRegionScans(transform).Any(scan=>scan.Width>.001&&scan.Height>.001))
                            throw new InvalidOperationException("Mask clipping changed the old region.");
                    }
                }
            }
            Console.WriteLine("clip PASS");
        }
        static void Profile(MapData map,bool near,bool fog,bool dark)
        {
            using(var window=new MainWindow(map,null,false,null))
            using(var timer=new Timer{Interval=16})
            {
                // This timed sequence owns only synthetic movement. Clicking outside
                // the test form must not terminate the sequence halfway through.
                var deactivate=typeof(Form).GetFields(BindingFlags.Static|BindingFlags.NonPublic)
                    .Single(field=>field.Name.Replace("_","").ToLowerInvariant().Contains("deactivate")&&field.FieldType==typeof(object));
                var handlers=(EventHandlerList)typeof(Component).GetProperty("Events",Instance).GetValue(window,null);
                var key=deactivate.GetValue(null);
                if(handlers[key]!=null)handlers.RemoveHandler(key,handlers[key]);
                var mover=map.Objects[0];var initial=new PointF(mover.X,mover.Y);
                int samples=near&&fog!=dark?4:32;
                var oldFog=map.Cells.Select(cell=>cell.Fog).ToArray();
                var baseDark=map.Cells.Select(cell=>cell.Darkness).ToArray();
                var oldSight=LightGeometry.Coverage(map);
                var positions=new List<Point>(samples);
                var canvas=(Control)Field("canvas").GetValue(window);
                float zoom=0;
                int n=0,painted=0,expected=0;
                PointF lastPosition=initial;
                double last=0;
                var gaps=new List<double>();var moveCosts=new List<double>();
                var clock=Stopwatch.StartNew();
                Exception failure=null;
                Point start=Point.Empty,point=Point.Empty;
                var move=Method("ObjectMouseMove",1);
                canvas.Paint+=(s,e)=>{
                    var position=new PointF(mover.X,mover.Y);
                    if(n==0||position==lastPosition)return;
                    lastPosition=position;
                    double now=clock.Elapsed.TotalMilliseconds;
                    if(last!=0)gaps.Add(now-last);
                    last=now;painted++;
                };
                window.ClientSize=new Size(1240,880);
                window.Shown+=(s,e)=>window.BeginInvoke(new Action(()=>{
                    try
                    {
                        zoom=(float)Math.Sqrt(canvas.Width*(double)canvas.Height/((near?175:1000)*28*Math.Sqrt(3)*42));
                        start=new Point(canvas.Width/2,canvas.Height/2);
                        var origin=new PointF(start.X-initial.X*zoom,start.Y-initial.Y*zoom);
                        Field("scale").SetValue(window,zoom);Field("pan").SetValue(window,origin);
                        Field("previewWithoutFog").SetValue(window,!fog);Field("hideDarkness").SetValue(window,!dark);
                        Method("SelectTool",1).Invoke(window,new object[]{EditorTool.Hand});
                        Field("gestureTool").SetValue(window,EditorTool.Hand);
                        Field("dragOrigin").SetValue(window,start);
                        Method("BeginObjectMove",2).Invoke(window,new object[]{new[]{mover.Id},initial});
                        expected=map.Cells.Select((cell,index)=>BrushGeometry.Center(map,index%60,index/60))
                            .Count(p=>canvas.ClientRectangle.Contains((int)(origin.X+p.X*zoom),(int)(origin.Y+p.Y*zoom)));
                        canvas.Invalidate();canvas.Update();
                        timer.Start();
                    }
                    catch(Exception error){failure=error;window.Close();}
                }));
                timer.Tick+=(s,e)=>{
                    try
                    {
                        if(n==samples)
                        {
                            timer.Stop();
                            Method("FinishObjectGesture",1).Invoke(window,new object[]{true});
                            var final=map.Objects[0];
                            var target=new PointF(initial.X+(point.X-start.X)/zoom,initial.Y+(point.Y-start.Y)/zoom);
                            if(Math.Abs(final.X-target.X)>.01||Math.Abs(final.Y-target.Y)>.01)
                                throw new InvalidOperationException("Object missed its destination: "+final.X+","+final.Y+" vs "+target);
                            var result=map.Cells.Select(cell=>cell.Fog).ToArray();
                            string signature=GraphicSources.Id(result.Select(v=>v?(byte)1:(byte)0).ToArray()).Substring(0,12);
                            var expectedFog=(bool[])oldFog.Clone();
                            var checkMover=mover.Copy();
                            var previous=initial;
                            foreach(var visited in positions)
                            {
                                checkMover.X=initial.X+(visited.X-start.X)/zoom;
                                checkMover.Y=initial.Y+(visited.Y-start.Y)/zoom;
                                foreach(int cell in ObjectGeometry.Reveal(map,checkMover,previous))expectedFog[cell]=false;
                                previous=new PointF(checkMover.X,checkMover.Y);
                            }
                            if(result.SequenceEqual(oldFog)||!result.SequenceEqual(expectedFog))
                                throw new InvalidOperationException("Fog does not match the complete traveled route.");
                            var finalSight=LightGeometry.Coverage(map);
                            if(finalSight.SetEquals(oldSight))
                                throw new InvalidOperationException("The route does not distinguish starting and ending sight.");
                            var lit=Method("LitCells",0);
                            var masked=Method("CellMasked",1);
                            Action<bool[],HashSet<int>> verifyMasks=(expectedFogState,expectedSight)=>{
                                if(!((HashSet<int>)lit.Invoke(window,null)).SetEquals(expectedSight)||
                                    !map.Cells.Select(c=>c.Fog).SequenceEqual(expectedFogState)||
                                    !map.Cells.Select(c=>c.Darkness).SequenceEqual(baseDark)||
                                    Enumerable.Range(0,map.Cells.Count).Any(i=>(bool)masked.Invoke(window,new object[]{i})!=
                                        ((fog&&expectedFogState[i])||(dark&&baseDark[i]&&!expectedSight.Contains(i)))))
                                    throw new InvalidOperationException("Wrong effective masks, sight cache or base darkness.");
                            };
                            verifyMasks(result,finalSight);
                            if(!(bool)Method("TryHistory",2).Invoke(window,new object[]{false,null})||
                                new PointF(map.Objects[0].X,map.Objects[0].Y)!=initial)
                                throw new InvalidOperationException("Undo did not restore the starting position.");
                            verifyMasks(oldFog,oldSight);
                            if(!(bool)Method("TryHistory",2).Invoke(window,new object[]{true,null})||
                                new PointF(map.Objects[0].X,map.Objects[0].Y)!=new PointF(final.X,final.Y))
                                throw new InvalidOperationException("Redo did not restore the ending position.");
                            verifyMasks(result,finalSight);
                            Console.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}",near?"near":"wide",fog?1:0,dark?1:0,
                                expected,painted,gaps.Count,Stats(gaps),Stats(moveCosts),signature,Number(zoom));
                            Field("ConfirmUnsavedForTest").SetValue(window,new Func<DialogResult>(()=>DialogResult.No));
                            window.Close();return;
                        }
                        n++;
                        double t=(double)n/samples;
                        point=new Point(start.X+(int)Math.Round((160*t+12*Math.Sin(t*10))*zoom),
                            start.Y+ (int)Math.Round((100*Math.Sin(t*5)+140*t)*zoom));
                        positions.Add(point);
                        double before=clock.Elapsed.TotalMilliseconds;
                        move.Invoke(window,new object[]{new MouseEventArgs(MouseButtons.Left,0,point.X,point.Y,0)});
                        moveCosts.Add(clock.Elapsed.TotalMilliseconds-before);
                    }
                    catch(Exception error){failure=error;timer.Stop();window.Dispose();}
                };
                Application.Run(window);
                if(failure!=null)throw failure;
            }
        }

        [STAThread]static int Main(string[] args)
        {
            try
            {
                Application.EnableVisualStyles();
                if(args[0]=="cost"){Cost();return 0;}
                if(args[0]=="clip"){ClipMasks();return 0;}
                if(args[0]=="fixture")
                {
                    File.WriteAllBytes(Path.Combine(Root,"Profil 0150.hexmap"),MainWindow.PrepareProjectBytes(Board()));
                    return 0;
                }
                Console.WriteLine("view,fog,dark,hexes,lastPaint,intervals,median,p95,max,moveMedian,moveP95,moveMax,reveal,zoom");
                if(args[0]=="single"){Profile(Board(),false,true,true);return 0;}
                bool[] views=args.Length>1?new[]{args[1]=="near"}:new[]{false,true};
                foreach(bool near in views)foreach(bool fog in new[]{true,false})foreach(bool dark in new[]{true,false})
                    if(args.Length<3||args[2]!="control"||!(fog&&dark))Profile(Board(),near,fog,dark);
                return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
