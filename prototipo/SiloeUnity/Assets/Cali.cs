using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// En RutaD.blend la cámara proyecta la profundidad con factor .62. Aquí Y es la altura.
public sealed class Cali {
    const int Capa=30;
    public const float Alto=580;
    const float Pendiente=.62f,Vista=530,Centro=240;
    static readonly Quaternion giro=Quaternion.LookRotation(new Vector3(0,-Pendiente,Mathf.Sqrt(1-Pendiente*Pendiente)));
    readonly GameObject ciudad;
    readonly Camera cam;
    public Transform Maqueta=>ciudad.transform;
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
        Encuadrar(proporcion,400*(1-acercamiento),Vista*(1-acercamiento),0,Centro,0);
    }
    public void Recorrer(float proporcion,float t,float puerta=0){
        float arco=Mathf.Sin(t*Mathf.PI);
        float zoom=1-.53f*puerta;
        float compacto=1-Mathf.InverseLerp(325,520,proporcion*400*Screen.height/Screen.width);
        float llegada=Mathf.Lerp(735+16*compacto,719,puerta);
        Encuadrar(proporcion,(400-32*t+32*arco)*zoom,(Vista-(34+110*compacto)*t+100*arco)*zoom,
            -18*arco,Mathf.Lerp(Centro,llegada,t),t);
    }
    static readonly Vector2[] destinos={
        new Vector2(-107,126),new Vector2(116,225),new Vector2(-104,348),new Vector2(130,95)
    };
    public void Viajar(float proporcion,float alto,int destino,float avance){
        float t=Mathf.SmoothStep(0,1,avance);
        float abrir=Mathf.SmoothStep(0,1,avance/.76f);
        float factor=1-.70f*t;
        var punto=Vector2.Lerp(new Vector2(0,Centro),destinos[destino],t);
        Encuadrar(Mathf.Lerp(proporcion,1,abrir),400*factor,Mathf.Lerp(Vista,alto,abrir)*factor,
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
