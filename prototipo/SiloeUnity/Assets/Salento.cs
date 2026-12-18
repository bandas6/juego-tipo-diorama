using UnityEngine;

public sealed partial class Tejo {
    bool EnSalento=>escalaViaje==Pasaporte.Salento;
    bool dentroZaguan;
    Rect PuertaSalento=>new Rect(60,Mathf.Max(123,AlturaViaje*.5f-93),280,178);
    Rect VolverCalle=>new Rect(291,17,93,48);
    void EntrarZaguan(){
        if(plazaCiudad){CambiarEscala(escalaViaje);return;}
        dentroZaguan=true;
        sonido.CampanaTaller();
        llegadaViaje=CamaraEstable || EnFinca?0:1;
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
            PistaRuta(ParadaActual);
            MarcarPremio();
            Card(new Rect(83,17,200,48),jade,13);
            Text(new Rect(83,17,200,48),EnMauro?"ALTAGRACIA  •  PEREIRA":EnVera?"CALDAS  •  ANTIOQUIA":EnFinca?"FINCA  •  CUCUNUBÁ":plazaCiudad?Pasaporte.Nombres[escalaViaje]:"SALENTO  •  QUINDÍO",EnSalento?15:13,paper);
        }
        if(dentroZaguan && llegadaViaje>0){
            float opacidad=1-Mathf.Clamp01(Mathf.Abs(llegadaViaje-.72f)/.11f);
            if(opacidad>0)Fill(new Rect(0,-margenUI.y,400,AlturaViaje+margenUI.y),new Color(ink.r,ink.g,ink.b,opacidad));
        }
        if(dentroZaguan)Button(VolverCalle,"CALLE",ink,14);
        var matriz=GUI.matrix;
        GUI.matrix=matriz*Matrix4x4.Translate(Vector3.up*Despeje);
        Fill(new Rect(0,AlturaViaje-4,400,PieViaje+28),gold,23);
        Fill(new Rect(0,AlturaViaje,400,PieViaje+25),ink,22);
        float y=AlturaViaje+35;
        Dibujo(medallas[Rival],Cuadro(new Vector2(51,y),62));
        Text(new Rect(84,y-24,299,20),EnMauro?"SAPO  •  2 RONDAS DE 6":EnVera?"CANICAS  •  PRIMERO A 4":EnFinca?"CUCUNUBÁ  •  5 TIROS":plazaCiudad?"TEJO  •  SAPO  •  DOMINÓ":"TEJO  •  5 RONDAS",13,gold);
        Text(new Rect(84,y-4,299,28),Pasaporte.Lugares[escalaViaje],EnMauro?17:19,paper);
        if(EnMauro || EnVera || EnFinca){
            bool premio=EnFinca?Local.victoriasFinca>0:EnVera?Local.victoriasVera>0:Local.victoriasMauro>0;
            var r=FichaNorte;
            if(EnVera && dentroZaguan){
                r.width=219;
                Button(EnsayoBolas,"PRACTICAR",jade,13);
            }
            Fill(r,uva,13);
            Text(r,(premio?"VER EN 3D • ":"PREMIO • ")+(EnFinca?"OVEJITA":EnVera?"MATERA":"MOLINO DE CAFÉ")+"  ›",14,gold);
        }else{
            var info=Centrar(H-141,362,32);
            Fill(info,uva,13);
            Text(info,plazaCiudad?"GANA UN SELLO POR JUEGO":Local.victoriasSalento==0?"GANA EL LETRERO «EL ZAGUÁN»":"RÉCORD  "+Local.marcaSalento+"   •   VICTORIAS  "+Local.victoriasSalento,14,gold);
        }
        Button(SalidaViaje,!dentroZaguan?"ENTRAR AL PATIO":llegadaViaje>0?"AL PATIO...":EnFinca?"JUGAR CUCUNUBÁ":EnMauro?"JUGAR SAPO CON MAURO":EnVera?"JUGAR CANICAS CON VERA":"JUGAR TEJO CON INÉS",gold,EnVera?17:19);
        PintarPieRuta();
        GUI.matrix=matriz;
    }
    void ResultadoMauro(){
        float y=H*.668f;
        Card(RegaloMauro,premioNorte?jade:ink,17);
        Title(premioNorte?"¡GANASTE EL MOLINO!":points[0]>points[1]?"¡GANASTE!":points[0]==points[1]?"EMPATE":"GANÓ MAURO",y-17,20,gold);
        Title(Local.victoriasMauro>0?"VER MOLINO EN 3D  ›":"ALTAGRACIA  •  RÉCORD "+Local.marcaMauro,y+16,16,paper);
        Button(SiguienteEscala,"IR A CALDAS",gold,18);
        Button(RepetirCiudad,"REVANCHA",jade,15);
        Button(VerCiudades,"VER PATIO",uva,15);
    }
    void ResultadoSalento(){
        float y=H*.653f;
        Card(Centrar(y,354,130),ink,17);
        Title(selloNuevo?"¡LETRERO GANADO!":points[0]>points[1]?"¡GANASTE!":points[0]==points[1]?"EMPATE":"GANÓ INÉS",y-37,20,gold);
        Title(selloNuevo?"EL ZAGUÁN":"SALENTO  •  RÉCORD "+Local.marcaSalento,y,18,paper);
        Title(selloNuevo?"MI PATIO  •  MI LOCAL  •  ESTILO":Recibo+"  •  +"+premio.xp+" XP",y+35,13,paper);
        Button(SiguienteEscala,"IR A ALTAGRACIA",gold,18);
        Button(RepetirCiudad,"REVANCHA",jade,15);
        Button(VerCiudades,"VER PATIO",uva,15);
    }
}
