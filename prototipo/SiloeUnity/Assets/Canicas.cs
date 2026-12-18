using UnityEngine;

// Regla de la casa de Caldas. Coordenadas en unidades del tablero, Y hacia el jugador.
public sealed class Canicas {
    public const float Radio=11, Circulo=145, Linea=185;
    public readonly Vector2[] p=new Vector2[8];
    readonly Vector2[] v=new Vector2[8];
    public readonly bool[] fuera=new bool[8];
    public readonly int[] puntos=new int[2];
    public int turno,tiros;
    public bool rodando,fin;
    public float golpe;
    float resto;
    public Canicas(int primero){
        turno=primero;
        p[0]=Vector2.up*Linea;
        for(int i=1;i<=6;i++){
            float a=(i-1)*Mathf.PI/3;
            p[i]=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(i%2==0?86:68);
        }
    }
    public Vector2 Contacto(Vector2 dir){
        // La guía termina donde sale la tiradora si no encuentra otra canica.
        float proy=Vector2.Dot(p[0],dir);
        float largo=-proy+Mathf.Sqrt(Mathf.Max(0,proy*proy+Circulo*Circulo-p[0].sqrMagnitude));
        for(int i=1;i<8;i++){
            if(fuera[i])continue;
            var d=p[i]-p[0];
            float t=Vector2.Dot(d,dir);
            float h=4*Radio*Radio-(d.sqrMagnitude-t*t);
            if(t>0 && h>=0)largo=Mathf.Min(largo,t-Mathf.Sqrt(h));
        }
        return p[0]+dir*largo;
    }
    public void Lanzar(Vector2 dir,float fuerza){
        if(rodando || fin || dir.y>=0 || fuerza<.15f)return;
        v[0]=dir.normalized*Mathf.Lerp(230,790,Mathf.Clamp01(fuerza));
        rodando=true;
        resto=0;
    }
    public void ApuntarCPU(System.Random azar){
        int k=0;
        float mejor=float.MinValue;
        for(int i=1;i<8;i++){
            if(fuera[i])continue;
            var a=p[i];
            float valor=-a.y+Mathf.Abs(a.x)*.35f+(float)azar.NextDouble()*95;
            if(valor>mejor){k=i;mejor=valor;}
        }
        p[0]=new Vector2(Mathf.Clamp(-p[k].x*.55f,-136,136),Linea);
        float error=((float)azar.NextDouble()-.5f)*37;
        Lanzar(p[k]-p[0]+Vector2.right*error,.67f+.27f*(float)azar.NextDouble());
    }
    public void Avanzar(float dt){
        golpe=0;
        resto+=dt;
        const float paso=TresBandas.Paso;
        while(rodando && resto>=paso){
            resto-=paso;
            for(int i=0;i<8;i++)if(!fuera[i])p[i]+=v[i]*paso;
            for(int i=0;i<8;i++)if(!fuera[i]){
                for(int j=i+1;j<8;j++)if(!fuera[j])
                    golpe=Mathf.Max(golpe,TresBandas.Chocar(p,v,i,j,out _,Radio,.916f));
            }
            rodando=false;
            for(int i=0;i<8;i++){
                if(fuera[i])continue;
                if(p[i].magnitude>Circulo+Radio && (i>0 || Vector2.Dot(p[i],v[i])>=0)){
                    if(i>0){fuera[i]=true;puntos[turno]++;}
                    v[i]=Vector2.zero;
                }
                v[i]=Vector2.MoveTowards(v[i],Vector2.zero,475*paso);
                rodando|=v[i].sqrMagnitude>.01f;
            }
            if(rodando)continue;
            tiros++;
            fin=tiros==12 || puntos[turno]>=4;
            if(!fin)turno=1-turno;
            p[0]=Vector2.up*Linea;
            v[0]=Vector2.zero;
        }
    }
}

