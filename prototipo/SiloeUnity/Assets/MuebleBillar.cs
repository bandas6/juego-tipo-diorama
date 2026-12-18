using UnityEngine;
using UnityEngine.Rendering;

// El salón usa el mismo espacio de la mesa de dominó. La cámara superior rota
// el eje largo para aprovechar el teléfono vertical sin deformar la mesa.
public sealed class MuebleBillar {
    const int Capa=26;
    public const float Largo=3.16f;
    readonly GameObject raiz;
    readonly Transform taco;
    readonly Transform[] bolas=new Transform[3];
    readonly Material mesaMaterial;
    static readonly int[] centros={Shader.PropertyToID("_Blanca"),Shader.PropertyToID("_Amarilla"),Shader.PropertyToID("_Roja")};
    readonly GameObject piso;
    public MuebleBillar(Transform padre){
        var shader=Resources.Load<Shader>("SalonBillar");
        Material Acabado(int pieza){
            var m=new Material(shader);
            m.SetFloat("_Pieza",pieza);
            return m;
        }
        Transform Crear(string nombre,Mesh mesh,Transform padrePieza,Material material){
            var go=new GameObject(nombre){layer=Capa};
            go.transform.SetParent(padrePieza,false);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>();
            r.sharedMaterial=material;
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
            return go.transform;
        }
        mesaMaterial=Acabado(0);
        raiz=Crear("Tres bandas",PiezasPatio.Pieza("Billar"),padre,mesaMaterial).gameObject;
        var suelo=new Mesh{
            vertices=new[]{new Vector3(-4,0,-3),new Vector3(-4,0,3),new Vector3(4,0,3),new Vector3(4,0,-3)},
            triangles=new[]{0,1,2,0,2,3}
        };
        piso=Crear("Piso del salón",suelo,raiz.transform,Acabado(5)).gameObject;
        piso.SetActive(false);
        raiz.transform.localPosition=EstacionesPatio.Tablero-Vector3.up*.916f;
        string[] nombres={"BolaMarfil","BolaOro","BolaRoja"};
        for(int i=0;i<3;i++){
            bolas[i]=Crear(nombres[i],PiezasPatio.Pieza(nombres[i]),raiz.transform,Acabado(i+1));
        }
        taco=Crear("Taco",PiezasPatio.Pieza("Taco"),raiz.transform,Acabado(4));
        taco.localScale=new Vector3(1.55f,1.55f,1);
        Colocar(new TresBandas(),0,Vector2.up,-1);
    }
    public void Mostrar(Camera cam){
        piso.SetActive(false);
        cam.cullingMask|=1<<Capa;
        raiz.SetActive(true);
    }
    public bool Visible=>raiz.activeInHierarchy;
    // La exhibición no comparte ni las bolas ni el historial del duelo.
    readonly TresBandas muestra=new TresBandas();
    int turno;
    float resto,espera=.75f;
    public void Exhibicion(float dt){
        if(!muestra.Rodando){
            espera-=dt;
            if(espera<=0){
                turno=1-turno;
                var blanco=muestra.p[2]-muestra.p[turno];
                var rumbo=blanco.normalized+new Vector2(-blanco.y,blanco.x).normalized*(.032f/Mathf.Max(.1f,blanco.magnitude));
                muestra.Tirar(turno,rumbo,.73f);
                espera=1.5f;
            }
        }
        if(muestra.Rodando){
            resto+=Mathf.Min(dt,.1f);
            while(resto>=TresBandas.Paso){
                if(muestra.Rodando)muestra.Actualizar();
                resto-=TresBandas.Paso;
            }
        }
        Colocar(muestra,turno,Vector2.up,-1);
    }
    public void Ocultar(){raiz.SetActive(false);}
    public void Encuadrar(Camera cam,float alto,float longitud,float centro){
        piso.SetActive(true);
        cam.orthographic=true;
        cam.orthographicSize=Largo*alto/(2*longitud);
        cam.cullingMask=1<<Capa;
        var origen=raiz.transform.position+Vector3.up*5+Vector3.right*((centro-alto/2)*Largo/longitud);
        cam.transform.SetPositionAndRotation(origen,Quaternion.LookRotation(Vector3.down,Vector3.right));
    }
    static Vector3 Plano(Vector2 p)=>new Vector3(p.y,0,-p.x);
    public void Colocar(TresBandas mesa,int turno,Vector2 dir,float retiro){
        for(int i=0;i<3;i++){
            Vector3 pos=Plano(mesa.p[i])+Vector3.up*(.8f+TresBandas.Radio);
            var viaje=pos-bolas[i].localPosition;
            if(viaje.sqrMagnitude>.0000001f && viaje.sqrMagnitude<.38f)
                bolas[i].Rotate(Vector3.Cross(Vector3.up,viaje).normalized,viaje.magnitude*Mathf.Rad2Deg/TresBandas.Radio,Space.World);
            bolas[i].localPosition=pos;
            mesaMaterial.SetVector(centros[i],new Vector4(mesa.p[i].x,mesa.p[i].y,0,0));
        }
        taco.gameObject.SetActive(retiro>=0);
        if(retiro<0)return;
        var direccion=Plano(dir);
        taco.localPosition=bolas[turno].localPosition-direccion*(TresBandas.Radio+retiro)+Vector3.up*.014f;
        taco.localRotation=Quaternion.LookRotation(direccion-Vector3.up*.115f,Vector3.up);
    }
}
