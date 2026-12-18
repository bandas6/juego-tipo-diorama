using UnityEngine;

public sealed partial class Tejo {
    bool BillarAncho=>mode==Mode.Billar && Screen.width>Screen.height;
    static bool AdmiteGiro(Mode m)=>m==Mode.Billar || m==Mode.Domino || m==Mode.Parques;
    bool MesaGiratoria=>AdmiteGiro(mode);
    bool VistaAncha=>MesaGiratoria && Screen.width>Screen.height;
    float AnchoVista=>VistaAncha?Screen.width/Unit-2*margenUI.x:400;
    Rect CentroAncho(float y,float ancho,float alto)=>new Rect((AnchoVista-ancho)*.5f,y-alto*.5f,ancho,alto);
    float limiteGiro;
    bool reintentarGiro,giroBloqueado;
    float liberarGiro;
    bool CambioDeBloqueo(bool ocupado,float ahora){
        if(ocupado)liberarGiro=ahora+.45f;
        bool bloquear=ocupado || ahora<liberarGiro;
        if(giroBloqueado==bloquear)return false;
        giroBloqueado=bloquear;
        return true;
    }
    // Ambos formatos son jugables. Solo al salir esperamos al patio vertical.
    bool EnGiroPantalla=>Application.platform==RuntimePlatform.Android && !MesaGiratoria &&
        Time.unscaledTime<limiteGiro && Screen.width>Screen.height;
    void OrientarPantalla(){
        if(mode!=Mode.Billar && court!=null)court.cam.nearClipPlane=.04f;
#if UNITY_ANDROID && !UNITY_EDITOR
        giroBloqueado=false;
        liberarGiro=0;
        limiteGiro=Time.unscaledTime+2;
        reintentarGiro=true;
        // No forzar un paso por horizontal cuando el jugador entra en vertical.
        if(MesaGiratoria){
            Screen.autorotateToPortrait=true;
            Screen.autorotateToPortraitUpsideDown=false;
            Screen.autorotateToLandscapeLeft=true;
            Screen.autorotateToLandscapeRight=true;
            Screen.orientation=ScreenOrientation.AutoRotation;
        }else{
            Screen.orientation=ScreenOrientation.Portrait;
        }
        AplicarOrientacion();
#endif
    }
    void ComprobarGiro(){
#if UNITY_ANDROID && !UNITY_EDITOR
        if(!Application.isFocused)return;
        SincronizarSuperficie();
        bool aplicar=reintentarGiro && Time.unscaledTime>=limiteGiro-1.5f;
        if(aplicar){
            reintentarGiro=false;
            PantallaCompleta();
        }
        if(MesaGiratoria){
            bool golpe=mode==Mode.Billar && (potenciaBillar ||
                faseBillar==FaseBillar.Impulsar || faseBillar==FaseBillar.Rodar);
            bool ocupado=Input.touchCount!=0 || Input.GetMouseButton(0) || golpe;
            aplicar|=CambioDeBloqueo(ocupado,Time.unscaledTime);
        }
        if(aplicar)AplicarOrientacion();
#endif
    }
#if UNITY_ANDROID && !UNITY_EDITOR
    float revisarSuperficie;
    // Con una resolución reducida, algunos Android giran la ventana antes
    // que el búfer de Unity. Recuperar el formato sin modificar la calidad.
    void SincronizarSuperficie(){
        if(Time.unscaledTime<revisarSuperficie)return;
        if(!MesaGiratoria && Screen.width<=Screen.height)return;
        revisarSuperficie=Time.unscaledTime+.24f;
        int rotacion;
        using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity")){
            if(activity==null)return;
            using(var manager=activity.Call<AndroidJavaObject>("getWindowManager"))
            using(var display=manager.Call<AndroidJavaObject>("getDefaultDisplay")){
                rotacion=display.Call<int>("getRotation");
            }
        }
        bool ancho=(rotacion&1)!=0;
        if(ancho==(Screen.width>Screen.height) || (!MesaGiratoria && ancho))return;
        int w=Screen.height,h=Screen.width;
        Screen.orientation=!ancho?ScreenOrientation.Portrait:
            rotacion==3?ScreenOrientation.LandscapeRight:ScreenOrientation.LandscapeLeft;
        Screen.SetResolution(w,h,true);
        revisarSuperficie=Time.unscaledTime+.55f;
        limiteGiro=Time.unscaledTime+2;
        reintentarGiro=true;
        Debug.Log("Siloe sincronizar "+mode+" "+w+"x"+h);
    }
    void AplicarOrientacion(){
        string tipo=!MesaGiratoria?"SCREEN_ORIENTATION_PORTRAIT":
            giroBloqueado?"SCREEN_ORIENTATION_LOCKED":"SCREEN_ORIENTATION_SENSOR";
        using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity")){
            if(activity==null)return;
            activity.Call("runOnUiThread",new AndroidJavaRunnable(()=>{
                using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var actual=unity.GetStatic<AndroidJavaObject>("currentActivity"))
                using(var info=new AndroidJavaClass("android.content.pm.ActivityInfo")){
                    if(actual==null)return;
                    int pedido=info.GetStatic<int>(tipo);
                    if(actual.Call<int>("getRequestedOrientation")!=pedido){
                        actual.Call("setRequestedOrientation",pedido);
                        Debug.Log("Siloe giro "+tipo);
                    }
                }
            }));
        }
    }