public sealed partial class Tejo {
    Canicas canicas;
    int abreCanicas;
    bool apuntandoCanica;
    Vector2 inicioCanica,tension;
    float esperaCanica;
    readonly System.Random azarCanicas=new System.Random();
    float EscalaCanicas=>Mathf.Min(1,(H-320)/330);
    Vector2 CentroCanicas=>new Vector2(200,H-133-Canicas.Linea*EscalaCanicas);
    Vector2 EnTiza(Vector2 p)=>CentroCanicas+p*EscalaCanicas;
    void IniciarCanicas(bool revancha){
        abreCanicas=revancha?1-abreCanicas:0;
        canicas=new Canicas(abreCanicas);
        apuntandoCanica=false;
        esperaCanica=.95f;
        Application.targetFrameRate=30;
        Shader.SetGlobalFloat("_CarrilSapo",1);
        VistaViaje();
    }
    void VistaCanicas(){
        // La fachada permanece visible sobre el círculo de tiza.
        float alto=CentroCanicas.y-Canicas.Circulo*EscalaCanicas-24+margenUI.y;
        var cam=court.cam;
        cam.rect=new Rect(0,1-alto/AltoPantalla,1,alto/AltoPantalla);
        cam.aspect=400/alto;
        cam.fieldOfView=2*Mathf.Atan(alto/820)*Mathf.Rad2Deg;
        cam.transform.position-=Vector3.up*Mathf.Lerp(-.14f,.34f,Mathf.InverseLerp(163,380,alto));
    }
    void AccionCanicas(Vector2 p,bool down,bool up,bool atras){
        var c=canicas;
        if(atras || down && RegresarCali.Contains(p)){
            apuntandoCanica=false;
            CambiarEscala(Pasaporte.Caldas);
            return;
        }
        if(c.fin){
            if(down && RepetirCiudad.Contains(p))IniciarCanicas(true);
            else if(down && VerCiudades.Contains(p))MoverRuta(3);
            return;
        }
        if(c.rodando){
            int previo=c.puntos[c.turno];
            int lado=c.turno;
            c.Avanzar(Time.deltaTime);
            if(c.golpe>60)sonido.ToqueBillar(c.golpe/240,true,0);
            int salidas=c.puntos[lado]-previo;
            if(salidas>0){
                sonido.Mano();
                court.grada.ReaccionSapo(lado,30,true,false,false);
            }
            if(c.fin){
                Local.RegistrarNorte(true,c.puntos[0],c.puntos[1]);
                GuardarLocal();
            }
            if(!c.rodando)esperaCanica=.94f;
            return;
        }
        if(c.turno==1){
            esperaCanica-=Time.deltaTime;
            if(esperaCanica<=0)c.ApuntarCPU(azarCanicas);
            return;
        }
        if(Input.touchCount>1 || Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled){
            apuntandoCanica=false;return;
        }
        if(down && Mathf.Abs(p.y-EnTiza(c.p[0]).y)<44){
            c.p[0]=new Vector2(Mathf.Clamp((p.x-200)/EscalaCanicas,-144,144),Canicas.Linea);
            inicioCanica=p;apuntandoCanica=true;
        }
        if(!apuntandoCanica)return;
        tension=inicioCanica-p;
        if(!up)return;
        apuntandoCanica=false;
        if(tension.y<=-12)c.Lanzar(tension,tension.magnitude/90);
    }
    static readonly Color32[] vidrios={
        new Color32(255,240,178,255),new Color32(255,69,54,255),new Color32(43,225,218,255),
        new Color32(255,177,33,255),new Color32(95,155,255,255),new Color32(249,91,180,255),
        new Color32(129,228,61,255),new Color32(199,108,255,255)
    };
    void PintarCanicas(){
        var c=canicas;
        var centro=CentroCanicas;
        float e=EscalaCanicas,r=Canicas.Circulo*e;
        float y=centro.y-r-24;
        Fill(new Rect(0,y,400,H-y+12),new Color32(96,53,66,255));
        for(int i=0;i<10;i++){
            Fill(new Rect(i*40+1,y+3,38,13),i%2==0?new Color32(212,96,66,255):new Color32(238,151,93,255),2);
        }
        Fill(new Rect(9,y+19,382,H-y),new Color32(79,81,99,255),14);
        Dot(centro,r+3,paper);
        Dot(centro,r,new Color32(45,82,90,255));
        var linea=EnTiza(Vector2.up*Canicas.Linea);
        Segmento(linea-Vector2.right*160,linea+Vector2.right*160,4,gold);
        if(apuntandoCanica && tension.y<=-12){
            var dir=tension.normalized;
            var fin=c.Contacto(dir);
            var desde=EnTiza(c.p[0]);
            var hasta=EnTiza(fin);
            for(float t=13;t<Vector2.Distance(desde,hasta);t+=13)Dot(desde+dir*t,2.2f,gold);
            Dot(hasta,Canicas.Radio*e,new Color(1,1,1,.38f));
            Fill(Centrar(H-54,204,15),ink,7);
            Fill(new Rect(100,H-59,200*Mathf.Clamp01(tension.magnitude/90),10),gold,5);
        }
        for(int i=0;i<8;i++){
            if(c.fuera[i] || i==0 && (c.fin || !c.rodando && c.turno!=0))continue;
            var pos=EnTiza(c.p[i]);
            float a=Canicas.Radio*e;
            Dot(pos+new Vector2(1,3),a+1,ink);
            Dot(pos,a,vidrios[i]);
            Dot(pos+Vector2.up*(a*.21f),a*.72f,Color.Lerp(ink,vidrios[i],.57f));
            Dot(pos+Vector2.right*a*.18f,a*.47f,vidrios[i]);
            Dot(pos-new Vector2(.33f,.44f)*a,a*.24f,Color.white);
        }
        Button(RegresarCali,"PATIO",ink,13);
        Card(new Rect(83,17,304,48),ink,15);
        Dibujo(medallas[jugador],Cuadro(new Vector2(108,41),43));
        Dibujo(medallas[Grada.Vera],Cuadro(new Vector2(360,41),43));
        Text(new Rect(135,16,198,27),"TÚ  "+c.puntos[0]+"    •    "+c.puntos[1]+"  VERA",17,gold);
        Text(new Rect(135,41,198,20),"CANICAS   •   TIRO "+Mathf.Min(6,1+(c.fin?c.tiros-1:c.tiros)/2)+"/6",11,paper);
        if(c.fin){
            Card(Centrar(centro.y,298,100),ink,19);
            Title(c.puntos[0]>c.puntos[1]?"¡GANASTE!":c.puntos[0]==c.puntos[1]?"EMPATE":"GANÓ VERA",centro.y-16,24,gold);
            Title("CALDAS   •   RÉCORD "+Local.marcaVera,centro.y+20,15,paper);
            Button(RepetirCiudad,"REVANCHA",jade,15);
            Button(VerCiudades,"A MEDELLÍN",gold,15);
        }else{
            Title(c.rodando?"EN JUEGO":c.turno==1?"TIRA VERA":apuntandoCanica?"SUELTA PARA TIRAR":"TOCA LA LÍNEA Y HALA HACIA ABAJO",H-94,15,gold);
            if(!apuntandoCanica)Title("SACA 4 O LIDERA TRAS 6 TIROS POR PERSONA",H-48,12,paper);
        }
    }
}
