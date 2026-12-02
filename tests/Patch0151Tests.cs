using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HexMapEditor.Tests
{
    static class Patch0151Tests
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static T Get<T>(object control,string name){return (T)control.GetType().GetField(name,Private).GetValue(control);}
        static void Set(object control,string name,object value){control.GetType().GetField(name,Private).SetValue(control,value);}
        static object Call(object owner,string name,params object[] args)
        { return owner.GetType().GetMethods(Private).Single(m=>m.Name==name&&m.GetParameters().Length==args.Length).Invoke(owner,args); }
        static void Check(bool success,string detail){if(!success)throw new InvalidOperationException(detail);}
        static IEnumerable<Control> All(Control parent)
        {return parent.Controls.Cast<Control>().SelectMany(c=>new[]{c}.Concat(All(c)));}
        static string P(string file){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,file);}

        [STAThread]static int Main(string[] args)
        {
            try
            {
                Application.EnableVisualStyles();
                if(args[0]=="mask")Mask();
                else if(args[0]=="focus")Focus();
                else if(args[0]=="reports")Reports(args[1]);
                else throw new ArgumentException("Expected mask, focus or reports.");
                Console.WriteLine(args[0]+" PASS");return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }

        static void Mask()
        {
            var map=MainWindow.CreateProjectData(10,8,"PointyTop","Maskowanie szczegółów",PresetCatalog.Default());
            var asset=StarterSets.Objects()[0].Asset;
            map.IconAssets.Add(asset);
            foreach(int col in new[]{3,6})
            {
                var p=BrushGeometry.Center(map,col,4);
                map.Objects.Add(new MapObject{Id="member-"+col,TemplateId="test",Name="Sekret "+col,AssetId=asset.Id,
                    X=p.X,Y=p.Y,Size=14,Side=map.ObjectStates[0].Id,RevealsFog=true,RevealRadius=6,LightEnabled=true,LightRadius=7,Locked=true});
            }
            var group=new ObjectGroup{Name="Sekret grupy",SizeMode="Offset",SizeValue=23,StateId=map.ObjectStates[0].Id,
                RevealsFog=true,RevealRadius=19,LightEnabled=true,LightRadius=18,FrameEnabled=true};
            group.Members.AddRange(map.Objects.Select(o=>o.Id));
            GroupRules.Set(group,map.Objects[0].Id,GroupProperty.Size,true);
            map.Groups.Add(group);
            using(var window=new MainWindow(map,null,false,null))
            {
                window.Show();
                var selected=Get<HashSet<string>>(window,"selectedObjects");
                selected.Add(map.Objects[0].Id);
                Set(window,"rightPanelOpen",true);
                Call(window,"UpdateUI");
                var instance=Get<TableLayoutPanel>(window,"instanceLayout");
                var tips=Get<ToolTip>(window,"tips");
                var size=Get<ScrubNumber>(window,"objectSize");
                Check(size.Text=="14"&&instance.Enabled,"Initial object");
                map.Cells[3+4*map.Columns].Fog=true;
                Call(window,"UpdateUI");
                var tiles=Get<Control>(window,"stateTiles");
                Check(!instance.Enabled&&size.Text=="???"&&All(instance).Where(c=>c.Visible).All(c=>!c.Text.Contains("Sekret"))&&
                    tiles.Controls.OfType<Button>().All(b=>!b.Visible)&&
                    Get<PictureBox>(window,"objectThumbnail").Image==null&&
                    Get<Control>(window,"effectiveLabel").Text=="","Values exposed for masked object");
                Check(All(instance).Where(c=>c.Visible).All(c=>!tips.GetToolTip(c).Contains("Sekret")),
                    "Masked object details leaked a name in a tooltip");
                map.Cells[3+4*map.Columns].Fog=false;
                Call(window,"UpdateUI");
                Check(instance.Enabled&&size.Text=="14"&&Get<Control>(window,"effectiveLabel").Visible,"Object did not recover");

                Call(window,"SelectGroup",group);
                var matrix=Get<Control>(window,"groupMatrix");
                var groupSize=Get<ScrubNumber>(window,"groupSize");
                var groupState=Get<ComboBox>(window,"groupState");
                Check(groupSize.Text=="23"&&groupState.SelectedIndex>=0,"Initial group");
                map.Cells[3+4*map.Columns].Fog=true;
                Call(window,"UpdateUI");
                Check(matrix.Visible&&matrix.Controls.Cast<Control>().Any(c=>c.Text=="???")&&
                    matrix.Controls.Cast<Control>().Any(c=>c.Text=="Sekret 6")&&
                    matrix.Controls.OfType<SwitchBox>().Where(c=>c.AccessibleName.Contains("???")).All(c=>!c.Enabled&&!c.Checked),
                    "Partly masked group");
                Check(All(matrix).Where(c=>c.Visible).All(c=>!tips.GetToolTip(c).Contains("Sekret 3")),
                    "Masked group member leaked a name in a tooltip");
                map.Cells[6+4*map.Columns].Fog=true;
                Call(window,"UpdateUI");
                Check(!matrix.Visible&&!groupState.Visible&&groupState.SelectedIndex==-1&&groupSize.Text=="???"&&
                    Get<Control>(window,"maskedGroupState").Visible&&Get<Control>(window,"groupFrameColor").Visible==false&&
                    Get<Button>(window,"offsetSize").AccessibleDescription==null,"Values exposed for masked group");
                foreach(var cell in map.Cells)cell.Fog=false;
                Call(window,"UpdateUI");
                Check(matrix.Visible&&groupState.Visible&&groupSize.Text=="23"&&Get<Control>(window,"groupFrameColor").Visible,"Group did not recover");
            }
        }

        static void Forward(TextBox from)
        {
            Message tab=Message.Create(from.Handle,0x100,(IntPtr)Keys.Tab,IntPtr.Zero);
            Check(from.PreProcessMessage(ref tab),"Tab did not enter the native dialog navigation");
            Application.DoEvents();
        }
        static void Back(TextBox from)
        {
            typeof(Control).GetMethod("ProcessDialogKey",Private).Invoke(from,new object[]{Keys.Shift|Keys.Tab});
            Application.DoEvents();
        }
        static void Focus()
        {
            using(var dialog=new NewMapDialog("PointyTop"))
            {
                dialog.Show();
                var name=Get<TextBox>(dialog,"initialName");
                var columns=Get<ScrubNumber>(dialog,"cols");
                var rows=Get<ScrubNumber>(dialog,"rows");
                name.Focus();Forward(name);
                var c=Get<TextBox>(columns,"input");var r=Get<TextBox>(rows,"input");
                Check(c.Focused,"Name -> columns");
                c.Text="60";Forward(c);
                Check(r.Focused&&columns.Value==60,"Columns -> rows");
                r.Text="42";Back(r);
                Check(c.Focused&&rows.Value==42,"Rows -> columns");
                Back(c);Check(name.Focused,"Columns -> name");
            }
            using(var picker=new EditorColorDialog(Color.FromArgb(11,22,33)))
            {
                picker.Show();
                CheckColors(picker);
            }
            using(var picker=new PaintPickerDialog(Color.FromArgb(11,22,33),null,false,startGradient:true))
            {
                picker.Show();
                CheckColors(Get<EditorColorDialog>(picker,"color"));
            }
            var map=MainWindow.CreateProjectData(6,5,"PointyTop","Pędzel i zakładki",PresetCatalog.Default());
            using(var window=new MainWindow(map,null,false,null))
            {
                window.Show();
                Call(window,"SelectTool",EditorTool.Brush);
                var shape=Get<ComboBox>(window,"shapePicker");
                var size=Get<ScrubNumber>(window,"sizePicker");
                var rotation=Get<ScrubNumber>(window,"rotationPicker");
                foreach(var pair in new[]{Tuple.Create(5,"heightPicker"),Tuple.Create(3,"apexPicker"),Tuple.Create(4,(string)null)})
                {
                    shape.SelectedIndex=pair.Item1;
                    var fields=new List<ScrubNumber>{size};
                    if(pair.Item2!=null)fields.Add(Get<ScrubNumber>(window,pair.Item2));
                    fields.Add(rotation);
                    CheckTabOrder(fields);
                }
                var asset=StarterSets.Objects()[0].Asset;
                map.IconAssets.Add(asset);
                var p=BrushGeometry.Center(map,2,2);
                var obj=new MapObject{Id="keyboard",Name="Promienie",TemplateId="test",AssetId=asset.Id,X=p.X,Y=p.Y,Size=14,
                    Side=map.ObjectStates.First(state=>state.CanReveal).Id,RevealsFog=true,RevealRadius=4,LightEnabled=true,LightRadius=4};
                map.Objects.Add(obj);
                Get<HashSet<string>>(window,"selectedObjects").Add(obj.Id);
                Set(window,"rightPanelOpen",true);
                Call(window,"UpdateUI");
                var fog=Get<ScrubNumber>(window,"objectRadius");
                var light=Get<ScrubNumber>(window,"objectLightRadius");
                var lightSwitch=Get<CheckBox>(window,"objectLight");
                var lockSwitch=Get<CheckBox>(window,"objectLocked");
                fog.Focus();Application.DoEvents();
                Forward(Get<TextBox>(fog,"input"));
                Check(lightSwitch.Focused,"Fog radius -> sight switch");
                Navigate(lightSwitch,Keys.Tab);
                Check(light.ContainsFocus,"Sight switch -> sight radius");
                Back(Get<TextBox>(light,"input"));
                Check(lightSwitch.Focused,"Sight radius -> sight switch");
                obj.LightEnabled=false;Call(window,"UpdateUI");
                lightSwitch.Focus();
                Navigate(lightSwitch,Keys.Tab);
                Check(!light.Visible&&lockSwitch.Focused,"Tab did not skip unavailable sight radius");
            }
        }

        static void Navigate(Control from,Keys key)
        {
            typeof(Control).GetMethod("ProcessDialogKey",Private).Invoke(from,new object[]{key});
            Application.DoEvents();
        }

        static void CheckColors(EditorColorDialog picker)
        {
            var hex=Get<TextBox>(picker,"hex");
            var rgb=Get<ScrubNumber[]>(picker,"rgb");
            hex.Focus();Forward(hex);
            Check(rgb[0].ContainsFocus,"HEX -> R");
            CheckTabOrder(rgb);
            Back(Get<TextBox>(rgb[0],"input"));
            Check(hex.Focused,"R -> HEX");
        }

        static void CheckTabOrder(IList<ScrubNumber> fields)
        {
            fields[0].Focus();Application.DoEvents();
            for(int i=1;i<fields.Count;i++)
            {
                Forward(Get<TextBox>(fields[i-1],"input"));
                Check(fields[i].ContainsFocus,"Tab -> "+fields[i].AccessibleName);
            }
            for(int i=fields.Count-2;i>=0;i--)
            {
                Back(Get<TextBox>(fields[i+1],"input"));
                Check(fields[i].ContainsFocus,"Shift+Tab -> "+fields[i].AccessibleName);
            }
        }

        static void Reports(string original)
        {
            var units=new[] {Tuple.Create(0L,"0 B"),Tuple.Create(1023L,"1023 B"),Tuple.Create(1024L,"1 KB"),
                Tuple.Create(409600L,"400 KB"),Tuple.Create(1536L,"1,5 KB"),Tuple.Create(1048524L,"1023,9 KB"),
                Tuple.Create(1048525L,"1 MB"),Tuple.Create(1048576L,"1 MB"),Tuple.Create(6815744L,"6,5 MB"),
                Tuple.Create(964689920L,"920 MB"),Tuple.Create(1073689395L,"1023,9 MB"),Tuple.Create(1073689396L,"1 GB"),
                Tuple.Create(1073741824L,"1 GB"),Tuple.Create(1395864371L,"1,3 GB")};
            foreach(var pair in units)Check(ExportResultDialog.FileSizeText(pair.Item1)==pair.Item2,"Size for "+pair.Item1);

            var map=MainWindow.ReadProjectData(original);
            Check(map.LastSavedAppVersion=="0.15.0","Original map must use the old writer");
            using(var window=new MainWindow(map,original,false,null))
            {
                byte[] source=File.ReadAllBytes(original);
                WriteReports(map,"old","HexMapEditor 0.15.0");
                Check(map.LastSavedAppVersion=="0.15.0"&&source.SequenceEqual(File.ReadAllBytes(original)),"Export changed map metadata or source");
                object[] save={P("Nowy zapis.hexmap"),false,null};
                Check((bool)Call(window,"TrySaveTo",save),"Saving copy: "+save[2]);
                Check(map.LastSavedAppVersion==MainWindow.Version&&MainWindow.ReadProjectData((string)save[0]).LastSavedAppVersion==MainWindow.Version,
                    "Successful save did not update the current map and its copy");
                WriteReports(map,"saved","HexMapEditor "+MainWindow.Version);
            }
            var scratch=MainWindow.CreateProjectData(6,4,"PointyTop","Bez wersji",PresetCatalog.Default());
            scratch.Cells[0].Description="Żółw";
            WriteReports(scratch,"unknown","nieznana");
            WriteReports(scratch,"unsaved","jeszcze niezapisana",true);
        }
        static void WriteReports(MapData map,string stem,string savedWith,bool firstSave=false)
        {
            var report=new HexReport(map,HexReportFields.Name|HexReportFields.Description,true,firstSave);
            string[] headings={map.Name,"Mapa ostatnio zapisana w: "+savedWith,"Raport wyeksportowany przez: HexMapEditor "+MainWindow.Version};
            report.WriteText(P(stem+".txt"));
            Check(File.ReadAllLines(P(stem+".txt")).Take(3).SequenceEqual(headings),"TXT headings: "+stem);
            DocxReport.Save(report,P(stem+".docx"));
            using(var zip=ZipFile.OpenRead(P(stem+".docx")))
            using(var xml=zip.GetEntry("word/document.xml").Open())
            {
                XNamespace w="http://schemas.openxmlformats.org/wordprocessingml/2006/main";
                Check(XDocument.Load(xml).Descendants(w+"p").Take(3).Select(p=>String.Concat(p.Descendants(w+"t").Select(t=>t.Value))).SequenceEqual(headings),"DOCX headings: "+stem);
            }
            PdfReport.Save(report,P(stem+".pdf"));
        }
    }
}
