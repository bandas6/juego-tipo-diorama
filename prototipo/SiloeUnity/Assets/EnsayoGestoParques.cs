#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayarGestoParques(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Parqués · "+caso);}
        PracticarMesa(4,false);
        Ver(ParquesAncho==(Screen.width>Screen.height),"formato");
        yield return Captura("CursoParques");
        var inicio=CentroPeon(0,0,out _);
        Vector2 sitio=DesdeViewport(court.cam.WorldToViewportPoint(EstacionesPatio.Tablero+new Vector3(-6,0,1)*(1.26f/13)));
        if(PanelVertical)sitio=(sitio-OrigenPanelVertical)/EscalaPanelVertical;
        Ver((inicio-sitio).sqrMagnitude<1,"tablero alineado con la salida");
        AccionParques(DadoParques(0).center,true);AnimarParques(1);AnimarParques(1);
        Ver(parques.Pares && parques.Salieron,"lanzar tocando el dado");
        AccionParques(DadoParques(1).center,true);
        var origen=CentroPeon(0,1,out _);
        var meta=MetaPeon(1);
        GestoParques(origen,true,true,false);GestoParques(AreaTablero.center,false,false,true);
        Ver(parques.Usados==0 && peonEnMano<0,"cancelar fuera de destino");
        GestoParques(origen,true,true,false);GestoParques(meta,false,true,false);
        InterrumpirGesto();GestoParques(meta,false,false,true);
        Ver(parques.Usados==0,"interrupción");
        GestoParques(origen,true,true,false);GestoParques(meta,false,true,false);GestoParques(meta,false,false,true);
        AnimarParques(1);
        Ver(parques.Avance(0,1)==3 && dadoActivo==0,"primer arrastre");
        yield return Captura("RutaParques");
        origen=CentroPeon(0,1,out _);
        GestoParques(origen,true,true,false);GestoParques(origen,false,false,true);AnimarParques(1);
        Ver(cierreParques && parques.Avance(0,1)==6,"toque y segundo dado");
        yield return Captura("SeguroParques");
        JugarParques();
        IniciarParques(311);
        yield return Captura("IniciarParques");
        AccionParques(PausaMesa.center,true);
        Ver(paused,"pausa");
        AccionPausa(PlayButton.center,true,false);
        Ver(!paused && parques.Tiradas==0,"volver");
        parques.Lanzar(4,4);
        AccionParques(DadoParques(0).center,true);
        AccionParques(FichaParques(1).center,true);AnimarParques(1);
        yield return Captura("JugadaParques");
        AccionParques(FichaParques(1).center,true);AnimarParques(1);
        Ver(parques.Avance(0,1)==8 && parques.Turno==0,"repetir por pares");
        IniciarParques(312);
        void Ronda(int a,int b){
            Ver(parques.Lanzar(a,b) && parques.Mover(0,0) && parques.Mover(1,0),"preparar captura");
        }
        Ronda(1,2);Ronda(1,2);Ronda(6,6);
        Ver(parques.Lanzar(5,5) && parques.Mover(0,0) && parques.CapturaPosible(1,0),"captura a cinco pasos");
        AccionParques(DadoParques(1).center,true);
        yield return Captura("CapturaParques");
        GestoParques(MetaPeon(0),true,true,false);
        Ver(regresandoACasa==4 && parques.Capturas==1 && parques.Avance(1,0)==-1,"regreso a casa del rival");
        AnimarParques(2);
        Ver(parques.Turno==0 && parques.Lanzar(1,4),"paso corto");
        AccionParques(DadoParques(0).center,true);
        GestoParques(MetaPeon(1),true,true,false);
        Ver(parques.Avance(0,1)==1 && parques.Usados==1,"destino de un solo paso");
        Debug.Log("Arrastre de peones OK · dados, toque, cancelar, interrumpir, meta y pausa");
        yield return EnsayarFamilia();
    }
}
#endif
