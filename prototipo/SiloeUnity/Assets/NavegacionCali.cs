using UnityEngine;
using Lugar=EstacionesPatio.Lugar;

public sealed partial class Tejo {
    enum PanelRuta { Mapa, Juegos, Destinos, Copas }
    PanelRuta panelRuta;
    bool desdeJuegos,gestoRuta,arrastreRuta;
    Vector2 inicioRuta;
    static readonly Lugar[] mesasJuegos={Lugar.Tejo,Lugar.Sapo,Lugar.Domino,Lugar.Billar,Lugar.Parques};
    static readonly string[] modosJuegos={
        "5 RONDAS  •  APUNTA AL ARO","6 ARGOLLAS POR TURNO","CLÁSICO, CERRADO O PUNTAS DE 5",
        "BOLA 8, BOLA 9 O CARAMBOLA","RÁPIDO O TRADICIONAL"
    };
    Rect VerRivales=>new Rect(293,MapaH+SelectorH+4,95,46);
    Rect PistaSiguiente=>new Rect(255,78,129,44);
    Rect PistaPrevia=>new Rect(12,78,129,44);
    float PasoMenu=>panelRuta==PanelRuta.Copas?Mathf.Min(132,(H-278)/3):Mathf.Min(101,(H-197)/7);
    Rect FilaMenu(int i)=>new Rect(16,116+i*PasoMenu,368,PasoMenu-8);
    Rect TodasCopas=>new Rect(16,H-75,panelRuta==PanelRuta.Juegos?206:368,54);
    Rect GuiaFila(int i)=>new Rect(330,FilaMenu(i).y,54,FilaMenu(i).height);
    int guiaJuego=-1;
    bool catalogoRural;
    void ElegirCopa(int i){
        if(juegoCali==i && Disponible)return;
        juegoCali=i;
        zona=UltimaCali;
        DatosLocales.SetInt(ClaveJuego,i);
        DatosLocales.Save();
    }
    void MoverRuta(int destino){
        if(destino<0){SalirPasaporte();return;}
        if(destino>=Pasaporte.Ruta.Length)return;
        int id=Pasaporte.Ruta[destino];
        if(mode==Mode.Ciudad)AbrirPasaporte(destino:id);
        else CambiarEscala(id);
        if((id==0 || id==1) && !desdeVitrina){
            plazaCiudad=true;
            llegadaViaje=0;
            VistaViaje();
        }
    }
    // Solo el diorama inicia gestos. Soltar sobre una acción nunca la ejecuta.
    bool GestoRuta(Vector2 p,bool down,bool up,bool visita){
        if(Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
            CancelarRuta();
            return true;
        }
        int actual=visita?Pasaporte.Posicion(escalaViaje):-1;
        if(down){
            gestoRuta=!(cantidadDuelos>0 && BotonDuelos.Contains(p)) && p.y>=73 && p.y<(visita?(PlazaNorte?AlturaViaje-5:FichaDelViaje.yMin):MapaH-6);
            inicioRuta=p;
            arrastreRuta=false;
        }
        if(!gestoRuta)return false;
        var delta=p-inicioRuta;
        arrastreRuta|=delta.sqrMagnitude>100;
        bool vertical=Mathf.Abs(delta.y)>1.25f*Mathf.Abs(delta.x);
        if(arrastreRuta && SobreRuta && !CamaraEstable && (vertical || recorriendo)){
            float distancia=Mathf.Max(170,(visita?AlturaViaje:MapaH)*.65f);
            // En IMGUI Y crece hacia abajo. Tirar del mapa hacia abajo revela el norte.
            float avance=Mathf.Clamp(delta.y/distancia,-1,1);
            float destino=Mathf.Clamp(ParadaActual+avance,0,UltimaParada);
            if(destino!=ParadaActual || recorriendo)MostrarTramo(destino);
        }
        if(!up)return true;
        gestoRuta=false;
        if(arrastreRuta){
            bool confirmar=Mathf.Abs(delta.y)>=52 && vertical;
            if(recorriendo){
                int paso=confirmar?(delta.y>0?1:-1):0;
                AjustarTramo(Mathf.Clamp(ParadaActual+paso,0,UltimaParada));
            }else if(confirmar){
                if(delta.y>0)MoverRuta(actual+1);
                else if(visita)MoverRuta(actual-1);
            }
            return true;
        }
        if(TocarPremio(p))return true;
        if(actual+1<Pasaporte.Ruta.Length && PistaSiguiente.Contains(inicioRuta) && PistaSiguiente.Contains(p))
            IrPorCarretera(actual+1);
        else if(actual>0 && PistaPrevia.Contains(inicioRuta) && PistaPrevia.Contains(p))
            IrPorCarretera(actual-1);
        else if(CalleRuta && PuertaSalento.Contains(inicioRuta) && PuertaSalento.Contains(p))EntrarZaguan();
        else if(!visita){
            int id=ParadaEn(p);
            if(id>=0 && id==ParadaEn(inicioRuta)){
                if(id==3)Viajar(3);
                else zona=id;
            }
        }
        return true;
    }
    void PistaRuta(int siguiente){
        if(siguiente<Pasaporte.Ruta.Length)FlechaRuta(PistaSiguiente,Pasaporte.Ruta[siguiente],true);
        if(siguiente>1)FlechaRuta(PistaPrevia,Pasaporte.Ruta[siguiente-2],false);
    }
    void FlechaRuta(Rect r,int i,bool siguiente){
        Fill(new Rect(r.x,r.y+4,r.width,36),ink,16);
        var p=new Vector2(r.x+19,r.center.y);
        var sentido=siguiente?Vector2.up:Vector2.down;
        Segmento(p-sentido*8,p+sentido*7,3,gold);
        for(int lado=-1;lado<=1;lado+=2)Segmento(p+Vector2.right*(lado*7),p+sentido*7,3,gold);
        Text(new Rect(r.x+28,r.y,96,44),Pasaporte.Nombres[i],12,paper);
        RegaloMapa(new Vector2(r.xMax-5,r.y+5),FaltaEn(i),.74f);
    }
    void DejarVisita(){
        if(mode!=Mode.Viaje)return;
        desdeVitrina=false;
        SalirPasaporte();
        revelar=0;
    }
    bool TocarPieRuta(Vector2 p){
        if(PieCali(0).Contains(p))panelRuta=PanelRuta.Juegos;
        else if(PieCali(1).Contains(p))panelRuta=PanelRuta.Destinos;
        else if(PieCali(2).Contains(p)){
            DejarVisita();
            Viajar(3);
        }else return false;
        return true;
    }
    void PintarPieRuta(){
        for(int i=0;i<3;i++){
            var r=PieCali(i);
            if(i==1 && mode==Mode.Viaje)Fill(r,jade,14);
            var c=new Vector2(r.center.x,r.y+16);
            if(i==0){
                Fill(new Rect(c.x-14,c.y-8,28,17),paper,7);
                Fill(new Rect(c.x-10,c.y-1,9,3),ink);
                Fill(new Rect(c.x-7,c.y-4,3,9),ink);
                Dot(c+new Vector2(5,2),2,ink);
                Dot(c+new Vector2(9,-2),2,ink);
            }else IconoCiudad(i==1?"mapa":"casa",c,22,gold);
            Text(new Rect(r.x,r.y+25,r.width,23),i==0?"JUEGOS":i==1?"VIAJAR":"MI PATIO",14,paper);
        }
    }
    void TocarPanelRuta(Vector2 p,bool down,bool atras){
        if(paginaDatos>=0){TocarAviso(p,down,atras);return;}
        if(guiaJuego>=0){
            if(atras || down && Volver.Contains(p)){guiaJuego=-1;return;}
            if(down && Input.touchCount<=1 && FinPractica.Contains(p)){
                int id=guiaJuego;
                guiaJuego=-1;
                ElegirFilaRuta(id);
            }
            return;
        }
        if(atras || down && Volver.Contains(p)){
            panelRuta=panelRuta==PanelRuta.Copas?PanelRuta.Juegos:PanelRuta.Mapa;
            return;
        }
        if(!down || Input.touchCount>1)return;
        if(panelRuta==PanelRuta.Juegos && PrivacidadJuegos.Contains(p)){AbrirAviso();return;}
        if(panelRuta==PanelRuta.Destinos && CambioCielo.Contains(p)){CambiarCielo();return;}
        if(panelRuta==PanelRuta.Juegos && TodasCopas.Contains(p)){panelRuta=PanelRuta.Copas;return;}
        if(panelRuta==PanelRuta.Copas && TodasCopas.Contains(p)){panelRuta=PanelRuta.Juegos;return;}
        int total=panelRuta==PanelRuta.Juegos?mesasJuegos.Length+2:panelRuta==PanelRuta.Destinos?Pasaporte.Ruta.Length:3;
        for(int i=0;i<total;i++){
            if(!FilaMenu(i).Contains(p))continue;
            if(panelRuta==PanelRuta.Juegos && GuiaFila(i).Contains(p)){guiaJuego=i;return;}
            ElegirFilaRuta(i);
            return;
        }
    }
    void ElegirFilaRuta(int i){
        var origen=panelRuta;
        panelRuta=PanelRuta.Mapa;
        catalogoRural=false;
        if(origen==PanelRuta.Destinos){
            MoverRuta(i);
            return;
        }
        if(origen==PanelRuta.Juegos && i>=mesasJuegos.Length){
            MoverRuta(Pasaporte.Posicion(i==mesasJuegos.Length?Pasaporte.Caldas:Pasaporte.Cucunuba));
            catalogoRural=true;
            EntrarZaguan();
            return;
        }
        DejarVisita();
        if(origen==PanelRuta.Copas)ElegirCopa(i);
        else{
            ciudad.Ocultar();
            Patio();
            Visitar(mesasJuegos[i]);
            desdeJuegos=true;
            acercamiento=1;
            VistaPatio();
        }
    }
    void IconoJuego(int i,Vector2 c){
        Dot(c,22,i==0 || i==3?jade:i==2?tintasGira[1]:red);
        if(i==0)IconoCiudad("disco",c,34,paper);
        if(i==1){
            Dot(c,13,gold);Dot(c,8,red);
            Dot(c+new Vector2(-3,-10),2,paper);
        }
        if(i==2)DibujarFicha(new Domino.Ficha(2,5),c,16,false,paper);
        if(i==3){
            Dot(c,17,ink);Dot(c,11,paper);
            Text(Cuadro(c,22),"8",16,ink);
        }
        if(i==4)Dibujo(Efigie(liga.fichasParques,0,false),Cuadro(c,45));
    }
    void RotuloMenu(Rect r,string nombre,string detalle){
        Card(r,uva,14);
        float y=r.center.y;
        var alineacion=type.alignment;
        type.alignment=TextAnchor.MiddleLeft;
        Text(new Rect(81,y-25,248,27),nombre,19,paper);
        Text(new Rect(81,y+1,248,22),detalle,detalle.Length>28?11:12,gold);
        type.alignment=alineacion;
        var c=new Vector2(359,y);
        if(panelRuta==PanelRuta.Juegos){
            Fill(new Rect(321,y-17,2,34),ink);
            Dot(c,18,paper);
            Text(Cuadro(c,36),"?",22,ink);
            return;
        }
        for(int lado=-1;lado<=1;lado+=2)Segmento(c+new Vector2(-4,lado*7),c+Vector2.right*4,4,gold);
    }
    void PintarPanelRuta(){
        if(paginaDatos>=0){PintarAviso();return;}
        PrepararTapete();
        GUI.DrawTexture(new Rect(-margenUI.x,-margenUI.y,400+2*margenUI.x,H+margenUI.y),fieltro,ScaleMode.StretchToFill,true,0,new Color32(64,31,72,255),0,0);
        Banderas(-44);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        if(guiaJuego>=0){PintarGuiaJuego();return;}
        bool juegos=panelRuta==PanelRuta.Juegos,viajar=panelRuta==PanelRuta.Destinos;
        Text(new Rect(77,22,viajar?176:307,54),juegos?"TODOS LOS JUEGOS":viajar?"VIAJAR":"COPAS DE CALI",juegos?23:26,paper);
        if(viajar)Button(CambioCielo,"LUZ  •  "+Cielos[Mathf.Max(0,cielo)],gold,13);
        Title(juegos?"TOCA UN JUEGO  •  ? PARA VER LAS REGLAS":viajar?"ELIGE UNA PARADA DE LA GIRA":"ELIGE LA COPA Y LUEGO EL BARRIO",94,juegos?13:14,gold);
        if(viajar){
            for(int j=0;j<Pasaporte.Ruta.Length;j++){
                int i=Pasaporte.Ruta[j];
                var r=FilaMenu(j);
                RotuloMenu(r,Pasaporte.Nombres[i],i==Pasaporte.Salento?"TEJO  •  EL ZAGUÁN DE INÉS":
                    i==Pasaporte.Altagracia?"SAPO  •  LA TERRAZA DE MAURO":i==Pasaporte.Caldas?"CANICAS  •  EL PASAJE DE VERA":i==Pasaporte.Cucunuba?"CUCUNUBÁ  •  FINCA DEL TELAR":"TEJO  •  SAPO  •  DOMINÓ");
                Dibujo(medallas[Pasaporte.Anfitrion(i,jugador)],Cuadro(new Vector2(50,r.center.y),50));
            }
            for(int j=0;j<Pasaporte.Ruta.Length;j++)InsigniaDestino(FilaMenu(j),Pasaporte.Ruta[j]);
            float y=FilaMenu(Pasaporte.Ruta.Length-1).yMax+29;
            RegaloMapa(new Vector2(43,y),true,.91f);
            Text(new Rect(59,y-17,123,34),"POR GANAR",13,gold);
            RegaloMapa(new Vector2(226,y),false,.91f);
            Text(new Rect(244,y-17,137,34),"COMPLETADO",13,paper);
            return;
        }
        for(int i=0;i<(juegos?mesasJuegos.Length:3);i++){
            var r=FilaMenu(i);
            RotuloMenu(r,Negocio.Juegos[i],juegos?modosJuegos[i]:i==2?"POR PAREJAS":"INDIVIDUAL  •  5 DUELOS");
            IconoJuego(i,new Vector2(50,r.center.y));
        }
        if(!juegos){
            float y=(FilaMenu(2).yMax+TodasCopas.yMin)*.5f;
            Text(Centrar(y-14,370,25),"SILOÉ   /   ALAMEDA   /   SAN ANTONIO",15,gold);
            Text(Centrar(y+14,372,25),"GANA UNA COPA PARA ABRIR EL SIGUIENTE BARRIO",12,paper);
            Button(TodasCopas,"VOLVER A LOS JUEGOS",jade,17);
        }else{
            var caldas=FilaMenu(mesasJuegos.Length);
            RotuloMenu(caldas,"CANICAS","CALDAS  •  RETA A VERA");
            Dibujo(medallas[Grada.Vera],Cuadro(new Vector2(50,caldas.center.y),47));
            var finca=FilaMenu(mesasJuegos.Length+1);
            RotuloMenu(finca,"CUCUNUBÁ","FINCA DEL TELAR  •  7 PUERTAS");
            Dibujo(medallas[Pasaporte.Anfitrion(Pasaporte.Cucunuba,jugador)],Cuadro(new Vector2(50,finca.center.y),47));
            Button(TodasCopas,"COPAS DE CALI",jade,14);
            Button(PrivacidadJuegos,"PRIVACIDAD",uva,14);
            IconoCiudad("copa",new Vector2(36,TodasCopas.center.y),23,gold);
        }
    }
}
