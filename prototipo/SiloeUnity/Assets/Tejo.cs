using UnityEngine;

public sealed partial class Tejo : MonoBehaviour {
    enum Mode { Viaje, Parques, Billar, Retos, Ciudad, Patio, NegocioPatio, Sapo, Domino, Decorar, Seleccion, Liga, Vitrina, Presentacion, Ready, Aim, RivalAim, Flying, Impact, Festejo, Finished }
    Mode modoActual;
    Mode mode{
        get=>modoActual;
        set{
            bool cambio=MesaGiratoria!=AdmiteGiro(value);
            modoActual=value;
            if(cambio)OrientarPantalla();
        }
    }
    Cancha court;
    int round,turn;
    const int Rounds=5;
    readonly int[] points=new int[2];
    Tiro tiro;
    Tiro.Disco previo;
    Sonidos sonido;
    int activas;
    int anotador=-1;
    float lateral,recorrido,desvio;
    double inicioApunte;
    Punteria punteria;
    Quaternion orientacion;
    bool assist=true,paused;
    float zoomSalida;
    float elapsed,orbit,zoom,power,spin,readyScale;
    Vector2 press,target;
    Vector3 start,inicioFisico;
    string result;
    bool vuelco;
    bool Decisiva=>round==Rounds && Mathf.Abs(points[0]-points[1])<=9;
    static readonly int TiempoBarrio=Shader.PropertyToID("_TiempoBarrio");
    float relojBarrio;
    float Unit=>(VistaAncha?Screen.height:Screen.width)/400f;
    float AltoPantalla=>Screen.height/Unit;
    float H=>PanelVertical?600:AltoPantalla-margenUI.y;
    Transform Disc=>court.discs[turn];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){new GameObject("El Patio").AddComponent<Tejo>();}
    void Start(){
        QualitySettings.antiAliasing=0;
        PantallaCompleta();
        AjustarMargen(Screen.safeArea);
        CargarCalidad();
#if PRUEBA_PATIO
        practicados=7;
#else
        practicados=DatosLocales.GetInt(ClavePractica,0)&7;
#endif
        court=new Cancha(transform);
        PrepararLiga();
        LoadUI();
        PresentarJuego();
        sonido=new Sonidos(court.cam.gameObject);
        ciudad=new Cali(transform,court.cam);
        vecinos=new Grada.Vecinos(court.grada,ciudad);
        piezas=new PiezasPatio(transform,ciudad.Maqueta);
        decorado=Decoracion.Cargar(liga.copas,liga.copasPlaza,liga.copasTerraza);
        AbrirCiudad();
#if UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(RetirarCarga());
#endif
    }
    void Patio(){
        if(mode==Mode.Parques)turn=0;
        if(mode==Mode.Billar && salon!=null)salon.Colocar(new TresBandas(),0,Vector2.up,-1);
        mesaDesdeCali=false;
        retoMesa=false;
        if(sala!=null)CerrarSala();
        if(mesaSapo!=null)mesaSapo.gameObject.SetActive(false);
        SalirLiga();
        paused=false;
        sonido.Reiniciar(true);
        mode=Mode.Patio;
        ajustes=false;
        court.Escenario(0);
        piezas.Aplicar(decorado);
        ResetShot();
        Application.targetFrameRate=20;
        court.cam.cullingMask=-1;
        LlenarGrada();
        ReiniciarPaseo();
        VistaPatio();
        court.discs[0].gameObject.SetActive(true);
        foreach(var f in court.fuses) f.SetActive(true);
        court.discs[1].gameObject.SetActive(false);
        court.discs[0].SetPositionAndRotation(new Vector3(0,.02f,-2.68f),Quaternion.identity);
        court.discs[0].localScale=Vector3.one;
    }
    void LlenarGrada(){
        if(EnGira){
            court.grada.EnCancha(jugador,Rival,liga.Nivel,Pasaporte.Dificultad[escalaViaje],escalaViaje==1,escalaViaje==2);
            return;
        }
        court.grada.EnCancha(jugador,Rival,liga.Nivel,enLiga?paso:0,enLiga?Alameda:canchaLibre==1,enLiga?Mirador:canchaLibre==2);
    }
    void Play(){
        PrepararMarcador();
        OcultarSolar();
        int barrio=EnGira?3+escalaViaje:enLiga?zona:canchaLibre;
        court.Escenario(barrio);
        piezas.Aplicar(enLiga || EnGira || retoIndividual?default:decorado);
        court.cam.cullingMask=-1;
        fondoPatio.SetActive(false);
        LlenarGrada();
        resumen.Reiniciar();
        sonido.Reiniciar(false,EnSalento?1:barrio);
        Application.targetFrameRate=30;
        points[0]=points[1]=round=0;
        if(enLiga){
            round=Ruta.rondas;
            points[0]=Ruta.propio;points[1]=Ruta.contrario;
            for(int i=0;i<round;i++)resumen.Restaurar(Ruta.Categoria(i));
        }else paso=EnGira?Pasaporte.PasoTejo(escalaViaje):2;
        if(retoIndividual){
            paso=2;
            court.Diorama(false);
            NewRound();
        }else Tarima(false);
    }
    void NewRound(){
        round++;
        punteria=new Punteria(paso,round,EnGira?!EnSalento && escalaViaje>0:enLiga && zona>0,
            enLiga && !Alameda && paso==0 && round<=2 && (liga.negocio.jugados&1)==0,retoIndividual?semillaReto+1:0);
        ResetShot();
        turn=0;
        elapsed=zoom=0;
        mode=Mode.Ready;
        entregar=Dos;
        if(!Dos && !(enLiga && Ruta.FaltaRival))Ensenar(0);
        foreach(var f in court.fuses) f.SetActive(true);
        court.discs[0].gameObject.SetActive(true);
        court.discs[1].gameObject.SetActive(false);
        PositionDisc();
        if(enLiga && Ruta.FaltaRival)RetomarTejo();
    }
    void RetomarTejo(){
        var anterior=Ruta.Reconstruir();
        if(anterior==null){liga.Guardar();return;}
        previo=anterior.actual;
        firstPrize=anterior.Premio;
        points[0]+=firstPrize;
        resumen.Anotar(firstPrize,previo.fuera);
        if(anterior.mecha>=0){
            activas&=~(1<<anterior.mecha);
            court.fuses[anterior.mecha].SetActive(false);
        }
        var d=court.discs[0];
        d.gameObject.SetActive(!previo.fuera);
        if(!previo.fuera){
            d.SetPositionAndRotation(anterior.Posicion,Quaternion.Euler(-30,0,0));
            d.localScale=Vector3.one;
            Shader.SetGlobalVector("_Discos",new Vector4(previo.p.x,previo.p.y,9,9));
        }
        CambioTejo();
    }
    void ResetShot(){
        tiro=copiaTiro=null;
        previo=new Tiro.Disco{fuera=true};
        activas=15;
        power=lateral=0;
        burst=-1;
        anotador=-1;
        court.grada.Reposo();
        court.ambiente.Reiniciar();
        Shader.SetGlobalVector("_Discos",new Vector4(9,9,9,9));
    }
    void PositionDisc(){
        court.Zoom(zoom);
        var cam=court.cam;
        Vector3 Mano(out float fondo){
            fondo=Mathf.Min(1.75f,1.1f/Mathf.Tan(.5f*cam.fieldOfView*Mathf.Deg2Rad));
            return cam.ViewportToWorldPoint(new Vector3(.5f-lateral*.00064f,.315f-power*.071f,fondo));
        }
        // La salida física siempre se calcula con la cámara de referencia.
        inicioFisico=start=Mano(out float depth);
        if(CamaraEstable){
            court.Zoom(0);
            start=Mano(out depth);
        }
        readyScale=depth*Mathf.Tan(.5f*cam.fieldOfView*Mathf.Deg2Rad)*cam.aspect*2.48f;
        orientacion=Quaternion.Euler(-12-power*15,lateral*.25f,-lateral*.08f);
        Disc.SetPositionAndRotation(start,orientacion);
        Disc.localScale=Vector3.one*readyScale;
    }
    // Atrás de Android, que Unity recibe como Escape. Todo el juego lo lee aquí
    // para que el ensayo de Windows pueda pulsarlo durante un cuadro.
