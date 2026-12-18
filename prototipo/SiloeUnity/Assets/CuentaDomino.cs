using UnityEngine;

// El desglose solo está disponible al terminar. Las salas compartidas
// conservan las manos privadas incluso al mostrar el recuento.
public sealed partial class Tejo {
    bool contandoMesa;
    Rect VerCuenta=>Centrar(H*(retoMesa?.626f:.658f)-109,221,46);
    Rect CerrarCuenta=>Centrar(H-46,334,53);
    void CuentaMesa(){
        Fill(new Rect(0,0,400,H),ink);
        bool cierre=domino.Estado==Domino.Fin.Cierre;
        string frase=cierre?(domino.Ganador<0?"EMPATE EN PUNTOS":"GANA LA SUMA MÁS BAJA"):
            EsSala?"J"+(domino.Turno+1)+" SE QUEDÓ SIN FICHAS":
            domino.Turno==0?"TE QUEDASTE SIN FICHAS":Nombres[sillas[domino.Turno]]+" SALIÓ";
        Title(cierre?"CIERRE":"SALIDA",38,24,gold);
        Title(domino.Cincos?"PUNTAS DE 5  •  GANA EL MAYOR TOTAL":frase,76,domino.Cincos?14:16,paper);
        float espacio=(H-232)/domino.Jugadores;
        for(int k=0;k<domino.Jugadores;k++){
            int asiento=domino.Jugadores==4?(k==1?2:k==2?1:k):k;
            string nombre=EsSala?"J"+(asiento+1):asiento==0?"TÚ":asiento==2?"SOCIO":domino.Jugadores==2?"RIVAL":"RIVAL "+(asiento==1?"1":"2");
            float y=103+k*espacio;
            var color=asiento%2==0?gold:red;
            var caja=new Rect(17,y,366,espacio-8);
            Fill(caja,uva,14);
            Fill(new Rect(17,y,366,34),color,11);
            var c=asiento%2==0?ink:paper;
            int id=sillas[asiento];
            Dibujo(caras[id],new Rect(24,y+2,30,30),15);
            Text(new Rect(55,y,210,34),nombre+" • "+Nombres[id],id==10?10:12,c);
            int puntos=domino.Puntos(asiento);
            Text(new Rect(264,y,110,34),puntos+(puntos==1?" PUNTO":" PUNTOS"),14,c);
            int cantidad=domino.Cantidad(asiento);
            float espacioMano=espacio-(domino.Cincos?32:0);
            float centro=y+(espacioMano+26)/2;
            if(domino.Cincos)Title("ANOTÓ "+domino.Anotados(asiento)+"   −   MANO "+domino.Descuento(asiento)+"   =   "+domino.Total(asiento),y+espacio-28,14,gold);
            if(cantidad==0 || EsSala){
                Text(Centrar(centro,330,34),cantidad==0?"SIN FICHAS":cantidad+(cantidad==1?" FICHA":" FICHAS")+" • MANO PRIVADA",14,paper);
                continue;
            }
            var mano=domino.VerMano(asiento);
            int filas=(cantidad+6)/7;
            float paso=Mathf.Min(69,(espacioMano-48)/filas);
            for(int i=0;i<cantidad;i++){
                int col=i%7,fila=i/7;
                int columnas=Mathf.Min(7,cantidad-7*fila);
                var p=new Vector2(200+(col-(columnas-1)*.5f)*43,centro+(fila-(filas-1)*.5f)*paso-1);
                DibujarFicha(mano[i],p,(paso-5)*.5f,true,paper);
            }
        }
        string suma=domino.Jugadores==4?"TU PAREJA":"J1";
        string otra=domino.Jugadores==4?"RIVALES":"J2";
        if(!EsSala && domino.Jugadores==2){suma="TÚ";otra="RIVAL";}
        if(domino.Cincos)Title("MANO REDONDEADA AL 5 MÁS CERCANO",H-104,14,gold);
        else Title(suma+"  "+domino.PuntosEquipo(0)+"    •    "+otra+"  "+domino.PuntosEquipo(1),H-104,16,gold);
        Button(CerrarCuenta,"VOLVER AL RESULTADO",gold,16);
    }
}
