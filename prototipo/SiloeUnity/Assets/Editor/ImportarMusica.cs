using UnityEditor;

// Decodificar durante la reproducción evita mantener los tres PCM largos en memoria.
public class ImportarMusica : AssetPostprocessor {
    void OnPreprocessAudio(){
        if(!assetPath.StartsWith("Assets/Resources/Musica/"))return;
        var importador=(AudioImporter)assetImporter;
        var opciones=importador.defaultSampleSettings;
        opciones.loadType=UnityEngine.AudioClipLoadType.CompressedInMemory;
        opciones.compressionFormat=UnityEngine.AudioCompressionFormat.Vorbis;
        opciones.quality=.72f;
        opciones.preloadAudioData=true;
        importador.defaultSampleSettings=opciones;
    }
}