#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
    static bool atrasSimulado;
    static bool Atras=>Input.GetKeyDown(KeyCode.Escape) || atrasSimulado;
#else
    static bool Atras=>Input.GetKeyDown(KeyCode.Escape);
#endif
    void Update(){
        ComprobarGiro();
        if(EnGiroPantalla)return;
        RevisarFormato();
        MedirCuadro();
#if UNITY_ANDROID && !UNITY_EDITOR
        if(!Application.isFocused)return;
#endif
        Vector2 p=Input.mousePosition;
        p=new Vector2(p.x,Screen.height-p.y)/Unit-margenUI;
        if(PanelVertical)p=(p-OrigenPanelVertical)/EscalaPanelVertical;
        bool down=Input.GetMouseButtonDown(0),held=Input.GetMouseButton(0),up=Input.GetMouseButtonUp(0);
        if(down && mode!=Mode.Aim && !(mode==Mode.Sapo && faseSapo==FaseSapo.Apunte))press=p;
        if(!paused){
            ActualizarCielo();
            sonido.Actualizar(Time.deltaTime,mode==Mode.Aim || mode==Mode.RivalAim || mode==Mode.Flying || (mode==Mode.Sapo && (faseSapo==FaseSapo.Apunte || faseSapo==FaseSapo.Vuelo)));
        }
        if(bienvenida>0){
            AvanzarPortada(down,Time.unscaledDeltaTime);
            return;
        }
        if(revelar>0){
            revelar=Mathf.Max(0,revelar-Time.unscaledDeltaTime);
            return;
        }
        if(BillarAncho && AccionPanelAncho(p,down,held,up))return;
        if(viendoRecuerdo){AccionRecuerdo(p,down,held,up);return;}
        if(viendoArgollas){AccionArgollas(p,down,held,up);return;}
        if(leccion>=0){AccionPractica(p,down,held,up);return;}
        if(paused){
            if(!ajustes)sonido.musica.Actualizar(Time.unscaledDeltaTime,false);
            AccionPausa(p,down,Atras);
            return;
        }
        if(entregar){AccionCambio(p,down,held,up);return;}
        if(mode==Mode.Retos){AccionRetos(p,down,held,up);return;}
        if(mode==Mode.NegocioPatio){AccionNegocio(p,down);return;}
        if(mode==Mode.Parques){GestoParques(p,down,held,up);return;}
        if(mode==Mode.Billar){AccionBillar(p,down,held,up);return;}
        if(mode==Mode.Domino){GestoDomino(p,down,held,up);return;}
        if(mode==Mode.Sapo){AccionSapo(p,down,held,up);return;}
        if(gestoRuta && !down && !held && !up && !Atras)return;
        if(mode==Mode.Viaje && !held && !up && !down)apuntandoCanica=halandoPuerta=false;
        if(mode==Mode.Viaje){AccionViaje(p,down,up);return;}
        if(mode==Mode.Ciudad){AccionCiudad(p,down,up);return;}
        if(mode==Mode.Decorar){AccionTaller(p,down,held,up);return;}
        if(mode==Mode.Vitrina){
            if(Atras || (down && Volver.Contains(p)))AbrirLiga();
            else if(down && PlayButton.Contains(p)){
                if(CopasZona>0){Patio();AbrirTaller(true);}
                else AbrirLiga();
            }
            return;
        }
        if(mode==Mode.Liga){AccionLiga(p,down);return;}
        if(mode==Mode.Presentacion || mode==Mode.Festejo){
            elapsed+=Time.deltaTime;
            if(elapsed>(mode==Mode.Festejo?1.92f:2.55f) || (down && Omitir.Contains(p)) || Atras){
                SalirTarima();
            }
            return;
        }
        if(mode==Mode.Seleccion){
            if(Atras || (down && Volver.Contains(p)))CerrarSeleccion();
            else if(down && PlayButton.Contains(p)){
                if(!liga.Disponible(fichaVista)){
                    zona=DestinoFicha;
                    if(fichaVista>=11 || mapaDomino){
                        mapaSapo=false;
                        DatosLocales.SetInt(ClaveJuego,0);
                        DatosLocales.Save();
                    }
                    AbrirCiudad();
                }else CerrarSeleccion();
            }
            else if(down)Elegir(p);
            return;
        }
        if(mode==Mode.Patio){AccionPatio(p,down,held,up);return;}
        if(mode==Mode.Finished){
            if(retoIndividual){AccionFinReto(p,down);return;}
            if(EnGira){AccionResultadoViaje(p,down);return;}
            if(down && PlayButton.Contains(p)){
                if(enLiga && premio.copa)AbrirVitrina();
                else if(enLiga && points[0]>points[1])AbrirLiga();
                else Play();
            }
            else if((down && BackButton.Contains(p)) || Atras)SalirDelDuelo();
            return;
        }
        if((down && PauseButton.Contains(p)) || Atras){
            PausarTejo();
            return;
        }
        if(mode==Mode.Impact){
            if(down && VerJugada.Contains(p)){AccionJugada();return;}
            if(Repitiendo){Reproducir(Time.deltaTime);return;}
            if(EsperarTejo){ConsultarImpacto(p,down);return;}
        }
        if(mode!=Mode.Aim && down && HelpButton.Contains(p)){assist=!assist;return;}
        elapsed+=Time.deltaTime;
        switch(mode){
            case Mode.Ready:
                zoom=Mathf.MoveTowards(zoom,0,Time.deltaTime*3);
                power=lateral=0;
                PositionDisc();
                if(down && p.y>.36f*H && p.y<H-.125f*H){
                    recorrido=Mathf.Min(.24f*H,H-press.y-28);
                    inicioApunte=Time.unscaledTimeAsDouble;
                    cicloRumbo=0;
                    desvio=punteria.Desvio(0);
                    mode=Mode.Aim;
                }
                break;
            case Mode.Aim:
                if((!held&&!up) || Input.touchCount>1 ||
                    (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
                    mode=Mode.Ready;
                    break;
                }
                power=Mathf.Clamp01((p.y-press.y)/recorrido);
                lateral=Mathf.Clamp(press.x-p.x,-238,238);
                // Al soltar se conserva la última posición visible de la aguja.
                if(!up)desvio=punteria.Desvio((float)(Time.unscaledTimeAsDouble-inicioApunte));
                target=Tiro.Apuntar(lateral+desvio,power);
                if(!assist && power>=.12f)AnimarRumbo(Time.deltaTime);
                zoom=Mathf.MoveTowards(zoom,Mathf.SmoothStep(0,1,Mathf.Clamp01(power*2.8f)),Time.deltaTime*4);
                PositionDisc();
                if(up){
                    if(power<.12f)mode=Mode.Ready;
                    else Fire();
                }
                break;
            case Mode.RivalAim:
                float ritmo=Mathf.Clamp01(elapsed/Rivales.Ritmo[Rival]);
                float f=Mathf.SmoothStep(0,1,ritmo*1.12f);
                power=decision.fuerza*f;lateral=decision.lateral*f;
                zoom=Mathf.MoveTowards(zoom,1,Time.deltaTime*3);
                PositionDisc();
                var gesto=Rivales.Muneca(Rival,ritmo);
                Disc.position+=court.cam.transform.right*gesto.x+court.cam.transform.up*gesto.y;
                Disc.rotation=Quaternion.AngleAxis(gesto.z,court.cam.transform.forward)*orientacion;
                if(ritmo>=1)Fire();
                break;
            case Mode.Flying:
                Simulate();
                break;
            case Mode.Impact:
                if(elapsed>=1.23f)CerrarImpacto();
                break;
        }
    }
    void ConsultarImpacto(Vector2 p,bool down){
        if(down && HelpButton.Contains(p))CerrarImpacto();
        else elapsed=Mathf.Min(2,elapsed+Time.deltaTime);
    }
    void CerrarImpacto(){
        if(retoIndividual){
            if(round==Rounds){
                mode=Mode.Finished;
                court.Zoom(0);
                FinRetoIndividual();
            }else NewRound();
        }else if(turn==0)CambioTejo();
        else if(round==Rounds)Terminar();
        else NewRound();
    }
    void SalirDelDuelo(){
        if(Repitiendo)CerrarCopia();
        if(retoIndividual){SalirRetoIndividual(false);return;}
        if(retoMesa){Patio();AbrirRetos();return;}
        if(EnGira){CambiarEscala(escalaViaje);return;}
        if(mesaDesdeCali){VolverDeMesa();return;}
        if(enLiga){AbrirCiudad();return;}
        // Un duelo libre abierto desde Juegos vuelve a su mesa; desde ahí Atrás lleva a Juegos.
        bool juegos=desdeJuegos;
        var mesa=lugar;
        Patio();
        if(!juegos || mesa==EstacionesPatio.Lugar.Patio)return;
        Visitar(mesa);
        desdeJuegos=true;
        acercamiento=1;
        VistaPatio();
    }
    // La barra de notificaciones puede quitar el foco sin pausar Unity.
    // Un dedo que quedó fuera del juego no debe lanzar ni elegir una mesa.
    void InterrumpirGesto(){
        CancelarRuta();
        apuntandoCanica=halandoPuerta=false;
        CancelarArrastreFicha();
        CancelarGestoParques();
        girandoRecuerdo=rotandoAro=tocandoSolar=arrastre=girando=false;
        moviendo=-1;
        CancelarTaco();
        if(tensando){
            tensando=false;
            ReiniciarEjemplo();
        }
        if(mode==Mode.Aim){
            mode=Mode.Ready;
            power=lateral=desvio=0;
        }else if(mode==Mode.Sapo && faseSapo==FaseSapo.Apunte)PrepararArgolla();
        OcultarManoLocal();
    }
    void OnApplicationPause(bool value){
        fluidez.Cortar();
        if(value)InterrumpirGesto();
        if(sonido!=null)sonido.Pausar(paused,value);
    }
    void LateUpdate(){
        if(mode==Mode.Parques && cuadroParques!=AreaTablero)SobreParques();
        if(paused || court==null || mode==Mode.Seleccion || mode==Mode.Domino || mode==Mode.Billar || mode==Mode.Parques)return;
        if(viendoRecuerdo){MostrarRecuerdo();return;}
        if(viendoArgollas){EncuadrarArgollas();return;}
        relojBarrio+=Time.deltaTime;
        Shader.SetGlobalFloat(TiempoBarrio,relojBarrio);
        if(ciudad.Maqueta.gameObject.activeSelf && (mode==Mode.Ciudad || mode==Mode.Viaje)){
            AnimarParadas();
            return;
        }
        if(mode==Mode.Ciudad || mode==Mode.Liga || mode==Mode.Vitrina)return;
        if(mode==Mode.Viaje){
            bool sigue=canicas!=null && !canicas.fin && (apuntandoCanica || canicas.rodando || veraLista);
            if(!sigue)court.grada.Espera(Time.deltaTime,false);
            court.grada.Actualizar(Time.deltaTime,sigue?1:0,sigue?Mathf.Clamp(canicas.p[0].x/145,-1,1):0);
            return;
        }
        if(mode==Mode.Presentacion || mode==Mode.Festejo){
            court.grada.AnimarPareja(Time.deltaTime,elapsed,H);
            return;
        }
        if(mode==Mode.Sapo){
            float foco=faseSapo==FaseSapo.Vuelo?1:argolla==null?Mathf.Clamp01(power*1.6f):0;
            if(faseSapo==FaseSapo.Listo) court.grada.Espera(Time.deltaTime,false);
            court.grada.Actualizar(Time.deltaTime,foco,argolla==null?foco:Mathf.Cos(tanda.Tiempo*6));
            return;
        }
        if(mode==Mode.Patio || mode==Mode.Retos || mode==Mode.NegocioPatio || (mode==Mode.Decorar && !vistaTiro)){
            court.grada.Espera(Time.deltaTime,false);
            court.grada.Actualizar(Time.deltaTime,0,0);
            float pulso=EtapaVisible>=2 && !CamaraEstable?sonido.musica.Pulso(relojBarrio):0;
            court.grada.AnimarClientes(court.cam.transform.rotation,Time.deltaTime,pulso);
            if(lugar==EstacionesPatio.Lugar.Jugos && !regresando && !CamaraEstable)
                piezas.ArrimarVaso(Mathf.Clamp01((servirHasta-relojBarrio)*3));
            AnimarMesa(Time.deltaTime);
            return;
        }
        court.ambiente.Actualizar(Time.deltaTime);
        if(mode==Mode.Finished)elapsed+=Time.deltaTime;
        bool vuelo=mode==Mode.Flying && tiro.golpe==Tiro.Golpe.Ninguno;
        float interes=vuelo?1:(mode==Mode.Aim || mode==Mode.RivalAim)?Mathf.Clamp01(power*1.3f):0;
        float mirada=vuelo?Mathf.Cos(tiro.tiempo/tiro.vuelo.duracion*Mathf.PI*2):interes;
        if(mode==Mode.Ready || mode==Mode.Decorar) court.grada.Espera(Time.deltaTime,mode==Mode.Ready && Decisiva);
        court.grada.Actualizar(Time.deltaTime,interes,mirada);
        if(mode==Mode.Impact && !Repitiendo){
            // Mantener el detalle del contacto, luego revelar la reacción de la grada.
            zoom=Encuadre(tiro.DesdeGolpe+elapsed);
            court.Zoom(CamaraEstable?0:zoom);
        }
    }
    static float Encuadre(float edad)=>Mathf.SmoothStep(1.48f,-.085f,Mathf.Clamp01((edad-.16f)/.47f));
    // En una postal la cámara puede tener otra relación de aspecto.
    // El origen físico es común y el disco sale visualmente desde la mano.
    Vector3 SalidaFisica=>retoIndividual?new Vector3(0,.58f,-3.1f):inicioFisico;
    Vector3 DesdeLaMano(Vector3 p,Tiro.Vuelo vuelo,float segundos)=>
        (retoIndividual || CamaraEstable) && segundos<.22f?p+(start-vuelo.inicio)*(1-Mathf.SmoothStep(0,1,segundos/.22f)):p;
    void Fire(){
        elapsed=0;
        anotador=-1;
        mode=Mode.Flying;
        zoomSalida=zoom;
        burst=-1;
        spin=(turn==0?1:-1)*(360+power*360);
        giroPrevio=court.discs[0].rotation;
        tiro=new Tiro(Tiro.Vuelo.Crear(SalidaFisica,target),activas,previo);
        sonido.Soltar(power);
    }
    void Simulate(){
        bool volando=tiro.golpe==Tiro.Golpe.Ninguno;
        tiro.Avanzar(Mathf.Min(Time.deltaTime,.1f));
        bool contacto=tiro.golpe!=Tiro.Golpe.Ninguno;
        if(volando && contacto){
            burst=tiro.mecha;
            if(burst>=0){
                activas&=~(1<<burst);
                court.fuses[burst].SetActive(false);
            }
            if(Vibracion && Humano && (burst>=0 || tiro.Premio>=6))Pulso();
            sonido.Impacto(tiro.golpe,tiro.Premio,tiro.actual.p,turn,court.grada);
            court.grada.Impacto(turn,tiro.golpe,tiro.Premio);
            if(tiro.actual.fuera)Disc.gameObject.SetActive(false);
        }
        DibujarVuelo(tiro);
        if(tiro.Listo)Score();
    }
    void DibujarVuelo(Tiro tiro){
        float t=Mathf.Clamp01(tiro.tiempo/tiro.vuelo.duracion);
        bool contacto=tiro.golpe!=Tiro.Golpe.Ninguno;
        zoom=Mathf.SmoothStep(zoomSalida,1.48f,Mathf.Clamp01(t*1.18f));
        float edad=tiro.DesdeGolpe;
        if(contacto)zoom=Encuadre(edad);
        float golpe=contacto?Mathf.Pow(Mathf.Max(0,1-edad*4.5f),2):0;
        court.Zoom(CamaraEstable?0:zoom+golpe*(burst>=0?.15f:.048f)*Mathf.Sin(edad*46));
        Disc.position=DesdeLaMano(tiro.Posicion,tiro.vuelo,tiro.tiempo);
        Disc.localScale=Vector3.one*Mathf.Lerp(readyScale,1,Mathf.SmoothStep(0,1,t*1.7f));
        float giro=contacto?tiro.contacto/tiro.vuelo.duracion+.11f*(1-Mathf.Exp(-edad*9)):t;
        var baseGiro=Quaternion.Slerp(orientacion,Quaternion.Euler(-30,0,0),Mathf.Clamp01(t*1.25f));
        Disc.rotation=baseGiro*Quaternion.Euler(0,spin*giro,0);
        if(turn==1 && !tiro.anterior.fuera){
            var otro=court.discs[0];
            otro.position=Cancha.OnClay(tiro.anterior.p,tiro.anterior.altura);
            otro.Rotate(0,tiro.anterior.v.x*Time.deltaTime*330f,0,Space.Self);
        }
        Vector2 a=contacto && !tiro.actual.fuera?tiro.actual.p:Vector2.one*9;
        Vector2 b=tiro.anterior.fuera?Vector2.one*9:tiro.anterior.p;
        Shader.SetGlobalVector("_Discos",new Vector4(a.x,a.y,b.x,b.y));
    }
    void Score(){
        elapsed=0;
        mode=Mode.Impact;
        LeerJugada();
        int prize=tiro.Premio;
        if(prize>0)anotador=turn;
        int ventaja=points[0]-points[1];
        points[turn]+=prize;
        result=prize==9?"¡MOÑONA!  +9":prize==6?"¡EMBOCINADA!  +6":prize==3?"¡MECHA!  +3":
            tiro.actual.fuera?"¡AFUERA!":tiro.golpe==Tiro.Golpe.Madera?"AL MARCO":
            tiro.golpe==Tiro.Golpe.Borde?"¡AL BORDE!":tiro.golpe==Tiro.Golpe.Tejo?"¡CHOQUE!":"EN GREDA";
        if(turn==0){
            resumen.Anotar(prize,tiro.actual.fuera);
            firstPrize=prize;
            previo=tiro.actual;
            if(enLiga){Ruta.GuardarSalida(tiro,target,dado);liga.Guardar();}
        }else if(ganadorMano>=0){
            int winner=ganadorMano;
            points[winner]++;
            if(winner==0)resumen.Mano();
            anotador=winner;
            sonido.Mano();
            court.grada.Mano(winner);
            result=Dos?"MANO J"+(winner+1)+"  +1":winner==0?"TU MANO  +1":"SU MANO  +1";
        }
        vuelco=ventaja*(points[0]-points[1])<0;
        if(anotador>=0)court.ambiente.Celebrar(anotador,prize,vuelco);
        if(turn==1)GuardarRonda();
        Debug.Log($"Siloe ronda {round}, turno {turn}, {tiro.golpe} mira {target:F3} final {tiro.actual.p:F3} {result} {points[0]}-{points[1]}");
    }
    int firstPrize,burst=-1;
}
