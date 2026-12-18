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
    bool indicando,potenciaBillar,leccionBillar;
    Rect EntrenarBillar=>Centrar(H*.257f,208,46);
    Vector2 RumboLeccion=>GirarBillar(Vector2.up,1);
    Vector2 BlancoLeccion=>PosBillar(carambola.p[0]+RumboLeccion*1.86f);
    float LongitudBillar=>Mathf.Min(H-225,635);
    float CentroBillar=>(H-65)/2;
    float EscalaBillar=>LongitudBillar/MuebleBillar.Largo;
    Rect BotonBillar=>new Rect(232,H-79,156,56);
    Rect RuedaBillar=>new Rect(64,H-79,108,56);
    Rect BarraBillar=>Centrar(H-114,361,47);
    Rect AjustarBillar(int lado)=>new Rect(lado<0?12:180,H-79,44,56);
    Rect ZonaBillar=>new Rect(0,74,400,H-214);
    Vector2 PosBillar(Vector2 p)=>new Vector2(200+p.x*EscalaBillar,CentroBillar-p.y*EscalaBillar);
    static Vector2 GirarBillar(Vector2 v,float grados){
        float a=grados*Mathf.Deg2Rad,s=Mathf.Sin(a),c=Mathf.Cos(a);
        return new Vector2(v.x*c+v.y*s,v.y*c-v.x*s);
    }
    void SalonVisible(bool ver){
        if(!ver){salon?.Ocultar();return;}
        if(salon==null)salon=new MuebleBillar(piezas.solar.transform);
        piezas.domino.SetActive(false);
        salon.Mostrar(court.cam);
    }
    void JugarBillar(bool practicar=false){
        SilencioMesa();
        leccionBillar=practicar;
        if(practicar)mismoCelular=false;
        PrepararMarcador();
        carambola=retoIndividual?TresBandas.Postal(semillaReto):new TresBandas();
        carambola.Trazo=trazo;
        turn=0;round=1;points[0]=points[1]=0;
        piezas.Ampliar(0,0);
        mode=Mode.Billar;
        sonido.Reiniciar(false);
        Application.targetFrameRate=30;
        salon.Encuadrar(court.cam,H,LongitudBillar,CentroBillar);
        TurnoBillar();
    }
    void TurnoBillar(){
        mirandoBillar=false;
        faseBillar=FaseBillar.Apuntar;
        CancelarTaco();
        esperaBillar=bancoBillar=0;
        ajusteBillar=ensayoCPU=0;
        puntajeCPU=-1;
        fuerzaBillar=.84f;
        entregar=Dos;
        dirBillar=GirarBillar((carambola.p[2]-carambola.p[turn]).normalized,1.4f);
        salon.Colocar(carambola,turn,dirBillar,RetiroTaco);
    }
    void DarTaco(){
        faseBillar=FaseBillar.Impulsar;
        pulsandoTaco=false;
        CancelarTaco();
        esperaBillar=.17f;
    }
    void PensarBillar(){
        // Dos soluciones por fotograma. Se dispone del mismo paño, sin cambiar
        // el movimiento final según el marcador.
        int nivel=TalentoMesa.Nivel(Rival);
        int limite=TalentoMesa.Candidatas(nivel);
        for(int prueba=0;prueba<2 && ensayoCPU<limite;prueba++){
            int corte=TalentoMesa.Corte(ensayoCPU++,TalentoMesa.Tipo(Rival));
            float v=calculoBillar.Ensayar(carambola,turn,corte,out var dir,out var fuerza);
            if(v<=puntajeCPU)continue;
            puntajeCPU=v;dirBillar=dir;fuerzaBillar=fuerza;
        }
        salon.Colocar(carambola,turn,dirBillar,RetiroTaco);
        if(ensayoCPU>=limite && esperaBillar>=.74f+.28f*Rivales.Ritmo[Rival]){
            float margen=TalentoMesa.Margen(nivel);
            dirBillar=GirarBillar(dirBillar,Random.Range(-margen,margen));
            DarTaco();
        }
    }
    void ResolverBillar(float dt){
        if(faseBillar==FaseBillar.Impulsar){
            esperaBillar=Mathf.Max(0,esperaBillar-dt);
            salon.Colocar(carambola,turn,dirBillar,RetiroTaco*(1-Mathf.Pow(1-esperaBillar/.17f,2)));
            if(esperaBillar>0)return;
            if(!carambola.Tirar(turn,dirBillar,fuerzaBillar)){TurnoBillar();return;}
            faseBillar=FaseBillar.Rodar;
            sonido.ToqueBillar(fuerzaBillar*4,false,carambola.p[turn].x);
            salon.Colocar(carambola,turn,dirBillar,-1);
            return;
        }
        if(faseBillar==FaseBillar.Rodar){
            bancoBillar+=dt*1.55f;
            float mayor=0;bool bola=false;
            while(bancoBillar>=TresBandas.Paso && carambola.Rodando){
                bancoBillar-=TresBandas.Paso;
                carambola.Actualizar();
                if(carambola.Impulso>mayor){mayor=carambola.Impulso;bola=carambola.Choque;}
            }
            if(mayor>.2f)sonido.ToqueBillar(mayor,bola,carambola.p[turn].x);
            salon.Colocar(carambola,turn,dirBillar,-1);
            if(!carambola.Rodando){
                balance[turn].CerrarTiro(carambola);
                if(carambola.Punto){points[turn]++;sonido.CelebrarDomino(turn==0?jugador:Rival);}
                ReaccionBolas();
                faseBillar=FaseBillar.Resultado;
                esperaBillar=1.52f;
            }
            return;
        }
        if(faseBillar!=FaseBillar.Resultado || mirandoBillar || EsperarBillar)return;
        esperaBillar-=dt;
        if(esperaBillar<=0)CerrarTiroBillar();
    }
    void CerrarTiroBillar(){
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
        if(Input.GetKeyDown(KeyCode.Escape) || down && PausaMesa.Contains(p)){
            if(fin){Patio();return;}
            CancelarTaco();
            paused=true;sonido.Pausar(true);
            return;
        }
        if(EsperarBillar && down && SeguirBillar.Contains(p)){
            CerrarTiroBillar();
            return;
        }
        if(faseBillar==FaseBillar.Resultado && down && BotonRecorrido.Contains(p)){
            mirandoBillar=!mirandoBillar;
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
        if(Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
            CancelarTaco();return;
        }
        if(down){
            CancelarTaco();
            pulsandoTaco=BotonBillar.Contains(p);
            afinandoTaco=RuedaBillar.Contains(p);
            origenTaco=p.x;
            fuerzaPrevia=fuerzaBillar;
            rumboPrevio=dirBillar;
            indicando=ZonaBillar.Contains(p);
            potenciaBillar=BarraBillar.Contains(p);
            ajusteBillar=AjustarBillar(-1).Contains(p)?-1:AjustarBillar(1).Contains(p)?1:0;
            esperaBillar=.34f;
        }
        if(pulsandoTaco){
            float recorrido=origenTaco-p.x;
            if(recorrido>12)jalandoTaco=true;
            if(p.y<H-144 || (!up && !held && !down)){
                CancelarTaco();
            }else{
                cancelarAlSoltar=jalandoTaco?recorrido<24:!BotonBillar.Contains(p);
                if(jalandoTaco)fuerzaBillar=cancelarAlSoltar?fuerzaPrevia:PotenciaTaco(recorrido/180);
                if(up){
                    if(cancelarAlSoltar)CancelarTaco();
                    else{DarTaco();return;}
                }
            }
        }else if(afinandoTaco && (held || up)){
            dirBillar=GirarBillar(rumboPrevio,(p.x-origenTaco)*.018f).normalized;
        }else if(down || held){
            if(potenciaBillar){
                fuerzaBillar=PotenciaTaco((p.x-32)/336);
            }
            else if(indicando){
                var delta=p-PosBillar(carambola.p[turn]);
                if(leccionBillar && (p-BlancoLeccion).sqrMagnitude<23*23)dirBillar=RumboLeccion;
                else if(delta.sqrMagnitude>144)dirBillar=new Vector2(delta.x,-delta.y).normalized;
            }else if(ajusteBillar!=0){
                esperaBillar-=dt;
                if(down || esperaBillar<0)dirBillar=GirarBillar(dirBillar,ajusteBillar*(down?.20f:dt*7.5f)).normalized;
            }
        }
        if(up || !held)CancelarTaco();
        salon.Colocar(carambola,turn,dirBillar,RetiroTaco);
    }
    void SalidaBillar(){
        Button(EntrenarBillar,"ENSAYAR UN TIRO",jade,15);
        float y=Mathf.Max(H*.162f,106);
        Card(Centrar(y,342,43),ink,14);
        Text(Centrar(y,342,43),"TRES BANDAS • 5 TIROS POR PERSONA",15,gold);
        Card(Centrar(H*.697f,376,86),ink,14);
        Title("TOCA LAS DOS BOLAS CON LA TUYA",H*.697f-24,15,gold);
        Title("Rebota en 3 bandas antes de tocar la segunda.",H*.697f,12,paper);
        Title(Dos?"J1 juega con la blanca. J2, con la amarilla.":"Tú juegas con la blanca. Tu rival, con la amarilla.",H*.697f+22,12,paper);
    }
    void MarcadorBillar(){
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
            Dot(blanco,10,new Color32(7,72,70,255));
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
        Fill(new Rect(0,H-144,400,145),ink,17);
        if(listo && Humano){
            GuiaBillar();
            PanelTaco();
        }else{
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
            Title(listo?TalentoMesa.Pista(Rival,3)+" • "+TalentoMesa.Nombre(TalentoMesa.Nivel(Rival)):"TOCA LA SEGUNDA TRAS TRES BANDAS",H-27,13,paper);
        }
    }
}
