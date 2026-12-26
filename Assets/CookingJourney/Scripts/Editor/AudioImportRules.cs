using UnityEditor;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>Short sounds are ready in memory. Music stays compressed.</summary>
    public sealed class AudioImportRules : AssetPostprocessor
    {
        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(AudioAssets.Folder)) return;
            var importer = (AudioImporter)assetImporter;
            bool isMusic = assetPath.Contains("/Music/");
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = isMusic ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = isMusic ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
            settings.quality = 0.7f;
            importer.defaultSampleSettings = settings;
        }
    }
}
