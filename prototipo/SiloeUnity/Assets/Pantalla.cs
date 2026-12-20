using UnityEngine;

public sealed partial class Tejo {
    // Una cámara a pantalla completa. Solo los controles respetan el recorte.
    // El margen simétrico mantiene alineados la blanca y el centro del paño
    // incluso si el teléfono gira 180 grados sin cambiar de resolución.
    Vector2 margenUI;
    bool PanelVertical=>PanelDomino || (mode==Mode.Parques && VistaAncha &&
        (paused || entregar || cierreParques || AnchoVista<536));
    const float EscalaPanelVertical=400f/600f;
    Vector2 OrigenPanelVertical=>Vector2.right*(AnchoVista-400*EscalaPanelVertical)*.5f;
    bool AjustarMargen(Rect segura){
        var margen=Vector2.zero;
        if(segura.width>0 && segura.height>0){
            if(Screen.width>Screen.height)
                margen.x=Mathf.Max(0,Mathf.Max(segura.xMin,Screen.width-segura.xMax))*400f/Screen.height;
            else margen.y=Mathf.Max(0,Screen.height-segura.yMax)/Unit;
        }
        if(margen==margenUI)return false;
        margenUI=margen;
        return true;
    }
    Vector2 DesdeViewport(Vector3 v)=>new Vector2(v.x*Screen.width,(1-v.y)*Screen.height)/Unit-margenUI;
    Vector3 AlViewport(Vector2 p){
        var px=(p+margenUI)*Unit;
        return new Vector3(px.x/Screen.width,1-px.y/Screen.height,0);
    }
    void PantallaCompleta(){
#if UNITY_ANDROID && !UNITY_EDITOR
        using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity")){
            if(activity==null)return;
            activity.Call("runOnUiThread",new AndroidJavaRunnable(()=>{
                using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var actual=unity.GetStatic<AndroidJavaObject>("currentActivity"))
                using(var version=new AndroidJavaClass("android.os.Build$VERSION")){
                    if(actual==null)return;
                    using(var ventana=actual.Call<AndroidJavaObject>("getWindow")){
                        if(version.GetStatic<int>("SDK_INT")>=30){
                            ventana.Call("setDecorFitsSystemWindows",false);
                            using(var barras=ventana.Call<AndroidJavaObject>("getInsetsController"))
                            using(var tipos=new AndroidJavaClass("android.view.WindowInsets$Type")){
                                if(barras==null)return;
                                // BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE
                                barras.Call("setSystemBarsBehavior",2);
                                barras.Call("hide",tipos.CallStatic<int>("systemBars"));
                            }
                        }else{
                            using(var vista=ventana.Call<AndroidJavaObject>("getDecorView")){
                                // Android 8–10: diseño estable e inmersivo con ambas barras ocultas.
                                vista.Call("setSystemUiVisibility",0x1706);
                            }
                        }
                    }
                }
            }));
        }
#endif
    }
}
