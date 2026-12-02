using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace HexMapEditor.Tests
{
    static class Patch0140LegacyFixture
    {
        [STAThread]static void Main(string[] args)
        {
            byte[] png;
            using(var bitmap=new Bitmap(80,60))using(var stream=new MemoryStream())
            {
                using(var graphics=Graphics.FromImage(bitmap)){graphics.Clear(Color.Teal);graphics.FillEllipse(Brushes.Goldenrod,4,8,50,32);}
                bitmap.Save(stream,ImageFormat.Png);png=stream.ToArray();
            }
            var source=GraphicSources.Import(png);
            var graphic=new GraphicDefinition{Source=source,Name="Kadr poprzedniej wersji"};graphic.Seal();
            var fill=new FillVariant{Id="fixture-fill",Graphic=graphic,GraphicId=graphic.Id};
            var weight=typeof(FillVariant).GetProperty("Weight");if(weight!=null)weight.SetValue(fill,39);
            var preset=PresetCatalog.Default();
            preset.Id="fixture";preset.Name="Próba zgodności";
            FillRules.SetPool(preset.Terrains[0],new List<FillVariant>{fill});
            var map=MainWindow.CreateProjectData(5,4,"PointyTop","Próba "+MainWindow.Version,preset);
            MapLogic.ApplyTerrain(map.Cells[0],preset.Terrains[0]);
            var asset=IconAssets.FromPng(source,"Ikona próbna");map.IconAssets.Add(asset);
            map.Cells[0].IconId=asset.Id;map.Cells[0].IconEntryId="fixture-icon";map.Cells[0].IconName="Żółw";
            map.Cells[1].Fog=true;map.Cells[1].FogFill=fill;
            map.Cells[2].Darkness=true;map.Cells[2].DarkFill=fill;
            map.Objects.Add(new MapObject{TemplateId="fixture",AssetId=asset.Id,Name="Źdźbło",X=0,Y=0});
            map.Background=new MapBackground{Source=source,SourceId=source.Id,Opacity=63,Blur=4};
            var description=new RichDocument();
            description.Blocks.Add(new RichNode{Kind="paragraph",Children=new List<RichNode>{new RichNode{Kind="run",Text="Zażółć gęślą jaźń",Bold=true},NoteImages.FromBytes(png)}});
            map.Cells[0].RichDescription=MapLogic.Serializer().Serialize(description);
            map.Cells[0].Description=NoteCodec.Plain(map.Cells[0].RichDescription);map.Cells[0].NotesFormat="richDocument1";
            map.Ink.Add(new InkStroke{Width=10,Points={new InkPoint(new PointF(10,12)),new InkPoint(new PointF(28,16))}});
            MainWindow.WriteProjectData(map,args[0],false);
            if(args.Length>1)
            {
                string library=args[1];
                PresetCatalog.Write(map.Presets[0],Path.Combine(library,"Terrains","Presets"),false);
                var previous=Path.Combine(library,"Terrains","Graphics");
                Directory.CreateDirectory(previous);
                var item=TerrainGraphicLibrary.Prepare(previous,null,graphic.Name,graphic,new TerrainGraphic[0]);
                new TerrainGraphicChange{After=item}.Write(true);
            }
            Console.WriteLine(MainWindow.Version+" -> "+args[0]);
        }
    }
}
