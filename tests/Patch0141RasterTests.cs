using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace HexMapEditor.Tests
{
    static class Patch0141RasterTests
    {
        static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
        const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
        static object Call(MainWindow window,string method,params object[] args)
        {
            return typeof(MainWindow).GetMethods(Private).Single(m=>m.Name==method&&m.GetParameters().Length==args.Length).Invoke(window,args);
        }
        static MapData Map(int size,string orientation)
        {
            GraphicSource source;
            using(var image=new Bitmap(1024,1024))using(var stream=new MemoryStream())
            {
                using(var graphics=Graphics.FromImage(image))
                {
                    graphics.Clear(Color.DarkSlateBlue);
                    for(int i=0;i<1024;i+=24)graphics.FillRectangle(Brushes.Goldenrod,i,0,9,1024);
                    graphics.DrawLine(Pens.AliceBlue,0,0,1023,1023);
                }
                image.Save(stream,ImageFormat.Png);source=GraphicSources.Import(stream.ToArray());
            }
            var texture=new GraphicDefinition{Source=source,Name="Wzór 1024"};texture.Seal();
            var preset=PresetCatalog.Default();
            var map=MainWindow.CreateProjectData(size,size,orientation,"Próba skali i kotwicy",preset);
            for(int i=0;i<map.Cells.Count;i++)
            {
                if(i%11==0)MapLogic.ApplyTerrain(map.Cells[i],preset.Terrains[1],new FillVariant{Id="wzor",Graphic=texture,GraphicId=texture.Id});
                if(i%37==0)map.Cells[i].Fog=true;
                if(i%47==2)map.Cells[i].Darkness=true;
            }
            var icon=StarterSets.Icons()[0];var obj=StarterSets.Objects()[0];
            map.IconAssets.Add(icon.Asset);map.IconAssets.Add(obj.Asset);
            var tile=map.Cells[size+1];tile.IconId=icon.Asset.Id;tile.IconEntryId=icon.Id;tile.IconName=icon.Name;
            var center=BrushGeometry.Center(map,2,2);
            map.Objects.Add(new MapObject{TemplateId=obj.Id,AssetId=obj.Asset.Id,Name=obj.Name,X=center.X,Y=center.Y,Size=36});
            map.Ink.Add(new InkStroke{Width=4,Points=new System.Collections.Generic.List<InkPoint>{
                new InkPoint(center+new SizeF(-12,0)),new InkPoint(center+new SizeF(0,-12)),
                new InkPoint(center+new SizeF(12,0)),new InkPoint(center+new SizeF(0,12)),
                new InkPoint(center+new SizeF(-12,0))}});
            return map;
        }

        static void Save(MainWindow window,int pixels,bool png,string name)
        {
            var geometry=(ImageExportGeometry)Call(window,"ExportGeometry",MapImageFrame.Map,pixels);
            string path=Path.Combine(Root,name+(png?".png":".jpg"));
            var clock=Stopwatch.StartNew();
            new ExportDestination(path,false).Write(temp=>Call(window,"WriteMapImage",temp,geometry,png,false));
            clock.Stop();
            long peak=Process.GetCurrentProcess().PeakWorkingSet64;
            using(var bitmap=new Bitmap(path))
            {
                if(bitmap.Size!=geometry.Size||bitmap.GetPixel(bitmap.Width/2,bitmap.Height/2).A==0)
                    throw new InvalidDataException("Niepoprawny odczyt obrazu.");
            }
            Console.WriteLine("{0}: {1} px; {2} x {3}; {4:F2} s; {5} B; {6:F1} MiB",
                name,pixels,geometry.Size.Width,geometry.Size.Height,clock.Elapsed.TotalSeconds,new FileInfo(path).Length,peak/1048576d);
        }

        [STAThread]static int Main(string[] args)
        {
            try
            {
                Application.EnableVisualStyles();
                string mode=args[0];
                int size=mode.StartsWith("200")?200:mode=="60"?60:6;
                string orientation=mode.Contains("flat")?"FlatTop":"PointyTop";
                var map=Map(size,orientation);
                using(var window=new MainWindow(map,null,false,null))
                {
                    if(mode=="baseline")
                    {
                        var old=map.Ink[0].Points[0].Point;
                        var previous=BrushGeometry.Center(map,2,2);
                        Call(window,"ApplyResize",MapLogic.ResizeAll(map,1,0,1,0).State);
                        var next=BrushGeometry.Center(map,3,3);
                        var actual=map.Ink[0].Points[0].Point;
                        Console.WriteLine("{0}: przesuniecie heksa ({1:F4}, {2:F4}); kreski ({3:F4}, {4:F4})",
                            MainWindow.Version,next.X-previous.X,next.Y-previous.Y,actual.X-old.X,actual.Y-old.Y);
                        if(next==previous||actual!=old)throw new InvalidOperationException("Nie odtworzono rozjazdu starej wersji.");
                    }
                    else if(mode=="scales")
                    {
                        foreach(int pixels in new[]{32,64,128,256})Save(window,pixels,true,"scale-"+pixels);
                    }
                    else
                    {
                        var bounds=(RectangleF)Call(window,"ExportWorldBounds",MapImageFrame.Map);
                        int maximum=ImageExportGeometry.Maximum(bounds);
                        var atLimit=new ImageExportGeometry(bounds,maximum);
                        bool blocked=false;
                        try{new ImageExportGeometry(bounds,maximum+1);}catch(InvalidDataException){blocked=true;}
                        if(!blocked||atLimit.Size.IsEmpty)throw new InvalidOperationException("Błędny limit skali.");
                        Save(window,args.Length>1?Int32.Parse(args[1]):maximum,!mode.EndsWith("jpg"),mode);
                    }
                }
                Console.WriteLine(mode+" PASS");return 0;
            }
            catch(Exception error){Console.Error.WriteLine(error);return 1;}
        }
    }
}
