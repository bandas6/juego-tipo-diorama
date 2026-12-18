using UnityEngine;

public sealed partial class Tejo {
    bool BillarAncho=>mode==Mode.Billar && Screen.width>Screen.height;
    float AnchoVista=>BillarAncho?Screen.width/Unit-2*margenUI.x:400;
    Rect CentroAncho(float y,float ancho,float alto)=>new Rect((AnchoVista-ancho)*.5f,y-alto*.5f,ancho,alto);
    float limiteGiro;
    bool reintentarGiro;
    bool ladoDerecho;
    float estableDesde=-1;
    bool CambiarLado(DeviceOrientation lado,bool ocupado,float ahora){
        if(ocupado || lado!=(ladoDerecho?DeviceOrientation.LandscapeLeft:DeviceOrientation.LandscapeRight)){
            estableDesde=-1;
            return false;
        }
        if(estableDesde<0)estableDesde=ahora;
        if(ahora-estableDesde<.45f)return false;
        estableDesde=-1;
        ladoDerecho=!ladoDerecho;
        return true;
    }
    bool EnGiroPantalla=>Application.platform==RuntimePlatform.Android && Time.unscaledTime<limiteGiro &&
        (mode==Mode.Billar)!=(Screen.width>Screen.height);
    void OrientarPantalla(){
        if(mode!=Mode.Billar && court!=null)court.cam.nearClipPlane=.04f;
#if UNITY_ANDROID && !UNITY_EDITOR
        estableDesde=-1;
        ladoDerecho=Input.deviceOrientation==DeviceOrientation.LandscapeRight;
        PedirOrientacion();
#endif
    }
#if UNITY_ANDROID && !UNITY_EDITOR
    void PedirOrientacion(){
        limiteGiro=Time.unscaledTime+2;
        reintentarGiro=true;
        Screen.orientation=mode!=Mode.Billar?ScreenOrientation.Portrait:
            ladoDerecho?ScreenOrientation.LandscapeRight:ScreenOrientation.LandscapeLeft;
    }
#endif
    void ComprobarGiro(){
#if UNITY_ANDROID && !UNITY_EDITOR
        if(BillarAncho && Application.isFocused){
            bool ocupado=Input.touchCount!=0 || Input.GetMouseButton(0) || potenciaBillar ||
                faseBillar==FaseBillar.Impulsar || faseBillar==FaseBillar.Rodar;
            if(CambiarLado(Input.deviceOrientation,ocupado,Time.unscaledTime))PedirOrientacion();
        }
        if(!reintentarGiro || Time.unscaledTime<limiteGiro-1.5f)return;
        reintentarGiro=false;
        PantallaCompleta();
        bool horizontal=mode==Mode.Billar;
        string tipo=!horizontal?"SCREEN_ORIENTATION_PORTRAIT":
            ladoDerecho?"SCREEN_ORIENTATION_REVERSE_LANDSCAPE":"SCREEN_ORIENTATION_LANDSCAPE";
        // Algunos Android conservan la orientación inicial de GameActivity.
        // Pedir el cambio solo para la actividad del juego.
        using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity")){
            if(activity==null)return;
            activity.Call("runOnUiThread",new AndroidJavaRunnable(()=>{
                using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var actual=unity.GetStatic<AndroidJavaObject>("currentActivity"))
                using(var info=new AndroidJavaClass("android.content.pm.ActivityInfo")){
                    if(actual==null)return;
                    int pedido=info.GetStatic<int>(tipo);
                    if(actual.Call<int>("getRequestedOrientation")!=pedido)actual.Call("setRequestedOrientation",pedido);
                }
            }));
        }
#endif
    }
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
