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
        foreach(int juego in new[]{0,1,3,4})for(int i=0;i<15000;i++){
            int semilla=i==0?0:i==1?Invitacion.Repartos-1:azar.Next(Invitacion.Repartos);
            int marca=juego==4?(i%2==0?1:-1)*(1+i%98):juego==3?i%6:juego==0?3*(i%16):10*(i%(semilla%3==0?31:49));
            var origen=new Invitacion(semilla,marca,i%3,(i/3)%3,i%9,Decoracion.Leer(i%128,1,1,1).ConPosiciones(i%9),juego);
            string c=origen.Codigo();
            Ver(Invitacion.Leer(c,out var v) && v.Codigo()==c && v.juego==juego && v.semilla==semilla &&
                v.marca==marca && v.Barrio==semilla%3,"formato de tiro");
            var error=c.ToCharArray();
            int indice=i%16;
            error[indice]=(char)('0'+(c[indice]-'0'+1+i%9)%10);
            Ver(!Invitacion.Leer(new string(error),out _),"copia de tiro alterada");
            if(juego==4){
                if(i>=1000)continue;
                var real=new Parques(semilla);
                var copia=new Parques(v.semilla);
                for(int j=0;j<900 && real.Ganador<0;j++){
                    if(real.Estado==Parques.Fase.Tirar){
                        Ver(real.Tirar() && copia.Tirar() && real.Dado(0)==copia.Dado(0) && real.Dado(1)==copia.Dado(1),"mismos dados");
                    }else{
                        int d=real.Elegir(out int ficha);
                        Ver(real.Mover(d,ficha) && copia.Mover(d,ficha) && real.Ventaja==copia.Ventaja,"mismos movimientos");
                    }
                }
                Ver(real.Ganador>=0 && real.Ganador==copia.Ganador && Invitacion.Valida(4,semilla,real.Ventaja) &&
                    (real.Ventaja>0)==(real.Ganador==0),"ventaja final");
                continue;
            }
            if(juego==3){
                var x=TresBandas.Postal(semilla);
                var y=TresBandas.Postal(v.semilla);
                for(int j=0;j<3;j++)Ver(x.p[j]==y.p[j] && (x.p[j]-x.p[(j+1)%3]).magnitude>.0615f,"salida de billar");
                continue;
            }
            int numero=i%5+1;
            var a=new Punteria(2,numero,false,false,semilla+1);
            var b=new Punteria(2,numero,false,false,v.semilla+1);
            Ver(a.Desvio(.28f)==b.Desvio(.28f) && a.Desvio(.56f)==b.Desvio(.56f),"mismo pulso");
        }
        Ver(!Invitacion.Valida(1,0,310) && !Invitacion.Valida(1,2,477) &&
            !Invitacion.Valida(0,0,1) && !Invitacion.Valida(0,0,48) && !Invitacion.Valida(3,0,6) && !Invitacion.Valida(4,0,0) && !Invitacion.Valida(4,0,99),"puntuaciones imposibles");
        foreach(string t in new[]{null,"","ABCDEFGHIJKL","123456789123456789","0000000000000000","111111111111111a",new string('9',60000)})
            Ver(!Invitacion.Leer(t,out _),"entrada inválida");
        Debug.Log("Retos OK · 75000 postales, 75000 alteraciones y 1000 repeticiones de dominó y parqués");
    }
}
