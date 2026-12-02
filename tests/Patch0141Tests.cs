using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;
using WPoint=System.Windows.Point;

namespace HexMapEditor.Tests
{
    static class Patch0141Tests
    {
        const BindingFlags Instance=BindingFlags.Instance|BindingFlags.NonPublic;
        static string P(string name){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name);}
        static void Check(bool success,string detail){if(!success)throw new InvalidOperationException(detail);}
        static T Get<T>(MainWindow window,string name){return (T)typeof(MainWindow).GetField(name,Instance).GetValue(window);}
        static object Call(MainWindow window,string method,params object[] args)
        {return typeof(MainWindow).GetMethods(Instance).Single(m=>m.Name==method&&m.GetParameters().Length==args.Length).Invoke(window,args);}
        static MapData Map(string orientation="PointyTop",int width=8,int height=8)
        {return MainWindow.CreateProjectData(width,height,orientation,"Próba 0.14.1",PresetCatalog.Default());}
        static string ImagePath()
        {
            string path=P("Obraz żółwia.png");
            using(var image=new Bitmap(90,60))using(var g=Graphics.FromImage(image))
            {g.Clear(Color.DarkSeaGreen);g.DrawEllipse(Pens.DarkGreen,15,12,60,36);image.Save(path,ImageFormat.Png);}
            return path;
        }

        static void Tools()
        {
            var map=Map();
            var empty=new TerrainPreset{Name="Pusty preset"};map.Presets.Add(empty);
            string fullId=map.ActivePresetId;
            using(var window=new MainWindow(map,null,false,null))
            {
                window.Show();
                var stylus=Get<ScrubNumber>(window,"inkSize");
                var eraser=Get<ScrubNumber>(window,"eraserSize");
                var color=Get<Button>(window,"inkColorButton");var pointer=Get<Button>(window,"pointerColorButton");
                Call(window,"SelectTool",EditorTool.Stylus);
                Check(stylus.Visible&&!eraser.Visible&&color.Visible&&pointer.Visible&&stylus.Value==10,"Stylus defaults");
                stylus.BeginText();stylus.Text="18";stylus.CommitText();
                Call(window,"SelectTool",EditorTool.Eraser);
                Check(!stylus.Visible&&eraser.Visible&&!color.Visible&&!pointer.Visible&&eraser.Value==40,"Eraser controls");
                eraser.BeginText();eraser.Text="51";eraser.CommitText();
                Call(window,"SelectTool",EditorTool.Stylus);
                Check(stylus.Value==18&&color.Visible&&pointer.Visible,"Stylus value or colors lost");
                stylus.StepLocal(false);
                Check(stylus.Value==10&&eraser.Value==51,"Local history affected the wrong tool");
                eraser.StepLocal(false);
                Check(eraser.Value==40,"Eraser local history");
                var undo=(Stack<EditAction>)typeof(MainWindow).GetProperty("undo",Instance).GetValue(window,null);
                Check(undo.Count==0,"Tool sizes added a map Undo step");
                var combo=Get<ComboBox>(window,"terrainPicker");
                foreach(var tool in new[]{EditorTool.Brush,EditorTool.FogBrush,EditorTool.DarkBrush})
                {
                    Call(window,"SelectTool",tool);
                    var picker=Get<Control>(window,"shapePicker");
                    var sections=Get<TableLayoutPanel>(window,"leftSections");
                    var height=sections.RowStyles[0].Height;
                    var position=combo.PointToScreen(Point.Empty);
                    combo.SelectedItem=combo.Items.Cast<TerrainPreset>().Single(p=>p.Id==empty.Id);
                    Check(map.ActivePresetId==empty.Id&&picker.Visible&&sections.RowStyles[0].Height==height&&
                        combo.PointToScreen(Point.Empty)==position,"Empty preset moved the control or hid the brush options");
                    combo.SelectedItem=combo.Items.Cast<TerrainPreset>().Single(p=>p.Id==fullId);
                    Check(map.ActivePresetId==fullId&&combo.PointToScreen(Point.Empty)==position,"Returning to a full preset moved the control");
                    Call(window,"ClearIconMaterial");
                    Check(picker.Visible&&sections.RowStyles[0].Height==height,"Brush options collapsed without a material");
                }
            }
        }

