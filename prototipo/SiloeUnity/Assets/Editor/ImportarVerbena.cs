using UnityEditor;
using UnityEngine;

// Respetar la proporción original y los contornos transparentes de los rótulos.
public sealed class ImportarVerbena : AssetPostprocessor {
    void OnPreprocessTexture(){
        if(assetPath!="Assets/Resources/Pareja.png" && !assetPath.StartsWith("Assets/Resources/Verbena/"))return;
        var t=(TextureImporter)assetImporter;
        t.npotScale=TextureImporterNPOTScale.None;
        t.wrapMode=TextureWrapMode.Clamp;
        t.mipmapEnabled=false;
        t.alphaIsTransparency=true;
        t.filterMode=FilterMode.Bilinear;
        t.textureCompression=TextureImporterCompression.CompressedHQ;
    }
}
