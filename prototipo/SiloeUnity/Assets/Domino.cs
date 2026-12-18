using System;
using System.Collections.Generic;

// Reglas de casa. En el primer reparto sale quien invita. En la revancha se alterna.
// La estrategia solo recibe la mano de quien juega y los extremos públicos.
public sealed class Domino {
    public readonly struct Ficha {
        public readonly int a,b;
        public Ficha(int a,int b){this.a=a;this.b=b;}
        public bool Tiene(int n)=>a==n || b==n;
        public Ficha Voltear()=>new Ficha(b,a);
        public int Puntos=>a+b;
        public override string ToString()=>a+" · "+b;
    }
    public enum Fin { EnJuego, Salida, Cierre }
    readonly List<Ficha>[] manos={new List<Ficha>(),new List<Ficha>()};
    readonly List<Ficha> cadena=new List<Ficha>();
    readonly Stack<Ficha> pozo=new Stack<Ficha>();
    int pases;
    public IReadOnlyList<Ficha> Mano=>manos[0];
    public IReadOnlyList<Ficha> Mesa=>cadena;
    public int Reservas=>pozo.Count;
    public int Rival=>manos[1].Count;
    public int Turno{get;private set;}
    public Fin Estado{get;private set;}
    public int Ganador{get;private set;}=-1;
    public int Izq=>cadena.Count==0?-1:cadena[0].a;
    public int Der=>cadena.Count==0?-1:cadena[cadena.Count-1].b;
    public Domino(int semilla,bool empiezaCPU=false){
        var azar=new Random(semilla);
        var bolsa=new Ficha[28];
        int n=0;
        for(int a=0;a<=6;a++)for(int b=a;b<=6;b++){
            int k=azar.Next(n+1);
            bolsa[n++]=bolsa[k];
            bolsa[k]=new Ficha(a,b);
        }
        for(int i=0;i<14;i++)manos[i%2].Add(bolsa[i]);
        for(int i=14;i<28;i++)pozo.Push(bolsa[i]);
        Turno=empiezaCPU?1:0;
    }
    public int Puntos(int lado){
        int total=0;
        foreach(var f in manos[lado])total+=f.Puntos;
        return total;
    }
    public bool Cabe(int i,bool izquierda){
        var mano=manos[Turno];
        return Estado==Fin.EnJuego && i>=0 && i<mano.Count &&
            (cadena.Count==0 || mano[i].Tiene(izquierda?Izq:Der));
    }
    public bool PuedeJugar {
        get{
            for(int i=0;i<manos[Turno].Count;i++)if(Cabe(i,true) || Cabe(i,false))return true;
            return false;
        }
    }
    public bool Poner(int i,bool izquierda){
        if(!Cabe(i,izquierda))return false;
        var mano=manos[Turno];
        var f=mano[i];
        mano.RemoveAt(i);
        if(izquierda){
            if(f.a==Izq)f=f.Voltear();
            cadena.Insert(0,f);
        }else{
            if(f.b==Der)f=f.Voltear();
            cadena.Add(f);
        }
        pases=0;
        if(mano.Count==0){Estado=Fin.Salida;Ganador=Turno;}
        else Turno=1-Turno;
        return true;
    }
    public bool RobarOPasar(){
        if(Estado!=Fin.EnJuego || PuedeJugar)return false;
        if(Reservas>0)manos[Turno].Add(pozo.Pop());
        else if(++pases==2){
            Estado=Fin.Cierre;
            int a=Puntos(0),b=Puntos(1);
            Ganador=a==b?-1:a<b?0:1;
        }else Turno=1-Turno;
        return true;
    }
    static int Valor(IReadOnlyList<Ficha> mano,int i,int union){
        var f=mano[i];
        int libre=union==f.a?f.b:f.a;
        int valor=f.Puntos+(f.a==f.b?4:0);
        for(int j=0;j<mano.Count;j++)if(i!=j && mano[j].Tiene(libre))valor+=2;
        return valor;
    }
    public int Elegir(out bool izquierda){
        int mejor=-1,valor=-1;
        izquierda=false;
        for(int i=0;i<manos[Turno].Count;i++)for(int d=0;d<2;d++){
            if(!Cabe(i,d==0))continue;
            int v=Valor(manos[Turno],i,d==0?Izq:Der);
            if(v<=valor)continue;
            mejor=i;valor=v;izquierda=d==0;
        }
        return mejor;
    }
}
