#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoGiraMesa(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Gira dominó · "+caso);}
        void Tocar(Rect r)=>AccionPatio(r.center,true,true,false);
        void Viaje(Rect r)=>AccionViaje(r.center,true);
        void Mesa(Rect r)=>AccionDomino(r.center,true);
        void JugarMano(int ganador){
            // Solo se fija el reparto. La partida real recibe los mismos toques que en el teléfono.
            int semilla=1;
            for(;semilla<4000;semilla++){
                var d=new Domino(semilla,4,0);
                for(int paso=0;d.Estado==Domino.Fin.EnJuego;paso++){
                    Ver(paso<116,"simulación finita");
                    int pos=d.Turno;
                    int i=pos==0?d.Elegir(out bool izq):d.Elegir(out izq,DominoViaje.Nivel(escalaViaje,pos),sillas[pos]);
                    if(i<0)d.RobarOPasar();else d.Poner(i,izq);
                }
                if(d.Ganador==ganador)break;
            }
            Ver(semilla<4000,"encontrar reparto");
            domino=new Domino(semilla,4,0);
            for(int n=0;n<116 && domino.Estado==Domino.Fin.EnJuego;n++){
                if(domino.Turno!=0){esperaCPU=0;AccionDomino(default,false);continue;}
                int i=domino.Elegir(out bool izq);
                if(i<0){Mesa(CentroMesa);continue;}
                Mesa(LugarFicha(i));
                Mesa(domino.Mesa.Count==0?CentroMesa:Extremo(izq));
            }
            Ver(domino.Estado!=Domino.Fin.EnJuego && domino.Ganador==ganador,"mismo resultado por interfaz");
        }
        var perfil=liga;
        int zonaAnterior=zona,juegoAnterior=juegoCali,modalidadAnterior=modalidadMesa;
        liga=LigaSiloe.Leer("");
        LigaMesa.Actual(jugador,0).copas=1;
        tela=1;
        liga.pasaporte.Registrar(2,150,130);
        liga.pasaporteTejo.Registrar(1,9,7);
        string copas=JsonUtility.ToJson(LigaMesa);
        AccionCiudad(JuegoCali(2).center,true);
        AccionCiudad(PieCali(1).center,true);
        AccionCiudad(FilaMenu(Pasaporte.Posicion(0)).center,true);
        AccionViaje(SalidaViaje.center,true);
        Ver(viajeMesa && escalaViaje==0,"tercera pestaña del mapa");
        Viaje(JuegoGira(0));Ver(viajeTejo,"cambiar a tejo");
        Viaje(JuegoGira(1));Ver(!viajeTejo && !viajeMesa,"cambiar a sapo");
        Viaje(JuegoGira(2));
        for(int id=0;id<3;id++){
            while(llegadaViaje>0)yield return null;
            Ver(mode==Mode.Viaje && escalaViaje==id && viajeMesa && PorParejas && sillas[1]==Rival,"mesa con anfitrión");
            yield return Captura("GiraPareja"+id);
            yield return EnsayoRecuerdo();
            Viaje(FichaDelViaje);
            AccionRecuerdo(SalidaViaje.center,true,true,false);revelar=0;
            Ver(!viendoRecuerdo && mode==Mode.Domino && domino.Jugadores==4 && !EnCopaMesa && !EsSala && !retoMesa,"partida de viaje");
            yield return Captura("GiraPano"+id);
            int saldo=Local.monedas;
            Mesa(PausaMesa);SalirDelDuelo();
            Ver(mode==Mode.Viaje && Libreta.jugadas[id]==0 && saldo==Local.monedas,"abandonar sin premio");
            Viaje(SalidaViaje);revelar=0;
            JugarMano(1);
            Ver(!selloNuevo && Libreta.Sellos==id && Libreta.jugadas[id]==1,"perder");
            Mesa(RepetirCiudad);revelar=0;
            JugarMano(0);
            Ver(selloNuevo && Libreta.Sellos==id+1 && Libreta.jugadas[id]==2,"primer sello");
            yield return Captura("GiraSello"+id);
            yield return EnsayoRecuerdo();
            Mesa(VerCuenta);Ver(contandoMesa,"ver conteo");
            Mesa(CerrarCuenta);Ver(!contandoMesa,"volver al resultado");
            Mesa(RepetirCiudad);revelar=0;
            JugarMano(0);
            Ver(!selloNuevo && Libreta.Sellos==id+1 && Libreta.triunfos[id]==2,"revancha sin duplicar sello");
            var guardado=LigaSiloe.Cargar();
            Ver(guardado.pasaporteDomino.Sellos==id+1 && guardado.pasaporteDomino.jugadas[id]==3 &&
                guardado.pasaporte.marcas[2]==150 && guardado.pasaporteTejo.marcas[1]==9,"conservar marcas");
            Ver(copas==JsonUtility.ToJson(LigaMesa) && tela==1,"conservar copas y paño");
            Mesa(SiguienteEscala);revelar=0;
        }
        Ver(!EnGira && mapaDomino && mode==Mode.Ciudad && modalidadMesa==modalidadAnterior,"regreso a Cali");
        while(entrar!=0)yield return null;
        ciudad.Ocultar();Patio();
        Tocar(EntradaCopas);
        while(EnMovimiento)yield return null;
        Tocar(PaginaVitrina(PiezasPatio.Estante.Viajes));
        Ver(recuerdos && Expuestas==2,"tejo y sapo");
        Tocar(SubViajes(true));
        Ver(giraMesa && Expuestas==3,"tres recuerdos");
        Tocar(Hueco(4));
        yield return Captura("VitrinaGira");
        Tocar(IrACopa);
        Ver(viajeMesa && escalaViaje==1 && desdeVitrina,"viaje desde insignia");
        Viaje(RegresarCali);revelar=0;
        Ver(mode==Mode.Patio && giraMesa && casilla==1 && !EnGira,"regreso a vitrina de dominó");
        Tocar(SubViajes(false));
        Ver(!giraMesa && recuerdos && Expuestas==2,"restaurar viajes previos");
        liga=perfil;zona=zonaAnterior;juegoCali=juegoAnterior;
        DatosLocales.SetInt(ClaveJuego,juegoAnterior);GuardarLocal();
        ReiniciarPaseo();AbrirCiudad();
        while(entrar!=0)yield return null;
        Debug.Log("Gira dominó OK · tres ciudades, pausa, abandono, nueve manos, conteo, premios, recarga y vitrina");
    }
}
#endif
