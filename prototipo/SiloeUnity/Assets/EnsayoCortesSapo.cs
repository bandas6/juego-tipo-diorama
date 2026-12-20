#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoCortesSapo(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Volver a la mesa · "+caso);}
        var original=ligaSapo;
        int barrio=zona,anterior=juegoCali;
        string tejo=JsonUtility.ToJson(liga);
        ligaSapo=LigaSapo.Leer("");
        ligaSapo.Actual(jugador,0).copas=ligaSapo.Actual(jugador,1).copas=1;
        juegoCali=1;
        for(int z=0;z<3;z++){
            zona=z;
            ciudad.Ocultar();JugarTorneo();revelar=0;
            for(int k=0;k<12;k++){
                Ver(turn==k/6 && tanda.Cantidad==k%6 && round==1,"orden");
                if(turn==0){
                    power=.65f;
                    target=Argolla.ApuntarJugador(k==0?0:39+k, power,0,true,tipoMesa);
                    SoltarArgolla();
                }else{elapsed=1;AccionSapo(default,false,false,false);}
                for(int f=0;f<4200 && faseSapo==FaseSapo.Vuelo;f++)AccionSapo(default,false,false,false);
                Ver(faseSapo==FaseSapo.Resultado && !tanda.EnJuego,"ficha resuelta");
                int a=points[0],b=points[1];
                if(k==11){
                    Ver(RutaSapo.rondas==1 && RutaSapo.Jugadas==0,"cerrar ronda");
                    SalirDelDuelo();while(entrar!=0)yield return null;
                    break;
                }
                elapsed=2;AccionSapo(default,false,false,false);
                if(k!=4 && k!=5 && k!=9)continue;
                int n=tanda.Cantidad;
                var siguiente=target;
                var posiciones=new Vector3[n];
                for(int i=0;i<n;i++)posiciones[i]=tanda[i].posicion;
                if(k==4){power=.65f;target=Vector2.zero;SoltarArgolla();}
                SalirDelDuelo();
                ligaSapo=LigaSapo.Cargar();
                while(entrar!=0)yield return null;
                Ver(zona==z && RutaSapo.Jugadas==k+1,"último tiro confirmado");
                if(z==0 && k==4)yield return Captura("VolverSapo");
                ciudad.Ocultar();AbrirLiga();
                if(z==1 && k==9)yield return Captura("VolverRivalSapo");
                AccionLiga(PlayButton.center,true);revelar=0;
                Ver(EnCopaSapo && round==1 && turn==(k+1)/6 && tanda.Cantidad==n,"turno tras cargar");
                Ver(points[0]==a && points[1]==b,"marcador");
                if(turn==1)Ver(target==siguiente && faseSapo==FaseSapo.Rival,"mismo tiro CPU");
                for(int i=0;i<n;i++)Ver(posiciones[i]==tanda[i].posicion,"sitio de cada argolla");
                if(z==2 && k==4){
                    puntosAbiertos=true;VistaSapo(true);
                    yield return Captura("VolverMesaSapo");
                    puntosAbiertos=false;VistaSapo(true);
                }
            }
        }
        Ver(tejo==JsonUtility.ToJson(liga),"sin cobrar durante ronda");
        ligaSapo=original;ligaSapo.Guardar();
        zona=barrio;juegoCali=anterior;
        Debug.Log("Sapo en curso OK · tres barrios, nueve salidas, lanzamiento interrumpido, rival y ronda completa");
    }
}
#endif
