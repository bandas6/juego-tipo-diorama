#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoBlancos(int juego){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Blancos · "+caso);}
        string perfil=JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo);
        int antes=resueltas,preferencias=preferenciasVista;
        bool guia=guiaSapo;
        Ver(ElegirBlanco && !LateralClase,"Ejercicio central");
        void Soltar(float x,float f){
            var c=GestoPractica.center;
            AccionPractica(c,true,true,false);
            inicioPulso-=.48*RitmoClase.semiperiodo;
            var p=c+new Vector2(x,H*.24f*f);
            AccionPractica(p,false,true,false);
            AccionPractica(p,false,false,true);
        }
        for(int i=-1;i<=1;i+=2){
            AccionPractica(OpcionBlanco(i).center,true,true,false);
            Ver(ladoObjetivo==i && !acierto && resultadoClase==null,"Cambiar de blanco");
            if(i==1)preferenciasVista|=1;
            guiaSapo=i<0;
            if(escuela)yield return Captura("Meta"+juego+(i<0?"Izq":"Der"));
            Soltar(ArrastreClase,MetaPractica);
            Ver(!acierto && !dioEnBlanco,"El lado contrario no cuenta");
            Soltar(-ArrastreClase,MetaPractica);
            Ver(acierto && dioEnBlanco && resultadoClase==(juego==0?"MECHA • 3":"PARED • 40"),"Tiro lateral "+juego+" "+i+" "+resultadoClase);
            if(escuela)yield return Captura("MetaLograda"+juego+(i<0?"Izq":"Der"));
        }
        AccionPractica(OpcionBlanco(0).center,true,true,false);
        Ver(!LateralClase && !acierto && resultadoClase==null,"Volver al ejercicio");
        preferenciasVista=preferencias;
        guiaSapo=guia;
        Ver(antes==resueltas && perfil==JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo),"No pagar ni completar el centro");
        Debug.Log("Blancos OK · "+Negocio.Juegos[juego]+" · dos lados, dos fallos y dos aciertos");
    }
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
            yield return EnsayoBlancos(i);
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