        static bool Near(double a,double b){return Math.Abs(a-b)<.002;}
        static void Anchored(MapData map,PointF anchor,float x,float y,int index)
        {
            var stroke=map.Ink[0];
            var shape=InkSurface.Geometry(stroke);
            Check(map.Cells[index].Name=="Kotwica"&&Near(stroke.Points[0].X,anchor.X+x-12)&&
                Near(stroke.Points[0].Y,anchor.Y+y)&&stroke.Width==18&&stroke.CycleWorld==17&&
                Near(stroke.Points[1].Distance,24)&&GradientRules.Same(stroke.Gradient,GradientRules.Two("#0033FF")),
                "Hex, gradient or control points did not follow the grid");
            Check(!shape.FillContains(new WPoint(anchor.X+x,anchor.Y+y))&&shape.FillContains(new WPoint(anchor.X+x+6,anchor.Y+y)),
                "Erased hole or surrounding shape was modified");
        }

        static void Resize()
        {
            var deltas=new List<int[]>();
            foreach(int step in new[]{-2,-1,1,2})for(int edge=0;edge<4;edge++)
            {var change=new int[4];change[edge]=step;deltas.Add(change);}
            deltas.Add(new[]{1,-2,-1,2});
            foreach(string orientation in new[]{"PointyTop","FlatTop"})foreach(int[] d in deltas)
            {
                var map=Map(orientation);map.Cells[27].Name="Kotwica";
                var center=BrushGeometry.Center(map,3,3);
                var stroke=new InkStroke{Width=18,Gradient=GradientRules.Two("#0033FF"),CycleWorld=17,Points={
                    new InkPoint(center+new SizeF(-12,0)),new InkPoint(center+new SizeF(12,0)){Distance=24}}};
                var cut=InkSurface.Subtract(stroke,InkSurface.Capsule(center,center,5),5);
                map.Ink.Add(cut);
                map.Ink.Add(new InkStroke{Width=4,Points={new InkPoint(new PointF(-85,-90))}});
                using(var window=new MainWindow(map,null,false,null))
                {
                    Call(window,"ApplyResize",MapLogic.ResizeAll(map,d[0],d[1],d[2],d[3]).State);
                    int c=3+d[2],r=3+d[0],index=r*map.Columns+c;
                    var now=BrushGeometry.Center(map,c,r);
                    float x=now.X-center.X,y=now.Y-center.Y;
                    Anchored(map,center,x,y,index);
                    Check(map.Ink.Count==2&&Near(map.Ink[1].Points[0].X,-85+x)&&Near(map.Ink[1].Points[0].Y,-90+y),"Off-map ink was removed or shifted incorrectly");
                    Check((bool)Call(window,"TryHistory",false,null),"Undo resize failed");Anchored(map,center,0,0,27);
                    Check((bool)Call(window,"TryHistory",true,null),"Redo resize failed");Anchored(map,center,x,y,index);
                    string path=P("Kotwica-"+orientation+".hexmap");
                    File.WriteAllBytes(path,MainWindow.PrepareProjectBytes(map));
                    Anchored(MainWindow.ReadProjectData(path),center,x,y,index);
                }
            }
            Console.WriteLine("34 zmiany siatki, Undo/Redo i odczyt zapisanych kopii");
        }

        static IEnumerable<RichNode> Descendants(IEnumerable<RichNode> nodes)
        {foreach(var node in nodes){yield return node;foreach(var child in Descendants(node.Children))yield return child;}}

