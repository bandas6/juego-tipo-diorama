using UnityEngine;

// La identidad de la mesa, sus cuatro asientos y el paño corresponden a la parada.
public static class DominoViaje {
    static readonly int[] socios={12,14,1},rivales={11,5,3};
    public static void Sentar(int[] puestos,int jugador,int ciudad){
        puestos[0]=jugador;
        puestos[1]=Pasaporte.Anfitrion(ciudad,jugador);
        int presentes=(1<<jugador)|(1<<puestos[1]);
        for(int i=2;i<4;i++){
            int id=i==2?socios[ciudad]:rivales[ciudad];
            while((presentes&(1<<id))!=0)id=(id+1)%LigaSiloe.Total;
            puestos[i]=id;
            presentes|=1<<id;
        }
    }
    public static int Nivel(int ciudad,int asiento)=>asiento==2?1:ciudad;
}

public sealed partial class Tejo {
    bool viajeMesa=>EnGira && !VisitaLocal && juegoGira==2;
    bool desdeVitrina;
    int modalidadCasa;
    void PrepararMesaDeViaje(int ciudad){
        OcultarSolar();
        modalidadMesa=1;
        DominoViaje.Sentar(sillas,jugador,ciudad);
        court.MesaDeViaje(ciudad);
        court.grada.PrepararMesa();
    }
    void PresentarMesa(float t){
        var cam=court.cam;
        var giro=Quaternion.Euler(17+5*t,-5*t,0);
        cam.fieldOfView=2*Mathf.Atan(.5f*AlturaViaje/385)*Mathf.Rad2Deg;
        cam.transform.SetPositionAndRotation(new Vector3(0,1.08f+.18f*t,0)-giro*Vector3.forward*(4.88f+1.18f*t),giro);
        court.grada.MesaDeViaje(sillas,giro);
    }
    void ResumenGiraMesa(){
        float y=H*.653f;
        int id=escalaViaje;
        int ganador=domino.Ganador;
        Card(Centrar(y,358,136),ink,19);
        Text(Centrar(y-43,343,25),Pasaporte.Nombres[id]+"   •   "+Libreta.Sellos+"/3 SELLOS",14,paper);
        Title(ganador<0?"EMPATE":ganador==0?"¡GANARON!":"GANARON LOS RIVALES",y-13,20,gold);
        Title((domino.Estado==Domino.Fin.Salida?"SALIDA":"CIERRE")+" • "+domino.PuntosEquipo(0)+" A "+domino.PuntosEquipo(1)+" EN MANO",y+17,14,paper);
        Title(selloNuevo?"VER "+Miniaturas[IdRecuerdo]+" EN 3D":Libreta.triunfos[id]>0?
            "RÉCORD • "+Libreta.marcas[id]+" PUNTOS AL RIVAL":"GANA UNA MANO PARA SELLAR",y+45,13,gold);
        BotonesViaje();
    }
}
