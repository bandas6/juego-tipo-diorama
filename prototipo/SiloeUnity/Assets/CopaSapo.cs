using UnityEngine;

public sealed partial class Tejo {
    const string ClaveJuego="siloe.cali.juego";
    static readonly string[] MesasZona={"UN SAPO","TRES EN LÍNEA","MESA DOBLE"};
    LigaSapo ligaSapo;
    LigaSapo.Ruta RutaSapo=>ligaSapo.Actual(jugador,zona);
    bool copaSapo,invitadoSapo;
    bool EnCopaSapo=>enLiga && mapaSapo;
    int rondasLibres;
    MesaSapo mesaLibre;

    // La vista previa y el duelo comparten mueble, grada y rival.
    void PrepararCopaSapo(){
        if(!EnCopaSapo){
            rivalLibre=Rival;
            mesaLibre=tipoMesa;
            rondasLibres=rondasSapo;
        }
        enLiga=true;
        paso=RutaSapo.victorias;
        Rival=LigaSapo.Oponente(jugador,zona,paso);
        tipoMesa=LigaSapo.Mesa(zona);
        rondasSapo=LigaSapo.Rondas(paso);
        copaSapo=invitadoSapo=false;
        if(mesaSapo)mesaSapo.gameObject.SetActive(false);
        ReiniciarPaseo();
        lugar=EstacionesPatio.Lugar.Sapo;
        acercamiento=1;
        piezas.EscenarioCopa(zona);
        court.grada.EnCancha(jugador,Rival,liga.Nivel,paso+zona*5,zona==1,zona==2);
        VistaPatio();
    }
    void SalirCopaSapo(){
        if(mesaSapo)mesaSapo.gameObject.SetActive(false);
        ReiniciarPaseo();
        tipoMesa=mesaLibre;
        rondasSapo=rondasLibres;
        piezas.ElegirMesa(tipoMesa);
        piezas.Aplicar(decorado);
    }
    void GuardarCopaSapo(){
        int antes=liga.Ganados;
        copaSapo=RutaSapo.Registrar(points[0],points[1]);
        ligaSapo.ultimaZona=copaSapo?Mathf.Min(zona+1,LigaSapo.Zonas-1):zona;
        ligaSapo.Guardar();
        liga.invitadosSapo=ligaSapo.Invitados();
        invitadoSapo=liga.Ganados>antes;
        Debug.Log($"Siloe Copa Sapo zona {zona} duelo {paso+1} ronda {round} marcador {points[0]}-{points[1]} copa {copaSapo}");
    }
    void ContinuarCopaSapo(){
        if(points[0]<=points[1]){
            JugarSapo();
            return;
        }
        if(copaSapo){
            if(zona+1<LigaSapo.Zonas)zona++;
            AbrirCiudad();
        }else AbrirLiga();
    }
    void RutaDeSapo(){
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Card(Centrar(48,216,58),ink,18);
        Text(Centrar(37,214,26),"COPA DE SAPO",14,gold);
        Text(Centrar(60,214,28),barrios[zona],21,paper);
        var centro=new Vector2(349,48);
        Dot(centro,29,ink);
        IconoCiudad("copa",centro+Vector2.up*8,24,gold);
        Text(Cuadro(centro+Vector2.down*13,45),ligaSapo.Copas(zona).ToString(),14,paper);
        float fila=Mathf.Max(111,.165f*H);
        Fill(Centrar(fila,288,7),ink,3);
        for(int i=0;i<LigaSapo.Duelos;i++){
            int rival=LigaSapo.Oponente(jugador,zona,i);
            var c=new Vector2(56+i*72,fila);
            float r=i==paso?31:24;
            Dot(c,r+3,ink);
            Dot(c,r,i==paso?gold:i<paso?jade:paper);
            Dibujo(caras[rival],Cuadro(c,2*r-6),r);
            if(i<paso){
                var marca=c+new Vector2(14,14);
                Dot(marca,12,jade);
                Dibujo(Arte("listo"),Cuadro(marca,19));
            }
        }
        float y=H*.704f;
        Card(Centrar(y,356,Mathf.Min(108,H*.161f)),uva,18);
        Text(Centrar(y-29,350,25),MesasZona[zona]+"   •   "+(paso==4?"FINAL":"DUELO "+(paso+1)+" DE 5"),14,gold);
        Text(Centrar(y,348,31),Nombres[Rival],22,paper);
        string pista=RutaSapo.Jugadas>0?RutaSapo.Avance:RutaSapo.rondas>0?"RONDA "+(RutaSapo.rondas+1)+" DE "+rondasSapo+"   •   "+RutaSapo.propio+" - "+RutaSapo.contrario:
            rondasSapo+" RONDAS   •   6 ARGOLLAS POR TURNO";
        Text(Centrar(y+29,350,24),pista,13,paper);
        Rotulo("boton",PlayButton.center.y+2,350);
        Text(PlayButton,RutaSapo.EnCurso?"SEGUIR EL DUELO":paso==4?"JUGAR LA FINAL":"JUGAR DUELO "+(paso+1),21,ink);
        Card(Centrar(BackButton.center.y,208,37),ink,17);
        Text(BackButton,"VOLVER A CALI",15,paper);
    }
    void ResultadoCopaSapo(){
        if(copaSapo)PresentarPremio(H*.284f);
        bool gana=points[0]>points[1];
        if(copaSapo)Button(PremioArgolla,(ligaSapo.Acabado==zona+1?"EQUIPADA • ":"VER ARGOLLA • ")+FichaSapo.Nombres[zona+1],jade,15);
        string titulo=copaSapo?"¡COPA DE "+barrios[zona]+"!":gana?"¡DUELO GANADO!":points[0]==points[1]?"¡EMPATE!":"GANÓ "+Nombres[Rival];
        float y=H*.674f;
        Card(Centrar(y,360,116),ink,18);
        Text(Centrar(y-33,350,29),titulo,20,gold);
        Text(Centrar(y,350,32),points[0]+"   A   "+points[1],23,paper);
        string detalle=copaSapo?(zona==2?"¡CAMPEÓN DE CALI!":barrios[zona+1]+" DISPONIBLE"):
            gana?"SIGUE "+Nombres[LigaSapo.Oponente(jugador,zona,paso+1)]:"REINTENTA EL DUELO "+(paso+1)+" DE 5";
        if(invitadoSapo)detalle="YA PUEDES ELEGIR A "+Nombres[Rival];
        Text(Centrar(y+33,350,24),detalle,13,gold);
        string accion=copaSapo?(zona==2?"VER CALI":"IR A "+barrios[zona+1]):gana?"SIGUIENTE DUELO":"REVANCHA";
        Button(PlayButton,accion,gold,21);
        Card(Centrar(BackButton.center.y,208,37),ink,17);
        Text(BackButton,"VOLVER A CALI",15,paper);
    }
}
