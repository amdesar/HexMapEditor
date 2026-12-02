using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace HexMapEditor.Tests
{
    static class Patch0150InkTests
    {
        static Bitmap Render(List<InkStroke> strokes,InkStroke active=null)
        {
            var bitmap=new Bitmap(240,150,PixelFormat.Format32bppPArgb);
            using(var g=Graphics.FromImage(bitmap))
            {
                g.SmoothingMode=SmoothingMode.AntiAlias;
                InkLayerRenderer.Draw(g,strokes,active,new Rectangle(Point.Empty,bitmap.Size));
            }
            return bitmap;
        }
        static void Check(bool success,string detail){if(!success)throw new InvalidDataException(detail);}
        [STAThread]static int Main()
        {
            try
            {
                var dot=new InkStroke{Width=10,Points={new InkPoint(new PointF(20,20))}};
                var arc=new InkStroke{Width=10,Points=Enumerable.Range(0,21).Select(i=>{
                    double angle=i*Math.PI/40;
                    return new InkPoint(new PointF(90+(float)Math.Cos(angle)*40,30+(float)Math.Sin(angle)*40));
                }).ToList()};
                var corner=new InkStroke{Width=10,Points={new InkPoint(new PointF(140,90)),new InkPoint(new PointF(200,90)),new InkPoint(new PointF(200,124))}};
                var strokes=new List<InkStroke>{dot,arc,corner};
                using(var preview=Render(strokes,corner))
                using(var completed=Render(strokes))
                {
                    Check(completed.GetPixel(20,20).A==255&&completed.GetPixel(15,15).A==0,"Square dot.");
                    Check(completed.GetPixel(200,90).A==255&&completed.GetPixel(204,85).A==0,"Square outer corner.");
                    for(int y=78;y<140;y++)for(int x=125;x<220;x++)
                        Check(preview.GetPixel(x,y)==completed.GetPixel(x,y),"Active and completed corners differ.");
                    completed.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ink.png"),ImageFormat.Png);
                }
                var erased=InkGeometry.Erase(strokes,new PointF(175,90),new PointF(175,90),6);
                using(var image=Render(erased))
                    Check(image.GetPixel(175,90).A==0&&image.GetPixel(175,86).A>0,"Round eraser hole failed.");
                Console.WriteLine("ink PASS");return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
            finally{InkLayerRenderer.Clear();}
        }
    }
}
