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
    Texture2D insignia;
    float bienvenida;
    void PresentarJuego(){
        insignia=Resources.Load<Texture2D>("InsigniaPatio");
#if !PRUEBA_PATIO
        bienvenida=1.25f;
#endif
    }
    void Portada(){
        // La ciudad real permanece detrás del rótulo. Un toque lo retira.
        var anterior=GUI.color;
        GUI.color=new Color(1,1,1,Mathf.SmoothStep(0,1,bienvenida/.29f));
        Fill(new Rect(0,0,400,H),new Color(.08f,.02f,.1f,.72f));
        float y=H*.45f;
        float escala=146-16*Mathf.SmoothStep(0,1,(bienvenida-.85f)/.4f);
        if(insignia)Dibujo(insignia,Cuadro(new Vector2(200,y-58),escala),22);
        Title("JUEGOS DE CASA",y+57,31,gold);
        Title("CALI  •  COLOMBIA",y+96,16,paper);
        GUI.color=anterior;
    }
    Rect FinPractica=>Centrar(H-55,342,58);
    Rect Calidad(int i)=>new Rect(16+i*124,H*.274f,118,50);
    Rect Clase(int i)=>i==2?Centrar(H*.526f+61,350,50):
        new Rect(i==0 || i==3?25:204,H*.526f+(i>2?122:0)-25,171,50);
    Rect SalirEnsayo=>new Rect(12,16,86,51);
    bool volverAjustes,eraCiudad,compartidoPrevio;
    string RegresoEnsayo=>volverAjustes?"VOLVER A AJUSTES":"MI PATIO";
    void PracticarMesa(int juego,bool desdeAjustes){
        volverAjustes=desdeAjustes;
        eraCiudad=mode==Mode.Ciudad;
        compartidoPrevio=mismoCelular;
        mismoCelular=entregar=ajustes=paused=false;
        if(eraCiudad)ciudad.Ocultar();
        piezas.solar.SetActive(true);
        SalonVisible(juego==3);
        MostrarParques(juego==4);
        if(juego==3)JugarBillar(true);
        else JugarParques(true);
    }
    void FinEnsayo(){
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
    Rect GestoPractica=>Centrar(H*.46f,280,84);
    float MetaPractica=>leccion==0?.68f:.65f;
    void CargarCalidad(){
        LeerAyudas();
        anchoInicial=Screen.width;
        calidad=Mathf.Clamp(PlayerPrefs.GetInt(ClaveCalidad,1),0,2);
        AplicarCalidad();
    }
    void AplicarCalidad(){
        if(Application.platform!=RuntimePlatform.Android)return;
        int w=Mathf.Min(anchoInicial,anchos[calidad]);
        if(Screen.width!=w)Screen.SetResolution(w,Mathf.RoundToInt(w*(float)Screen.height/Screen.width),true);
    }
    void RevisarFormato(){
        if(anchoAnterior==Screen.width && altoAnterior==Screen.height)return;
        anchoAnterior=Screen.width;altoAnterior=Screen.height;
        if(mode==Mode.Patio || mode==Mode.Retos)VistaPatio();
        if(mode==Mode.Viaje)VistaViaje();
        if(mode==Mode.Parques)SobreParques();
        if(mode==Mode.Billar)salon.Encuadrar(court.cam,H,LongitudBillar,CentroBillar);
        if(mode==Mode.Ciudad && entrar==0)ciudad.Mostrar(MapaH/H);
    }
    void Preferencias(){
        Fill(new Rect(0,0,400,H),new Color(.08f,.035f,.128f,.95f));
        if(viendoAyudas){PanelAyudas();return;}
        Title("AJUSTES",H*.104f,30,gold);
        Button(AbrirAyudas,"AYUDAS",uva,14);
        Title("DETALLE GRÁFICO",H*.222f,16,paper);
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
        if(viendoAyudas){AccionAyudas(p,down);return;}
        if(down && AbrirAyudas.Contains(p)){viendoAyudas=true;return;}
        if(Input.GetKeyDown(KeyCode.Escape) || (down && FinPractica.Contains(p))){ajustes=false;return;}
        if(!down)return;
        for(int i=0;i<3;i++){
            if(Calidad(i).Contains(p)){
                calidad=i;
#if !PRUEBA_PATIO
                PlayerPrefs.SetInt(ClaveCalidad,calidad);
                PlayerPrefs.Save();
#endif
                AplicarCalidad();
                return;
            }
        }
        for(int i=0;i<5;i++){
            if(!Clase(i).Contains(p))continue;
            if(i<3)Ensenar(i,true);else PracticarMesa(i,true);
            return;
        }
    }
    void Ensenar(int juego,bool repetir=false){
        if(!repetir && ((practicados | Local.jugados)&(1<<juego))!=0)return;
        leccion=juego;acierto=tensando=false;ensayada=0;
        consejo=juego==2?"TOCA LA FICHA QUE ENCAJA":"EMPIEZA EN EL CÍRCULO";
    }
    void SalirPractica(){
        practicados|=1<<leccion;
#if !PRUEBA_PATIO
        PlayerPrefs.SetInt(ClavePractica,practicados);
        PlayerPrefs.Save();
#endif
        leccion=-1;tensando=false;
    }
    void AccionPractica(Vector2 p,bool down,bool held,bool up){
        if(Input.GetKeyDown(KeyCode.Escape) || (!tensando && down && FinPractica.Contains(p))){
            SalirPractica();return;
        }
        if(acierto)return;
        if(leccion==2){
            if(!down)return;
            if(Ejemplo(1).Contains(p)){acierto=true;consejo="¡BIEN! EL CINCO CON EL CINCO";}
            else if(Ejemplo(0).Contains(p))consejo="BUSCA CINCO PUNTOS";
            return;
        }
        if(Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
            tensando=false;ensayada=0;return;
        }
        if(down && GestoPractica.Contains(p)){
            tensando=true;inicioPractica=p.y;ensayada=0;
        }
        if(!tensando)return;
        ensayada=Mathf.Clamp01((p.y-inicioPractica)/(.24f*H));
        bool bien=Mathf.Abs(ensayada-MetaPractica)<=.065f;
        consejo=bien?"¡SUELTA!":ensayada<MetaPractica?"SIGUE BAJANDO":"SUBE UN POCO";
        if(up || !held){
            tensando=false;
            acierto=up && bien;
            consejo=acierto?"¡ESA ES LA FUERZA!":ensayada<MetaPractica?"UN POCO MÁS • REPITE":"UN POCO MENOS • REPITE";
        }
    }
    void PintarPractica(){
        Fill(new Rect(0,0,400,H),new Color(.065f,.024f,.105f,.91f));
        Title("PRÁCTICA • "+Negocio.Juegos[leccion],H*.099f,23,gold);
        Text(Centrar(H*.165f,380,29),"SIN PUNTOS • SIN GASTAR TURNOS",13,paper);
        if(leccion==2){
            Title("EL EXTREMO ES 5",H*.268f,20,paper);
            DibujarFicha(new Domino.Ficha(3,5),new Vector2(200,H*.37f),54,false,gold);
            for(int i=0;i<2;i++){
                var r=Ejemplo(i);
                Card(r,acierto && i==1?jade:uva,18);
                DibujarFicha(i==0?new Domino.Ficha(2,4):new Domino.Ficha(5,1),r.center,49,true,paper);
            }
        }else{
            Title("JALA HACIA ABAJO HASTA EL "+Mathf.RoundToInt(MetaPractica*100)+" %",H*.253f,16,paper);
            float y=H*.315f;
            Fill(Centrar(y,310,19),uva,10);
            Fill(new Rect(45,y-9,310*ensayada,18),gold,8);
            Fill(new Rect(45+310*MetaPractica-19,y-13,38,26),new Color(.01f,.9f,.51f,.74f),8);
            Text(Centrar(y,108,33),Mathf.RoundToInt(ensayada*100)+" %",17,paper,true);
            var c=GestoPractica.center;
            Fill(new Rect(c.x-3,c.y,6,H*.24f),uva,3);
            Dot(c+Vector2.up*(H*.24f*MetaPractica),22,jade);
            Dot(c,33,uva);Dot(c,28,ink);
            var actual=c+Vector2.up*(H*.24f*ensayada);
            Dot(actual,25,gold);Dot(actual,19,ink);
            Dibujo(Arte("flecha"),Cuadro(actual,27));
        }
        Title(consejo,H*.766f,16,gold);
        Text(Centrar(H*.823f,385,26),leccion==2?"En la mesa, elige ficha y luego extremo.":"En partida, suelta con la aguja en el centro.",13,paper);
        Button(FinPractica,acierto?(ajustes?"VOLVER A AJUSTES":"¡A JUGAR!"):"SALTAR PRÁCTICA",acierto?gold:uva,18);
    }
}
