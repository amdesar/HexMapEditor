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
        internal const int DefaultHexPixels=256,MaxHexPixels=4096;
        const int MaxSide=16384;
        const long MaxPixels=48L*1024*1024;
        internal readonly Size Size;
        internal readonly PointF Origin;
        internal readonly float Scale;
        internal readonly int HexPixels;

        internal ImageExportGeometry(RectangleF world,int hexPixels)
        {
            Size size;
            if(!TrySize(world,hexPixels,out size))
                throw new InvalidDataException("Obraz przekracza 16 384 px na bok lub 48 Mi pikseli. Zmniejsz rozmiar heksa albo wybierz mniejszy kadr.");
            HexPixels=hexPixels;
            Scale=Zoom(hexPixels);
            Size=size;
            Origin=new PointF(-world.Left*Scale,-world.Top*Scale);
        }
        static float Zoom(int hexPixels){return hexPixels/(2*MainWindow.BaseRadius);}
        static bool TrySize(RectangleF world,int hexPixels,out Size size)
        {
            size=Size.Empty;
            if(hexPixels<1||hexPixels>MaxHexPixels)return false;
            double zoom=Zoom(hexPixels);
            double width=Math.Ceiling(world.Width*zoom),height=Math.Ceiling(world.Height*zoom);
            if(!(width>=1&&height>=1&&width<=MaxSide&&height<=MaxSide&&width*height<=MaxPixels))return false;
            size=new Size((int)width,(int)height);return true;
        }
        // Both GDI+ encoders share the export allocation policy.
        internal static int Maximum(RectangleF world)
        {
            int low=0,high=MaxHexPixels;
            while(low<high)
            {
                int candidate=(low+high+1)/2;
                Size ignored;
                if(TrySize(world,candidate,out ignored))low=candidate;else high=candidate-1;
            }
            return low;
        }
    }

    internal sealed class MapImageExportDialog : EditorDialog
    {
        readonly ComboBox format=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
        readonly ComboBox frame=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
        readonly ScrubNumber pixels=new ScrubNumber{Minimum=1,Maximum=Decimal.MaxValue,Value=ImageExportGeometry.DefaultHexPixels};
        readonly SwitchBox background=new SwitchBox{Text="Renderuj tło"};
        readonly Label dimensions=new Label{AutoSize=false,Height=46};
        readonly Func<MapImageFrame,RectangleF> bounds;
        readonly Button maximumButton=new EditorButton{Text="Ustaw maksymalną",Dock=DockStyle.Fill};
        RectangleF world;
        int maximum;
        bool defaultLimited;
        internal MapImageFrame Frame{get{return (MapImageFrame)frame.SelectedIndex;}}
        internal bool Png{get{return format.SelectedIndex==0;}}
        internal bool Background{get{return background.Checked;}}
        internal ImageExportGeometry Output{get;private set;}

        internal MapImageExportDialog(bool hasBackground,Func<MapImageFrame,RectangleF> bounds):base("Eksport obrazu mapy",306)
        {
            this.bounds=bounds;
            format.Items.AddRange(new object[]{"PNG","JPEG"});
            frame.Items.AddRange(new object[]{"Tylko mapa","Mapa i elementy poza nią","Bieżący widok"});
            format.SelectedIndex=frame.SelectedIndex=0;
            background.Checked=hasBackground;
            Row(0,"Format",format,true);Row(1,"Kadr",frame,true);Row(2,"Średnica heksa (px)",pixels,false);
            maximumButton.Margin=new Padding(8,5,3,5);Layout.Controls.Add(maximumButton,2,2);
            Row(3,"",background,true);Row(4,"Wynik",dimensions,true);
            Layout.RowStyles[4].Height=76;
            Buttons(5,()=>{if(pixels.CommitText()&&UpdateSize())DialogResult=DialogResult.OK;});
            world=bounds(Frame);maximum=ImageExportGeometry.Maximum(world);
            defaultLimited=maximum<ImageExportGeometry.DefaultHexPixels;
            pixels.Value=Math.Max(1,Math.Min(maximum,ImageExportGeometry.DefaultHexPixels));
            frame.SelectedIndexChanged+=(s,e)=>ChangeLimits();
            format.SelectedIndexChanged+=(s,e)=>ChangeLimits();
            pixels.ValueChanged+=(s,e)=>{defaultLimited=false;UpdateSize();};
            maximumButton.Click+=(s,e)=>{if(maximum!=0){defaultLimited=false;pixels.Value=maximum;UpdateSize();}};
            UpdateSize();
        }
        void ChangeLimits()
        {
            defaultLimited=false;world=bounds(Frame);maximum=ImageExportGeometry.Maximum(world);UpdateSize();
        }
        bool UpdateSize()
        {
            bool valid=maximum>0&&pixels.Value<=maximum;
            maximumButton.Enabled=maximum!=0;Ok.Enabled=valid;
            Output=valid?new ImageExportGeometry(world,(int)pixels.Value):null;
            dimensions.ForeColor=valid?Color.WhiteSmoke:EditorTheme.ErrorText;
            var limit="Maksimum: "+maximum+" px na heks.";
            dimensions.Text=maximum==0?"Kadr przekracza limit nawet przy 1 px na heks. Wybierz mniejszy kadr.":
                !valid?limit+" Użyj niższej wartości lub wybierz mniejszy kadr.":
                Output.Size.Width+" × "+Output.Size.Height+" px\r\n"+limit+
                (defaultLimited?"\r\nSkala startowa ograniczona wymiarami lub budżetem obrazu.":"");
            return valid;
        }
    }

    public sealed partial class MainWindow
    {
        RectangleF ExportWorldBounds(MapImageFrame frame)
        {
            if(frame==MapImageFrame.Viewport)
                return new RectangleF(-pan.X/scale,-pan.Y/scale,canvas.ClientSize.Width/scale,canvas.ClientSize.Height/scale);
            return frame==MapImageFrame.Everything?EverythingBounds():MapBounds();
        }
        ImageExportGeometry ExportGeometry(MapImageFrame frame,int pixels){return new ImageExportGeometry(ExportWorldBounds(frame),pixels);}

        void WriteMapImage(string path,ImageExportGeometry output,bool png,bool background)
        {
            var area=new Rectangle(Point.Empty,output.Size);
            using(var bitmap=new Bitmap(area.Width,area.Height,png?PixelFormat.Format32bppPArgb:PixelFormat.Format24bppRgb))
            {
                using(var graphics=Graphics.FromImage(bitmap))
                using(var tiles=new ExportTiles(output.HexPixels,map.Orientation=="FlatTop"))
                {
                    graphics.SmoothingMode=SmoothingMode.AntiAlias;
                    graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    graphics.Clear(png&&!background?Color.Transparent:canvas.BackColor);
                    if(background&&map.Background!=null)
                        BackgroundRenderer.DrawExport(graphics,map.Background,area);
                    DrawMapLayers(graphics,area,area,output.Origin,output.Scale,true,tiles);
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
                using(var dialog=new MapImageExportDialog(!hideBackground,ExportWorldBounds))
                {
                    if(RunModal(()=>dialog.ShowDialog(this))!=DialogResult.OK)return;
                    var destination=ChooseExport("Zapisz obraz mapy",dialog.Png?"png":"jpg",Path.Combine(LibraryPaths.Root,"Exports","Images"),dialog.Png?"Obraz PNG":"Obraz JPEG");
                    if(destination==null)return;
                    UseWaitCursor=true;
                    try{destination.Write(path=>WriteMapImage(path,dialog.Output,dialog.Png,dialog.Background));}
                    finally{UseWaitCursor=false;}
                    ExportSucceeded(dialog.Png?"Obraz mapy (PNG)":"Obraz mapy (JPEG)",destination.Path);
                }
            });
        }
    }
}
