using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// En RutaD.blend la cámara proyecta la profundidad con factor .62. Aquí Y es la altura.
public sealed class Cali {
    const int Capa=30;
    public const float Alto=580;
    const float Pendiente=.62f,Vista=530,Centro=240;
    // El encuadre se prolonga hacia el norte. Mantener el borde sur para que
    // las etiquetas y los personajes conserven su posición sobre la maqueta.
    static float AltoCali(float alto)=>Mathf.Clamp(alto,512,680);
    static float Altura(float proporcion)=>proporcion*400*Screen.height/Screen.width;
    public static float Pantalla(float y,float alto)=>alto*(1-(1-y/Alto)*Vista/AltoCali(alto));
    public static float Plano(float y,float alto)=>Alto*(1-(1-y/alto)*AltoCali(alto)/Vista);
    static readonly Quaternion giro=Quaternion.LookRotation(new Vector3(0,-Pendiente,Mathf.Sqrt(1-Pendiente*Pendiente)));
    readonly GameObject ciudad;
    readonly Camera cam;
    public Transform Maqueta=>ciudad.transform;
    public static Vector3 Parada(float x,float s)=>new Vector3(x,0,s/Pendiente)-giro*Vector3.forward*180;
    public void Apoyos(Vector3[] pies){
        const int lados=16;
        var vertices=new Vector3[(lados+1)*pies.Length];
        var color=new Color32[vertices.Length];
        var caras=new int[3*lados*pies.Length];
        for(int i=0;i<pies.Length;i++){
            int k=i*(lados+1);
            vertices[k]=pies[i]+giro*Vector3.forward*12;
            color[k]=new Color32(35,17,45,0);
            for(int j=0;j<lados;j++){
                float a=2*Mathf.PI*j/lados;
                vertices[k+j+1]=vertices[k]+giro*new Vector3(18*Mathf.Cos(a),4*Mathf.Sin(a),0);
                color[k+j+1]=new Color32(65,36,59,0);
                int t=(i*lados+j)*3;
                caras[t]=k;caras[t+1]=k+1+j;caras[t+2]=k+1+(j+1)%lados;
            }
        }
        var m=new Mesh{name="Sombras de parada",vertices=vertices,colors32=color,triangles=caras};
        m.UploadMeshData(true);
        var go=new GameObject(m.name);
        go.transform.SetParent(Maqueta,false);
        go.layer=Capa;
        go.AddComponent<MeshFilter>().sharedMesh=m;
        var r=go.AddComponent<MeshRenderer>();
        r.shadowCastingMode=ShadowCastingMode.Off;
        r.receiveShadows=false;
        r.sharedMaterial=tinta;
    }
    public static Mesh Leer(byte[] datos){
        using(var r=new BinaryReader(new MemoryStream(datos))){
            if(r.ReadUInt32()!=0x314c4143)throw new InvalidDataException("Versión de Cali");
            int n=r.ReadInt32(),m=r.ReadInt32();
            if(n<3 || n>200000 || m<3 || m%3!=0 || 12L+16L*n+4L*m!=datos.Length)
                throw new InvalidDataException("Tamaño de Cali");
            var v=new Vector3[n];var col=new Color32[n];var indices=new int[m];
            for(int i=0;i<n;i++){
                v[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                col[i]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
            }
            for(int i=0;i<m;i++){
                indices[i]=r.ReadInt32();
                if(indices[i]<0 || indices[i]>=n)throw new InvalidDataException("Triángulo de Cali");
            }
            var mesh=new Mesh{name="Cali",indexFormat=n>65535?IndexFormat.UInt32:IndexFormat.UInt16};
            mesh.vertices=v;mesh.colors32=col;mesh.triangles=indices;
            return mesh;
        }
    }
    readonly Transform campero;
    readonly Vector3[] camino;
    readonly Material tinta;
    public Cali(Transform raiz,Camera camara){
        cam=camara;
        tinta=new Material(Resources.Load<Shader>("RutaD"));
        ciudad=Pieza("RutaD",raiz);
        campero=Pieza("CamperoD",ciudad.transform).transform;
        var archivo=Resources.Load<TextAsset>("CaminoD");
        using(var r=new BinaryReader(new MemoryStream(archivo.bytes))){
            camino=new Vector3[r.BaseStream.Length/8];
            for(int i=0;i<camino.Length;i++)
                camino[i]=new Vector3(r.ReadSingle(),1.25f,r.ReadSingle());
        }
        Resources.UnloadAsset(archivo);
        ciudad.SetActive(false);
    }
    GameObject Pieza(string nombre,Transform padre){
        var go=new GameObject(nombre);
        go.layer=Capa;
        go.transform.SetParent(padre,false);
        var data=Resources.Load<TextAsset>(nombre);
        var mesh=Leer(data.bytes);
        Resources.UnloadAsset(data);
        mesh.name=nombre;
        mesh.UploadMeshData(true);
        go.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=go.AddComponent<MeshRenderer>();
        r.shadowCastingMode=ShadowCastingMode.Off;
        r.receiveShadows=false;
        r.sharedMaterial=tinta;
        return go;
    }
    // Muestras de Blender ordenadas por profundidad. El campero sigue la curva incluso
    // al invertir el arrastre, sin atravesar las barandas ni saltar entre tramos.
    void Conducir(float t){
        float z=Mathf.Lerp(119,627,t)/Pendiente;
        int i=1;
        while(i<camino.Length-3 && camino[i+1].z<z)i++;
        float f=Mathf.InverseLerp(camino[i].z,camino[i+1].z,z);
        var frente=Vector3.Lerp(camino[i+1]-camino[i-1],camino[i+2]-camino[i],f);
        campero.SetLocalPositionAndRotation(Vector3.Lerp(camino[i],camino[i+1],f),Quaternion.LookRotation(frente));
    }
    void Encuadrar(float proporcion,float ancho,float altura,float x,float centro,float t){
        if(!ciudad.activeSelf)ciudad.SetActive(true);
        cam.cullingMask=1<<Capa;
        cam.rect=new Rect(0,1-proporcion,1,proporcion);
        cam.aspect=ancho/altura;
        cam.orthographic=true;
        cam.nearClipPlane=1;cam.farClipPlane=3200;
        cam.orthographicSize=altura*.5f;
        var punto=new Vector3(x,0,centro/Pendiente);
        cam.transform.SetPositionAndRotation(punto-giro*Vector3.forward*1900,giro);
        Conducir(t);
    }
    public void Mostrar(float proporcion,float acercamiento=0){
        float h=AltoCali(Altura(proporcion));
        Encuadrar(proporcion,400*(1-acercamiento),h*(1-acercamiento),0,Centro+(h-Vista)*.5f,0);
    }
    public void Recorrer(float proporcion,float t,float puerta=0,float despeje=0){
        float arco=Mathf.Sin(t*Mathf.PI);
        float zoom=1-.53f*puerta;
        float alto=Altura(proporcion)-despeje;
        float h=AltoCali(alto);
        float pueblo=Mathf.Clamp(alto*.92f,412,638);
        float llegada=Mathf.Lerp(735+16*(1-Mathf.InverseLerp(325,520,alto)),719,puerta);
        // El deslizamiento se mide desde el borde superior, para que al retirar el
        // panel la cámara no invierta la marcha. Dejar las últimas casas de Cali en cuadro.
        float altura=Mathf.Lerp(h,pueblo,t)+despeje;
        float norte=Mathf.Lerp(Centro-Vista*.5f+h,llegada+pueblo*.5f,t);
        float centro=norte-(altura-despeje*(1-t)*(1-t))*.5f;
        Encuadrar(proporcion,(400-32*t+32*arco)*zoom,altura*zoom,
            -18*arco,Mathf.Max(centro,altura*.5f-142),t);
    }
    static readonly Vector2[] destinos={
        new Vector2(-107,126),new Vector2(116,225),new Vector2(-104,348),new Vector2(130,95)
    };
    public void Viajar(float proporcion,float alto,int destino,float avance){
        float t=Mathf.SmoothStep(0,1,avance);
        float abrir=Mathf.SmoothStep(0,1,avance/.76f);
        float factor=1-.70f*t;
        float h=AltoCali(Altura(proporcion));
        var punto=Vector2.Lerp(new Vector2(0,Centro+(h-Vista)*.5f),destinos[destino],t);
        Encuadrar(Mathf.Lerp(proporcion,1,abrir),400*factor,Mathf.Lerp(h,alto,abrir)*factor,
            punto.x,punto.y+15*Mathf.Sin(Mathf.PI*t),0);
    }
    public void Ocultar(){
        ciudad.SetActive(false);
        cam.rect=new Rect(0,0,1,1);
        cam.ResetAspect();
        cam.nearClipPlane=.04f;cam.farClipPlane=42;
        cam.cullingMask=-1;
    }
}
