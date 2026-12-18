using UnityEngine;

// Regla de la finca. Las dos personas tiran desde la misma marca en cada ronda.
// Distancias del tablero independientes de la resolución y paso de física de billar.
public sealed class Cucunuba {
    public const float Largo=318,Radio=9;
    static readonly int[] valores={2,4,6,10,6,4,2};
    static readonly int[] salidas={0,-87,105,65,-120};
    public static float Centro(int i)=>(i-3)*49;
    public static float Ancho(int i)=>i==3?30:40;
    public static int Valor(int i)=>valores[i];
    public readonly int[] puntos=new int[2];
    public readonly int[] historial=new int[10];
    public int tiros,turno,puerta=-1;
    public bool rodando,corta,rebote;
    public bool Fin=>tiros==10 && !rodando;
    public Vector2 bola;
    Vector2 v;
    float resto;
    public bool golpe;
    public Cucunuba(int primero){turno=primero;Colocar();}
    public void Colocar(){
        bola=new Vector2(salidas[Mathf.Min(4,tiros/2)],0);
        rebote=corta=false;puerta=-1;
    }
    public static int Paso(float x){
        for(int i=0;i<7;i++)if(Mathf.Abs(x-Centro(i))<=Ancho(i)*.5f-Radio)return i;
        return -1;
    }
    public static float Alcance(float fuerza){
        float rapidez=Mathf.Lerp(230,735,fuerza);
        return rapidez*rapidez/(2*426);
    }
    public void Soltar(Vector2 direccion,float fuerza){
        if(rodando || Fin || fuerza<.15f || direccion.y<=0)return;
        v=direccion.normalized*Mathf.Lerp(230,735,fuerza);
        rodando=true;resto=0;
    }
    public void Cpu(System.Random azar){
        int casilla=azar.Next(100)<42?3:azar.Next(2)==0?2:4;
        float x=Centro(casilla)+((float)azar.NextDouble()-.5f)*28;
        Soltar(new Vector2(x-bola.x,Largo),.66f+.31f*(float)azar.NextDouble());
    }
    public void Avanzar(float dt){
        golpe=false;
        const float paso=TresBandas.Paso;
        resto+=dt;
        while(rodando && resto>=paso){
            resto-=paso;
            Vector2 previo=bola;
            bola+=v*paso;
            if(Mathf.Abs(bola.x)>166){
                bola.x=Mathf.Sign(bola.x)*(332-Mathf.Abs(bola.x));
                v.x*=-.63f;golpe=true;
            }
            if(!rebote && bola.y>=Largo){
                bola=Vector2.Lerp(previo,bola,Mathf.InverseLerp(previo.y,bola.y,Largo));
                puerta=Paso(bola.x);
                if(puerta>=0){Terminar();return;}
                rebote=golpe=true;
                v=new Vector2(v.x*.54f,-v.y*.32f);
            }
            v=Vector2.MoveTowards(v,Vector2.zero,426*paso);
            if(v.sqrMagnitude<.01f){
                corta=!rebote;
                Terminar();
            }
        }
    }
    void Terminar(){
        int pts=puerta<0?0:Valor(puerta);
        puntos[turno]+=pts;
        historial[tiros/2*2+turno]=pts;
        tiros++;rodando=false;
    }
    public void Siguiente(){if(!Fin){turno=1-turno;Colocar();}}
}

