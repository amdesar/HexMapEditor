using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace HexMapEditor.Tests
{
    static class Patch0150PanelTests
    {
        const BindingFlags Instance=BindingFlags.Instance|BindingFlags.NonPublic;
        static FieldInfo Field(string name){return typeof(MainWindow).GetField(name,Instance);}
        static object Call(MainWindow window,string name,params object[] args)
        { return typeof(MainWindow).GetMethods(Instance).Single(m=>m.Name==name&&m.GetParameters().Length==args.Length).Invoke(window,args); }
        static void Check(bool success,string detail){if(!success)throw new InvalidOperationException(detail);}

        [STAThread]static int Main(string[] args)
        {
            try
            {
                Application.EnableVisualStyles();
                var map=MainWindow.ReadProjectData(args[0]);
                using(var window=new MainWindow(map,null,false,null))
                {
                    window.Show();
                    var right=(Control)Field("right").GetValue(window);
                    var canvas=(Control)Field("canvas").GetValue(window);
                    var editor=(RichNoteEditor)Field("cellDescription").GetValue(window);
                    var selected=(HashSet<string>)Field("selectedObjects").GetValue(window);
                    foreach(var view in new[]{"heks","obiekt","grupa"})
                    {
                        selected.Clear();Field("selected").SetValue(window,-1);Field("selectedGroupId").SetValue(window,null);
                        if(view=="heks")Field("selected").SetValue(window,map.Cells.FindIndex(c=>c.Name=="Żółw pod panelem"));
                        if(view=="obiekt")selected.Add(map.Objects[0].Id);
                        if(view=="grupa")
                        {
                            selected.UnionWith(map.Groups[0].Members);
                            Field("selectedGroupId").SetValue(window,map.Groups[0].Id);
                        }
                        Field("rightPanelOpen").SetValue(window,true);Call(window,"UpdateUI");
                        Call(window,"SetRightWidth",520);
                        string before=editor.ContentJson;
                        if(view=="heks")editor.Box.Focus();
                        bool hadFocus=editor.Box.IsKeyboardFocusWithin;
                        var heading=(Control)Field(view=="heks"?"hexDetailName":view=="obiekt"?"objectName":"groupName").GetValue(window);
                        int paints=0,canvasPaints=0,gripPaints=0;
                        PaintEventHandler rightPaint=(s,e)=>paints++;
                        PaintEventHandler canvasPaint=(s,e)=>canvasPaints++;
                        PaintEventHandler edgePaint=(s,e)=>gripPaints++;
                        heading.Paint+=rightPaint;canvas.Paint+=canvasPaint;
                        var grip=(Control)Field("rightResizeGrip").GetValue(window);
                        var toggle=(Control)Field("rightToggle").GetValue(window);
                        toggle.Paint+=edgePaint;
                        int origin=grip.PointToScreen(new Point(3,10)).X;
                        int initial=right.Width;
                        Call(window,"BeginRightResize",origin);
                        foreach(int delta in new[]{-1,-3,-5,-11,-165,75,77,80,900,-280,-282,0})
                        {
                            Call(window,"MoveRightResize",origin+delta);
                            int expected=(int)Call(window,"ClampRightWidth",initial-delta);
                            Check(right.Width==expected&&right.Right==window.ClientSize.Width&&right.Visible&&grip.Visible,
                                "Geometry moved or became hidden during "+view);
                            Check(view!="heks"||editor.ContentJson==before&&(!hadFocus||editor.Box.IsKeyboardFocusWithin),
                                "Description text or keyboard focus changed during resize");
                        }
                        var final=right.Bounds;Call(window,"EndRightResize");
                        Check(right.Bounds==final,"Resize moved after release");
                        heading.Paint-=rightPaint;canvas.Paint-=canvasPaint;toggle.Paint-=edgePaint;
                        Console.WriteLine("{0}: heading Paint={1}, canvas Paint={2}, edge Paint={3}, WPF focus={4}",
                            view,paints,canvasPaints,gripPaints,hadFocus);
                    }
                    Console.WriteLine("panel PASS");
                }
                return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
