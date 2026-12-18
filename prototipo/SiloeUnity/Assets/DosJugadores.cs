using UnityEngine;

public sealed partial class Tejo {
    bool mismoCelular,entregar;
    bool Dos=>mismoCelular && !enLiga;
    bool Humano=>turn==0 || Dos;
    string TurnoLocal=>"J"+(turn+1)+"  •  "+Nombres[turn==0?jugador:Rival];
    Rect ElegirDos=>new Rect(18,H*.944f-24,156,48);
    Rect SegundoActor=>new Rect(183,H*.944f-24,199,48);
    Rect RecibirCelular=>Centrar(H*.808f,330,62);
    void SelectorDos(){
        bool nivel=!Dos && (lugar==EstacionesPatio.Lugar.Parques || lugar==EstacionesPatio.Lugar.Billar);
        Button(ElegirDos,Dos?"2 PERSONAS":nivel?"CPU • "+TalentoMesa.Nombre(TalentoMesa.Nivel(Rival)):"VS. CPU",Dos?gold:ink,nivel?13:15);
        var r=SegundoActor;
        Card(r,uva,14);
        Dibujo(caras[Rival],Cuadro(new Vector2(r.x+23,r.center.y),39),20);
        Text(new Rect(r.x+46,r.y,120,nivel?27:r.height),Nombres[Rival],Rival==10?11:13,paper);
        if(nivel)Text(new Rect(r.x+44,r.y+22,131,22),TalentoMesa.Pista(Rival,lugar==EstacionesPatio.Lugar.Billar?3:4),11,gold);
        Dibujo(Arte("cambio"),Cuadro(new Vector2(r.xMax-19,r.center.y),21));
    }
    void AvisarCambio(){
        Fill(new Rect(0,0,400,H),new Color(.075f,.035f,.105f,.82f));
        if(mode==Mode.Domino)ClasificacionSala();else if(mode==Mode.Billar)MarcadorBillar();
        else if(mode==Mode.Parques)MarcadorParques();else Board();
        Title("PASA EL CELULAR",H*.288f,27,gold);
        var centro=new Vector2(200,H*.47f);
        float lado=Mathf.Min(H*.237f,190);
        Fill(Cuadro(centro,lado+9),turn==0?gold:red,lado);
        Dibujo(caras[turn==0?jugador:Rival],Cuadro(centro,lado),lado*.5f);
        Title(TurnoLocal,H*.65f,21,paper);
        Button(RecibirCelular,"¡ESTOY LISTO!",gold);
        Text(BackButton,"PAUSA",14,paper);
    }
    void AccionCambio(Vector2 p,bool down){
        if(Input.GetKeyDown(KeyCode.Escape) || (down && BackButton.Contains(p))){
            paused=true;sonido.Pausar(true);return;
        }
        if(down && RecibirCelular.Contains(p))entregar=false;
    }
    void CambioTejo(){
        turn=1;
        power=lateral=elapsed=desvio=0;
        Disc.gameObject.SetActive(true);
        if(Dos){
            mode=Mode.Ready;
            entregar=true;
            zoom=0;tiro=null;
        }else{
            decision=Rivales.Elegir(enLiga && Ruta.FaltaRival?Ruta.AzarRival():dado,Rival,paso,activas,previo,points[0]-points[1],Rounds-round+1,EnGira?escalaViaje==1:enLiga && Alameda,EnGira?escalaViaje==2:enLiga && Mirador);
            target=decision.blanco;
            mode=Mode.RivalAim;
        }
        sonido.Turno(Rival,round);
        PositionDisc();
    }
    void CambioSapo(){
        if(turn==1)round++;
        turn=1-turn;
        tanda.Recoger(tipoMesa);
        entregar=Dos;
        if(Dos)zoom=0;
    }
    void ResultadoDos(){
        Card(Centrar(H*.50f,356,145),ink,22);
        Title(Ganador<0?"EMPATE":"GANÓ J"+(Ganador==jugador?1:2),H*.50f-44,27,gold);
        Title(points[0]+"    A    "+points[1],H*.50f,26,paper);
        Title("DUELO LOCAL  •  SIN COPAS",H*.50f+43,14,paper);
        Button(PlayButton,"REVANCHA",gold,23);
        Button(BackButton,"VOLVER AL PATIO",jade,16);
    }
}
