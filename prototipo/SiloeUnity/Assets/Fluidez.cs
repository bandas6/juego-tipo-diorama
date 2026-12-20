using System;
using UnityEngine;

// Solo datos agregados del juego en el registro local. No se crean archivos ni identificadores.
public sealed class Fluidez {
    public enum Vista { Ninguna, Cali, Patio, Tejo, Sapo, Domino, Billar, Parques, Canicas, Ruta, Cucunuba }
    public readonly struct Ventana {
        public readonly Vista vista;
        public readonly int ancho,alto,tope,cuadros,p95,maximo,lentos,movimiento;
        public readonly long micros;
        public Ventana(Fluidez f){
            vista=f.vista;ancho=f.ancho;alto=f.alto;tope=f.tope;
            cuadros=f.cuadros;micros=f.micros;maximo=f.maximo;
            lentos=f.lentos;movimiento=f.movimiento;
            int acumulado=0;
            int objetivo=(95*cuadros+99)/100;
            p95=0;
            for(int i=1;i<f.histograma.Length;i++){
                acumulado+=f.histograma[i];
                if(acumulado>=objetivo){p95=i;break;}
            }
        }
        public override string ToString()=>
            $"Siloe cuadros v1 {vista} {ancho}x{alto} tope={tope} n={cuadros} us={micros} p95ms={p95} maxms={maximo} lentos={lentos} mov={movimiento}";
    }
    // Cubetas de un milisegundo. 1001 significa que el percentil supera un segundo.
    readonly int[] histograma=new int[1002];
    Vista vista;
    int ancho,alto,tope,cuadros,maximo,lentos,movimiento;
    long micros;
    double espera;
    void Vaciar(){
        if(cuadros>0)Array.Clear(histograma,0,histograma.Length);
        cuadros=maximo=lentos=movimiento=0;
        micros=0;
    }
    public void Cortar(){
        vista=Vista.Ninguna;
        Vaciar();
    }
    public bool Anotar(Vista escena,int w,int h,int fps,double dt,bool activo,out Ventana ventana){
        ventana=default;
        if(escena==Vista.Ninguna || fps<=0 || w<=0 || h<=0 || !(dt>0) || double.IsInfinity(dt)){
            Cortar();
            return false;
        }
        if(escena!=vista || ancho!=w || alto!=h || fps!=tope){
            Vaciar();
            vista=escena;ancho=w;alto=h;tope=fps;
            espera=.35;
            return false;
        }
        if(espera>0){espera-=dt;return false;}
        int us=(int)Math.Max(1,Math.Min(1000000000,Math.Round(dt*1000000)));
        int ms=(us+999)/1000;
        histograma[Math.Min(1001,ms)]++;
        micros+=us;cuadros++;
        maximo=Math.Max(maximo,ms);
        if((long)us*fps>1500000)lentos++;
        if(activo)movimiento++;
        if(micros<4000000)return false;
        ventana=new Ventana(this);
        Vaciar();
        return true;
    }
}

public sealed partial class Tejo {
    readonly Fluidez fluidez=new Fluidez();
    void OnApplicationFocus(bool foco){
        fluidez.Cortar();
        if(!foco)InterrumpirGesto();
        else{
            PantallaCompleta();
            if(MesaGiratoria)reintentarGiro=true;
        }
    }
    Fluidez.Vista VistaMedida(out bool activo){
        activo=false;
        if(paused || bienvenida>0 || revelar>0 || entregar || leccion>=0 || ajustes)return Fluidez.Vista.Ninguna;
#if UNITY_ANDROID && !UNITY_EDITOR
        if(!Application.isFocused)return Fluidez.Vista.Ninguna;
#endif
        switch(mode){
            case Mode.Viaje:
                if(CalleRuta && !viendoRecuerdo && !verDuelos && panelRuta==PanelRuta.Mapa){
                    activo=recorriendo;
                    return Fluidez.Vista.Ruta;
                }
                if(puertas!=null && !puertas.Fin && !viendoRecuerdo){
                    activo=halandoPuerta || puertas.rodando;
                    return Fluidez.Vista.Cucunuba;
                }
                if(canicas==null || canicas.fin || viendoRecuerdo)break;
                activo=canicas.rodando || apuntandoCanica;
                return Fluidez.Vista.Canicas;
            case Mode.Ciudad:
                if(entrar==0)return Fluidez.Vista.Cali;
                break;
            case Mode.Patio:
                if(!EnDetalle && !EnMovimiento)return Fluidez.Vista.Patio;
                break;
            case Mode.Ready: case Mode.Aim: case Mode.RivalAim: case Mode.Flying: case Mode.Impact:
                activo=mode!=Mode.Ready;
                return Fluidez.Vista.Tejo;
            case Mode.Sapo:
                if(faseSapo==FaseSapo.Final || puntosAbiertos)break;
                activo=faseSapo!=FaseSapo.Listo;
                return Fluidez.Vista.Sapo;
            case Mode.Domino:
                if(domino.Estado!=Domino.Fin.EnJuego)break;
                activo=arrastrandoFicha || Time.time-reparto<.55f || Time.time-golpeFicha<.36f;
                return Fluidez.Vista.Domino;
            case Mode.Billar:
                if(faseBillar==FaseBillar.Final || leccionBillar)break;
                activo=faseBillar==FaseBillar.Rodar || faseBillar==FaseBillar.Impulsar;
                return Fluidez.Vista.Billar;
            case Mode.Parques:
                if(cierreParques || leccionParques)break;
                activo=leyendoDados || animado>=0 || llevandoPeon;
                return Fluidez.Vista.Parques;
        }
        return Fluidez.Vista.Ninguna;
    }
#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
    Fluidez.Vista ultimaMedida;
#endif
    void MedirCuadro(){
        var escena=VistaMedida(out bool activo);
        if(fluidez.Anotar(escena,Screen.width,Screen.height,Application.targetFrameRate,Time.unscaledDeltaTime,activo,out var muestra)){
            Debug.Log(muestra.ToString());
#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
            if(muestra.movimiento>0 || muestra.vista==Fluidez.Vista.Patio || muestra.vista==Fluidez.Vista.Cali)
                ultimaMedida=muestra.vista;
#endif
        }
    }
}
