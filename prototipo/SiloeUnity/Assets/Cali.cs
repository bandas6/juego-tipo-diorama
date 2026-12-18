using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// En RutaD.blend la cámara proyecta la profundidad con factor .62. Aquí Y es la altura.
public sealed partial class Cali {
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
    readonly Renderer sur,norte,sabana;
    readonly Vector3[] camino;
    readonly Material tinta;
    public Cali(Transform raiz,Camera camara){
        cam=camara;
        tinta=new Material(Resources.Load<Shader>("RutaD"));
        ciudad=Pieza("RutaD",raiz);
        campero=Pieza("CamperoD",ciudad.transform).transform;
        sur=ciudad.GetComponent<Renderer>();
        norte=Pieza("RutaNorte",ciudad.transform).GetComponent<Renderer>();
        sabana=Pieza("RutaSabana",ciudad.transform).GetComponent<Renderer>();
        Pieza("RutaFaroles",ciudad.transform);
        var a=Curva("CaminoD");
        var b=Curva("CaminoNorte");
        var c=Curva("CaminoSabana");
        camino=new Vector3[a.Length+b.Length+c.Length-2];
        a.CopyTo(camino,0);
        b.CopyTo(camino,a.Length-1);
        c.CopyTo(camino,a.Length+b.Length-2);
        PrepararVida();
        ciudad.SetActive(false);
    }
    static Vector3[] Curva(string nombre){
        var archivo=Resources.Load<TextAsset>(nombre);
        Vector3[] puntos;
        using(var r=new BinaryReader(new MemoryStream(archivo.bytes))){
            puntos=new Vector3[r.BaseStream.Length/8];
            for(int i=0;i<puntos.Length;i++)
                puntos[i]=new Vector3(r.ReadSingle(),1.25f,r.ReadSingle());
        }
        Resources.UnloadAsset(archivo);
        return puntos;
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
    void SobreCalzada(Transform coche,float s,float lateral,bool regreso,float altura){
        float z=s/Pendiente;
        int i=1,fin=camino.Length-3;
        while(i<fin){
            int mitad=(i+fin)/2;
            if(camino[mitad+1].z<z)i=mitad+1;
            else fin=mitad;
        }
        float f=Mathf.InverseLerp(camino[i].z,camino[i+1].z,z);
        var frente=Vector3.Lerp(camino[i+1]-camino[i-1],camino[i+2]-camino[i],f);
        var direccion=Quaternion.LookRotation(frente);
        var pos=Vector3.Lerp(camino[i],camino[i+1],f)+direccion*Vector3.right*lateral;
        pos.y=altura;
        coche.SetLocalPositionAndRotation(pos,regreso?Quaternion.LookRotation(-frente):direccion);
    }
    void Conducir(float t){
        estacionCampero=t<=1?Mathf.Lerp(119,627,t):t<=2?Mathf.Lerp(627,1122,t-1):1122+(t-2)*520;
        SobreCalzada(campero,estacionCampero,0,false,1.25f);
    }
    void Encuadrar(float proporcion,float ancho,float altura,float x,float centro,float t){
        if(!ciudad.activeSelf)ciudad.SetActive(true);
        sur.enabled=centro-altura*.5f<1060;
        norte.enabled=centro+altura*.5f>750 && centro-altura*.5f<2460;
        sabana.enabled=centro+altura*.5f>2310;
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
        float arco=Mathf.Abs(Mathf.Sin(t*Mathf.PI));
        float distancia=Mathf.Max(0,t-1);
        float viaje=t; t=Mathf.Min(1,t);
        float zoom=1-.53f*puerta;
        float alto=Altura(proporcion)-despeje;
        float h=AltoCali(alto);
        float pueblo=Mathf.Clamp(alto*.92f,412,638);
        float llegada=Mathf.Lerp(735+16*(1-Mathf.InverseLerp(325,520,alto)),719,puerta);
        // El deslizamiento se mide desde el borde superior, para que al retirar el
        // panel la cámara no invierta la marcha. Dejar las últimas casas de Cali en cuadro.
        float altura=Mathf.Lerp(h,pueblo,t)+despeje;
        float limite=Mathf.Lerp(Centro-Vista*.5f+h,llegada+pueblo*.5f,t)
            +495*Mathf.Min(distancia,1)+520*Mathf.Max(0,distancia-1);
        float centro=limite-(altura-despeje*(1-t)*(1-t))*.5f;
        Encuadrar(proporcion,(400-32*t+32*arco)*zoom,altura*zoom,
            -18*arco,Mathf.Max(centro,altura*.5f-142),viaje);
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
