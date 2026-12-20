using System;

// La sala decide los turnos y lleva la clasificación de la sesión. Cada terminal
// recibe copias de las fichas públicas y de su propia mano, nunca del pozo.
public sealed class SalaDomino {
    public readonly struct Vista {
        public readonly int version,turno,reservas,rival,ganador,ronda,puntos0,puntos1;
        public readonly Domino.Ficha[] mano,mesa;
        public readonly Domino.Fin estado;
        internal Vista(SalaDomino sala,int silla){
            var d=sala.Partida;
            version=sala.Version;
            ronda=sala.Ronda;
            puntos0=sala.Puntos(0);
            puntos1=sala.Puntos(1);
            estado=d.Estado;ganador=d.Ganador;
            turno=d.Turno;reservas=d.Reservas;rival=d.Cantidad(1-silla);
            mano=new Domino.Ficha[d.Cantidad(silla)];
            for(int i=0;i<mano.Length;i++)mano[i]=d.VerMano(silla)[i];
            mesa=new Domino.Ficha[d.Mesa.Count];
            for(int i=0;i<mesa.Length;i++)mesa[i]=d.Mesa[i];
        }
    }
    public sealed class Terminal {
        readonly SalaDomino sala;
        public int Silla{get;}
        internal Terminal(SalaDomino sala,int silla){this.sala=sala;Silla=silla;}
        public Vista Ver(){lock(sala.puerta)return new Vista(sala,Silla);}
        public bool Mover(int version,int ficha,bool izquierda)=>sala.Mover(Silla,version,ficha,izquierda);
    }
    readonly object puerta=new object();
    readonly int[] puntos=new int[2];
    int ocupadas;
    public int Version{get;private set;}
    public int Ronda{get;private set;}=1;
    // Solo el anfitrión local usa el motor directamente para dibujar sin asignar por fotograma.
    internal Domino Partida{get;private set;}
    public SalaDomino(int semilla){Partida=new Domino(semilla);}
    public Terminal Entrar(){
        lock(puerta)return ocupadas==2?null:new Terminal(this,ocupadas++);
    }
    public int Puntos(int silla){lock(puerta)return puntos[silla];}
    public bool Revancha(int semilla){
        lock(puerta){
            if(Partida.Estado==Domino.Fin.EnJuego)return false;
            Partida=new Domino(semilla,2,Ronda%2);
            Ronda++;Version++;
            return true;
        }
    }
    bool Mover(int silla,int version,int i,bool izquierda){
        lock(puerta){
            var d=Partida;
            if(ocupadas<2 || d.Estado!=Domino.Fin.EnJuego || d.Turno!=silla ||
                version!=Version || i< -1)return false;
            if(i==-1?!d.RobarOPasar():!d.Poner(i,izquierda))return false;
            Version++;
            if(d.Estado!=Domino.Fin.EnJuego){
                if(d.Ganador<0){puntos[0]++;puntos[1]++;}
                else puntos[d.Ganador]+=3;
            }
            return true;
        }
    }
}
