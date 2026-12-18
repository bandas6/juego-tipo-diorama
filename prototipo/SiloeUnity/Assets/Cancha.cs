using UnityEngine;
using UnityEngine.Rendering;
using System.IO;
using System.Collections.Generic;

// Coordenadas de Blender (x,y,z) en Unity (x,z,y). Las mallas conservan los pivotes del plano de tiro.
public sealed class Cancha {
    public readonly Camera cam;
    public VerbenaViva ambiente {get;private set;}
    public Grada grada {get; private set;}
    public readonly GameObject[] fuses=new GameObject[4];
    public readonly Transform[] discs=new Transform[2];
    readonly Dictionary<string, GameObject> groups=new Dictionary<string, GameObject>();
    readonly Transform pivot;
    public static Vector3 OnClay(Vector2 uv,float height=0) {
        return new Vector3(uv.x,.38f+.5f*uv.y+height*.8660254f,.8660254f*uv.y-.5f*height);
    }
    public Cancha(Transform owner) {
        pivot=owner;
        var grain=new Texture2D(128,128,TextureFormat.R8,false,true);
        var bytes=new byte[128*128];
        new System.Random(76).NextBytes(bytes);
        grain.LoadRawTextureData(bytes);
        grain.Apply(false,true);
        Shader.SetGlobalTexture("_GranoSiloe",grain);
        cam=new GameObject("Cámara").AddComponent<Camera>();
        cam.tag="MainCamera";
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.074f,.058f,.13f);
        cam.nearClipPlane=.04f;
        cam.farClipPlane=42;
        var data=Resources.Load<TextAsset>("Cancha");
        using(var input=new BinaryReader(new MemoryStream(data.bytes))){
            int count=input.ReadInt32();
            for(int b=0;b<count;b++) ReadPart(input);
        }
        Resources.UnloadAsset(data);
        for(int k=0;k<4;k++)fuses[k]=groups["Mecha "+(k+1)];
        discs[0]=groups["Disco"].transform;
        discs[1]=Object.Instantiate(discs[0],pivot);
        discs[1].GetComponent<Renderer>().material.SetColor("_Team",new Color(1,.5f,.47f));
    }

    void ReadPart(BinaryReader r) {
        string label=r.ReadString();
        int nv=r.ReadInt32(),ni=r.ReadInt32();
        var v=new Vector3[nv];var n=new Vector3[nv];var c=new Color32[nv];var uv=new Vector2[nv];
        var idx=new int[ni];
        for(int j=0;j<nv;j++){
            v[j]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            if(label=="Disco")v[j]-=new Vector3(0,.02f,-2.68f);
            n[j]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            uv[j]=new Vector2(r.ReadSingle(),r.ReadSingle());
            c[j]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
        }
        for(int j=0;j<ni;j++)idx[j]=r.ReadInt32();
        if(label=="Personas"){
            var publico=new Material(Resources.Load<Shader>("Siloe"));
            publico.SetFloat("_Mode",2);
            grada=new Grada(pivot,publico);
            return;
        }
        if(label=="Patio")ambiente=new VerbenaViva(pivot,v,uv);
        Mesh m=new Mesh{name=label,indexFormat=nv>65535?IndexFormat.UInt32:IndexFormat.UInt16};
        m.vertices=v;m.normals=n;m.uv=uv;m.colors32=c;m.triangles=idx;
        m.UploadMeshData(true);
        var part=new GameObject(label);
        part.transform.SetParent(pivot,false);
        groups[label]=part;
        part.AddComponent<MeshFilter>().sharedMesh=m;
        var mr=part.AddComponent<MeshRenderer>();
        mr.shadowCastingMode=ShadowCastingMode.Off;
        var mat=new Material(Resources.Load<Shader>("Siloe"));
        if(label=="Cielo"){
            mat.SetFloat("_Mode",1);
            mat.mainTexture=Resources.Load<Texture2D>("siloe");
        }
        if(label=="Disco")mat.SetFloat("_Mode",3);
        mr.sharedMaterial=mat;
    }

    public static readonly string[] Entornos={"EntornoTejoSiloe","EntornoTejoAlameda","EntornoTejoSanAntonio"};
    readonly GameObject[] fondos=new GameObject[3];
    GameObject mercado;
    Material barrio;
    int zona;
    GameObject Fondo(string nombre){
        var go=new GameObject(nombre);
        go.transform.SetParent(pivot,false);
        go.AddComponent<MeshFilter>().sharedMesh=PiezasPatio.Pieza(nombre);
        var r=go.AddComponent<MeshRenderer>();
        if(!barrio)barrio=new Material(Resources.Load<Shader>("Barrio"));
        r.sharedMaterial=barrio;
        r.shadowCastingMode=ShadowCastingMode.Off;
        return go;
    }
    // Las tres canchas de gira comparten un solo espacio de malla en memoria.
    GameObject visita;
    public const int CapaMesaGira=24,FondoMesaGira=23;
    GameObject mesaGira,fichasGira,pisoGira;
    readonly GameObject[] tapetes=new GameObject[3];
    public void GuardarMesa(){
        if(mesaGira)mesaGira.SetActive(false);
        if(pisoGira)pisoGira.SetActive(false);
        if(fichasGira)fichasGira.SetActive(false);
        foreach(var tapete in tapetes)if(tapete)tapete.SetActive(false);
    }
    public void MesaDeViaje(int ciudad){
        Escenario(3+ciudad);
        visita.layer=FondoMesaGira;
        if(!mesaGira){
            pisoGira=Fondo("BaldosasGira");
            pisoGira.layer=FondoMesaGira;
            mesaGira=Fondo("MesaDomino");
            mesaGira.layer=CapaMesaGira;
            fichasGira=Fondo("FichasDomino");
            fichasGira.layer=FondoMesaGira;
        }
        if(!tapetes[ciudad]){
            tapetes[ciudad]=Fondo("TapeteGira"+ciudad);
            tapetes[ciudad].layer=CapaMesaGira;
        }
        mesaGira.SetActive(true);
        pisoGira.SetActive(true);
        fichasGira.SetActive(true);
        tapetes[ciudad].SetActive(true);
        cam.cullingMask=(1<<CapaMesaGira)|(1<<FondoMesaGira);
    }
    public void SobreMesaDeViaje(){
        cam.transform.SetPositionAndRotation(Vector3.up*5,Quaternion.Euler(90,0,0));
        cam.orthographic=true;
        cam.orthographicSize=.68f;
        cam.cullingMask=1<<CapaMesaGira;
    }
    public void Escenario(int indice){
        GuardarMesa();
        if(visita)visita.layer=0;
        if(indice>=3){
            string nombre=Pasaporte.Canchas[indice-3];
            if(!visita)visita=Fondo(nombre);
            else if(visita.name!=nombre){
                var filtro=visita.GetComponent<MeshFilter>();
                var anterior=filtro.sharedMesh;
                filtro.sharedMesh=PiezasPatio.Pieza(nombre);
                visita.name=nombre;
                if(Application.isPlaying)Object.Destroy(anterior);
                else Object.DestroyImmediate(anterior);
            }
        }
        if(visita)visita.SetActive(indice>=3);
        zona=indice;
        if(zona<3 && !fondos[zona])fondos[zona]=Fondo(Entornos[zona]);
        for(int i=0;i<fondos.Length;i++)if(fondos[i])fondos[i].SetActive(i==zona);
        if(zona==1 && !mercado)mercado=Fondo("Alameda");
        if(mercado)mercado.SetActive(zona==1);
        groups["Tienda"].SetActive(zona==0);
    }
    public void Diorama(bool on,float orbit=0) {
        groups["Cielo"].SetActive(!on && zona==0);
        cam.orthographic=on;
        if(on){
            cam.orthographicSize=Mathf.Max(4.34f/cam.aspect,7.6f);
            var center=new Vector3(-.4f,.65f,-1.43f);
            cam.transform.position=center+Quaternion.Euler(0,orbit,0)*new Vector3(3.13f,7.02f,-9.17f);
            cam.transform.LookAt(center);
        }else{
            cam.transform.position=new Vector3(0,1.58f,-4.65f);
            cam.transform.LookAt(new Vector3(0,.47f,0));
            Zoom(0);
        }
    }
    public void Zoom(float amount) {
        cam.fieldOfView=2*Mathf.Atan(.45f/Mathf.Max(.425f,cam.aspect))*Mathf.Rad2Deg-amount*28;
    }
}
