using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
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
        static void Profile(MapData map,bool near,bool fog,bool dark)
        {
            using(var window=new MainWindow(map,null,false,null))
            using(var timer=new Timer{Interval=16})
            {
                var mover=map.Objects[0];var initial=new PointF(mover.X,mover.Y);
                var oldFog=map.Cells.Select(cell=>cell.Fog).ToArray();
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
                        if(n==100)
                        {
                            timer.Stop();
                            Method("FinishObjectGesture",1).Invoke(window,new object[]{true});
                            var final=map.Objects[0];
                            var target=new PointF(initial.X+(point.X-start.X)/zoom,initial.Y+(point.Y-start.Y)/zoom);
                            if(Math.Abs(final.X-target.X)>.01||Math.Abs(final.Y-target.Y)>.01)
                                throw new InvalidOperationException("Object missed its destination: "+final.X+","+final.Y+" vs "+target);
                            var result=map.Cells.Select(cell=>cell.Fog).ToArray();
                            string signature=GraphicSources.Id(result.Select(v=>v?(byte)1:(byte)0).ToArray()).Substring(0,12);
                            if(!result.Where((value,i)=>value!=oldFog[i]).Any())
                                throw new InvalidOperationException("Moving object did not reveal the route.");
                            if(!(bool)Method("TryHistory",2).Invoke(window,new object[]{false,null})||
                                map.Objects[0].X!=initial.X||!map.Cells.Select(c=>c.Fog).SequenceEqual(oldFog)||
                                !(bool)Method("TryHistory",2).Invoke(window,new object[]{true,null})||
                                !map.Cells.Select(c=>c.Fog).SequenceEqual(result))
                                throw new InvalidOperationException("Undo/Redo changed the reveal result.");
                            Console.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}",near?"near":"wide",fog?1:0,dark?1:0,
                                expected,painted,gaps.Count,Stats(gaps),Stats(moveCosts),signature,Number(zoom));
                            Field("ConfirmUnsavedForTest").SetValue(window,new Func<DialogResult>(()=>DialogResult.No));
                            window.Close();return;
                        }
                        n++;
                        double t=n/100.0;
                        point=new Point(start.X+(int)Math.Round((160*t+12*Math.Sin(t*10))*zoom),
                            start.Y+ (int)Math.Round((100*Math.Sin(t*5)+140*t)*zoom));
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
                if(args[0]=="fixture")
                {
                    File.WriteAllBytes(Path.Combine(Root,"Profil 0150.hexmap"),MainWindow.PrepareProjectBytes(Board()));
                    return 0;
                }
                Console.WriteLine("view,fog,dark,hexes,lastPaint,intervals,median,p95,max,moveMedian,moveP95,moveMax,reveal,zoom");
                if(args[0]=="single"){Profile(Board(),false,true,true);return 0;}
                foreach(bool near in new[]{false,true})foreach(bool fog in new[]{true,false})foreach(bool dark in new[]{true,false})
                    Profile(Board(),near,fog,dark);
                return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