        static System.Windows.DragEventArgs FileDrop(RichNoteEditor editor,string path)
        {
            var data=new System.Windows.DataObject(System.Windows.DataFormats.FileDrop,new[]{path});
            var args=(System.Windows.DragEventArgs)Activator.CreateInstance(typeof(System.Windows.DragEventArgs),Instance,null,
                new object[]{data,System.Windows.DragDropKeyStates.LeftMouseButton,System.Windows.DragDropEffects.Copy,
                    editor.Box,new WPoint(12,12)},null);
            args.RoutedEvent=System.Windows.DragDrop.PreviewDropEvent;
            editor.Box.RaiseEvent(args);
            return args;
        }

        static void Drop()
        {
            string path=ImagePath();
            const string before="Żółw jest przed obrazem.";
            var map=Map();map.Cells[0].Description=before;map.Cells[0].Fog=false;
            using(var window=new MainWindow(map,null,false,null))
            {
                typeof(MainWindow).GetField("selected",Instance).SetValue(window,0);
                window.Show();Call(window,"UpdateUI");
                var editor=Get<RichNoteEditor>(window,"cellDescription");
                editor.SetContent(null,before);
                var box=editor.Box;
                string previous=NoteCodec.Write(box.Document);
                var wrongExtension=FileDrop(editor,P("mapa.hexmap"));
                Check(wrongExtension.Handled&&wrongExtension.Effects==System.Windows.DragDropEffects.None,
                    "Description did not consume the unsupported shell drop");
                File.WriteAllText(P("uszkodzony.png"),"wrong");
                try{editor.DropImage(new[]{P("uszkodzony.png")},box.Document.ContentStart);throw new Exception("Invalid image was accepted");}
                catch(ImageBudgetException){}
                catch(InvalidDataException){}
                Check(previous==NoteCodec.Write(box.Document)&&map.Cells[0].RichDescription==null,"Rejected file modified description");
                var accepted=FileDrop(editor,path);
                string json=NoteCodec.Write(box.Document);
                Check(accepted.Handled&&accepted.Effects==System.Windows.DragDropEffects.Copy,"PNG drop did not reach the handler");
                Check(map.Cells[0].RichDescription==json,"Drop was not recorded in the open map");
                Check(Descendants(NoteCodec.Read(json).Blocks).Count(n=>n.Kind=="image")==1,"Description did not get one image");
                Check(NoteCodec.Plain(json).Replace("\r","").Replace("\n","").Contains(before),
                    "Drop did not preserve the text: "+NoteCodec.Plain(json).Replace("\r","").Replace("\n","|"));
                Call(window,"TextUndo","description",false);
                Check(map.Cells[0].RichDescription==null&&map.Cells[0].Description==before,"Local Undo did not restore the description");
                Call(window,"TextUndo","description",true);
                Check(map.Cells[0].RichDescription==json,"Local Redo did not restore the image");
                string saved=P("Upuszczony obraz.hexmap");File.WriteAllBytes(saved,MainWindow.PrepareProjectBytes(map));
                Check(MainWindow.ReadProjectData(saved).Cells[0].RichDescription==json,"Dropped image was not portable");
            }
        }

