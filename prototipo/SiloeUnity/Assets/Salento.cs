using UnityEngine;

public sealed partial class Tejo {
    bool EnSalento=>escalaViaje==Pasaporte.Salento;
    bool dentroZaguan;
    Rect PuertaSalento=>new Rect(68,Mathf.Max(123,AlturaViaje*.5f-100),264,158);
    Rect VolverCalle=>new Rect(291,17,93,48);
    void EntrarZaguan(){
        dentroZaguan=true;
        sonido.CampanaTaller();
        llegadaViaje=CamaraEstable?0:1;
        Application.targetFrameRate=CamaraEstable?20:30;
        VistaViaje();
    }
    void VistaSalento(){
        var cam=court.cam;
        // Una sola malla. El eje de la puerta está a 5,64 m detrás de la caja.
        float paso=Mathf.SmoothStep(0,1,1-llegadaViaje/.72f);
        float fondo=Mathf.Lerp(-15,-4.65f,paso);
        float altura=Mathf.Lerp(3.25f,1.58f,Mathf.Clamp01(paso*1.42f));
        float amplitud=Mathf.InverseLerp(326,530,AlturaViaje);
        float inclinacion=Mathf.Lerp(4.75f,Mathf.Lerp(5.4f,11.2f,amplitud),Mathf.SmoothStep(0,1,(paso-.77f)/.23f));
        cam.transform.SetPositionAndRotation(new Vector3(0,altura,fondo),Quaternion.Euler(inclinacion,0,0));
        cam.fieldOfView=2*Mathf.Atan((AlturaViaje+margenUI.y)*.5f/Mathf.Lerp(Mathf.Min(397,AlturaViaje*.92f),Mathf.Lerp(372,417,amplitud),paso))*Mathf.Rad2Deg;
    }
    void PintarSalento(){
        if(!recorriendo){
            PistaRuta(1);
            Card(new Rect(83,17,200,48),jade,13);
            Text(new Rect(83,17,200,48),"SALENTO  •  QUINDÍO",15,paper);
        }
        if(dentroZaguan && llegadaViaje>0){
            float opacidad=1-Mathf.Clamp01(Mathf.Abs(llegadaViaje-.72f)/.11f);
            if(opacidad>0)Fill(new Rect(0,-margenUI.y,400,AlturaViaje+margenUI.y),new Color(ink.r,ink.g,ink.b,opacidad));
        }
        if(dentroZaguan)Button(VolverCalle,"CALLE",ink,14);
        Fill(new Rect(0,AlturaViaje-4,400,PieViaje+28),gold,23);
        Fill(new Rect(0,AlturaViaje,400,PieViaje+25),ink,22);
        float y=AlturaViaje+(PieViaje-191)*.5f;
        Dibujo(medallas[Grada.Ines],Cuadro(new Vector2(61,y),Mathf.Min(88,PieViaje-200)));
        Text(new Rect(109,y-37,273,22),"TEJO  •  VISITA DE 5 RONDAS",14,gold);
        Text(new Rect(109,y-17,273,33),"EL ZAGUÁN DE INÉS",21,paper);
        Text(new Rect(103,y+15,287,22),dentroZaguan?"INÉS DEFIENDE LA MANO":"CON INÉS Y NICO",13,paper);
        var info=Centrar(H-169,364,44);
        Fill(info,uva,13);
        Text(info,Local.victoriasSalento==0?"GANA EL LETRERO «EL ZAGUÁN»":"RÉCORD  "+Local.marcaSalento+"   •   VICTORIAS  "+Local.victoriasSalento,14,gold);
        Button(SalidaViaje,!dentroZaguan?"ENTRAR AL PATIO":llegadaViaje>0?"AL PATIO...":"JUGAR TEJO CON INÉS",gold,19);
        PintarPieRuta();
    }
    void ResultadoSalento(){
        float y=H*.653f;
        Card(Centrar(y,354,130),ink,17);
        Title(selloNuevo?"¡LETRERO GANADO!":points[0]>points[1]?"¡GANASTE!":points[0]==points[1]?"EMPATE":"GANÓ INÉS",y-37,20,gold);
        Title(selloNuevo?"EL ZAGUÁN":"SALENTO  •  RÉCORD "+Local.marcaSalento,y,18,paper);
        Title(selloNuevo?"MI PATIO  •  MI LOCAL  •  ESTILO":Recibo+"  •  +"+premio.xp+" XP",y+35,13,paper);
        Button(SiguienteEscala,"IR A MEDELLÍN",gold,18);
        Button(RepetirCiudad,"REVANCHA",jade,15);
        Button(VerCiudades,"VER PATIO",uva,15);
    }
}
