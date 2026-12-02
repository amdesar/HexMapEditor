using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HexMapEditor.Tests
{
    static class Patch0150Documents
    {
        static string P(string file){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,file);}
        static MapData Board(int extraLines)
        {
            var map=MainWindow.CreateProjectData(1,12,"PointyTop","Tytuł mapy Żółw",PresetCatalog.Default());
            for(int i=0;i<10;i++)
            {
                map.Cells[i].Name="Żółw "+(i+1);
                map.Cells[i].Description=String.Join("\n",Enumerable.Repeat(i==9?"Łącze na następnej stronie":"Wiersz treści",i<9?1+(i<extraLines?1:0):1));
            }
            return map;
        }
        [STAThread]static int Main(string[] args)
        {
            try
            {
                if(args[0]=="baseline")
                {
                    for(int extra=0;extra<10;extra++)
                        PdfReport.Save(new HexReport(Board(extra),HexReportFields.Name|HexReportFields.Description,true),P("break-"+extra+".pdf"));
                    return 0;
                }
                if(args[0]=="documents")
                {
                    for(int extra=0;extra<10;extra++)
                        PdfReport.Save(new HexReport(Board(extra),HexReportFields.Name|HexReportFields.Description,true),P("break-"+extra+".pdf"));
                    var report=new HexReport(Board(5),HexReportFields.Name|HexReportFields.Description,true);
                    DocxReport.Save(report,P("Heksy.docx"));report.WriteText(P("Heksy.txt"));
                    using(var archive=ZipFile.OpenRead(P("Heksy.docx")))
                    using(var xml=archive.GetEntry("word/document.xml").Open())
                    {
                        XNamespace w="http://schemas.openxmlformats.org/wordprocessingml/2006/main";
                        var doc=XDocument.Load(xml);
                        var paragraphs=doc.Descendants(w+"p").ToArray();
                        foreach(var expected in new[]{"Tytuł mapy Żółw","A10 — Żółw 10","Opis"})
                            if(!paragraphs.Any(p=>String.Concat(p.Descendants(w+"t").Select(t=>t.Value))==expected&&p.Descendants(w+"keepNext").Any()))
                                throw new InvalidDataException("Brak powiązania z następnym akapitem: "+expected);
                    }
                    var text=File.ReadAllText(P("Heksy.txt"));
                    if(!text.StartsWith("Tytuł mapy Żółw"+Environment.NewLine)||
                        !text.Contains(Environment.NewLine+Environment.NewLine+"----------------")||
                        !text.Contains("A10 — Żółw 10")||!text.Contains("Łącze na następnej stronie"))throw new InvalidDataException("Układ TXT lub znaki.");
                    var longMap=Board(3);
                    longMap.Cells[9].Description=String.Join("\n",Enumerable.Repeat("Długi opis żółwia",90));
                    PdfReport.Save(new HexReport(longMap,HexReportFields.Name|HexReportFields.Description,true),P("long.pdf"));
                    Console.WriteLine("documents PASS");return 0;
                }
                if(args[0]=="result"||args[0]=="result-copy")
                {
                    Application.EnableVisualStyles();
                    string folder=P(new String('x',105));Directory.CreateDirectory(folder);
                    string path=Path.Combine(folder,"Mapa Żółw.zip");File.WriteAllBytes(path,new byte[219]);
                    using(var result=new ExportResultDialog("Mapa i użyte grafiki (ZIP)",path,"Oryginały: 1\r\nSzczegóły: Grafiki.txt"))
                    {
                        result.Show();
                        var controls=result.Controls.Cast<Control>().Single();
                        var field=controls.Controls.OfType<TextBox>().Single();
                        var actions=controls.Controls.OfType<FlowLayoutPanel>().Single();
                        var title=controls.Controls.OfType<Label>().Single(label=>label.Text==Path.GetFileName(path));
                        if(field.Text!=path||!field.ReadOnly||field.Width>=result.Width||title.Font.Size<=result.Font.Size||
                            !controls.Controls.OfType<Label>().Any(label=>label.Text=="Rozmiar pliku: 219 B")||
                            Math.Abs(actions.Left*2+actions.Width-controls.ClientSize.Width)>2||
                            !actions.Controls.Cast<Button>().Select(button=>button.Text).SequenceEqual(new[]{"Otwórz plik","Otwórz folder","Zamknij"}))
                            throw new InvalidDataException("Ścieżka, rozmiar, nazwa lub położenie akcji.");
                        if(args[0]=="result-copy")
                        {
                            using(var control=new TextBox{Parent=controls,Text="Clipboard control E3"})
                            {
                                control.SelectAll();control.Copy();
                                Console.WriteLine("Plain TextBox WM_COPY: "+(Clipboard.GetText()==control.Text));
                            }
                            field.Focus();field.SelectAll();
                            if(field.SelectedText!=path)throw new InvalidDataException("Nie zaznaczono pełnej ścieżki.");
                            field.Copy();
                            if(Clipboard.GetText(TextDataFormat.UnicodeText)!=path)
                                throw new InvalidDataException("W schowku brak pełnej ścieżki wyniku.");
                            Console.WriteLine("Copied "+path.Length+" characters from the read-only path field.");
                        }
                    }
                    Console.WriteLine("result PASS");return 0;
                }
                throw new ArgumentException("Podaj przypadek.");
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
