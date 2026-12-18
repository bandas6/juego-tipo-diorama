#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayarNavegacion(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Navegación · "+caso);}
        void Tocar(Rect r)=>AccionCiudad(r.center,true);
        void Deslizar(float dy){
            var p=new Vector2(95,200);
            if(mode==Mode.Ciudad){
                AccionCiudad(p,true);
                AccionCiudad(p+new Vector2(0,dy),false,true);
            }else{
                AccionViaje(p,true);
                AccionViaje(p+new Vector2(0,dy),false,true);
            }
        }
        int original=juegoCali,origen=zona;
        ElegirCopa(0);
        yield return Captura("RutaInicio");
        Ver(cantidadDuelos==0 && modoMapa(),"perfil nuevo");
        bool modoMapa()=>mode==Mode.Ciudad && entrar==0 && panelRuta==PanelRuta.Mapa;
        Ver(TodasCopas.yMax<=H && FilaMenu(4).height>=48 && VerRivales.yMax<JugarZona.y,"controles separados");
        var barrio=rotulos[1];barrio.y*=MapaH/Cali.Alto;
        AccionCiudad(barrio,true);
        Ver(zona==0,"esperar a soltar");
        AccionCiudad(barrio+new Vector2(0,22),false);
        AccionCiudad(barrio,false,true);
        Ver(zona==0 && modoMapa(),"arrastre corto");
        AccionCiudad(barrio,true);AccionCiudad(barrio,false,true);
        Ver(zona==1 && !Disponible,"tocar Alameda");
        Tocar(JugarZona);
        Deslizar(-95);
        Ver(escalaViaje==0 && mode==Mode.Viaje,"ir a Medellín");
        yield return Captura("RutaEscala");
        AccionViaje(PieCali(0).center,true);
        Ver(panelRuta==PanelRuta.Juegos,"catálogo en visita");
        AccionViaje(Volver.center,true);
        Ver(escalaViaje==0 && panelRuta==PanelRuta.Mapa,"volver a la visita");
        Deslizar(-170);
        Ver(escalaViaje==1,"una parada");
        Deslizar(-130);Deslizar(-150);
        Ver(escalaViaje==2 && mode==Mode.Viaje,"fin de ruta");
        Deslizar(130);Deslizar(130);Deslizar(130);
        Ver(modoMapa() && zona==0,"volver por gesto");
        revelar=0;
        Tocar(PieCali(1));
        yield return Captura("RutaDestinos");
        Tocar(FilaMenu(1));
        Ver(escalaViaje==1 && mode==Mode.Viaje,"Bogotá desde lista");
        AccionViaje(PistaPrevia.center,true);AccionViaje(PistaPrevia.center,false,true);
        Ver(escalaViaje==0,"flecha hacia Medellín");
        AccionViaje(PieCali(1).center,true);
        AccionViaje(FilaMenu(2).center,true);
        Ver(escalaViaje==2,"cambio por lista en visita");
        AccionViaje(RegresarCali.center,true);revelar=0;
        liga.Actual(jugador,0).Registrar(6,3,1);
        BuscarDuelos();
        yield return Captura("RutaContinuar");
        Deslizar(-90);
        AccionViaje(BotonDuelos.center,true);
        Ver(verDuelos && mode==Mode.Viaje,"continuar en una visita");
        AccionViaje(Volver.center,true);
        Ver(!verDuelos && escalaViaje==0,"volver al destino");
        liga.Actual(jugador,0).LimpiarDuelo();
        AccionViaje(PieCali(0).center,true);
        yield return Captura("RutaJuegos");
        for(int i=0;i<5;i++){
            Tocar(FilaMenu(i));
            Ver(mode==Mode.Patio && lugar==mesasJuegos[i] && !EnMovimiento,"selector "+i);
            yield return Captura("RutaSelector"+i);
            AccionPatio(Volver.center,true,true,false);
            Ver(mode==Mode.Ciudad && panelRuta==PanelRuta.Juegos,"retorno "+i);
        }
        Tocar(TodasCopas);
        yield return Captura("RutaCopas");
        Tocar(FilaMenu(2));
        Ver(modoMapa() && mapaDomino,"selección de copa");
        yield return Captura("RutaPareja");
        Tocar(PieCali(2));AccionCiudad(default,true);
        Ver(mode==Mode.Patio && !EnDetalle && !desdeJuegos,"entrada propia");
        revelar=0;
        AbrirCiudad();entrar=0;ciudad.Mostrar(ProporcionMapa);
        ElegirCopa(original);zona=origen;
        Debug.Log("Navegacion OK");
    }
}
#endif
