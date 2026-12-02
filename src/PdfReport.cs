using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace HexMapEditor
{
    internal static class PdfReport
    {
        static readonly Lazy<Assembly> dependency=new Lazy<Assembly>(()=>
        {
            using(var stream=typeof(PdfReport).Assembly.GetManifestResourceStream("HexMapEditor.PdfSharp-gdi.dll"))
            using(var bytes=new MemoryStream())
            {
                if(stream==null)throw new IOException("Nie znaleziono osadzonej biblioteki PDFsharp.");
                stream.CopyTo(bytes);
                return Assembly.Load(bytes.ToArray());
            }
        });

        static PdfReport()
        {
            AppDomain.CurrentDomain.AssemblyResolve+=(sender,args)=>{
                var name=new AssemblyName(args.Name);
                if(name.Name!="PdfSharp-gdi"||!AssemblyName.ReferenceMatchesDefinition(name,dependency.Value.GetName()))return null;
                return dependency.Value;
            };
        }

        internal static void Save(HexReport report,string path)
        {
            PdfReportWriter.Save(report,path);
        }
    }

    internal sealed class PdfReportWriter : IDisposable
    {
        const double Margin=52,PageWidth=595.28,PageHeight=841.89;
        const double ContentsWidth=PageWidth-2*Margin;
        const double ContentsHeight=PageHeight-2*Margin;
        readonly PdfDocument document=new PdfDocument();
        readonly XGraphics measure=XGraphics.CreateMeasureContext(new XSize(PageWidth,PageHeight),XGraphicsUnit.Point,XPageDirection.Downwards);
        readonly Dictionary<Tuple<double,XFontStyle>,XFont> fonts=new Dictionary<Tuple<double,XFontStyle>,XFont>();
        static readonly Regex Token=new Regex(@"\r\n|\r|\n|[^\S\r\n]+|\S+",RegexOptions.CultureInvariant);
        static readonly XPen TableEdge=new XPen(XColors.SlateGray,.5);
        XGraphics graphics;
        double position;

        sealed class Band
        {
            internal double Height;
            internal Action<XGraphics,double,double> Draw;
            internal Band(double height,Action<XGraphics,double,double> draw=null){Height=height;Draw=draw;}
        }
        sealed class Piece
        {
            internal string Text;
            internal XFont Font;
            internal double Width;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void Save(HexReport report,string path)
        {
            using(var writer=new PdfReportWriter())
            {
                writer.document.Info.Title=report.Title;
                foreach(var block in report.HeaderBlocks())
                    foreach(var band in writer.Layout(block,ContentsWidth))writer.Place(band);
                writer.Place(new Band(16,(g,x,y)=>g.DrawLine(TableEdge,x,y+4,x+ContentsWidth,y+4)));
                for(int i=0;i<report.Sections.Count;i++)
                    writer.WriteSection(report.SectionBlocks(report.Sections[i],i!=0));
                writer.EndPage();
                writer.document.Save(path);
            }
        }
        void WriteSection(IEnumerable<RichNode> section)
        {
            var blocks=section.ToArray();
            var layout=blocks.Select(block=>Layout(block,ContentsWidth).ToArray()).ToArray();
            double height=layout.Sum(bands=>bands.Sum(b=>b.Height));
            double gap=blocks[0].Marker=="separator"?12:0;
            double opening=layout[0].Sum(b=>b.Height)+
                (layout.Length<2?0:blocks[1].Kind=="report-description"?
                    layout[1].Sum(b=>b.Height)+FirstContent(layout,2):FirstContent(layout,1));
            double required=height<=ContentsHeight?height:opening;
            if(graphics!=null&&position+gap+required>PageHeight-Margin)EndPage();
            if(gap!=0&&graphics!=null)
                Place(new Band(gap,(g,x,y)=>g.DrawLine(TableEdge,x,y+3,x+ContentsWidth,y+3)));
            for(int i=0;i<layout.Length;i++)
            {
                if(blocks[i].Kind=="report-description"&&i>1&&graphics!=null&&
                    position+layout[i].Sum(b=>b.Height)+FirstContent(layout,i+1)>PageHeight-Margin)
                    EndPage();
                foreach(var band in layout[i])Place(band);
            }
        }
        static double FirstContent(Band[][] layout,int start)
        {
            double height=0;
            for(int i=start;i<layout.Length;i++)foreach(var band in layout[i])
            {
                height+=band.Height;
                if(band.Draw!=null)return height;
            }
            return height;
        }
        public void Dispose()
        {
            EndPage();measure.Dispose();document.Dispose();
        }
        void EndPage(){if(graphics!=null){graphics.Dispose();graphics=null;}}
        void Place(Band band)
        {
            if(graphics==null||position+band.Height>PageHeight-Margin)
            {
                if(band.Draw==null)return;
                EndPage();
                var page=document.AddPage();page.Width=PageWidth;page.Height=PageHeight;
                graphics=XGraphics.FromPdfPage(page);
                position=Margin;
            }
            if(band.Draw!=null)band.Draw(graphics,Margin,position);
            position+=band.Height;
        }

        XFont Font(double size,XFontStyle style)
        {
            var key=Tuple.Create(size,style);
            XFont font;
            if(!fonts.TryGetValue(key,out font))
            {
                font=new XFont("Arial",size,style,new XPdfFontOptions(PdfFontEncoding.Unicode));
                fonts.Add(key,font);
            }
            return font;
        }
        XFont Font(RichNode node)
        {
            return Font(Math.Max(1,node.Size*.75),(node.Bold?XFontStyle.Bold:XFontStyle.Regular)|
                (node.Italic?XFontStyle.Italic:0)|(node.Underline?XFontStyle.Underline:0)|(node.Strike?XFontStyle.Strikeout:0));
        }

        IEnumerable<Band> Layout(RichNode block,double width)
        {
            switch(block.Kind)
            {
                case "table":
                    foreach(var band in Table(block,width))yield return band;
                    break;
                case "list":
                    int number=block.Start;
                    double indent=Math.Min(22,width/3);
                    foreach(var item in block.Children)
                    {
                        string label=block.Marker=="decimal"?(number++).ToString(CultureInfo.InvariantCulture)+".":"•";
                        bool first=true;
                        foreach(var band in item.Children.SelectMany(child=>Layout(child,width-indent)))
                        {
                            var current=band;
                            bool marker=first;first=false;
                            yield return new Band(current.Height,(g,x,y)=>{
                                if(marker)g.DrawString(label,Font(9,XFontStyle.Regular),XBrushes.Black,x,y+9);
                                if(current.Draw!=null)current.Draw(g,x+indent,y);
                            });
                        }
                    }
                    break;
                default:
                    foreach(var band in Paragraph(block,width))yield return band;
                    break;
            }
            yield return new Band(4);
        }

        IEnumerable<Band> Paragraph(RichNode paragraph,double width)
        {
            var line=new List<Piece>();
            double used=0;
            foreach(var run in paragraph.Children)
            {
                if(run.Kind=="image"||run.Kind=="break")
                {
                    if(line.Count>0||run.Kind=="break")yield return TextLine(line,width,paragraph.Alignment,false);
                    line.Clear();used=0;
                    if(run.Kind=="image")yield return Picture(run,width,paragraph.Alignment);
                    continue;
                }
                var font=Font(run);
                foreach(Match token in Token.Matches(run.Text??""))
                {
                    if(token.Value[0]=='\n'||token.Value[0]=='\r')
                    {
                        yield return TextLine(line,width,paragraph.Alignment,false);
                        line.Clear();used=0;continue;
                    }
                    string value=token.Value.Replace("\t","    ");
                    foreach(var piece in Split(value,font,width))
                    {
                        if(used+piece.Width>width&&line.Count>0)
                        {
                            yield return TextLine(line,width,paragraph.Alignment,true);
                            line.Clear();used=0;
                            if(String.IsNullOrWhiteSpace(piece.Text))continue;
                        }
                        used+=piece.Width;line.Add(piece);
                    }
                }
            }
            if(line.Count!=0||paragraph.Children.Count==0)yield return TextLine(line,width,paragraph.Alignment,false);
        }

        IEnumerable<Piece> Split(string text,XFont font,double width)
        {
            double measured=measure.MeasureString(text,font).Width;
            if(measured<=width){yield return new Piece{Text=text,Font=font,Width=measured};yield break;}
            var letters=StringInfo.GetTextElementEnumerator(text);
            while(letters.MoveNext())
            {
                string letter=letters.GetTextElement();
                var drawn=font;
                double size=measure.MeasureString(letter,drawn).Width;
                if(size>width)
                {
                    drawn=Font(Math.Max(1,Math.Floor(font.Size*width/size)),font.Style);
                    size=measure.MeasureString(letter,drawn).Width;
                }
                yield return new Piece{Text=letter,Font=drawn,Width=size};
            }
        }
        static double AlignmentOffset(string alignment,double available)
        { return alignment=="Center"?available/2:alignment=="Right"?available:0; }

        Band TextLine(List<Piece> line,double width,string alignment,bool wrapped)
        {
            var parts=line.ToArray();
            if(parts.Length==0)return new Band(10);
            double max=parts.Max(piece=>piece.Font.Size);
            double spare=Math.Max(0,width-parts.Sum(piece=>piece.Width));
            int blanks=alignment=="Justify"&&wrapped?parts.Count(piece=>String.IsNullOrWhiteSpace(piece.Text)):0;
            return new Band(max*1.35,(g,x,y)=>{
                double left=x+AlignmentOffset(alignment,spare);
                // Draw consecutive same-style tokens together so text extraction and search
                // see actual text runs, including their spaces.
                for(int at=0;at<parts.Length;)
                {
                    int first=at;
                    var font=parts[at].Font;
                    double advance=0;
                    var text=new System.Text.StringBuilder();
                    do
                    {
                        bool gap=blanks!=0&&String.IsNullOrWhiteSpace(parts[at].Text);
                        text.Append(parts[at].Text);advance+=parts[at++].Width;
                        if(gap){advance+=spare/blanks;break;}
                    }while(at<parts.Length&&ReferenceEquals(font,parts[at].Font));
                    if(at>first)g.DrawString(text.ToString(),font,XBrushes.Black,left,y+max,XStringFormats.BaseLineLeft);
                    left+=advance;
                }
            });
        }
        Band Picture(RichNode image,double width,string alignment)
        {
            byte[] data=NoteImages.Validate(image);
            double ratio=(double)DocxReport.Dimension(data,20)/DocxReport.Dimension(data,16);
            double w=Math.Min(Math.Min(width,image.DisplayWidth*.75),(ContentsHeight-72)/ratio),h=w*ratio;
            return new Band(h+4,(g,x,y)=>{
                using(var stream=new MemoryStream(data,false))
                using(var bitmap=XImage.FromStream(stream))
                    g.DrawImage(bitmap,x+AlignmentOffset(alignment,width-w),y,w,h);
            });
        }

        IEnumerable<Band> Table(RichNode table,double width)
        {
            int columns=table.Children.Max(row=>row.Children.Count);
            double column=width/columns,padding=Math.Min(4,column/5);
            foreach(var row in table.Children)
            {
                var cells=row.Children.Select(cell=>{
                    var bands=cell.Children.SelectMany(child=>Layout(child,column-2*padding)).ToList();
                    if(bands.Count!=0&&bands[bands.Count-1].Draw==null)bands.RemoveAt(bands.Count-1);
                    return bands;
                }).ToArray();
                int lines=Math.Max(1,cells.Max(bands=>bands.Count));
                for(int index=0;index<lines;index++)
                {
                    int current=index;
                    double height=Math.Max(12,cells.Select(cell=>current<cell.Count?cell[current].Height:0).Max());
                    yield return new Band(height+2,(g,x,y)=>{
                        if(current==0)g.DrawLine(TableEdge,x,y,x+width,y);
                        if(current==lines-1)g.DrawLine(TableEdge,x,y+height+2,x+width,y+height+2);
                        for(int col=0;col<=columns;col++)g.DrawLine(TableEdge,x+col*column,y,x+col*column,y+height+2);
                        for(int col=0;col<cells.Length;col++)
                            if(current<cells[col].Count&&cells[col][current].Draw!=null)
                                cells[col][current].Draw(g,x+col*column+padding,y+1);
                    });
                }
            }
        }
    }
}
