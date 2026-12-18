using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// La cámara de Blender mira desde (200, 290/.6 - 1200, 900). Aquí Y es la altura.
public sealed class Cali {
    const int Capa=30;
    public const float Alto=580;
    static readonly Vector3 origen=new Vector3(200,900,290/.6f-1200);
    static readonly Quaternion giro=Quaternion.LookRotation(new Vector3(0,-.6f,.8f));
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
    public Cali(Transform raiz,Camera camara){
        cam=camara;
        ciudad=new GameObject("Cali · Gira de barrios");
        ciudad.layer=Capa;
        ciudad.transform.SetParent(raiz,false);
        var data=Resources.Load<TextAsset>("Cali");
        var mesh=Leer(data.bytes);
        Resources.UnloadAsset(data);
        mesh.UploadMeshData(true);
        ciudad.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=ciudad.AddComponent<MeshRenderer>();
        r.shadowCastingMode=ShadowCastingMode.Off;
        r.receiveShadows=false;
        r.sharedMaterial=new Material(Resources.Load<Shader>("Barrio"));
        ciudad.SetActive(false);
    }
    public void Mostrar(float proporcion,float acercamiento=0,bool alameda=false,bool mirador=false){
        if(!ciudad.activeSelf)ciudad.SetActive(true);
        cam.cullingMask=1<<Capa;
        cam.rect=new Rect(0,1-proporcion,1,proporcion);
        cam.aspect=400/Alto;
        cam.orthographic=true;
        cam.nearClipPlane=1;cam.farClipPlane=3000;
        cam.orthographicSize=Alto*.5f*(1-acercamiento);
        cam.transform.SetPositionAndRotation(origen+giro*(mirador?new Vector3(-97,105,0):alameda?new Vector3(93,-40,0):new Vector3(-102,-175,0))*acercamiento,giro);
    }
    public void Ocultar(){
        ciudad.SetActive(false);
        cam.rect=new Rect(0,0,1,1);
        cam.ResetAspect();
        cam.nearClipPlane=.04f;cam.farClipPlane=42;
        cam.cullingMask=-1;
    }
}
