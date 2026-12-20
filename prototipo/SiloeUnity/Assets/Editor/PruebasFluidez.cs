using System;
using UnityEngine;

public static class PruebasFluidez {
    static void Ver(bool ok,string caso){if(!ok)throw new Exception("Fluidez · "+caso);}
    public static void Ejecutar(){
        var f=new Fluidez();
        var v=Fluidez.Vista.Tejo;
        Fluidez.Ventana r=default;
        bool Paso(double dt,bool activo=false)=>f.Anotar(v,720,1538,30,dt,activo,out r);
        Ver(!Paso(15) && !Paso(.4),"ignorar entrada");
        for(int i=0;i<95;i++)Ver(!Paso(.036,i<15),"ventana incompleta");
        for(int i=0;i<4;i++)Ver(!Paso(.116),"picos menores");
        Ver(Paso(.116),"cuatro segundos");
        Ver(r.cuadros==100 && r.micros==4000000 && r.p95==36 && r.maximo==116 &&
            r.lentos==5 && r.movimiento==15 && r.tope==30,"percentil de rango más próximo");
        for(int i=0;i<90;i++)Ver(!Paso(.04),"sin arrastre");
        v=Fluidez.Vista.Sapo;
        Ver(!Paso(.6) && !Paso(.4),"separar juegos");
        for(int i=0;i<90;i++)Ver(!Paso(.04),"nuevo grupo");
        Ver(!f.Anotar(v,540,1154,30,.6,false,out _),"separar resoluciones");
        Ver(!f.Anotar(v,540,1154,20,.6,false,out _),"separar límites");
        f.Cortar();
        Ver(!Paso(90) && !Paso(.4),"vuelta de suspensión");
        Ver(!Paso(1) && !Paso(1) && !Paso(1) && Paso(1.2) && r.p95==1001 && r.maximo==1200,"cola de más de un segundo");
        Ver(!Paso(double.NaN) && !Paso(double.PositiveInfinity) && !Paso(-1),"descartar tiempos inválidos");
        Debug.Log("Fluidez OK · cuantiles, movimiento, pausa, resoluciones, límites y juegos separados");
    }
}
