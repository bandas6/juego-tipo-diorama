using UnityEngine;

public sealed partial class Tejo {
    const int TandasBillar=5;
    enum FaseBillar { Apuntar, Impulsar, Rodar, Resultado, Final }
    FaseBillar faseBillar;
    TresBandas carambola;
    readonly TresBandas calculoBillar=new TresBandas();
    MuebleBillar salon;
    int ensayoCPU,ajusteBillar;
    float fuerzaBillar,esperaBillar,bancoBillar,puntajeCPU;
    Vector2 dirBillar;
    bool indicando,leccionBillar;
    Rect EntrenarBillar=>lugar==EstacionesPatio.Lugar.Billar?new Rect(254,H*.697f-24,126,48):Centrar(Mathf.Max(170,H*.257f),208,46);
    Vector2 RumboLeccion=>GirarBillar(Vector2.up,1);
    Vector2 BlancoLeccion{
        get{
            var p=carambola.p[0]+RumboLeccion*1.86f;
            if(!VistaTaco)return PosBillar(p);
            var v=court.cam.WorldToViewportPoint(salon.Mundo(p));
            var marca=DesdeViewport(v);
            return new Vector2(v.z<=0?AnchoVista*.5f:Mathf.Clamp(marca.x,76,AnchoVista-76),
                v.z<=0?107:Mathf.Clamp(marca.y,BillarAncho?74:105,H-(BillarAncho?80:164)));
        }
    }
    float LongitudBillar=>BillarAncho?Mathf.Min(AnchoVista-130,514):Mathf.Min(H-225,590);
    float CentroBillar=>BillarAncho?200:(H-65)/2;
    float EscalaBillar=>LongitudBillar/MuebleBillar.Largo;
    float CentroXBillar{
        get{
            if(BillarAncho)return AnchoVista*.5f;
            if(!Humano || colocandoBlanca)return 200;
            float lateral=barraDerecha?-28:28;
            if(faseBillar==FaseBillar.Apuntar || (CamaraEstable && desdeArriba))return 200+lateral;
            return faseBillar==FaseBillar.Impulsar?200+lateral*Mathf.SmoothStep(0,1,esperaBillar/.17f):200;
        }
    }
    Rect RuedaBillar=>BillarAncho?CentroAncho(372,122,44):new Rect(144,H-85,112,54);
    Rect AjustarBillar(int lado)=>BillarAncho?new Rect(AnchoVista*.5f+lado*91-23,350,46,44):new Rect(lado<0?92:264,H-85,44,54);
    Rect ZonaBillar=>BillarAncho?new Rect(0,53,AnchoVista,293):new Rect(0,74,400,H-173);
    Vector2 PosBillar(Vector2 p)=>new Vector2(CentroXBillar,CentroBillar)+EscalaBillar*(BillarAncho?new Vector2(p.y,p.x):new Vector2(p.x,-p.y));
    Vector2 DesdePano(Vector2 p){
        var delta=(p-new Vector2(CentroXBillar,CentroBillar))/EscalaBillar;
        return BillarAncho?new Vector2(delta.y,delta.x):new Vector2(delta.x,-delta.y);
    }
    static Vector2 GirarBillar(Vector2 v,float grados){
        float a=grados*Mathf.Deg2Rad,s=Mathf.Sin(a),c=Mathf.Cos(a);
        return new Vector2(v.x*c+v.y*s,v.y*c-v.x*s);
    }
    void SalonVisible(bool ver){
        if(!ver){salon?.Ocultar();return;}
        if(salon==null)salon=new MuebleBillar(piezas.solar.transform);
        salon.Vestir(barrioBillar);
        piezas.domino.SetActive(false);
        salon.Mostrar(court.cam);
    }
    void JugarBillar(bool practicar=false){
        SilencioMesa();
        leccionBillar=practicar;
        if(practicar)mismoCelular=false;
        PrepararMarcador();
        modalidadActiva=practicar || retoIndividual?VarianteBillar.Bandas:variante;
        pool=EsPool(modalidadActiva)?new PoolBarrio(modalidadActiva==VarianteBillar.Nueve):null;
        carambola=retoIndividual?TresBandas.Postal(semillaReto):new TresBandas(modalidadActiva==VarianteBillar.Libre);
        carambola.Trazo=trazo;
        turn=0;round=1;points[0]=points[1]=0;
        piezas.Ampliar(0,0);
        mode=Mode.Billar;
        sonido.Reiniciar(false);
        Application.targetFrameRate=30;
        LeerControlesBillar();
        AbrirSalon(barrioBillar);
        TurnoBillar();
    }
    void AbrirSalon(int barrio){
        salon.PrepararSala(barrio);
        court.grada.EnCancha(jugador,Rival,liga.Nivel,0,barrio==1,barrio==2);
        court.grada.EnBillar(salon.Centro);
    }
    void TurnoBillar(){
        mirandoBillar=false;
        aperturaBillar=0;
        faseBillar=FaseBillar.Apuntar;
        CancelarTaco();
        efectoTaco=Vector2.zero;
        esperaBillar=bancoBillar=0;
        ajusteBillar=ensayoCPU=0;
        puntajeCPU=-1;
        fuerzaBillar=.84f;
        entregar=Dos;
        colocandoBlanca=pool!=null && pool.Falta && Humano;
        dirBillar=pool!=null?pool.Apuntar(turn,!Humano,out fuerzaBillar):
            GirarBillar((carambola.p[2]-Tiradora).normalized,1.4f);
        ColocarBillar(RetiroTaco);
        ActualizarVistaBillar();
    }
    void DarTaco(){
        if(!desdeArriba)ActualizarVistaBillar();
        origenCamaraBillar=Tiradora;
        aperturaBillar=0;
        faseBillar=FaseBillar.Impulsar;
        potenciaBillar=false;
        CancelarTaco();
        esperaBillar=.17f;
    }
    void PensarBillar(){
        // Dos soluciones por fotograma. Se dispone del mismo paño, sin cambiar
        // el movimiento final según el marcador.
        int nivel=TalentoMesa.Nivel(Rival);
        if(pool!=null){
            if(esperaBillar<.85f+.28f*Rivales.Ritmo[Rival])return;
            float error=TalentoMesa.Margen(nivel);
            dirBillar=GirarBillar(dirBillar,Random.Range(-error,error));
            DarTaco();
            return;
        }
        int limite=TalentoMesa.Candidatas(nivel);
        for(int prueba=0;prueba<2 && ensayoCPU<limite;prueba++){
            int corte=TalentoMesa.Corte(ensayoCPU++,TalentoMesa.Tipo(Rival));
            float v=calculoBillar.Ensayar(carambola,turn,corte,out var dir,out var fuerza);
            if(v<=puntajeCPU)continue;
            puntajeCPU=v;dirBillar=dir;fuerzaBillar=fuerza;
        }
        salon.Colocar(carambola,turn,dirBillar,RetiroTaco);
        if(!desdeArriba)ActualizarVistaBillar();
        if(ensayoCPU>=limite && esperaBillar>=.74f+.28f*Rivales.Ritmo[Rival]){
            float margen=TalentoMesa.Margen(nivel);
            dirBillar=GirarBillar(dirBillar,Random.Range(-margen,margen));
            DarTaco();
        }
    }
    void ResolverBillar(float dt){
        if(faseBillar==FaseBillar.Impulsar){
            esperaBillar=Mathf.Max(0,esperaBillar-dt);
            if(desdeArriba && Humano && !CamaraEstable)ActualizarVistaBillar();
            ColocarBillar(RetiroTaco*(1-Mathf.Pow(1-esperaBillar/.17f,2)));
            if(esperaBillar>0)return;
            if(!(pool?.Tirar(turn,dirBillar,fuerzaBillar,efectoTaco) ?? carambola.Tirar(turn,dirBillar,fuerzaBillar,efectoTaco))){TurnoBillar();return;}
            faseBillar=FaseBillar.Rodar;
            if(CamaraEstable)aperturaBillar=1;
            ActualizarVistaBillar();
            sonido.ToqueBillar(fuerzaBillar*4,false,Tiradora.x);
            ColocarBillar(-1);
            return;
        }
        if(faseBillar==FaseBillar.Rodar){
            if(!desdeArriba && aperturaBillar<1){
                aperturaBillar=Mathf.Min(1,aperturaBillar+dt/.52f);
                ActualizarVistaBillar();
            }
            bancoBillar+=dt*1.55f;
            float mayor=0,caida=0;bool bola=false;
            bool Rodando()=>pool?.Rodando ?? carambola.Rodando;
            while(bancoBillar>=TresBandas.Paso && Rodando()){
                bancoBillar-=TresBandas.Paso;
                if(pool!=null){
                    pool.Actualizar();
                    if(pool.SonidoTronera!=0)caida=pool.SonidoTronera;
                }else carambola.Actualizar();
                float f=pool?.Impulso ?? carambola.Impulso;
                if(f>mayor){mayor=f;bola=pool?.Choque ?? carambola.Choque;}
            }
            if(caida!=0)sonido.FondoTronera(caida);
            if(mayor>.2f)sonido.ToqueBillar(mayor,bola,Tiradora.x);
            ColocarBillar(-1);
            if(!Rodando()){
                if(pool!=null){FinGolpePool();return;}
                balance[turn].CerrarTiro(carambola);
                if(carambola.Punto){points[turn]++;sonido.CelebrarDomino(turn==0?jugador:Rival);}
                ReaccionBolas();
                faseBillar=FaseBillar.Resultado;
                aperturaBillar=1;
                ActualizarVistaBillar();
                esperaBillar=1.52f;
            }
            return;
        }
        if(faseBillar!=FaseBillar.Resultado || mirandoBillar || EsperarBillar)return;
        esperaBillar-=dt;
        if(esperaBillar<=0)CerrarTiroBillar();
    }
    void CerrarTiroBillar(){
        if(pool!=null){SiguientePool();return;}
        if(retoIndividual){
            if(round==TandasBillar){faseBillar=FaseBillar.Final;FinRetoIndividual();}
            else{round++;TurnoBillar();}
            return;
        }
        if(leccionBillar || (turn==1 && round==TandasBillar)){
            faseBillar=FaseBillar.Final;
            if(leccionBillar && points[0]>0)ResolverClase(3);
            if(Dos)serieLocal.Anotar(points[0],points[1]);
            else if(!leccionBillar)Pagar(3,points[0].CompareTo(points[1]),false);
            sonido.musica.Final(points[0],points[1]);
            return;
        }
        if(turn==1)round++;
        turn=1-turn;
        TurnoBillar();
    }
    void AccionBillar(Vector2 p,bool down,bool held,bool up){
        bool fin=faseBillar==FaseBillar.Final;
        if(retoIndividual && fin){AccionFinReto(p,down);return;}
        if(leccionBillar && (Input.GetKeyDown(KeyCode.Escape) || down && SalirEnsayo.Contains(p))){
            FinEnsayo();return;
        }
        if(eligiendoEfecto && Input.GetKeyDown(KeyCode.Escape)){CerrarEfecto();return;}
        if(Input.GetKeyDown(KeyCode.Escape) || down && PausaMesa.Contains(p)){
            if(fin){Patio();return;}
            CancelarTaco();
            paused=true;sonido.Pausar(true);
            return;
        }
        if(EsperarBillar && down && (pool!=null?SeguirPool:SeguirBillar).Contains(p)){
            CerrarTiroBillar();
            return;
        }
        if(pool==null && faseBillar==FaseBillar.Resultado && down && BotonRecorrido.Contains(p)){
            mirandoBillar=!mirandoBillar;
            ActualizarVistaBillar();
            if(!mirandoBillar && !PausaDeTiro)esperaBillar=0;
            return;
        }
        if(fin){
            if(down && (leccionBillar?RepetirPracticaMesa:PlayButton).Contains(p))JugarBillar(leccionBillar);
            else if(down && (leccionBillar?RegresarPracticaMesa:BackButton).Contains(p)){if(leccionBillar)FinEnsayo();else Patio();}
            return;
        }
        float dt=Mathf.Min(Time.deltaTime,.075f);
        if(faseBillar!=FaseBillar.Apuntar){ResolverBillar(dt);return;}
        if(!Humano){esperaBillar+=dt;PensarBillar();return;}
        if(VistaTaco && !CamaraEstable){court.grada.Espera(dt,false);court.grada.Actualizar(dt,potenciaBillar?.66f:0,0);}
        if(Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
            CancelarTaco();return;
        }
        if(colocandoBlanca){MoverBlanca(p,down,held);return;}
        if(eligiendoEfecto){TocarEfecto(p,down,held,up);return;}
        if(!leccionBillar && down && BotonEfecto.Contains(p)){
            CancelarTaco();
            eligiendoEfecto=true;
            borradorEfecto=efectoTaco;
            return;
        }
        ControlarTaco(p,down,held,up,dt);
    }
    void MarcadorBillar(){
        if(pool!=null){MarcadorPool();return;}
        Card(new Rect(72,13,314,55),ink,15);
        for(int i=0;i<2;i++){
            float x=104+i*173;
            RetratoMesa(i==0?jugador:Rival,Cuadro(new Vector2(x-6,40),40),faseBillar==FaseBillar.Final && points[i]>points[1-i]);
            Dot(new Vector2(x+22,40),8,i==0?paper:gold);
            Text(new Rect(x+32,14,57,52),(Dos?"J"+(i+1):i==0?"TÚ":"CPU")+"  "+points[i],Dos?16:14,i==turn?gold:paper);
        }
        Text(new Rect(193,17,61,45),leccionBillar?"ENSAYO":round+" / "+TandasBillar,13,paper);
        if(faseBillar!=FaseBillar.Final)Fill(new Rect(88+turn*173,64,96,3),gold,2);
    }
    void PintarBillar(){
        bool fin=faseBillar==FaseBillar.Final;
        bool listo=faseBillar==FaseBillar.Apuntar;
        if(leccionBillar && listo){
            var blanco=BlancoLeccion;
            Dot(blanco,18,ink);
            Dot(blanco,15,(dirBillar-RumboLeccion).sqrMagnitude<1e-8f?new Color32(123,255,193,255):gold);
            Dot(blanco,10,salon.FondoPaño);
        }
        if(retoIndividual){
            if(fin){ResultadoReto();return;}
            Card(PausaMesa,ink);
            for(int i=0;i<2;i++)Fill(new Rect(30+i*12,30,6,22),paper,1);
            var banda=new Rect(74,15,312,50);
            Card(banda,ink,15);
            Text(banda,"TIRO "+round+"/5  •  TÚ "+points[0]+(aceptado?"  •  META "+visita.marca:"  •  RETO"),16,gold);
        }
        else if(leccionBillar)TituloEnsayo("BILLAR",fin?"RECORRIDO • SIN PREMIOS":"3 BANDAS ANTES DE LA SEGUNDA BOLA");
        else{
            Card(PausaMesa,ink);
            if(fin){Fill(PausaMesa,paper,9);Dibujo(Arte("volver"),Cuadro(PausaMesa.center,28));}
            else for(int i=0;i<2;i++)Fill(new Rect(30+i*12,30,6,22),paper,1);
            MarcadorBillar();
        }
        if(fin){
            if(Dos){ResultadoDos();return;}
            if(leccionBillar){
                // Al terminar la práctica, conservar los contactos aunque haya
                // pasado el aviso breve. No volver a simular al ver el mapa.
                DibujarRecorrido();
                Fill(new Rect(0,H-144,400,145),ink,17);
                Title(MotivoBillar(),H-126,18,gold);
                Title(carambola.Bandas+" BANDAS   •   "+carambola.Tocadas+" DE 2 BOLAS",H-102,14,paper);
                string pista=carambola.Punto?"TRES O MÁS BANDAS ANTES DE LA SEGUNDA":
                    (dirBillar-RumboLeccion).sqrMagnitude>1e-8f?"PRUEBA TOCAR EL ARO DORADO":"PRUEBA CON EL 91 % DE FUERZA";
                Title(pista,H-81,12,paper);
                Button(RepetirPracticaMesa,"REPETIR TIRO",gold,16);
                Button(RegresarPracticaMesa,RegresoEnsayo,uva,14);
                return;
            }
            ResultadoLibre();
            return;
        }
        if(pool!=null){PintarPool(listo);return;}
        if(listo && Humano){
            Fill(new Rect(0,H-97,400,100),ink,17);
            GuiaBillar();
            PanelTaco();
        }else{
            Fill(new Rect(0,H-144,400,145),ink,17);
            bool finTiro=faseBillar==FaseBillar.Resultado;
            if(finTiro){
                if(mirandoBillar)DibujarRecorrido();
                Title(MotivoBillar(),H-118,18,gold);
                Title(carambola.Bandas+" BANDAS   •   "+carambola.Tocadas+" DE 2 BOLAS",H-88,15,paper);
                Button(BotonRecorrido,mirandoBillar?(PausaDeTiro?"VOLVER":"SEGUIR"):"VER RECORRIDO",mirandoBillar?gold:uva,16);
                if(EsperarBillar)Button(SeguirBillar,"SEGUIR",gold,16);
                return;
            }
            string texto=listo?Nombres[Rival]+" APUNTA":(Dos?"J"+(turn+1):turn==0?"TÚ":"CPU")+(turn==0?" • BLANCA":" • AMARILLA");
            Title(texto,H-103,20,gold);
            bool contar=faseBillar==FaseBillar.Rodar;
            LucesTaco(contar);
            Title(listo?TalentoMesa.Pista(Rival,3)+" • "+TalentoMesa.Nombre(TalentoMesa.Nivel(Rival)):carambola.Libre?"TOCA LAS OTRAS DOS BOLAS":"TOCA LA SEGUNDA TRAS TRES BANDAS",H-27,13,paper);
        }
    }
}
