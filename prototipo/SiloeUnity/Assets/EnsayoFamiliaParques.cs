#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using UnityEngine;
using System.Collections;

public sealed partial class Tejo {
    IEnumerator EnsayarFamilia(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Familia · "+caso);}
        bool horizontal=ParquesAncho;
        if(!horizontal){
            Patio();AccionPatio(AccesoJuego(4).center,true,true,false);
            while(EnMovimiento)yield return null;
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
