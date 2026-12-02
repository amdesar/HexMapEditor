using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace HexMapEditor.Tests
{
    static class Patch0151StartupProfile
    {
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        static double Now { get { return Stopwatch.GetTimestamp() * 1000.0 / Stopwatch.Frequency; } }

        static Control[] Descendants(Control root)
        {
            return root.Controls.Cast<Control>().SelectMany(c => new[] {c}.Concat(Descendants(c))).ToArray();
        }

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var mode = args[0];
            var path = Path.GetFullPath(args[1]);
            LibraryPaths.EnsureDirectories();
            if (mode == "seed")
            {
                var map = MainWindow.CreateProjectData(60, 60, "PointyTop", "Powitanie", PresetCatalog.Default());
                for (int i = 0; i < map.Cells.Count; i++)
                {
                    MapLogic.ApplyTerrain(map.Cells[i], map.Presets[0].Terrains[i % 4]);
                    map.Cells[i].Fog = i % 3 == 0;
                    map.Cells[i].Darkness = i % 2 == 0;
                }
                MainWindow.WriteProjectData(map, path, false);
                RecentProjects.Shared.Touch(path);
                return;
            }

            var processStart = Process.GetCurrentProcess().StartTime.ToUniversalTime();
            double launch = Now - (DateTime.UtcNow - processStart).TotalMilliseconds;
            double start = launch, queued = 0, construct = 0, shell = 0, library = 0, made = 0, editorReady = 0;
            double welcome = 0, note = 0, noteStart = 0, paintAt = 0, paintDuration = 0;
            StartupTrace.Sink = line =>
            {
                var name = line.Split(' ')[1];
                switch (name)
                {
                    case "editor.notes.begin": noteStart = Now; break;
                    case "editor.notes.ready": note = Now - noteStart; break;
                    case "start.visible": if (welcome == 0) welcome = Now - launch; break;
                    case "transition.queued": queued = Now; break;
                    case "editor.construct.begin": construct = Now; break;
                    case "editor.construct.shell": shell = Now; break;
                    case "editor.construct.libraries": library = Now; break;
                    case "editor.construct.ready": made = Now; break;
                    case "editor.ready": editorReady = Now; break;
                }
            };
            Func<MainWindow, Control> canvas = editor =>
                (Control)typeof(MainWindow).GetField("canvas", Private).GetValue(editor);
            using (var context = new StartupContext(null))
            using (var timer = new Timer { Interval = 10 })
            {
                var factory = context.EditorFactory;
                context.EditorFactory = (map, file) =>
                {
                    var editor = factory(map, file);
                    var target=canvas(editor);
                    var original=(PaintEventHandler)Delegate.CreateDelegate(typeof(PaintEventHandler),editor,
                        typeof(MainWindow).GetMethod("PaintMap",Private));
                    target.Paint-=original;
                    target.Paint+=(s,e)=>
                    {
                        double began=Now;
                        original(s,e);
                        if(paintAt==0){paintAt=Now;paintDuration=paintAt-began;}
                    };
                    return editor;
                };
                int run = 0;
                bool waiting = false, measuringInside = false;
                Exception error = null;
                context.Failure = ex => { error = ex; context.ExitThread(); };
                timer.Tick += (s, e) =>
                {
                    try
                    {
                        if (Now - launch > 60000) throw new TimeoutException(mode);
                        var home = context.MainForm as StartWindow;
                        if (mode == "new")
                        {
                            var dialog = Application.OpenForms.OfType<NewMapDialog>().FirstOrDefault();
                            if (waiting && dialog != null && dialog.Visible && Descendants(dialog).Any(c => c is TextBox && c.ContainsFocus))
                            {
                                Emit("new", run++, Now - start, welcome, note);
                                dialog.Close();
                            }
                            else if (!waiting && home != null)
                            {
                                if (run == 3) { context.ExitThread(); return; }
                                waiting = true;
                                start = Now;
                                Descendants(home).OfType<Button>().Single(b => b.Text == "Stwórz nowy projekt").PerformClick();
                                waiting = false;
                            }
                            return;
                        }
                        if (!waiting && home != null)
                        {
                            var button = Descendants(home).OfType<RecentProjectButton>().FirstOrDefault();
                            if (button == null) return;
                            if (run == 3) { context.ExitThread(); return; }
                            waiting = true;
                            paintAt = editorReady = 0;
                            start = Now;
                            button.PerformClick();
                            return;
                        }
                        var current = context.MainForm as MainWindow;
                        if (!waiting || measuringInside || current == null || paintAt == 0 || editorReady == 0) return;
                        Emit("recent", run++, Math.Max(paintAt, editorReady) - start, welcome, note, queued - start,
                            shell - construct, library - shell, made - library, Math.Max(0, paintAt - made), paintDuration);
                        if (run == 1)
                        {
                            measuringInside = true;
                            string second = Path.Combine(Path.GetDirectoryName(path), "Druga.hexmap");
                            current.OpenExternalProject(second);
                            var target = canvas(current);
                            target.Refresh();
                            for (int i = 0; i < 3; i++)
                            {
                                var original = typeof(MainWindow).GetMethod("FindDocument", Private).Invoke(current, new object[] { path });
                                typeof(MainWindow).GetMethod("CloseDocument", Private).Invoke(current, new object[] { original });
                                double inside = Now;
                                current.OpenExternalProject(path);
                                target.Update();
                                Emit("inside", i, Now - inside);
                            }
                        }
                        var doc = typeof(MainWindow).GetField("activeDocument", Private).GetValue(current);
                        if (measuringInside)
                        {
                            var spare = typeof(MainWindow).GetMethod("FindDocument", Private).Invoke(current,
                                new object[] { Path.Combine(Path.GetDirectoryName(path), "Druga.hexmap") });
                            typeof(MainWindow).GetMethod("CloseDocument", Private).Invoke(current, new object[] { spare });
                            RecentProjects.Shared.Touch(path);
                            measuringInside = false;
                        }
                        waiting = false;
                        typeof(MainWindow).GetMethod("CloseDocument", Private).Invoke(current, new object[] { doc });
                    }
                    catch (Exception ex) { error = ex; timer.Stop(); context.ExitThread(); }
                };
                timer.Start();
                Application.Run(context);
                if (error != null) throw error;
            }
        }

        static void Emit(string name, int run, params double[] values)
        {
            Console.WriteLine(name + "," + run + "," + String.Join(",", values.Select(value => value.ToString("F2", CultureInfo.InvariantCulture))));
        }
    }
}
