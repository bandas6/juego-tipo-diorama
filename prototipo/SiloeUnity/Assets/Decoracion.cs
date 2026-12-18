using UnityEngine;
using UnityEngine.Rendering;

// Las ubicaciones son dos anclajes a los lados del carril. El premio pertenece al perfil.
public struct Decoracion {
    const string Clave="siloe.patio.v1";
    public int toldo;
    public int flores;
    public bool luces;
    public static readonly Color[] Colores={new Color32(244,68,46,255),new Color32(12,212,199,255),
        new Color32(245,70,160,255),new Color32(255,181,14,255)};
    public int Codigo(int copas)=>Mathf.Clamp(toldo,0,3) | (Mathf.Clamp(flores,0,3)<<2) | (luces && copas>0?16:0);
    public static Decoracion Leer(int codigo,int copas){
        if(codigo<0 || codigo>31)return default;
        return new Decoracion{toldo=codigo&3,flores=(codigo>>2)&3,luces=copas>0 && (codigo&16)!=0};
    }
    public static Decoracion Cargar(int copas)=>Leer(PlayerPrefs.GetInt(Clave,0),copas);
    public void Guardar(int copas){
        PlayerPrefs.SetInt(Clave,Codigo(copas));
        PlayerPrefs.Save();
    }
}

public sealed class PiezasPatio {
    readonly GameObject[] materas=new GameObject[4],luces=new GameObject[2];
    static readonly int ColorToldo=Shader.PropertyToID("_ColorToldo");
    static Mesh Pieza(string nombre){
        var datos=Resources.Load<TextAsset>(nombre);
        var m=Cali.Leer(datos.bytes);
        m.name=nombre;
        m.UploadMeshData(true);
        Resources.UnloadAsset(datos);
        return m;
    }
    public PiezasPatio(Transform cancha,Transform mapa){
        var flor=Pieza("Matera");
        var luz=Pieza("Faroles");
        var material=new Material(Resources.Load<Shader>("Barrio"));
        GameObject Colocar(Transform padre,Mesh m,Vector3 pos,float escala){
            var o=new GameObject(m.name);
            o.layer=padre.gameObject.layer;
            o.transform.SetParent(padre,false);
            o.transform.localPosition=pos;
            o.transform.localScale=Vector3.one*escala;
            o.AddComponent<MeshFilter>().sharedMesh=m;
            var r=o.AddComponent<MeshRenderer>();
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
            r.sharedMaterial=material;
            return o;
        }
        var casa=new GameObject("Recuerdos de Mi Patio");
        casa.layer=mapa.gameObject.layer;
        casa.transform.SetParent(mapa,false);
        // Origen local de la casa en la colección 07 de Cali.blend.
        casa.transform.localPosition=new Vector3(307,11,120);
        casa.transform.localRotation=Quaternion.Euler(0,-.28f*Mathf.Rad2Deg,0);
        for(int i=0;i<2;i++){
            float lado=i==0?-1:1;
            materas[i]=Colocar(cancha,flor,new Vector3(lado*1.22f,0,-2.08f),.97f);
            materas[2+i]=Colocar(casa.transform,flor,new Vector3(lado*32,0,-31),29);
        }
        luces[0]=Colocar(cancha,luz,Vector3.zero,1);
        luces[1]=Colocar(casa.transform,luz,new Vector3(-4,6,6),23);
    }
    public void Aplicar(Decoracion d){
        Shader.SetGlobalColor(ColorToldo,d.toldo==0?Color.clear:Decoracion.Colores[d.toldo]);
        for(int i=0;i<materas.Length;i++)materas[i].SetActive((d.flores&(1<<(i%2)))!=0);
        foreach(var luz in luces)luz.SetActive(d.luces);
    }
}
