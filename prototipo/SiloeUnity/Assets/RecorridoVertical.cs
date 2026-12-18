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
    // El panel de origen se retira y no reaparece sobre el destino al sostener el dedo.
    float Despeje=>recorriendo?Mathf.SmoothStep(0,1,(CalleSalento?1-tramo:tramo)*3.25f)*(H-MapaH+14):0;

    void MostrarTramo(float t){
#if UNITY_ANDROID && !UNITY_EDITOR
        if(!recorriendo){cuadroRuta=Time.frameCount;inicioTrayecto=Time.realtimeSinceStartup;}
#endif
        tramo=Mathf.Clamp01(t);
        recorriendo=true;
        Application.targetFrameRate=30;
        float extra=Mathf.Min(Despeje,H-MapaH);
        ciudad.Recorrer(ProporcionMapa+extra/AltoPantalla,tramo,0,extra);
    }
    void AjustarTramo(float destino){
        partidaTramo=recorriendo?tramo:CalleSalento?1:0;
        if(destino==(CalleSalento?1:0) && Mathf.Approximately(partidaTramo,destino)){
            CancelarRuta();
            return;
        }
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
        var r=Centrar(32,142,40);
        Card(r,ink,13);
        Text(new Rect(137,13,45,23),"CALI",12,tramo<.5f?gold:paper);
        Text(new Rect(186,13,80,23),"SALENTO",12,tramo>=.5f?gold:paper);
        Fill(new Rect(145,39,110,4),uva,2);
        Fill(new Rect(145,39,110*tramo,4),gold,2);
        Dot(new Vector2(145+110*tramo,41),5,gold);
    }
}
