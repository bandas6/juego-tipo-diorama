#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoEscuela(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Escuela · "+caso);}
        void Tocar(Rect r)=>AccionPreferencias(r.center,true);
        void Mesa(Rect r)=>AccionParques(r.center,true);
        void Taco(Vector2 p){AccionBillar(p,true,true,false);AccionBillar(p,false,false,true);}
        void EjemploPaso(Rect r)=>AccionPractica(r.center,true,true,false);
        var antes=JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo);
        var resueltasAntes=resueltas;
        Ver(Resuelta(0) && !Resuelta(1) && !Resuelta(2) && Resuelta(3) && !Resuelta(4),"resuelto frente a omitido");
        DatosLocales.SetInt(ClaveResueltas,0);
        LeerEscuela();
        ciudad.Ocultar();Patio();
        Ver(!Ficha.Overlaps(EntradaEscuela) && !EntradaEscuela.Overlaps(EntradaCopas),"accesos independientes");
        AccionPatio(Ficha.center,true,true,false);
        Ver(mode==Mode.Seleccion,"selección al lado del acceso");
        CerrarSeleccion();
        AccionPatio(EntradaEscuela.center,true,true,false);
        Ver(escuela && ajustes && paused && CuantasResueltas==0,"entrar");
        yield return Captura("EscuelaInicio");
        Tocar(FinPractica);
        Ver(leccion==0,"sugerir el primer ejercicio pendiente");
        EjemploPaso(FinPractica);
        Ver(!Resuelta(0) && escuela && leccion<0,"saltar");
        Tocar(FilaPractica(2));
        EjemploPaso(Ejemplo(1));EjemploPaso(LadoClase(true));
        Ver(!Resuelta(2),"lado incorrecto");
        EjemploPaso(LadoClase(false));EjemploPaso(FinPractica);
        Ver(Resuelta(2) && CuantasResueltas==1 && ProximaClase==0,"elegir otro juego");
        Tocar(FilaPractica(4));
        Mesa(LanzarDados);AnimarParques(1);AnimarParques(1);
        Mesa(DadoParques(1));Mesa(FichaParques(1));AnimarParques(1);
        Ver(!Resuelta(4),"falta mover con el segundo dado");
        Mesa(FichaParques(1));AnimarParques(1);Mesa(BackButton);
        Ver(escuela && mode==Mode.Patio && ajustes && paused && Resuelta(4),"parqués");
        yield return Captura("EscuelaMitad");
        Tocar(Volver);
        Ver(!paused && !escuela && !ajustes && mode==Mode.Patio,"salida");
        resueltas=0;LeerEscuela();
        Ver(CuantasResueltas==2,"recarga");
        AccionPatio(EntradaEscuela.center,true,true,false);
        for(int i=0;i<2;i++){
            Tocar(FinPractica);
            Ver(leccion==i,"orden");
            var inicio=GestoPractica.center;
            var fin=inicio+Vector2.up*(H*.24f*MetaPractica);
            AccionPractica(inicio,true,true,false);
            inicioPulso-=.48*RitmoClase.semiperiodo;
            AccionPractica(fin,false,true,false);
            AccionPractica(fin,false,false,true);
            Ver(acierto && Resuelta(i),"gesto");
            EjemploPaso(FinPractica);
        }
        Tocar(FinPractica);
        Ver(leccionBillar && ProximaClase==3,"billar pendiente");
        Taco(BlancoLeccion);Taco(new Vector2(32+336*.91f,BarraBillar.center.y));Taco(BotonBillar.center);
        for(int k=0;k<360 && faseBillar!=FaseBillar.Final;k++)ResolverBillar(.04f);
        AccionBillar(BackButton.center,true,true,false);
        Ver(escuela && ProximaClase==-1 && CuantasResueltas==5,"billar");
        yield return Captura("EscuelaLista");
        Tocar(FilaPractica(2));EjemploPaso(FinPractica);
        LeerEscuela();
        Ver(resueltas==31,"repetir y saltar no borra");
        Tocar(FinPractica);
        Ver(mode==Mode.Patio && !escuela && !paused && !ajustes && antes==JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo),"salir sin pagos");
        yield return Captura("EscuelaPatio");
        DatosLocales.SetInt(ClaveResueltas,resueltasAntes);
        LeerEscuela();
        AbrirCiudad();
        while(entrar!=0)yield return null;
        Debug.Log("Escuela OK · cinco ejercicios, saltar, repetir, progreso, personaje y vuelta al patio");
    }
}
#endif
