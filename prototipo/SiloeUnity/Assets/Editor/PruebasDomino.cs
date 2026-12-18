using System;
using System.Collections.Generic;
public static class PruebasDomino {
    static void Exigir(bool ok,int semilla){
        if(!ok)throw new Exception("Dominó · reparto "+semilla);
    }
    public static void Ejecutar(){
        int cierres=0,empates=0,robos=0,pases=0,maximo=0;
        var vistos=new HashSet<int>();
        for(int s=0;s<5000;s++){
            var d=new Domino(s,s%2==1);
            Exigir(d.Mano.Count==7 && d.Rival==7 && d.Reservas==14 && d.Turno==s%2,s);
            int t=0;
            while(d.Estado==Domino.Fin.EnJuego){
                Exigir(t++<80 && !d.Poner(-1,false) && !d.Poner(28,true),s);
                int antes=d.Turno,indice=d.Elegir(out bool izq);
                if(indice>=0){
                    Exigir(!d.RobarOPasar() && d.Poner(indice,izq),s);
                    var f=izq?d.Mesa[0]:d.Mesa[d.Mesa.Count-1];
                    Exigir(vistos.Add(Math.Min(f.a,f.b)*7+Math.Max(f.a,f.b)),s);
                    for(int i=1;i<d.Mesa.Count;i++)Exigir(d.Mesa[i-1].b==d.Mesa[i].a,s);
                }else{
                    int r=d.Reservas;
                    Exigir(d.RobarOPasar(),s);
                    if(r>0){Exigir(d.Reservas==r-1 && antes==d.Turno,s);robos++;}
                    else pases++;
                }
                maximo=Math.Max(maximo,Math.Max(d.Mano.Count,d.Rival));
                Exigir(d.Mano.Count+d.Rival+d.Reservas+d.Mesa.Count==28,s);
            }
            vistos.Clear();
            Exigir(!d.RobarOPasar() && !d.Poner(0,false),s);
            if(d.Estado==Domino.Fin.Cierre){
                cierres++;
                int a=d.Puntos(0),b=d.Puntos(1);
                Exigir(d.Reservas==0 && d.Ganador==(a==b?-1:a<b?0:1),s);
                if(a==b)empates++;
            }else Exigir(d.Ganador==0?d.Mano.Count==0:d.Ganador==1 && d.Rival==0,s);
        }
        Exigir(robos>0 && pases>0 && cierres>0 && empates>0 && maximo>7,-1);
        UnityEngine.Debug.Log($"Dominó · 5000 manos · {cierres} cierres · {empates} empates · {robos} robos · {pases} pases · máximo {maximo} fichas");
    }
}
