using UnityEngine;
using UnityEngine.Rendering;

// Las ubicaciones son dos anclajes a los lados del carril. El premio pertenece al perfil.
public struct Decoracion {
    const string Clave="siloe.patio.v1";
    const string Posiciones="siloe.patio.posiciones";
    // Dos dígitos en base tres. Cero conserva la ubicación de la versión anterior.
    int posiciones;
    public int PosicionesGuardadas=>posiciones;
    public Decoracion ConPosiciones(int valor){
        var copia=this;
        copia.posiciones=valor>=0 && valor<9?valor:0;
        return copia;
    }
    public int Sitio(int lado)=>lado==0?posiciones%3:posiciones/3;
    public static float Desplazamiento(int sitio)=>sitio==0?0:sitio==1?1.18f:-1.18f;
    public static Vector3 Anclaje(int lado,int sitio)=>new Vector3(lado==0?(sitio==2?-2.41f:-2.65f):.02f,.051f,-3.15f+Desplazamiento(sitio));
    public bool Mover(int desde,int lado,int sitio){
        if(lado<0 || lado>1 || sitio<0 || sitio>2 || desde< -1 || desde>1)return false;
        if(desde>=0){
            if((flores&(1<<desde))==0 || (desde!=lado && (flores&(1<<lado))!=0))return false;
            flores&=~(1<<desde);
        }
        flores|=1<<lado;
        posiciones+=(sitio-Sitio(lado))*(lado==0?1:3);
        return true;
    }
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
    public static Decoracion Cargar(int copas,int plaza,int terraza=0)=>Leer(DatosLocales.GetInt(Clave,0),copas,plaza,terraza).ConPosiciones(DatosLocales.GetInt(Posiciones,0));
    public void Guardar(int copas,int plaza,int terraza=0){
        DatosLocales.SetInt(Posiciones,posiciones);
        DatosLocales.SetInt(Clave,Codigo(copas,plaza,terraza));
        DatosLocales.Save();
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
    public readonly GameObject vitrina,domino,muestra;
    readonly GameObject[] alas=new GameObject[2];
    readonly Mesh[] refrescos=new Mesh[3];
    readonly MeshFilter vaso;
    static readonly string[] sabores={"Lulada","Champus","Cholado"};
    public Mesh BebidaVisible=>vaso.sharedMesh;
    public void Servir(int sabor){
        if(!refrescos[sabor])refrescos[sabor]=Pieza(sabores[sabor]);
        if(vaso.sharedMesh!=refrescos[sabor])vaso.sharedMesh=refrescos[sabor];
    }
    public void ArrimarVaso(float t){
        vaso.transform.localPosition=new Vector3(-.22f*t,.884f+.08f*t*(1-t),.14f*t);
    }
    readonly Material materialPatio;
    static readonly int Peones=Shader.PropertyToID("_Peones"),Fijar=Shader.PropertyToID("_FijarCadena");
    public void MoverPeones(Vector4[] pasos)=>materialPatio.SetVectorArray(Peones,pasos);
    public void Cadena(bool animar)=>materialPatio.SetFloat(Fijar,animar?0:1);
    readonly MeshFilter aviso;
    readonly Mesh[] letreros=new Mesh[Negocio.Nombres.Length];
    public void CambiarAviso(int id,bool visible){
        if(!letreros[id])letreros[id]=Pieza("AvisoPatio"+id);
        aviso.sharedMesh=letreros[id];
        aviso.gameObject.SetActive(visible);
    }
    readonly Mesh[] cometas=new Mesh[4];
    static readonly string[] modelos={"","CometaTricolor","CometaMariposa","CometaGuacamaya"};
    MeshFilter hilo;
    public int CometaVisible{get;private set;}
    public void Volar(int modelo){
        if(CometaVisible==modelo)return;
        CometaVisible=modelo;
        if(modelo==0){hilo.gameObject.SetActive(false);return;}
        if(!hilo){
            var obj=new GameObject("Cometa de la semana"){layer=EstacionesPatio.Capa};
            obj.transform.SetParent(solar.transform,false);
            hilo=obj.AddComponent<MeshFilter>();
            var r=obj.AddComponent<MeshRenderer>();
            r.sharedMaterial=materialPatio;
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        }
        if(!cometas[modelo])cometas[modelo]=Pieza(modelos[modelo]);
        hilo.sharedMesh=cometas[modelo];
        hilo.gameObject.SetActive(true);
    }
    public void Ampliar(int etapa,int hora){
        for(int i=0;i<alas.Length;i++)alas[i].SetActive(etapa>i);
        materialPatio.SetVector("_HoraPatio",hora==2?new Vector4(.48f,.60f,.91f,1):hora==1?
            new Vector4(1.12f,.84f,.67f,.46f):new Vector4(1,1,1,0));
    }
    readonly GameObject[] trofeos=new GameObject[6],banderas=new GameObject[3];
    public enum Estante { Copas, Domino, Viajes, Gira }
    static readonly string[] gira={"Orquidea","Chocolate","Tambor","InsigniaGira0","InsigniaGira1","InsigniaGira2"};
    readonly Mesh[] deGira=new Mesh[6];
    static readonly string[] dobles={"CopaMesa0","CopaMesa1","CopaMesa2","MuestraPano0","MuestraPano1","MuestraPano2"};
    static readonly string[] viajes={"Cabina","Santuario","Reloj","Silleta","Bicicleta","Velero"};
    readonly Mesh[] miniaturas=new Mesh[6],originales=new Mesh[2],deMesa=new Mesh[6];
    readonly MeshFilter[] estantes=new MeshFilter[6];
    readonly GameObject[] norte=new GameObject[3];
    public void ExponerNorte(int mascara){
        for(int i=0;i<norte.Length;i++)norte[i].SetActive((mascara&(1<<i))!=0);
    }
    public Mesh Recuerdo(int indice){
        if(indice>=9 && indice<=11)return norte[indice-9].GetComponent<MeshFilter>().sharedMesh;
        if(indice<6){
            if(!miniaturas[indice])miniaturas[indice]=Pieza(viajes[indice]);
            return miniaturas[indice];
        }
        int id=indice-6;
        if(!deGira[id])deGira[id]=Pieza(gira[id]);
        return deGira[id];
    }
    void Premio(int id,bool visible,Estante pagina){
        if(visible){
            var m=originales[id/3];
            if(pagina!=Estante.Copas){
                var piezas=pagina==Estante.Gira?deGira:pagina==Estante.Viajes?miniaturas:deMesa;
                if(!piezas[id])piezas[id]=Pieza(pagina==Estante.Gira?gira[id]:pagina==Estante.Viajes?viajes[id]:dobles[id]);
                m=piezas[id];
            }
            if(estantes[id].sharedMesh!=m)estantes[id].sharedMesh=m;
        }
        trofeos[id].SetActive(visible);
    }
    public void Premios(int barrio,int arriba,int abajo,Estante pagina=Estante.Copas){
        Premio(barrio,arriba>0,pagina);
        Premio(barrio+3,abajo>0,pagina);
        banderas[barrio].SetActive(arriba>0 || abajo>0);
    }
    public void MostrarClub(bool local,bool mesa){
        vitrina.SetActive(local);
        domino.SetActive(local && mesa);
        muestra.SetActive(true);
    }
    public static readonly string[] Escenarios={"CopaSiloe","CopaAlameda","CopaSanAntonio"};
    readonly MeshFilter piso;
    readonly Mesh patio;
    Mesh escenario;
    // El mueble forma parte del decorado horneado. Conservar solo la última
    // zona de copa en memoria para repetir duelos sin volver a decodificarla.
    public void EscenarioCopa(int zona)=>EscenarioSapo(Escenarios[zona]);
    public void EscenarioViaje(int ciudad)=>EscenarioSapo(Pasaporte.Mallas[ciudad]);
    void EscenarioSapo(string nombre){
        ElegirMesa(MesaSapo.Siloe);
        Aplicar(default);
        if(!escenario || escenario.name!=nombre){
            var previo=escenario;
            escenario=Pieza(nombre);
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
        var material=materialPatio=new Material(Resources.Load<Shader>("Barrio"));
        GameObject Colocar(Transform padre,Mesh m,Vector3 pos,float escala){
            var o=new GameObject(m?m.name:"Refresco");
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
        alas[0]=Colocar(solar.transform,Pieza("JugosPatio"),Vector3.zero,1);
        alas[1]=Colocar(solar.transform,Pieza("TarimaPatio"),Vector3.zero,1);
        alas[0].layer=alas[1].layer=EstacionesPatio.Anexos;
        var mesita=Colocar(alas[0].transform,Pieza("MesaJugos"),new Vector3(-5.035f,.048f,-1.85f),.94f);
        vaso=Colocar(mesita.transform,null,Vector3.up*.884f,1).GetComponent<MeshFilter>();
        letreros[0]=Pieza("AvisoPatio0");
        aviso=Colocar(solar.transform,letreros[0],Vector3.zero,1).GetComponent<MeshFilter>();
        Ampliar(0,0);
        domino=Colocar(solar.transform,Pieza("MesaDomino"),EstacionesPatio.Tablero-Vector3.up*.916f,1);
        muestra=Colocar(domino.transform,Pieza("FichasDomino"),Vector3.zero,1);
        vitrina=Colocar(solar.transform,Pieza("VitrinaPatio"),new Vector3(.407f,.06f,1.94f),1);
        vitrina.layer=EstacionesPatio.Exhibicion;
        for(int i=0;i<norte.Length;i++){
            var adorno=norte[i]=Colocar(vitrina.transform,Pieza(i==0?"MolinoMauro":i==1?"MateraVera":"RutaOvejita"),
                new Vector3(i==0?-.91f:i==1?.91f:0,1.69f,-.12f),1);
            // En el acercamiento a la vitrina se muestran ampliados desde Viajes.
            adorno.layer=EstacionesPatio.Capa;
            adorno.SetActive(false);
        }
        var tejo=originales[0]=Pieza("TrofeoTejo");
        var sapo=originales[1]=Pieza("TrofeoSapo");
        for(int i=0;i<3;i++){
            float x=(i-1)*.938f;
            trofeos[i]=Colocar(vitrina.transform,tejo,new Vector3(x,.89f,-.19f),1);
            trofeos[i+3]=Colocar(vitrina.transform,sapo,new Vector3(x,.177f,-.19f),1);
            banderas[i]=Colocar(vitrina.transform,Pieza("Gallardete"+i),new Vector3(x-.24f,3.26f,1.84f),1);
            estantes[i]=trofeos[i].GetComponent<MeshFilter>();
            estantes[i+3]=trofeos[i+3].GetComponent<MeshFilter>();
            Premios(i,0,0);
        }
        var casa=new GameObject("Recuerdos de Mi Patio");
        casa.layer=mapa.gameObject.layer;
        casa.transform.SetParent(mapa,false);
        // Misma transformación que aplica mapas.py a la casa y al toldo de Mi Patio.
        casa.transform.localPosition=new Vector3(130,4+11*.78f,74/.62f);
        casa.transform.localScale=Vector3.one*.78f;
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
            int lado=i%2,sitio=d.Sitio(lado);
            float dz=Decoracion.Desplazamiento(sitio),signo=lado==0?-1:1;
            materas[i].transform.localPosition=i>=4?Decoracion.Anclaje(lado,sitio):i>=2?
                new Vector3(signo*32,0,-31+dz*16):new Vector3(signo*1.22f,0,-2.08f+dz*.66f);
            materas[i].GetComponent<MeshFilter>().sharedMesh=d.frutas?canasta:flor;
            materas[i].SetActive((d.flores&(1<<(i%2)))!=0);
        }
        foreach(var pieza in luces){
            pieza.GetComponent<MeshFilter>().sharedMesh=d.estrellas?estrellas:luz;
            pieza.SetActive(d.luces || d.estrellas);
        }
    }
}
