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
        public Ficha Orientar(bool izquierda,int extremo)=>
            (izquierda?a:b)==extremo?Voltear():this;
        public int Puntos=>a+b;
        public override string ToString()=>a+" · "+b;
    }
    public enum Fin { EnJuego, Salida, Cierre }
    public enum Regla { Clasico, Cerrado, Puntas }
    public Regla Modo{get;}
    public bool Cincos=>Modo==Regla.Puntas;
    readonly int[] tantos=new int[2];
    public int Anotados(int puesto)=>tantos[puesto];
    public int Descuento(int puesto)=>Cincos && Estado!=Fin.EnJuego?(Puntos(puesto)+2)/5*5:0;
    public int Total(int puesto)=>tantos[puesto]-Descuento(puesto);
    public int UltimaSuma{get;private set;}
    public int Apartadas=>Modo==Regla.Cerrado?14:0;
    readonly List<Ficha>[] manos;
    public int Jugadores=>manos.Length;
    public int Cantidad(int puesto)=>manos[puesto].Count;
    public int PuntosEquipo(int equipo)=>Puntos(equipo)+(Jugadores==4?Puntos(equipo+2):0);
    readonly List<Ficha> cadena=new List<Ficha>();
    readonly Stack<Ficha> pozo=new Stack<Ficha>();
    int pases;
    // Solo se recuerda un pase sin pozo. Ya nadie puede robar esos números.
    readonly int[] faltan=new int[4];
    public IReadOnlyList<Ficha> Mano=>manos[0];
    internal IReadOnlyList<Ficha> VerMano(int puesto)=>manos[puesto];
    public IReadOnlyList<Ficha> Mesa=>cadena;
    public int Reservas=>pozo.Count;
    public int Rival=>manos[1].Count;
    public int Turno{get;private set;}
    public Fin Estado{get;private set;}
    public int Ganador{get;private set;}=-1;
    public int Izq=>cadena.Count==0?-1:cadena[0].a;
    public int Der=>cadena.Count==0?-1:cadena[cadena.Count-1].b;
    public Domino(int semilla,bool empiezaCPU=false):this(semilla,2,empiezaCPU?1:0){}
    public Domino(int semilla,int jugadores,int salida,Regla regla=Regla.Clasico){
        if((jugadores!=2 && jugadores!=4) || salida<0 || salida>=jugadores)throw new ArgumentOutOfRangeException();
        if(regla!=Regla.Clasico && jugadores!=2)throw new ArgumentException("Regla solo para dos");
        Modo=regla;
        manos=new List<Ficha>[jugadores];
        for(int i=0;i<jugadores;i++)manos[i]=new List<Ficha>(7);
        var azar=new Random(semilla);
        var bolsa=new Ficha[28];
        int n=0;
        for(int a=0;a<=6;a++)for(int b=a;b<=6;b++){
            int k=azar.Next(n+1);
            bolsa[n++]=bolsa[k];
            bolsa[k]=new Ficha(a,b);
        }
        for(int i=0;i<7*jugadores;i++)manos[i%jugadores].Add(bolsa[i]);
        for(int i=7*jugadores;i<28-Apartadas;i++)pozo.Push(bolsa[i]);
        Turno=salida;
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
    // Dos puntas, sin ramales. Un doble expuesto vale sus dos mitades.
    static int Punta(Ficha f,bool izq)=>f.a==f.b?f.Puntos:izq?f.a:f.b;
    public int Premiar(int i,bool izquierda){
        if(!Cincos || !Cabe(i,izquierda))return 0;
        var ficha=manos[Turno][i];
        int suma=ficha.Puntos;
        if(cadena.Count>0){
            var puesta=ficha.Orientar(izquierda,izquierda?Izq:Der);
            suma=Punta(puesta,izquierda)+Punta(cadena[izquierda?cadena.Count-1:0],!izquierda);
        }
        return suma%5==0?suma:0;
    }
    void Terminar(Fin fin,int ganador){
        Estado=fin;
        if(Cincos)ganador=Total(0)==Total(1)?-1:Total(0)>Total(1)?0:1;
        Ganador=ganador;
    }
    public bool Poner(int i,bool izquierda){
        if(!Cabe(i,izquierda))return false;
        UltimaSuma=Premiar(i,izquierda);
        if(Cincos)tantos[Turno]+=UltimaSuma;
        var mano=manos[Turno];
        var f=mano[i];
        mano.RemoveAt(i);
        if(izquierda)cadena.Insert(0,f.Orientar(true,Izq));
        else cadena.Add(f.Orientar(false,Der));
        pases=0;
        if(mano.Count==0)Terminar(Fin.Salida,Turno%2);
        else Turno=(Turno+1)%Jugadores;
        return true;
    }
    public bool RobarOPasar(){
        if(Estado!=Fin.EnJuego || PuedeJugar)return false;
        UltimaSuma=0;
        if(Reservas>0)manos[Turno].Add(pozo.Pop());
        else {
            faltan[Turno]|=(1<<Izq)|(1<<Der);
            if(++pases==Jugadores){
                int a=PuntosEquipo(0),b=PuntosEquipo(1);
                Terminar(Fin.Cierre,a==b?-1:a<b?0:1);
            }else Turno=(Turno+1)%Jugadores;
        }
        return true;
    }
    static int Valor(IReadOnlyList<Ficha> mano,int i,int union,int nivel){
        var f=mano[i];
        int libre=union==f.a?f.b:f.a;
        if(nivel==0)return 0;
        int valor=f.Puntos+(f.a==f.b?4:0);
        if(nivel==1)return valor;
        for(int j=0;j<mano.Count;j++)if(i!=j && mano[j].Tiene(libre))valor+=2;
        return valor;
    }
    int Plan(int i,bool izq,int nivel,TalentoMesa.Estilo estilo){
        var mano=manos[Turno];
        var f=mano[i];
        int une=izq?Izq:Der,otro=izq?Der:Izq;
        int libre=une==f.a?f.b:f.a;
        int gusto=estilo==TalentoMesa.Estilo.Calma?(f.a==f.b?5:0):
            estilo==TalentoMesa.Estilo.Ataque?(otro==libre?6:0):
            estilo==TalentoMesa.Estilo.Carrera?f.Puntos/2:0;
        if(nivel==0)return gusto;
        int v=Valor(mano,i,une,nivel)+gusto;
        if(nivel==1)return v;
        int enlaces=0;
        for(int j=0;j<mano.Count;j++)if(j!=i && (mano[j].Tiene(libre) || mano[j].Tiene(otro)))enlaces++;
        if(estilo==TalentoMesa.Estilo.Calculo)v+=2*enlaces;
        if(otro<0)return v;
        int extremos=(1<<libre)|(1<<otro);
        if((faltan[(Turno+1)%Jugadores]&extremos)==extremos)v+=13;
        if(Jugadores==4 && (faltan[(Turno+2)%4]&extremos)==extremos)v-=7;
        return v;
    }
    public int Elegir(out bool izquierda,int nivel=2,int personaje=-1){
        int mejor=-1,valor=int.MinValue;
        izquierda=false;
        for(int i=0;i<manos[Turno].Count;i++)for(int d=0;d<2;d++){
            if(!Cabe(i,d==0))continue;
            int v=personaje<0?Valor(manos[Turno],i,d==0?Izq:Der,nivel):
                Plan(i,d==0,nivel,TalentoMesa.Tipo(personaje));
            if(Cincos)v+=Premiar(i,d==0)*(nivel+1);
            if(v<=valor)continue;
            mejor=i;valor=v;izquierda=d==0;
        }
        return mejor;
    }
}
