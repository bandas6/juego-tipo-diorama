using UnityEngine;
using UnityEngine.Rendering;

// El salón usa el mismo espacio de la mesa de dominó. La cámara superior rota
// el eje largo para aprovechar el teléfono vertical sin deformar la mesa.
public sealed class MuebleBillar {
    const int Capa=26;
    public const int CapaSala=19;
    readonly Mesh[] locales=new Mesh[3];
    readonly Mesh[] mesas=new Mesh[3];
    readonly MeshFilter local,mueble;
    static readonly string[] modelos={"Billar","BillarAlameda","BillarMirador"};
    static readonly Color[] fondos={new Color32(3,62,65,255),new Color32(8,45,86,255),new Color32(58,24,78,255)};
    static readonly Color[] luces={new Color32(8,159,141,255),new Color32(14,138,193,255),new Color32(143,80,174,255)};
    public Color FondoPaño{get;private set;}
    public void Vestir(int barrio){
        if(!mesas[barrio])mesas[barrio]=PiezasPatio.Pieza(modelos[barrio]);
        if(mueble.sharedMesh==mesas[barrio])return;
        mueble.sharedMesh=mesas[barrio];
        FondoPaño=fondos[barrio];
        sombraMaterial.SetVector("_PanoOscuro",FondoPaño);
        mesaMaterial.SetVector("_PanoOscuro",FondoPaño);
        mesaMaterial.SetVector("_PanoClaro",luces[barrio]);
    }
    public Vector3 Centro=>raiz.transform.position;
    public Vector3 Mundo(Vector2 p)=>Centro+Plano(p)+Vector3.up*(.8f+TresBandas.Radio);
    public void PrepararSala(int barrio){
        Vestir(barrio);
        if(!locales[barrio])locales[barrio]=PiezasPatio.Pieza("Salon"+barrio);
        local.sharedMesh=locales[barrio];
    }
    public const float Largo=3.16f;
    readonly GameObject raiz;
    readonly Transform taco;
    readonly Transform[] bolas=new Transform[3],numeradas=new Transform[16];
    readonly GameObject troneras;
    readonly Material[] acabadosPool=new Material[16];
    static readonly int hundida=Shader.PropertyToID("_Hundida");
    readonly Mesh sombras;
    readonly Material sombraMaterial;
    readonly Vector3[] verticesSombra=new Vector3[16*4];
    public static readonly Color32[] Colores={
        new Color32(255,249,227,255),new Color32(255,189,6,255),new Color32(30,95,255,255),
        new Color32(248,39,50,255),new Color32(150,64,219,255),new Color32(255,110,14,255),
        new Color32(8,175,92,255),new Color32(164,29,51,255),new Color32(22,18,37,255)};
    static Texture2D Numeros(){
        // Atlas de glifos de 3 x 5, dos dígitos por casilla.
        var tex=new Texture2D(128,8,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
        int[] cifras={0x7b6f,0x2c97,0x73e7,0x73cf,0x5bc9,0x79cf,0x79ef,0x7249,0x7bef,0x7bcf};
        var pix=new Color32[128*8];
        for(int i=1;i<16;i++){
            void Numero(int n,int x){
                for(int j=0;j<15;j++)if((cifras[n]&(1<<(14-j)))!=0)
                    pix[128*(6-j/3)+8*i+x+j%3]=new Color32(255,255,255,255);
            }
            if(i>=10)Numero(1,0);
            Numero(i%10,i>=10?4:2);
        }
        tex.SetPixels32(pix);
        tex.Apply(false,true);
        return tex;
    }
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
        sombraMaterial=Acabado(7);
        raiz=Crear("Tres bandas",null,padre,mesaMaterial).gameObject;
        mueble=raiz.GetComponent<MeshFilter>();
        Vestir(0);
        var suelo=new Mesh{
            vertices=new[]{new Vector3(-4,0,-3),new Vector3(-4,0,3),new Vector3(4,0,3),new Vector3(4,0,-3)},
            triangles=new[]{0,1,2,0,2,3}
        };
        piso=Crear("Piso del salón",suelo,raiz.transform,Acabado(5)).gameObject;
        piso.SetActive(false);
        var sala=Crear("Salón de barrio",null,raiz.transform,Acabado(6));
        sala.gameObject.layer=CapaSala;
        local=sala.GetComponent<MeshFilter>();
        sala.gameObject.SetActive(false);
        raiz.transform.localPosition=EstacionesPatio.Tablero-Vector3.up*.916f;
        string[] nombres={"BolaMarfil","BolaOro","BolaRoja"};
        for(int i=0;i<3;i++){
            bolas[i]=Crear(nombres[i],PiezasPatio.Pieza(nombres[i]),raiz.transform,Acabado(i+1));
        }
        troneras=Crear("Seis troneras",PiezasPatio.Pieza("Troneras"),raiz.transform,Acabado(6)).gameObject;
        var cifras=Numeros();
        var indices=new int[16*6];
        for(int i=0;i<16;i++){
            var pintura=acabadosPool[i]=Acabado(1);
            pintura.SetFloat("_Numero",i);
            pintura.SetTexture("_Cifras",cifras);
            pintura.SetVector("_Tinte",(Color)Colores[i>8?i-8:i]);
            numeradas[i]=Crear("Pool "+i,bolas[0].GetComponent<MeshFilter>().sharedMesh,raiz.transform,pintura);
            numeradas[i].gameObject.SetActive(false);
            int a=i*4,b=i*6;
            indices[b]=indices[b+3]=a;indices[b+1]=a+1;
            indices[b+2]=indices[b+4]=a+2;indices[b+5]=a+3;
        }
        sombras=new Mesh{vertices=verticesSombra,triangles=indices};
        sombras.MarkDynamic();
        sombras.bounds=new Bounds(Vector3.up*.8f,new Vector3(3.2f,.1f,1.8f));
        var uv=new Vector2[64];
        for(int i=0;i<64;i++)uv[i]=new Vector2(i%4==0 || i%4==3?-1:1,i%4<2?-1:1);
        sombras.uv=uv;
        Crear("Sombras",sombras,troneras.transform,sombraMaterial);
        taco=Crear("Taco",PiezasPatio.Pieza("Taco"),raiz.transform,Acabado(4));
        taco.localScale=new Vector3(1.55f,1.55f,1);
        Colocar(new TresBandas(),0,Vector2.up,-1);
    }
    public void Mostrar(Camera cam){
        piso.SetActive(false);
        local.gameObject.SetActive(false);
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
    public void Fondo(Camera cam,bool sala){
        piso.SetActive(true);
        local.gameObject.SetActive(sala);
        cam.cullingMask=(1<<Capa)|(sala?1<<CapaSala:0);
    }
    public void Encuadrar(Camera cam,float alto,float longitud,float centro,float x,bool horizontal=false){
        Fondo(cam,false);
        cam.orthographic=true;
        cam.orthographicSize=Largo*alto/(2*longitud);
        if(horizontal){
            cam.transform.SetPositionAndRotation(Centro+Vector3.up*5,Quaternion.LookRotation(Vector3.down,Vector3.forward));
            return;
        }
        var origen=Centro+Vector3.up*5+(Vector3.right*(centro-alto/2)+Vector3.forward*(x-200))*Largo/longitud;
        cam.transform.SetPositionAndRotation(origen,Quaternion.LookRotation(Vector3.down,Vector3.right));
    }
    static Vector3 Plano(Vector2 p)=>new Vector3(p.y,0,-p.x);
    void CambiarMesa(bool pool){
        if(troneras.activeSelf==pool)return;
        troneras.SetActive(pool);
        mesaMaterial.SetFloat("_Pool",pool?1:0);
        foreach(var b in bolas)b.gameObject.SetActive(!pool);
        if(!pool)foreach(var b in numeradas)b.gameObject.SetActive(false);
    }
    public void Colocar(PoolBarrio mesa,Vector2 dir,float retiro,Vector2 efecto=default){
        CambiarMesa(true);
        for(int i=0;i<16;i++){
            var caida=mesa.caidas[i];
            bool ver=i<=mesa.total && (!mesa.fuera[i] || caida.Activa);
            var bola=numeradas[i];
            if(bola.gameObject.activeSelf!=ver){
                bola.gameObject.SetActive(ver);
                acabadosPool[i].SetFloat(hundida,0);
            }
            var centro=ver?Plano(mesa.p[i])+Vector3.up*.801f:Vector3.zero;
            if(caida.Activa){
                bola.localPosition=Plano(caida.Posicion)+Vector3.up*(.8f+TresBandas.Radio-caida.Descenso);
                acabadosPool[i].SetFloat(hundida,caida.Progreso);
            }else if(ver){
                // La blanca y la negra pueden reponerse al terminar la caída
                // sin que se oculte la malla entre dos fotogramas.
                if(bola.localPosition.y<.8f+TresBandas.Radio-.00001f)acabadosPool[i].SetFloat(hundida,0);
                var pos=centro+Vector3.up*(TresBandas.Radio-.001f);
                if(i==0 && mesa.Rodando)Rodar(bola,pos);
                bola.localPosition=pos;
            }
            for(int j=0;j<4;j++){
                var uv=new Vector3(j<2?-1:1,0,j==0 || j==3?1:-1);
                verticesSombra[4*i+j]=ver && !caida.Activa?centro+uv*.041f:Vector3.zero;
            }
        }
        sombras.SetVertices(verticesSombra,0,64,MeshUpdateFlags.DontRecalculateBounds);
        PonerTaco(mesa.p,mesa.fuera,mesa.total+1,0,dir,retiro,efecto);
    }
    static void Rodar(Transform bola,Vector3 pos){
        var viaje=pos-bola.localPosition;
        if(viaje.sqrMagnitude>.0000001f && viaje.sqrMagnitude<.38f)
            bola.Rotate(Vector3.Cross(Vector3.up,viaje).normalized,viaje.magnitude*Mathf.Rad2Deg/TresBandas.Radio,Space.World);
    }
    public void Colocar(TresBandas mesa,int turno,Vector2 dir,float retiro,Vector2 efecto=default){
        CambiarMesa(false);
        for(int i=0;i<3;i++){
            Vector3 pos=Plano(mesa.p[i])+Vector3.up*(.8f+TresBandas.Radio);
            Rodar(bolas[i],pos);
            bolas[i].localPosition=pos;
            mesaMaterial.SetVector(centros[i],new Vector4(mesa.p[i].x,mesa.p[i].y,0,0));
        }
        PonerTaco(mesa.p,null,3,turno,dir,retiro,efecto);
    }
    void PonerTaco(Vector2[] posiciones,bool[] fuera,int cantidad,int turno,Vector2 dir,float retiro,Vector2 efecto){
        taco.gameObject.SetActive(retiro>=0);
        if(retiro<0)return;
        var direccion=Plano(dir);
        float inclinacion=.115f;
        // Levantar la culata si otra bola queda detrás de la tiradora.
        for(int i=0;i<cantidad;i++){
            if(i==turno || (fuera!=null && fuera[i]))continue;
            var delta=posiciones[turno]-posiciones[i];
            float atras=Vector2.Dot(delta,dir);
            if(atras>0 && delta.sqrMagnitude-atras*atras<.0025f)
                inclinacion=Mathf.Max(inclinacion,Mathf.Min(.8f,.034f/atras));
        }
        var contacto=(Plano(new Vector2(dir.y,-dir.x))*efecto.x+Vector3.up*efecto.y)*.018f;
        float profundidad=Mathf.Sqrt(TresBandas.Radio*TresBandas.Radio-contacto.sqrMagnitude);
        taco.localPosition=Plano(posiciones[turno])+Vector3.up*(.8f+TresBandas.Radio+inclinacion*retiro)
            -direccion*(profundidad+retiro)+contacto;
        taco.localRotation=Quaternion.LookRotation(direccion-Vector3.up*inclinacion,Vector3.up);
    }
}