        static void Report()
        {
            var map=Map("PointyTop",10,10);
            var preset=PresetCatalog.Default();
            for(int i=0;i<42;i++)
            {
                MapLogic.ApplyTerrain(map.Cells[i],preset.Terrains[1],preset.Terrains[1].Variants[0]);
                map.Cells[i].Name="Żółw "+i;
            }
            var note=new RichDocument();
            note.Blocks.Add(new RichNode{Kind="paragraph",Children={new RichNode{Kind="run",Bold=true,
                Text=String.Join(" ",Enumerable.Repeat("Długi akapit: zażółć gęślą jaźń.",190))}}});
            note.Blocks.Add(new RichNode{Kind="list",Marker="decimal",Children={
                new RichNode{Kind="item",Children={new RichNode{Kind="paragraph",Children={new RichNode{Kind="run",Text="Nazwa listy Łódź"}}}}}}});
            note.Blocks.Add(new RichNode{Kind="table",Children={new RichNode{Kind="row",Children={
                new RichNode{Kind="cell",Children={new RichNode{Kind="paragraph",Children={new RichNode{Kind="run",Text="Komórka tabeli"}}}}}}}}});
            note.Blocks.Add(new RichNode{Kind="paragraph",Children={NoteImages.FromBytes(File.ReadAllBytes(ImagePath()))}});
            map.Cells[39].RichDescription=MapLogic.Serializer().Serialize(note);
            map.Cells[39].Description=NoteCodec.Plain(map.Cells[39].RichDescription);
            var fields=HexReportFields.Name|HexReportFields.Terrain|HexReportFields.Description;
            var report=new HexReport(map,fields,true);
            Check(report.Sections.Count==42&&report.Sections[0].Heading=="A1 — Żółw 0","Wrong report membership or title");
            var terrainOnly=new HexReport(map,HexReportFields.Terrain,true);
            Check(terrainOnly.Sections[0].Heading=="A1","Excluded name appears in heading");
            Check(new HexReport(map,HexReportFields.Description,false).Sections.Count==1,"Unselected or empty fields produced sections");
            PdfReport.Save(report,P("Heksy.pdf"));DocxReport.Save(report,P("Heksy.docx"));report.WriteText(P("Heksy.txt"));
            string text=File.ReadAllText(P("Heksy.txt"));
            Check(text.Contains("=== A1 — Żółw 0 ===")&&text.Contains("Komórka tabeli")&&text.Contains("-----"),"TXT layout or Unicode");
            using(var archive=ZipFile.OpenRead(P("Heksy.docx")))
            using(var xml=archive.GetEntry("word/document.xml").Open())
            {
                var doc=XDocument.Load(xml);XNamespace w="http://schemas.openxmlformats.org/wordprocessingml/2006/main";
                Check(doc.Descendants(w+"keepNext").Count()==46&&doc.Descendants(w+"pBdr").Count()==42&&
                    doc.Descendants(w+"tbl").Any()&&doc.Descendants(w+"numPr").Any()&&archive.Entries.Any(e=>e.FullName.StartsWith("word/media/")),
                    "DOCX heading and separator, table, list or image missing");
            }
        }

        static void Archive()
        {
            var map=Map();
            var factory=StarterSets.Icons()[0];
            var original=GraphicSources.Import(ImagePath());
            IconAsset ready;using(var image=new Bitmap(ImagePath()))ready=IconAssets.FromBitmap(image,factory.Name);
            map.IconAssets.Add(factory.Asset);map.IconAssets.Add(ready);
            map.Cells[0].IconId=factory.Asset.Id;map.Cells[0].IconEntryId=factory.Id;map.Cells[0].IconName="Inna nazwa";
            map.Cells[1].IconId=ready.Id;map.Cells[1].IconEntryId=factory.Id;map.Cells[1].IconName=factory.Name;
            for(int i=2;i<4;i++)
            {
                var graphic=new GraphicDefinition{Source=original,Name="Tekstura "+i};graphic.Pointy.Angle=90*(i-2);graphic.Seal();
                map.Cells[i].Texture=graphic;
            }
            string path=P("Paczka.zip");ProjectExport.ArchiveResult result=null;
            new ExportDestination(path,false).Write(temp=>result=ProjectExport.Archive(temp,map,null,null,P("Library")));
            Check(result.Factory==1&&result.Originals==1&&result.Rendered==1&&result.Missing==0&&result.Warnings.Count==1,"Wrong archive totals");
            using(var archive=ZipFile.OpenRead(path))using(var notes=new StreamReader(archive.GetEntry("Grafiki.txt").Open()))
                Check(notes.ReadToEnd().Contains("Grafika fabryczna (PNG)")&&archive.Entries.Count(e=>e.FullName.Contains("-fabryczna"))==1,"Factory asset identification");
        }

        [STAThread]static int Main(string[] args)
        {
            try
            {
                Application.EnableVisualStyles();
                switch(args[0])
                {
                    case "tools":Tools();break;
                    case "resize":Resize();break;
                    case "drop":Drop();break;
                    case "report":Report();break;
                    case "archive":Archive();break;
                    default:throw new ArgumentException("Nieznany przypadek.");
                }
                Console.WriteLine(args[0]+" PASS");return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
