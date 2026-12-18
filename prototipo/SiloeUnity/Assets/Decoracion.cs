using UnityEngine;
using UnityEngine.Rendering;

// Las ubicaciones son dos anclajes a los lados del carril. El premio pertenece al perfil.
public struct Decoracion {
    const string Clave="siloe.patio.v1";
    public int toldo;
    public int flores;
    public bool luces,frutas,estrellas;
    public static readonly Color[] Colores={new Color32(244,68,46,255),new Color32(12,212,199,255),
        new Color32(245,70,160,255),new Color32(255,181,14,255)};
    public int Codigo(int copas,int plaza=0,int terraza=0)=>Mathf.Clamp(toldo,0,3) | (Mathf.Clamp(flores,0,3)<<2) | (estrellas && terraza>0?64:luces && copas>0?16:0) | (frutas && plaza>0?32:0);
    public static Decoracion Leer(int codigo,int copas,int plaza=0,int terraza=0){
        if(codigo<0 || codigo>127 || (codigo&80)==80)return default;
        return new Decoracion{toldo=codigo&3,flores=(codigo>>2)&3,luces=copas>0 && (codigo&16)!=0,frutas=plaza>0 && (codigo&32)!=0,estrellas=terraza>0 && (codigo&64)!=0};
    }
    public static Decoracion Cargar(int copas,int plaza,int terraza=0)=>Leer(PlayerPrefs.GetInt(Clave,0),copas,plaza,terraza);
    public void Guardar(int copas,int plaza,int terraza=0){
        PlayerPrefs.SetInt(Clave,Codigo(copas,plaza,terraza));
        PlayerPrefs.Save();
    }
}

public sealed class PiezasPatio {
    readonly Mesh flor,canasta,luz,estrellas;
    readonly GameObject[] materas=new GameObject[6],luces=new GameObject[3];
    static readonly int ColorToldo=Shader.PropertyToID("_ColorToldo");
    public static Mesh Pieza(string nombre){
        var datos=Resources.Load<TextAsset>(nombre);
        var m=Cali.Leer(datos.bytes);
        m.name=nombre;
        m.UploadMeshData(true);
        Resources.UnloadAsset(datos);
        return m;
    }
    public readonly GameObject solar;
    public static readonly string[] Escenarios={"CopaSiloe","CopaAlameda","CopaSanAntonio"};
    readonly MeshFilter piso;
    readonly Mesh patio;
    Mesh escenario;
    // El mueble forma parte del decorado horneado. Conservar solo la última
    // zona de copa en memoria para repetir duelos sin volver a decodificarla.
    public void EscenarioCopa(int zona){
        ElegirMesa(MesaSapo.Siloe);
        Aplicar(default);
        if(!escenario || escenario.name!=Escenarios[zona]){
            var previo=escenario;
            escenario=Pieza(Escenarios[zona]);
            if(previo){
                if(Application.isPlaying)Object.Destroy(previo);
                else Object.DestroyImmediate(previo);
            }
        }
        piso.sharedMesh=escenario;
    }
    readonly GameObject[] mesas=new GameObject[3];
    public void ElegirMesa(MesaSapo tipo){
        piso.sharedMesh=patio;
        int indice=(int)tipo;
        if(indice!=0 && !mesas[indice]){
            var mesa=mesas[indice]=new GameObject("Sapo · "+tipo);
            mesa.transform.SetParent(solar.transform,false);
            mesa.layer=EstacionesPatio.Capa;
            mesa.AddComponent<MeshFilter>().sharedMesh=Pieza("Sapo"+tipo);
            var r=mesa.AddComponent<MeshRenderer>();
            r.sharedMaterial=solar.GetComponent<MeshRenderer>().sharedMaterial;
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
        }
        for(int i=1;i<mesas.Length;i++)if(mesas[i])mesas[i].SetActive(indice==i);
        Shader.SetGlobalFloat("_MesaAlterna",indice==0?0:1);
    }
    public PiezasPatio(Transform cancha,Transform mapa){
        flor=Pieza("Matera");
        canasta=Pieza("Canasta");
        luz=Pieza("Faroles");
        estrellas=Pieza("Estrellas");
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
        solar=Colocar(cancha,Pieza("PatioD"),Vector3.zero,1);
        piso=solar.GetComponent<MeshFilter>();
        patio=piso.sharedMesh;
        solar.layer=EstacionesPatio.Capa;
        solar.SetActive(false);
        var casa=new GameObject("Recuerdos de Mi Patio");
        casa.layer=mapa.gameObject.layer;
        casa.transform.SetParent(mapa,false);
        // Origen local de la casa en la colección 07 de Cali.blend.
        casa.transform.localPosition=new Vector3(307,11,120);
        casa.transform.localRotation=Quaternion.Euler(0,-.28f*Mathf.Rad2Deg,0);
        for(int i=0;i<2;i++){
            float lado=i==0?-1:1;
            materas[i]=Colocar(cancha,flor,new Vector3(lado*1.22f,0,-2.08f),.97f);
            materas[4+i]=Colocar(solar.transform,flor,new Vector3(i==0?-2.65f:.02f,.051f,-3.15f),1.17f);
            materas[2+i]=Colocar(casa.transform,flor,new Vector3(lado*32,0,-31),29);
        }
        luces[0]=Colocar(cancha,luz,Vector3.zero,1);
        luces[2]=Colocar(solar.transform,luz,new Vector3(-.32f,.21f,2.83f),1.04f);
        luces[1]=Colocar(casa.transform,luz,new Vector3(-4,6,6),23);
    }
    public void Aplicar(Decoracion d){
        Shader.SetGlobalColor(ColorToldo,d.toldo==0?Color.clear:Decoracion.Colores[d.toldo]);
        for(int i=0;i<materas.Length;i++){
            materas[i].GetComponent<MeshFilter>().sharedMesh=d.frutas?canasta:flor;
            materas[i].SetActive((d.flores&(1<<(i%2)))!=0);
        }
        foreach(var pieza in luces){
            pieza.GetComponent<MeshFilter>().sharedMesh=d.estrellas?estrellas:luz;
            pieza.SetActive(d.luces || d.estrellas);
        }
    }
}
