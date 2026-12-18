using UnityEngine;

public sealed partial class Tejo {
    // Estas guías también se abren sin una partida creada. No leen el estado del rival.
    void PintarGuiaJuego(){
        int id=guiaJuego;
        string nombre=id==5?"CANICAS":id==6?"CUCUNUBÁ":Negocio.Juegos[id];
        Text(new Rect(79,20,242,53),nombre,25,gold);
        Mascota(new Vector2(354,46),46);
        float y=H*.223f;
        if(id<5)InsigniaJuego(id,new Vector2(200,y));
        else if(id==5){
            Dot(new Vector2(200,y),37,paper);
            Dot(new Vector2(200,y),34,jade);
            Dibujo(Vidrio(1),Cuadro(new Vector2(200,y),31));
            Dibujo(Vidrio(0),Cuadro(new Vector2(164,y+20),25));
        }else{
            for(int k=0;k<7;k++){
                float x=62+k*46;
                Fill(new Rect(x-21,y-32,42,57),k==3?red:jade,7);
                Text(new Rect(x-21,y-32,42,25),Cucunuba.Valor(k).ToString(),15,paper);
                Dot(new Vector2(x,y+12),k==3?11:15,ink);
            }
            Dibujo(Vidrio(2),Cuadro(new Vector2(200,y+14),19));
        }
        switch(id){
            case 0:
                PasoRegla(1,"APUNTA AL BOCÍN","El aro está en el centro de la caja.","Las mechas son los triángulos.");
                PasoRegla(2,"HALA Y SUELTA","Hala hacia abajo para dar fuerza.","Suelta con la aguja en el centro.");
                PasoRegla(3,"GANA LA RONDA","Mecha 3, bocín 6, juntos 9.","Si nadie anota, el más cerca gana 1.");
                break;
            case 1:
                PasoRegla(1,"SEIS ARGOLLAS","Suma puntos en bocas y huecos.","También hay huecos en la pared.");
                PasoRegla(2,"DESDE LA LÍNEA","Hala hacia abajo para dar fuerza.","Suelta con la aguja en el centro.");
                PasoRegla(3,"APROVECHA LOS REBOTES","Empuja otras argollas al hueco.","Gana quien sume más puntos.");
                break;
            case 2:
                PasoRegla(1,"UNE NÚMEROS IGUALES","Toca o arrastra una ficha clara.","Un doble se coloca atravesado.");
                PasoRegla(2,"SI NO PUEDES JUGAR","En clásico roba hasta poder jugar.","En cerrado pasas sin robar.");
                PasoRegla(3,"ELIGE CÓMO GANAR","En clásico busca quedarte sin fichas.","En puntas de 5 suma múltiplos de 5.");
                break;
            case 3:
                PasoRegla(1,"ELIGE LA MESA","Bola 8 y bola 9 tienen troneras.","En carambola toca las otras dos.");
                PasoRegla(2,"APUNTA Y DISPARA","Desliza en la mesa para apuntar.","Baja el taco lateral y suelta.");
                PasoRegla(3,"CONTROLA LA FUERZA","Cuanto más bajes, más fuerte tiras.","Sube el taco al inicio para cancelar.");
                break;
            case 4:
                PasoRegla(1,"SACA TUS FICHAS","Lanza los dados y busca pares.","Con pares repites el turno.");
                PasoRegla(2,"AVANZA CON LOS DADOS","Toca un dado y luego una ficha.","En las estrellas estás a salvo.");
                PasoRegla(3,"LLEGA AL CENTRO","Entra con el número exacto.","Gana al llevar todas a la meta.");
                break;
            case 5:
                PasoRegla(1,"SACA LAS CANICAS","Golpea las de color para sacarlas","del círculo. Cada una vale un punto.");
                PasoRegla(2,"ELIGE DÓNDE EMPEZAR","Toca un punto en la línea amarilla.","Hala hacia abajo y suelta.");
                PasoRegla(3,"GÁNALE A VERA","Saca cuatro o lidera después","de seis tiros por participante.");
                break;
            case 6:
                PasoRegla(1,"APUNTA A UNA PUERTA","El número indica cuánto suma.","La del centro vale 10 y es más angosta.");
                PasoRegla(2,"HALA DESDE LA LÍNEA","Hala hacia abajo para dar fuerza.","Hala a la izquierda y va a la derecha.");
                PasoRegla(3,"CINCO TIROS CADA UNO","La marca cambia en cada ronda.","Gana quien sume más puntos.");
                break;
        }
        Button(FinPractica,"ABRIR "+nombre,gold,19);
    }

    bool pausaRural;
    bool HayTirosRurales=>puertas!=null?!puertas.Fin && (puertas.rodando || puertas.tiros>0)
        :canicas!=null && !canicas.practica && !canicas.fin && (canicas.rodando || canicas.tiros>0);
    Rect SeguirRural=>Centrar(H*.5f+52,305,58);
    Rect SalirRural=>Centrar(H*.5f+126,305,49);
    bool GestionarPausaRural(Vector2 p,bool down,bool atras){
        if(!pausaRural){
            if(!HayTirosRurales || !(atras || down && RegresarCali.Contains(p)))return false;
            halandoPuerta=apuntandoCanica=false;
            pausaRural=true;
        }else if(atras || down && SeguirRural.Contains(p))pausaRural=false;
        else if(down && SalirRural.Contains(p)){
            pausaRural=false;
            if(puertas!=null)TirarPuertas(default,false,false,true);
            else AccionCanicas(default,false,false,true);
        }
        return true;
    }
    void PintarPausaRural(){
        bool finca=puertas!=null;
        int[] puntos=finca?puertas.puntos:canicas.puntos;
        float y=H*.5f;
        Fill(new Rect(0,0,400,H),new Color(.08f,.02f,.1f,.84f));
        Card(Centrar(y,366,358),ink,22);
        Text(Centrar(y-136,350,36),finca?"CUCUNUBÁ EN PAUSA":"CANICAS EN PAUSA",21,gold);
        Dibujo(medallas[jugador],Cuadro(new Vector2(76,y-80),61));
        Dibujo(medallas[Rival],Cuadro(new Vector2(324,y-80),61));
        Text(Centrar(y-80,194,44),puntos[0]+"   -   "+puntos[1],28,paper);
        Text(Centrar(y-22,350,34),"SI SALES, SE BORRAN ESTOS TIROS",14,paper);
        Button(SeguirRural,"SEGUIR JUGANDO",gold,18);
        Button(SalirRural,"ABANDONAR SIN GUARDAR",uva,14);
    }
}
