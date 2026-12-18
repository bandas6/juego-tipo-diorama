using UnityEngine;

// Referencia breve dentro de la pausa. Los diagramas son ejemplos fijos.
// No consultar las fichas del rival ni adelantar la simulación para ilustrarlos.
public sealed partial class Tejo {
    bool leyendoReglas;
    bool PausaDeJuego=>mode!=Mode.Ciudad && mode!=Mode.Patio;
    Rect BotonReglas=>new Rect(205,PanelY+400,169,48);
    int JuegoPausa=>mode==Mode.Sapo?1:mode==Mode.Domino?2:mode==Mode.Billar?3:mode==Mode.Parques?4:0;
    void PausarTejo(){
        if(mode==Mode.Aim)mode=Mode.Ready;
        paused=true;
        sonido.Pausar(true);
    }
    void AccionPausa(Vector2 p,bool down,bool atras){
        if(ajustes){AccionPreferencias(p,down);return;}
        if(leyendoReglas){
            if(atras || down && Volver.Contains(p))leyendoReglas=false;
            else if(down && FinPractica.Contains(p))ContinuarPartida();
            return;
        }
        if(down && !PausaDeJuego && BackButton.Contains(p)){ajustes=true;return;}
        if(down && PausaDeJuego && BotonReglas.Contains(p)){leyendoReglas=true;return;}
        if((down && PlayButton.Contains(p)) || atras)ContinuarPartida();
        else if(PausaDeJuego && down && BackButton.Contains(p))SalirDelDuelo();
        else if(down)AjustarSonido(p);
    }
    void ContinuarPartida(){
        leyendoReglas=paused=false;
        sonido.Pausar(false);
    }
    void PasoRegla(int n,string titulo,string a,string b){
        float alto=(H*.64f-100)/3;
        float y=H*.36f+(n-.5f)*alto;
        var r=Centrar(y,358,Mathf.Min(126,alto-13));
        Card(r,ink,17);
        float dy=Mathf.Min(31,alto*.24f);
        Text(Centrar(y-dy,346,26),titulo,17,gold);
        Text(Centrar(y+2,346,25),a,14,paper);
        Text(Centrar(y+dy,346,25),b,14,paper);
    }
    void ReglasEnPausa(){
        Dibujo(Arte("fondo"),new Rect(0,0,400,H));
        Banderas(-37);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        int j=JuegoPausa;
        Text(new Rect(80,22,306,48),"CÓMO JUGAR • "+Negocio.Juegos[j],20,gold,true);
        float y=H*.235f;
        if(j==0){
            var c=new Vector2(96,y);
            Fill(Cuadro(c,106),new Color32(172,87,44,255),8);
            PlanoBocin(c,248);
            Text(new Rect(162,y-40,211,26),"MECHA • 3",16,paper);
            Text(new Rect(162,y-13,211,26),"EMBOCINADA • 6",16,paper);
            Text(new Rect(162,y+14,211,26),"MECHA + BOCÍN • 9",16,gold);
            PasoRegla(1,"JALA HACIA ABAJO","Baja más para tirar más lejos.","Jala a la izquierda y va a la derecha.");
            PasoRegla(2,punteria.Guiado?"TIRO GUIADO":"SUELTA EN EL CENTRO",punteria.Guiado?"La aguja se mantiene en el centro.":"Espera a que la aguja se alinee.","Para cancelar, vuelve al inicio.");
            if(retoIndividual)PasoRegla(3,"CINCO TIROS","Apunta al aro y enciende una mecha","en el mismo tiro para hacer moñona.");
            else PasoRegla(3,"LA MANO VALE UN PUNTO","Si nadie anota, gana el más cercano","en la caja tras los dos lanzamientos.");
        }else if(j==1){
            for(int i=0;i<6;i++){
                var p=new Vector2(65+54*i,y-12);
                Dot(p,24,ink);Dot(p,21,gold);Dot(p,13,ink);
                Text(Cuadro(p,25),(i+1).ToString(),14,paper);
            }
            Title("6 ARGOLLAS POR TURNO",y+32,16,gold);
            PasoRegla(1,"DESDE LA RAYA","Jala hacia abajo para dar fuerza.","Suelta con la aguja en el centro.");
            PasoRegla(2,"APUNTA A LA BOCA",tipoMesa==MesaSapo.Doble?"La boca alta da 80 puntos.":tipoMesa==MesaSapo.Alameda?"Las bocas laterales dan 80 puntos.":"La boca del centro da 50 puntos.","Los dos huecos de la pared dan 40.");
            PasoRegla(3,"APROVECHA LOS REBOTES","Puedes empujar otra argolla al hueco.","En Puntajes ves cuánto vale cada una.");
        }else if(j==2 && domino.Cincos){
            DibujarFicha(new Domino.Ficha(3,5),new Vector2(151,y-8),47,false,paper);
            DibujarFicha(new Domino.Ficha(5,2),new Vector2(249,y-8),47,false,gold);
            Title("PUNTAS  3 + 2 = 5  •  GANAS 5",y+38,16,gold);
            PasoRegla(1,"DOS EXTREMOS","Pega números iguales. Un doble en","una punta suma sus dos mitades.");
            PasoRegla(2,"SUMA 5, 10, 15 O 20","Si no puedes, roba. Sin pozo, pasa.","Salir o dos pases terminan la mano.");
            PasoRegla(3,"GANA EL MAYOR TOTAL","Resta tu mano al múltiplo de 5","más cercano. Con 8, restas 10.");
        }else if(j==2){
            DibujarFicha(new Domino.Ficha(3,5),new Vector2(151,y-8),47,false,paper);
            DibujarFicha(new Domino.Ficha(5,1),new Vector2(249,y-8),47,false,gold);
            Title("5 CON 5",y+38,16,gold);
            PasoRegla(1,"UNE NÚMEROS IGUALES","Arrastra a la punta o toca ambas.","Los dobles se ponen cruzados.");
            if(PorParejas)PasoRegla(2,EnCopaMesa?"GANA DOS MANOS":"JUEGAS EN PAREJA","Si no tienes jugada, pasa.","Cuatro pases seguidos cierran la mano.");
            else if(domino.Modo==Domino.Regla.Cerrado)PasoRegla(2,"CERRADO • SIN POZO","Si no puedes jugar, pasa.","Dos pases seguidos cierran la mano.");
            else PasoRegla(2,"SI NO ENCAJA NINGUNA","Roba hasta que puedas jugar.","Si se acaba el pozo, pasa.");
            PasoRegla(3,"QUÉDATE SIN FICHAS","Si la mesa se cierra, gana quien",PorParejas?"sume menos puntos en pareja.":"tenga menos puntos en la mano.");
        }else if(j==3 && pool!=null){
            for(int i=1;i<=9;i++)FichaPool(new Vector2(24+(i-1)*44,y-16),i,16);
            Title(NombreBillar+" • REGLAS DE CASA",y+25,16,gold);
            PasoRegla(1,"BAJA EL TACO Y SUELTA","Al sacar, mete una o lleva cuatro a banda.","Después del contacto, mete o toca banda.");
            if(pool.nueve)PasoRegla(2,"PRIMERO LA MENOR","Si metes una, repites. Ganas con la 9.","Con falta, la 9 vuelve al paño.");
            else PasoRegla(2,"LISAS O RAYADAS","Tras el saque, la primera que metas define","tu grupo. Mete las tuyas y luego la 8.");
            PasoRegla(3,"FALTA • BLANCA EN MANO","Si fallas el primer toque o cae la blanca,",pool.nueve?"tu rival puede reubicarla.":"cede el turno. La 8 con falta pierde.");
        }else if(j==3 && carambola.Libre){
            Card(Centrar(y,304,104),jade,9);
            Segmento(new Vector2(95,y+15),new Vector2(192,y-10),2,paper);
            Segmento(new Vector2(192,y-10),new Vector2(296,y+20),2,paper);
            Dot(new Vector2(95,y+15),13,paper);
            Dot(new Vector2(192,y-36),13,red);
            Dot(new Vector2(296,y+20),13,gold);
            PasoRegla(1,"CARAMBOLA LIBRE","J1 usa la blanca y J2 la amarilla.","Tienen cinco tiros cada uno.");
            PasoRegla(2,"BAJA EL TACO Y SUELTA","Desliza para apuntar. Afina con la rueda.","Para cancelar, sube el taco al inicio.");
            PasoRegla(3,"UN PUNTO","Toca las otras dos bolas en un tiro.","Puedes hacerlo sin tocar banda.");
        }else if(j==3){
            Card(Centrar(y,304,104),jade,9);
            var inicio=new Vector2(63,y+6);
            var contacto=new Vector2(91,y+6);
            var a=new Vector2(130,y-38);var b=new Vector2(199,y+38);
            var c=new Vector2(268,y-38);var fin=new Vector2(335,y+36);
            var segundo=Vector2.MoveTowards(fin,c,20);
            Segmento(inicio,contacto,2,paper);Segmento(contacto,a,2,paper,true);
            Segmento(a,b,2,paper,true);Segmento(b,c,2,paper,true);Segmento(c,segundo,2,paper,true);
            void Banda(Vector2 p,string n){
                Dot(p,12,ink);Text(Cuadro(p,25),n,14,gold);
            }
            Banda(a,"1");Banda(b,"2");Banda(c,"3");
            // Los dos aros señalan la posición de la blanca al tocar cada bola.
            Dot(contacto,10,paper);Dot(contacto,7.5f,jade);
            Dot(segundo,10,paper);Dot(segundo,7.5f,jade);
            // La amarilla queda tangente a la salida de la blanca tras el primer toque.
            var d=(a-contacto).normalized;
            Dot(inicio,10,paper);Dot(fin,10,red);Dot(contacto+new Vector2(-d.y,d.x)*19,9,gold);
            PasoRegla(1,"TRES BANDAS","Toca las otras dos bolas con la tuya.",retoIndividual?"Cinco tiros con la blanca.":"J1 usa la blanca y J2 la amarilla.");
            PasoRegla(2,"DESLIZA PARA APUNTAR","Baja el taco lateral y suelta para tirar.","Para cancelar, súbelo al inicio.");
            PasoRegla(3,"CARAMBOLA • UN PUNTO","Rebota tres veces o más en las bandas","antes de tocar la segunda bola.");
        }else{
            for(int i=0;i<7;i++){
                var p=new Vector2(62+i*46,y-8);
                Fill(Cuadro(p,43),i==6?jade:paper,6);
                if(i==0){Dot(p,17,ink);Dot(p,14,gold);}
                else if(i<6)Dot(p,4,ink);
                else for(int k=0;k<5;k++){
                    Vector2 Pico(int paso){
                        float t=paso*Mathf.PI*.4f;
                        return p+new Vector2(Mathf.Sin(t),-Mathf.Cos(t))*17;
                    }
                    Segmento(Pico(k),Pico(k+2),3,gold);
                }
            }
            Title("LAS ESTRELLAS SON SEGUROS",y+36,14,gold);
            PasoRegla(1,PartidaLarga?"CUATRO FICHAS A LA META":"DOS FICHAS A LA META",PartidaLarga?"Tres intentos si todas están en casa.":"Con pares sales de casa y repites.",PartidaLarga?"Con pares salen todas y repites.":"Llega al centro con el número exacto.");
            PasoRegla(2,"USA LOS DOS DADOS","Toca un dado y después una ficha.",PartidaLarga?"Llega al centro con el número exacto.":"Puedes mover la misma dos veces.");
            PasoRegla(3,"CAPTURA Y PROTÉGETE","Al caerle al rival lo mandas a casa.","En un seguro nadie puede capturarte.");
        }
        Button(FinPractica,"CONTINUAR PARTIDA",gold,18);
    }
}
