using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HexMapEditor
{
    [Flags]
    internal enum HexReportFields { Name=1, Terrain=2, Icon=4, Objects=8, Description=16 }
    internal enum HexReportFormat { Pdf, Docx, Txt }

    internal sealed class HexReportSection
    {
        internal string Coordinate,Name,Terrain,Icon,Objects,Description,RichDescription;
        internal string Heading { get { return Name==null?Coordinate:Coordinate+" — "+Name; } }
        internal IEnumerable<KeyValuePair<string,string>> Fields()
        {
            if(Terrain!=null)yield return new KeyValuePair<string,string>("Teren",Terrain);
            if(Icon!=null)yield return new KeyValuePair<string,string>("Ikona",Icon);
            if(Objects!=null)yield return new KeyValuePair<string,string>("Obiekty",Objects);
        }
    }

    internal sealed class HexReport
    {
        internal readonly string Title;
        readonly string lastSavedLine, exportedByLine;
        internal readonly List<HexReportSection> Sections;
        internal HexReport(MapData map,HexReportFields fields,bool rich,bool firstSave=false)
        {
            Title=map.Name;
            string version=ProjectMetadata.ValidVersion(map.LastSavedAppVersion);
            lastSavedLine="Mapa ostatnio zapisana w: "+(firstSave?"jeszcze niezapisana":version==null?"nieznana":"HexMapEditor "+version);
            exportedByLine="Raport wyeksportowany przez: HexMapEditor "+MainWindow.Version;
            Sections=new List<HexReportSection>();
            var objects=fields.HasFlag(HexReportFields.Objects)
                ?map.Objects.ToLookup(obj=>ObjectGeometry.Hit(map,new PointF(obj.X,obj.Y)),obj=>obj.Name)
                :null;
            for(int i=0;i<map.Cells.Count;i++)
            {
                var cell=map.Cells[i];
                var section=new HexReportSection { Coordinate=MapLogic.Coordinate(i,map.Columns) };
                if(fields.HasFlag(HexReportFields.Name))section.Name=WhenPresent(cell.Name);
                if(fields.HasFlag(HexReportFields.Terrain)&&!MapLogic.IsUnpainted(cell))
                    section.Terrain=cell.Terrain+" ("+(cell.Texture!=null?GraphicName(cell.Texture):cell.Gradient!=null?"gradient":cell.Color)+")";
                if(fields.HasFlag(HexReportFields.Icon)&&cell.IconId!=null)section.Icon=WhenPresent(cell.IconName);
                if(objects!=null)section.Objects=WhenPresent(String.Join(", ",objects[i]));
                if(fields.HasFlag(HexReportFields.Description))
                {
                    section.Description=WhenPresent(cell.Description);
                    if(rich&&cell.RichDescription!=null&&(section.Description!=null||
                        NoteCodec.Read(cell.RichDescription).Blocks.Any(ContainsPicture)))
                        section.RichDescription=cell.RichDescription;
                }
                if(section.Name!=null||section.Fields().Any()||section.Description!=null||section.RichDescription!=null)Sections.Add(section);
            }
        }
        static bool ContainsPicture(RichNode node){return node.Kind=="image"||node.Children.Any(ContainsPicture);}
        static string WhenPresent(string value){return String.IsNullOrWhiteSpace(value)?null:value;}
        static string GraphicName(GraphicDefinition graphic)
        {
            return String.IsNullOrWhiteSpace(graphic.Name)||String.Equals(graphic.Name,graphic.Id,StringComparison.OrdinalIgnoreCase)
                ?"grafika":"grafika „"+graphic.Name+"”";
        }

        internal IEnumerable<RichNode> Blocks()
        {
            foreach(var block in HeaderBlocks())yield return block;
            for(int i=0;i<Sections.Count;i++)
                foreach(var block in SectionBlocks(Sections[i],i!=0))yield return block;
        }
        internal IEnumerable<RichNode> HeaderBlocks()
        {
            var title=Paragraph(Title,size:24,bold:true);
            title.Kind="report-title";
            yield return title;
            var saved=Paragraph(lastSavedLine);
            saved.Kind="report-metadata";
            yield return saved;
            var exported=Paragraph(exportedByLine);
            exported.Kind="report-metadata";
            exported.Marker="separator";
            yield return exported;
        }
        internal IEnumerable<RichNode> SectionBlocks(HexReportSection section,bool separate)
        {
            var heading=Paragraph(section.Heading,size:19,bold:true);
            heading.Kind="report-heading";
            heading.Marker=separate?"separator":null;
            heading.Bold=section.Fields().Any()||section.RichDescription!=null||section.Description!=null;
            yield return heading;
            foreach(var field in section.Fields())
            {
                var paragraph=Paragraph(field.Key+" — ",bold:true);
                paragraph.Children.Add(new RichNode{Kind="run",Text=field.Value});
                yield return paragraph;
            }
            if(section.RichDescription==null&&section.Description==null)yield break;
            var label=Paragraph("Opis",bold:true);
            label.Kind="report-description";
            yield return label;
            if(section.RichDescription!=null)
                foreach(var block in NoteCodec.Read(section.RichDescription).Blocks)yield return block;
            else foreach(var line in section.Description.Replace("\r\n","\n").Replace('\r','\n').Split('\n'))yield return Paragraph(line);
        }
        static RichNode Paragraph(string text,int size=12,bool bold=false)
        {
            return new RichNode{Kind="paragraph",Children=new List<RichNode>{new RichNode{Kind="run",Text=text,Size=size,Bold=bold}}};
        }
        internal void WriteText(string path)
        {
            using(var target=new StreamWriter(path,false,new UTF8Encoding(false)))
            {
                target.WriteLine(Title);
                target.WriteLine(lastSavedLine);
                target.WriteLine(exportedByLine);
                target.WriteLine();
                for(int i=0;i<Sections.Count;i++)
                {
                    var section=Sections[i];
                    target.WriteLine("----------------");target.WriteLine();
                    target.WriteLine("=== "+section.Heading+" ===");
                    foreach(var field in section.Fields())target.WriteLine(field.Key+" — "+field.Value);
                    if(section.Description!=null){target.WriteLine("Opis");target.WriteLine(section.Description);}
                    target.WriteLine();
                }
            }
        }
    }

    internal sealed class HexReportDialog : EditorDialog
    {
        readonly ComboBox format=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
        readonly CheckedListBox fields=new CheckedListBox{CheckOnClick=true,IntegralHeight=false};
        internal HexReportFormat Format{get{return (HexReportFormat)format.SelectedIndex;}}
        internal HexReportFields Fields
        {get{return fields.CheckedIndices.Cast<int>().Aggregate((HexReportFields)0,(mask,index)=>mask|(HexReportFields)(1<<index));}}

        internal HexReportDialog():base("Eksport informacji o heksach",320)
        {
            format.Items.AddRange(new object[]{"PDF","DOCX","TXT (UTF-8)"});
            format.SelectedIndex=0;
            foreach(string field in new[]{"Nazwa heksa","Teren","Nazwa ikony","Nazwy obiektów","Opis"})fields.Items.Add(field,true);
            Row(0,"Format",format,true);Row(1,"Pola (współrzędne zawsze)",fields,true);
            Layout.RowStyles[1].Height=113;
            var notice=new Label{Dock=DockStyle.Fill,Text="Plik może zawierać dane ukryte na ekranie, w tym obiekty widoczne na liście jako „???”.",ForeColor=EditorTheme.LinkText};
            Layout.RowStyles.Add(new RowStyle(SizeType.Absolute,63));
            Layout.Controls.Add(notice,0,2);Layout.SetColumnSpan(notice,3);
            Buttons(3,()=>{if(Fields!=0)DialogResult=DialogResult.OK;});
            fields.ItemCheck+=(s,e)=>Ok.Enabled=fields.CheckedItems.Count+(e.NewValue==CheckState.Checked?1:0)-(e.CurrentValue==CheckState.Checked?1:0)>0;
        }
    }

    public sealed partial class MainWindow
    {
        void ExportHexInformation()
        {
            RunExport(()=>{
                using(var dialog=new HexReportDialog())
                {
                    if(RunModal(()=>dialog.ShowDialog(this))!=DialogResult.OK)return;
                    var format=dialog.Format;
                    var report=new HexReport(map,dialog.Fields,format!=HexReportFormat.Txt,needsFirstSave);
                    if(report.Sections.Count==0)
                    {
                        ShowEditorMessage("Brak heksów z wybranymi informacjami.","Eksport informacji",MessageBoxButtons.OK,MessageBoxIcon.Information);
                        return;
                    }
                    string extension=format.ToString().ToLowerInvariant();
                    var destination=ChooseExport("Zapisz informacje o heksach",extension,Path.Combine(LibraryPaths.Root,"Exports","Text"),format.ToString());
                    if(destination==null)return;
                    UseWaitCursor=true;
                    try{destination.Write(path=>{
                        if(format==HexReportFormat.Txt)report.WriteText(path);
                        else if(format==HexReportFormat.Docx)DocxReport.Save(report,path);
                        else PdfReport.Save(report,path);
                    });}
                    finally{UseWaitCursor=false;}
                    ExportSucceeded("Informacje o heksach ("+format.ToString().ToUpperInvariant()+")",destination.Path);
                }
            });
        }
    }
}
