#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoPrimerGesto(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Primer lanzamiento · "+caso);}
        var anterior=liga;
        int juegoAnterior=juegoCali,zonaAnterior=zona;
        liga=LigaSiloe.Leer("");
        practicados&=~3;
        for(int juego=0;juego<2;juego++){
            AccionCiudad(JuegoCali(juego).center,true);
            AccionCiudad(JugarZona.center,true);
            AccionCiudad(default,true);
            if(mode==Mode.Presentacion)SalirTarima();
            revelar=0;
            Ver(leccion==juego && !ajustes && RitmoClase.Guiado==(juego==0),"misma ayuda que en la partida");
            string guardado=JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo);
            Ver(!ElegirBlanco && !LateralClase,"Enseñar solo el centro al empezar");
            if(juego==0){
                yield return Captura("ClaseGuiada");
                var inicio=GestoPractica.center;
                AccionPractica(inicio,true,true,false);
                AccionPractica(inicio+Vector2.up*(H*.24f*.68f),false,false,true);
                Ver(acierto && resultadoClase=="EMBOCINADA • 6" && mode==Mode.Ready,"soltar sin barrido");
                Ver(marcasClase>0 && !fueraClase,"Resultado en el plano");
                yield return Captura("PlanoGuiado");
            }else yield return Captura("ClaseAguja");
            AccionPractica(FinPractica.center,true,true,false);
            Ver(leccion<0 && round==1 && turn==0 && points[0]==0 && points[1]==0,"turno y marcador intactos");
            Ver(guardado==JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo),"ejercicio aislado");
            if(juego==0){
                NewRound();Ver(punteria.Guiado && leccion<0,"segunda ronda");
                NewRound();Ver(!punteria.Guiado && leccion<0,"tercera ronda");
                yield return Captura("LlegaAguja");
            }else Ver(tanda.Cantidad==0 && faseSapo==FaseSapo.Listo,"seis argollas pendientes");
            SalirDelDuelo();
            while(entrar!=0)yield return null;
        }
        liga=anterior;zona=zonaAnterior;juegoCali=juegoAnterior;
        DatosLocales.SetInt(ClaveJuego,juegoAnterior);GuardarLocal();
        Debug.Log("Primer gesto OK · tejo guiado, llegada de aguja, saltar sapo y no consumir turnos");
    }
    IEnumerator EnsayoMapaMesa(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Cali y dominó · "+caso);}
        void Tocar(Rect rect)=>AccionCiudad(rect.center,true);
        void Saltar(){
            Ver(entrar>0,"salida hacia la mesa");
            AccionCiudad(default,true);
            revelar=0;
        }
        var antes=liga;
        var sapo=JsonUtility.ToJson(ligaSapo);
        int zonaInicial=zona,juegoInicial=juegoCali;
        liga=LigaSiloe.Leer("");
        // El reproductor suele omitir las prácticas. Probar aquí la primera entrada real.
        practicados&=~(1<<2);
        Ver(mode==Mode.Ciudad && entrar==0,"mapa abierto");
        for(int i=0;i<3;i++)
            Ver(PieCali(i).yMin>=JugarZona.yMax+6 && JugarZona.height>=48,"jugar separado del pie");
        Tocar(JuegoCali(2));
        Ver(mapaDomino && zona==0 && Disponible && DatosLocales.GetInt(ClaveJuego)==2,"tercera modalidad");
        yield return Captura("MapaDomino");
        for(int i=1;i<=2;i++){
            var p=rotulos[i];p.y=Cali.Pantalla(p.y,MapaH);
            AccionCiudad(p,true);AccionCiudad(p,false,true);
            Ver(zona==i && !Disponible && !Abierto(3),"zona bloqueada");
            if(i==1)yield return Captura("DominoCerrado");
            Tocar(JugarZona);
            Ver(zona==0 && entrar==0,"volver a Siloé");
        }
        Tocar(VerRivales);Saltar();
        Ver(mode==Mode.Liga && mapaDomino && !enLiga,"ruta sin tocar ligas de tiro");
        yield return Captura("RutaDomino");
        AccionLiga(PlayButton.center,true);
        Ver(leccion==2,"práctica en la primera mano");
        AccionPractica(FinPractica.center,true,true,false);
        Ver(mesaDesdeCali && EnCopaMesa && mode==Mode.Domino && zonaMesa==0 && leccion<0,"entrar en Siloé");
        var reparto=RutaMesa.semilla;
        Ver(reparto>0 && LigaSiloe.Cargar().dominos.Actual(jugador,0).semilla==reparto,"guardar reparto");
        AccionDomino(PausaMesa.center,true);SalirDelDuelo();
        Ver(!mesaDesdeCali && !paused && mode==Mode.Ciudad,"salir en pausa");
        while(entrar!=0)yield return null;
        Tocar(JugarZona);Saltar();
        Ver(mode==Mode.Domino && RutaMesa.semilla==reparto,"reparto idéntico");
        for(int n=0;n<120 && domino.Estado==Domino.Fin.EnJuego;n++){
            if(domino.Turno!=0){esperaCPU=0;AccionDomino(default,false);continue;}
            int i=domino.Elegir(out bool izq);
            if(i<0){AccionDomino(CentroMesa.center,true);continue;}
            AccionDomino(LugarFicha(i).center,true);
            AccionDomino(domino.Mesa.Count==0?CentroMesa.center:Extremo(izq).center,true);
        }
        Ver(domino.Estado!=Domino.Fin.EnJuego && RutaMesa.semilla==0,"terminar la mano");
        yield return Captura("ManoCali");
        AccionDomino(BackButton.center,true);
        Ver(mode==Mode.Ciudad && mapaDomino && zona==0 && !mesaDesdeCali,"volver a Cali desde el resultado");
        while(entrar!=0)yield return null;
        for(int i=1;i<=2;i++){
            LigaMesa.Actual(jugador,i-1).copas=1;
            var r=LigaMesa.Actual(jugador,i);
            r.victorias=i==1?2:4;r.nuestro=1;
            var p=rotulos[i];p.y=Cali.Pantalla(p.y,MapaH);
            AccionCiudad(p,true);AccionCiudad(p,false,true);
            Ver(Disponible && zona==i && SeguirMesa && DuelosCali==r.victorias,"avance por barrio");
            yield return Captura("CaliMesa"+i);
            Tocar(VerRivales);Saltar();
            yield return Captura("CaliRuta"+i);
            AccionLiga(PlayButton.center,true);
            Ver(mode==Mode.Domino && zonaMesa==i && RutaMesa.nuestro==1 && dueloMesa==r.victorias,"reanudación");
            for(int j=0;j<4;j++)Ver(sillas[j]==parejaCali[j],"mismos rivales que en la ruta");
            SalirDelDuelo();
            while(entrar!=0)yield return null;
        }
        Tocar(JuegoCali(1));Ver(mapaSapo && !mapaDomino && zona==ligaSapo.ultimaZona,"volver a sapo");
        yield return Captura("CaliSapo");
        Tocar(JuegoCali(0));Ver(!mapaSapo && !mapaDomino && zona==0,"volver a tejo");
        yield return Captura("CaliTejo");
        Ver(sapo==JsonUtility.ToJson(ligaSapo) && liga.copas==0 && liga.ultimaZona==0,"rutas independientes");
        liga=antes;zona=zonaInicial;juegoCali=juegoInicial;
        DatosLocales.SetInt(ClaveJuego,juegoInicial);GuardarLocal();
        Debug.Log("Cali dominó OK · tres zonas, ruta, bloqueo, pausa, reparto, mano, regreso y cambio de juego");
    }
}
#endif
