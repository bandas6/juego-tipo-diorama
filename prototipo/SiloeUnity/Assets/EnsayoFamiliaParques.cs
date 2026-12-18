#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using UnityEngine;
using System.Collections;

public sealed partial class Tejo {
    IEnumerator EnsayarFiesta(int s){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Fiesta · "+caso);}
        void Tocar(Rect r)=>AccionPatio(r.center,true,true,false);
        for(int i=0;i<4;i++){
            var baseFicha=new Vector3(0,1,1);
            Ver(GestoSerie(s,i,0)==baseFicha && GestoSerie(s,i,.25f)!=baseFicha,"gesto propio");
        }
        string perfil=JsonUtility.ToJson(liga);
        int ajustesPrevios=preferenciasVista;
        Tocar(RepetirFiesta);
        Ver(EnRepeticion,"repetición de colección ganada");
        inicioRepeticion=Time.time-1.2f;
        yield return Captura("RepetirFiesta"+s);
        Tocar(UsarSerie);
        Ver(!EnRepeticion && viendoFichas && perfil==JsonUtility.ToJson(liga),"cerrar sin equipar ni cobrar");
        preferenciasVista|=1;
        Tocar(RepetirFiesta);
        yield return Captura("FiestaQuieta"+s);
        inicioRepeticion=Time.time-DuracionFiesta-.01f;
        Ver(!EnRepeticion,"final automático");
        preferenciasVista=ajustesPrevios;
        Ver(perfil==JsonUtility.ToJson(liga),"repetición solo visual");
    }
    IEnumerator EnsayarSeries(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Colecciones · "+caso);}
        void Tocar(Rect r)=>AccionPatio(r.center,true,true,false);
        var perfil=liga;
        var sapoAnterior=ligaSapo;
        liga=LigaSiloe.Leer("");
        ligaSapo=LigaSapo.Leer("");
        liga.fichasParques=99;
        ValidarFichasParques();
        Ver(liga.fichasParques==0 && FichasNuevas==0,"datos inválidos");
        liga.fichasParques=1;
        ValidarFichasParques();
        Ver(liga.fichasParques==0,"selección guardada sin copa");
        Tocar(EntradaFichas);
        yield return Captura("AlbumCasa");
        Tocar(FilaSerie(3));Tocar(RepetirFiesta);Tocar(UsarSerie);
        Ver(!EnRepeticion,"fiesta bloqueada");
        Ver(viendoFichas && liga.fichasParques==0,"solo previsualizar");
        yield return Captura("AlbumBloqueado");
        Tocar(Volver);
        Ver(!viendoFichas && !EnMovimiento,"volver al selector");
        liga.Finalizar(0,false,5,1);
        for(int z=0;z<3;z++){
            // Torneos completos en tres perfiles limpios, también sin pasar por la vitrina.
            for(int j=0;j<4;j++)liga.Finalizar(0,true,5,1,z);
            Ver(!TengoSerie(z+1),"un duelo libre o cuatro victorias no dan premio");
            Ver(liga.Finalizar(0,true,5,1,z).copa && PremioDeFichas(z)==z+1,"copa de tejo");
        }
        liga=LigaSiloe.Leer("");
        for(int z=0;z<3;z++){
            var ruta=ligaSapo.Actual(0,z);
            for(int n=0;n<100 && ruta.copas==0;n++)ruta.Registrar(50,0);
            Ver(TengoSerie(z+1) && PremioDeFichas(z)==z+1,"copa de sapo");
        }
        ligaSapo=LigaSapo.Leer("");
        for(int z=0;z<3;z++){
            for(int j=0;j<10;j++)LigaMesa.Actual(0,z).Cerrar(0);
            Ver(TengoSerie(z+1) && PremioDeFichas(z)==z+1,"copa de dominó");
            liga=LigaSiloe.Leer(JsonUtility.ToJson(liga));
            Tocar(EntradaFichas);
            Ver(muestraFichas==z+1 && SerieNueva(z+1),"copas previas y aviso");
            yield return Captura("AlbumPremio"+(z+1));
            yield return EnsayarFiesta(z+1);
            Tocar(UsarSerie);
            liga=LigaSiloe.Cargar();
            ValidarFichasParques();
            Ver(!viendoFichas && liga.fichasParques==z+1 && FichasNuevas==0,"equipar y recargar");
            for(int j=0;j<5;j++)liga.Finalizar(0,true,5,1,z);
            Ver(PremioDeFichas(z)==0 && FichasNuevas==0,"otra copa del mismo barrio");
        }
        Tocar(EntradaFichas);Tocar(FilaSerie(0));Tocar(UsarSerie);
        Ver(liga.fichasParques==0,"restaurar originales");
        Tocar(EntradaFichas);Tocar(FilaSerie(2));Tocar(UsarSerie);
        Ver(liga.fichasParques==2,"reequipar");
        yield return Captura("SelectorBarrio");
        JugarParques();
        parques.Lanzar(2,3);ElegirDado();
        yield return Captura("RapidaBarrio");
        Ver(NombrePeon(0)=="RADIO" && NombrePeon(1)=="TROMPO","primer dúo");
        Patio();Tocar(AccesoJuego(4));
        while(EnMovimiento)yield return null;
        Tocar(EntradaFichas);Tocar(DuoRapido(1));Tocar(Volver);
        Ver(!liga.segundoDuo,"cancelación del cambio");
        Tocar(EntradaFichas);Tocar(DuoRapido(1));Tocar(UsarSerie);
        liga=LigaSiloe.Cargar();
        JugarParques();
        Ver(NombrePeon(0)=="COMETA" && NombrePeon(1)=="BALÓN","otro dúo tras recargar");
        Patio();Tocar(AccesoJuego(4));
        while(EnMovimiento)yield return null;
        Tocar(ReglaParques(1));Tocar(PlazasParques(4));
        Tocar(EntradaFichas);Tocar(FilaSerie(3));
        yield return Captura("AlbumComida");
        Tocar(UsarSerie);Tocar(PlayButton);
        Ver(PartidaLarga && NombrePeon(0)=="AREPA" && NombrePeon(3)=="AGUACATE","cuatro fichas sin desplazar");
        yield return Captura("TradicionalComida");
        for(int s=1;s<=3;s++){
            liga.fichasParques=s;
            IniciarParques(312);
            float escala=Time.timeScale;
            Time.timeScale=0;
            int cuadro=0;
            for(int i=0;i<4;i++){
                if(i%2==0){Ver(parques.Lanzar(6,6),"pares");ElegirDado();avisoParques="¡PARES! TURNO EXTRA";}
                AccionParques(FichaParques(i).center,true);
                Ver(animado==i && Mathf.Abs(tiempoPaso-6*SegundosPeon(i))<.001f,"tiempo de cada puesto");
                if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-videoFichas")>=0){
                    while(animado>=0){
                        yield return Captura("Ritmo"+s+"_"+(cuadro++).ToString("D3")+"_");
                        AnimarParques(1f/30);
                    }
                }else{
                    AnimarParques(.32f);
                    yield return Captura("Gesto"+s+"_"+i+"_");
                    AnimarParques(2);
                }
                Ver(parques.Avance(0,i)==6,"mismo destino con otra colección");
            }
            Time.timeScale=escala;
        }
        Debug.Log("Fiestas OK · 12 gestos, tiempo por puesto, cancelación, cámara estable, bloqueo y saldo");
        mesaTradicional=false;
        liga=perfil;ligaSapo=sapoAnterior;
        GuardarLocal();
        Patio();Tocar(AccesoJuego(4));
        while(EnMovimiento)yield return null;
        Debug.Log("Colecciones OK · nueve copas, perfil, bloqueos y medallones");
    }
    IEnumerator EnsayarFamilia(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Familia · "+caso);}
        bool horizontal=ParquesAncho;
        if(!horizontal){
            Patio();AccionPatio(AccesoJuego(4).center,true,true,false);
            while(EnMovimiento)yield return null;
            yield return EnsayarSeries();
            AccionPatio(ReglaParques(1).center,true,true,false);
            AccionPatio(PlazasParques(4).center,true,true,false);
            yield return Captura("SelectorFamilia");
            AccionPatio(PlayButton.center,true,true,false);
        }else{mesaTradicional=true;plazasParques=4;JugarParques();}
        Ver(PartidaLarga && parques.Jugadores==4,"selector");
        yield return Captura("FamiliaCasa");
        for(int j=0;j<4;j++){
            for(int k=0;k<j;k++)Ver(IdParques(j)!=IdParques(k),"personajes distintos");
            for(int a=0;a<68;a++){
                int c=parques.Sitio(j,a);
                Ver(CeldaFamilia(j,0,a)==CeldaFamilia(0,0,(c+67)%68),"ruta por color");
            }
        }
        parques.Lanzar(6,6);
        AccionParques(DadoParques(0).center,true);
        AccionParques(FichaParques(3).center,true);
        Ver(animado==3 && tiempoPaso>1.1f,"oso a su ritmo");
        AnimarParques(2);
        yield return Captura("FamiliaDados");
        AccionParques(FichaParques(1).center,true);
        AnimarParques(2);
        Ver(parques.Avance(0,1)==6 && parques.Avance(0,3)==6,"dos mascotas");
        if(!horizontal && H>800){
            float escala=Time.timeScale;
            Time.timeScale=0;
            int cuadro=0;
            IniciarParques(312);
            for(int i=0;i<4;i++){
                if(i%2==0){
                    Ver(parques.Lanzar(6,6),"pares para comparar saltos");
                    ElegirDado();
                    avisoParques="¡PARES! TURNO EXTRA";
                }
                for(int k=0;k<8;k++)yield return Captura("PasoAnimal"+(cuadro++).ToString("D3")+"_");
                AccionParques(FichaParques(i).center,true);
                Ver(animado==i && tiempoPaso>1 && tiempoPaso<1.21f,"ritmo de seis pasos");
                while(animado>=0){
                    yield return Captura("PasoAnimal"+(cuadro++).ToString("D3")+"_");
                    AnimarParques(1f/30);
                }
            }
            Time.timeScale=escala;
            Debug.Log("Pasos a 30 FPS · "+cuadro+" cuadros");
        }
        for(int n=2;n<=4;n++){
            plazasParques=n;
            mismoCelular=n==3;
            IniciarParques(30+n);
            for(int k=0;k<5000 && !cierreParques;k++){
                if(entregar){TocarRelevo();continue;}
                if(pausaParques>0){AnimarParques(2);continue;}
                if(!Humano){AccionParques(default,false);continue;}
                if(parques.Estado==Parques.Fase.Tirar){AccionParques(LanzarDados.center,true);continue;}
                int d=parques.Elegir(out int f);
                AccionParques(DadoParques(d).center,true);
                AccionParques(FichaParques(f).center,true);
            }
            Ver(cierreParques && parques.EnMeta(parques.Ganador)==4,"fin "+n);
            if(n==4)yield return Captura("FamiliaFinal");
            AccionParques(PlayButton.center,true);
            Ver(parques.Jugadores==n && parques.Tiradas==0,"revancha");
        }
        Debug.Log("Familia OK · cuatro mascotas, 2 a 4 puestos, CPU y relevo");
    }
}
#endif
