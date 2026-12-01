using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace HexMapEditor
{
    internal enum MapImageFrame { Map, Everything, Viewport }

    internal sealed class ImageExportGeometry
    {
        internal const int DefaultHexPixels=32;
        const int MaxSide=16384;
        const long MaxPixels=48L*1024*1024;
        internal readonly Size Size;
        internal readonly PointF Origin;
        internal readonly float Scale;

        internal ImageExportGeometry(RectangleF world,int hexPixels)
        {
            Scale=hexPixels/56f; // Maximum diameter of a radius-28 hex.
            double width=Math.Ceiling(world.Width*(double)Scale),height=Math.Ceiling(world.Height*(double)Scale);
            if(width<1||height<1||Double.IsNaN(width)||Double.IsNaN(height)||width>MaxSide||height>MaxSide||width*height>MaxPixels)
                throw new InvalidDataException("Obraz przekracza 16 384 px na bok lub 48 Mi pikseli. Zmniejsz rozmiar heksa albo wybierz mniejszy kadr.");
            Size=new Size((int)width,(int)height);
            Origin=new PointF(-world.Left*Scale,-world.Top*Scale);
        }
    }

    internal sealed class MapImageExportDialog : EditorDialog
    {
        readonly ComboBox format=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
        readonly ComboBox frame=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
        readonly ScrubNumber pixels=new ScrubNumber{Minimum=1,Maximum=4096,Value=ImageExportGeometry.DefaultHexPixels};
        readonly SwitchBox background=new SwitchBox{Text="Renderuj tło"};
        readonly Label dimensions=new Label{AutoSize=false,Height=46};
        readonly Func<MapImageFrame,int,ImageExportGeometry> geometry;
        internal MapImageFrame Frame{get{return (MapImageFrame)frame.SelectedIndex;}}
        internal bool Png{get{return format.SelectedIndex==0;}}
        internal bool Background{get{return background.Checked;}}
        internal ImageExportGeometry Output{get;private set;}

        internal MapImageExportDialog(bool hasBackground,Func<MapImageFrame,int,ImageExportGeometry> geometry):base("Eksport obrazu mapy",270)
        {
            this.geometry=geometry;
            format.Items.AddRange(new object[]{"PNG","JPEG"});
            frame.Items.AddRange(new object[]{"Tylko mapa","Mapa i elementy poza nią","Bieżący widok"});
            format.SelectedIndex=frame.SelectedIndex=0;
            background.Checked=hasBackground;
            Row(0,"Format",format,true);Row(1,"Kadr",frame,true);Row(2,"Średnica heksa (px)",pixels,false);
            Row(3,"",background,true);Row(4,"Wynik",dimensions,true);
            Layout.RowStyles[4].Height=45;
            Buttons(5,()=>{if(pixels.CommitText()&&UpdateSize())DialogResult=DialogResult.OK;});
            frame.SelectedIndexChanged+=(s,e)=>UpdateSize();
            pixels.ValueChanged+=(s,e)=>UpdateSize();
            UpdateSize();
        }
        bool UpdateSize()
        {
            try
            {
                Output=geometry(Frame,(int)pixels.Value);dimensions.ForeColor=Color.WhiteSmoke;
                dimensions.Text=Output.Size.Width+" × "+Output.Size.Height+" px";return true;
            }
            catch(InvalidDataException error)
            {
                Output=null;dimensions.ForeColor=EditorTheme.ErrorText;dimensions.Text=error.Message;return false;
            }
        }
    }

    public sealed partial class MainWindow
    {
        ImageExportGeometry ExportGeometry(MapImageFrame frame,int pixels)
        {
            RectangleF world;
            if(frame==MapImageFrame.Viewport)
                world=new RectangleF(-pan.X/scale,-pan.Y/scale,canvas.ClientSize.Width/scale,canvas.ClientSize.Height/scale);
            else world=frame==MapImageFrame.Everything?EverythingBounds():MapBounds();
            return new ImageExportGeometry(world,pixels);
        }

        void WriteMapImage(string path,ImageExportGeometry output,bool png,bool background)
        {
            var area=new Rectangle(Point.Empty,output.Size);
            using(var bitmap=new Bitmap(area.Width,area.Height,png?PixelFormat.Format32bppPArgb:PixelFormat.Format24bppRgb))
            {
                using(var graphics=Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode=SmoothingMode.AntiAlias;
                    graphics.Clear(png&&!background?Color.Transparent:canvas.BackColor);
                    if(background&&map.Background!=null)
                        using(var image=BackgroundRenderer.Render(map.Background,area.Size))
                        using(var attributes=new ImageAttributes())
                        {
                            attributes.SetColorMatrix(new ColorMatrix { Matrix33=map.Background.Opacity/100f });
                            graphics.DrawImage(image,area,0,0,image.Width,image.Height,GraphicsUnit.Pixel,attributes);
                        }
                    DrawMapLayers(graphics,area,area,output.Origin,output.Scale,true);
                    if(!hideInk)
                    {
                        graphics.TranslateTransform(output.Origin.X,output.Origin.Y);
                        graphics.ScaleTransform(output.Scale,output.Scale);
                        InkLayerRenderer.Draw(graphics,map.Ink,null,area,false,false);
                    }
                }
                bitmap.Save(path,png?ImageFormat.Png:ImageFormat.Jpeg);
            }
        }
        void ExportMapImage()
        {
            RunExport(()=>{
                using(var dialog=new MapImageExportDialog(!hideBackground,ExportGeometry))
                {
                    if(RunModal(()=>dialog.ShowDialog(this))!=DialogResult.OK)return;
                    var destination=ChooseExport("Zapisz obraz mapy",dialog.Png?"png":"jpg",Path.Combine(LibraryPaths.Root,"Exports","Images"),dialog.Png?"Obraz PNG":"Obraz JPEG");
                    if(destination==null)return;
                    UseWaitCursor=true;
                    try{destination.Write(path=>WriteMapImage(path,dialog.Output,dialog.Png,dialog.Background));}
                    finally{UseWaitCursor=false;}
                    statusLabel.Text="Zapisano obraz: "+destination.Path;
                }
            });
        }
    }
}
