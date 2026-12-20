using UnityEngine;

// La misma geometría sirve para dibujar, tocar y soltar. Una unidad es media ficha.
public sealed partial class Tejo {
    struct SitioFicha {
        public Vector2 centro;
        public bool vertical, vuelta;
    }
    readonly SitioFicha[] sitiosCadena=new SitioFicha[28];
    Domino mesaTrazada;
    int totalTrazado;
    float medida;
    Rect limitesTrazo;
    Rect PanoDomino {
        get {
            if(DominoAncho)return new Rect(18,76,AnchoVista-179,215);
            bool fin=domino.Estado!=Domino.Fin.EnJuego;
            return new Rect(17,117,366,(fin?VerCuenta.yMin-6:H-267)-117);
        }
    }
    // Solo una ficha sencilla puede hacer de puente entre filas. El doble
    // ocupa una unidad de ancho y queda siempre atravesado en su fila.
    float MedirCadena(int columnas,Rect zona,bool colocar){
        int sentido=1;
        float x=0,y=0,minX=0,maxX=0,minY=0,maxY=0,altoPrevio=1;
        bool puente=false;
        for(int i=0;i<domino.Mesa.Count;i++){
            var f=domino.Mesa[i];
            bool doble=f.a==f.b;
            // Ningún puente puede prolongar un doble por su eje largo.
            bool vecinoDoble=i+1<domino.Mesa.Count && domino.Mesa[i+1].a==domino.Mesa[i+1].b;
            bool curva=!puente && !doble && altoPrevio==1 && !vecinoDoble &&
                (sentido>0?x+2>columnas:x-2<0);
            float ancho=doble || curva?1:2,alto=3-ancho;
            if(curva){
                x-=sentido;
                y+=(altoPrevio+alto)*.5f;
            }else if(puente){
                sentido=-sentido;
                y+=(altoPrevio+alto)*.5f;
            }
            float cx=x+sentido*ancho*.5f;
            sitiosCadena[i]=new SitioFicha{centro=new Vector2(cx,y),vertical=alto==2,vuelta=!curva && sentido<0};
            minX=Mathf.Min(minX,cx-ancho*.5f);
            maxX=Mathf.Max(maxX,cx+ancho*.5f);
            minY=Mathf.Min(minY,y-alto*.5f);
            maxY=Mathf.Max(maxY,y+alto*.5f);
            x+=sentido*ancho;
            puente=curva;
            altoPrevio=alto;
        }
        float paso=Mathf.Min(45,Mathf.Min(zona.width/(maxX-minX),zona.height/(maxY-minY)));
        if(colocar){
            Vector2 origen=zona.center-new Vector2(minX+maxX,minY+maxY)*(.5f*paso);
            for(int i=0;i<domino.Mesa.Count;i++)sitiosCadena[i].centro=origen+sitiosCadena[i].centro*paso;
        }
        return paso;
    }
    Vector2 PosicionMesa(int i,out float lado,out bool vertical,out bool vuelta){
        var zona=PanoDomino;
        if(domino.Estado==Domino.Fin.EnJuego){zona.y+=36;zona.height-=72;}
        if(mesaTrazada!=domino || totalTrazado!=domino.Mesa.Count || limitesTrazo!=zona){
            mesaTrazada=domino;totalTrazado=domino.Mesa.Count;limitesTrazo=zona;
            int columnas=8;
            float mejor=0;
            for(int k=8;k<=32;k++){
                float paso=MedirCadena(k,zona,false);
                if(paso>=mejor){mejor=paso;columnas=k;}
            }
            medida=MedirCadena(columnas,zona,true)*.955f;
        }
        vertical=sitiosCadena[i].vertical;vuelta=sitiosCadena[i].vuelta;lado=medida;
        return sitiosCadena[i].centro;
    }
    Rect PuntaMesa(bool izq){
        int n=domino.Mesa.Count;
        var pos=PosicionMesa(izq?0:n-1,out float l,out bool vertical,out _);
        var zona=PanoDomino;
        // Dejar espacio también para cualquier doble vecino en la misma fila.
        float y=pos.y+(izq?-1:1)*(l*(vertical?1.05f:.53f)+19);
        for(int i=izq?1:n-2;i>=0 && i<n;i+=izq?1:-1){
            var s=sitiosCadena[i];
            if(s.centro.y!=pos.y)break;
            if(s.vertical){y=pos.y+(izq?-1:1)*(l*1.05f+19);break;}
        }
        float x=n==1?zona.center.x+(izq?-55:55):Mathf.Clamp(pos.x,zona.xMin+36,zona.xMax-36);
        return new Rect(x-36,y-22,72,44);
    }
}
