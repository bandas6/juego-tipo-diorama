using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public static class PruebasSala {
    static void Ver(bool ok,string donde){
        if(!ok)throw new Exception("Sala local · "+donde);
    }
    static int Elegir(Domino.Ficha[] mano,Domino.Ficha[] mesa,out bool izq){
        izq=false;
        for(int i=0;i<mano.Length;i++){
            if(mesa.Length==0 || mano[i].Tiene(mesa[mesa.Length-1].b))return i;
            if(mano[i].Tiene(mesa[0].a)){izq=true;return i;}
        }
        return -1;
    }
    public static void Ejecutar(){
        var sala=new SalaDomino(19);
        var uno=sala.Entrar();
        Ver(uno.Silla==0 && !uno.Mover(0,0,false),"falta el rival");
        var dos=sala.Entrar();
        Ver(dos.Silla==1 && sala.Entrar()==null,"sala llena");
        var clientes=new[]{uno,dos};
        int p0=0,p1=0,cierres=0;
        var prueba=uno.Ver();
        prueba.mano[0]=new Domino.Ficha(99,99);
        Ver(uno.Ver().mano[0].a!=99,"copia aislada");
        for(int m=0;m<1000;m++){
            if(m>0)Ver(sala.Revancha(m+19),"revancha");
            Ver(uno.Ver().turno==m%2 && !sala.Revancha(2),"rotación y bloqueo");
            for(int n=0;n<120;n++){
                var a=uno.Ver();var b=dos.Ver();
                Ver(a.version==b.version && a.turno==b.turno && a.rival==b.mano.Length &&
                    b.rival==a.mano.Length && a.puntos0==b.puntos0 && a.puntos1==b.puntos1,"ambos clientes");
                Ver(a.mano.Length+b.mano.Length+a.mesa.Length+a.reservas==28,"doble seis");
                if(a.estado!=Domino.Fin.EnJuego){
                    if(a.estado==Domino.Fin.Cierre)cierres++;
                    if(a.ganador<0){p0++;p1++;}
                    else if(a.ganador==0)p0+=3;else p1+=3;
                    Ver(a.puntos0==p0 && a.puntos1==p1 && a.ronda==m+1,"tabla local");
                    Ver(!uno.Mover(a.version,0,false) && !dos.Mover(b.version,0,false),"fin cerrado");
                    break;
                }
                int t=a.turno;
                var turno=clientes[t];
                int i=Elegir(t==0?a.mano:b.mano,a.mesa,out bool izq);
                Ver(!clientes[1-t].Mover(a.version,i,izq),"turno ajeno");
                Ver(!turno.Mover(a.version,-2,false) && !turno.Mover(a.version,100,false),"índices");
                Ver(!turno.Mover(a.version+1,i,izq) && turno.Mover(a.version,i,izq),"orden");
                Ver(!turno.Mover(a.version,i,izq),"repetición");
                Ver(n<119,"partida interminable");
            }
        }
        Debug.Log($"Sala OK · 1000 partidas, {cierres} cierres, clasificación J1 {p0} y J2 {p1}");
    }
    // Exclusivamente editor. Dos canales TCP independientes, efímeros y limitados
    // a 127.0.0.1. El cliente de prueba solo decide con lo recibido en su canal.
    sealed class Canal:IDisposable {
        readonly TcpClient ladoSala,ladoJugador;
        readonly BinaryWriter salidaSala,salidaJugador;
        readonly BinaryReader entradaSala,entradaJugador;
        readonly SalaDomino.Terminal terminal;
        public Canal(TcpListener local,SalaDomino.Terminal terminal){
            this.terminal=terminal;
            ladoJugador=new TcpClient();
            ladoJugador.Connect(IPAddress.Loopback,((IPEndPoint)local.LocalEndpoint).Port);
            ladoSala=local.AcceptTcpClient();
            foreach(var lado in new[]{ladoJugador,ladoSala}){
                lado.NoDelay=true;
                lado.SendTimeout=lado.ReceiveTimeout=3000;
            }
            salidaSala=new BinaryWriter(ladoSala.GetStream());
            entradaSala=new BinaryReader(ladoSala.GetStream());
            salidaJugador=new BinaryWriter(ladoJugador.GetStream());
            entradaJugador=new BinaryReader(ladoJugador.GetStream());
        }
        void Enviar(Domino.Ficha[] fichas){
            salidaSala.Write(fichas.Length);
            foreach(var f in fichas){salidaSala.Write((byte)f.a);salidaSala.Write((byte)f.b);}
        }
        Domino.Ficha[] Recibir(){
            int n=entradaJugador.ReadInt32();
            Ver(n>=0 && n<=28,"trama incompleta");
            var fichas=new Domino.Ficha[n];
            for(int i=0;i<n;i++)fichas[i]=new Domino.Ficha(entradaJugador.ReadByte(),entradaJugador.ReadByte());
            return fichas;
        }
        public void Jugar(){
            var vista=terminal.Ver();
            salidaSala.Write(vista.version);
            Enviar(vista.mano);Enviar(vista.mesa);
            salidaSala.Flush();
            int version=entradaJugador.ReadInt32();
            int i=Elegir(Recibir(),Recibir(),out bool izq);
            salidaJugador.Write(version);salidaJugador.Write(i);salidaJugador.Write(izq);
            salidaJugador.Flush();
            Ver(terminal.Mover(entradaSala.ReadInt32(),entradaSala.ReadInt32(),entradaSala.ReadBoolean()),"movimiento por canal");
        }
        public void Dispose(){ladoSala.Dispose();ladoJugador.Dispose();}
    }
    public static void DosConexiones(){
        var sala=new SalaDomino(317);
        var a=sala.Entrar();var b=sala.Entrar();
        var local=new TcpListener(IPAddress.Loopback,0);
        try{
            local.Start(2);
            using(var uno=new Canal(local,a))
            using(var dos=new Canal(local,b)){
                local.Stop();
                for(int m=0;m<12;m++){
                    if(m>0)Ver(sala.Revancha(m+317),"siguiente mano");
                    for(int n=0;n<120;n++){
                        var v=a.Ver();
                        if(v.estado!=Domino.Fin.EnJuego)break;
                        (v.turno==0?uno:dos).Jugar();
                    }
                    Ver(a.Ver().estado!=Domino.Fin.EnJuego && a.Ver().ganador==b.Ver().ganador,"ambos terminan");
                }
                Debug.Log("Sala TCP OK · dos clientes locales, 12 manos, "+a.Ver().version+" cambios");
            }
        }finally{local.Stop();}
    }
}
