using UnityEngine;
using UnityEngine.Rendering;

// Una arandela hueca biselada. Los destellos pintados giran con la pieza.
public static class FichaSapo {
    public static readonly string[] Nombres={"LATÓN","LUCERO","LULADA","FAROL"};
    // Misma arandela en todos los acabados. Cambian únicamente los colores
    // de los anillos del bisel. Cada juego de seis comparte una sola malla.
    static Material esmalte;
    static readonly Mesh[] modelos=new Mesh[4];
    static Color32 Esmalte(int modelo,int j,int i){
        var blanco=new Color32(255,255,238,0);
        var oro=new Color32(255,204,38,0);
        bool brillo=i%18<4;
        if(modelo==0)return j==0 || j>=5?new Color32(85,28,24,0):
            j==1 || j==4?new Color32(214,88,17,0):brillo?new Color32(255,255,223,0):oro;
        if(j==0 || j>=5)return new Color32(39,16,51,0);
        if(modelo==1){
            // Siloé. Estrellas de crema sobre esmalte de guayaba.
            if(j==1 || j==4)return brillo?oro:new Color32(158,15,43,0);
            return brillo?new Color32(255,86,95,0):new Color32(241,17,66,0);
        }
        if(modelo==2){
            // Alameda. Gajos de lulo y un canto de color naranja.
            if(j==1 || j==4)return brillo?new Color32(255,235,96,0):new Color32(255,109,8,0);
            return j==2?new Color32(255,251,72,0):
                brillo?new Color32(213,255,68,0):new Color32(137,240,8,0);
        }
        // San Antonio. Faroles de papel dorado sobre el azul de la noche.
        if(j==1 || j==4)return brillo?new Color32(165,90,244,0):new Color32(54,32,141,0);
        return brillo?blanco:
            j==2?new Color32(53,118,254,0):new Color32(69,249,255,0);
    }
    public static Mesh Modelo(int id){
        if(id<0 || id>=modelos.Length)id=0;
        if(!modelos[id])modelos[id]=Construir(false,id);
        return modelos[id];
    }
    static Mesh Construir(bool sombra,int modelo){
        const int n=36;
        float[] radio=sombra?new[]{0f,1f}:new[]{.54f,.54f,.62f,.9f,1f,1f,.9f,.54f};
        float[] altura=sombra?new[]{0f,0f}:new[]{-.17f,.12f,.20f,.20f,.11f,-.11f,-.17f,-.17f};
        var vertices=new Vector3[n*radio.Length];
        var color=new Color32[vertices.Length];
        var uv=new Vector2[vertices.Length];
        int sector=modelo==1?9:modelo==2?6:12;
        var indices=new int[6*n*(radio.Length-1)];
        int k=0;
        for(int j=0;j<radio.Length;j++){
            for(int i=0;i<n;i++){
                int a=n*j+i,b=n*j+(i+1)%n;
                float t=i*2*Mathf.PI/n;
                vertices[a]=new Vector3(radio[j]*Mathf.Cos(t),altura[j],radio[j]*Mathf.Sin(t))*Argolla.Radio;
                color[a]=sombra?new Color32(73,37,31,0):Esmalte(modelo,j,i);
                color[a].a=(byte)modelo;
                int tramo=i%sector;
                uv[a]=new Vector2(radio[j],2f*Mathf.Min(tramo,sector-tramo)/sector);
                if(j==0)continue;
                indices[k++]=a-n;indices[k++]=a;indices[k++]=b;
                indices[k++]=b;indices[k++]=b-n;indices[k++]=a-n;
            }
        }
        return new Mesh{name=sombra?"Sombra":Nombres[modelo],vertices=vertices,uv=uv,colors32=color,triangles=indices};
    }
    public static Transform Crear(Transform mesa,bool sombra,int acabado=0){
        var objeto=new GameObject(sombra?"Sombra":"Argolla");
        objeto.layer=EstacionesPatio.Capa;
        objeto.transform.SetParent(mesa,false);
        objeto.AddComponent<MeshFilter>().sharedMesh=sombra?Construir(true,0):Modelo(acabado);
        var r=objeto.AddComponent<MeshRenderer>();
        if(!sombra && !esmalte)esmalte=new Material(Resources.Load<Shader>("Argolla"));
        r.sharedMaterial=sombra?mesa.parent.GetComponent<MeshRenderer>().sharedMaterial:esmalte;
        r.shadowCastingMode=ShadowCastingMode.Off;
        r.receiveShadows=false;
        return objeto.transform;
    }
}