public sealed partial class Tejo {
    Cucunuba puertas;
    float pausaPuerta;
    bool halandoPuerta,anotadoPuerta;
    int abrePuerta;
    Vector2 inicioPuerta,gestoPuerta;
    float RayaFinca=>H-128;
    float FrenteFinca=>Mathf.Max(194,RayaFinca-390);
    Vector2 EnPista(Vector2 v)=>new Vector2(200+v.x,RayaFinca-(RayaFinca-FrenteFinca)*v.y/Cucunuba.Largo);
    Rect PremioFinca=>Centrar((RayaFinca+FrenteFinca)*.5f,326,148);
    void AbrirPuertas(bool revancha){
        abrePuerta=revancha?1-abrePuerta:0;
        puertas=new Cucunuba(abrePuerta);
        pausaPuerta=.8f;
        halandoPuerta=anotadoPuerta=premioNorte=false;
        Application.targetFrameRate=30;
        VistaViaje();
    }
    void TirarPuertas(Vector2 p,bool down,bool up,bool atras){
        var c=puertas;
        if(atras || down && RegresarCali.Contains(p)){
            halandoPuerta=false;puertas=null;VistaViaje();return;
        }
        if(c.Fin){
            if(down && PremioFinca.Contains(p) && Local.victoriasFinca>0)VerNorte(2);
            else if(down && RepetirCiudad.Contains(p))AbrirPuertas(true);
            else if(down && VerCiudades.Contains(p))MoverRuta(Pasaporte.Posicion(1));
            return;
        }
        if(c.rodando){
            c.Avanzar(Time.deltaTime);
            if(c.golpe)sonido.FichaDomino(true);
            if(c.rodando)return;
            if(c.puerta>=0)sonido.CampanaTaller();
            anotadoPuerta=true;pausaPuerta=.98f;
            if(c.Fin){
                premioNorte=Local.RegistrarFinca(c.puntos[0],c.puntos[1]);
                GuardarLocal();
                if(premioNorte)sonido.Mano();
            }
            return;
        }
        if(anotadoPuerta){
            pausaPuerta-=Time.deltaTime;
            if(pausaPuerta<=0){anotadoPuerta=false;c.Siguiente();pausaPuerta=.85f;}
            return;
        }
        if(c.turno==1){
            pausaPuerta-=Time.deltaTime;
            if(pausaPuerta<=0)c.Cpu(azarCanicas);
            return;
        }
        if(Input.touchCount>1 || Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled){halandoPuerta=false;return;}
        if(down && Mathf.Abs(p.y-RayaFinca)<52){
            inicioPuerta=p;halandoPuerta=true;
        }
        if(!halandoPuerta)return;
        gestoPuerta=new Vector2(inicioPuerta.x-p.x,(p.y-inicioPuerta.y)*Cucunuba.Largo/(RayaFinca-FrenteFinca));
        if(up){
            halandoPuerta=false;
            if(p.y-inicioPuerta.y>=12)c.Soltar(gestoPuerta,(p-inicioPuerta).magnitude/89);
        }
    }
    void PintarPuertas(){
        var c=puertas;
        float y=FrenteFinca,b=RayaFinca;
        Button(RegresarCali,HayTirosRurales?"PAUSA":"FINCA",ink,13);
        Card(new Rect(82,17,305,49),ink,15);
        for(int j=0;j<2;j++){
            Dibujo(medallas[j==0?jugador:Rival],Cuadro(new Vector2(j==0?107:362,41),43));
            Text(new Rect(126+j*113,20,105,23),(j==0?"TÚ":Rival==5?"MARLENY":"GILBERTO")+"  "+c.puntos[j],13,j==c.turno?gold:paper);
            for(int i=0;i<5;i++){
                int k=i*2+j;
                bool listo=i<c.tiros/2 || i==c.tiros/2 && c.tiros%2==1 && j==abrePuerta;
                var centro=new Vector2(141+j*114+i*19,52);
                Dot(centro,8,listo?jade:uva);
                if(listo)Text(Cuadro(centro,19),c.historial[k].ToString(),10,paper);
            }
        }
        Fill(new Rect(0,y-92,400,H-y+108),ink);
        for(int j=0;j<11;j++){
            float x=25+j*32;
            Fill(new Rect(x,y-4,32,b-y+36),j%2==0?new Color32(181,98,58,255):new Color32(191,108,66,255));
            for(int k=0;k<4;k++){
                float veta=(13*j+7*k)%27;
                float v=y+40+(b-y-98)*((j*17+k*31)%101)/101;
                Fill(new Rect(x+veta,v,1.6f,17+veta),new Color32(118,52,34,52),.8f);
            }
        }
        for(int j=0;j<2;j++){
            float x=j==0?42:358;
            for(int k=0;k<4;k++){
                var p=new Vector2(x,Mathf.Lerp(y+65,b-54,k/3f));
                Dot(p,6,new Color32(128,56,38,180));
                Dot(p,3.5f,gold);
            }
        }
        for(int j=0;j<2;j++){
            Fill(new Rect(j==0?12:375,y-7,13,b-y+39),jade,5);
            Fill(new Rect(j==0?22:375,y,3,b-y+24),gold,1);
        }
        for(int k=0;k<7;k++){
            float x=200+Cucunuba.Centro(k);
            float ancho=Cucunuba.Ancho(k);
            bool acierto=c.puerta==k;
            Fill(new Rect(x-24,y-74,48,83),acierto?gold:k==3?new Color32(215,48,60,255):jade,5);
            Fill(new Rect(x-24,y-76,48,5),gold,2);
            Dot(new Vector2(x,y-55),14,ink);
            Text(new Rect(x-22,y-69,44,29),Cucunuba.Valor(k).ToString(),18,gold);
            Dot(new Vector2(x,y-12),ancho/2,acierto?uva:ink);
            Fill(new Rect(x-ancho/2,y-12,ancho,22),acierto?uva:ink);
            Fill(new Rect(x-ancho/2+2,y+5,ancho-4,4),acierto?gold:new Color32(103,57,44,255),2);
            Dot(new Vector2(x,y+31),2.7f,paper);
        }
        Fill(new Rect(13,y-82,374,8),paper,4);
        Fill(new Rect(25,b-2,350,4),gold);
        string aviso=c.turno==1?"APUNTA "+Nombres[Rival]:"HALA DESDE LA LÍNEA AMARILLA";
        if(c.rodando)aviso="EN JUEGO";
        if(anotadoPuerta)aviso=c.corta?"FALTÓ FUERZA":c.rebote?"¡AL POSTE!":"¡ENTRÓ!  +"+Cucunuba.Valor(c.puerta);
        var pos=EnPista(c.bola);
        if(halandoPuerta){
            float dy=gestoPuerta.y*(b-y)/Cucunuba.Largo;
            float f=new Vector2(gestoPuerta.x,dy).magnitude/89;
            bool falta=Cucunuba.Alcance(f)*gestoPuerta.normalized.y<Cucunuba.Largo;
            aviso=dy<12?"HALA PARA LANZAR":falta?"FALTA FUERZA":"SUELTA PARA LANZAR";
            if(dy>=12)for(int k=1;k<16;k++){
                var marca=c.bola+gestoPuerta.normalized*(k*13);
                if(Mathf.Abs(marca.x)>165)break;
                Dot(EnPista(marca),2.9f,falta?paper:gold);
            }
            Fill(Centrar(H-49,238,12),uva,6);
            Fill(new Rect(81,H-55,238*Mathf.Clamp01(f),12),falta?paper:gold,6);
        }
        if(c.puerta<0){
            Dot(pos+Vector2.up*3,12,ink);
            Dibujo(Vidrio(c.turno==0?2:3),Cuadro(pos,22));
        }
        if(c.Fin){
            Card(PremioFinca,ink,17);
            float cy=PremioFinca.center.y;
            Title(c.puntos[0]>c.puntos[1]?"¡GANASTE!":c.puntos[0]==c.puntos[1]?"EMPATE":"GANÓ "+Nombres[Rival],cy-38,20,gold);
            Title(premioNorte?"OVEJITA PARA MI PATIO":"RÉCORD  •  "+Local.marcaFinca,cy,15,paper);
            if(Local.victoriasFinca>0)Button(Centrar(cy+39,256,42),"VER OVEJITA EN 3D",jade,15);
            else Title("GANA PARA CONSEGUIR LA OVEJITA",cy+36,12,gold);
            Button(RepetirCiudad,"REVANCHA",jade,15);
            Button(VerCiudades,"A BOGOTÁ",gold,15);
        }else{
            Title(aviso,H-85,15,gold);
            if(!halandoPuerta)Title("CUCUNUBÁ   •   RONDA "+Mathf.Min(5,(c.tiros-(anotadoPuerta?1:0))/2+1)+"/5   •   SUMA MÁS PUNTOS",H-46,12,paper);
        }
    }
}
