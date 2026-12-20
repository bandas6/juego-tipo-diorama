#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoCortesDomino(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Volver al dominó · "+caso);}
        void Jugar(){
            if(domino.Turno!=0){esperaCPU=0;AccionDomino(default,false);return;}
            int i=domino.Elegir(out bool izq);
            if(i<0)AccionDomino(CentroMesa.center,true);
            else{
                AccionDomino(LugarFicha(i).center,true);
                AccionDomino(domino.Mesa.Count==0?CentroMesa.center:Extremo(izq).center,true);
            }
        }
        string Huella(){
            var s=""+domino.Turno;
            foreach(var f in domino.Mesa)s+=" "+f;
            for(int j=0;j<4;j++){
                s+="/";
                foreach(var f in domino.VerMano(j))s+=" "+f;
            }
            return s;
        }
        var perfil=liga;
        var anterior=juegoCali;
        int barrio=zona,inicial=modalidadMesa,zonaAnterior=zonaMesa;
        liga=LigaSiloe.Leer("");
        juegoCali=2;
        LigaMesa.Actual(jugador,0).copas=LigaMesa.Actual(jugador,1).copas=1;
        for(int z=0;z<3;z++){
            zona=z;
            RutaEnMapa.semilla=1536+z;
            RutaEnMapa.victorias=z*2;RutaEnMapa.salida=z;
            ciudad.Ocultar();JugarTorneo();revelar=0;
            for(int k=0;k<12;k++){
                Ver(EnCopaMesa && domino.Estado==Domino.Fin.EnJuego,"mano activa");
                Jugar();
                Ver(RutaMesa.Movimientos==k+1 && RutaMesa.Siguiente==domino.Turno,"guardar tras la jugada");
                if(k!=3 && k!=7 && k!=11)continue;
                var firma=Huella();
                int monedas=Local.monedas;
                AccionDomino(PausaMesa.center,true);
                SalirDelDuelo();
                liga=LigaSiloe.Cargar();
                while(entrar!=0)yield return null;
                Ver(zona==z && RutaEnMapa.Continuar && RutaEnMapa.semilla==1536+z,"ruta y reparto");
                if(z==1 && k==7)yield return Captura("VolverCaliMesa");
                ciudad.Ocultar();
                if(k==7){
                    Patio();
                    Visitar(EstacionesPatio.Lugar.Domino);
                    while(EnMovimiento)yield return null;
                    AccionPatio(ModalidadMesa(2).center,true,true,false);
                    Ver(zonaMesa==z,"zona desde patio");
                    AccionPatio(PlayButton.center,true,true,false);
                }else{
                    AbrirLiga();
                    if(z==2 && k==11)yield return Captura("VolverRutaMesa");
                    AccionLiga(PlayButton.center,true);
                }
                Ver(mode==Mode.Domino && firma==Huella() && Local.monedas==monedas,"cuatro manos, extremos, turno y saldo");
                if(z==0 && k==11)yield return Captura("VolverMano");
            }
            for(int j=0;j<100 && domino.Estado==Domino.Fin.EnJuego;j++)Jugar();
            Ver(domino.Estado!=Domino.Fin.EnJuego && RutaMesa.semilla==0 && !RutaMesa.Continuar,"cerrar");
            Ver(RutaMesa.nuestro+RutaMesa.rivales==(domino.Ganador<0?0:1),"una sola mano");
            string fin=JsonUtility.ToJson(liga);
            AccionDomino(BackButton.center,true);
            while(entrar!=0)yield return null;
            liga=LigaSiloe.Cargar();
            Ver(JsonUtility.ToJson(liga)==fin,"sin cierres repetidos");
        }
        liga=perfil;GuardarLocal();
        modalidadMesa=inicial;zonaMesa=zonaAnterior;
        zona=barrio;juegoCali=anterior;
        Debug.Log("Dominó en curso OK · nueve cortes, tres barrios, Cali y patio, cuatro manos y resultado único");
    }
}
#endif
