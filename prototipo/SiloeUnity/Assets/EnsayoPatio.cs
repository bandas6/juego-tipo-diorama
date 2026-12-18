#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using System.IO;
using UnityEngine;

// Se compila exclusivamente en el reproductor de pruebas local. Sin perfiles simulados en Android.
public sealed partial class Tejo {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void IniciarEnsayo(){
        Application.runInBackground=true;
        AudioListener.volume=0;
        Application.logMessageReceived+=(msg,trace,tipo)=>{
            if(tipo==LogType.Exception || tipo==LogType.Assert || tipo==LogType.Error)Application.Quit(2);
        };
        var go=new GameObject("Revisión").AddComponent<EnsayoClub>();
        go.StartCoroutine(Ensayar());
    }
    class EnsayoClub:MonoBehaviour{}
    static IEnumerator Ensayar(){
        yield return null;
        yield return null;
        var juego=FindFirstObjectByType<Tejo>();
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soloPortadas")>=0){
            juego.bienvenida=0;
            yield return juego.CompararPortadas();
            Application.Quit();
            yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soloNavegacion")>=0){
            juego.bienvenida=0;
            yield return juego.EnsayarNavegacion();
            Application.Quit();
            yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soloParques")>=0){
            juego.bienvenida=0;
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-videoFichas")>=0){
                // Al muestrear la fiesta hacia atrás el inicio debe seguir siendo
                // positivo. Un valor negativo indicaría el primer cuadro de juego.
                while(Time.time<DuracionFiesta+.2f)yield return null;
                yield return juego.EnsayoArgollas();
            }
            juego.ciudad.Ocultar();
            juego.Patio();
            if(Screen.width<Screen.height)yield return juego.EnsayoParques();
            yield return juego.EnsayarGestoParques();
            Application.Quit();
            yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soloDomino")>=0){
            juego.bienvenida=0;
            juego.ciudad.Ocultar();
            yield return juego.EnsayoReglasIndividuales();
            Application.Quit();
            yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soloPerfiles")>=0){
            MedirPerfiles();
            ProbarRecuperacion();
            Application.Quit();
            yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-billarHorizontal")>=0){
            juego.bienvenida=0;
            juego.ciudad.Ocultar();
            juego.Patio();
            yield return juego.EnsayoHorizontal();
            Application.Quit();
            yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soloBillar")>=0){
            juego.bienvenida=0;
            juego.ciudad.Ocultar();
            juego.Patio();
            yield return juego.EnsayoBillar();
            yield return juego.EnsayarVariantes();
            Debug.Log("Ensayo de billar completo");
            Application.Quit();
            yield break;
        }
        yield return juego.Ensayo();
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-recorridoLargo")>=0){
            yield return juego.EnsayoFluidez();
            yield return juego.RecorridoLargo();
        }
        juego.MedirGrada();
        juego.MedirBillar();
        MedirPerfiles();
        ProbarRecuperacion();
        Debug.Log("Ensayo completo");
        Application.Quit();
    }
    // Compara trabajo de CPU del mismo reproductor de Windows. No mide la GPU ni el teléfono.
    void MedirGrada(){
        var g=court.grada;
        var camara=Quaternion.Euler(42,-12,0);
        var cronometro=new System.Diagnostics.Stopwatch();
        double[] muestras=new double[7];
        const int cuadros=720;
        foreach(bool visitas in new[]{false,true}){
            g.EnCancha(0,1);
            if(visitas){
                g.EnPatio(camara,0,false);
                g.Recibir(0,1,31,2);
            }
            long asignados=0;
            for(int ronda=-1;ronda<muestras.Length;ronda++){
                long inicial=System.GC.GetAllocatedBytesForCurrentThread();
                cronometro.Restart();
                for(int j=0;j<cuadros;j++){
                    float dt=visitas?.05f:1f/30;
                    if(j%60==0)g.Mano((j/60)%2);
                    g.Actualizar(dt,j%60>38?.63f:0,.14f);
                    if(visitas)g.AnimarClientes(camara,dt,j*.08f);
                }
                cronometro.Stop();
                if(ronda<0)continue;
                asignados+=System.GC.GetAllocatedBytesForCurrentThread()-inicial;
                muestras[ronda]=cronometro.Elapsed.TotalMilliseconds*1000/cuadros;
            }
            System.Array.Sort(muestras);
            Debug.Log($"CPU grada {(visitas?8:4)} actores · mediana {muestras[3]:F2} us/cuadro · asignación {Asignacion(asignados)} en {cuadros*muestras.Length} cuadros");
        }
        g.RetirarClientes();
    }
    void MedirBillar(){
        var calculo=new TresBandas();
        var mesa=new TresBandas();
        var reloj=new System.Diagnostics.Stopwatch();
        var muestras=new double[180];
        long asignado=0;
        float valor=0;
        for(int i=-18;i<muestras.Length;i++){
            int inicio=2*((i+18)%18);
            long antes=System.GC.GetAllocatedBytesForCurrentThread();
            reloj.Restart();
            for(int k=0;k<2;k++){
                int corte=TalentoMesa.Corte(inicio+k,TalentoMesa.Estilo.Ataque);
                valor+=calculo.Ensayar(mesa,1,corte,out _,out _);
            }
            reloj.Stop();
            if(i<0)continue;
            asignado+=System.GC.GetAllocatedBytesForCurrentThread()-antes;
            muestras[i]=reloj.Elapsed.TotalMilliseconds;
        }
        if(!(valor>0))throw new System.Exception("Simulación de billar inválida");
        System.Array.Sort(muestras);
        Debug.Log($"CPU billar · dos candidatas, mediana {muestras[89]:F3} ms, p95 {muestras[170]:F3} ms, {Asignacion(asignado)} en {muestras.Length} lotes");
    }
    static void ProbarRecuperacion(){
        // Solo existe en el reproductor con almacén de prueba en memoria.
        const string tejo="siloe.liga.v1",sapo="siloe.sapo.liga.v1";
        void ComprobarPerfil(int saldo){
            var leido=LigaSiloe.Cargar();
            if(leido.negocio.monedas!=saldo || leido.dominos.pano!=1 ||
               leido.pasaporte.Sellos!=1 || leido.pasaporteTejo.Sellos!=1)
                throw new System.Exception("Recuperación del perfil de tejo y mesas");
        }
        void ComprobarSapo(int copas){
            var recuperada=LigaSapo.Cargar();
            if(recuperada.Acabado!=1 || recuperada.Actual(0,0).copas!=copas)throw new System.Exception("Recuperación de la copa de sapo");
        }
        var perfil=LigaSiloe.Leer("");
        perfil.negocio.monedas=134;
        perfil.pasaporte.Registrar(0,100,90);
        perfil.pasaporteTejo.Registrar(1,15,6);
        perfil.dominos.Actual(0,0).copas=1;
        perfil.dominos.pano=1;
        perfil.Guardar();
        perfil.negocio.monedas=74;
        perfil.Guardar();
        var otra=LigaSapo.Leer("");
        otra.Actual(0,0).copas=1;
        otra.Equipar(1);
        otra.Guardar();
        otra.Actual(0,0).copas=2;
        otra.Guardar();
        ComprobarPerfil(74);
        ComprobarSapo(2);
        if(Respaldo.Recuperado)throw new System.Exception("Aviso de recuperación innecesario");
        // Mismo JSON legible con una cifra cambiada. Ni saldo ni copas se deben
        // tomar de un valor distinto al de la copia más reciente.
        string sano=DatosLocales.GetString(tejo),sanoSapo=DatosLocales.GetString(sapo);
        var alterado=LigaSiloe.Leer(sano);
        alterado.negocio.monedas=94;
        DatosLocales.SetString(tejo,JsonUtility.ToJson(alterado));
        DatosLocales.SetString(sapo,sano); // JSON de otra liga
        ComprobarPerfil(74);
        ComprobarSapo(2);
        // Guardar tras recuperar debe reparar el principal sin rotar la generación anterior.
        perfil.Guardar();otra.Guardar();
        if(DatosLocales.GetString(tejo)!=sano || DatosLocales.GetString(sapo)!=sanoSapo)
            throw new System.Exception("No se reparó el principal");
        DatosLocales.SetString(tejo+".copia",JsonUtility.ToJson(alterado));
        DatosLocales.SetString(sapo+".copia",sano);
        ComprobarPerfil(74);ComprobarSapo(2);
        perfil.Guardar();otra.Guardar();
        if(DatosLocales.GetString(tejo+".copia")!=sano || DatosLocales.GetString(sapo+".copia")!=sanoSapo)
            throw new System.Exception("No se reparó la copia");
        Debug.Log("Integridad OK · saldo alterado, ligas cruzadas y reparación en memoria");
        DatosLocales.SetString(tejo,"{");
        DatosLocales.SetString(sapo,"");
        ComprobarPerfil(74);
        ComprobarSapo(2);
        if(!Respaldo.Recuperado)throw new System.Exception("Falta aviso de recuperación");
        DatosLocales.SetString(tejo+".copia","{}");
        DatosLocales.SetString(sapo+".copia","{}");
        ComprobarPerfil(134);
        ComprobarSapo(1);
        var archivo=new Respaldo(tejo);
        string anterior=DatosLocales.GetString(tejo+".anterior");
        archivo.Guardar(anterior);
        if(new Respaldo(tejo).Cargar()!=anterior)throw new System.Exception("Arranque sin memoria previa");
        bool rechazado=false;
        try{archivo.Guardar("{}");}catch(System.ArgumentException){rechazado=true;}
        if(!rechazado || archivo.Cargar()!=anterior)throw new System.Exception("Escritura incompleta");
        DatosLocales.SetInt(tejo+".control",0);
        archivo.Guardar(anterior);
        if(DatosLocales.GetInt(tejo+".control")==0 || DatosLocales.GetString(tejo+".anterior")!=anterior)
            throw new System.Exception("Reparar control sin rotar el perfil");
        Debug.Log("Guardado aislado OK · perfil, copia y generación anterior de las dos ligas");
    }
    // Prueba de estabilidad. Los FPS de un reproductor oculto no representan una GPU móvil.
    IEnumerator RecorridoLargo(){
        int objetos=0;
        int Objetos()=>FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length;
        for(int i=0;i<40;i++){
            Patio();
            Local.etapa=i%3;
            Local.reputacion=i;
            Local.semanasCompletas=3;
            Local.Equipar(i%4);
            Local.ambiente=(i/3)%3;
            Local.mesa=(i/9)%3;
            Local.bebida=(i/4)%3;
            Local.letrero=i%Negocio.Nombres.Length;
            VistaPatio();
            yield return new WaitForSeconds(.36f);
            var destino=i%5==0?EstacionesPatio.Lugar.Sapo:i%5==1?EstacionesPatio.Lugar.Domino:i%5==2?EstacionesPatio.Lugar.Tejo:i%5==3?EstacionesPatio.Lugar.Billar:EstacionesPatio.Lugar.Parques;
            Visitar(destino);
            while(EnMovimiento)yield return null;
            if(i%5==0)AccionPatio(SelectorMesa((i/5)%3).center,true,true,false);
            if(i%5==1)AccionPatio(ModalidadMesa((i/5)%2).center,true,true,false);
            AccionPatio(PlayButton.center,true,true,false);
            if(mode==Mode.Presentacion)SalirTarima();
            yield return new WaitForSeconds(.52f);
            if(i%4==0)yield return Captura("Ciclo"+i);
            Patio();
            AbrirCiudad();
            while(entrar!=0)yield return null;
            AbrirPasaporte();
            int destinoViaje=(i/3)%3;
            if(juegoGira!=destinoViaje)AccionViaje(JuegoGira(destinoViaje).center,true);
            AccionViaje(EscalaViaje(i%3).center,true);
            yield return null;
            IniciarEscala();
            if(mode==Mode.Presentacion)SalirTarima();
            yield return null;
            SalirDelDuelo();
            SalirPasaporte();
            yield return null;
            if(i>=10 && i%5==0){
                int ahora=Objetos();
                if(objetos==0)objetos=ahora;
                Debug.Log("Prueba larga · ciclo "+i+" objetos "+ahora+" memoria "+UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());
                if(ahora>objetos+10)throw new System.Exception("Aumento de objetos tras repetir escenas");
            }
            ciudad.Ocultar();
        }
        Debug.Log("40 ciclos completos");
    }
    string vistaAuditada;
    // Maquetas de identidad. Ninguna imagen de docs se incluye en el APK.
    IEnumerator CompararPortadas(){
        foreach(var id in new[]{"A","B","C"}){
            var nombre="PortadaPatio"+id;
            var logo=new Texture2D(2,2,TextureFormat.RGBA32,true);
            if(!logo.LoadImage(File.ReadAllBytes("../../docs/beta/identidad-patio/logo-"+id+".png"),true))
                throw new System.Exception("No se pudo cargar "+nombre);
            logo.filterMode=FilterMode.Trilinear;
            yield return Captura(nombre,logo);
            Destroy(logo);
        }
        Debug.Log("Portadas OK");
    }
    void RotuloPortada(Texture2D logo){
        GUI.matrix=Matrix4x4.Scale(new Vector3(Unit,Unit,1))*Matrix4x4.Translate(margenUI);
        Fill(new Rect(0,0,400,H),new Color32(32,12,43,62));
        Banderas(-37);
        float w=Mathf.Min(382,H*.52f);
        float y=H*.22f;
        float alto=w*logo.height/logo.width;
        Dibujo(logo,Centrar(y,w,alto));
        float pie=H-56;
        Fill(Centrar(pie+4,342,49),new Color32(23,10,32,205),22);
        Fill(Centrar(pie,342,49),ink,22);
        Text(Centrar(pie,323,32),"7 JUEGOS  •  UNA RUTA POR COLOMBIA",14,paper);
    }
    IEnumerator Captura(string nombre,Texture2D marca=null){
        var rt=new RenderTexture(Screen.width,Screen.height,24);
        court.cam.targetTexture=rt;
        yield return null;
        yield return new WaitForEndOfFrame();
        if(marca){
            ciudad.Mostrar(1);
            AnimarParadas();
        }
        court.cam.Render();
        court.cam.targetTexture=null;
        RenderTexture.active=rt;
        GL.PushMatrix();
        GL.LoadPixelMatrix(0,Screen.width,Screen.height,0);
        // El reproductor de Windows omite OnGUI al estar oculto. Pintar la misma
        // pasada de IMGUI en el destino de cámara de la prueba.
        const System.Reflection.BindingFlags flags=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic;
        var gui=typeof(GUIUtility);
        var owner=ScriptableObject.CreateInstance<GUISkin>();
        gui.GetMethod("BeginContainerFromOwner",flags).Invoke(null,new object[]{owner});
        Event.current=new Event{type=EventType.Repaint};
        try{
            GUI.skin=null;
            GUI.BeginClip(new Rect(0,0,Screen.width,Screen.height));
            vistaAuditada=nombre;
            if(marca)RotuloPortada(marca);else OnGUI();
            GUI.EndClip();
        }finally{
            vistaAuditada=null;
            gui.GetMethod("EndContainer",flags).Invoke(null,null);
            Destroy(owner);
            GL.PopMatrix();
        }
        string archivo=Path.GetFullPath("Logs/Club/"+(VistaAncha && !BillarAncho?"Ancha":"")+nombre+Mathf.RoundToInt(VistaAncha?AnchoVista:H)+".png");
        var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        RenderTexture.active=rt;
        tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
        tex.Apply();
        RenderTexture.active=null;
        rt.Release();Destroy(rt);
        var bytes=tex.EncodeToPNG();
        if(bytes.Length<10000)throw new System.Exception("Vista sin contenido "+nombre);
        File.WriteAllBytes(archivo,bytes);
        Destroy(tex);
        Debug.Log(archivo);
    }
    IEnumerator EnsayoPasaporte(){
        void Ver(bool ok,string mensaje){if(!ok)throw new System.Exception(mensaje);}
        bool modoMusica(int i)=>sonido.musica.Titulo==Rocola.Titulos[5+i];
        var perfil=liga;var sapo=JsonUtility.ToJson(ligaSapo);
        int origen=zona,contrario=Rival,rondas=rondasSapo;
        bool eleccion=mapaSapo;
        var mueble=tipoMesa;
        liga=LigaSiloe.Leer("");
        mapaSapo=false;
        yield return Captura("Viajar");
        AccionCiudad(PieCali(1).center,true);
        AccionCiudad(FilaMenu(Pasaporte.Posicion(0)).center,true);
        AccionViaje(SalidaViaje.center,true);
        Ver(EnGira && escalaViaje==0 && !enLiga && mode==Mode.Viaje,"Abrir pasaporte");
        Ver(viajeTejo,"Respetar el juego de Cali");
        AccionViaje(JuegoGira(1).center,true);
        Ver(!viajeTejo,"Elegir sapo");
        for(int i=0;i<3;i++){
            AccionViaje(EscalaViaje(i).center,true);
            while(llegadaViaje>0)yield return null;
            Ver(modoMusica(i) && escalaViaje==i && tipoMesa==LigaSapo.Mesa(i) && Rival!=jugador,"Cambiar mueble y rival");
            yield return Captura("Gira"+i);
            yield return EnsayoRecuerdo();
            AccionViaje(SalidaViaje.center,true);
            yield return new WaitForSeconds(.82f);
            Ver(EnGira && !EnCopaSapo && mode==Mode.Sapo && turn==0,"Llegar al duelo");
            yield return Captura("Viaje"+i);
            var antes=court.cam.transform.position;
            float zoomAnterior=zoom;
            AccionSapo(AbrirPuntos.center,true,true,false);
            Ver(puntosAbiertos && !fichaSapo.gameObject.activeSelf && tanda.Cantidad==0,"Mostrar puntajes");
            yield return Captura("GuiaMesa"+i);
            AccionSapo(CerrarPuntos.center,true,true,false);
            Ver(!puntosAbiertos && fichaSapo.gameObject.activeSelf && zoomAnterior==zoom &&
                court.cam.transform.position==antes && faseSapo==FaseSapo.Listo,"Volver a la raya sin lanzar");
            if(i==0){
                AccionSapo(PauseButton.center,true,true,false);
                Ver(paused,"Pausa en gira");
                SalirDelDuelo();
                Ver(!paused && mode==Mode.Viaje && Libreta.jugadas[i]==0,"Sin pagar al abandonar");
                AccionViaje(SalidaViaje.center,true);
                revelar=0;
            }
            for(int k=0;k<12*Pasaporte.Rondas(i);k++){
                Ver(turn==(k/6)%2 && round==1+k/12,"Seis tiros por turno");
                if(turn==0){
                    power=.65f;target=Argolla.ApuntarJugador(0,power,0,true,tipoMesa);SoltarArgolla();
                }else{
                    if(i==0)target=new Vector2(1.24f,-1.2f);
                    elapsed=1;AccionSapo(default,false,false,false);
                }
                for(int j=0;j<4000 && faseSapo==FaseSapo.Vuelo;j++)AccionSapo(default,false,false,false);
                Ver(faseSapo==FaseSapo.Resultado,"Impacto en gira");
                if(k==5){
                    int total=points[0];
                    AccionSapo(AbrirPuntos.center,true,true,false);
                    elapsed=2;
                    yield return Captura("GuiaTanda"+i);
                    Ver(puntosAbiertos && tanda.Completa && turn==0 && points[0]==total,"Revisar seis sin cobrar");
                    AccionSapo(CerrarPuntos.center,true,true,false);
                }
                elapsed=2;AccionSapo(default,false,false,false);
            }
            Ver(faseSapo==FaseSapo.Final && Libreta.jugadas[i]==1 && Libreta.marcas[i]==points[0],"Registrar visita");
            if(i==0)Ver(selloNuevo && Libreta.Sellos==1,"Primer sello");
            yield return Captura("Sello"+i);
            if(selloNuevo)yield return EnsayoRecuerdo();
            if(i==2){
                AccionSapo(RepetirCiudad.center,true,true,false);
                Ver(round==1 && !selloNuevo,"Revancha de viaje");
                SalirDelDuelo();
            }else AccionSapo(SiguienteEscala.center,true,true,false);
        }
        var marcasSapo=JsonUtility.ToJson(liga.pasaporte);
        AccionViaje(JuegoGira(0).center,true);
        for(int i=0;i<3;i++){
            AccionViaje(EscalaViaje(i).center,true);
            while(llegadaViaje>0)yield return null;
            Ver(viajeTejo && escalaViaje==i && modoMusica(i),"Cambiar a tejo con su música");
            yield return Captura("GiraTejo"+i);
            yield return EnsayoRecuerdo();
            AccionViaje(SalidaViaje.center,true);
            Ver(mode==Mode.Presentacion && !Dos && !enLiga,"Duelo de tejo de viaje");
            SalirTarima();
            yield return new WaitForSeconds(.4f);
            yield return Captura("TejoViaje"+i);
            if(i==0){
                SalirDelDuelo();
                Ver(mode==Mode.Viaje && Libreta.jugadas[0]==0,"Abandono sin marca");
                AccionViaje(SalidaViaje.center,true);SalirTarima();
            }
            while(revelar>0)yield return null;
            for(int k=0;k<10;k++){
                Ver(turn==k%2 && round==k/2+1,"Alternancia en gira");
                if(turn==0){
                    Ver(mode==Mode.Ready,"Turno humano");
                    power=.68f;target=Tiro.Apuntar(0,power);
                    PositionDisc();Fire();
                }else{
                    Ver(mode==Mode.RivalAim,"Turno CPU");
                    if(i==0 && k==1){
                        elapsed=Rivales.Ritmo[Rival]*.32f;
                        yield return Captura("AnimoTejo");
                    }
                    elapsed=3;yield return null;
                }
                for(int j=0;mode==Mode.Flying && j<3000;j++)Simulate();
                Ver(mode==Mode.Impact,"Impacto de tejo en viaje");
                if(i==0 && k==0){elapsed=.31f;yield return Captura("GradaViaje");}
                elapsed=2;yield return null;
            }
            Ver(mode==Mode.Festejo && Libreta.jugadas[i]==1 && Libreta.marcas[i]==points[0],"Fin del duelo de tejo");
            SalirTarima();
            yield return Captura("PremioViaje"+i);
            if(selloNuevo)yield return EnsayoRecuerdo();
            if(i==0){
                AccionResultadoViaje(RepetirCiudad.center,true);
                SalirTarima();
                Ver(round==1 && !selloNuevo,"Revancha de tejo");
                SalirDelDuelo();
            }else AccionResultadoViaje(SiguienteEscala.center,true);
        }
        Ver(!EnGira && mode==Mode.Ciudad && !mapaSapo && marcasSapo==JsonUtility.ToJson(liga.pasaporte),"Salir en la tercera ciudad");
        mapaSapo=eleccion;
        AccionCiudad(PieCali(1).center,true);
        AccionCiudad(FilaMenu(Pasaporte.Posicion(0)).center,true);
        AccionViaje(SalidaViaje.center,true);
        AccionViaje(RegresarCali.center,true);
        Ver(!EnGira && !enLiga && mode==Mode.Ciudad && mapaSapo==eleccion && zona==origen && tipoMesa==mueble &&
            Rival==contrario && rondasSapo==rondas && JsonUtility.ToJson(ligaSapo)==sapo,"Restituir Cali sin tocar las copas");
        Ver(LigaSiloe.Leer(JsonUtility.ToJson(liga)).pasaporte.Sellos==Libreta.Sellos,"Recargar sellos");
        liga=perfil;
        revelar=0;
        Debug.Log("Gira jugable OK · tres ciudades, 60 argollas, 30 tejos, pausa, sellos y regreso a Cali");
    }
    IEnumerator EnsayoParques(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception(caso);}
        var original=JsonUtility.ToJson(liga);
        for(int local=1;local>=0;local--){
            AccionPatio(AccesoJuego(4).center,true,true,false);
            while(EnMovimiento)yield return null;
            if(local==1){
                AccionPatio(EntrenarBillar.center,true,true,false);
                Ver(mode==Mode.Parques && leccionParques,"Entrar al ensayo desde la mesa");
                AccionParques(SalirEnsayo.center,true);
                Ver(mode==Mode.Patio && !EnDetalle,"Salir del ensayo");
                AccionPatio(AccesoJuego(4).center,true,true,false);
                while(EnMovimiento)yield return null;
            }
            Ver(lugar==EstacionesPatio.Lugar.Parques && placaParques.activeInHierarchy && !piezas.muestra.activeInHierarchy,"Mueble de parqués");
            if(local==1)AccionPatio(ElegirDos.center,true,true,false);
            if(local==1)yield return Captura("MesaParques");
            else{
                int antes=Rival;
                AccionPatio(SegundoActor.center,true,true,false);
                Ver(Rival!=antes && Rival!=jugador && liga.Disponible(Rival),"Cambiar rival de parqués");
                yield return Captura("EstiloParques");
            }
            AccionPatio(PlayButton.center,true,true,false);
            if(local==1){
                IniciarParques(311);
                TocarRelevo();
                Ver(parques.Lanzar(4,4),"Liberar las dos fichas");
                AccionParques(DadoParques(0).center,true);
                var una=CentroPeon(0,0,out _);
                var otra=CentroPeon(0,1,out _);
                Ver(una!=otra && MetaPeon(0)==MetaPeon(1),"Dos fichas en una casilla");
                AccionParques(MetaPeon(1),true);
                Ver(parques.Usados==0,"Pedir elección si comparten destino");
                yield return Captura("DosPeones");
                AccionParques(otra,true);
                Ver(animado==1 && parques.Avance(0,1)==4 && parques.Avance(0,0)==0,"Elegir segunda ficha superpuesta");
                AnimarParques(1);
                yield return Captura("PasosParques");
                AccionParques(MetaPeon(1),true);
                Ver(parques.Avance(0,1)==8 && parques.Usados==3,"Mover directamente al destino");
                Debug.Log("Peones OK · ficha superpuesta, destino compartido y movimiento directo");
            }
            IniciarParques(311+local);
            Ver(mode==Mode.Parques && entregar==(local==1),"Abrir parqués");
            int cambios=0,acciones=0,pares=0,capturas=0;
            bool planVisto=false;
            bool gestoVisto=false;
            while(!cierreParques && acciones<1200){
                if(entregar){if(local==1 && cambios==1)yield return Captura("RelevoParques");TocarRelevo();cambios++;}
                if(pausaParques>0){
                    bool tirar=leyendoDados;
                    AnimarParques(1);
                    if(tirar && parques.Pares)pares++;
                    if(!planVisto && tirar && !Humano){
                        planVisto=true;
                        yield return Captura("PlanParques");
                    }
                    acciones++;continue;
                }
                if(local==1 && acciones==0)yield return Captura("TirarParques");
                if(!Humano)AccionParques(default,false);
                else if(parques.Estado==Parques.Fase.Tirar)AccionParques(LanzarDados.center,true);
                else{
                    int d=parques.Elegir(out int ficha);
                    AccionParques(DadoParques(d).center,true);
                    Ver(dadoActivo==d,"Elegir dado");
                    if(local==1 && acciones==3)yield return Captura("ElegirParques");
                    if(local==0 && parques.Tiradas>=12 && parques.Tiradas<17 && parques.Usados==0)yield return Captura("MitadParques");
                    AccionParques(FichaParques(ficha).center,true);
                }
                if(animado>=0)capturas+=parques.Capturas;
                if(!gestoVisto && animado>=0 && (parques.Corono || parques.Capturas>0)){
                    Ver(mesaAnimo[turn==0?jugador:Rival]==Animo.Aplauso,"Festejo en parqués");
                    yield return new WaitForSeconds(.32f);
                    yield return Captura("AnimoParques"+local);
                    gestoVisto=true;
                }
                Ver(pausaParques>0,"El control responde");
                acciones++;
            }
            Ver(pares==balance[0].pares+balance[1].pares && capturas==balance[0].capturas+balance[1].capturas,"Pares y capturas por partida");
            Ver(gestoVisto && cierreParques && parques.EnMeta(parques.Ganador)==2,"Fin de parqués");
            if(local==1){
                Ver(serieLocal.Total==1 && (parques.Ganador==0?serieLocal.uno:serieLocal.dos)==1,"Ganador de serie de parqués");
                Ver(cambios>1 && original==JsonUtility.ToJson(liga),"Dos jugadores sin premios");
                yield return Captura("FinLocalParques");
            }else{
                Ver((Local.jugados&16)!=0 && pago.monedas>0,"Premio de parqués");
                yield return Captura("FinParques");
            }
            AccionParques(PlayButton.center,true);
            Ver(balance[0].pares+balance[1].pares+balance[0].capturas+balance[1].capturas==0,"Limpiar resumen del parqués");
            Ver(parques.Tiradas==0 && !cierreParques && turn==0 && serieLocal.Total==local,"Revancha de parqués");
            Patio();
            Ver(!placaParques.activeInHierarchy && piezas.muestra.activeInHierarchy,"Recoger parqués");
        }
        Debug.Log("Parqués jugable OK · cambio, decisiones, CPU, fin, pago y revancha");
    }
    IEnumerator EnsayoBalanceSapo(){
        void Ver(bool ok,string mensaje){if(!ok)throw new System.Exception("Resumen · "+mensaje);}
        int anterior=Rival,previas=rondasSapo;
        var mueble=tipoMesa;
        Rival=10;
        Visitar(EstacionesPatio.Lugar.Sapo);
        while(EnMovimiento)yield return null;
        AccionPatio(SelectorMesa((int)MesaSapo.Alameda).center,true,true,false);
        AccionPatio(DuracionSapo(1).center,true,true,false);
        AccionPatio(PlayButton.center,true,true,false);
        Ver(mode==Mode.Sapo && tipoMesa==MesaSapo.Alameda && rondasSapo==5 && !Dos,"Preparación vs. CPU");
        int[] aciertos={0,0},bocas={0,0};
        for(int i=0;i<60;i++){
            if(turn==0){
                power=.65f;
                target=i%6==0?Argolla.FiguraEn(tipoMesa,0).objetivo:Argolla.Hueco(i%6,tipoMesa);
                SoltarArgolla();
            }else{
                Ver(faseSapo==FaseSapo.Rival && IntencionSapo.Length>0,"Plan de lanzamiento");
                if(i==6){
                    Ver(!AcelerarSapo.Overlaps(HelpButton) && !AcelerarSapo.Overlaps(PauseButton),"Acelerador sin solapes");
                    bool guia=guiaSapo,velocidad=rapidoSapo;
                    AccionSapo(AcelerarSapo.center,true,true,false);
                    Ver(guiaSapo==guia && rapidoSapo!=velocidad,"Acelerar al rival sin cambiar la ayuda");
                    AccionSapo(AcelerarSapo.center,true,true,false);
                    yield return Captura("PlanSapo");
                }
                elapsed=2;AccionSapo(default,false,false,false);
            }
            for(int k=0;k<3500 && faseSapo==FaseSapo.Vuelo;k++)AccionSapo(default,false,false,false);
            Ver(faseSapo==FaseSapo.Resultado,"Fin del tiro");
            if(tanda.Completa){
                for(int k=0;k<6;k++){
                    switch(tanda[k].puntos){
                        case 0:break;
                        case 50:case 80:aciertos[turn]++;bocas[turn]++;break;
                        default:aciertos[turn]++;break;
                    }
                }
                Ver(balance[turn].aciertos==aciertos[turn] && balance[turn].bocas==bocas[turn],"Acumulado por turno");
            }
            elapsed=2;AccionSapo(default,false,false,false);
        }
        Ver(faseSapo==FaseSapo.Final && balance[0].bocas>=5 && pago.monedas>0,"Resumen de cinco rondas");
        yield return Captura("FinLibreSapo");
        AccionSapo(PlayButton.center,true,true,false);
        Ver(round==1 && balance[0].aciertos+balance[1].aciertos==0,"Reiniciar marcadores");
        Rival=anterior;rondasSapo=previas;tipoMesa=mueble;piezas.ElegirMesa(mueble);
        Patio();
        Debug.Log("Balances OK · 60 argollas, carambolas, pares y capturas en duelo libre");
    }
    IEnumerator EnsayoReglasIndividuales(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Mesa individual · "+caso);}
        bool horizontal=Screen.width>Screen.height;
        Patio();
        if(!horizontal)AccionPatio(AccesoJuego(2).center,true,true,false);
        while(EnMovimiento)yield return null;
        for(int r=0;r<3;r++){
            if(horizontal){
                reglaMesa=(Domino.Regla)r;
                JugarDomino();
                Ver(DominoAncho,"mesa horizontal");
            }else{
                AccionPatio(BarrioMesa(r).center,true,true,false);
                Ver((int)reglaMesa==r,"selector");
                yield return Captura("ReglaDomino"+r);
                AccionPatio(PlayButton.center,true,true,false);
            }
            Ver(mode==Mode.Domino && (int)domino.Modo==r,"abrir");
            AccionDomino(PausaMesa.center,true);
            AccionPausa(BotonReglas.center,true,false);
            yield return Captura("AyudaDomino"+r);
            AccionPausa(FinPractica.center,true,false);
            var regla=domino.Modo;
            domino=new Domino(4,2,0,regla);
            reparto=-100;
            yield return Captura("SalidaDomino"+r);
            GestoDomino(LugarFicha(0).center,true,true,false);
            GestoDomino(Vector2.zero,false,false,true);
            Ver(!sujetandoFicha && elegida<0 && domino.Mesa.Count==0,"cancelar arrastre");
            GestoDomino(LugarFicha(0).center,true,true,false);
            GestoDomino(PanoDomino.center,false,true,false);
            Ver(arrastrandoFicha,"levantar ficha");
            InterrumpirGesto();
            GestoDomino(PanoDomino.center,false,false,true);
            Ver(!sujetandoFicha && !arrastrandoFicha && domino.Mesa.Count==0,"interrumpir sin soltar");
            int paso=0;
            bool foto=false,bono=false;
            while(domino.Estado==Domino.Fin.EnJuego){
                Ver(++paso<85,"partida atascada");
                if(domino.Turno==1){esperaCPU=0;AccionDomino(default,false);continue;}
                int i=domino.Elegir(out bool izq);
                if(i<0){AccionDomino(CentroMesa.center,true);continue;}
                while(i/porPagina!=pagina)AccionDomino(Pagina(i/porPagina>pagina?1:-1).center,true);
                GestoDomino(LugarFicha(i).center,true,true,false);
                GestoDomino(LugarFicha(i).center,false,false,true);
                int n=domino.Mesa.Count;
                golpeFicha=-1;
                if(!foto && n>=7){foto=true;yield return Captura("PartidaDomino"+r);}
                if(!bono && n>0 && domino.Premiar(i,izq)>0){bono=true;yield return Captura("BonoDomino");}
                var destino=n==0?CentroMesa.center:PuntaMesa(izq).center;
                if(n>1 && n%2==0)destino=PosicionMesa(izq?0:n-1,out _,out _,out _);
                if(n%2==0){
                    GestoDomino(LugarFicha(i).center,true,true,false);
                    if(n==0)destino=PanoDomino.center;
                    GestoDomino(destino,false,true,false);
                    GestoDomino(destino,false,false,true);
                }else{
                    GestoDomino(destino,true,true,false);
                }
                Ver(domino.Mesa.Count==n+1,$"pegar en la mesa · {r} / {n} / {i} / {izq} / {elegida} / {destino}");
            }
            yield return Captura("FinalDomino"+r);
            yield return EnsayoConteo("CuentaDomino"+r);
            AccionDomino(PlayButton.center,true);
            Ver(domino.Modo==regla && domino.Anotados(0)==0 && domino.Anotados(1)==0,"revancha");
            if(horizontal)continue;
            Patio();
            AccionPatio(AccesoJuego(2).center,true,true,false);
            while(EnMovimiento)yield return null;
        }
        if(horizontal){modalidadMesa=1;JugarDomino();}
        else{
            AccionPatio(ModalidadMesa(1).center,true,true,false);
            AccionPatio(PlayButton.center,true,true,false);
        }
        Ver(!domino.Cincos && domino.Jugadores==4,"parejas");
        yield return ProbarTrazado();
        Debug.Log("Selector de dominó OK · tres reglas, puntas, pausa, conteo y revancha");
    }
    IEnumerator EnsayoBillar(){
        void Ver(bool ok,string mensaje){if(!ok)throw new System.Exception(mensaje);}
        void Tocar(Vector2 p){AccionBillar(p,true,true,false);AccionBillar(p,false,false,true);}
        string perfil=JsonUtility.ToJson(liga);
        AccionPatio(AccesoJuego(3).center,true,true,false);
        while(EnMovimiento)yield return null;
        Ver(lugar==EstacionesPatio.Lugar.Billar && !piezas.domino.activeSelf,"Estación de billar");
        for(int i=2;i>=0;i--){
            Ver(!OpcionSalon(i).Overlaps(EntrenarBillar),"Selector fuera del botón de práctica");
            AccionPatio(OpcionSalon(i).center,true,true,false);
            Ver(barrioBillar==i,"Cambiar salón");
        }
        yield return Captura("MesaBillar");
        AccionPatio(EntrenarBillar.center,true,true,false);
        Ver(leccionBillar && !entregar,"Entrar en práctica de billar");
        yield return Captura("LeccionBillar");
        var original=dirBillar;
        float potencia=fuerzaBillar;
        var rueda=RuedaBillar.center;
        AccionBillar(rueda,true,true,false);
        AccionBillar(rueda+Vector2.right*10,false,true,false);
        Ver(Mathf.Abs(Vector2.Angle(original,dirBillar)-.18f)<.008f,"Precisión de rueda");
        AccionBillar(rueda,false,false,true);
        Ver(Vector2.Angle(original,dirBillar)<.03f,"Afinar en ambos sentidos");
        CalcularGuia();
        Ver(previa.Trazo[1].bola==2 && !carambola.Rodando && carambola.Golpes==0,"Guía de la roja sin lanzar");
        var boton=CabezaTaco;
        Tocar(boton);
        Ver(faseBillar==FaseBillar.Apuntar,"Toque sin arrastre");
        var carga=boton+Vector2.up*AlturaTaco*.62f;
        for(int k=0;k<3;k++){
            AccionBillar(boton,true,true,false);
            Ver(faseBillar==FaseBillar.Apuntar,"Esperar a soltar el taco");
            AccionBillar(carga,false,true,false);
            Ver(Mathf.Abs(fuerzaBillar-.62f)<.001f && Cargado,"Jalar el taco");
            if(k==0)AccionBillar(boton,false,false,true);
            if(k==1)AccionBillar(carga+Vector2.right*104,false,true,false);
            if(k==2)InterrumpirGesto();
            AccionBillar(carga,false,false,true);
            Ver(fuerzaBillar==potencia && !potenciaBillar && faseBillar==FaseBillar.Apuntar,"Cancelar taco sin lanzamiento");
        }
        AccionBillar(boton,true,true,false);
        AccionBillar(boton+Vector2.up*(AlturaTaco+14),false,true,false);
        Ver(Cargado && fuerzaBillar==1,"Fuerza máxima sin salir de pantalla");
        AccionBillar(boton+Vector2.up*4,false,false,true);
        Ver(faseBillar==FaseBillar.Apuntar && fuerzaBillar==potencia,"Soltar por debajo del umbral");
        Tocar(BlancoLeccion+Vector2.right*6);
        CalcularGuia();
        Ver(previa.Trazo[1].banda==1,"Primera banda de la lección");
        var contacto=previa.Trazo[1].centro;
        AccionBillar(boton,true,true,false);
        var soltar=boton+Vector2.up*AlturaTaco*.89f;
        AccionBillar(soltar,false,true,false);
        Ver(Mathf.Abs(fuerzaBillar-.91f)<.001f,"Ayuda al 91 %");
        CalcularGuia();
        contacto=previa.Trazo[1].centro;
        // El reproductor no tiene un dedo físico durante los dos frames de captura.
        enabled=false;
        yield return Captura("CargarBillar");
        enabled=true;
        AccionBillar(soltar,false,false,true);
        for(int k=0;k<8;k++)ResolverBillar(.05f);
        yield return Captura("SubidaTaco");
        for(int j=0;j<310 && faseBillar!=FaseBillar.Final;j++)ResolverBillar(.05f);
        Ver(court.cam.orthographic==desdeArriba,"Conservar la cámara de salida");
        Ver(faseBillar==FaseBillar.Final && points[0]==1 && perfil==JsonUtility.ToJson(liga),"Práctica de carambola sin premio");
        Ver(trazo[1].centro==contacto && trazo[1].banda==1,"Coincide el rebote real");
        Debug.Log("Taco OK · rueda, carga, cancelación y primer rebote");
        yield return Captura("PracticaBillar");
        Tocar(RegresarPracticaMesa.center);
        AccionPatio(AccesoJuego(3).center,true,true,false);
        while(EnMovimiento)yield return null;
        AccionPatio(ElegirDos.center,true,true,false);
        AccionPatio(PlayButton.center,true,true,false);
        for(int i=0;i<10;i++){
            Ver(mode==Mode.Billar && faseBillar==FaseBillar.Apuntar && entregar && turn==i%2 && round==1+i/2,"Turnos de billar");
            if(i==1)yield return Captura("RelevoBillar");
            TocarRelevo();
            if(i==0){
                if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soloBillar")>=0)
                    yield return CompararCamarasBillar();
                if(VistaTaco)Tocar(CambiarVista.center);
                float a=Mathf.Deg2Rad;
                Tocar(PosBillar(carambola.p[0]+new Vector2(Mathf.Sin(a),Mathf.Cos(a))));
                Tocar(AjustarBillar(1).center);
                Tocar(AjustarBillar(-1).center);
                Ver(Mathf.Abs(dirBillar.x-Mathf.Sin(a))<.0001f,"Ajuste fino");
                yield return Captura("ApuntarBillar");
            }
            SoltarEnsayo(i==0?.91f:.84f);
            for(int j=0;j<260 && faseBillar!=FaseBillar.Resultado;j++){
                ResolverBillar(.05f);
                if(i==0 && j==12)yield return Captura("JuegoBillar");
            }
            Ver(faseBillar==FaseBillar.Resultado && !carambola.Rodando,"Reposo de billar");
            if(i==0){
                Ver(points[0]==1 && carambola.Bandas>=3,"Punto de tres bandas");
                Ver(mesaAnimo[jugador]==Animo.Aplauso && mesaAnimo[Rival]==Animo.Susto,"Reacción en billar");
                yield return new WaitForSeconds(.31f);
                preferenciasVista|=8;
                ResolverBillar(6);
                Ver(EsperarBillar && turn==0,"Esperar al lector de billar");
                yield return Captura("PuntoBillar");
            }
            if(i<=2){
                int ahora=points[turn],tirador=turn;
                var origen=carambola.p[turn];
                Tocar(BotonRecorrido.center);
                ResolverBillar(2);
                Ver(mirandoBillar && turn==tirador && faseBillar==FaseBillar.Resultado && trazo.Cuenta>=2,"Consultar trazado");
                yield return Captura("RecorridoBillar"+i);
                Tocar(BotonRecorrido.center);
                Ver(!mirandoBillar && carambola.p[tirador]==origen && points[tirador]==ahora,"Mismas posiciones y marcador");
                if(i==0){
                    Ver(EsperarBillar && turn==0,"La pausa sobrevive al trazado");
                    Tocar(SeguirBillar.center);
                    Ver(turn==1 && entregar && points[0]==1,"Seguir tras leer la carambola");
                    preferenciasVista&=~8;
                    Debug.Log("Pausa de billar OK · recorrido, lectura y relevo");
                }
            }else ResolverBillar(2);
        }
        Ver(faseBillar==FaseBillar.Final && perfil==JsonUtility.ToJson(liga),"Fin del billar local");
        Ver(serieLocal.Total==1 && !serieLocal.abierta,"Una partida de billar");
        yield return Captura("ResultadoBillar");
        Tocar(PlayButton.center);
        Ver(round==1 && turn==0 && points[0]+points[1]==0 && entregar,"Revancha de billar");
        Patio();
        desdeArriba=false;DatosLocales.SetInt(PreferenciaTaco,0);
        Visitar(EstacionesPatio.Lugar.Billar);
        while(EnMovimiento)yield return null;
        AccionPatio(PlayButton.center,true,true,false);
        Ver(!Dos && !entregar && serieLocal.Total==0 && !serieLocal.abierta,"Billar CPU");
        int[] ambas={0,0},bandas={0,0};
        for(int i=0;i<10;i++){
            if(turn==0)SoltarEnsayo(.84f);
            else{
                if(i==1)yield return Captura("PlanBillar");
                esperaBillar=1.1f;
                for(int j=0;j<24 && faseBillar==FaseBillar.Apuntar;j++)PensarBillar();
            }
            for(int j=0;j<280 && faseBillar!=FaseBillar.Resultado;j++)ResolverBillar(.05f);
            Ver(faseBillar==FaseBillar.Resultado,"CPU billar");
            if(carambola.Tocadas==2)ambas[turn]++;
            if(carambola.Bandas>=3)bandas[turn]++;
            Ver(ambas[turn]==balance[turn].dosBolas && bandas[turn]==balance[turn].bandas,"Bandas y bolas por tirador");
            ResolverBillar(2);
        }
        Ver(faseBillar==FaseBillar.Final && (Local.jugados&8)!=0 && pago.monedas>0,"Premio de billar");
        yield return Captura("FinBillar");
        Patio();
        Ver(piezas.domino.activeSelf,"Reponer dominó tras el billar");
        Debug.Log("Billar jugable OK · carambola, dos jugadores, revancha, CPU y recompensa");
    }
    IEnumerator EnsayoConteo(string vista){
        var original=domino;
        var perfil=JsonUtility.ToJson(liga);
        int a=domino.PuntosEquipo(0),b=domino.PuntosEquipo(1);
        var tabla=EsSala?TablaSala:null;
        AccionDomino(VerCuenta.center,true);
        if(!contandoMesa || domino.Estado==Domino.Fin.EnJuego)throw new System.Exception("Abrir conteo final");
        yield return Captura(vista);
        AccionDomino(CerrarCuenta.center,true);
        if(contandoMesa || original!=domino || domino.PuntosEquipo(0)!=a || domino.PuntosEquipo(1)!=b ||
            (EsSala && tabla!=TablaSala) || perfil!=JsonUtility.ToJson(liga))throw new System.Exception("Cerrar conteo sin alterar la mano");
        Debug.Log("Conteo OK · "+vista+" "+domino.Estado);
    }
    void TocarRelevo(){
        AccionCambio(RecibirCelular.center,true,true,false);
        if(!entregar || !recibiendo)throw new System.Exception("Respetar el relevo hasta soltar");
        AccionCambio(RecibirCelular.center,false,false,true);
        if(entregar || recibiendo || manoOculta)throw new System.Exception("Recibir con un toque completo");
    }
    IEnumerator EnsayoSala(){
        void Ver(bool ok,string mensaje){if(!ok)throw new System.Exception(mensaje);}
        string perfil=JsonUtility.ToJson(liga);
        Visitar(EstacionesPatio.Lugar.Domino);
        while(EnMovimiento)yield return null;
        AccionPatio(ModalidadMesa(3).center,true,true,false);
        yield return Captura("AbrirSala");
        AccionPatio(PlayButton.center,true,true,false);
        for(int m=0;m<2;m++){
            Ver(EsSala && sala!=null && sala.Ronda==m+1 && entregar && turn==m,"Inicio sala");
            bool recibir=true;
            for(int k=0;k<120 && domino.Estado==Domino.Fin.EnJuego;k++){
                Ver(mesaAnimo[jugador]==Animo.Quieto && mesaAnimo[Rival]==Animo.Quieto,"Sin señales en local");
                Ver(turn==domino.Turno && recibir==entregar && ManoVisible.Count==puestos[turn].Ver().mano.Length,"Privacidad del turno");
                if(entregar){
                    if(m==1 && k==0)yield return Captura("PasarSala");
                    if(m==0 && k==0){
                        var boton=RecibirCelular.center;
                        AccionCambio(boton,false,false,true);
                        Ver(entregar,"Soltar sin tocar");
                        AccionCambio(boton,true,true,false);
                        AccionCambio(Vector2.zero,false,true,false);
                        AccionCambio(boton,false,false,true);
                        Ver(entregar && !recibiendo,"Cancelar al arrastrar");
                        AccionCambio(boton,true,true,false);
                        OnApplicationFocus(false);OnApplicationFocus(true);
                        AccionCambio(boton,false,false,true);
                        Ver(entregar && !recibiendo,"Interrumpir el toque");
                    }
                    TocarRelevo();
                }
                if(m==0 && k==1){
                    OnApplicationPause(true);OnApplicationPause(false);
                    Ver(entregar && manoOculta,"Ocultar las fichas al salir de la app");
                    yield return Captura("ManoOculta");
                    TocarRelevo();
                    int version=sala.Version;
                    AccionDomino(PausaMesa.center,true);
                    Ver(paused && entregar && manoOculta,"Privacidad en pausa");
                    AccionPausa(BotonReglas.center,true,false);
                    AccionPausa(FinPractica.center,true,false);
                    Ver(!paused && entregar && manoOculta && sala.Version==version,"Volver de las reglas sin descubrir fichas");
                    Debug.Log("Relevo OK · arrastre, foco, suspensión, pausa y reglas sin revelar fichas");
                    TocarRelevo();
                    OnApplicationFocus(false);OnApplicationFocus(true);
                    Ver(entregar && serieLocal.Total==0 && turn==domino.Turno,"Privacidad al perder el foco");
                    TocarRelevo();
                    yield return Captura("SegundoSala");
                }
                int id=sala.Version;
                int anterior=turn;
                int i=domino.Elegir(out bool izq);
                if(i<0)AccionDomino(CentroMesa.center,true);
                else{
                    for(int x=0;x<4 && pagina!=i/7;x++)AccionDomino(Pagina(i/7>pagina?1:-1).center,true);
                    AccionDomino(LugarFicha(i).center,true);
                    AccionDomino(domino.Mesa.Count==0?CentroMesa.center:Extremo(izq).center,true);
                }
                Ver(sala.Version==id+1,"Movimiento de la sala");
                recibir=turn!=anterior;
            }
            Ver(domino.Estado!=Domino.Fin.EnJuego && !entregar && sala.Puntos(0)+sala.Puntos(1)>=2*(m+1),"Fin de sala");
            yield return EnsayoConteo("SumaSala"+m);
            if(m==0)AccionDomino(PlayButton.center,true);
        }
        yield return Captura("TablaSala");
        AccionDomino(BackButton.center,true);
        Ver(sala==null && !EsSala && !entregar && perfil==JsonUtility.ToJson(liga),"Restaurar tras sala");
        Debug.Log("Sala jugable OK · dos clientes, manos privadas, cambio, revancha y tabla");
    }
    IEnumerator EnsayoOtrosRetos(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Reto de mesa · "+caso);}
        void Tocar(Rect r)=>AccionRetos(r.center,true,true,false);
        string original=JsonUtility.ToJson(liga);
        for(int juego=3;juego<=4;juego++){
            AccionPatio(EntradaRetos.center,true,true,false);
            Tocar(CambiarReto(juego));
            yield return Captura("CrearReto"+juego);
            Tocar(CrearPostal);
            int clave=semillaReto,primeraMarca=0;
            for(int vuelta=0;vuelta<3;vuelta++){
                Ver(retoIndividual && !Dos && clave==semillaReto && aceptado==(vuelta>0) && marcaPropia==(vuelta==2),"Entrar y repetir");
                if(juego==3){
                    Ver(mode==Mode.Billar && !leccionBillar && round==1,"Abrir billar");
                    if(vuelta==0)yield return Captura("TiroPostal3");
                    for(int i=0;i<5;i++){
                        Ver(round==i+1 && turn==0 && faseBillar==FaseBillar.Apuntar,"Solo juega la blanca");
                        SoltarEnsayo(.84f);
                        for(int t=0;t<360 && faseBillar!=FaseBillar.Resultado;t++)ResolverBillar(.05f);
                        Ver(faseBillar==FaseBillar.Resultado,"Descanso de las bolas");
                        ResolverBillar(2);
                    }
                    Ver(faseBillar==FaseBillar.Final && marcaReto==points[0],"Resultado de billar");
                }else{
                    Ver(mode==Mode.Parques && !leccionParques && parques.Tiradas==0,"Abrir parqués");
                    if(vuelta==0)yield return Captura("TiroPostal4");
                    for(int k=0;k<1200 && !cierreParques;k++){
                        if(pausaParques>0)AnimarParques(1);
                        else if(!Humano)AccionParques(default,false);
                        else if(parques.Estado==Parques.Fase.Tirar)AccionParques(LanzarDados.center,true);
                        else{
                            int d=parques.Elegir(out int f);
                            AccionParques(DadoParques(d).center,true);
                            AccionParques(FichaParques(f).center,true);
                        }
                    }
                    Ver(cierreParques && marcaReto==parques.Ventaja,"Resultado de parqués");
                }
                if(vuelta==2){
                    Ver(marcaReto==primeraMarca && mejorMarca==primeraMarca && visita.Codigo()==ultimaPostal,"Misma marca de mesa sin teclado");
                    AccionFinReto(CerrarPostal.center,true);
                    break;
                }
                if(vuelta==1){
                    Ver(primeraMarca==marcaReto && marcaReto==visita.marca,"Repetición idéntica");
                    yield return Captura("MarcaPostal"+juego);
                    if(juego==3)AccionBillar(RepetirPostal.center,true,true,false);
                    else AccionParques(RepetirPostal.center,true);
                    Ver(juego==3?round==1:parques.Tiradas==0,"Revancha de mesa");
                    SalirDelDuelo();
                    Tocar(RecordarPostal);
                    Tocar(MejorarPostal);
                    continue;
                }
                primeraMarca=marcaReto;
                if(juego==3)AccionBillar(MostrarPostal.center,true,true,false);
                else AccionParques(MostrarPostal.center,true);
                Ver(hoja==Hoja.Codigo && !retoIndividual,"Código propio");
                Tocar(OtraPostal);
                Tocar(RecibirPostal);
                foreach(char c in ultimaPostal)Tocar(TeclaPostal(c=='0'?10:c-'1'));
                Tocar(BotonPostal);
                Ver(EnVisita && visita.juego==juego && visita.semilla==clave,"Visita a mesa");
                yield return EnsayoVistaVisita(juego);
                Tocar(BotonPostal);
            }
            Tocar(OtraPostal);
        }
        Ver(mode==Mode.Patio && original==JsonUtility.ToJson(liga),"Sin cambio de perfil");
        for(int i=0;i<5;i++)Ver(Invitacion.Leer(postales[i],out var postal) && postal.juego==i,"Código por juego");
        ElegirPostal(2);
        Debug.Log("Cinco retos OK · billar y parqués repetibles sin premios y un código por juego");
    }
    IEnumerator EnsayoMejorMarca(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Marca anterior · "+caso);}
        void Tocar(Rect r)=>AccionRetos(r.center,true,true,false);
        var otros=(string[])postales.Clone();
        var perfil=JsonUtility.ToJson(liga);
        var sapo=JsonUtility.ToJson(ligaSapo);
        var casa=decorado;
        AccionPatio(EntradaRetos.center,true,true,false);
        Tocar(CambiarReto(0));Tocar(RecordarPostal);
        Ver(hoja==Hoja.Codigo && Invitacion.Leer(ultimaPostal,out _),"Recargar");
        Tocar(MejorarPostal);
        int anterior=visita.marca,clave=semillaReto;
        Ver(marcaPropia && aceptado && tipoMesa==muebleAnterior && canchaLibre==1,"Barrio de la postal");
        for(int j=0;j<2;j++){
            for(int i=0;i<5;i++){
                Ver(mode==Mode.Ready && round==i+1,"Tiro del desafío");
                power=j==0?.68f:.88f;
                target=Tiro.Apuntar(0,power);
                PositionDisc();Fire();
                for(int k=0;k<3000 && mode==Mode.Flying;k++)Simulate();
                Ver(mode==Mode.Impact,"Colisión");
                elapsed=2;yield return null;
            }
            Ver(mode==Mode.Finished && visita.marca==anterior && semillaReto==clave,"Meta constante en la partida");
            if(j==0){
                Ver(marcaReto>anterior && mejorMarca==marcaReto && ultimaPostal!=otros[0],"Mejora");
                anterior=marcaReto;
                yield return Captura("SubirMarca");
                AccionFinReto(RepetirPostal.center,true);
            }else{
                Ver(marcaReto<anterior && mejorMarca==anterior && visita.Codigo()==ultimaPostal,"Conservar el máximo");
                yield return Captura("ConservarMarca");
                AccionFinReto(MostrarPostal.center,true);
            }
        }
        string codigo=ultimaPostal;
        Ver(hoja==Hoja.Codigo && DatosLocales.GetString(clavesPostal[0])==codigo && notaPostal=="","Sin copiar");
        yield return Captura("RepetirCodigo");
        Tocar(MejorarPostal);SalirDelDuelo();
        Ver(hoja==Hoja.Retos && ultimaPostal==codigo,"Salir de revancha");
        Tocar(LugarReto(2));Tocar(CrearPostal);
        Ver(!aceptado && !marcaPropia && canchaLibre==2,"Crear otra prueba");
        SalirDelDuelo();
        Ver(ultimaPostal==codigo,"Solo guardar al terminar");
        for(int i=1;i<5;i++)Ver(DatosLocales.GetString(clavesPostal[i])==otros[i],"Aislar los demás códigos");
        Tocar(CambiarReto(2));Tocar(OtraPostal);
        Ver(mode==Mode.Patio && casa.Equals(decorado) && perfil==JsonUtility.ToJson(liga) && sapo==JsonUtility.ToJson(ligaSapo),"Preservar perfil");
        Debug.Log("Revancha postal OK · cinco juegos, empate, mejora, derrota, salir y nueva partida");
    }
    IEnumerator EnsayoRetosTiro(){
        void Ver(bool ok,string mensaje){if(!ok)throw new System.Exception("Postal · "+mensaje);}
        void Tocar(Rect r)=>AccionRetos(r.center,true,true,false);
        var antes=JsonUtility.ToJson(liga);
        var copa=JsonUtility.ToJson(ligaSapo);
        var original=decorado;
        var reglaje=(canchaLibre,tipoMesa,rondasSapo,paso,guiaSapo,assist);
        var dominoPrevio=postales[2];
        for(int juego=0;juego<2;juego++){
            AccionPatio(EntradaRetos.center,true,true,false);
            Tocar(CambiarReto(juego));
            Tocar(LugarReto(1+juego));
            Ver(juegoPostal==juego && zonaPostal==juego+1,"Selección de barrio");
            yield return Captura("CrearReto"+juego);
            Tocar(CrearPostal);
            Ver(retoIndividual && !Dos && !enLiga && !aceptado,"Inicio sin CPU");
            if(juego==0){
                paused=true;sonido.Pausar(true);
            }else AccionSapo(PauseButton.center,true,true,false);
            SalirDelDuelo();
            Ver(!paused && mode==Mode.Retos && !retoIndividual && ultimaPostal=="" && !ajustes,"Salir sin postal");
            Tocar(CrearPostal);
            int clave=semillaReto,valor=0;
            var pulsos=new float[6];
            for(int vuelta=0;vuelta<3;vuelta++){
                Ver(retoIndividual && juegoPostal==juego && clave==semillaReto && zonaPostal==juego+1 &&
                    aceptado==(vuelta>0) && marcaPropia==(vuelta==2) && !enLiga,"Mismas condiciones");
                yield return new WaitForSeconds(.64f);
                if(vuelta==1)yield return Captura("TiroPostal"+juego);
                for(int i=0;i<5+juego;i++){
                    float pulso=punteria.Desvio(.42f);
                    if(vuelta==0)pulsos[i]=pulso;
                    Ver(turn==0 && pulsos[i]==pulso,"Mismo inicio del barrido");
                    if(juego==0){
                        Ver(mode==Mode.Ready && round==i+1,"Cinco lanzamientos");
                        power=i==0?.88f:.68f;
                        target=Tiro.Apuntar(0,power);
                        PositionDisc();Fire();
                        Ver(tiro.vuelo.inicio==new Vector3(0,.58f,-3.1f),"Salida física");
                        for(int j=0;j<3000 && mode==Mode.Flying;j++)Simulate();
                        Ver(mode==Mode.Impact,"Colisión de tejo");
                        elapsed=2;yield return null;
                    }else{
                        Ver(mode==Mode.Sapo && faseSapo==FaseSapo.Listo && tanda.Cantidad==i,"Una tanda");
                        power=i==0?.54f:.65f;
                        target=Argolla.ApuntarJugador(0,power,0,true,tipoMesa);
                        SoltarArgolla();
                        for(int k=0;k<4000 && faseSapo==FaseSapo.Vuelo;k++)AccionSapo(default,false,false,false);
                        Ver(faseSapo==FaseSapo.Resultado,"Contacto de la argolla");
                        elapsed=2;AccionSapo(default,false,false,false);
                    }
                }
                Ver(juego==0?mode==Mode.Finished:faseSapo==FaseSapo.Final,"Terminar sin CPU");
                Ver(marcaReto==points[0] && marcaReto>0 && points[1]==0,"Marca propia");
                if(vuelta==2){
                    Ver(marcaReto==valor && mejorMarca==valor && visita.Codigo()==ultimaPostal,"Misma marca de tiro sin teclado");
                    AccionFinReto(CerrarPostal.center,true);
                    break;
                }
                if(vuelta==1){
                    Ver(valor==marcaReto && visita.marca==valor && Comparacion=="¡IGUALASTE LA MARCA!","Empate limpio");
                    yield return Captura("MarcaPostal"+juego);
                    AccionFinReto(RepetirPostal.center,true);
                    Ver(turn==0 && round==1 && points[0]==0 && clave==semillaReto && aceptado,"Reintentar sin cambiar el reto");
                    SalirDelDuelo();
                    Tocar(LugarReto(0));
                    Tocar(RecordarPostal);
                    Tocar(MejorarPostal);
                    continue;
                }
                valor=marcaReto;
                AccionFinReto(MostrarPostal.center,true);
                Ver(mode==Mode.Retos && hoja==Hoja.Codigo && !retoIndividual,"Leer código");
                yield return Captura("CodigoPostal"+juego);
                string codigo=ultimaPostal;
                Tocar(OtraPostal);
                Tocar(CambiarReto(2));
                Ver(ultimaPostal==dominoPrevio,"Código de dominó intacto");
                Tocar(RecibirPostal);
                foreach(char digito in codigo)Tocar(TeclaPostal(digito=='0'?10:digito-'1'));
                Tocar(BotonPostal);
                Ver(EnVisita && visita.juego==juego && visita.Barrio==juego+1 && visita.marca==valor,"Visita de tiro");
                yield return Captura("VisitaTiro"+juego);
                yield return EnsayoVistaVisita(juego);
                Tocar(BotonPostal);
            }
            Ver(hoja==Hoja.Retos && !retoIndividual && !retoMesa && mode==Mode.Retos,"Cerrar");
            Tocar(OtraPostal);
            Ver(mode==Mode.Patio && reglaje.Equals((canchaLibre,tipoMesa,rondasSapo,paso,guiaSapo,assist)),"Respetar ajustes");
        }
        Ver(antes==JsonUtility.ToJson(liga) && copa==JsonUtility.ToJson(ligaSapo) && original.Equals(decorado),"Saldo y progreso intactos");
        Ver(postales[0]!="" && postales[1]!="" && postales[2]==dominoPrevio,"Conservar los tres códigos");
        ElegirPostal(2);
        Debug.Log("Retos de tiro OK · cinco tejos, seis argollas, comparación, repetición y tres códigos independientes");
    }
    IEnumerator EnsayoVistaVisita(int juego){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Visita "+juego+" · "+caso);}
        void Alternar()=>AccionRetos(AcercarVisita.center,true,true,false);
        void Girar(){
            press=new Vector2(130,H*.46f);
            AccionRetos(press,true,true,false);
            AccionRetos(press+Vector2.right*60,false,true,false);
            AccionRetos(press+Vector2.right*60,false,false,true);
        }
        Ver(EnVisita && visita.juego==juego && !cercaVisita && zoomVisita==0,"General");
        Ver(!AcercarVisita.Overlaps(BotonPostal) && !AcercarVisita.Overlaps(OtraPostal),"Acciones separadas");
        int ayudas=preferenciasVista;
        string perfil=JsonUtility.ToJson(liga);
        var vista=(orbit,lugar,acercamiento,giroDetalle,tipoMesa);
        var general=court.cam.orthographicSize;
        Ver((salon!=null && salon.Visible)==(juego==3),"Billar de la postal");
        Ver((placaParques && placaParques.activeInHierarchy)==(juego==4),"Parqués de la postal");
        Ver(piezas.muestra.activeInHierarchy==(juego<3),"Mesa de dominó");
        if(juego==1)Ver(Shader.GetGlobalFloat("_MesaAlterna")==1,"Sapo de San Antonio");
        Girar();
        Ver(giroVisita>0 && orbit==vista.orbit,"Giro de visita");
        var vistaDedo=court.cam.WorldToViewportPoint(juego==0?new Vector3(-1.23f,.67f,.446f):
            juego==1?EstacionesPatio.BaseSapo+Vector3.up*1.22f:EstacionesPatio.Tablero);
        press=new Vector2(vistaDedo.x*400,(1-vistaDedo.y)*H);
        AccionRetos(press,true,true,false);
        AccionRetos(press,false,false,true);
        Ver(cercaVisita,"Tocar el juego en el patio girado");
        for(int i=0;i<90 && zoomVisita<1;i++)yield return null;
        Ver(zoomVisita==1 && court.cam.orthographicSize<general,"Detalle");
        Ver(!cadenaActiva && relojMesa==0,"Invitación sin exhibición");
        yield return Captura("VisitaDetalle"+juego);
        Girar();
        Ver(giroJuegoVisita>0 && orbit==vista.orbit,"Giro de detalle");
        if(juego==1){
            for(int angulo=-14;angulo<=14;angulo+=2){
                giroJuegoVisita=angulo;
                VistaPatio();
                var pasos=Shader.GetGlobalVector("_PasoPatio");
                for(int vecino=0;vecino<4;vecino++){
                    var pie=Grada.PosicionPatio(vecino,pasos);
                    float u=court.cam.WorldToViewportPoint(pie).x;
                    Ver(u<-.22f || u>1.22f,"Vecino fuera de cuadro "+vecino+" a "+angulo);
                }
                if(Mathf.Abs(angulo)==14)yield return Captura(angulo<0?"VisitaIzq":"VisitaDer");
            }
            Debug.Log("Sapo en visita OK · cuatro vecinos y sombras en quince ángulos");
        }
        if(juego>=2){
            for(int lado=-1;lado<=1;lado+=2){
                giroJuegoVisita=lado*14;
                VistaPatio();
                float x=juego==3?MuebleBillar.Largo*.5f:juego==4?.68f:.79f;
                float z=juego==3?.82f:juego==4?.68f:.62f;
                for(int esquina=0;esquina<4;esquina++){
                    var mundo=EstacionesPatio.Tablero+new Vector3(esquina<2?-x:x,juego==3?-.116f:0,esquina%2==0?-z:z);
                    var uv=court.cam.WorldToViewportPoint(mundo);
                    Ver(uv.x>.02f && uv.x<.98f && uv.y>.36f && uv.y<.79f,"Tablero visible en ambos extremos");
                }
            }
            yield return Captura("VisitaGiro"+juego);
        }
        preferenciasVista|=1;
        Alternar();
        Ver(zoomVisita==0 && Shader.GetGlobalVector("_PasoPatio")==Vector4.zero,"Regreso con cámara fija y vecinos en su sitio");
        Alternar();
        Ver(zoomVisita==1 && vista.Equals((orbit,lugar,acercamiento,giroDetalle,tipoMesa)) &&
            perfil==JsonUtility.ToJson(liga),"Acercamiento instantáneo sin tocar la casa");
        preferenciasVista=ayudas;
        Debug.Log("Detalle de visita OK · "+Negocio.Juegos[juego]+" · giro, cámara fija y patio intacto");
    }
    IEnumerator EnsayoTeclado(string original){
        void Ver(bool ok,string texto){if(!ok)throw new System.Exception("Teclado · "+texto);}
        void Tocar(Rect r)=>AccionRetos(r.center,true,true,false);
        void Digitar(string texto){
            foreach(char c in texto)Tocar(TeclaPostal(c=='0'?10:c-'1'));
        }
        Ver(entradaPostal==original && !EditandoGrupo,"Entrada de 16 cifras");
        for(int i=0;i<4;i++){
            var bloque=GrupoEntrada(i);
            Ver(bloque.height>=48 && !bloque.Overlaps(TeclaPostal(0)) && !bloque.Overlaps(Volver),"Altura del grupo");
            string grupo=original.Substring(i*4,4);
            Tocar(bloque);Digitar("03");
            Tocar(TeclaPostal(11));
            Ver(grupoPostal==i && reemplazoPostal=="0" && entradaPostal==original,"Editar sin confirmar");
            Tocar(i%2==0?BotonPostal:Volver);
            Ver(hoja==Hoja.Digitar && !EditandoGrupo && entradaPostal==original,"Cancelar");
            Tocar(bloque);
            Digitar((grupo[0]=='0'?"1":"0")+grupo.Substring(1));
            Ver(!EditandoGrupo && !Invitacion.Leer(entradaPostal,out _),"Detectar una cifra alterada");
            Tocar(BotonPostal);
            Ver(hoja==Hoja.Digitar && notaPostal!="","No visitar");
            if(i==2)yield return Captura("CodigoErrado");
            Tocar(bloque);Digitar(grupo.Substring(0,2));
            if(i==2)yield return Captura("EditarGrupo");
            Digitar(grupo.Substring(2));
            Ver(entradaPostal==original && !EditandoGrupo,"Cambiar solo ese grupo");
        }
        Tocar(TeclaPostal(11));Tocar(BotonPostal);
        Ver(notaPostal=="FALTA UN DÍGITO","Falta una cifra");
        PegarNumero("un texto inválido");
        Ver(entradaPostal==original.Substring(0,15),"Mantener al pegar texto incompleto");
        PegarNumero("1025 0640-1285 1277");
        Ver(Invitacion.Leer(entradaPostal,out var anterior) && anterior.juego==2 && anterior.semilla==7923,"Invitación anterior");
        PegarNumero(original);
        Ver(entradaPostal==original && notaPostal=="" && !EnVisita,"Pegar sin aceptar");
        Debug.Log("Teclado OK · corregir cuatro grupos, cancelar, borrar, pegar, leer código anterior");
    }
    IEnumerator EnsayoRetos(){
        void Ver(bool ok,string mensaje){if(!ok)throw new System.Exception(mensaje);}
        string original=JsonUtility.ToJson(liga);
        var estilo=decorado;
        yield return Captura("AccesoRetos");
        AccionPatio(EntradaRetos.center,true,true,false);
        Ver(mode==Mode.Retos,"Entrar en retos");
        yield return Captura("Invitar");
        AccionRetos(CrearPostal.center,true,true,false);
        semillaReto=7923;NuevaMano(false);
        int marcaAnterior=0;
        for(int intento=0;intento<3;intento++){
            Ver(retoMesa && !EnCopaMesa && domino.Turno==0 && aceptado==(intento>0) && marcaPropia==(intento==2),"Reto individual");
            for(int n=0;n<120 && domino.Estado==Domino.Fin.EnJuego;n++){
                if(domino.Turno!=0){esperaCPU=0;AccionDomino(default,false);continue;}
                int i=domino.Elegir(out bool izq);
                if(i<0){AccionDomino(CentroMesa.center,true);continue;}
                if(pagina!=i/7)AccionDomino(Pagina(i/7>pagina?1:-1).center,true);
                AccionDomino(LugarFicha(i).center,true);
                AccionDomino(domino.Mesa.Count==0?CentroMesa.center:Extremo(izq).center,true);
            }
            Ver(domino.Estado!=Domino.Fin.EnJuego,"Terminar reto");
            if(intento==2){
                Ver(marcaAnterior==marcaReto && mejorMarca==marcaAnterior && semillaReto==7923 && ultimaPostal==visita.Codigo(),"Revancha de dominó sin teclado");
                AccionDomino(CerrarPostal.center,true);
                break;
            }
            if(intento==1){
                Ver(marcaAnterior==marcaReto && semillaReto==7923 && visita.marca==marcaAnterior,"Repetición y marca");
                yield return Captura("Comparar");
                AccionDomino(MostrarPostal.center,true);
                AccionRetos(MejorarPostal.center,true,true,false);
                continue;
            }
            marcaAnterior=marcaReto;
            AccionDomino(MostrarPostal.center,true);
            Ver(hoja==Hoja.Codigo && !retoMesa && ultimaPostal.Length==16,"Código terminado");
            yield return Captura("Postal");
            string invitacion=ultimaPostal;
            AccionRetos(OtraPostal.center,true,true,false);
            AccionRetos(RecibirPostal.center,true,true,false);
            AccionRetos(TeclaPostal(0).center,true,true,false);
            AccionRetos(BotonPostal.center,true,true,false);
            Ver(hoja==Hoja.Digitar && notaPostal!="","Rechazar código truncado");
            AccionRetos(TeclaPostal(11).center,true,true,false);
            foreach(char digito in invitacion)AccionRetos(TeclaPostal(digito=='0'?10:digito-'1').center,true,true,false);
            yield return EnsayoTeclado(invitacion);
            yield return Captura("Teclado");
            Local.etapa=0;Local.letrero=4;Local.ambiente=0;
            string invitado=JsonUtility.ToJson(liga);
            AccionRetos(BotonPostal.center,true,true,false);
            Ver(EnVisita && HoraVisible==2 && EtapaVisible==2 && visita.nombre==1,"Estilo invitado");
            yield return Captura("Visita");
            yield return EnsayoVistaVisita(2);
            AccionRetos(Volver.center,true,true,false);
            Ver(!EnVisita && EtapaVisible==0 && HoraVisible==0 && JsonUtility.ToJson(liga)==invitado,"Salir de visita");
            AccionRetos(RecibirPostal.center,true,true,false);
            entradaPostal=invitacion;
            AccionRetos(BotonPostal.center,true,true,false);
            AccionRetos(BotonPostal.center,true,true,false);
            Ver(JsonUtility.ToJson(liga)==invitado,"Entrar sin alterar el perfil local");
        }
        Local.etapa=2;Local.letrero=1;Local.ambiente=2;
        Ver(!retoMesa && mode==Mode.Patio && JsonUtility.ToJson(liga)==original && estilo.Equals(decorado),"Perfil intacto tras dos partidas");
        Debug.Log("Visitas OK · teclado, salida, aceptación, mismo reparto y marca sin pagar premios");
    }
    IEnumerator EnsayoCometas(){
        void Ver(bool ok,string paso){if(!ok)throw new System.Exception("Cometa · "+paso);}
        var anterior=Local;
        var prueba=new Negocio{etapa=2,monedas=71};
        liga.negocio=prueba;
        actualizarMetas=Time.unscaledTime+120;
        CambiarPaginaLocal(2);
        AccionNegocio(FlechaLocal(2,1).center,true);
        Ver(piezas.CometaVisible==1 && !Local.Ganada(1),"probar el primer premio bloqueado");
        yield return Captura("CometaPrevia");
        AccionNegocio(AccionLocal.center,true);
        Ver(vistaSemana && fichaLocal==1 && Local.cometa==0 && piezas.CometaVisible==0,"explicar premio y deshacer");
        for(int i=1;i<=3;i++){
            // AbrirNegocio consulta la fecha del dispositivo entre las tres semanas.
            int lunes=Negocio.Hoy-(Negocio.Hoy+2)%7;
            for(int j=0;j<5;j++)Local.Completar(j,1,false,lunes+i*7+j);
            int saldo=Local.monedas;
            Ver(Local.semanasCompletas==i && Local.Ganada(i),"semana "+i);
            AccionNegocio(PestanaLocal(2).center,true);
            AccionNegocio(FlechaLocal(2,1).center,true);
            if(i>1)AccionNegocio(FlechaLocal(1,1).center,true);
            Ver(piezas.CometaVisible==i && Local.cometa==i-1,"vista previa sin guardar");
            yield return Captura("Cometa"+i);
            AccionNegocio(AccionLocal.center,true);
            Ver(mode==Mode.Patio && Local.cometa==i && Local.monedas==saldo && piezas.CometaVisible==i,"equipada");
            yield return Captura("Tejado"+i);
            Ver(LigaSiloe.Leer(JsonUtility.ToJson(liga)).negocio.cometa==i,"cargar la cometa");
            AbrirNegocio();
        }
        CambiarPaginaLocal(2);
        AccionNegocio(FlechaLocal(2,1).center,true);
        AccionNegocio(Volver.center,true);
        Ver(Local.cometa==3 && piezas.CometaVisible==3,"cancelar un cambio");
        Visitar(EstacionesPatio.Lugar.Sapo);
        while(EnMovimiento)yield return null;
        Ver(piezas.CometaVisible==0,"vista de juego despejada");
        Patio();AbrirNegocio();CambiarPaginaLocal(2);
        AccionNegocio(FlechaLocal(2,1).center,true);
        AccionNegocio(AccionLocal.center,true);
        Ver(Local.cometa==0 && piezas.CometaVisible==0,"retirar la cometa");
        liga.negocio=anterior;
        GuardarLocal();
        AbrirNegocio();CambiarPaginaLocal(1);actualizarMetas=0;
        Debug.Log("Cometas OK · bloqueo, tres premios, ahorro, cancelar, ocultar y retirar");
    }
    IEnumerator EnsayoDiagrama(int juego){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Diagrama · "+caso);}
        int ayudas=preferenciasVista;
        var previo=JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo);
        var partida=(mode,turn,round,points[0],points[1],tiro,tanda);
        for(int k=0;k<4;k++){
            if(k==2)preferenciasVista|=1;
            var inicio=GestoPractica.center;
            float f=k==0?.23f:k==1?.98f:MetaPractica;
            float x=k<2?0:k==2?97:-97;
            var fin=inicio+new Vector2(x,H*.24f*f);
            AccionPractica(inicio,true,true,false);
            Ver(resultadoClase==null && marcasClase==0,"Limpiar");
            inicioPulso-=.48*RitmoClase.semiperiodo;
            AccionPractica(fin,false,true,false);
            AccionPractica(fin,false,false,true);
            Ver(marcasClase>0 && !acierto && resultadoClase!=null,"Soltar "+k);
            if(juego==0){
                var blanco=Tiro.Apuntar(ladoClase+pulsoClase,ensayada);
                var origen=ajustes?new Vector3(0,.58f,-3.1f):SalidaFisica;
                var comparacion=new Tiro(Tiro.Vuelo.Crear(origen,blanco),15,new Tiro.Disco{fuera=true});
                comparacion.Avanzar(4);
                Ver(FinDeTiro==comparacion.actual.p && fueraClase==comparacion.actual.fuera,"Tejo "+k);
            }else{
                var lote=new TandaSapo();
                lote.Recoger(mesaClase);
                var aro=lote.Lanzar(Argolla.ApuntarJugador(ladoClase,ensayada,pulsoClase,guiaSapo,mesaClase));
                lote.Avanzar(4);
                var pos=aro.puntos>0?aro.impacto:aro.posicion;
                Ver(FinDeTiro==new Vector2(pos.x,pos.z) && fueraClase==(aro.puntos==0 && !aro.EnMesa),"Sapo "+k);
            }
            if(k>1)Ver(FinDeTiro.x*x<0,"Dirección horizontal");
            yield return Captura("Plano"+juego+"Caso"+k);
        }
        preferenciasVista=ayudas;
        Ver(previo==JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo) &&
            partida.Equals((mode,turn,round,points[0],points[1],tiro,tanda)),"Partida intacta");
        Debug.Log("Plano OK · "+Negocio.Juegos[juego]+" · corto, largo, izquierda y derecha");
    }
    IEnumerator EnsayoAbonos(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Monedas · "+caso);}
        void Tocar(Rect r)=>AccionNegocio(r.center,true);
        var guardado=pago;
        var anterior=Local;
        liga.negocio=new Negocio{etapa=1};
        RevisarFecha(5);
        actualizarMetas=Time.unscaledTime+90;
        CambiarPaginaLocal(1);
        vistaSemana=false;
        Ver(!VerAbono.Overlaps(Volver) && VerAbono.yMax<InicioLocal-45,"Cabecera accesible");
        pago=default;
        Tocar(VerAbono);
        Ver(viendoAbono && pago.bruto==0,"Guía sin partidas");
        yield return Captura("ComoGanar");
        Tocar(Volver);
        Ver(!viendoAbono && mode==Mode.NegocioPatio,"Flecha sin abandonar el local");
        for(int i=1;i<5;i++)Local.Completar(i,0,false,i<3?5:6);
        int saldo=Local.monedas;
        pago=Local.Completar(0,1,true,7,true);
        Ver(pago.monedas==120 && pago.bruto==120 && saldo+120==Local.monedas,"Seis conceptos");
        string perfil=JsonUtility.ToJson(liga);
        Tocar(VerAbono);
        yield return Captura("AbonoCompleto");
        Tocar(FilaLocal(1));
        Ver(viendoAbono && mode==Mode.NegocioPatio,"Sin tocar los botones del fondo");
        Tocar(CerrarAbono);Tocar(VerAbono);Tocar(CerrarAbono);
        Ver(!viendoAbono && perfil==JsonUtility.ToJson(liga) && fichaLocal==1,"Sin abono duplicado");
        pago=Local.Completar(1,-1,false,7);
        Ver(pago.monedas==20 && pago.hoy && !pago.primera && !pago.copa,"Derrota y bono diario");
        Tocar(VerAbono);
        yield return Captura("AbonoSapo");
        Tocar(CerrarAbono);
        pago=guardado;
        liga.negocio=anterior;
        actualizarMetas=0;
        VistaPatio();
        Debug.Log("Abonos OK · guía, seis conceptos, derrota, cierre sin duplicar y perfil");
    }
    IEnumerator EnsayoMetasPatio(){
        void Ver(bool ok,string paso){if(!ok)throw new System.Exception("Metas · "+paso);}
        void Tocar(Rect r)=>AccionNegocio(r.center,true);
        void Empezar(int dia,bool semanal=false){
            liga.negocio=new Negocio{etapa=1};
            RevisarFecha(dia);
            actualizarMetas=Time.unscaledTime+60;
            mode=Mode.NegocioPatio;
            CambiarPaginaLocal(1);
            vistaSemana=semanal;
        }
        var destinos=new[]{EstacionesPatio.Lugar.Tejo,EstacionesPatio.Lugar.Sapo,EstacionesPatio.Lugar.Domino,
            EstacionesPatio.Lugar.Billar,EstacionesPatio.Lugar.Parques};
        for(int i=0;i<5;i++){
            Empezar(5);
            for(int j=0;j<i;j++)Local.Completar(j,0,false,5);
            Ver(Sugerido==i && FilaLocal(i).height>=47 && FilaLocal(i).yMin>DiaOSemana(false).yMax,"Fila del día");
            Ver(!FilaLocal(i).Overlaps(AccionLocal) && (i==0 || FilaLocal(i).yMin>=FilaLocal(i-1).yMax-.01f),"Fila separada");
            var perfil=JsonUtility.ToJson(liga);
            Tocar(FilaLocal(i));
            Ver(EnDetalle && lugar==destinos[i] && !mismoCelular && perfil==JsonUtility.ToJson(liga),"Acceso directo sin pago "+i);
            Patio();
        }
        Empezar(5,true);
        Local.Completar(0,1,false,5);
        Ver(Sugerido==1,"Falta sapo");
        Tocar(AccionLocal);
        Ver(lugar==destinos[1] && !mismoCelular,"Sugerencia semanal");
        Patio();
        Empezar(5);
        for(int j=0;j<5;j++)Local.Completar(j,j==2?-1:1,false,5);
        Ver(Sugerido==0 && Local.JuegosDelDia==5,"Mecha pendiente");
        Local.Completar(0,0,false,5,true);
        Ver(Sugerido==2,"Primer triunfo de dominó pendiente");
        Tocar(AccionLocal);
        Ver(lugar==destinos[2] && modalidadMesa==0,"Sugerencia individual");
        Patio();
        Empezar(10,true);
        Ver(!Local.AlcanzaSemana && Sugerido==-1,"Sábado sin días anteriores");
        yield return Captura("SemanaCorta");
        Tocar(AccionLocal);
        Ver(!vistaSemana && Sugerido==0,"Ganancias diarias todavía disponibles");
        RevisarFecha(9);
        Ver(relojAnterior && Sugerido==-1,"Fecha anterior");
        yield return Captura("FechaAnterior");
        Empezar(5,true);
        for(int i=0;i<5;i++)Local.Completar(i,0,false,5);
        Ver(Sugerido==-1 && Local.AlcanzaSemana,"Una jornada de cinco juegos");
        RevisarFecha(6);
        Ver(Sugerido==0 && !Local.HoyCuenta,"Segundo día");
        Local.Completar(1,-1,false,6);
        RevisarFecha(11);
        Ver(Local.AlcanzaSemana && Sugerido==0,"Domingo todavía válido");
        yield return Captura("UltimoDia");
        Local.Completar(2,0,false,11);
        Ver(VerCometa && Local.semanasCompletas==1,"Premio");
        var final=JsonUtility.ToJson(liga);
        Tocar(AccionLocal);
        Ver(fichaLocal==2 && cometaLocal==1 && piezas.CometaVisible==1 && Local.cometa==0,"Vista previa");
        yield return Captura("GanasteCometa");
        Tocar(Volver);
        Ver(JsonUtility.ToJson(liga)==final && piezas.CometaVisible==0,"Cancelar sin gastos ni cambios");
        AbrirNegocio();CambiarPaginaLocal(1);
        Debug.Log("Metas del patio OK · cinco accesos, sábado, domingo, reloj, bonos y cometa");
    }
    IEnumerator EnsayoSemana(){
        void Ver(bool ok,string paso){if(!ok)throw new System.Exception("Semana · "+paso);}
        var original=Local;
        liga.negocio=new Negocio{etapa=2};
        actualizarMetas=Time.unscaledTime+60;
        Local.Completar(0,1,false,5,true);
        Local.Completar(1,0,false,6);
        Local.Completar(3,-1,false,6);
        AccionNegocio(DiaOSemana(true).center,true);
        Ver(vistaSemana && Local.DiasJugados==2 && !Local.VueltaLista,"Dos días");
        yield return Captura("Semana");
        Local.Completar(2,1,false,7);
        Local.Completar(4,1,false,7);
        var abono=Local.Completar(0,1,false,7,true);
        Ver(Local.VueltaLista && Local.semanasCompletas==1 && abono.mecha,"Semana completa");
        yield return Captura("Vuelta");
        AccionNegocio(DiaOSemana(false).center,true);
        Ver(!vistaSemana && Local.mechaDiaria,"Regreso a hoy");
        yield return Captura("Diarias");
        for(int i=0;i<5;i++){
            AccionNegocio(DiaOSemana(true).center,true);
            AccionNegocio(FichaSemanal(i).center,true);
            Ver(mode==Mode.Patio && EnDetalle && lugar.ToString().ToUpperInvariant()==new[]{"TEJO","SAPO","DOMINO","BILLAR","PARQUES"}[i],"Ir a juego "+i);
            Patio();
            AbrirNegocio();
            AccionNegocio(PestanaLocal(1).center,true);
        }
        yield return EnsayoMetasPatio();
        yield return EnsayoAbonos();
        liga.negocio=original;
        actualizarMetas=0;
        VistaPatio();
        Debug.Log("Semana jugable OK · dos vistas, cinco accesos y dos bonos");
    }
    IEnumerator EnsayoJugada(){
        void Ver(bool ok,string detalle){if(!ok)throw new System.Exception("Jugada · "+detalle);}
        for(int i=0;i<6;i++){
            Ver(mode==Mode.Ready && entregar && turn==i%2,"Cambio de turno");
            TocarRelevo();
            power=.68f;zoom=1;
            PositionDisc();
            target=i==0?new Vector2(.31f,.02f):i==1?new Vector2(-.24f,-.03f):
                i==2?new Vector2(0,-.72f):i==3?new Vector2(.33f,0):
                i==4?new Vector2(.024f,.024f):Vector2.zero;
            if(i==4){
                for(int k=16;k<=33;k++){
                    target=Vector2.one*(k*.001f);
                    var ejemplo=new Tiro(Tiro.Vuelo.Crear(SalidaFisica,target),activas,previo);
                    ejemplo.Avanzar(3);
                    if(ejemplo.Premio==9)break;
                }
            }
            Fire();
            for(int j=0;mode==Mode.Flying && j<4000;j++)Simulate();
            Ver(mode==Mode.Impact,"Tiro hasta reposo");
            if(i==0){
                Ver(pistaImpacto.Contains("IZQUIERDA"),"Corrección hacia el centro");
                yield return Captura("Consejo");
            }
            if(i==1){
                Ver(ganadorMano==1 && points[1]==1 && points[0]==0 && !tiro.anterior.fuera,"Gana el más cercano");
                yield return Captura("Metro");
            }
            if(i==3){
                Ver(ganadorMano==1 && medidaUno=="FUERA" && points[1]==2,"Un tejo por fuera");
                yield return Captura("PorFuera");
            }
            if(i==4){
                Ver(tiro.Premio==9 && points[0]==9 && ganadorMano==-1,"Moñona");
                yield return Captura("Monona");
            }
            if(i==5)Ver(ganadorMano==-1 && pistaImpacto.StartsWith("BOCÍN OCUPADO"),"Bocín ocupado");
            var original=tiro;
            int antes0=points[0],antes1=points[1],mechas=activas;
            var fin=Disc.position;
            AccionJugada();
            Ver(Repitiendo && Disc.gameObject.activeSelf,"Reposición al inicio");
            if(i==4){
                Ver(court.fuses[burst].activeSelf,"Mecha visible antes del contacto");
                while(relojCopia<1.14f)Reproducir(.02f);
                yield return Captura("Rebobinar");
            }
            if(i==2)AccionJugada();
            else{
                while(Repitiendo && relojCopia<2.38f)Reproducir(.023f);
                Ver(Repitiendo && copiaTiro.Listo && copiaTiro.actual.p==tiro.actual.p &&
                    copiaTiro.anterior.p==tiro.anterior.p && copiaTiro.Premio==tiro.Premio,"Posiciones idénticas");
                if(i==1)yield return Captura("MedirDeNuevo");
                while(Repitiendo)Reproducir(.099f);
            }
            Ver(mode==Mode.Impact && !Repitiendo && original==tiro && points[0]==antes0 && points[1]==antes1 &&
                activas==mechas && Disc.position==fin && (burst<0 || !court.fuses[burst].activeSelf),"Sin doble puntaje");
            yield return null;
        }
        Debug.Log("Repetición OK · seis tiros, mano, fuera, moñona, bocín ocupado y salida sin puntuar dos veces");
    }
    IEnumerator EnsayoAyudas(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Ayudas · "+caso);}
        void Tocar(Rect r)=>AccionPreferencias(r.center,true);
        string perfil=JsonUtility.ToJson(liga);
        bool juego=mapaSapo;
        Ver(mode==Mode.Ciudad && preferenciasVista==0 && Vibracion,"Inicio de prueba");
        paused=ajustes=true;
        Ver(CodigoBeta("ab5fb24b6e524ec1a51bf708c196b1dc")=="AB5FB24B" && CodigoBeta("")=="EDITOR","Formato de código");
        Ver(codigoBeta!=null && codigoBeta.Length==8 && formatoBeta.Contains(Screen.width+" X "+Screen.height),"Resolución actual");
        int previo=calidad;
        for(int i=0;i<3;i++){
            Tocar(Calidad(i));
            Ver(calidad==i && DatosLocales.GetInt(ClaveCalidad,-1)==i,"Calidad guardada");
        }
        Tocar(Calidad(previo));
        yield return Captura("VersionBeta");
        Debug.Log("Pantalla de beta OK · "+formatoBeta);
        Tocar(AbrirAyudas);
        for(int i=0;i<4;i++)Tocar(AyudaJuego(i));
        preferenciasVista=0;LeerAyudas();
        Ver(viendoAyudas && AltoContraste && CamaraEstable && !Vibracion && PausaDeTiro,"Conmutadores y guardado");
        yield return Captura("Ayudas");
        Tocar(FinPractica);Tocar(FinPractica);
        Ver(!viendoAyudas && !ajustes,"Volver a la rocola");
        yield return Captura("ListaMusica");
        paused=false;mapaSapo=false;
        AbrirPasaporte();
        Ver(llegadaViaje==0,"Sin giro de llegada");
        IniciarEscala();SalirTarima();revelar=0;
        yield return Captura("Contraste");
        float fijo=court.cam.fieldOfView;
        zoom=1;power=.68f;lateral=0;
        preferenciasVista=14;PositionDisc();
        var desde=SalidaFisica;
        Ver(fijo>court.cam.fieldOfView,"Zoom normal");
        preferenciasVista=15;PositionDisc();
        Ver(Vector3.Distance(SalidaFisica,desde)<.00001f && Mathf.Abs(fijo-court.cam.fieldOfView)<.001f,"Misma salida sin zoom");
        target=Tiro.Apuntar(lateral,power);
        Fire();
        for(int i=0;i<4000 && mode==Mode.Flying;i++){
            Simulate();
            Ver(Mathf.Abs(fijo-court.cam.fieldOfView)<.001f,"Cámara fija al impacto");
        }
        Ver(mode==Mode.Impact && points[0]==6,"Embocinada sin alterar el premio");
        elapsed=5;
        yield return null;
        Ver(EsperarTejo && turn==0,"Sin avance por tiempo en tejo");
        AccionJugada();AccionJugada();
        yield return null;
        Ver(EsperarTejo && points[0]==6,"La repetición vuelve a la pausa de lectura");
        yield return Captura("ImpactoFijo");
        bool guia=assist;
        ConsultarImpacto(HelpButton.center,true);
        Ver(mode==Mode.RivalAim && turn==1 && assist==guia,"Seguir sin cambiar la guía");
        SalirDelDuelo();
        AccionViaje(JuegoGira(1).center,true);
        IniciarEscala();revelar=0;
        float sapo=court.cam.fieldOfView;
        power=.65f;target=Argolla.ApuntarJugador(0,power,0,true,tipoMesa);SoltarArgolla();
        for(int j=0;j<4000 && faseSapo==FaseSapo.Vuelo;j++){
            AccionSapo(default,false,false,false);
            Ver(zoom==0 && Mathf.Abs(sapo-court.cam.fieldOfView)<.001f,"Sapo sin zoom");
        }
        Ver(faseSapo==FaseSapo.Resultado && points[0]==50,"Boca de sapo");
        elapsed=5;
        yield return null;
        Ver(EsperarSapo && tanda.Cantidad==1,"Leer la argolla sin límite");
        guia=guiaSapo;
        AccionSapo(AbrirPuntos.center,true,true,false);
        Ver(puntosAbiertos,"Consultar la tanda");
        AccionSapo(CerrarPuntos.center,true,true,false);
        yield return Captura("SapoFijo");
        AccionSapo(HelpButton.center,true,true,false);
        Ver(!EsperarSapo && faseSapo==FaseSapo.Listo && guiaSapo==guia && points[0]==50,"Segunda argolla");
        Debug.Log("Lectura OK · tejo, repetición, puntajes de sapo y seguir sin cambiar la guía");
        SalirDelDuelo();SalirPasaporte();revelar=0;mapaSapo=juego;
        paused=ajustes=true;
        Tocar(AbrirAyudas);
        for(int i=0;i<4;i++)Tocar(AyudaJuego(i));
        Tocar(FinPractica);Tocar(FinPractica);
        paused=false;
        Ver(preferenciasVista==0 && perfil==JsonUtility.ToJson(liga),"Restaurar sin pago");
        Debug.Log("Ayudas OK · vibración, fondo de texto, cámara fija y misma física");
    }
    IEnumerator EnsayoClases(){
        void Ver(bool ok,string msg){if(!ok)throw new System.Exception("Práctica · "+msg);}
        void Billar(Vector2 p){AccionBillar(p,true,true,false);AccionBillar(p,false,false,true);}
        void Casilla(Rect r)=>AccionParques(r.center,true);
        var original=JsonUtility.ToJson(liga);
        bool desdeMapa=mode==Mode.Ciudad;
        var origen=mode;
        paused=ajustes=true;
        sonido.Pausar(true);
        AccionPreferencias(Clase(3).center,true);
        Ver(mode==Mode.Billar && !paused && leccionBillar && volverAjustes,"Entrar al billar");
        if(desdeMapa){
            Billar(BlancoLeccion);
            yield return Captura("ClaseBillar");
            SoltarEnsayo(.91f);
            for(int k=0;k<360 && faseBillar!=FaseBillar.Final;k++)ResolverBillar(.04f);
            Ver(faseBillar==FaseBillar.Final && points[0]==1,"Tres bandas");
            Ver(trazo.Cuenta>=6 && carambola.Punto && !RegresarPracticaMesa.Overlaps(RepetirPracticaMesa),"Recorrido con carambola");
            yield return Captura("EnsayoCarambola");
            Billar(RepetirPracticaMesa.center);
            Ver(faseBillar==FaseBillar.Apuntar && points[0]==0 && leccionBillar,"Repetir el tiro");
            Billar(BlancoLeccion);
            SoltarEnsayo(.16f);
            for(int k=0;k<360 && faseBillar!=FaseBillar.Final;k++)ResolverBillar(.04f);
            Ver(faseBillar==FaseBillar.Final && trazo.Cuenta>=2 && carambola.Tocadas==0 && points[0]==0 && Resuelta(3),"Tiro corto tras el éxito");
            yield return Captura("EnsayoTacoCorto");
            AccionBillar(RegresarPracticaMesa.center,true,true,false);
        }else AccionBillar(SalirEnsayo.center,true,true,false);
        Ver(mode==origen && ajustes && paused,"Regreso de billar");
        AccionPreferencias(Clase(4).center,true);
        Ver(leccionParques && mode==Mode.Parques && !paused,"Abrir práctica de parqués");
        if(desdeMapa)Casilla(SalirEnsayo);
        else{
            Casilla(LanzarDados);AnimarParques(1);AnimarParques(1);
            Ver(parques.Salieron && parques.Pares && parques.Turno==0,"Pares y liberación");
            Casilla(FichaParques(1));
            Ver(parques.Usados==0,"Elegir primero el dado");
            yield return Captura("ClaseDados");
            Casilla(DadoParques(1));Casilla(FichaParques(0));
            Ver(parques.Usados==0,"Pedir segunda ficha");
            Casilla(FichaParques(1));AnimarParques(1);
            Ver(parques.Avance(0,1)==3 && dadoActivo==0,"Alternar dados");
            yield return Captura("ClasePasos");
            Casilla(FichaParques(1));AnimarParques(1);
            Ver(cierreParques && Parques.Seguro(Parques.Casilla(0,parques.Avance(0,1))),"Llegar a un seguro");
            yield return Captura("ClaseSeguro");
            Casilla(RepetirPracticaMesa);
            Ver(leccionParques && parques.Tiradas==0 && !cierreParques,"Repetir práctica");
            Casilla(SalirEnsayo);
        }
        Ver(mode==origen && ajustes && paused && original==JsonUtility.ToJson(liga),"Regreso sin premios");
        ajustes=paused=false;
        sonido.Pausar(false);
        Debug.Log("Prácticas de mesa OK · vuelta a "+origen+" sin cambiar perfil");
    }
    IEnumerator Ensayo(){
        void Exigir(bool ok,string msg){if(!ok)throw new System.Exception(msg);}
        Exigir(liga.pasaporte.Sellos==0 && liga.pasaporteTejo.Sellos==0 && liga.negocio.monedas==0,"Ensayo sin datos previos");
        bienvenida=1;
        yield return Captura("Entrada");
        bienvenida=0;
        yield return EnsayoPasaporte();
        yield return EnsayoAyudas();
        yield return EnsayoClases();
        yield return EnsayoPrimerGesto();
        yield return EnsayoMapaMesa();
        yield return EnsayoGiraMesa();
        yield return EnsayoArgollas();
        yield return EnsayoCortesSapo();
        yield return EnsayoCortesTejo();
        yield return EnsayoCortesDomino();
        yield return EnsayoDuelosEnCurso();
        yield return EnsayoReglas();
        yield return EnsayoEscuela();
        yield return EnsayoMesaPatio();
        yield return EnsayoTerraza();
        ciudad.Ocultar();
        Patio();
        yield return Captura("Local");
        var previoVista=liga.negocio;
        liga.negocio=new Negocio();
        AbrirNegocio();
        for(int ampliacion=1;ampliacion<=2;ampliacion++){
            AccionNegocio(ElegirObra(ampliacion).center,true);
            yield return Captura("SinFama"+ampliacion);
            Exigir(mode==Mode.NegocioPatio && Local.etapa==0 && !confirmarObra,"Local nuevo sin visitantes");
        }
        AccionNegocio(AccionLocal.center,true);
        Exigir(vistaLocal==1 && fichaLocal==0,"Nivel anterior");
        AccionNegocio(AccionLocal.center,true);
        Exigir(fichaLocal==1 && Local.monedas==0,"Acceso a las metas sin recursos");
        AccionNegocio(Volver.center,true);
        Exigir(mode==Mode.Patio && Local.reputacion==0 && Local.etapa==0,"Cancelar primera vista previa");
        liga.negocio=previoVista;
        VistaPatio();
        Debug.Log("Visita inicial OK · dos vistas previas con fama cero y retorno sin gasto");
        ajustes=true;
        yield return Captura("Preferencias");
        string antesClases=JsonUtility.ToJson(liga);
        for(int i=0;i<3;i++){
            AccionPreferencias(Clase(i).center,true);
            Exigir(leccion==i,"Abrir práctica");
            if(i==2){
                AccionPractica(Ejemplo(0).center,true,true,false);
                Exigir(!acierto,"Cinco pendiente");
                yield return Captura("ClaseDomino");
                AccionPractica(Ejemplo(1).center,true,true,false);
                Exigir(!acierto && elegidaClase,"Elegir sin colocar");
                AccionPractica(LadoClase(true).center,true,true,false);
                Exigir(!acierto && elegidaClase,"Rechazar extremo");
                yield return Captura("ClaseExtremo");
                AccionPractica(LadoClase(false).center,true,true,false);
                yield return Captura("ClasePegada");
            }else{
                Vector2 inicio=GestoPractica.center;
                var soltar=inicio+Vector2.up*(H*.24f*MetaPractica);
                AccionPractica(inicio,true,true,false);
                AccionPractica(inicio,false,false,true);
                Exigir(!acierto && resultadoClase==null && marcasClase==0,"Soltar sin fuerza");
                yield return EnsayoDiagrama(i);
                yield return EnsayoBlancos(i);
                AccionPractica(inicio,true,true,false);
                AccionPractica(soltar,false,true,false);
                AccionPractica(soltar,false,false,true);
                Exigir(!acierto && resultadoClase!=null,"Desvío con fuerza correcta");
                if(i==1)yield return Captura("ClaseDesvio");
                AccionPractica(inicio,true,true,false);
                AccionPractica(soltar,false,false,false);
                Exigir(!tensando && resultadoClase==null,"Cancelar al perder el contacto");
                AccionPractica(inicio,true,true,false);
                inicioPulso-=.48*RitmoClase.semiperiodo;
                AccionPractica(soltar+Vector2.right*55,false,true,false);
                AccionPractica(soltar+Vector2.right*55,false,false,true);
                Exigir(!acierto && consejo=="JALA EN LÍNEA RECTA","Deriva lateral");
                AccionPractica(inicio,true,true,false);
                inicioPulso-=.48*RitmoClase.semiperiodo;
                AccionPractica(soltar,false,true,false);
                float visible=pulsoClase;
                inicioPulso-=.46*RitmoClase.semiperiodo;
                AccionPractica(soltar,false,false,true);
                Exigir(visible==pulsoClase && resultadoClase==(i==0?"EMBOCINADA • 6":"¡SAPO! • 50"),"Usar la última aguja visible");
                yield return Captura(i==0?"ClaseTejo":"ClaseSapo");
            }
            Exigir(acierto,"Ejercicio resuelto");
            AccionPractica(FinPractica.center,true,true,false);
            Exigir(leccion<0 && antesClases==JsonUtility.ToJson(liga),"Volver de práctica sin premios");
        }
        yield return EnsayoClases();
        ajustes=false;
        var viejoNegocio=liga.negocio;
        liga.negocio=new Negocio{monedas=310,reputacion=28};
        AbrirNegocio();
        yield return Captura("Obra");
        AccionNegocio(AccionLocal.center,true);
        Exigir(confirmarObra && Local.etapa==0 && Local.monedas==310,"Confirmar");
        yield return Captura("Precio");
        AccionNegocio(Volver.center,true);
        Exigir(!confirmarObra && Local.monedas==310,"Cancelar gasto");
        for(int i=1;i<=2;i++){
            AccionNegocio(ElegirObra(i).center,true);
            AccionNegocio(AccionLocal.center,true);
            AccionNegocio(AceptarObra.center,true);
            Exigir(Local.etapa==i,"Ampliar");
            AccionNegocio(Volver.center,true);
            yield return Captura("Etapa"+(i+1));
            AbrirNegocio();
        }
        Exigir(Local.monedas==15,"Costos");
        AccionNegocio(PestanaLocal(1).center,true);
        yield return Captura("Metas");
        yield return EnsayoSemana();
        yield return EnsayoCometas();
        AccionNegocio(PestanaLocal(2).center,true);
        AccionNegocio(FlechaLocal(1,-1).center,true);
        AccionNegocio(FlechaLocal(0,1).center,true);
        yield return Captura("Estilo");
        AccionNegocio(AccionLocal.center,true);
        Exigir(Local.ambiente==2 && Local.letrero==1,"Estilo");
        yield return Captura("Noche");
        yield return EnsayoRetos();
        yield return EnsayoRetosTiro();
        yield return EnsayoOtrosRetos();
        yield return EnsayoMejorMarca();
        yield return EnsayoSala();
        yield return EnsayoBillar();
        yield return EnsayoParques();
        yield return EnsayoBalanceSapo();
        liga.negocio=viejoNegocio;
        Patio();
        int floresIniciales=decorado.flores;
        AccionPatio(DecorarPatio.center,true,true,false);
        AccionTaller(Pestana(1).center,true,true,false);
        AccionTaller(Variante(0).center,true,true,false);
        AccionTaller(PuntoAdorno(0),true,true,false);
        AccionTaller(PuntoAdorno(0),true,true,false);
        AccionTaller(PuntoAdorno(4),false,false,true);
        Exigir(borrador.flores==2 && borrador.Sitio(1)==1,"Arrastrar");
        AccionTaller(Deshacer.center,true,true,false);
        Exigir(borrador.flores==1,"Deshacer");
        AccionTaller(PuntoAdorno(5),true,true,false);
        yield return Captura("Mover");
        AccionTaller(Volver.center,true,true,false);
        Exigir(mode==Mode.Patio && decorado.flores==floresIniciales,"Cancelar");
        AccionPatio(EntradaCopas.center,true,true,false);
        while(EnMovimiento)yield return null;
        yield return Captura("Coleccion");
        for(int i=0;i<6;i++){
            AccionPatio(Hueco(i).center,true,true,false);
            Exigir(casilla==i && Alcanzable(DestinoCopa) && DestinoCopa/3==i/3,"Destino de copa");
        }
        yield return Captura("Objetivo");
        // Perfiles efímeros del reproductor. Nunca llamar a Guardar con ellos.
        var vieja=liga;
        var otra=ligaSapo;
        liga=LigaSiloe.Leer("");
        ligaSapo=LigaSapo.Leer("");
        liga.copas=liga.copasPlaza=liga.copasTerraza=1;
        for(int i=0;i<3;i++)ligaSapo.Actual(jugador,i).copas=1;
        VistaPatio();
        Exigir(Expuestas==6,"Seis premios");
        yield return Captura("Premios");
        AccionPatio(PaginaVitrina(PiezasPatio.Estante.Viajes).center,true,true,false);
        Exigir(recuerdos && Expuestas==0,"Separar los sellos de las copas");
        yield return Captura("PorSellar");
        for(int i=0;i<6;i++){
            RegistroCasilla(i).Registrar(i%3,12,9);
            AccionPatio(Hueco(i).center,true,true,false);
            Exigir(casilla==i && Ganadas(i)==1 && Expuestas==i+1,"Miniatura "+i);
        }
        VistaPatio();
        yield return Captura("Recuerdos");
        AccionPatio(PaginaVitrina(PiezasPatio.Estante.Copas).center,true,true,false);
        Exigir(!recuerdos && Expuestas==6,"Restituir trofeos");
        yield return Captura("Restituida");
        void AbrirFicha(Rect r)=>AccionPatio(r.center,true,true,false);
        AbrirFicha(PaginaVitrina(PiezasPatio.Estante.Domino));
        Exigir(dobles && Expuestas==0 && !recuerdos,"Vitrina de dominó vacía");
        AbrirFicha(Hueco(5));
        Exigir(DestinoCopa==0 && !Alcanzable(5),"Paño cerrado vuelve a Siloé");
        yield return Captura("PendientesMesa");
        AbrirFicha(IrACopa);
        Exigir(lugar==EstacionesPatio.Lugar.Domino && modalidadMesa==2 && zonaMesa==0 && tela==0,"Acceso a la primera copa");
        Patio();
        AbrirFicha(EntradaCopas);
        while(EnMovimiento)yield return null;
        for(int i=0;i<3;i++)LigaMesa.Actual((jugador+i)%LigaSiloe.Total,i).copas=1;
        AbrirFicha(PaginaVitrina(PiezasPatio.Estante.Domino));
        Exigir(Expuestas==3,"Premios de todos los jugadores");
        for(int i=0;i<3;i++){
            AbrirFicha(Hueco(i+3));
            AbrirFicha(IrACopa);
            Exigir(tela==i+1 && dobles,"Cambiar paño");
            if(i==1)yield return Captura("PanosMesa");
            AbrirFicha(IrACopa);
            Exigir(tela==0,"Volver al verde");
        }
        AbrirFicha(Hueco(2));
        yield return Captura("TrofeosMesa");
        AbrirFicha(IrACopa);
        Exigir(lugar==EstacionesPatio.Lugar.Domino && zonaMesa==2 && EnCopaMesa,"Iniciar la copa de San Antonio");
        yield return Captura("IrADomino");
        Patio();
        AbrirFicha(EntradaCopas);
        while(EnMovimiento)yield return null;
        AccionPatio(PaginaVitrina(PiezasPatio.Estante.Viajes).center,true,true,false);
        AccionPatio(Hueco(1).center,true,true,false);
        AccionPatio(IrACopa.center,true,true,false);
        Exigir(EnGira && viajeTejo && escalaViaje==1 && !recuerdos,"Viajar desde la vitrina");
        SalirPasaporte();revelar=0;ciudad.Ocultar();
        Debug.Log("Vitrina OK · seis recuerdos, nueve copas, tres paños, requisitos e inicio directo");
        liga=vieja;
        ligaSapo=otra;
        Patio();
        AccionPatio(AccesoJuego(2).center,true,true,false);
        while(EnMovimiento)yield return null;
        yield return Captura("Reglas");
        AccionPatio(PlayButton.center,true,true,false);
        Exigir(mode==Mode.Domino,"Abrir mesa");
        domino=new Domino(4);
        yield return Captura("Salida");
        int tomadas=0;
        for(int n=0;n<80 && domino.Estado==Domino.Fin.EnJuego;n++){
            if(domino.Turno==1){
                esperaCPU=0;
                AccionDomino(default,false);
                continue;
            }
            int i=domino.Elegir(out bool izq);
            if(i<0){
                AccionDomino(CentroMesa.center,true);
                continue;
            }
            for(int j=0;j<3 && i/7!=pagina;j++)AccionDomino(Pagina(i/7>pagina?1:-1).center,true);
            Exigir(i/7==pagina,"Página");
            AccionDomino(LugarFicha(i).center,true);
            Exigir(elegida==i,"Selección");
            if(domino.Mesa.Count>6 && tomadas++==0){
                yield return new WaitForSeconds(.24f);
                yield return Captura("Mano");
            }
            AccionDomino(domino.Mesa.Count==0?CentroMesa.center:Extremo(izq).center,true);
        }
        Exigir(domino.Estado!=Domino.Fin.EnJuego,"Fin del duelo");
        yield return Captura("ResultadoMesa");
        yield return EnsayoConteo("SumaIndividual");
        AccionDomino(PlayButton.center,true);
        Exigir(domino.Turno==1 && domino.Mesa.Count==0,"Revancha");
        // Barrer los límites de la interfaz con manos deterministas.
        int maximo=0,larga=0;
        golpeFicha=-1;
        for(int s=0;s<300 && (maximo<15 || larga<24);s++){
            domino=new Domino(s);
            pagina=0;elegida=-1;
            while(domino.Estado==Domino.Fin.EnJuego){
                int i=domino.Elegir(out bool izq);
                if(i<0)domino.RobarOPasar();else domino.Poner(i,izq);
                if(domino.Estado!=Domino.Fin.EnJuego || domino.Turno!=0)continue;
                if(domino.Mano.Count>=15 && maximo<15){
                    maximo=domino.Mano.Count;
                    mensajeMesa="TU TURNO";
                    yield return Captura("Muchos");
                    AccionDomino(Pagina(1).center,true);
                    Exigir(pagina==1,"Avanzar mano");
                    AccionDomino(Pagina(-1).center,true);
                    Exigir(pagina==0,"Retroceder mano");
                }
                if(domino.Mesa.Count>=24 && larga<24){
                    larga=domino.Mesa.Count;
                    mensajeMesa="TU TURNO";
                    yield return Captura("Larga");
                }
            }
        }
        Exigir(maximo>=15 && larga>=24,"Repartos largos");
        bool salidaVista=false,cierreVisto=false;
        for(int semilla=0;semilla<300 && (!salidaVista || !cierreVisto);semilla++){
            domino=new Domino(semilla);
            while(domino.Estado==Domino.Fin.EnJuego){
                int i=domino.Elegir(out bool izq);
                if(i<0)domino.RobarOPasar();else domino.Poner(i,izq);
            }
            if(!cierreVisto && domino.Estado==Domino.Fin.Cierre){
                yield return EnsayoConteo("SumaCierre");cierreVisto=true;
            }
            if(!salidaVista && domino.Estado==Domino.Fin.Salida){
                yield return EnsayoConteo("SumaSalida");salidaVista=true;
            }
        }
        Exigir(cierreVisto && salidaVista,"Conteo de salida y cierre");
        Debug.Log($"Máximos de interfaz {maximo} y {larga}");
        Patio();
        Exigir(piezas.muestra.activeSelf,"Reponer la mesa");
        AccionPatio(AccesoJuego(1).center,true,true,false);
        while(EnMovimiento)yield return null;
        AccionPatio(PlayButton.center,true,true,false);
        yield return new WaitForSeconds(.8f);
        Exigir(mode==Mode.Sapo && !piezas.domino.activeInHierarchy && !piezas.vitrina.activeInHierarchy,"Carril de sapo");
        yield return Captura("RayaSapo");
        Patio();
        AccionPatio(AccesoJuego(0).center,true,true,false);
        while(EnMovimiento)yield return null;
        AccionPatio(PlayButton.center,true,true,false);
        yield return new WaitForSeconds(2.9f);
        Exigir(mode==Mode.Ready && !piezas.solar.activeInHierarchy,"Cancha de tejo");
        yield return Captura("RayaTejo");
        Patio();
        var perfilAntes=JsonUtility.ToJson(liga);
        Visitar(EstacionesPatio.Lugar.Tejo);
        while(EnMovimiento)yield return null;
        AccionPatio(ElegirDos.center,true,true,false);
        Exigir(Dos,"Selector humano");
        int segundoPrevio=Rival;
        Rival=jugador==10?5:10;
        LlenarGrada();
        yield return Captura("Dos");
        AccionPatio(PlayButton.center,true,true,false);
        SalirTarima();
        for(int i=0;i<10;i++){
            Exigir(turn==i%2 && mode==Mode.Ready && entregar && Humano,"Turno de tejo "+i);
            if(i==1)yield return Captura("Pasar");
            TocarRelevo();
            power=.68f;target=Tiro.Apuntar(0,power);
            PositionDisc();Fire();
            for(int j=0;mode==Mode.Flying && j<3000;j++)Simulate();
            Exigir(mode==Mode.Impact,"Impacto local");
            elapsed=2;
            yield return null;
        }
        Exigir(mode==Mode.Festejo,"Fin de tejo compartido");
        SalirTarima();
        Exigir(serieLocal.Total==1 && !serieLocal.abierta,"Primer partido de tejo");
        serieLocal.Anotar(10,0);
        Exigir(serieLocal.Total==1,"No se cuenta el mismo partido dos veces");
        yield return Captura("FinDos");
        Play();SalirTarima();
        Exigir(Dos && entregar && round==1 && turn==0 && points[0]+points[1]==0,"Revancha de tejo");
        yield return Captura("RevanchaTejo");
        yield return EnsayoJugada();
        Exigir(serieLocal.Total==1 && serieLocal.abierta,"Ver seis repeticiones mantiene la serie");
        Rival=segundoPrevio;
        Exigir(JsonUtility.ToJson(liga)==perfilAntes,"Repeticiones sin guardar partidas");
        Patio();
        Exigir(!Dos && !entregar && serieLocal.Total==0 && !serieLocal.abierta,"Salir de dos");
        Visitar(EstacionesPatio.Lugar.Sapo);
        while(EnMovimiento)yield return null;
        AccionPatio(ElegirDos.center,true,true,false);
        AccionPatio(PlayButton.center,true,true,false);
        for(int i=0;i<24;i++){
            Exigir(turn==i%12/6 && faseSapo==FaseSapo.Listo && entregar==(i%6==0) && Humano,"Turno de sapo "+i);
            if(i==6)yield return Captura("RelevoSapo");
            if(entregar)TocarRelevo();
            if(i==6)yield return Captura("SapoDos");
            power=.65f;target=Argolla.ApuntarJugador(0,power,0,true,tipoMesa);
            SoltarArgolla();
            for(int j=0;faseSapo==FaseSapo.Vuelo && j<3500;j++)AccionSapo(default,false,false,false);
            Exigir(faseSapo==FaseSapo.Resultado,"Resultado de argolla");
            elapsed=2;AccionSapo(default,false,false,false);
            if(i==11){
                Exigir(faseSapo==FaseSapo.Final && serieLocal.empates==1,"Primer empate");
                AccionSapo(PlayButton.center,true,true,false);
                AccionCambio(BackButton.center,true,true,false);
                Exigir(paused,"Pausa en el relevo");
                OnApplicationPause(true);OnApplicationPause(false);
                AccionPausa(PlayButton.center,true,false);
                Exigir(entregar && !paused && turn==0 && serieLocal.Total==1,"Suspender y reanudar el relevo");
            }
        }
        Exigir(faseSapo==FaseSapo.Final && points[0]==points[1] && serieLocal.empates==2 && serieLocal.Total==2,"Empate local");
        yield return Captura("FinSapoDos");
        AccionSapo(PlayButton.center,true,true,false);
        Exigir(Dos && entregar && turn==0 && points[0]+points[1]==0,"Revancha de sapo");
        Patio();
        Exigir(!Dos && !entregar && serieLocal.Total==0 && JsonUtility.ToJson(liga)==perfilAntes,"Sin recompensas ni copas locales");
        Debug.Log("Serie local OK · relevo, pausa, repeticiones, dos empates y salida al patio");
        Visitar(EstacionesPatio.Lugar.Domino);
        while(EnMovimiento)yield return null;
        AccionPatio(ModalidadMesa(1).center,true,true,false);
        yield return Captura("MesaCuatro");
        AccionPatio(ModalidadMesa(2).center,true,true,false);
        yield return Captura("CopaMesa");
        RutaMesa.semilla=78;
        AccionPatio(PlayButton.center,true,true,false);
        Exigir(EnCopaMesa && domino.Jugadores==4,"Abrir copa");
        for(int k=0;k<3;k++){
            for(int n=0;n<120 && domino.Estado==Domino.Fin.EnJuego;n++){
                if(k==0 && n==7)yield return Captura("Socio");
                if(domino.Turno!=0){esperaCPU=0;AccionDomino(default,false);continue;}
                int i=domino.Elegir(out bool izq);
                if(i<0){AccionDomino(CentroMesa.center,true);continue;}
                AccionDomino(LugarFicha(i).center,true);
                if(k==0 && n>=4 && n<12)yield return Captura("Parejas");
                AccionDomino(domino.Mesa.Count==0?CentroMesa.center:Extremo(izq).center,true);
            }
            Exigir(domino.Estado!=Domino.Fin.EnJuego,"Terminar pareja");
            if(k==0){
                for(int a=0;a<4;a++)Exigir(mesaAnimo[sillas[a]]!=Animo.Quieto,"Reacción de las parejas");
                yield return new WaitForSeconds(.32f);
                yield return Captura("FinParejas");
            }
            yield return EnsayoConteo("SumaParejas"+k);
            if(pasoMesa!=LigaDomino.Ruta.Resultado.Sigue)break;
            RutaMesa.semilla=331+k;
            AccionDomino(PlayButton.center,true);
        }
        Patio();
        var rutaEnsayo=LigaMesa.Actual(jugador,0);
        rutaEnsayo.copas=1;
        Visitar(EstacionesPatio.Lugar.Domino);
        while(EnMovimiento)yield return null;
        AccionPatio(CambiarTela.center,true,true,false);
        Exigir(tela==1,"Premio dominó");
        AccionPatio(PlayButton.center,true,true,false);
        yield return Captura("PremioMesa");
        Exigir(LigaSiloe.Leer(JsonUtility.ToJson(liga)).dominos.pano==1,"Conservar premio");
        Patio();
        Debug.Log("Dos OK · tejo 10 lanzamientos, sapo 24 argollas, cambio, empate y revancha");
    }
}
#endif
