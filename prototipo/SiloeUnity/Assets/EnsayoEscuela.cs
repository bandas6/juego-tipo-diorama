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
            var dedo=GestoPractica.center;
            AccionPractica(dedo,true,true,false);
            AccionPractica(dedo+FinalGesto,false,true,false);
            Ver(tensando && ensayada>0,"Gesto en curso");
            OnApplicationFocus(false);OnApplicationFocus(true);
            AccionPractica(dedo+FinalGesto,false,false,true);
            Ver(!tensando && ensayada==0 && ladoClase==0,"Gesto interrumpido");
            Ver(ladoObjetivo==i && !acierto && resultadoClase==null,"Cambiar de blanco");
            if(i==1)preferenciasVista|=1;
            guiaSapo=i<0;
            if(escuela)yield return Captura("Meta"+juego+(i<0?"Izq":"Der"));
            Soltar(ArrastreClase,MetaPractica);
            Ver(!acierto && !dioEnBlanco && consejo.StartsWith("OTRO LADO"),"El lado contrario no cuenta");
            if(escuela && i<0)yield return Captura("MetaContraria"+juego);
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
        EjemploPaso(OpcionBlanco(0));
        EjemploPaso(Ejemplo(0));EjemploPaso(LadoClase(false));
        Ver(EsDoble && !acierto && elegidaClase,"El doble no encaja por la derecha");
        EjemploPaso(LadoClase(true));
        Ver(acierto && PuntaVisible(true)==3 && PuntaVisible(false)==5,"El doble mantiene el extremo");
        yield return Captura("ClaseDoble");
        EjemploPaso(OpcionBlanco(1));
        EjemploPaso(Ejemplo(0));
        Ver(!elegidaClase && !acierto && DosPuntas,"La ficha sin conexión se descarta");
        EjemploPaso(Ejemplo(1));
        yield return Captura("ClaseDosLados");
        EjemploPaso(LadoClase(true));
        Ver(acierto && PuntaVisible(true)==0 && PuntaVisible(false)==0 && Pegada.b==3,"Blancas a ambos lados");
        yield return Captura("ClaseBlancas");
        EjemploPaso(RepetirFicha);
        Ver(!acierto && !elegidaClase && DosPuntas,"Repetir sin salir");
        EjemploPaso(Ejemplo(1));EjemploPaso(LadoClase(false));
        Ver(acierto && PuntaVisible(true)==3 && PuntaVisible(false)==3 && Pegada.a==0,"Tres a ambos lados");
        yield return Captura("ClaseTres");
        Ver(!Resuelta(2),"Los ejemplos adicionales no resuelven la tarea básica");
        Debug.Log("Fichas de práctica OK · doble y dos extremos");
        EjemploPaso(OpcionBlanco(-1));
        EjemploPaso(Ejemplo(1));EjemploPaso(LadoClase(true));
        Ver(!Resuelta(2),"lado incorrecto");
        EjemploPaso(LadoClase(false));EjemploPaso(FinPractica);
        Ver(Resuelta(2) && CuantasResueltas==1 && ProximaClase==0,"elegir otro juego");
        Tocar(FilaPractica(4));
        Mesa(LanzarDados);AnimarParques(1);AnimarParques(1);
        Mesa(DadoParques(1));Mesa(FichaParques(1));AnimarParques(1);
        Ver(!Resuelta(4),"falta mover con el segundo dado");
        Mesa(FichaParques(1));AnimarParques(1);Mesa(RegresarPracticaMesa);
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
        AccionBillar(RegresarPracticaMesa.center,true,true,false);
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
