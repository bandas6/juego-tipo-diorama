using UnityEngine;

public sealed partial class Tejo {
    bool mismoCelular,entregar;
    // Solo vive mientras la pareja siga en la mesa. Cada partida admite un cierre.
    struct SerieLocal {
        public int uno,dos,empates;
        public int Total=>uno+dos+empates;
        public bool abierta;
        public void Anotar(int a,int b){
            if(!abierta)return;
            abierta=false;
            if(a>b)uno++;else if(a<b)dos++;else empates++;
        }
    }
    SerieLocal serieLocal;
    void PrepararMarcador(){
        serieLocal.abierta=Dos;
        balance[0]=balance[1]=default;
    }
    void OcultarManoLocal(){
        if(mode==Mode.Domino && EsSala && domino!=null && domino.Estado==Domino.Fin.EnJuego)entregar=true;
    }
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
        bool revancha=mode!=Mode.Domino && serieLocal.Total>0;
        Title(TurnoLocal,H*(revancha?.637f:.65f),(turn==0?jugador:Rival)==10?18:21,paper);
        if(revancha)Title($"SERIE   •   J1  {serieLocal.uno}    J2  {serieLocal.dos}    EMPATES  {serieLocal.empates}",H*.70f,14,gold);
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
        bool fichas=mode==Mode.Parques;
        int a=fichas?parques.EnMeta(0):points[0],b=fichas?parques.EnMeta(1):points[1];
        string juego=fichas?"FICHAS EN META":mode==Mode.Billar?"TRES BANDAS":mode==Mode.Sapo?"SAPO":"TEJO";
        float y=H*.487f;
        Card(Centrar(y,356,294),ink,21);
        Text(Centrar(y-114,340,44),a==b?"¡EMPATE!":a>b?"¡GANÓ J1!":"¡GANÓ J2!",27,gold);
        Text(Centrar(y-78,340,30),juego+"    •    "+a+"  A  "+b,18,paper);
        Fill(Centrar(y-41,316,27),uva,8);
        Text(Centrar(y-41,316,27),"SERIE LOCAL    •    "+serieLocal.Total+(serieLocal.Total==1?" PARTIDA":" PARTIDAS"),14,paper);
        for(int j=0;j<2;j++){
            float x=91+218*j;
            int id=j==0?jugador:Rival;
            var centro=new Vector2(x,y+9);
            Fill(Cuadro(centro,60),j==0?gold:red,30);
            Dibujo(caras[id],Cuadro(centro,54),27);
            Text(new Rect(x-66,y+41,132,22),Nombres[id],id==10?11:13,paper);
            var banda=new Rect(x-54,y+68,108,33);
            Fill(banda,j==0?gold:red,10);
            Text(banda,j==0?"J1    "+serieLocal.uno:"J2    "+serieLocal.dos,18,j==0?ink:paper);
        }
        Text(Centrar(y+17,94,25),"EMPATES",13,paper);
        Text(Centrar(y+48,82,36),serieLocal.empates.ToString(),24,gold);
        Text(Centrar(y+123,340,25),"LA SERIE TERMINA AL VOLVER AL PATIO",13,paper);
        Button(PlayButton,"REVANCHA",gold,23);
        Button(BackButton,"VOLVER AL PATIO",jade,16);
    }
}
