using UnityEngine;

public sealed partial class Tejo {
    bool recorriendo,ajustando;
    float tramo,partidaTramo,finTramo,tiempoTramo,duracionTramo;
#if UNITY_ANDROID && !UNITY_EDITOR
    int cuadroRuta;
    float inicioTrayecto;
#endif
    bool CalleSalento=>mode==Mode.Viaje && EnSalento && !dentroZaguan;
    bool SobreRuta=>mode==Mode.Ciudad || CalleSalento;

    void MostrarTramo(float t){
#if UNITY_ANDROID && !UNITY_EDITOR
        if(!recorriendo){cuadroRuta=Time.frameCount;inicioTrayecto=Time.realtimeSinceStartup;}
#endif
        tramo=Mathf.Clamp01(t);
        recorriendo=true;
        Application.targetFrameRate=30;
        // El pie conserva sus controles hasta confirmar el cambio de destino.
        float vista=mode==Mode.Ciudad?ProporcionMapa:1-PieViaje/AltoPantalla;
        ciudad.Recorrer(vista,tramo);
    }
    void AjustarTramo(float destino){
        partidaTramo=recorriendo?tramo:CalleSalento?1:0;
        MostrarTramo(partidaTramo);
        finTramo=destino;
        tiempoTramo=0;
        duracionTramo=.13f+.85f*Mathf.Abs(finTramo-partidaTramo);
        ajustando=true;
    }
    void CancelarRuta(){
        gestoRuta=false;
        if(!recorriendo)return;
        ajustando=recorriendo=false;
        Application.targetFrameRate=20;
        if(mode==Mode.Ciudad)ciudad.Mostrar(ProporcionMapa);
        else if(CalleSalento)VistaViaje();
    }
    bool ActualizarTramo(bool atras){
        if(!recorriendo)return false;
        if(atras){CancelarRuta();return true;}
        if(!ajustando)return false;
        tiempoTramo+=Time.unscaledDeltaTime;
        MostrarTramo(Mathf.SmoothStep(partidaTramo,finTramo,tiempoTramo/duracionTramo));
        if(tiempoTramo>=duracionTramo){
            ajustando=recorriendo=false;
            Application.targetFrameRate=20;
#if UNITY_ANDROID && !UNITY_EDITOR
            float segundos=Time.realtimeSinceStartup-inicioTrayecto;
            Debug.Log($"Siloe ruta D hasta {finTramo} cuadros {Time.frameCount-cuadroRuta} ms {Mathf.RoundToInt(segundos*1000)}");
#endif
            if(CalleSalento && finTramo==0){MoverRuta(-1);revelar=0;}
            else if(mode==Mode.Ciudad && finTramo==1)MoverRuta(0);
        }
        return true;
    }
    void IrPorCarretera(int destino){
        if(!CamaraEstable && (mode==Mode.Ciudad && destino==0 || CalleSalento && destino==-1))
            AjustarTramo(destino+1);
        else MoverRuta(destino);
    }
    void IndicadorTramo(){
        var r=Centrar(42,266,46);
        Card(r,ink,15);
        Text(new Rect(r.x+6,20,53,44),"CALI",14,tramo<.5f?gold:paper);
        Text(new Rect(r.xMax-90,20,86,44),"SALENTO",14,tramo>=.5f?gold:paper);
        Fill(new Rect(131,40,108,4),uva,2);
        Fill(new Rect(131,40,108*tramo,4),gold,2);
        Dot(new Vector2(131+108*tramo,42),7,gold);
    }
}
