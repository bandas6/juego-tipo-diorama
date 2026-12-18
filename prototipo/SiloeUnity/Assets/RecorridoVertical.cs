using UnityEngine;

public sealed partial class Tejo {
    bool recorriendo,ajustando;
    float tramo,partidaTramo,finTramo,tiempoTramo,duracionTramo;
#if UNITY_ANDROID && !UNITY_EDITOR
    int cuadroRuta;
    float inicioTrayecto;
#endif
    bool CalleSalento=>mode==Mode.Viaje && EnSalento && !dentroZaguan;
    bool EnMauro=>escalaViaje==Pasaporte.Altagracia;
    bool EnVera=>escalaViaje==Pasaporte.Caldas;
    bool EnFinca=>escalaViaje==Pasaporte.Cucunuba;
    bool VisitaLocal=>EnSalento || EnMauro || EnVera || EnFinca;
    const int UltimaParada=6;
    bool PlazaNorte=>VisitaLocal || plazaCiudad;
    bool CalleRuta=>mode==Mode.Viaje && PlazaNorte && !dentroZaguan;
    bool SobreRuta=>mode==Mode.Ciudad || CalleRuta;
    int ParadaActual=>mode==Mode.Ciudad?0:Pasaporte.Posicion(escalaViaje)+1;
    bool plazaCiudad;
    // El panel de origen se retira y no reaparece sobre el destino al sostener el dedo.
    float Despeje=>recorriendo?Mathf.SmoothStep(0,1,Mathf.Abs(tramo-ParadaActual)*3.25f)*(H-MapaH+14):0;

    void MostrarTramo(float t){
#if UNITY_ANDROID && !UNITY_EDITOR
        if(!recorriendo){cuadroRuta=Time.frameCount;inicioTrayecto=Time.realtimeSinceStartup;}
#endif
        tramo=Mathf.Clamp(t,0,UltimaParada);
        recorriendo=true;
        Application.targetFrameRate=30;
        float extra=Mathf.Min(Despeje,H-MapaH);
        ciudad.Recorrer(ProporcionMapa+extra/AltoPantalla,tramo,0,extra);
    }
    void AjustarTramo(float destino){
        partidaTramo=recorriendo?tramo:ParadaActual;
        if(destino==ParadaActual && Mathf.Approximately(partidaTramo,destino)){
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
        else if(CalleRuta)VistaViaje();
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
            if(finTramo!=ParadaActual){MoverRuta((int)finTramo-1);revelar=0;}
            else CancelarEncuadre();
        }
        return true;
    }
    void CancelarEncuadre(){
        if(mode==Mode.Ciudad)ciudad.Mostrar(ProporcionMapa);
        else VistaViaje();
    }
    void IrPorCarretera(int destino){
        if(!CamaraEstable && SobreRuta && destino<UltimaParada && Mathf.Abs(destino+1-ParadaActual)==1)
            AjustarTramo(destino+1);
        else MoverRuta(destino);
    }
    void IndicadorTramo(){
        int sur=Mathf.Min(ParadaActual,Mathf.FloorToInt(tramo),UltimaParada-1);
        float avance=tramo-sur;
        var r=Centrar(32,228,40);
        Card(r,ink,13);
        Text(new Rect(90,13,106,23),sur==0?"CALI":Pasaporte.Nombres[Pasaporte.Ruta[sur-1]],12,avance<.5f?gold:paper);
        Text(new Rect(204,13,106,23),Pasaporte.Nombres[Pasaporte.Ruta[sur]],12,avance>=.5f?gold:paper);
        Fill(new Rect(145,39,110,4),uva,2);
        Fill(new Rect(145,39,110*avance,4),gold,2);
        Dot(new Vector2(145+110*avance,41),5,gold);
    }
}
