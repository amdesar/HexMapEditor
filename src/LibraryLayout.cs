using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HexMapEditor
{
    internal static class LibraryLayout
    {
        internal static string LegacyPresets(string catalog)
        {
            var path = new DirectoryInfo(catalog);
            return path.Parent != null && path.Name.Equals("Presets", StringComparison.OrdinalIgnoreCase)
                ? Path.Combine(path.Parent.FullName, "Terrains", "Presets") : null;
        }

        internal static string LegacyTerrainGraphics(string catalog)
        {
            return Path.GetFileName(catalog.TrimEnd(Path.DirectorySeparatorChar)).Equals("Terrains", StringComparison.OrdinalIgnoreCase)
                ? Path.Combine(catalog, "Graphics") : null;
        }

        internal static IEnumerable<string> PresetFiles(string catalog)
        {
            var legacy = LegacyPresets(catalog);
            return JsonFiles(catalog).Concat(JsonFiles(legacy)).OrderBy(file =>
                String.Equals(Path.GetDirectoryName(file), catalog, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(file => file, StringComparer.OrdinalIgnoreCase);
        }

        static IEnumerable<string> JsonFiles(string folder)
        {
            if (folder == null || !Directory.Exists(folder)) return Enumerable.Empty<string>();
            LibraryImageStore.RequireOrdinaryPath(folder);
            return Directory.GetFiles(folder, "*.json");
        }

        internal static bool CopyVerified(string target, byte[] bytes)
        {
            bool created = !File.Exists(target);
            if (created)
                LibraryFiles.Transition(null, null, target, bytes);
            LibraryImageStore.RequireOrdinaryPath(target);
            if (new FileInfo(target).Length != bytes.Length || !File.ReadAllBytes(target).SequenceEqual(bytes))
                throw new IOException("Ścieżka docelowa jest zajęta przez inny plik: " + target);
            return created;
        }

        internal static void MovePreset(string catalog, TerrainPreset preset)
        {
            var target = Path.Combine(catalog, Path.GetFileName(preset.FilePath));
            CopyVerified(target, preset.DiskBytes);
            PresetCatalog.ReadFile(target);
            LibraryFiles.Transition(preset.FilePath, preset.DiskBytes, null, null);
            preset.FilePath = target;
        }

        internal static void MoveTerrainGraphic(string catalog, TerrainGraphic graphic)
        {
            var oldCatalog = LibraryMetadata.Catalog(graphic.Path);
            var metadata = Path.Combine(catalog, "Metadata");
            LibraryImageStore.RequireOrdinaryPath(metadata);
            var target = Path.Combine(metadata, Path.GetFileName(graphic.Path));
            if(File.Exists(target))
            {
                LibraryImageStore.RequireOrdinaryPath(target);
                if(new FileInfo(target).Length!=graphic.Bytes.Length||!File.ReadAllBytes(target).SequenceEqual(graphic.Bytes))
                    throw new IOException("Ścieżka metadanych jest zajęta przez inny plik: "+target);
            }
            if(Directory.Exists(target))throw new IOException("Ścieżka metadanych jest zajęta przez katalog: "+target);
            string original = null;
            byte[] originalBytes = null;
            if (graphic.SourceFile != null)
            {
                original = Path.Combine(oldCatalog, graphic.SourceFile);
                originalBytes = GraphicSources.ReadFile(original, GraphicSources.MaxFileBytes);
                if (GraphicSources.Id(originalBytes) != graphic.Asset.SourceId) throw new IOException("Zmieniono źródło w trakcie przenoszenia.");
                CopyVerified(Path.Combine(catalog, graphic.SourceFile), originalBytes);
            }
            bool created = CopyVerified(target, graphic.Bytes);
            TerrainGraphic verified;
            try { verified = TerrainGraphicLibrary.Read(target); }
            catch
            {
                if(created) LibraryFiles.Transition(target,graphic.Bytes,null,null);
                throw;
            }
            LibraryFiles.Transition(graphic.Path, graphic.Bytes, null, null);
            graphic.Path = verified.Path;
            graphic.Asset = verified.Asset;
            if (original != null && !HasRemainingReference(oldCatalog, graphic.SourceFile))
                LibraryFiles.Transition(original, originalBytes, null, null);
        }

        static bool HasRemainingReference(string catalog, string original)
        {
            // Preserve the old image whenever a remaining file cannot be interpreted safely.
            foreach (var file in JsonFiles(catalog).Concat(JsonFiles(Path.Combine(catalog,"Metadata"))))
            {
                try
                {
                    if (String.Equals(TerrainGraphicLibrary.Read(file).SourceFile, original, StringComparison.OrdinalIgnoreCase)) return true;
                }
                catch (Exception) { return true; }
            }
            return false;
        }
    }
}
