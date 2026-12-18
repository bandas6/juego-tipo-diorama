#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoCortesTejo(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Reanudar cancha · "+caso);}
        void Lanzar(){
            Fire();
            for(int j=0;j<4000 && mode==Mode.Flying;j++)Simulate();
            Ver(mode==Mode.Impact && tiro.Listo,"llegar al reposo");
        }
        void DesdeCali(){
            ciudad.Ocultar();
            JugarTorneo();revelar=0;
            Ver(mode==Mode.Presentacion,"presentación");
            SalirTarima();
        }
        var perfil=liga;
        int barrio=zona,anterior=juegoCali;
        string aros=JsonUtility.ToJson(ligaSapo);
        liga=LigaSiloe.Leer("");
        juegoCali=0;
        for(int z=0;z<3;z++){
            zona=z;
            Ruta.victorias=4;
            int saldo=Local.monedas;
            DesdeCali();
            for(int k=0;k<5;k++){
                Ver(turn==0 && round==k+1 && mode==Mode.Ready,"ronda "+k);
                power=.68f;zoom=1;lateral=0;
                PositionDisc();
                target=k==0?Vector2.zero:k==1?new Vector2(0,-.72f):Vector2.one*.024f;
                if(k>=2){
                    for(int i=16;i<=33;i++){
                        target=Vector2.one*(i*.001f);
                        var prueba=new Tiro(Tiro.Vuelo.Crear(SalidaFisica,target),activas,previo);
                        prueba.Avanzar(3);
                        if(prueba.Premio==9)break;
                    }
                }
                Lanzar();
                if(k>=2)Ver(tiro.Premio==9,"moñona");
                int p=points[0],q=points[1],mascara=activas,categoria=resumen.Ultima;
                var d=previo;
                Ver(Ruta.FaltaRival && Ruta.Parcial==p && Ruta.rondas==k,"parcial");
                CambioTejo();
                var respuesta=decision;
                if(k==1){power=decision.fuerza;lateral=decision.lateral;PositionDisc();Fire();}
                SalirDelDuelo();
                liga=LigaSiloe.Cargar();
                while(entrar!=0)yield return null;
                Ver(Ruta.FaltaRival && Ruta.Parcial==p && Ruta.contrario==q && Local.monedas==saldo,"recargar marcador");
                if(z==0 && k==0)yield return Captura("VolverCaliTejo");
                if(z==1 && k==2){
                    ciudad.Ocultar();AbrirLiga();
                    yield return Captura("VolverRutaTejo");
                }
                DesdeCali();
                Ver(turn==1 && round==k+1 && mode==Mode.RivalAim,"turno rival");
                Ver(activas==mascara && d.p==previo.p && d.dentro==previo.dentro && d.fuera==previo.fuera && d.altura==previo.altura,"primer tejo");
                for(int i=0;i<4;i++)Ver(court.fuses[i].activeSelf==((mascara&(1<<i))!=0),"mechas");
                Ver(court.discs[0].gameObject.activeSelf!=d.fuera,"visibilidad");
                Ver(points[0]==p && points[1]==q && resumen.Ultima==categoria,"marcador y resumen");
                Ver(target==respuesta.blanco && decision.plan==respuesta.plan && decision.fuerza==respuesta.fuerza,"respuesta conservada");
                if(z==2 && k==2)yield return Captura("VolverTejo");
                power=decision.fuerza;lateral=decision.lateral;zoom=1;PositionDisc();
                Lanzar();
                var recarga=LigaSiloe.Cargar();
                var ruta=recarga.Actual(jugador,z);
                Ver(!ruta.FaltaRival,"se limpia la respuesta");
                if(k==4){
                    Ver(recarga.Copas(z)==1 && ruta.victorias==0 && ruta.rondas==0 && recarga.negocio.monedas>saldo,"premio antes de tarima");
                    var guardado=JsonUtility.ToJson(recarga);
                    if(z==1){
                        AccionJugada();
                        while(Repitiendo)Reproducir(.04f);
                    }
                    if(z!=0){Terminar();SalirTarima();}
                    SalirDelDuelo();
                    while(entrar!=0)yield return null;
                    liga=LigaSiloe.Cargar();
                    Ver(JsonUtility.ToJson(liga)==guardado,"un solo pago");
                }else{
                    Ver(ruta.rondas==k+1 && ruta.propio==points[0] && ruta.contrario==points[1],"cerrar una sola vez");
                    NewRound();
                }
            }
        }
        Ver(liga.copas==1 && liga.copasPlaza==1 && liga.copasTerraza==1 && aros==JsonUtility.ToJson(ligaSapo),"ligas independientes");
        liga=perfil;GuardarLocal();zona=barrio;juegoCali=anterior;
        Debug.Log("Tejo en curso OK · 15 cortes, tres finales, mechas, fuera, bocín, respuesta, repetición y pago único");
    }
}
#endif
