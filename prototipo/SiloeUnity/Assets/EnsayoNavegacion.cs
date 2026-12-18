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
        var inicio=new Vector2(185,MapaH*.85f);
        AccionCiudad(inicio,true);
        AccionCiudad(inicio-Vector2.up*(MapaH*.2f),false);
        Ver(recorriendo && tramo>.2f && tramo<.4f && modoMapa(),"seguimiento sobre el puente");
        yield return Captura("RutaPuente");
        AccionCiudad(inicio,false,true);
        while(ajustando)yield return null;
        Ver(!recorriendo && modoMapa() && zona==0,"invertir el arrastre");
        AccionCiudad(inicio,true);
        AccionCiudad(inicio-Vector2.up*90,false);
        InterrumpirGesto();
        Ver(!gestoRuta && !recorriendo && modoMapa(),"cancelar por foco");
        var flecha=PistaSiguiente.center;
        AccionCiudad(flecha,true);AccionCiudad(flecha,false,true);
        Ver(ajustando,"salir por la señal");
        while(ajustando)yield return null;
        Ver(CalleSalento,"llegada por la señal");
        AccionViaje(RegresarCali.center,true);
        Ver(ajustando,"volver por la señal");
        while(ajustando)yield return null;
        Ver(modoMapa(),"retorno por la señal");
        Deslizar(-95);
        while(ajustando)yield return null;
        Ver(EnSalento && !dentroZaguan,"llegar al pueblo");
        while(llegadaViaje>0)yield return null;
        yield return Captura("SalentoPueblo");
        Ver(court.cam.orthographic && court.cam.cullingMask==1<<30,"diorama de Salento");
        AccionViaje(PuertaSalento.center,true);AccionViaje(PuertaSalento.center,false,true);
        Ver(dentroZaguan && mode==Mode.Viaje,"entrar bajo el balcón");
        while(llegadaViaje>0)yield return null;
        yield return Captura("SalentoPatio");
        Ver(!court.cam.orthographic && court.cam.cullingMask!=1<<30,"cámara de la cancha");
        yield return EnsayarSalento();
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
        Deslizar(130);Deslizar(130);Deslizar(130);Deslizar(130);
        while(ajustando)yield return null;
        Ver(modoMapa() && zona==0,"volver por gesto");
        int antes=preferenciasVista;
        preferenciasVista|=1;
        Deslizar(-90);
        Ver(CalleSalento && !recorriendo,"llegar con cámara estable");
        Deslizar(90);
        Ver(modoMapa() && !recorriendo,"regresar con cámara estable");
        preferenciasVista=antes;
        revelar=0;
        for(int juego=1;juego<=2;juego++){
            ElegirCopa(juego);
            Deslizar(-140);
            while(ajustando)yield return null;
            Ver(CalleSalento && juegoGira==juego && viajeTejo,"parada en Salento");
            Deslizar(100);
            while(ajustando)yield return null;
            Ver(modoMapa() && juegoCali==juego,"conservar la copa al volver");
        }
        ElegirCopa(0);
        Tocar(PieCali(1));
        yield return Captura("RutaDestinos");
        Tocar(FilaMenu(2));
        Ver(escalaViaje==1 && mode==Mode.Viaje,"Bogotá desde lista");
        AccionViaje(PistaPrevia.center,true);AccionViaje(PistaPrevia.center,false,true);
        Ver(escalaViaje==0,"flecha hacia Medellín");
        AccionViaje(PieCali(1).center,true);
        AccionViaje(FilaMenu(3).center,true);
        Ver(escalaViaje==2,"cambio por lista en visita");
        AccionViaje(RegresarCali.center,true);revelar=0;
        liga.Actual(jugador,0).Registrar(6,3,1);
        BuscarDuelos();
        yield return Captura("RutaContinuar");
        Deslizar(-90);
        while(ajustando)yield return null;
        AccionViaje(BotonDuelos.center,true);
        Ver(verDuelos && mode==Mode.Viaje,"continuar en una visita");
        AccionViaje(Volver.center,true);
        Ver(!verDuelos && EnSalento,"volver al destino");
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
    IEnumerator EnsayarSalento(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Salento · "+caso);}
        var sellos=JsonUtility.ToJson(liga.pasaporteTejo);
        AccionViaje(SalidaViaje.center,true);
        Ver(mode==Mode.Presentacion && Rival==Grada.Ines && viajeTejo,"presentación");
        while(revelar>0)yield return null;
        elapsed=.7f;
        yield return Captura("SalentoDuelo");
        SalirTarima();
        while(revelar>0)yield return null;
        yield return Captura("SalentoTejo");
        SalirDelDuelo();
        Ver(mode==Mode.Viaje && dentroZaguan && Local.visitasSalento==0,"retirada sin recompensa");
        while(llegadaViaje>0)yield return null;
        AccionViaje(SalidaViaje.center,true);
        SalirTarima();
        while(revelar>0)yield return null;
        for(int k=0;k<10;k++){
            Ver(round==k/2+1 && turn==k%2,"cinco rondas alternas");
            if(turn==0){power=.68f;target=Tiro.Apuntar(0,power);PositionDisc();Fire();}
            else{
                if(k==1)yield return Captura("SalentoInes");
                elapsed=3;yield return null;
            }
            for(int j=0;mode==Mode.Flying && j<3000;j++)Simulate();
            Ver(mode==Mode.Impact,"impacto");
            elapsed=2;yield return null;
        }
        Ver(mode==Mode.Festejo && Local.visitasSalento==1 && Local.marcaSalento==points[0],"registro");
        Ver(sellos==JsonUtility.ToJson(liga.pasaporteTejo),"conservar sellos");
        SalirTarima();
        yield return Captura("SalentoPremio");
        var copia=LigaSiloe.Leer(JsonUtility.ToJson(liga)).negocio;
        if(copia.victoriasSalento==0)Ver(copia.RegistrarSalento(9,0),"primer triunfo");
        Ver(!copia.RegistrarSalento(9,0) && copia.AvisosDisponibles==10,"premio único");
        copia.letrero=9;copia.Validar();
        Ver(copia.letrero==9,"letrero del zaguán");
        piezas.CambiarAviso(9,false);
        piezas.CambiarAviso(Local.letrero,false);
        AccionResultadoViaje(VerCiudades.center,true);
        Ver(EnSalento && dentroZaguan && mode==Mode.Viaje,"volver al patio");
        Debug.Log("Salento OK");
    }
}
#endif
