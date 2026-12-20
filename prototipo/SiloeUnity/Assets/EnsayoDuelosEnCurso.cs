#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoDuelosEnCurso(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Duelos en curso · "+caso);}
        void Tocar(Rect r)=>AccionCiudad(r.center,true);
        void Llegar(){
            Ver(entrar>0 && !verDuelos,"salida hacia el barrio");
            AccionCiudad(default,true);revelar=0;
        }
        int barrio=zona,juego=juegoCali,id=jugador,otro=Rival,previa=modalidadMesa;
        var perfil=liga;
        var aros=ligaSapo;
        liga=LigaSiloe.Leer("");
        ligaSapo=LigaSapo.Leer("");
        jugador=0;Rival=1;juegoCali=0;zona=0;
        AbrirCiudad();
        Ver(cantidadDuelos==0,"sin botón vacío");
        liga.Actual(0,0).Registrar(6,3,1);
        BuscarDuelos();
        Ver(cantidadDuelos==1,"una ronda iniciada");
        yield return Captura("BotonDuelos");
        Tocar(BotonDuelos);
        Ver(verDuelos,"abrir");
        yield return Captura("DueloUnico");
        Tocar(Volver);Ver(!verDuelos && !enLiga,"descartar");
        Tocar(BotonDuelos);Tocar(PlayButton);Llegar();
        Ver(mode==Mode.Presentacion && points[0]==6 && points[1]==3,"recuperar tejo");
        SalirDelDuelo();
        while(entrar!=0)yield return null;
        liga.Actual(0,0).LimpiarDuelo();
        liga.dominos.Actual(1,0).Repartir(312);
        BuscarDuelos();
        Tocar(BotonDuelos);
        yield return Captura("DueloPareja");
        Tocar(PlayButton);Llegar();
        Ver(mode==Mode.Domino && mesaDesdeCali && jugador==1 && Rival==0 && RutaMesa.semilla==312,"cambiar de personaje");
        SalirDelDuelo();
        while(entrar!=0)yield return null;
        liga.copas=liga.copasPlaza=1;
        liga.Actual(1,1).Registrar(3,6,2);
        liga.Actual(1,2).Registrar(6,0,1);
        ligaSapo.Actual(1,0).Registrar(30,40);
        ligaSapo.Actual(2,0).Registrar(80,10);
        BuscarDuelos();
        Ver(cantidadDuelos==5 && PaginasDuelos==2 && enCurso[0].id==jugador,"cinco duelos, personaje actual primero");
        Tocar(BotonDuelos);
        yield return Captura("CincoDuelos");
        Tocar(PasarDuelos(-1));
        Ver(paginaDuelos==1,"última página");
        Tocar(PasarDuelos(1));Ver(paginaDuelos==0,"primera página");
        Tocar(PasarDuelos(1));
        Tocar(FilaDuelo(0));Llegar();
        Ver(EnCopaSapo && jugador==2 && Rival!=2 && mode==Mode.Sapo && round==2 && points[0]==80,"retomar en otro barrio y juego");
        SalirDelDuelo();
        while(entrar!=0)yield return null;
        Ver(enCurso[0].id==2 && cantidadDuelos==5,"nuevo orden");
        liga.copasTerraza=1;
        for(int z=0;z<3;z++){
            ligaSapo.Actual(0,z).copas=1;
            LigaMesa.Actual(0,z).copas=1;
            for(int i=0;i<LigaSiloe.Total;i++){
                liga.Actual(i,z).rondas=1;
                ligaSapo.Actual(i,z).rondas=1;
                LigaMesa.Actual(i,z).nuestro=1;
            }
        }
        BuscarDuelos();
        Ver(cantidadDuelos==9*LigaSiloe.Total,"todos los perfiles activos");
        Tocar(BotonDuelos);Tocar(PasarDuelos(-1));
        var ultimo=enCurso[cantidadDuelos-1];
        Ver(paginaDuelos==PaginasDuelos-1 && ultimo.id==1 && ultimo.juego==2 && ultimo.barrio==2,"último de 144");
        TocarDuelos(default,false,true);Ver(!verDuelos,"atrás");
        liga=perfil;ligaSapo=aros;
        jugador=id;Rival=otro;juegoCali=juego;zona=barrio;modalidadMesa=previa;
        DatosLocales.SetInt(Preferencia,id);DatosLocales.SetInt(ClaveRival,otro);DatosLocales.SetInt(ClaveJuego,juego);
        GuardarLocal();ligaSapo.Guardar();
        AbrirCiudad();
        Debug.Log("Seguir jugando OK · vacío, individual, parejas, cinco duelos, tres personajes y paginación hasta 144 duelos");
    }
}
#endif
