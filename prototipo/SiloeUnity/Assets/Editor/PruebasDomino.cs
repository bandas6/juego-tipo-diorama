using System;
using System.Collections.Generic;
public static class PruebasDomino {
    static void Exigir(bool ok,int semilla){
        if(!ok)throw new Exception("Dominó · reparto "+semilla);
    }
    static void Parejas(){
        int cierres=0,pases=0,victorias=0;
        for(int s=0;s<4000;s++){
            var d=new Domino(s,4,s%4);
            int n=0,seguidos=0;
            while(d.Estado==Domino.Fin.EnJuego){
                int t=d.Turno;
                int i=d.Elegir(out bool izq,t%2==0?2:s%3);
                if(i<0){
                    seguidos++;pases++;
                    Exigir(d.RobarOPasar(),s);
                }else{
                    seguidos=0;
                    Exigir(!d.RobarOPasar() && d.Poner(i,izq),s);
                }
                int total=d.Mesa.Count;
                for(int j=0;j<4;j++)total+=d.Cantidad(j);
                Exigir(total==28 && d.Reservas==0 && ++n<=116,s);
                if(d.Estado==Domino.Fin.EnJuego)Exigir(d.Turno==(t+1)%4,s);
                for(int j=1;j<d.Mesa.Count;j++)Exigir(d.Mesa[j-1].b==d.Mesa[j].a,s);
            }
            if(d.Estado==Domino.Fin.Cierre){
                int a=d.Puntos(0)+d.Puntos(2),b=d.Puntos(1)+d.Puntos(3);
                Exigir(seguidos==4 && d.Ganador==(a==b?-1:a<b?0:1),s);cierres++;
            }else Exigir(d.Cantidad(d.Turno)==0 && d.Ganador==d.Turno%2,s);
            if(d.Ganador==0)victorias++;
        }
        Exigir(cierres>0 && pases>0 && victorias>0 && victorias<4000,-2);
        var perfil=LigaSiloe.Leer("");
        var ids=new int[4];
        for(int z=0;z<3;z++){
            Exigir(perfil.dominos.Abierta(z) && !perfil.dominos.Abierta(z+1),z);
            for(int j=0;j<5;j++){
                for(int id=0;id<LigaSiloe.Total;id++){
                    LigaDomino.Sentar(ids,id,(id+1)%LigaSiloe.Total,z,j);
                    Exigir(new HashSet<int>(ids).Count==4,j);
                }
                var r=perfil.dominos.Actual(0,z);
                r.Cerrar(1);r.Cerrar(-1);r.Cerrar(1);
                Exigir(r.victorias==j && r.rivales==0,j);
                r.Cerrar(0);
                r.Repartir(30);
                perfil=LigaSiloe.Leer(UnityEngine.JsonUtility.ToJson(perfil));
                r=perfil.dominos.Actual(0,z);
                Exigir(r.nuestro==1 && r.Repartir(999)==30,j);
                var fin=r.Cerrar(0);
                Exigir((fin==LigaDomino.Ruta.Resultado.Copa)==(j==4) && r.semilla==0,j);
            }
            Exigir(perfil.dominos.Campeon(z) && perfil.dominos.Actual(1,z).copas==0,z);
        }
        UnityEngine.Debug.Log($"Dominó parejas · 4000 manos · {cierres} cierres · {pases} pases · 15 duelos y tres copas");
    }
    public static void Ejecutar(){
        Parejas();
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