#endif
    void BarraSuperior(){
        if(leccionBillar)Button(SalirEnsayo,"SALIR",uva,15);
        else{
            Card(PausaMesa,ink,13);
            for(int i=-1;i<=1;i+=2)Fill(new Rect(PausaMesa.center.x+i*6-3,17,6,19),paper,2);
        }
        var centro=AnchoVista*.5f;
        Card(CentroAncho(25,367,44),ink,14);
        if(leccionBillar || retoIndividual){
            string texto=leccionBillar?"ENSAYO   •   TRES BANDAS":"TIRO "+round+" / 5   •   TÚ "+points[0]+(aceptado?"   •   META "+visita.marca:"   •   RETO");
            Text(CentroAncho(25,355,42),texto,16,gold);
            return;
        }
        for(int j=0;j<2;j++){
            int lado=2*j-1;
            float x=centro+lado*160;
            bool activo=j==turn;
            RetratoMesa(j==0?jugador:Rival,Cuadro(new Vector2(x,25),34),false);
            var nombre=Dos?"J"+(j+1):j==0?"TÚ":"CPU";
            if(pool==null)nombre+="  "+points[j];
            Text(Cuadro(new Vector2(centro+lado*112,25),58),nombre,14,activo?gold:paper);
            if(activo)Fill(new Rect(centro+lado*127-45,44,90,3),gold,2);
        }
        if(pool==null){
            Text(CentroAncho(15,164,22),NombreBillar,12,paper);
            Text(CentroAncho(33,164,22),round+" / "+TandasBillar,14,gold);
        }else{
            int n=faseBillar==FaseBillar.Apuntar && !colocandoBlanca && Humano?pool.Guia(dirBillar,out _):0;
            float cx=centro-(n>0?16:0);
            Text(new Rect(cx-66,5,132,19),NombreBillar,11,paper);
            Text(new Rect(cx-66,22,132,22),ObjetivoPool(turn),13,gold);
            if(n>0){
                var p=new Vector2(centro+62,25);
                Dot(p,18,pool.Legal(turn,n)?jade:red);
                FichaPool(p,n,14);
            }
        }
    }
    void FranjaBillar(){
        Fill(new Rect(0,346,AnchoVista,54),ink);
    }
    void PintarBillarAncho(){
        if(paused){PausaHorizontal();return;}
        if(entregar){RelevoHorizontal();return;}
        if(faseBillar==FaseBillar.Final){FinalHorizontal();return;}
        BarraSuperior();
        bool listo=faseBillar==FaseBillar.Apuntar;
        if(mirandoBillar)DibujarRecorrido();
        FranjaBillar();
        if(listo && Humano){
            if(colocandoBlanca){
                Text(new Rect(0,349,(AnchoVista-195)*.5f,48),"BLANCA EN MANO",14,gold);
                Text(new Rect(AnchoVista*.5f+98,349,(AnchoVista-196)*.5f,48),"TOCA EL PAÑO PARA MOVER",12,paper);
                Button(ConfirmarBlanca,"APUNTAR",jade,17);
                return;
            }
            if(leccionBillar){
                var blanco=BlancoLeccion;
                Dot(blanco,17,ink);
                bool alineado=(dirBillar-RumboLeccion).sqrMagnitude<1e-8f;
                Dot(blanco,14,alineado?jade:gold);Dot(blanco,10,salon.FondoPaño);
                var pista=new Rect(AnchoVista-119,5,112,43);
                Card(pista,ink,11);
                Text(pista,alineado?"CARGA 91 %":"TOCA EL ARO",12,gold);
            }
            if(pool!=null)GuiaPool();else GuiaBillar();
            PanelTaco();
            return;
        }
        bool fin=faseBillar==FaseBillar.Resultado;
        float botones=fin?(pool==null?(EsperarBillar?281:182):EsperarBillar?144:0):0;
        string estado=fin?(pool!=null?pool.Motivo:MotivoBillar()):listo?Nombres[Rival]+" APUNTA":"BOLAS EN JUEGO";
        string detalle=pool==null?
            (carambola.Libre?"LIBRE":carambola.Bandas==1?"1 BANDA":carambola.Bandas+" BANDAS")+"    •    "+carambola.Tocadas+" DE 2 BOLAS":
            fin && pool.Falta && pool.Ganador<0?"FALTA  •  BLANCA EN MANO":
            listo?ObjetivoPool(turn):"PRIMER TOQUE  "+(pool.Primera>0?pool.Primera.ToString():"—")+"     •     ENTRARON  "+pool.Metidas;
        Text(new Rect(0,348,AnchoVista-botones,27),estado,16,gold);
        Text(new Rect(0,373,AnchoVista-botones,21),detalle,12,paper);
        if(fin && pool==null)Button(BotonRecorrido,mirandoBillar?(PausaDeTiro?"VOLVER":"SEGUIR"):"VER RECORRIDO",mirandoBillar?gold:uva,14);
        if(EsperarBillar)Button(pool==null?SeguirBillar:SeguirPool,"SEGUIR",gold,15);
    }
}
