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
            Dot(c,36,ink);Dot(c,32,paper);Dot(c,26,ink);
            for(int i=0;i<4;i++){
                float t=i*Mathf.PI*.5f;
                var p=c+new Vector2(Mathf.Cos(t),Mathf.Sin(t))*35;
                var lado=new Vector2(-Mathf.Sin(t),Mathf.Cos(t))*9;
                var punta=c+(p-c)*.67f;
                for(int k=-9;k<=9;k++)Segmento(p+lado*(k/9f),punta,2,red);
            }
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
        }else if(j==2){
            DibujarFicha(new Domino.Ficha(3,5),new Vector2(151,y-8),47,false,paper);
            DibujarFicha(new Domino.Ficha(5,1),new Vector2(249,y-8),47,false,gold);
            Title("5 CON 5",y+38,16,gold);
            PasoRegla(1,"UNE NÚMEROS IGUALES","Elige una ficha y luego un extremo.","Si abres, toca el centro de la mesa.");
            if(PorParejas)PasoRegla(2,EnCopaMesa?"GANA DOS MANOS":"JUEGAS EN PAREJA","Si no tienes jugada, pasa.","Cuatro pases seguidos cierran la mano.");
            else PasoRegla(2,"SI NO ENCAJA NINGUNA","Roba hasta que puedas jugar.","Si se acaba el pozo, pasa.");
            PasoRegla(3,"QUÉDATE SIN FICHAS","Si la mesa se cierra, gana quien",PorParejas?"sume menos puntos en pareja.":"tenga menos puntos en la mano.");
        }else if(j==3){
            Card(Centrar(y,304,104),jade,9);
            var inicio=new Vector2(63,y+6);
            var contacto=new Vector2(82,y+6);
            var a=new Vector2(123,y-38);var b=new Vector2(195,y+38);
            var c=new Vector2(267,y-38);var fin=new Vector2(328,y+26);
            Segmento(inicio,contacto,2,paper);Segmento(contacto,a,2,paper);Segmento(a,b,2,paper);Segmento(b,c,2,paper);Segmento(c,fin,2,paper);
            void Banda(Vector2 p,string n){
                Dot(p,12,ink);Text(Cuadro(p,25),n,14,gold);
            }
            Banda(a,"1");Banda(b,"2");Banda(c,"3");
            // La amarilla queda tangente a la salida de la blanca tras el primer toque.
            var d=(a-contacto).normalized;
            Dot(inicio,10,paper);Dot(fin,10,red);Dot(contacto+new Vector2(-d.y,d.x)*19,9,gold);
            PasoRegla(1,"TRES BANDAS","Toca las otras dos bolas con la tuya.",retoIndividual?"Cinco tiros con la blanca.":"J1 usa la blanca y J2 la amarilla.");
            PasoRegla(2,"APUNTA SOBRE EL PAÑO","Ajusta el ángulo con los botones.","Mueve la barra de fuerza y golpea.");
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
            PasoRegla(1,"DOS FICHAS A LA META","Con pares sales de casa y repites.","Llega al centro con el número exacto.");
            PasoRegla(2,"USA LOS DOS DADOS","Toca un dado y después una ficha.","Puedes mover la misma dos veces.");
            PasoRegla(3,"CAPTURA Y PROTÉGETE","Al caerle al rival lo mandas a casa.","En un seguro nadie puede capturarte.");
        }
        Button(FinPractica,"CONTINUAR PARTIDA",gold,18);
    }
}
