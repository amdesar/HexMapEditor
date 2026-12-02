using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace HexMapEditor
{
    internal sealed class MapGraphic
    {
        internal ImportCategory Category;
        internal string Name,MapName,LibraryEntryId;
        internal readonly HashSet<string> Origins=new HashSet<string>();
        internal GraphicDefinition Terrain;
        internal IconAsset Square;
        internal MapBackground Background;

        internal string Key
        {
            get
            {
                if(Terrain!=null)return TerrainKey(Terrain);
                if(Background!=null)return BackgroundKey(Background);
                return SquareKey(Square);
            }
        }
        internal string SourceDescription { get { return Square!=null&&Square.LibraryCrop==null?"Gotowy obraz":"Źródło i kadr"; } }
        internal static string TerrainKey(GraphicDefinition item)
        { return MapLogic.Serializer().Serialize(new {item.SourceId,item.Pointy,item.Flat}); }
        internal static string BackgroundKey(MapBackground item)
        { return MapLogic.Serializer().Serialize(item); }
        internal static string SquareKey(IconAsset item)
        {
            return item.LibrarySource==null||item.LibraryCrop==null?item.Id:
                MapLogic.Serializer().Serialize(new {item.LibrarySource.Id,item.LibraryCrop});
        }
        internal static bool Matches(IconAsset first,IconAsset second)
        {
            if(first.LibraryCrop==null||second.LibraryCrop==null)return first.Id==second.Id;
            return SquareKey(first)==SquareKey(second);
        }
        internal Bitmap Thumbnail(bool flat)
        {
            if(Terrain!=null)return TerrainTextures.Decode(Terrain,flat);
            if(Background!=null)return BackgroundRenderer.Render(Background,new Size(72,52),null,72);
            return IconAssets.Decode(Square);
        }
    }

    internal sealed class OpenMapGraphics
    {
        internal readonly string Name;
        internal readonly bool Flat;
        internal readonly List<MapGraphic> Entries;

        internal OpenMapGraphics(string name,MapData map)
        {
            Name=name;Flat=map.Orientation=="FlatTop";
            Entries=Collect(map).GroupBy(entry=>entry.Category+"\n"+entry.Key,StringComparer.Ordinal).Select(group=>{
                var first=group.First();first.MapName=name;
                foreach(var item in group)first.Origins.UnionWith(item.Origins);return first;
            }).ToList();
        }

        static IEnumerable<MapGraphic> Collect(MapData map)
        {
            // Read only objects owned by the map. A working palette may instead be bound to the local Library.
            foreach(var p in map.Presets)
            {
                foreach(var t in p.Terrains)
                    foreach(var fill in t.Variants.Where(f=>f.Graphic!=null))yield return Terrain(fill.Graphic,t.Name,"Preset „"+p.Name+"”");
                foreach(var icon in p.Icons.Where(i=>i.Asset!=null))yield return Square(icon.Asset,icon.Name,ImportCategory.Icons,"Preset „"+p.Name+"”");
                foreach(var obj in p.Objects.Where(o=>o.Asset!=null))yield return Square(obj.Asset,obj.Name,ImportCategory.Objects,"Preset „"+p.Name+"”");
            }
            foreach(var item in Applied(map,false))yield return item;
            foreach(var fill in map.FogPalette.Where(f=>f.Graphic!=null))yield return Terrain(fill.Graphic,null,"Pula mgły");
            foreach(var fill in map.DarkPalette.Where(f=>f.Graphic!=null))yield return Terrain(fill.Graphic,null,"Pula ograniczenia widoczności");
        }

        internal static IEnumerable<MapGraphic> Applied(MapData map,bool usedOnly)
        {
            var assets=map.IconAssets.ToDictionary(a=>a.Id);
            foreach(var cell in map.Cells)
            {
                if(cell.Texture!=null)yield return Terrain(cell.Texture,cell.Terrain,"Teren na mapie");
                if((!usedOnly||cell.Fog)&&cell.FogFill.Graphic!=null)yield return Terrain(cell.FogFill.Graphic,null,"Mgła na mapie");
                if((!usedOnly||cell.Darkness)&&cell.DarkFill.Graphic!=null)yield return Terrain(cell.DarkFill.Graphic,null,"Ograniczenie widoczności na mapie");
                IconAsset asset;
                if(cell.IconId!=null&&assets.TryGetValue(cell.IconId,out asset))yield return Square(asset,cell.IconName,ImportCategory.Icons,"Ikona na mapie",cell.IconEntryId);
            }
            foreach(var obj in map.Objects)
            {
                IconAsset asset;
                if(assets.TryGetValue(obj.AssetId,out asset))yield return Square(asset,obj.Name,ImportCategory.Objects,"Instancja na mapie",obj.TemplateId);
            }
            if(map.Background!=null)yield return new MapGraphic {Name="Tło mapy",Category=ImportCategory.Backgrounds,Background=map.Background,Origins={"Tło mapy"}};
        }
        static MapGraphic Terrain(GraphicDefinition graphic,string fallback,string origin)
        {return new MapGraphic {Name=graphic.Name??fallback??"Grafika terenu",Category=ImportCategory.Terrains,Terrain=graphic,Origins={origin}};}
        static MapGraphic Square(IconAsset asset,string name,ImportCategory category,string origin,string entryId=null)
        {return new MapGraphic {Name=name??asset.Name,Category=category,Square=asset,LibraryEntryId=entryId,Origins={origin}};}
    }

    internal sealed class MapGraphicImport
    {
        internal enum Availability { Missing, Present, Unknown }
        sealed class Catalog
        {
            internal Func<MapGraphic,bool> Has;
            internal Func<MapGraphic,bool> Add;
            internal string Warning;
        }
        readonly string root;
        internal MapGraphicImport(string root){this.root=root;}

        internal List<string> Save(IEnumerable<MapGraphic> selected)
        {
            var results=new List<string>();
            foreach(var category in selected.GroupBy(entry=>entry.Category))
            {
                Catalog catalog;
                try
                {
                    catalog=OpenCatalog(category.Key);
                    CheckCatalog(catalog.Warning);
                    Directory.CreateDirectory(GraphicCatalogPath(root,category.Key));
                }
                catch(Exception error)
                {
                    results.AddRange(category.Select(entry=>Result("Błąd",entry)+" — "+error.Message));continue;
                }
                foreach(var entry in category)
                {
                    try{results.Add(Result(!catalog.Has(entry)&&catalog.Add(entry)?"Dodano":"Pominięto identyczny wpis",entry));}
                    catch(Exception error){results.Add(Result("Błąd",entry)+" — "+error.Message);}
                }
            }
            return results;
        }
        static string Result(string status,MapGraphic item)
        {return status+" — "+FolderImportDialog.CategoryName(item.Category)+" / "+item.Name+" / "+item.MapName;}

        internal Dictionary<MapGraphic,Availability> Check(IEnumerable<MapGraphic> entries)
        {
            var result=new Dictionary<MapGraphic,Availability>();
            foreach(var group in entries.GroupBy(item=>item.Category))
            {
                Catalog catalog;
                try { catalog=OpenCatalog(group.Key); }
                catch(Exception) { catalog=null; }
                foreach(var item in group)result[item]=catalog==null?Availability.Unknown:catalog.Has(item)?Availability.Present:
                    String.IsNullOrEmpty(catalog.Warning)?Availability.Missing:Availability.Unknown;
            }
            return result;
        }

        Catalog OpenCatalog(ImportCategory category)
        {
            string directory=GraphicCatalogPath(root,category),warning;
            switch(category)
            {
                case ImportCategory.Terrains:
                    var terrains=TerrainGraphicLibrary.Load(directory,out warning,false);
                    return new Catalog{Warning=warning,Has=item=>terrains.Any(t=>MapGraphic.TerrainKey(t.Asset)==item.Key),Add=item=>{
                        var graphic=TerrainGraphicLibrary.Prepare(directory,null,item.Name,item.Terrain,terrains);
                        new TerrainGraphicChange{After=graphic}.Write(true);terrains.Add(graphic);return true;
                    }};
                case ImportCategory.Backgrounds:
                    var backgrounds=BackgroundLibrary.Load(directory,out warning,false);
                    return new Catalog{Warning=warning,Has=item=>backgrounds.Any(b=>MapGraphic.BackgroundKey(b.Settings)==item.Key),Add=item=>{
                        var background=BackgroundLibrary.Prepare(directory,null,item.Name,item.Background,backgrounds);
                        new BackgroundFileChange{After=background}.Write(true);backgrounds.Add(background);return true;
                    }};
                case ImportCategory.Icons:
                    var icons=IconLibrary.Load(directory,out warning,false);
                    return new Catalog{Warning=warning,Has=item=>icons.Any(i=>MapGraphic.Matches(i.Asset,item.Square)),Add=item=>{
                        if(icons.Count>=IconAssets.MaxAssets)throw new IOException("Limit ikon w bibliotece.");
                        var icon=new LibraryIcon{Name=item.Name,Asset=item.Square,FilePath=IconLibrary.Destination(directory,item.Name,null),
                            LibraryOrder=LibrarySequence.Next(icons.Select(i=>i.LibraryOrder))};
                        icon.DiskBytes=IconLibrary.Metadata(icon);new IconLibraryChange{After=icon,AfterBytes=icon.DiskBytes}.Write(true);
                        icons.Add(icon);return true;
                    }};
                default:
                    var objects=ObjectLibrary.Load(directory,out warning,false);
                    return new Catalog{Warning=warning,Has=item=>objects.Any(o=>MapGraphic.Matches(o.Asset,item.Square)),Add=item=>{
                        if(objects.Count>=GraphicLimits.LibraryEntries)throw new IOException("Limit wzorców obiektów w bibliotece.");
                        var obj=new ObjectTemplate{Name=item.Name,Asset=item.Square,FilePath=ObjectLibrary.Destination(directory,item.Name,null),
                            LibraryOrder=LibrarySequence.Next(objects.Select(o=>o.LibraryOrder))};
                        obj.DiskBytes=ObjectLibrary.Metadata(obj);new ObjectLibraryChange{After=obj}.Write(true);
                        objects.Add(obj);return true;
                    }};
            }
        }
        static void CheckCatalog(string warning)
        {if(!String.IsNullOrEmpty(warning))throw new IOException("Nie udało się sprawdzić wszystkich istniejących wpisów. "+warning);}
        internal static string GraphicCatalogPath(string root,ImportCategory category)
        {return Path.Combine(root,category.ToString());}
    }
}
