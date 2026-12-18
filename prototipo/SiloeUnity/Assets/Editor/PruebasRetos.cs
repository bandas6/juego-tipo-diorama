using UnityEngine;
using System;

public static class PruebasRetos {
    static void Ver(bool ok,string caso){if(!ok)throw new Exception("Reto · "+caso);}
    public static void Ejecutar(){
        var azar=new System.Random(42);
        for(int i=0;i<15000;i++){
            int semilla=i==0?0:i==1?Invitacion.Repartos-1:azar.Next(Invitacion.Repartos);
            var estilo=Decoracion.Leer(azar.Next(128),1,1,1).ConPosiciones(azar.Next(9));
            var origen=new Invitacion(semilla,i%339-169,i%3,(i/3)%3,(i/9)%9,estilo);
            string c=origen.Codigo();
            Ver(Invitacion.Leer(c,out var v) && v.Codigo()==c && v.nombre==origen.nombre && v.etapa==origen.etapa &&
                v.ambiente==origen.ambiente && v.semilla==semilla && v.marca==origen.marca &&
                v.aspecto.PosicionesGuardadas==estilo.PosicionesGuardadas && v.aspecto.Codigo(1,1,1)==estilo.Codigo(1,1,1),"ida y vuelta");
            Ver(Invitacion.Leer(" "+c.Insert(4,"-").Insert(9," ")+"\n",out _),"separadores");
            var error=c.ToCharArray();
            int k=i%16;
            error[k]=(char)('0'+(c[k]-'0'+1+i%9)%10);
            Ver(!Invitacion.Leer(new string(error),out _),"dígito alterado");
            if(i>=1000)continue;
            var a=new Domino(semilla);
            var b=new Domino(v.semilla);
            int jugadas=0;
            while(a.Estado==Domino.Fin.EnJuego){
                Ver(++jugadas<120 && a.Turno==b.Turno && a.Izq==b.Izq && a.Der==b.Der,"turnos");
                int f=a.Elegir(out bool izq);
                Ver(f==b.Elegir(out bool otra) && izq==otra,"mismo reparto");
                if(f<0)Ver(a.RobarOPasar() && b.RobarOPasar(),"robo");
                else Ver(a.Poner(f,izq) && b.Poner(f,izq),"ficha");
            }
            Ver(a.Ganador==b.Ganador && Invitacion.Puntuar(a)==Invitacion.Puntuar(b),"puntos");
        }
        foreach(string t in new[]{null,"","ABCDEFGHIJKL","123456789123456789","0000000000000000","111111111111111a",new string('9',60000)})
            Ver(!Invitacion.Leer(t,out _),"entrada inválida");
        Debug.Log("Retos OK · 15000 postales, 15000 alteraciones y 1000 repartos repetidos");
    }
}
