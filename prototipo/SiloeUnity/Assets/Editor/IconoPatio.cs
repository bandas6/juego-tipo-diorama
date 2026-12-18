using UnityEngine;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using System.IO;

// Emblema original del juego. Las capas adaptativas usan el mismo dibujo
// que la entrada a Cali. Todas las piezas se construyen en coordenadas de 100 unidades.
public static class IconoPatio {
    static readonly Color32 tinta=new Color32(35,19,43,255),crema=new Color32(255,240,190,255),
        amarillo=new Color32(255,199,30,255),rojo=new Color32(241,53,57,255),vino=new Color32(158,37,69,255),
        fondo=new Color32(18,131,125,255),profundo=new Color32(19,89,95,255),blanco=new Color32(255,255,246,255);
    static bool Caja(float x,float y,float w,float h,float r){
        x=Mathf.Max(Mathf.Abs(x)-w+r,0);y=Mathf.Max(Mathf.Abs(y)-h+r,0);
        return x*x+y*y<=r*r;
    }
    static bool Disco(float x,float y,float radio)=>x*x+y*y<=radio*radio;
    static Color32 Dibujar(float x,float y){
        Color32 c=Color.clear;
        if(Caja(x,y-9,34,30,5))c=tinta;
        if(Caja(x,y-10,30,25,3))c=amarillo;
        if(Caja(x,y-11,26,23,3))c=tinta;
        if(Caja(x,y-14,23,18,3))c=profundo;
        if(Caja(x,y-25,35,6,2))c=tinta;
        if(Caja(x,y-24,32,2.4f,1))c=crema;
        for(int i=-2;i<=2;i++){
            float ancho=7.95f+Mathf.Clamp(y+13,-22,0)*.095f;
            float dx=x-2*i*ancho;
            if(y>=-37 && y< -12 && Mathf.Abs(dx)<ancho+2.8f || Disco(x-i*15.9f,y+12,10.15f))c=tinta;
        }
        for(int i=-2;i<=2;i++){
            float ancho=7.95f+Mathf.Clamp(y+13,-22,0)*.095f;
            float dx=x-2*i*ancho;
            if(y>=-33 && y< -12 && Mathf.Abs(dx)<=ancho+.02f || Disco(x-i*15.9f,y+12,7.22f))
                c=i%2==0?(y< -12?rojo:vino):(y< -12?blanco:crema);
        }
        // Tejo de canto con estrella esmaltada.
        float u=x*.93f-(y-19)*.367f,v=x*.367f+(y-19)*.93f;
        if(Disco(u,(v-3)*1.15f,21)||Disco(u,v*1.15f,21))c=tinta;
        if(Disco(u,(v-3)*1.15f,17.6f))c=new Color32(157,133,158,255);
        if(Disco(u,v*1.15f,18))c=crema;
        if(Disco(u,v*1.15f,15.8f))c=amarillo;
        if(Disco(u,v*1.15f,13.6f))c=tinta;
        float a=Mathf.Atan2(u,-v*1.15f);
        float t=Mathf.Abs(Mathf.Repeat(a+Mathf.PI/5,Mathf.PI*2/5)-Mathf.PI/5);
        if(Mathf.Sqrt(u*u+v*v*1.3225f)<11.65f/(Mathf.Cos(t)+2.38f*Mathf.Sin(t)))c=amarillo;
        return c;
    }
    static Texture2D Crear(string ruta,int capa){
        const int n=512;
        var t=new Texture2D(n,n,TextureFormat.RGBA32,false);
        var colores=new Color32[n*n];
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            float x=(i+.5f)*100/n-50,y=50-(j+.5f)*100/n;
            var color=y>x*.45f+23?profundo:fondo;
            if(capa!=0){
                float k=capa==1?1.48f:1.03f;
                var figura=Dibujar(k*x,k*y);
                if(capa==1 || figura.a>0)color=figura;
            }
            if(capa==2 && !Caja(x,y,50,50,16))color=Color.clear;
            colores[j*n+i]=color;
        }
        t.SetPixels32(colores);t.Apply();
        byte[] png=t.EncodeToPNG();
        Object.DestroyImmediate(t);
        if(!File.Exists(ruta) || !System.Linq.Enumerable.SequenceEqual(png,File.ReadAllBytes(ruta))){
            File.WriteAllBytes(ruta,png);
            AssetDatabase.ImportAsset(ruta,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(ruta);
            importer.mipmapEnabled=false;
            importer.alphaIsTransparency=true;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
    }
    public static void Configurar(){
        Crear("Assets/Resources/InsigniaPatio.png",2);
        var baseIcono=Crear("Assets/FondoIcono.png",0);
        var frente=Crear("Assets/FrenteIcono.png",1);
        var destino=NamedBuildTarget.Android;
        var tipo=AndroidPlatformIconKind.Adaptive;
        var iconos=PlayerSettings.GetPlatformIcons(destino,tipo);
        foreach(var icono in iconos){
            icono.SetTexture(baseIcono,0);
            icono.SetTexture(frente,1);
        }
        PlayerSettings.SetPlatformIcons(destino,tipo,iconos);
    }
}
