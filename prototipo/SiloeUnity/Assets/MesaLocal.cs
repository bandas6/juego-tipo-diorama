using UnityEngine;

public sealed partial class Tejo {
    SalaDomino sala;
    readonly SalaDomino.Terminal[] puestos=new SalaDomino.Terminal[2];
    bool EsSala=>modalidadMesa==3;
    int PuestoVisible=>EsSala?domino.Turno:0;
    System.Collections.Generic.IReadOnlyList<Domino.Ficha> ManoVisible=>domino.VerMano(PuestoVisible);
    void AbrirSala(int semilla,bool revancha){
        if(revancha && sala!=null){
            if(!sala.Revancha(semilla))throw new System.InvalidOperationException("La mano sigue en juego");
        }else{
            sala=new SalaDomino(semilla);
            puestos[0]=sala.Entrar();puestos[1]=sala.Entrar();
        }
        domino=sala.Partida;
        turn=salidaMesa=domino.Turno;
        entregar=true;
    }
    void CerrarSala(){
        sala=null;
        puestos[0]=puestos[1]=null;
        modalidadMesa=0;
    }
    string TablaSala=>"J1  "+sala.Puntos(0)+"    •    J2  "+sala.Puntos(1);
    void ClasificacionSala(){
        Title("SALA LOCAL  •  MANO "+sala.Ronda,42,19,gold);
        Title(TablaSala,83,20,paper);
        Title("3 POR GANAR  •  1 POR EMPATAR",119,12,gold);
    }
    void ResultadoSala(){
        int a=sala.Puntos(0),b=sala.Puntos(1);
        string titulo=domino.Ganador<0?"EMPATE":"GANÓ J"+(domino.Ganador+1);
        Card(Centrar(H*.658f,350,142),ink,22);
        Title(titulo,H*.658f-44,22,gold);
        Title((domino.Estado==Domino.Fin.Salida?"SALIDA":"CIERRE")+"  •  "+domino.Puntos(0)+" A "+domino.Puntos(1)+" EN MANO",H*.658f-8,15,paper);
        Title((a==b?"IGUALES":a>b?"LIDERA J1":"LIDERA J2")+"     "+TablaSala,H*.658f+24,15,gold);
        Title("LA TABLA SE BORRA AL SALIR",H*.658f+51,11,paper);
        Button(PlayButton,"REVANCHA",gold,20);
        Button(BackButton,"CERRAR SALA",uva,15);
    }
}
