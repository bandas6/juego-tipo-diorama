using UnityEngine;

// Regla de la casa de Caldas. Coordenadas en unidades del tablero, Y hacia el jugador.
public sealed class Canicas {
    public const float Radio=11, Circulo=145, Linea=185;
    public readonly Vector2[] p=new Vector2[8];
    readonly Vector2[] v=new Vector2[8];
    public readonly bool[] fuera=new bool[8];
    public readonly int[] puntos=new int[2];
    public readonly int[] autor=new int[8];
    public readonly bool practica;
    public int contactos;
    public int turno,tiros;
    public bool rodando,fin,quedoCorta;
    public float golpe;
    float resto;
    public Canicas(int primero,bool ensayo=false){
        practica=ensayo;
        turno=primero;
        p[0]=Vector2.up*Linea;
        if(ensayo){
            for(int i=2;i<8;i++)fuera[i]=true;
            p[1]=new Vector2(0,-88);
            return;
        }
        for(int i=1;i<=6;i++){
            float a=(i-1)*Mathf.PI/3;
            p[i]=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(i%2==0?86:68);
        }
    }
    public Vector2 Contacto(Vector2 dir)=>Guia(dir,1,out _,out _);
    const float Freno=475;
    static float Velocidad(float fuerza)=>Mathf.Lerp(230,790,Mathf.Clamp01(fuerza));
    public Vector2 Guia(Vector2 dir,float fuerza,out int objetivo,out bool corta){
        objetivo=-1;
        float proy=Vector2.Dot(p[0],dir);
        float discriminante=proy*proy+Circulo*Circulo-p[0].sqrMagnitude;
        float largo=discriminante>=0 && proy<0?-proy+Mathf.Sqrt(discriminante):65;
        for(int i=1;i<8;i++){
            if(fuera[i])continue;
            var d=p[i]-p[0];
            float t=Vector2.Dot(d,dir);
            float h=4*Radio*Radio-(d.sqrMagnitude-t*t);
            if(t<=0 || h<0)continue;
            float distancia=t-Mathf.Sqrt(h);
            if(objetivo<0 || distancia<largo){objetivo=i;largo=distancia;}
        }
        float rapidez=Velocidad(fuerza);
        float recorrido=rapidez*rapidez/(2*Freno)+rapidez*TresBandas.Paso*.5f;
        corta=objetivo>=0 && recorrido<largo;
        if(corta)objetivo=-1;
        largo=Mathf.Min(largo,recorrido);
        return p[0]+dir*largo;
    }
    public void Lanzar(Vector2 dir,float fuerza){
        if(rodando || fin || dir.y>=0 || fuerza<.15f)return;
        if(practica)Guia(dir.normalized,fuerza,out _,out quedoCorta);
        v[0]=dir.normalized*Velocidad(fuerza);
        contactos=0;
        rodando=true;
        resto=0;
    }
    // Vera busca un segundo contacto siguiendo la normal del primer impacto.
    // Su margen de error se aplica al preparar el gesto, nunca durante el vuelo.
    public Vector2 PlanVera(System.Random azar){
        Vector2 origen=p[0],direccion=Vector2.down;
        float mejor=float.MinValue;
        for(int lado=-1;lado<=1;lado++){
            p[0]=new Vector2(116*lado,Linea);
            for(int i=1;i<8;i++){
                if(fuera[i])continue;
                Vector2 dir=(p[i]-p[0]).normalized;
                var choque=Guia(dir,.9f,out int primero,out _);
                if(primero!=i)continue;
                var salida=(p[i]-choque).normalized;
                float valor=Vector2.Dot(p[i],salida)*.42f+(float)azar.NextDouble()*88;
                for(int j=1;j<8;j++){
                    if(i==j || fuera[j])continue;
                    var d=p[j]-p[i];
                    float t=Vector2.Dot(d,salida);
                    if(t>0 && d.sqrMagnitude-t*t<3*Radio*Radio){valor+=72;break;}
                }
                if(valor>mejor){origen=p[0];direccion=p[i]-origen;mejor=valor;}
            }
        }
        p[0]=origen;
        return direccion+Vector2.right*((float)azar.NextDouble()-.5f)*46;
    }
    public void ApuntarCPU(System.Random azar){
        if(!rodando && !fin)Lanzar(PlanVera(azar),.68f+.26f*(float)azar.NextDouble());
    }
    public void Avanzar(float dt){
        golpe=0;
        resto+=dt;
        const float paso=TresBandas.Paso;
        while(rodando && resto>=paso){
            resto-=paso;
            for(int i=0;i<8;i++)if(!fuera[i])p[i]+=v[i]*paso;
            for(int i=0;i<8;i++)if(!fuera[i]){
                for(int j=i+1;j<8;j++)if(!fuera[j]){
                    float choque=TresBandas.Chocar(p,v,i,j,out _,Radio,.916f);
                    if(choque>10)contactos++;
                    golpe=Mathf.Max(golpe,choque);
                }
            }
            rodando=false;
            for(int i=0;i<8;i++){
                if(fuera[i])continue;
                if(p[i].magnitude>Circulo+Radio && (i>0 || Vector2.Dot(p[i],v[i])>=0)){
                    if(i>0){fuera[i]=true;autor[i]=turno+1;puntos[turno]++;}
                    v[i]=Vector2.zero;
                }
                v[i]=Vector2.MoveTowards(v[i],Vector2.zero,Freno*paso);
                rodando|=v[i].sqrMagnitude>.01f;
            }
            if(rodando)continue;
            tiros++;
            fin=practica || tiros==12 || puntos[turno]>=4;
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
    float esperaCanica,avisoBola;
    int enTiro;
    string mensajeBola;
    Vector2 planVera;
    bool veraLista;
    Rect EnsayoBolas=>new Rect(244,H-163,139,44);
    readonly System.Random azarCanicas=new System.Random();
    float EscalaCanicas=>Mathf.Min(1,(H-320)/330);
    Vector2 CentroCanicas=>new Vector2(200,H-133-Canicas.Linea*EscalaCanicas);
    Vector2 EnTiza(Vector2 p)=>CentroCanicas+p*EscalaCanicas;
    void IniciarCanicas(bool revancha,bool ensayo=false){
        abreCanicas=revancha?1-abreCanicas:0;
        canicas=new Canicas(abreCanicas,ensayo);
        premioNorte=veraLista=false;
        avisoBola=enTiro=0;
        apuntandoCanica=false;
        esperaCanica=1.2f;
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
            if(down && !c.practica && Local.victoriasVera>0 && RegaloVera.Contains(p)){VerNorte(1);return;}
            if(down && RepetirCiudad.Contains(p))IniciarCanicas(!c.practica,c.practica);
            else if(down && VerCiudades.Contains(p)){
                if(c.practica)IniciarCanicas(false);
                else MoverRuta(Pasaporte.Posicion(0));
            }
            return;
        }
        avisoBola-=Time.deltaTime;
        if(c.rodando){
            int previo=c.puntos[c.turno];
            int lado=c.turno;
            c.Avanzar(Time.deltaTime);
            if(c.golpe>60)sonido.ToqueBillar(c.golpe/240,true,0);
            int salidas=c.puntos[lado]-previo;
            if(salidas>0){
                enTiro+=salidas;
                mensajeBola=enTiro>1?"¡"+enTiro+" DE UN TIRO!":c.contactos>1?"¡CARAMBOLA!  +1":"+1  •  "+(lado==0?"PARA TI":"PARA VERA");
                avisoBola=1.1f;
                sonido.Mano();
                court.grada.ReaccionSapo(lado,30,true,false,false);
            }
            if(!c.rodando){
                if(enTiro==0){
                    mensajeBola=c.contactos>0?"QUEDÓ ADENTRO":"SIN CONTACTO";
                    avisoBola=.85f;
                    court.grada.ReaccionSapo(lado,0,false,false,true);
                }
                esperaCanica=1.46f;
                veraLista=false;
                enTiro=0;
            }
            if(c.fin && !c.practica){
                premioNorte=Local.RegistrarNorte(true,c.puntos[0],c.puntos[1]);
                court.grada.Final(c.puntos[0]-c.puntos[1]);
                GuardarLocal();
            }
            return;
        }
        if(c.turno==1){
            esperaCanica-=Time.deltaTime;
            if(!veraLista && esperaCanica<=.86f){
                veraLista=true;
                planVera=c.PlanVera(azarCanicas);
            }
            if(esperaCanica<=0)c.Lanzar(planVera,.68f+.26f*(float)azarCanicas.NextDouble());
            return;
        }
        if(Input.touchCount>1 || Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled){
            apuntandoCanica=false;return;
        }
        if(down && Mathf.Abs(p.y-EnTiza(c.p[0]).y)<44){
            c.p[0]=new Vector2(Mathf.Clamp((p.x-200)/EscalaCanicas,-144,144),Canicas.Linea);
            inicioCanica=p;apuntandoCanica=true;avisoBola=0;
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
    readonly Texture2D[] cristal=new Texture2D[8];
    // Vidrio con cinta interior y dos reflejos, calculado una vez por color.
    Texture2D Vidrio(int i){
        if(cristal[i])return cristal[i];
        var t=new Texture2D(64,64,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
        var pix=new Color32[4096];
        Color tono=vidrios[i];
        for(int j=0;j<4096;j++){
            float x=(j%64-31.5f)/32,y=(j/64-31.5f)/32;
            float r2=x*x+y*y;
            if(r2>1)continue;
            float z=Mathf.Sqrt(1-r2);
            float cinta=Mathf.Abs(y-.34f*Mathf.Sin(4*x+i*.87f));
            Color b=Color.Lerp(ink,tono,.21f+.50f*z+.21f*y);
            b=Color.Lerp(b,tono,Mathf.Clamp01((.36f-cinta)*7)*z);
            float luz=Mathf.Clamp01(1-6*Mathf.Abs(z-.51f))*Mathf.Clamp01(x-y);
            b=Color.Lerp(b,Color.white,luz*.74f+Mathf.Clamp01(1-z*3)*.66f);
            if((x+.36f)*(x+.36f)+(y-.45f)*(y-.45f)<.041f || x*x+(y-.65f)*(y-.65f)<.008f)b=Color.white;
            b.a=Mathf.Clamp01((1-r2)*24);
            pix[j]=b;
        }
        t.SetPixels32(pix);t.Apply(true,true);
        return cristal[i]=t;
    }
    void PintarCanicas(){
        var c=canicas;
        var centro=CentroCanicas;
        float e=EscalaCanicas,r=Canicas.Circulo*e,a=Canicas.Radio*e;
        float y=centro.y-r-24;
        Fill(new Rect(0,y,400,H-y+12),new Color32(96,53,66,255));
        for(int i=0;i<10;i++){
            Fill(new Rect(i*40+1,y+3,38,13),i%2==0?new Color32(212,96,66,255):new Color32(238,151,93,255),2);
            Dot(new Vector2(i*40+20,y+9),3,paper);
        }
        Fill(new Rect(9,y+19,382,H-y),new Color32(39,54,74,255),14);
        Dot(centro,r+4,paper);
        Dot(centro,r,new Color32(31,107,110,255));
        Dot(centro,r-6,new Color32(37,84,94,255));
        for(int j=0;j<24;j++){
            float ang=j*Mathf.PI/12;
            Dot(centro+new Vector2(Mathf.Cos(ang),Mathf.Sin(ang))*(r-3),j%3==0?2:1,paper);
        }
        var linea=EnTiza(Vector2.up*Canicas.Linea);
        Segmento(linea-Vector2.right*160,linea+Vector2.right*160,4,gold);
        for(int k=-4;k<=4;k++)Dot(linea+Vector2.right*(k*36*e),k==0?6:3.5f,paper);
        string estado=c.turno==1?"VERA ESTUDIA EL TIRO":"TOCA LA LÍNEA Y HALA HACIA ABAJO";
        if(c.rodando)estado=c.turno==1?"TIRA VERA":"EN JUEGO";
        if(avisoBola>0)estado=mensajeBola;
        if(apuntandoCanica){
            float fuerza=Mathf.Clamp01(tension.magnitude/90);
            estado="HALA HACIA ABAJO";
            if(tension.y<=-12 && fuerza>=.15f){
                var dir=tension.normalized;
                var fin=c.Guia(dir,fuerza,out int id,out bool corta);
                var desde=EnTiza(c.p[0]);
                var hasta=EnTiza(fin);
                Color luz=id<0?new Color32(255,137,96,255):gold;
                for(float t=16;t<Vector2.Distance(desde,hasta)-a;t+=11)Dot(desde+dir*t,2.2f,luz);
                Dot(hasta,a,luz);
                Dot(hasta,a-2,new Color32(45,76,87,255));
                if(id>0){
                    var salida=(c.p[id]-fin).normalized;
                    var blanco=EnTiza(c.p[id]);
                    var punta=blanco+salida*39;
                    var lateral=new Vector2(-salida.y,salida.x)*5;
                    Segmento(blanco,punta,3,paper);
                    Segmento(punta,punta-salida*8+lateral,3,paper);
                    Segmento(punta,punta-salida*8-lateral,3,paper);
                    Dot(blanco,a+3,gold);
                }
                estado=corta?"FALTA FUERZA":id<0?"SIN CONTACTO":"SUELTA PARA TIRAR";
            }
            Fill(new Rect(29,centro.y-63,14,126),ink,7);
            if(fuerza>0)Fill(new Rect(32,centro.y+60-fuerza*120,8,120*fuerza),gold,4);
            Title("VUELVE A LA LÍNEA PARA CANCELAR",H-49,12,paper);
        }
        for(int i=0;i<8;i++){
            if(c.fuera[i] || i==0 && (c.fin || !c.rodando && c.turno==1 && !veraLista))continue;
            var pos=EnTiza(c.p[i]);
            Dot(pos+new Vector2(1,3),a+1,ink);
            Dibujo(Vidrio(i),Cuadro(pos,a*2));
        }
        Button(RegresarCali,HayTirosRurales?"PAUSA":"PATIO",ink,13);
        Card(new Rect(83,17,304,48),ink,15);
        Dibujo(medallas[jugador],Cuadro(new Vector2(108,41),43));
        Dibujo(medallas[Grada.Vera],Cuadro(new Vector2(360,41),43));
        Text(new Rect(135,16,198,27),c.practica?"PRÁCTICA":"TÚ  "+c.puntos[0]+"    •    "+c.puntos[1]+"  VERA",17,gold);
        Text(new Rect(135,41,198,20),c.practica?"SACA LA ROJA":"CANICAS   •   TIRO "+Mathf.Min(6,1+(c.fin?c.tiros-1:c.tiros)/2)+"/6",11,paper);
        int tuyas=0,suyas=0;
        for(int i=1;i<8;i++)if(c.autor[i]>0){
            int lado=c.autor[i]-1;
            Dibujo(Vidrio(i),Cuadro(new Vector2(lado==0?19:381,y+42+(lado==0?tuyas++:suyas++)*20),16));
        }
        if(c.fin){
            Card(RegaloVera,ink,19);
            Title(c.practica?(c.puntos[0]>0?"¡AFINASTE!":"PRUEBA OTRA VEZ"):c.puntos[0]>c.puntos[1]?"¡GANASTE!":c.puntos[0]==c.puntos[1]?"EMPATE":"GANÓ VERA",centro.y-39,22,gold);
            string consejo=c.puntos[0]>0?"YA PUEDES RETAR A VERA":
                c.quedoCorta || c.contactos>0?"HALA UN POCO MÁS":"APUNTA AL CENTRO DE LA ROJA";
            Title(c.practica?consejo:premioNorte?"MATERA PARA MI PATIO":"CALDAS   •   RÉCORD "+Local.marcaVera,centro.y,15,paper);
            if(!c.practica && Local.victoriasVera>0)Button(Centrar(centro.y+39,245,39),"VER MATERA EN 3D",jade,15);
            else Title(c.practica?"PRÁCTICA SIN PUNTUACIÓN":"VENCE A VERA PARA GANAR SU MATERA",centro.y+38,12,gold);
            Button(RepetirCiudad,c.practica?"OTRO TIRO":"REVANCHA",jade,15);
            Button(VerCiudades,c.practica?"JUGAR DUELO":"A MEDELLÍN",gold,15);
        }else{
            Title(estado,H-94,15,gold);
            if(!apuntandoCanica)Title(c.practica?"SACA LA ROJA DEL CÍRCULO DE UN SOLO TIRO":"SACA 4 O LIDERA TRAS 6 TIROS POR PERSONA",H-48,12,paper);
        }
    }
}
