using UnityEngine;
using System;

public static class PruebasTiro {
    static readonly Tiro.Disco vacio=new Tiro.Disco{fuera=true};
    static void Exigir(bool ok,string mensaje){
        if(!ok)throw new Exception("Prueba de tiro: "+mensaje);
    }
    static Tiro Lanzar(Vector2 blanco,Tiro.Disco otro,int activas=15,int fps=30){
        var desde=new Vector3(0,.58f,-3.1f);
        var vuelo=Tiro.Vuelo.Crear(desde,blanco);
        Exigir(Vector3.Distance(vuelo.En(vuelo.duracion),Cancha.OnClay(blanco,Tiro.Alto))<.0001f,"parábola");
        var t=new Tiro(vuelo,activas,otro);
        for(int i=0;i<fps*3 && !t.Listo;i++)t.Avanzar(1f/fps);
        Exigir(t.Listo,"no se detuvo "+blanco);
        if(!t.actual.fuera){
            Exigir(Tiro.Extremo(t.actual.p)<Tiro.Limite+.001f,"fuera del marco");
            if(!otro.fuera)Exigir(Vector2.Distance(t.actual.p,t.anterior.p)>=2*Tiro.Radio-.001f,
                $"solape en {blanco:F4} contra {otro.p:F4} => {t.actual.p:F4} {t.anterior.p:F4}");
        }
        return t;
    }
    public static void Verificar(){
        foreach(float lado in new[]{-238f,0,238})
        foreach(float pulso in new[]{-44f,0,44})
        foreach(float fuerza in new[]{.12f,.4f,.68f,1f})
        foreach(var salida in new[]{new Vector3(0,.58f,-3.1f),new Vector3(-lado*.001f,.72f,-3.5f)}){
            var meta=Tiro.Apuntar(lado+pulso,fuerza);
            var avance=Tiro.Vuelo.Crear(salida,meta).En(.1f)-salida;
            float pendiente=Tiro.Pendiente(salida,meta);
            Exigir(avance.z>0 && Mathf.Abs(pendiente*avance.z-avance.x)<.0001f,"rumbo del tejo");
            if(lado==0 && pulso!=0)Exigir(pendiente*pulso>0,"sentido del pulso");
        }
        Debug.Log("Tejo · 72 rumbos sin guía verificados");
        Exigir(Tiro.Apuntar(0,.68f)==Vector2.zero,"centro");
        Exigir(Tiro.Apuntar(-34,.7f).x<0 && Tiro.Apuntar(34,.7f).x>0,"dirección");
        var centro=Lanzar(Vector2.zero,vacio);
        Exigir(centro.Premio==6 && centro.actual.dentro,"embocinada");
        Exigir(Lanzar(Vector2.zero,centro.actual).Premio==0,"bocín ocupado");
        Exigir(Lanzar(new Vector2(.024f,.024f),vacio).Premio==9,"moñona");
        for(int i=0;i<4;i++){
            var tiro=Lanzar(Tiro.Mecha(i),vacio);
            Exigir(tiro.mecha==i && tiro.Premio==3,"mecha "+i);
            Exigir(Lanzar(Tiro.Mecha(i),vacio,15^(1<<i)).mecha<0,"mecha consumida");
        }
        Exigir(Lanzar(new Vector2(.1f,0),vacio,0).golpe==Tiro.Golpe.Borde,"labio");
        Exigir(Lanzar(new Vector2(.5f,0),vacio).golpe==Tiro.Golpe.Madera,"marco");
        Exigir(Lanzar(new Vector2(0,.64f),vacio).golpe==Tiro.Golpe.Madera,"respaldo");
        Exigir(Lanzar(new Vector2(0,-.72f),vacio).actual.fuera,"corto");
        var primero=Lanzar(new Vector2(.24f,.05f),vacio);
        Exigir(primero.golpe==Tiro.Golpe.Greda,"greda");
        var segundo=Lanzar(primero.actual.p,primero.actual);
        Exigir(segundo.golpe==Tiro.Golpe.Tejo && (segundo.anterior.p-primero.actual.p).magnitude>.01f,"empuje");
        foreach(int fps in new[]{15,20,60,120}){
            var sim=Lanzar(primero.actual.p,primero.actual,15,fps);
            Exigir((sim.actual.p-segundo.actual.p).magnitude<.0001f && (sim.anterior.p-segundo.anterior.p).magnitude<.0001f,"FPS "+fps);
        }
        var rng=new System.Random(2026);
        for(int k=0;k<1500;k++){
            var objetivo=new Vector2((float)rng.NextDouble()-.5f,(float)rng.NextDouble()-.5f);
            var a=Lanzar(objetivo,vacio);
            var b=Lanzar(objetivo+new Vector2((float)rng.NextDouble()-.5f,(float)rng.NextDouble()-.5f)*.28f,a.actual);
            var copia=b.Repetir();
            for(int i=0;!copia.Listo && i<400;i++)copia.Avanzar(.011f);
            Exigir(copia.Listo && copia.actual.p==b.actual.p && copia.anterior.p==b.anterior.p &&
                copia.golpe==b.golpe && copia.mecha==b.mecha && copia.Premio==b.Premio &&
                copia.Mano(a.Premio)==b.Mano(a.Premio),"repetición "+k);
            Exigir(b.Premio==0 || b.Premio==3 || b.Premio==6 || b.Premio==9,"puntos");
        }
        Debug.Log("Siloe OK: contactos, puntuación, FPS y 1500 pares de tiros con repetición.");
    }
}
