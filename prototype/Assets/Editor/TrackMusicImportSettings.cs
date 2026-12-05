using System;
using UnityEditor;
using UnityEngine;

/// <summary>Streams user-provided track themes instead of loading whole songs into RAM.</summary>
public sealed class TrackMusicImportSettings : AssetPostprocessor
{
    private void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith("Assets/Game/Resources/TrackMusic/",
                StringComparison.Ordinal)) return;
        AudioImporter importer = (AudioImporter)assetImporter;
        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        settings.loadType = AudioClipLoadType.Streaming;
        settings.compressionFormat = AudioCompressionFormat.Vorbis;
        settings.quality = 0.72f;
        importer.defaultSampleSettings = settings;
        importer.loadInBackground = true;
    }
}
