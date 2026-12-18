using UnityEngine;

public sealed partial class Tejo {
    void GuardarMovimientoInicio(){
#if UNITY_ANDROID && !UNITY_EDITOR
        using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))
        using(var inicio=new AndroidJavaClass("com.unity3d.player.EntradaPatio"))
            inicio.CallStatic("preferencia",activity,CamaraEstable);
#endif
    }
#if UNITY_ANDROID && !UNITY_EDITOR
    System.Collections.IEnumerator RetirarCarga(){
        // Esperar al envío del primer cuadro de la cámara y su interfaz.
        yield return new WaitForEndOfFrame();
        yield return null;
        using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))
        using(var inicio=new AndroidJavaClass("com.unity3d.player.EntradaPatio")){
            inicio.CallStatic("listo",activity,CamaraEstable);
            inicio.CallStatic("preferencia",activity,CamaraEstable);
        }
    }
#endif
}
