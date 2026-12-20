using UnityEngine;

public sealed partial class Tejo {
    const string ClavePractica="siloe.practicas",ClaveCalidad="siloe.graficos";
    static readonly string[] calidades={"AHORRO","NORMAL","NÍTIDO"};
    static readonly int[] anchos={540,720,900};
    int leccion=-1,practicados,calidad,anchoInicial;
    bool ajustes,acierto,tensando;
    float ensayada,inicioPractica;
    string consejo;
    int anchoAnterior,altoAnterior;
    string codigoBeta,formatoBeta;
    static string CodigoBeta(string guid){
        if(!System.Guid.TryParse(guid,out var id) || id==System.Guid.Empty)return "EDITOR";
        return id.ToString("N").Substring(0,8).ToUpperInvariant();
    }
    void DatosDePantalla(){
        if(codigoBeta==null)codigoBeta=CodigoBeta(Application.buildGUID);
        formatoBeta="BETA "+codigoBeta+"   •   "+Screen.width+" X "+Screen.height+" PX";
    }
    Texture2D insignia,rotuloPatio,sapoPatio;
    const float DuracionPortada=2.15f;
    float bienvenida;
    void PresentarJuego(){
        insignia=Resources.Load<Texture2D>("InsigniaPatio");
        rotuloPatio=Resources.Load<Texture2D>("RotuloPatio");
        sapoPatio=Resources.Load<Texture2D>("SapoPatio");
#if !PRUEBA_PATIO
#if UNITY_ANDROID && !UNITY_EDITOR
        // La tienda ya se mostró durante la carga. Dejar solo la transición a Cali.
        bienvenida=1.05f;
#else
        bienvenida=DuracionPortada;
#endif
#endif
    }
    void AvanzarPortada(bool saltar,float delta){
        bienvenida=saltar?0:Mathf.Max(0,bienvenida-Mathf.Min(.1f,delta));
        ciudad.Mostrar(bienvenida>0?1:ProporcionMapa);
    }
    void Mascota(Vector2 centro,float lado){
        Fill(Cuadro(centro+Vector2.up*2,lado+8),ink,(lado+8)/2);
        Fill(Cuadro(centro,lado+5),gold,(lado+5)/2);
        Dibujo(sapoPatio,Cuadro(centro,lado),lado/2);
    }
    void Portada(){
        var anterior=GUI.color;
        GUI.color=new Color(1,1,1,Mathf.SmoothStep(0,1,bienvenida/.22f));
        Fill(new Rect(0,0,400,H),new Color32(32,12,43,62));
        Banderas(-37);
        float t=DuracionPortada-bienvenida;
        float w=Mathf.Min(382,H*.52f);
        if(!CamaraEstable)w*=Mathf.SmoothStep(.93f,1,t/.32f);
        Dibujo(rotuloPatio,Centrar(H*.22f,w,w*rotuloPatio.height/rotuloPatio.width));
        float pie=H-53;
        Fill(Centrar(pie+4,343,53),new Color32(23,10,32,205),25);
        Fill(Centrar(pie,343,53),ink,25);
        Text(new Rect(90,pie-26,262,27),"7 JUEGOS",17,gold);
        Text(new Rect(90,pie-3,262,25),"UNA RUTA POR COLOMBIA",13,paper);
        float salto=CamaraEstable?0:Mathf.Sin(Mathf.PI*Mathf.Clamp01((t-.28f)/.46f))*12;
        Mascota(new Vector2(59,pie-salto),58);
        GUI.color=anterior;
    }
    Rect FinPractica=>Centrar(H-55,342,58);
    Rect Calidad(int i)=>new Rect(16+i*124,H*.274f,118,50);
    Rect Clase(int i)=>i==2?Centrar(H*.526f+61,350,50):
        new Rect(i==0 || i==3?25:204,H*.526f+(i>2?122:0)-25,171,50);
    Rect RegresarPracticaMesa=>new Rect(13,H-65,202,54);
    Rect RepetirPracticaMesa=>new Rect(222,H-65,165,54);
    Rect SalirEnsayo=>ParquesAncho?new Rect(ColumnaParques.x,12,78,46):BillarAncho?new Rect(7,5,82,44):new Rect(12,16,86,51);
    bool volverAjustes,eraCiudad,compartidoPrevio;
    string RegresoEnsayo=>volverAjustes?VolverDeClase:"MI PATIO";
    void PracticarMesa(int juego,bool desdeAjustes){
        volverAjustes=desdeAjustes;
        eraCiudad=mode==Mode.Ciudad;
        compartidoPrevio=mismoCelular;
        mismoCelular=entregar=ajustes=paused=false;
        if(eraCiudad)ciudad.Ocultar();
        piezas.solar.SetActive(true);
        piezas.MostrarClub(true,true);
        SalonVisible(juego==3);
        MostrarParques(juego==4);
        if(juego==3)JugarBillar(true);
        else JugarParques(true);
    }
    void FinEnsayo(){
        if(leccionBillar)LlenarGrada();
        leccionBillar=leccionParques=false;
        if(!volverAjustes){Patio();return;}
        volverAjustes=false;
        mismoCelular=compartidoPrevio;
        if(eraCiudad){
            mode=Mode.Ciudad;
            AbrirCiudad();
        }else{
            mode=Mode.Patio;
            sonido.Reiniciar(true);
            VistaPatio();
            Application.targetFrameRate=20;
        }
        ajustes=paused=true;
        sonido.Pausar(true);
    }
    void TituloEnsayo(string juego,string detalle){
        Button(SalirEnsayo,"SALTAR",uva,14);
        Card(new Rect(106,16,282,51),ink,13);
        Text(new Rect(106,16,282,27),"PRÁCTICA • "+juego,15,gold);
        Text(new Rect(106,40,282,25),detalle,12,paper);
    }
    Rect Ejemplo(int i)=>new Rect(65+i*144,H*.53f,126,122);
    Rect GestoPractica=>Centrar(H*(LateralClase?.488f:.515f),280,84);
    int ladoObjetivo;
    bool ElegirBlanco=>ajustes && (leccion==0 || leccion==1);
    bool LateralClase=>ladoObjetivo!=0;
    bool dioEnBlanco,otroLadoClase;
    int MechaClase=>ladoObjetivo<0?2:3;
    // Las dos mechas delanteras y las ventanas del espaldar. La marca
    // indica dónde llevar el dedo, en dirección opuesta al lanzamiento.
    float MetaPractica=>LateralClase?(leccion==0?.60f:Argolla.FuerzaPared):leccion==0?.68f:.65f;
    float ArrastreClase=>ladoObjetivo*(leccion==0?55:Argolla.BlancoPared(1).x/.006f);
    Vector2 FinalGesto=>new Vector2(-ArrastreClase,H*.24f*MetaPractica);
    Rect OpcionBlanco(int lado)=>new Rect(13+(lado+1)*126,H*.132f-22,122,44);
    void PintarBlancos(){
        for(int i=-1;i<=1;i++){
            string nombre=i==0?(leccion==0?"BOCÍN":"SAPO"):(leccion==0?"MECHA ":"PARED ")+(i<0?"IZQ.":"DER.");
            Button(OpcionBlanco(i),nombre,i==ladoObjetivo?gold:uva,13);
        }
    }
    string AyudaLateral(){
        if(dioEnBlanco)return leccion==0?"¡REVENTASTE LA MECHA!":"¡ENTRÓ EN LA PARED!";
        if(otroLadoClase)
            return ladoObjetivo<0?"OTRO LADO • JALA A LA DERECHA":"OTRO LADO • JALA A LA IZQUIERDA";
        if(Mathf.Abs(ensayada-MetaPractica)>.015f)return ensayada<MetaPractica?"DALE MÁS FUERZA":"BAJA LA FUERZA";
        if(Mathf.Abs(ladoClase-ArrastreClase)>6)return ladoClase>ArrastreClase?"MUEVE EL DEDO A LA DERECHA":"MUEVE EL DEDO A LA IZQUIERDA";
        return "SUELTA CON LA AGUJA EN EL CENTRO";
    }
    void CargarCalidad(){
        LeerAyudas();
        LeerEscuela();
        anchoInicial=Screen.width;
        calidad=Mathf.Clamp(DatosLocales.GetInt(ClaveCalidad,1),0,2);
        AplicarCalidad();
    }
    void AplicarCalidad(){
        if(Application.platform!=RuntimePlatform.Android)return;
        int w=Mathf.Min(anchoInicial,anchos[calidad]);
        if(Screen.width!=w)Screen.SetResolution(w,Mathf.RoundToInt(w*(float)Screen.height/Screen.width),true);
    }
    void RevisarFormato(){
        var segura=Screen.safeArea;
#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
        segura=recortePrueba??segura;
#endif
        bool cambioMargen=AjustarMargen(segura);
        if(!cambioMargen && anchoAnterior==Screen.width && altoAnterior==Screen.height)return;
        anchoAnterior=Screen.width;altoAnterior=Screen.height;
        DatosDePantalla();
        if(viendoRecuerdo){MostrarRecuerdo();return;}
        if(mode==Mode.Patio || mode==Mode.Retos || mode==Mode.NegocioPatio)VistaPatio();
        if(mode==Mode.Viaje)VistaViaje();
        if(mode==Mode.Parques){
            CancelarGestoParques();
            SobreParques();
#if UNITY_ANDROID && !UNITY_EDITOR
            PantallaCompleta();
            Debug.Log("Siloe formato parqués "+Screen.width+"x"+Screen.height+" tirada "+parques.Tiradas+" turno "+turn);
#endif
        }
        if(mode==Mode.Domino){
            CancelarArrastreFicha();
            AjustarMano();
#if UNITY_ANDROID && !UNITY_EDITOR
            PantallaCompleta();
            Debug.Log("Siloe formato dominó "+Screen.width+"x"+Screen.height+" turno "+domino.Turno+" fichas "+domino.Mesa.Count);
#endif
        }
        if(mode==Mode.Billar){
            // La ficha y el efecto elegido pertenecen al turno. Solo caduca
            // el gesto que estaba usando las coordenadas anteriores.
            if(eligiendoEfecto)moviendoEfecto=false;
            else CancelarTaco();
            ActualizarVistaBillar();
#if UNITY_ANDROID && !UNITY_EDITOR
            PantallaCompleta();
            Debug.Log("Siloe formato billar "+Screen.width+"x"+Screen.height+" ronda "+round+" turno "+turn+" vista "+(desdeArriba?"superior":"3D"));
#endif
        }
        if(mode==Mode.Ciudad && entrar==0)ciudad.Mostrar(ProporcionMapa);
    }
    void Preferencias(){
        if(paginaDatos>=0){PintarAviso();return;}
        Fill(new Rect(0,0,400,H),new Color(.08f,.035f,.128f,.95f));
        if(escuela){PanelEscuela();return;}
        if(viendoAyudas){PanelAyudas();return;}
        Title("AJUSTES",H*.104f,30,gold);
        Button(AbrirAyudas,"AYUDAS",uva,14);
        Button(PrivacidadAjustes,"PRIVACIDAD",uva,12);
        Title(formatoBeta,H*.167f,13,paper);
        Title("DETALLE GRÁFICO",H*.222f,16,gold);
        for(int i=0;i<3;i++){
            Button(Calidad(i),calidades[i],i==calidad?gold:uva,15);
        }
        for(int i=0;i<5;i++)Button(Clase(i),Negocio.Juegos[i],jade,16);
        Text(Centrar(H*.274f+66,370,30),"Ancho máximo de imagen • "+anchos[calidad]+" px",13,paper);
        Title("APRENDE A JUGAR",H*.445f,15,gold);
        Title(Respaldo.Recuperado?"PROGRESO RECUPERADO":"GUARDADO LOCAL AUTOMÁTICO",H*.803f,13,paper);
        Button(FinPractica,"VOLVER A LA ROCOLA",gold,17);
    }
    void AccionPreferencias(Vector2 p,bool down){
        if(paginaDatos>=0){TocarAviso(p,down,Input.GetKeyDown(KeyCode.Escape));return;}
        if(escuela){TocarEscuela(p,down);return;}
        if(viendoAyudas){AccionAyudas(p,down);return;}
        if(down && PrivacidadAjustes.Contains(p)){AbrirAviso();return;}
        if(down && AbrirAyudas.Contains(p)){viendoAyudas=true;return;}
        if(Input.GetKeyDown(KeyCode.Escape) || (down && FinPractica.Contains(p))){ajustes=false;return;}
        if(!down)return;
        for(int i=0;i<3;i++){
            if(Calidad(i).Contains(p)){
                calidad=i;
                DatosLocales.SetInt(ClaveCalidad,calidad);
                DatosLocales.Save();
                AplicarCalidad();
                return;
            }
        }
        for(int i=0;i<5;i++){
            if(!Clase(i).Contains(p))continue;
            IniciarPractica(i);
            return;
        }
    }
    bool elegidaClase;
    float pulsoClase,ladoClase,xClase;
    double inicioPulso;
    string resultadoClase;
    Rect LadoClase(bool izq)=>new Rect(14+(izq?0:193),H*.395f,179,52);
    Punteria RitmoClase=>ajustes?new Punteria(0,1,false,false):punteria;
    void Ensenar(int juego,bool repetir=false){
        if(!repetir && ((practicados | Local.jugados)&(1<<juego))!=0)return;
        ejercicioFicha=ladoObjetivo=0;
        leccion=juego;acierto=tensando=elegidaClase=false;
        ReiniciarEjemplo();
    }
    void ReiniciarEjemplo(){
        ensayada=ladoClase=0;
        resultadoClase=null;
        marcasClase=0;fueraClase=dioEnBlanco=otroLadoClase=false;
        pulsoClase=RitmoClase.Desvio(0);
        consejo=leccion==2?"TOCA LA FICHA QUE ENCAJA":"EMPIEZA EN EL CÍRCULO";
    }
    void SalirPractica(){
        practicados|=1<<leccion;
        DatosLocales.SetInt(ClavePractica,practicados);
        DatosLocales.Save();
        leccion=-1;tensando=false;
    }
    void AccionPractica(Vector2 p,bool down,bool held,bool up){
        if(Input.GetKeyDown(KeyCode.Escape) || (!tensando && down && FinPractica.Contains(p))){
            SalirPractica();return;
        }
        if(leccion==2){
            if(down)TocarEjemplo(p);
            return;
        }
        if(Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled) || (tensando && !up && !held)){
            tensando=false;ReiniciarEjemplo();return;
        }
        if(ElegirBlanco && !tensando && down){
            for(int i=-1;i<=1;i++)if(OpcionBlanco(i).Contains(p)){
                if(ladoObjetivo!=i){
                    ladoObjetivo=i;
                    acierto=false;
                    ReiniciarEjemplo();
                }
                return;
            }
        }
        if(down && GestoPractica.Contains(p)){
            ReiniciarEjemplo();
            tensando=true;inicioPractica=p.y;xClase=p.x;
            inicioPulso=Time.unscaledTimeAsDouble;
        }
        if(!tensando)return;
        ensayada=Mathf.Clamp01((p.y-inicioPractica)/(.24f*H));
        float limite=leccion==0?238:170;
        ladoClase=Mathf.Clamp(xClase-p.x,-limite,limite);
        if(!up)pulsoClase=RitmoClase.Desvio((float)(Time.unscaledTimeAsDouble-inicioPulso));
        bool fuerza=Mathf.Abs(ensayada-MetaPractica)<=(LateralClase?.015f:.045f);
        bool recto=Mathf.Abs(ladoClase-ArrastreClase)<=(LateralClase?6:12);
        bool centro=Mathf.Abs(pulsoClase)<=Punteria.Centro;
        consejo=!fuerza?(ensayada<MetaPractica?"SIGUE BAJANDO":"SUBE UN POCO"):
            !recto?"VUELVE A LA LÍNEA":!centro?"ESPERA EL CENTRO":"¡SUELTA!";
        if(!up)return;
        tensando=false;
        if(ensayada<.12f){ReiniciarEjemplo();consejo="CANCELADO • VUELVE A JALAR";return;}
        // Evaluar una cancha despejada con los mismos cálculos del duelo. Nunca
        // se envía este tiro a la partida, el rival, la economía o las copas.
        resultadoClase=SimularEjemplo();
        if(LateralClase){
            acierto=dioEnBlanco;
            consejo=AyudaLateral();
            return;
        }
        bool bien=fuerza && recto && centro;
        if(bien)ResolverClase(leccion);
        acierto|=bien;
        consejo=bien?"¡BUEN GESTO!":!fuerza?(ensayada<MetaPractica?"DALE MÁS FUERZA":"BAJA LA FUERZA"):
            !recto?"JALA EN LÍNEA RECTA":"SUELTA CON LA AGUJA EN EL CENTRO";
    }
    string SimularEjemplo(){
        if(leccion==0){
            var blanco=Tiro.Apuntar(ladoClase+pulsoClase,ensayada);
            var origen=ajustes?new Vector3(0,.58f,-3.1f):SalidaFisica;
            var muestra=new Tiro(Tiro.Vuelo.Crear(origen,blanco),15,new Tiro.Disco{fuera=true});
            MedirEjemplo(muestra);
            dioEnBlanco=LateralClase && muestra.mecha==MechaClase;
            otroLadoClase=LateralClase && muestra.mecha==(ladoObjetivo<0?3:2);
            return muestra.Premio==9?"MOÑONA • 9":muestra.Premio==6?"EMBOCINADA • 6":muestra.Premio==3?"MECHA • 3":
                muestra.actual.fuera?"FUERA DE LA CAJA":"EN LA GREDA";
        }
        var mesa=ajustes?MesaSapo.Siloe:tipoMesa;
        var ejemplo=new TandaSapo();
        ejemplo.Recoger(mesa);
        ejemplo.Lanzar(Argolla.ApuntarJugador(ladoClase,ensayada,pulsoClase,guiaSapo,mesa));
        MedirEjemplo(ejemplo,mesa);
        dioEnBlanco=ejemplo.Puntos==Argolla.PuntosPared && FinDeTiro.x*ladoObjetivo>0;
        otroLadoClase=ejemplo.Puntos==Argolla.PuntosPared && FinDeTiro.x*ladoObjetivo<0;
        return ejemplo.Puntos>=50?"¡SAPO! • "+ejemplo.Puntos:ejemplo.Puntos==40?"PARED • 40":
            ejemplo.Puntos>0?"HUECO • "+ejemplo.Puntos:"SIN PUNTOS";
    }
    void PintarPractica(){
        Fill(new Rect(0,0,400,H),new Color(.065f,.024f,.105f,.91f));
        bool variantes=ElegirBlanco || leccion==2 && ajustes;
        Title("PRÁCTICA • "+Negocio.Juegos[leccion],H*(variantes?.052f:.089f),23,gold);
        if(ElegirBlanco)PintarBlancos();
        else if(!variantes)Text(Centrar(H*.151f,380,29),resultadoClase!=null?"DIAGRAMA • VISTA SUPERIOR":"SIN PREMIOS • SIN GASTAR TURNOS",13,paper);
        if(leccion==2){
            DibujarEjemplo();
        }else if(resultadoClase!=null){
            DibujoEnsayo();
        }else{
            var ritmo=RitmoClase;
            string direccion=LateralClase?(ladoObjetivo<0?"ABAJO A LA DERECHA":"ABAJO A LA IZQUIERDA"):"HACIA ABAJO";
            Title("JALA "+direccion+" • "+Mathf.RoundToInt(MetaPractica*100)+" %",H*.224f,15,paper);
            float y=H*.285f;
            Card(new Rect(49,y-9,302,ritmo.Guiado?53:79),ink,14);
            Fill(new Rect(65,y+2,270,9),uva,4);
            Fill(new Rect(65,y+2,270*ensayada,9),gold,4);
            float banda=LateralClase?5:12;
            Fill(new Rect(65+270*MetaPractica-banda,y-2,banda*2,17),new Color(.01f,.9f,.51f,.75f),4);
            Fill(new Rect(65+270*MetaPractica-2,y-4,4,21),paper,1);
            if(!ritmo.Guiado)AgujaMedidor(y,ritmo,pulsoClase);
            Text(Centrar(y+(ritmo.Guiado?29:56),292,24),"FUERZA "+Mathf.RoundToInt(ensayada*100)+"%",15,paper);
            var c=GestoPractica.center;
            Segmento(c,c+FinalGesto,6,uva);
            Dot(c+FinalGesto,22,jade);
            Dot(c+FinalGesto,6,paper);
            Dot(c,33,uva);Dot(c,28,ink);
            var actual=c+new Vector2(Mathf.Clamp(-ladoClase,-158,158),H*.24f*ensayada);
            Dot(actual,25,gold);Dot(actual,19,ink);
            FlechaClase(actual);
        }
        Title(consejo,H*(tensando?.817f:.775f),16,gold);
        string ayuda=leccion==2?(DosPuntas?"El cero es la mitad sin puntos.":EsDoble?"Un doble tiene dos mitades iguales.":acierto?(mode==Mode.Domino && domino.Cincos?"Puntas de 5 gana por puntaje.":"Gana quien se quede sin fichas."):"Primero la ficha y luego el extremo."):
            resultadoClase!=null?"Práctica sin premios ni gasto de turnos.":
            RitmoClase.Guiado?"La aguja aparece en la tercera ronda.":"Suelta cuando la aguja cruce el centro.";
        if(!tensando)Text(Centrar(H*.826f,385,26),ayuda,13,paper);
        Button(FinPractica,acierto || LateralClase || leccion==2 && ejercicioFicha!=0?(ajustes?VolverDeClase:"¡A JUGAR!"):"SALTAR PRÁCTICA",acierto?gold:uva,18);
    }
}
