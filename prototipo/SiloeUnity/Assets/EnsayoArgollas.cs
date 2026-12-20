#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoArgollas(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Acabados · "+caso);}
        void Tocar(Rect r)=>AccionPatio(r.center,true,true,false);
        void Elegir(Rect r)=>AccionArgollas(r.center,true,true,false);
        void Comprobar(int id){
            var m=FichaSapo.Modelo(id);
            Ver(fichaSapo.GetComponent<MeshFilter>().sharedMesh==m,"argolla de mano");
            foreach(var o in anteriores)Ver(o.GetComponent<MeshFilter>().sharedMesh==m,"seis argollas");
        }
        var perfil=liga;
        var copas=ligaSapo;
        var libre=tipoMesa;
        int rondaLibre=rondasSapo,anterior=zona,juegoAnterior=juegoCali;
        liga=LigaSiloe.Leer("");
        ligaSapo=LigaSapo.Leer("");
        ciudad.Ocultar();Patio();
        Tocar(AccesoJuego(1));
        while(EnMovimiento)yield return null;
        yield return Captura("AccesoArgolla");
        Tocar(ElegirArgollas);
        Ver(viendoArgollas && candidatoAro==0,"abrir desde patio");
        yield return Captura("Argolla0");
        Elegir(OpcionArgolla(2));
        Ver(candidatoAro==2 && !ligaSapo.Disponible(2),"vista previa sin copa");
        yield return Captura("ArgollaCerrada");
        Elegir(GuardarArgolla);
        Ver(!viendoArgollas && ligaSapo.Acabado==0 && lugar==EstacionesPatio.Lugar.Sapo,"no equipar bloqueada");
        juegoCali=1;
        AbrirCiudad();
        while(entrar!=0)yield return null;
        for(int z=0;z<3;z++){
            zona=z;
            // Situar el perfil temporal en la última ronda. Los doce tiros sí se resuelven en la mesa.
            var ruta=ligaSapo.Actual(jugador,z);
            ruta.victorias=4;ruta.rondas=2;ruta.propio=600;ruta.contrario=0;
            ciudad.Ocultar();JugarTorneo();revelar=0;
            Ver(EnCopaSapo && paso==4 && round==3,"ronda de la final");
            Comprobar(z);
            for(int k=0;k<12;k++){
                if(turn==0){
                    power=.65f;target=Argolla.ApuntarJugador(0,power,0,true,tipoMesa);SoltarArgolla();
                }else{elapsed=1;AccionSapo(default,false,false,false);}
                for(int t=0;t<4000 && faseSapo==FaseSapo.Vuelo;t++)AccionSapo(default,false,false,false);
                Ver(faseSapo==FaseSapo.Resultado,"argolla resuelta");
                elapsed=2;AccionSapo(default,false,false,false);
            }
            Ver(faseSapo==FaseSapo.Final && copaSapo && ligaSapo.Disponible(z+1) && ligaSapo.Copas(z)==1,"premio de la copa");
            Ver(premioFichas==z+1,"primera colección del barrio");
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-videoFichas")>=0){
                float escala=Time.timeScale;
                Time.timeScale=0;
                for(int n=0;n<96;n++){
                    inicioFiesta=Time.time-n/30f;
                    yield return Captura("Premio"+(z+1)+"_"+n.ToString("D3")+"_");
                    Ver(Mathf.Abs(Time.time-inicioFiesta-n/30f)<.001f,"reloj del festejo");
                }
                Time.timeScale=escala;
            }
            inicioFiesta=Time.time-1.05f;
            yield return Captura("FinalArgolla"+z);
            inicioFiesta=Time.time-DuracionFiesta-.1f;
            yield return Captura("TrasFiesta"+z);
            var saldo=Local.monedas;
            var mascara=court.cam.cullingMask;
            AccionSapo(PremioArgolla.center,true,true,false);
            Ver(viendoArgollas && candidatoAro==z+1,"ver premio de final");
            yield return Captura("Argolla"+(z+1));
            Elegir(GuardarArgolla);
            Ver(!viendoArgollas && mascara==court.cam.cullingMask && faseSapo==FaseSapo.Final,"restaurar resultado");
            Ver(ligaSapo.Acabado==z+1 && LigaSapo.Cargar().Acabado==z+1 && Local.monedas==saldo,"guardar sin repetir pago");
            AccionSapo(PlayButton.center,true,true,false);
            while(entrar!=0)yield return null;
            Ver(mode==Mode.Ciudad && !enLiga,"regresar a Cali");
            string antes=JsonUtility.ToJson(ligaSapo);
            AbrirPasaporte();
            AccionViaje(EscalaViaje(z).center,true);
            AccionViaje(SalidaViaje.center,true);revelar=0;
            Ver(EnGira && mode==Mode.Sapo && tipoMesa==LigaSapo.Mesa(z),"mueble de viaje");
            Comprobar(z+1);
            zoom=0;VistaSapo(true);
            yield return Captura("ViajeArgolla"+z);
            SalirDelDuelo();SalirPasaporte();revelar=0;
            Ver(antes==JsonUtility.ToJson(ligaSapo),"viaje sin modificar liga");
        }
        ciudad.Ocultar();Patio();
        Tocar(AccesoJuego(1));
        while(EnMovimiento)yield return null;
        Tocar(ElegirArgollas);
        Elegir(OpcionArgolla(0));Elegir(Volver);
        Ver(ligaSapo.Acabado==3 && LigaSapo.Cargar().Acabado==3,"cancelar edición");
        Tocar(ElegirArgollas);
        Elegir(OpcionArgolla(0));Elegir(GuardarArgolla);
        Ver(ligaSapo.Acabado==0 && LigaSapo.Cargar().Acabado==0,"restaurar latón");
        Tocar(ElegirArgollas);
        Elegir(OpcionArgolla(1));
        var centro=new Vector2(200,H*.3f);
        AccionArgollas(centro,true,true,false);
        AccionArgollas(centro+Vector2.right*41,false,true,false);
        Ver(giroAro>40,"girar argolla");
        Elegir(GuardarArgolla);
        string estado=JsonUtility.ToJson(ligaSapo)+JsonUtility.ToJson(liga);
        Tocar(DuracionSapo(0));Tocar(ElegirDos);Tocar(PlayButton);
        for(int i=0;i<12;i++){
            if(entregar)TocarRelevo();
            Ver(Dos && turn==i/6,"pasar teléfono");
            Comprobar(1);
            power=.65f;target=Argolla.ApuntarJugador(0,power,0,true,tipoMesa);SoltarArgolla();
            for(int t=0;t<4000 && faseSapo==FaseSapo.Vuelo;t++)AccionSapo(default,false,false,false);
            elapsed=2;AccionSapo(default,false,false,false);
        }
        Ver(faseSapo==FaseSapo.Final && points[0]==300 && points[1]==300,"mismo marcador en local");
        Ver(estado==JsonUtility.ToJson(ligaSapo)+JsonUtility.ToJson(liga),"local sin premios");
        liga=perfil;ligaSapo=copas;
        tipoMesa=libre;rondasSapo=rondaLibre;piezas.ElegirMesa(libre);
        zona=anterior;juegoCali=juegoAnterior;
        GuardarLocal();ligaSapo.Guardar();
        Patio();AbrirCiudad();
        while(entrar!=0)yield return null;
        Debug.Log("Argollas OK · tres finales, seis piezas, tres viajes, giro, cancelar, recargar, latón y dos personas");
    }
}
#endif
