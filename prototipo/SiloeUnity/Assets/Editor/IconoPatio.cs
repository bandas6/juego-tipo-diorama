using UnityEngine;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using System.IO;

// Los tres originales están dentro de Unity. El APK no depende del visor ni de docs.
public static class IconoPatio {
    static Texture2D Importar(string ruta,int limite,bool mipmaps){
        var ajuste=(TextureImporter)AssetImporter.GetAtPath(ruta);
        if(!ajuste)throw new FileNotFoundException(ruta);
        if(ajuste.maxTextureSize!=limite || ajuste.mipmapEnabled!=mipmaps ||
           ajuste.npotScale!=TextureImporterNPOTScale.None || ajuste.wrapMode!=TextureWrapMode.Clamp ||
           ajuste.filterMode!=FilterMode.Trilinear || !ajuste.alphaIsTransparency ||
           ajuste.textureCompression!=TextureImporterCompression.Uncompressed){
            ajuste.maxTextureSize=limite;
            ajuste.mipmapEnabled=mipmaps;
            ajuste.npotScale=TextureImporterNPOTScale.None;
            ajuste.wrapMode=TextureWrapMode.Clamp;
            ajuste.filterMode=FilterMode.Trilinear;
            ajuste.alphaIsTransparency=true;
            ajuste.textureCompression=TextureImporterCompression.Uncompressed;
            ajuste.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
    }
    // El lanzador recorta el centro de la capa adaptativa. Reservar 18 dp
    // a cada lado de la tienda dentro del lienzo de 108 dp.
    static Texture2D Capa(string ruta,Texture2D tienda){
        int lado=tienda?tienda.width:32;
        int margen=tienda?lado/4:0;
        int ancho=lado+2*margen;
        var capa=new Texture2D(ancho,ancho,TextureFormat.RGBA32,false);
        var pixeles=new Color32[ancho*ancho];
        if(!tienda)System.Array.Fill(pixeles,new Color32(0,199,178,255));
        capa.SetPixels32(pixeles);
        if(tienda)capa.SetPixels32(margen,margen,lado,lado,tienda.GetPixels32());
        var png=capa.EncodeToPNG();
        Object.DestroyImmediate(capa);
        if(!File.Exists(ruta) || !System.Linq.Enumerable.SequenceEqual(png,File.ReadAllBytes(ruta))){
            File.WriteAllBytes(ruta,png);
            AssetDatabase.ImportAsset(ruta,ImportAssetOptions.ForceSynchronousImport);
        }
        return Importar(ruta,512,false);
    }
    public static void Configurar(){
        const string ruta="Assets/Resources/InsigniaPatio.png";
        var tienda=Importar(ruta,512,true);
        var logo=Importar("Assets/Resources/RotuloPatio.png",1024,true);
        var sapo=Importar("Assets/Resources/SapoPatio.png",256,true);
        if(tienda.width!=tienda.height || sapo.width!=sapo.height || Mathf.Abs((float)logo.width/logo.height-1.5f)>.01f)
            throw new BuildFailedException("Revisar la proporción de la tienda, el rótulo y la mascota.");
        var original=new Texture2D(2,2,TextureFormat.RGBA32,false);
        if(!original.LoadImage(File.ReadAllBytes(ruta)))throw new BuildFailedException(ruta);
        var fondo=Capa("Assets/FondoIcono.png",null);
        var frente=Capa("Assets/FrenteIcono.png",original);
        Object.DestroyImmediate(original);
        var destino=NamedBuildTarget.Android;
        var tipo=AndroidPlatformIconKind.Adaptive;
        var iconos=PlayerSettings.GetPlatformIcons(destino,tipo);
        foreach(var icono in iconos){
            icono.SetTexture(fondo,0);
            icono.SetTexture(frente,1);
        }
        PlayerSettings.SetPlatformIcons(destino,tipo,iconos);
        Debug.Log("Identidad OK · rótulo "+logo.width+"x"+logo.height+" · mascota "+sapo.width+" · tienda "+tienda.width);
    }
}
