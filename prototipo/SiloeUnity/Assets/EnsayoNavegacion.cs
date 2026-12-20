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
        Ver(rotuloPatio && sapoPatio && insignia,"arte del inicio");
        bienvenida=DuracionPortada;
        AvanzarPortada(false,0);
        Ver(court.cam.rect.height==1,"mapa a pantalla completa");
        bienvenida=1;
        yield return Captura("RutaPortada");
        AvanzarPortada(true,.016f);
        Ver(bienvenida==0 && Mathf.Approximately(court.cam.rect.height,ProporcionMapa),"saltar la portada");
        bienvenida=.05f;
        AvanzarPortada(false,.08f);
        Ver(bienvenida==0 && mode==Mode.Ciudad,"cierre automático de la portada");
        yield return Captura("RutaInicio");
        paused=ajustes=true;
        yield return Captura("AjustesPrivacidad");
        AccionPreferencias(PrivacidadAjustes.center,true);
        Ver(paginaDatos==0,"privacidad en ajustes");
        AccionPreferencias(SiguienteAviso.center,true);
        Ver(paginaDatos==1,"avanzar en ajustes");
        AccionPreferencias(AnteriorAviso.center,true);
        Ver(paginaDatos==0,"retroceder en ajustes");
        AccionPreferencias(Volver.center,true);
        Ver(paginaDatos<0 && paused && ajustes,"volver a ajustes");
        paused=ajustes=false;
        int luzPrevia=cielo;
        cielo=2;luzRuta=Vector2.right;ActualizarCielo();
        yield return Captura("CaliOcaso");
        cielo=3;luzRuta=Vector2.up;ActualizarCielo();
        yield return Captura("CaliNoche");
        cielo=luzPrevia;luzRuta=Vector2.zero;ActualizarCielo();
        var chiva=ciudad.Maqueta.Find("RutaChiva");
        var vecino=ciudad.Maqueta.Find("RutaMensajero");
        var primera=chiva.localPosition;
        var caminante=vecino.localPosition;
        for(int f=0;f<25;f++)ciudad.AnimarCalle(.04f,false);
        Ver(chiva.gameObject.activeInHierarchy && chiva.localPosition.z<primera.z-40 && vecino.localPosition!=caminante,"tránsito y peatón");
        primera=chiva.localPosition;caminante=vecino.localPosition;
        for(int f=0;f<30;f++)ciudad.AnimarCalle(.05f,true);
        Ver(primera==chiva.localPosition && caminante==vecino.localPosition,"fondo estable");
        yield return Captura("RutaChiva");
        Ver(FaltaEn(Pasaporte.Salento) && FaltaEn(Pasaporte.Caldas) && FaltaEn(Pasaporte.Altagracia),"pendientes de pueblo");
        Ver(cantidadDuelos==0 && modoMapa(),"perfil nuevo");
        Ver(MapaH>=H*.62f && JugarZona.height>=48 && JuegoCali(0).height>=44,"panel compacto");
        for(int i=0;i<4;i++){
            var v=court.cam.WorldToViewportPoint(Grada.Vecinos.Centro(i,court.cam));
            var p=new Vector2(v.x*400,(1-v.y)*MapaH);
            Ver(ParadaEn(p)==i && p.y>73 && p.y<MapaH-6,"personaje de parada "+i);
            if(i==3)continue;
            AccionCiudad(p,true);AccionCiudad(p,false,true);
            Ver(zona==i && !recorriendo,"tocar personaje "+i);
        }
        yield return Captura("RutaBloqueada");
        zona=0;
        int miId=jugador;
        for(int j=0;j<3;j++){
            juegoCali=j;
            for(int id=0;id<LigaSiloe.Total;id++){
                jugador=id;
                zona=id%3;
                AnimarParadas();
                Ver(vecinos.Identidad(3)==jugador && vecinos.Identidad(zona)==RivalParada(zona,DuelosCali),"jugador y rival de la parada");
                int vistos=0;
                for(int k=0;k<6;k++){
                    int bit=1<<vecinos.Identidad(k);
                    Ver((vistos&bit)==0,"identidades diferentes");
                    vistos|=bit;
                }
            }
        }
        jugador=miId;zona=0;juegoCali=0;
        AnimarParadas();
        Debug.Log("Paradas OK · seis identidades y tres copas");
        bool modoMapa()=>mode==Mode.Ciudad && entrar==0 && panelRuta==PanelRuta.Mapa;
        Ver(TodasCopas.yMax<=H && FilaMenu(6).height>=44 && VerRivales.yMax<JugarZona.y,"controles separados");
        var barrio=rotulos[1];barrio.y=Cali.Pantalla(barrio.y,MapaH);
        AccionCiudad(barrio,true);
        Ver(zona==0,"esperar a soltar");
        AccionCiudad(barrio+new Vector2(0,22),false);
        AccionCiudad(barrio,false,true);
        Ver(zona==0 && modoMapa(),"arrastre corto");
        AccionCiudad(barrio,true);AccionCiudad(barrio,false,true);
        Ver(zona==1 && !Disponible,"tocar Alameda");
        Tocar(JugarZona);
        float AlturaEnPantalla(int i)=>(1-court.cam.WorldToViewportPoint(Grada.Vecinos.Centro(i,court.cam)).y)*court.cam.rect.height*AltoPantalla;
        var inicio=new Vector2(185,MapaH*.4f);
        float iglesia=AlturaEnPantalla(2);
        AccionCiudad(inicio,true);
        AccionCiudad(inicio+Vector2.up*(MapaH*.2f),false);
        Ver(AlturaEnPantalla(2)>iglesia+35,"el barrio sigue al dedo hacia abajo");
        Ver(recorriendo && tramo>.2f && tramo<.4f && modoMapa(),"seguimiento sobre el puente");
        Ver(court.cam.rect.height>.99f,"viaje a pantalla completa");
        yield return Captura("RutaPuente");
        AccionCiudad(inicio,false,true);
        while(ajustando)yield return null;
        Ver(!recorriendo && modoMapa() && zona==0,"invertir el arrastre");
        AccionCiudad(inicio,true);
        AccionCiudad(inicio+Vector2.up*90,false);
        InterrumpirGesto();
        Ver(!gestoRuta && !recorriendo && modoMapa(),"cancelar por foco");
        var flecha=PistaSiguiente.center;
        AccionCiudad(flecha,true);AccionCiudad(flecha,false,true);
        Ver(ajustando,"salir por la señal");
        while(ajustando)yield return null;
        Ver(CalleSalento,"llegada por la señal");
        var dedoMapa=new Vector2(104,AlturaViaje*.83f);
        float plaza=AlturaEnPantalla(4);
        AccionViaje(dedoMapa,true);
        AccionViaje(dedoMapa-Vector2.up*80,false);
        Ver(AlturaEnPantalla(4)<plaza-30,"el pueblo sigue al dedo hacia arriba");
        AccionViaje(dedoMapa-Vector2.up*AlturaViaje*.75f,false);
        Ver(recorriendo && tramo==0 && court.cam.rect.height>.99f,"sostener el regreso a pantalla completa");
        yield return Captura("RutaRegreso");
        InterrumpirGesto();
        Ver(CalleSalento && !recorriendo,"retomar la parada de Salento");
        AccionViaje(RegresarCali.center,true);
        Ver(ajustando,"volver por la señal");
        while(ajustando)yield return null;
        Ver(modoMapa(),"retorno por la señal");
        Deslizar(95);
        while(ajustando)yield return null;
        Ver(EnSalento && !dentroZaguan,"llegar al pueblo");
        while(llegadaViaje>0)yield return null;
        yield return Captura("SalentoPueblo");
        Ver(vecinos.Identidad(4)==Grada.Ines && vecinos.Identidad(5)==Grada.Nico,"bienvenida de Inés y Nico");
        // Adelantar el reloj local a 30 Hz hasta cubrir varios relevos de ambos anfitriones.
        for(int f=0;f<450;f++)vecinos.Mostrar(paradas,court.cam,1f/30,zona,1,false);
        Debug.Log("Saludos de Salento OK · 15 segundos de Inés y Nico");
        for(int i=4;i<=5;i++){
            var v=court.cam.WorldToViewportPoint(Grada.Vecinos.Centro(i,court.cam));
            Ver(PuertaSalento.Contains(new Vector2(v.x*400,(1-v.y)*AlturaViaje)),"acceso desde el anfitrión "+i);
        }
        Ver(court.cam.orthographic && court.cam.cullingMask==1<<30,"diorama de Salento");
        AccionViaje(PuertaSalento.center,true);AccionViaje(PuertaSalento.center,false,true);
        Ver(dentroZaguan && mode==Mode.Viaje,"entrar bajo el balcón");
        while(llegadaViaje>0)yield return null;
        yield return Captura("SalentoPatio");
        Ver(!court.cam.orthographic && court.cam.cullingMask!=1<<30,"cámara de la cancha");
        yield return EnsayarSalento();
        var sellos=JsonUtility.ToJson(liga.pasaporte);
        Deslizar(95);
        Ver(EnMauro && CalleRuta && Rival==Grada.Mauro,"Altagracia");
        yield return Captura("RutaAltagracia");
        var pin=CartelPremio.center;
        AccionViaje(pin,true);AccionViaje(pin+Vector2.up*25,false,true);
        while(ajustando)yield return null;
        Ver(!viendoRecuerdo && CalleRuta && EnMauro,"arrastrar sobre el regalo");
        AccionViaje(pin,true);AccionViaje(pin,false,true);
        Ver(viendoRecuerdo && piezaNorte==0 && !TengoRecuerdo,"señal al molino");
        AccionRecuerdo(CerrarNorte.center,true,true,false);
        AccionViaje(SalidaViaje.center,true);
        while(llegadaViaje>0)yield return null;
        yield return Captura("RutaTerraza");
        AccionViaje(SalidaViaje.center,true);
        Ver(mode==Mode.Sapo && tipoMesa==MesaSapo.Alameda && rondasSapo==2,"tres bocas");
        leccion=-1;revelar=zoom=0;VistaSapo();
        yield return Captura("RutaMauro");
        for(int k=0;k<24;k++){
            Ver(turn==k/6%2 && round==1+k/12,"seis por turno");
            if(turn==0){power=.65f;target=Argolla.ApuntarJugador(0,power,0,true,tipoMesa);SoltarArgolla();}
            else{elapsed=1;AccionSapo(default,false,false,false);}
            for(int j=0;j<4000 && faseSapo==FaseSapo.Vuelo;j++)AccionSapo(default,false,false,false);
            Ver(faseSapo==FaseSapo.Resultado,"contacto en Altagracia");
            elapsed=2;AccionSapo(default,false,false,false);
        }
        Ver(faseSapo==FaseSapo.Final && Local.visitasMauro==1 && Local.marcaMauro==points[0],"resultado de Mauro");
        yield return Captura("RutaFinMauro");
        Ver(premioNorte && Local.EnRepisa==1,"molino por victoria");
        AccionResultadoViaje(RegaloMauro.center,true);
        Ver(viendoRecuerdo && piezaNorte==0 && recuerdoGrande.sharedMesh,"molino 3D");
        yield return Captura("MolinoMauro");
        AccionRecuerdo(CerrarNorte.center,true,true,false);
        AccionResultadoViaje(SiguienteEscala.center,true);
        Ver(CalleRuta && EnVera && Rival==Grada.Vera,"Caldas");
        yield return Captura("RutaCaldas");
        Deslizar(-100);
        while(ajustando)yield return null;
        Ver(CalleRuta && EnMauro,"volver al corregimiento");
        Ver(!FaltaEn(Pasaporte.Altagracia),"señal retirada tras ganar");
        Deslizar(110);
        while(ajustando)yield return null;
        Ver(CalleRuta && EnVera,"volver al pueblo");
        AccionViaje(SalidaViaje.center,true);
        while(llegadaViaje>0)yield return null;
        yield return Captura("RutaPasaje");
        AccionViaje(FichaNorte.center,true);
        Ver(viendoRecuerdo && piezaNorte==1 && !TengoRecuerdo,"vista previa sin desbloquear");
        var dedo=new Vector2(105,H*.33f);
        AccionRecuerdo(dedo,true,true,false);
        AccionRecuerdo(dedo+Vector2.right*90,false,true,false);
        Ver(anguloRecuerdo>0 && Local.EnRepisa==1,"rotación independiente del perfil");
        AccionRecuerdo(CerrarNorte.center,true,true,false);
        AccionViaje(EnsayoBolas.center,true);
        Ver(canicas!=null && canicas.practica,"práctica");
        var linea=EnTiza(canicas.p[0]);
        AccionViaje(linea,true);AccionViaje(linea+Vector2.up*84,false,true);
        for(int n=0;canicas.rodando && n<5000;n++)AccionCanicas(default,false,false,false);
        Ver(canicas.fin && canicas.puntos[0]==1 && Local.visitasVera==0 && Local.EnRepisa==1,"ensayo sin premio");
        AccionViaje(VerCiudades.center,true);
        Ver(!canicas.practica,"duelo desde práctica");
        AccionViaje(linea,true);AccionViaje(linea,false,true);
        Ver(!canicas.rodando && canicas.tiros==0,"cancelación");
        yield return Captura("RutaCanicas");
        AccionViaje(linea,true);
        AccionViaje(linea+Vector2.up*84,false,true);
        Ver(canicas.rodando,"soltar");
        var posicion=canicas.p[0];
        AccionViaje(RegresarCali.center,true);
        AccionViaje(default,false);
        Ver(pausaRural && canicas.rodando && canicas.p[0]==posicion,"pausa de canicas sin mover");
        yield return Captura("PausaCanicas");
        AccionViaje(SeguirRural.center,true);
        Ver(!pausaRural && canicas.rodando,"reanudar canicas");
        for(int n=0;!canicas.fin && n<50000;n++){
            if(!canicas.rodando){
                if(canicas.turno==1)canicas.Lanzar(Vector2.down,.16f);
                else{
                    int j=1;
                    while(canicas.fuera[j])j++;
                    canicas.p[0]=new Vector2(Mathf.Clamp(canicas.p[j].x,-140,140),Canicas.Linea);
                    canicas.Lanzar(canicas.p[j]-canicas.p[0],1);
                }
            }
            AccionCanicas(default,false,false,false);
        }
        Ver(canicas.fin && Local.visitasVera==1 && canicas.tiros<=12,"final de canicas");
        Ver(sellos==JsonUtility.ToJson(liga.pasaporte),"nueve sellos independientes");
        yield return Captura("RutaFinVera");
        Ver(premioNorte && Local.EnRepisa==3,"matera por victoria");
        AccionViaje(RegaloVera.center,true);
        Ver(viendoRecuerdo && piezaNorte==1 && recuerdoGrande.sharedMesh,"matera 3D");
        yield return Captura("MateraVera");
        AccionRecuerdo(CerrarNorte.center,true,true,false);
        AccionViaje(RepetirCiudad.center,true);
        Ver(canicas.turno==1,"abre Vera");
        AccionViaje(RegresarCali.center,true);
        AccionViaje(VolverCalle.center,true);
        Ver(CalleRuta && EnVera,"salir al pasaje");
        Debug.Log("Norte OK · dos patios, sapo y canicas");
        Deslizar(95);
        while(ajustando)yield return null;
        Ver(escalaViaje==0 && mode==Mode.Viaje && plazaCiudad,"ir a Medellín");
        yield return Captura("RutaMedellin");
        Ver(!FaltaEn(Pasaporte.Caldas) && GanadosEn(0)==0,"premio de Vera y sellos");
        AccionViaje(CartelPremio.center,true);AccionViaje(CartelPremio.center,false,true);
        Ver(viendoRecuerdo && IdRecuerdo==0,"primer recuerdo pendiente en Medellín");
        AccionRecuerdo(Volver.center,true,true,false);
        MoverRuta(Pasaporte.Posicion(0));
        Debug.Log("Vida OK · tráfico, vecinos, cámara fija y señales");
        AccionViaje(SalidaViaje.center,true);
        Ver(!plazaCiudad && viajeTejo,"mirador de flores");
        yield return Captura("RutaEscala");
        AccionViaje(PieCali(0).center,true);
        Ver(panelRuta==PanelRuta.Juegos,"catálogo en visita");
        AccionViaje(Volver.center,true);
        Ver(escalaViaje==0 && panelRuta==PanelRuta.Mapa,"volver a la visita");
        Deslizar(170);
        while(ajustando)yield return null;
        Ver(EnFinca && CalleRuta,"llegada a la finca");
        yield return Captura("RutaFinca");
        AccionViaje(SalidaViaje.center,true);
        Ver(dentroZaguan,"patio del telar");
        yield return Captura("RutaTelar");
        AccionViaje(SalidaViaje.center,true);
        Ver(puertas!=null && EnFinca,"siete puertas");
        yield return Captura("RutaCucunuba");
        var salida=EnPista(puertas.bola);
        AccionViaje(salida,true);AccionViaje(salida,false,true);
        Ver(!puertas.rodando && puertas.tiros==0,"cancelar en la raya");
        AccionViaje(salida,true);AccionViaje(salida+Vector2.up*80,false,true);
        GestionarPausaRural(default,false,true);
        AccionViaje(default,false);
        Ver(pausaRural && puertas.rodando && puertas.tiros==0,"atrás no pierde el lanzamiento");
        yield return Captura("PausaFinca");
        GestionarPausaRural(default,false,true);
        Ver(!pausaRural && puertas.rodando,"atrás reanuda el tiro");
        for(int i=0;i<10;i++){
            if(i>0){
                puertas.Siguiente();anotadoPuerta=false;
                puertas.Soltar(new Vector2(-puertas.bola.x,Cucunuba.Largo),i%2==0?1:.22f);
            }
            for(int k=0;k<5000 && puertas.rodando;k++)TirarPuertas(default,false,false,false);
        }
        Ver(puertas.Fin && premioNorte && Local.EnRepisa==7 && Local.marcaFinca==50,"oveja y marca");
        yield return Captura("RutaFinTelar");
        AccionViaje(PremioFinca.center,true);
        Ver(viendoRecuerdo && piezaNorte==2 && TengoRecuerdo,"oveja 3D");
        yield return Captura("RutaOveja");
        AccionRecuerdo(CerrarNorte.center,true,true,false);
        AccionViaje(VerCiudades.center,true);
        Ver(escalaViaje==1 && plazaCiudad,"plaza de Bogotá");
        yield return Captura("RutaBogota");
        cielo=3;luzRuta=Vector2.up;ActualizarCielo();
        yield return Captura("BogotaNoche");
        cielo=luzPrevia;luzRuta=Vector2.zero;
        AccionViaje(SalidaViaje.center,true);
        Ver(escalaViaje==1 && !plazaCiudad && !VisitaLocal,"entrar al patio de Bogotá");
        Debug.Log("Sabana OK · luces, finca, cucunubá, oveja y Bogotá");
        Deslizar(130);Deslizar(150);
        Ver(escalaViaje==2 && mode==Mode.Viaje,"fin de ruta");
        for(int i=0;i<Pasaporte.Ruta.Length;i++){
            Deslizar(-130);
            while(ajustando)yield return null;
        }
        while(ajustando)yield return null;
        Ver(modoMapa() && zona==0,"volver por gesto");
        int antes=preferenciasVista;
        preferenciasVista|=1;
        Deslizar(90);
        Ver(CalleSalento && !recorriendo,"llegar con cámara estable");
        Deslizar(-90);
        Ver(modoMapa() && !recorriendo,"regresar con cámara estable");
        preferenciasVista=antes;
        revelar=0;
        for(int juego=1;juego<=2;juego++){
            ElegirCopa(juego);
            Deslizar(140);
            while(ajustando)yield return null;
            Ver(CalleSalento && juegoGira==juego && viajeTejo,"parada en Salento");
            Deslizar(-100);
            while(ajustando)yield return null;
            Ver(modoMapa() && juegoCali==juego,"conservar la copa al volver");
        }
        ElegirCopa(0);
        Tocar(PieCali(1));
        yield return Captura("RutaDestinos");
        Tocar(FilaMenu(panelRuta==PanelRuta.Destinos?Pasaporte.Posicion(1):2));
        Ver(escalaViaje==1 && mode==Mode.Viaje,"Bogotá desde lista");
        AccionViaje(PistaPrevia.center,true);AccionViaje(PistaPrevia.center,false,true);
        while(ajustando)yield return null;
        Ver(EnFinca && CalleRuta,"flecha hacia la finca");
        AccionViaje(PieCali(1).center,true);
        AccionViaje(FilaMenu(Pasaporte.Posicion(2)).center,true);
        Ver(escalaViaje==2,"cambio por lista en visita");
        AccionViaje(RegresarCali.center,true);revelar=0;
        liga.Actual(jugador,0).Registrar(6,3,1);
        BuscarDuelos();
        yield return Captura("RutaContinuar");
        Deslizar(90);
        while(ajustando)yield return null;
        AccionViaje(BotonDuelos.center,true);
        Ver(verDuelos && mode==Mode.Viaje,"continuar en una visita");
        AccionViaje(Volver.center,true);
        Ver(!verDuelos && EnSalento,"volver al destino");
        liga.Actual(jugador,0).LimpiarDuelo();
        AccionViaje(PieCali(0).center,true);
        yield return Captura("RutaJuegos");
        AccionViaje(PrivacidadJuegos.center,true);
        Ver(paginaDatos==0 && avisoDatos.secciones.Length==7,"privacidad en juegos");
        for(int pagina=0;pagina<avisoDatos.secciones.Length;pagina++){
            Ver(paginaDatos==pagina,"orden de lectura");
            yield return Captura("Privacidad"+pagina);
            AccionViaje(SiguienteAviso.center,true);
        }
        Ver(paginaDatos<0 && panelRuta==PanelRuta.Juegos,"salir de privacidad");
        AccionViaje(PrivacidadJuegos.center,true);
        TocarPanelRuta(Vector2.zero,false,true);
        Ver(paginaDatos<0 && panelRuta==PanelRuta.Juegos,"atrás de Android");
        Debug.Log("Privacidad OK · siete páginas y regreso al catálogo");
        for(int id=0;id<7;id++){
            Ver(GuiaFila(id).height>=44 && GuiaFila(id).width>=44,"zona táctil de ayuda");
            AccionViaje(GuiaFila(id).center,true);
            Ver(guiaJuego==id && panelRuta==PanelRuta.Juegos,"guía "+id);
            yield return Captura("GuiaJuego"+id);
            AccionViaje(Volver.center,true);
            Ver(guiaJuego<0 && panelRuta==PanelRuta.Juegos,"cerrar ayuda");
        }
        for(int i=0;i<5;i++){
            Tocar(FilaMenu(i));
            Ver(mode==Mode.Patio && lugar==mesasJuegos[i] && !EnMovimiento,"selector "+i);
            yield return Captura("RutaSelector"+i);
            AccionPatio(Volver.center,true,true,false);
            Ver(mode==Mode.Ciudad && panelRuta==PanelRuta.Juegos,"retorno "+i);
        }
        Tocar(FilaMenu(5));
        Ver(EnVera && dentroZaguan,"acceso directo por Juegos");
        AccionViaje(RegresarCali.center,true);revelar=0;
        Ver(mode==Mode.Ciudad && panelRuta==PanelRuta.Juegos,"regreso desde Caldas");
        Tocar(GuiaFila(6));
        Tocar(FinPractica);
        Ver(EnFinca && dentroZaguan && catalogoRural,"jugar desde la guía de finca");
        AccionViaje(SalidaViaje.center,true);
        int ganadas=Local.victoriasFinca;
        puertas.Soltar(Vector2.up,1);
        AccionViaje(RegresarCali.center,true);
        AccionViaje(SalirRural.center,true);
        Ver(!pausaRural && puertas==null && Local.victoriasFinca==ganadas,"abandonar sin premio");
        AccionViaje(RegresarCali.center,true);
        Ver(mode==Mode.Ciudad && panelRuta==PanelRuta.Juegos,"regreso desde Cucunubá");
        Debug.Log("Ayuda de ruta OK · siete guías y dos pausas");
        Tocar(TodasCopas);
        yield return Captura("RutaCopas");
        Tocar(TodasCopas);
        Ver(panelRuta==PanelRuta.Juegos,"volver al catálogo desde copas");
        Tocar(TodasCopas);
        Tocar(FilaMenu(panelRuta==PanelRuta.Destinos?Pasaporte.Posicion(1):2));
        Ver(modoMapa() && mapaDomino,"selección de copa");
        yield return Captura("RutaPareja");
        Tocar(PieCali(2));AccionCiudad(default,true);
        Ver(mode==Mode.Patio && !EnDetalle && !desdeJuegos,"entrada propia");
        revelar=0;
        VistaPatio();
        yield return Captura("AmbosPatio");
        Visitar(EstacionesPatio.Lugar.Vitrina);
        acercamiento=1;VistaPatio();
        TocarColeccion(PaginaVitrina(PiezasPatio.Estante.Viajes).center);
        yield return Captura("AmbosViajes");
        TocarColeccion(SubPatios.center);
        Ver(viendoRecuerdo && piezaNorte==0,"abrir vitrina de patios");
        AccionRecuerdo(OpcionNorte(1).center,true,true,false);
        Ver(piezaNorte==1,"cambiar de recuerdo");
        AccionRecuerdo(AccionNorte.center,true,true,false);
        Ver(LigaSiloe.Leer(JsonUtility.ToJson(liga)).negocio.EnRepisa==5,"guardar la matera");
        AccionRecuerdo(AccionNorte.center,true,true,false);
        Ver(Local.EnRepisa==7,"exhibir los tres");
        AccionRecuerdo(CerrarNorte.center,true,true,false);
        ReiniciarPaseo();
        Debug.Log("Recuerdos OK · práctica, premios, vitrina y guardado");
        AbrirCiudad();entrar=0;ciudad.Mostrar(ProporcionMapa);
        yield return EnsayarPrimerTiro();
        ElegirCopa(original);zona=origen;
        Debug.Log("Navegacion OK");
    }
    // Atrás de Android durante un cuadro. Update lo lee como lo haría en el teléfono.
    IEnumerator PulsarAtras(){
        while(bienvenida>0 || revelar>0 || entrar!=0)yield return null;
        atrasSimulado=true;
        yield return null;
        atrasSimulado=false;
    }
    // Bloque 1 del plan: del mapa al primer tiro, salida y regreso. Perfil nuevo en tejo y sapo
    // y perfil que vuelve con tres copas guardadas. Cuenta los toques y las pulsaciones de Atrás
    // que necesita una persona; la espera automática de la presentación no cuenta como paso.
    IEnumerator EnsayarPrimerTiro(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Primer tiro · "+caso);}
        int toques=0;
        void Tocar(Rect r){
            toques++;
            if(mode==Mode.Ciudad)AccionCiudad(r.center,true);
            else if(mode==Mode.Patio)AccionPatio(r.center,true,true,false);
            else if(paused)AccionPausa(r.center,true,false);
            else Ver(false,"toque sin pantalla en "+mode);
        }
        void TirarTejo(){
            Ver(mode==Mode.Ready && turn==0 && !paused && leccion<0,"turno propio de tejo");
            power=.68f;target=Tiro.Apuntar(0,power);PositionDisc();Fire();
            for(int j=0;mode==Mode.Flying && j<3000;j++)Simulate();
            Ver(mode==Mode.Impact,"tejo resuelto");
        }
        void TirarArgolla(){
            Ver(mode==Mode.Sapo && faseSapo==FaseSapo.Listo && Humano && !paused && leccion<0,"turno propio de sapo");
            power=.65f;target=Argolla.ApuntarJugador(0,power,0,true,tipoMesa);SoltarArgolla();
            for(int j=0;faseSapo==FaseSapo.Vuelo && j<4000;j++)AccionSapo(default,false,false,false);
            Ver(faseSapo==FaseSapo.Resultado,"argolla resuelta");
        }
        bool EnMapa()=>mode==Mode.Ciudad && entrar==0 && panelRuta==PanelRuta.Mapa;
        int TresCopas()=>liga.Copas(0)+liga.Copas(1)+liga.Copas(2);
        var perfil=liga;
        var perfilSapo=ligaSapo;
        int practicaPrevia=practicados,miId=jugador,zonaPrevia=zona,juegoPrevio=juegoCali;

        // Perfil nuevo · tejo.
        liga=LigaSiloe.Leer("");
        ligaSapo=LigaSapo.Leer("");
        practicados=0;
        if(!liga.Disponible(jugador))jugador=0;
        AbrirCiudad();entrar=0;ciudad.Mostrar(ProporcionMapa);
        Ver(EnMapa() && cantidadDuelos==0 && TresCopas()==0,"mapa de perfil nuevo");
        Tocar(PieCali(0));
        Ver(panelRuta==PanelRuta.Juegos,"abrir Juegos");
        yield return PulsarAtras();
        Ver(EnMapa(),"Atrás cierra Juegos");
        toques=0;
        Tocar(PieCali(0));
        Tocar(FilaMenu(0));
        Ver(mode==Mode.Patio && lugar==EstacionesPatio.Lugar.Tejo && desdeJuegos && !EnMovimiento,"mesa de tejo desde Juegos");
        Tocar(PlayButton);
        float espera=0;
        while(mode==Mode.Presentacion){
            espera+=Time.unscaledDeltaTime;
            Ver(espera<6,"presentación sin fin");
            yield return null;
        }
        Ver(mode==Mode.Ready && leccion==0,"lección de tejo para perfil nuevo");
        yield return Captura("PrimerTiroLeccion");
        toques++;AccionPractica(FinPractica.center,true,true,false);
        Ver(leccion<0 && (practicados&1)!=0,"cerrar la lección de tejo");
        int pasosTejo=toques;
        TirarTejo();
        yield return Captura("PrimerTiroTejo");
        Ver(pasosTejo<=4,"toques hasta el primer tejo: "+pasosTejo);
        yield return PulsarAtras();
        Ver(paused,"Atrás pausa el tejo");
        yield return PulsarAtras();
        Ver(!paused && PausaDeJuego,"Atrás en la pausa reanuda");
        // Salir y volver a Juegos por el camino más corto.
        toques=0;
        int atras=1;
        yield return PulsarAtras();
        Ver(paused,"pausa antes de salir");
        Tocar(BackButton);
        Ver(mode==Mode.Patio && !paused && lugar==EstacionesPatio.Lugar.Tejo && desdeJuegos && !EnMovimiento,"salir del tejo a su mesa");
        yield return Captura("PrimerTiroSalida");
        atras++;
        yield return PulsarAtras();
        Ver(mode==Mode.Ciudad && entrar==0 && panelRuta==PanelRuta.Juegos,"Atrás de la mesa a Juegos");
        int volverTejo=toques+atras;
        Ver(volverTejo<=3,"acciones para volver a Juegos: "+volverTejo);

        // Perfil nuevo · sapo, desde Juegos. Atrás también cierra su lección.
        yield return PulsarAtras();
        Ver(EnMapa(),"cerrar Juegos otra vez");
        toques=0;
        Tocar(PieCali(0));
        Tocar(FilaMenu(1));
        Ver(mode==Mode.Patio && lugar==EstacionesPatio.Lugar.Sapo && desdeJuegos && !EnMovimiento,"mesa de sapo desde Juegos");
        Tocar(PlayButton);
        Ver(mode==Mode.Sapo && leccion==1,"lección de sapo para perfil nuevo");
        yield return PulsarAtras();
        Ver(mode==Mode.Sapo && leccion<0 && !paused && (practicados&2)!=0,"Atrás cierra la lección de sapo");
        int pasosSapo=toques+1;
        TirarArgolla();
        yield return Captura("PrimerTiroSapo");
        Ver(pasosSapo<=4,"pasos hasta la primera argolla: "+pasosSapo);
        elapsed=2;AccionSapo(default,false,false,false);
        yield return PulsarAtras();
        Ver(paused && mode==Mode.Sapo,"Atrás pausa el sapo");
        Tocar(BackButton);
        Ver(mode==Mode.Patio && lugar==EstacionesPatio.Lugar.Sapo && desdeJuegos,"salir del sapo a su mesa");
        yield return PulsarAtras();
        Ver(mode==Mode.Ciudad && panelRuta==PanelRuta.Juegos,"Atrás de la mesa de sapo a Juegos");
        yield return PulsarAtras();
        Ver(EnMapa() && TresCopas()==0,"volver sin premios de copa");

        // Perfil que vuelve con tres copas guardadas: sin lección, revancha sin premio doble.
        liga=LigaSiloe.Leer("");
        liga.copas=liga.copasPlaza=liga.copasTerraza=1;
        liga.negocio.jugados|=3;
        liga=LigaSiloe.Leer(JsonUtility.ToJson(liga));
        ligaSapo=LigaSapo.Leer("");
        practicados=0;
        Ver(TresCopas()==3 && liga.Abierta(1) && liga.Abierta(2),"leer tres copas guardadas");
        AbrirCiudad();entrar=0;ciudad.Mostrar(ProporcionMapa);
        toques=0;
        Tocar(PieCali(0));
        Tocar(FilaMenu(0));
        Tocar(PlayButton);
        int pasosVuelta=toques;
        while(mode==Mode.Presentacion && elapsed<.3f)yield return null;
        yield return PulsarAtras();
        Ver(mode==Mode.Ready && leccion<0,"Atrás salta la presentación y no hay lección");
        for(int k=0;k<20 && mode!=Mode.Festejo;k++){
            if(turn==0)TirarTejo();
            else{
                elapsed=3;yield return null;
                for(int j=0;mode==Mode.Flying && j<3000;j++)Simulate();
                Ver(mode==Mode.Impact,"tejo del rival");
            }
            elapsed=2;yield return null;
        }
        Ver(mode==Mode.Festejo,"duelo libre completo");
        yield return PulsarAtras();
        Ver(mode==Mode.Finished && !enLiga && TresCopas()==3,"resultado del duelo libre");
        yield return Captura("PrimerTiroRevancha");
        int xp=liga.experiencia;
        var guardado=JsonUtility.ToJson(liga);
        // El botón principal del resultado libre es la revancha: Update llama a Play().
        Play();
        Ver(mode==Mode.Presentacion && points[0]+points[1]==0 && JsonUtility.ToJson(liga)==guardado,"revancha sin premio repetido");
        yield return PulsarAtras();
        TirarTejo();
        yield return PulsarAtras();
        Tocar(BackButton);
        Ver(mode==Mode.Patio && lugar==EstacionesPatio.Lugar.Tejo && liga.experiencia>=xp && TresCopas()==3,"abandonar la revancha conserva el progreso");
        yield return PulsarAtras();
        Ver(panelRuta==PanelRuta.Juegos,"de la mesa a Juegos con tres copas");
        yield return PulsarAtras();
        Ver(EnMapa(),"volver al mapa con tres copas");

        liga=perfil;ligaSapo=perfilSapo;
        practicados=practicaPrevia;DatosLocales.SetInt(ClavePractica,practicados);
        jugador=miId;zona=zonaPrevia;juegoCali=juegoPrevio;
        GuardarLocal();ligaSapo.Guardar();
        AbrirCiudad();entrar=0;ciudad.Mostrar(ProporcionMapa);
        Debug.Log($"Primer tiro OK · perfil nuevo: tejo {pasosTejo} toques y sapo {pasosSapo} pasos hasta el primer tiro, "+
            $"salir a la mesa y volver a Juegos {volverTejo} acciones; tres copas: {pasosVuelta} toques, revancha sin premio doble");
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
