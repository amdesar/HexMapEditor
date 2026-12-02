using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace HexMapEditor
{
    internal sealed class DocxReport
    {
        static readonly XNamespace W="http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        static readonly XNamespace R="http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        static readonly XNamespace WP="http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing";
        static readonly XNamespace A="http://schemas.openxmlformats.org/drawingml/2006/main";
        static readonly XNamespace Pic="http://schemas.openxmlformats.org/drawingml/2006/picture";
        static readonly XNamespace Rel="http://schemas.openxmlformats.org/package/2006/relationships";
        static readonly XNamespace Types="http://schemas.openxmlformats.org/package/2006/content-types";
        readonly XElement relations=new XElement(Rel+"Relationships");
        readonly XElement numbering=new XElement(W+"numbering");
        readonly ZipArchive zip;
        int pictureIndex,listIndex;

        DocxReport(ZipArchive zip){this.zip=zip;}

        internal static void Save(HexReport report,string path)
        {
            using(var file=new FileStream(path,FileMode.Create,FileAccess.Write))
            using(var zip=new ZipArchive(file,ZipArchiveMode.Create))
                new DocxReport(zip).Write(report);
        }

        void Write(HexReport report)
        {
            var body=new XElement(W+"body",report.Blocks().SelectMany(node=>Block(node,600,0,0)),
                new XElement(W+"sectPr",
                    new XElement(W+"pgSz",new XAttribute(W+"w",11906),new XAttribute(W+"h",16838)),
                    new XElement(W+"pgMar",new XAttribute(W+"top",1080),new XAttribute(W+"right",1080),
                        new XAttribute(W+"bottom",1080),new XAttribute(W+"left",1080))));
            Xml("word/document.xml",new XElement(W+"document",body));
            Xml("_rels/.rels",new XElement(Rel+"Relationships",Relationship("main","officeDocument","word/document.xml")));
            var types=new XElement(Types+"Types",DefaultType("rels","application/vnd.openxmlformats-package.relationships+xml"),
                DefaultType("xml","application/xml"),DefaultType("png","image/png"),
                OverrideType("/word/document.xml","application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"));
            if(listIndex!=0)
            {
                Xml("word/numbering.xml",numbering);
                relations.Add(Relationship("numbering","numbering","numbering.xml"));
                types.Add(OverrideType("/word/numbering.xml","application/vnd.openxmlformats-officedocument.wordprocessingml.numbering+xml"));
            }
            Xml("word/_rels/document.xml.rels",relations);
            Xml("[Content_Types].xml",types);
        }
        static XElement DefaultType(string extension,string type)
        { return new XElement(Types+"Default",new XAttribute("Extension",extension),new XAttribute("ContentType",type)); }
        static XElement OverrideType(string part,string type)
        { return new XElement(Types+"Override",new XAttribute("PartName",part),new XAttribute("ContentType",type)); }
        static XElement Relationship(string id,string type,string target)
        {
            return new XElement(Rel+"Relationship",new XAttribute("Id",id),new XAttribute("Type",R.NamespaceName+"/"+type),new XAttribute("Target",target));
        }
        void Xml(string part,XElement root)
        {
            using(var entry=zip.CreateEntry(part,CompressionLevel.Optimal).Open())
                new XDocument(root).Save(entry,SaveOptions.DisableFormatting);
        }
        static XElement Value(string property,object value)
        { return new XElement(W+property,new XAttribute(W+"val",value)); }

        IEnumerable<XElement> Block(RichNode node,double width,int indent,int list)
        {
            if(node.Kind=="table")
            {
                int columns=node.Children.Max(row=>row.Children.Count);
                int cellWidth=(int)(width*15/columns);
                var table=new XElement(W+"tbl",new XElement(W+"tblPr",new XElement(W+"tblW",new XAttribute(W+"w",(int)(width*15)),new XAttribute(W+"type","dxa")),
                    new XElement(W+"tblBorders",new[]{"top","left","bottom","right","insideH","insideV"}.Select(side=>new XElement(W+side,
                        new XAttribute(W+"val","single"),new XAttribute(W+"sz",4),new XAttribute(W+"color","9BA5B5"))))),
                    new XElement(W+"tblGrid",Enumerable.Range(0,columns).Select(index=>new XElement(W+"gridCol",new XAttribute(W+"w",cellWidth)))));
                foreach(var row in node.Children)
                {
                    var target=new XElement(W+"tr");
                    for(int i=0;i<columns;i++)
                    {
                        var cell=new XElement(W+"tc",new XElement(W+"tcPr",new XElement(W+"tcW",new XAttribute(W+"w",cellWidth),new XAttribute(W+"type","dxa"))));
                        if(i<row.Children.Count)cell.Add(row.Children[i].Children.SelectMany(child=>Block(child,Math.Max(1,cellWidth/15.0-10),0,0)));
                        if(cell.Elements().Last().Name!=W+"p")cell.Add(new XElement(W+"p"));
                        target.Add(cell);
                    }
                    table.Add(target);
                }
                yield return table;
                yield break;
            }
            if(node.Kind=="list")
            {
                int number=AddNumbering(node.Marker=="decimal",node.Start,indent);
                foreach(var item in node.Children)
                {
                    if(item.Children.Count==0||item.Children[0].Kind!="paragraph")
                        yield return Paragraph(new RichNode(),width,indent,number);
                    bool first=true;
                    foreach(var child in item.Children)
                    {
                        foreach(var paragraph in Block(child,width,first?indent:indent+1,first?number:0))yield return paragraph;
                        first=false;
                    }
                }
                yield break;
            }
            yield return Paragraph(node,width,indent,list);
        }

        int AddNumbering(bool ordered,int start,int indent)
        {
            int id=++listIndex;
            var definition=new XElement(W+"abstractNum",new XAttribute(W+"abstractNumId",id),
                new XElement(W+"lvl",new XAttribute(W+"ilvl",0),Value("start",Math.Max(1,start)),Value("numFmt",ordered?"decimal":"bullet"),
                    Value("lvlText",ordered?"%1.":"•"),Value("lvlJc","left"),
                    new XElement(W+"pPr",new XElement(W+"ind",new XAttribute(W+"left",(indent+1)*320),new XAttribute(W+"hanging",250)))));
            var firstInstance=numbering.Element(W+"num");
            if(firstInstance==null)numbering.Add(definition);else firstInstance.AddBeforeSelf(definition);
            numbering.Add(new XElement(W+"num",new XAttribute(W+"numId",id),Value("abstractNumId",id)));
            return id;
        }

        XElement Paragraph(RichNode node,double width,int indent,int list)
        {
            string alignment=node.Alignment=="Justify"?"both":(node.Alignment??"Left").ToLowerInvariant();
            bool title=node.Kind=="report-title";
            bool heading=node.Kind=="report-heading";
            bool metadata=node.Kind=="report-metadata";
            bool endOfHeader=metadata&&node.Marker=="separator";
            var properties=new XElement(W+"pPr",
                title||metadata||heading&&node.Bold||node.Kind=="report-description"?new XElement(W+"keepNext"):null,
                title||metadata||heading?new XElement(W+"keepLines"):null,
                list==0?null:new XElement(W+"numPr",Value("ilvl",0),Value("numId",list)),
                endOfHeader||heading&&node.Marker=="separator"?
                    new XElement(W+"pBdr",new XElement(W+(endOfHeader?"bottom":"top"),new XAttribute(W+"val","single"),new XAttribute(W+"sz",4),
                        new XAttribute(W+"space",4),new XAttribute(W+"color","AAB4BF"))):null,
                new XElement(W+"spacing",new XAttribute(W+"before",heading?150:0),new XAttribute(W+"after",endOfHeader?200:85)),
                indent==0||list!=0?null:new XElement(W+"ind",new XAttribute(W+"left",indent*320)),Value("jc",alignment));
            var paragraph=new XElement(W+"p",properties);
            foreach(var child in node.Children)
            {
                if(child.Kind=="break")paragraph.Add(new XElement(W+"r",new XElement(W+"br")));
                else if(child.Kind=="image")paragraph.Add(Picture(child,width));
                else paragraph.Add(Run(child));
            }
            return paragraph;
        }

        static XElement Run(RichNode node)
        {
            var properties=new XElement(W+"rPr",new XElement(W+"rFonts",new XAttribute(W+"ascii","Arial"),new XAttribute(W+"hAnsi","Arial")),
                node.Bold?new XElement(W+"b"):null,node.Italic?new XElement(W+"i"):null,node.Strike?new XElement(W+"strike"):null,
                Value("sz",Math.Max(2,(int)Math.Round(node.Size*1.5))),node.Underline?Value("u","single"):null);
            var parts=Regex.Split(ValidXmlText(node.Text??""),"(\r\n|\r|\n|\t)");
            return new XElement(W+"r",properties,parts.Where(value=>value.Length!=0).Select(value=>
                value=="\t"?new XElement(W+"tab"):value=="\n"||value[0]=='\r'?new XElement(W+"br"):
                    new XElement(W+"t",new XAttribute(XNamespace.Xml+"space","preserve"),value)));
        }
        static string ValidXmlText(string value)
        {
            var text=new StringBuilder(value.Length);
            for(int i=0;i<value.Length;i++)
            {
                char ch=value[i];
                if(Char.IsHighSurrogate(ch)&&i+1<value.Length&&Char.IsLowSurrogate(value[i+1]))text.Append(ch).Append(value[++i]);
                else text.Append(XmlConvert.IsXmlChar(ch)?ch:'\uFFFD');
            }
            return text.ToString();
        }

        XElement Picture(RichNode node,double width)
        {
            byte[] data=NoteImages.Validate(node);
            int id=++pictureIndex;
            string filename="image"+id+".png",relationship="picture"+id;
            ProjectExport.WriteEntry(zip,"word/media/"+filename,data,CompressionLevel.NoCompression);
            relations.Add(Relationship(relationship,"image","media/"+filename));
            double ratio=(double)Dimension(data,20)/Dimension(data,16);
            long cx=(long)(Math.Min(Math.Min(node.DisplayWidth,width),680/ratio)*9525);
            long cy=(long)(cx*ratio);
            return new XElement(W+"r",new XElement(W+"drawing",
                new XElement(WP+"inline",new XElement(WP+"extent",new XAttribute("cx",cx),new XAttribute("cy",cy)),
                    new XElement(WP+"docPr",new XAttribute("id",id),new XAttribute("name","Obraz "+id)),
                    new XElement(A+"graphic",new XElement(A+"graphicData",new XAttribute("uri",Pic.NamespaceName),
                        new XElement(Pic+"pic",new XElement(Pic+"nvPicPr",new XElement(Pic+"cNvPr",new XAttribute("id",id),new XAttribute("name",filename)),new XElement(Pic+"cNvPicPr")),
                            new XElement(Pic+"blipFill",new XElement(A+"blip",new XAttribute(R+"embed",relationship)),new XElement(A+"stretch",new XElement(A+"fillRect"))),
                            new XElement(Pic+"spPr",new XElement(A+"xfrm",new XElement(A+"off",new XAttribute("x",0),new XAttribute("y",0)),
                                new XElement(A+"ext",new XAttribute("cx",cx),new XAttribute("cy",cy))),
                                new XElement(A+"prstGeom",new XAttribute("prst","rect"),new XElement(A+"avLst")))))))));
        }
        internal static int Dimension(byte[] data,int at){return data[at]<<24|data[at+1]<<16|data[at+2]<<8|data[at+3];}
    }
}
