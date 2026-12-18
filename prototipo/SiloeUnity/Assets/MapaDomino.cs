using UnityEngine;

// Las copas de dominó tienen su propia ruta por jugador. El mapa y la mesa
// consultan el mismo reparto, incluso si una mano se reanuda desde el patio.
public sealed partial class Tejo {
    int juegoCali;
    bool mapaDomino=>juegoCali==2;
    bool mapaSapo{get=>juegoCali==1;set=>juegoCali=value?1:0;}
    bool mesaDesdeCali;
    int UltimaCali=>mapaDomino?LigaMesa.ultimaZona:mapaSapo?ligaSapo.ultimaZona:liga.ultimaZona;
    LigaDomino.Ruta RutaEnMapa=>LigaMesa.Actual(jugador,zona);
    readonly int[] parejaCali=new int[4];
    int DuelosCali=>mapaDomino?RutaEnMapa.victorias:mapaSapo?RutaSapo.victorias:Ruta.victorias;
    bool SeguirMesa=>RutaEnMapa.semilla!=0 || RutaEnMapa.nuestro+RutaEnMapa.rivales>0;
    void JugarMesaDeCali(){
        if(!Disponible){AbrirCiudad();return;}
        Patio();
        lugar=EstacionesPatio.Lugar.Domino;
        acercamiento=1;
        modalidadMesa=2;
        zonaMesa=zona;
        mesaDesdeCali=true;
        VistaPatio();
        JugarDomino();
    }
    void VolverDeMesa(){
        if(!mesaDesdeCali){Patio();return;}
        zona=zonaMesa;
        mesaDesdeCali=false;
        ReiniciarPaseo();
        AbrirCiudad();
    }
    void MostrarParejaMapa(float y,float tam){
        int actual=RutaEnMapa.victorias;
        LigaDomino.Sentar(parejaCali,jugador,Rival,zona,actual);
        float lado=tam*.72f;
        for(int i=0;i<2;i++){
            var centro=new Vector2(37+i*35,y-10+i*19);
            Dot(centro,lado*.49f,ink);
            Dibujo(medallas[parejaCali[1+2*i]],Cuadro(centro,lado));
        }
        Text(new Rect(103,y-41,189,24),"COPA "+barrios[zona]+"  •  "+(actual+1)+"/5",12,gold);
        string pareja=Nombres[parejaCali[1]]+" Y "+Nombres[parejaCali[3]];
        Text(new Rect(100,y-19,192,34),pareja,pareja.Length>23?10:pareja.Length>17?11:14,paper);
        string cuenta=RutaEnMapa.Continuar?RutaEnMapa.Avance:SeguirMesa?RutaEnMapa.nuestro+" A "+RutaEnMapa.rivales:"GANA 2 MANOS";
        Text(new Rect(96,y+16,292,23),"CON "+Nombres[parejaCali[2]]+"  •  "+cuenta,RutaEnMapa.Continuar?11:12,gold);
    }
    void RutaDeDomino(){
        Dibujo(Arte("fondo"),new Rect(0,0,400,H));
        Banderas(-27);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Title("DOMINÓ",H*.082f,27,gold);
        Title("COPA DE "+barrios[zona],H*.142f,19,paper);
        int actual=RutaEnMapa.victorias;
        float paso=H*.092f;
        for(int i=0;i<5;i++){
            bool hoy=i==actual,ganado=i<actual;
            LigaDomino.Sentar(parejaCali,jugador,Rival,zona,i);
            var r=Centrar(H*.224f+paso*i,346,paso-12);
            Card(r,hoy?gold:ganado?jade:ink,13);
            var color=hoy?ink:paper;
            float y=r.center.y;
            if(ganado){
                Dot(new Vector2(48,y),13,gold);
                Dibujo(Arte("listo"),Cuadro(new Vector2(48,y),18));
            }else Text(new Rect(28,y-18,40,36),(i+1).ToString(),18,color);
            for(int j=0;j<2;j++){
                int id=parejaCali[1+2*j];
                float x=88+150*j;
                float lado=Mathf.Min(43,paso-17);
                Dibujo(caras[id],Cuadro(new Vector2(x,y),lado),lado*.5f);
                Text(new Rect(x+23,y-22,106,44),id==10?"JAVIER\nEL PAISA":Nombres[id],Nombres[id].Length>=12?11:13,color);
            }
        }
        LigaDomino.Sentar(parejaCali,jugador,Rival,zona,actual);
        float centro=H*.704f;
        Card(Centrar(centro,351,H*.109f),ink,14);
        Dibujo(caras[parejaCali[2]],Cuadro(new Vector2(60,centro),50),25);
        Text(new Rect(90,centro-31,278,23),"TU SOCIO • "+Nombres[parejaCali[2]],14,gold);
        Text(new Rect(90,centro-9,278,20),RutaEnMapa.Continuar?RutaEnMapa.Avance:RutaEnMapa.nuestro+" A "+RutaEnMapa.rivales+"   •   GANA DOS MANOS",13,paper);
        Text(new Rect(90,centro+11,278,21),TalentoMesa.Nombre(TalentoMesa.Copa(zona,actual))+"   •   PAÑO "+telas[zona+1],12,gold);
        Button(PlayButton,RutaEnMapa.Continuar?"SEGUIR LA MANO":SeguirMesa?"SEGUIR EL DUELO":actual==4?"JUGAR LA FINAL":"JUGAR DUELO "+(actual+1),gold,19);
        Text(BackButton,"VOLVER A CALI",15,paper);
    }
}
