#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System;
using UnityEngine;

// El reproductor Win64 utiliza DatosLocales en memoria. No mide disco, JNI ni el teléfono.
public sealed partial class Tejo {
    // Algunas compilaciones de Mono devuelven siempre cero en este contador.
    static readonly bool contadorActivo=CalibrarContador();
    static bool CalibrarContador(){
        long antes=GC.GetAllocatedBytesForCurrentThread();
        var control=new byte[8192];
        long delta=GC.GetAllocatedBytesForCurrentThread()-antes;
        GC.KeepAlive(control);
        return delta>=8192;
    }
    static string Asignacion(long n)=>contadorActivo?n+" bytes":"sin medición";
    static void MedirPerfiles(){
        Debug.Log("Contador de asignación · "+(contadorActivo?"calibrado":"no disponible"));
        const int muestras=120;
        var ms=new double[muestras];
        var reloj=new System.Diagnostics.Stopwatch();
        void Medir(int cantidad,string operacion,Action cambiar){
            long asignado=0;
            for(int i=-8;i<muestras;i++){
                long antes=GC.GetAllocatedBytesForCurrentThread();
                reloj.Restart();
                cambiar();
                reloj.Stop();
                if(i<0)continue;
                asignado+=GC.GetAllocatedBytesForCurrentThread()-antes;
                ms[i]=reloj.Elapsed.TotalMilliseconds;
            }
            Array.Sort(ms);
            Debug.Log($"Perfil {cantidad} · {operacion} · {muestras} muestras · mediana {ms[59]:F3} ms · p95 {ms[113]:F3} ms · {Asignacion(asignado/muestras)} por operación");
        }
        foreach(bool lleno in new[]{false,true}){
            int cantidad=lleno?9*LigaSiloe.Total:3;
            var perfil=LigaSiloe.Leer("");
            var aros=LigaSapo.Leer("");
            var azar=new System.Random(229);
            var mesa=new TandaSapo();
            if(lleno)perfil.copas=perfil.copasPlaza=perfil.copasTerraza=1;
            for(int z=0;z<(lleno?3:1);z++){
                if(lleno)aros.Actual(0,z).copas=perfil.dominos.Actual(0,z).copas=1;
                for(int id=0;id<(lleno?LigaSiloe.Total:1);id++){
                    perfil.Actual(id,z).Registrar(6,3,1);
                    var d=perfil.dominos.Actual(id,z);
                    d.Repartir(azar.Next(1,10000));
                    d.Anotar(id%7,true);
                    var r=aros.Actual(id,z);
                    mesa.Recoger(LigaSapo.Mesa(z));
                    for(int k=0;k<5;k++){
                        var blanco=new Vector2(.01f*(k-2),.04f*k);
                        mesa.Lanzar(blanco);
                        mesa.Avanzar(4);
                        r.Anotar(blanco,mesa.Puntos,0,azar);
                    }
                }
            }
            perfil.Guardar();aros.Guardar();
            var turno=aros.Actual(0,0);
            Medir(cantidad,"guardar tejo y mesas",()=>{perfil.experiencia++;perfil.Guardar();});
            Medir(cantidad,"guardar sapo",()=>{turno.copas++;aros.Guardar();});
            Medir(cantidad,"repetir ambas ligas",()=>{perfil.Guardar();aros.Guardar();});
            LigaSiloe copia=null;
            LigaSapo otra=null;
            Medir(cantidad,"cargar ambas ligas",()=>{copia=LigaSiloe.Cargar();otra=LigaSapo.Cargar();});
            int n=0;
            var puntos=new int[2];
            for(int z=0;z<3;z++)for(int i=0;i<LigaSiloe.Total;i++){
                if(copia.Actual(i,z).rondas==1)n++;
                var d=copia.dominos.Actual(i,z);
                if(d.Continuar && d.Reconstruir().Mesa.Count==1)n++;
                var a=otra.Actual(i,z);
                if(a.Jugadas==5 && a.Reanudar(mesa,LigaSapo.Mesa(z),puntos))n++;
            }
            if(n!=cantidad || copia.experiencia!=perfil.experiencia || otra.Actual(0,0).copas!=turno.copas)
                throw new Exception("Prueba de guardado incompleta · "+n+" de "+cantidad);
            Debug.Log("Perfiles en memoria OK · "+cantidad+" duelos");
        }
    }
}
#endif
