using UnityEngine;

// Cada ejemplo representa una posición legal de la mesa. En el tercero
// la misma ficha admite dos jugadas distintas. Se puede repetir y comparar.
public sealed partial class Tejo {
    int ejercicioFicha;
    bool pegueIzquierdo;
    bool DosPuntas=>ejercicioFicha==2;
    bool EsDoble=>ejercicioFicha==1;
    int IdPieza=>EsDoble?0:1;
    Domino.Ficha BaseEjemplo=>new Domino.Ficha(3,5);
    Domino.Ficha OtraPunta=>new Domino.Ficha(5,0);
    Domino.Ficha PiezaEjemplo=>EsDoble?new Domino.Ficha(3,3):DosPuntas?new Domino.Ficha(0,3):new Domino.Ficha(5,1);
    int PuntaOriginal(bool izq)=>izq?BaseEjemplo.a:DosPuntas?OtraPunta.b:BaseEjemplo.b;
    Domino.Ficha Pegada=>PiezaEjemplo.Orientar(pegueIzquierdo,PuntaOriginal(pegueIzquierdo));
    int PuntaVisible(bool izq)=>acierto && izq==pegueIzquierdo?(izq?Pegada.a:Pegada.b):PuntaOriginal(izq);
    Rect RepetirFicha=>new Rect(Ejemplo(IdPieza).x,Ejemplo(IdPieza).center.y-27,Ejemplo(IdPieza).width,54);
    void ElegirFicha(int i){
        ejercicioFicha=i;
        acierto=elegidaClase=false;
        consejo="TOCA LA FICHA QUE ENCAJA";
    }
    void TocarEjemplo(Vector2 p){
        if(ajustes){
            for(int i=0;i<3;i++)if(OpcionBlanco(i-1).Contains(p)){ElegirFicha(i);return;}
            if(acierto && RepetirFicha.Contains(p)){ElegirFicha(ejercicioFicha);return;}
        }
        if(acierto)return;
        for(int i=0;i<2;i++){
            if(!Ejemplo(i).Contains(p))continue;
            elegidaClase=i==IdPieza;
            consejo=elegidaClase?"AHORA ELIGE UN EXTREMO":DosPuntas?"BUSCA EL 3 Y LA BLANCA":EsDoble?"BUSCA DOS TRES":"BUSCA CINCO PUNTOS";
            return;
        }
        bool izq=LadoClase(true).Contains(p);
        if(!elegidaClase || !izq && !LadoClase(false).Contains(p))return;
        if(!PiezaEjemplo.Tiene(PuntaOriginal(izq))){
            consejo=EsDoble?"EL 3 NO ENCAJA CON EL 5":"EL 5 NO ENCAJA CON EL 3";
            return;
        }
        pegueIzquierdo=izq;
        acierto=true;
        if(ejercicioFicha==0)ResolverClase(2);
        consejo=EsDoble?"EL DOBLE MANTIENE EL 3":DosPuntas?(izq?"¡AHORA QUEDAN DOS BLANCAS!":"¡AHORA QUEDAN DOS TRES!"):"¡BIEN! EL CINCO CON EL CINCO";
    }
    void DibujarEjemplo(){
        if(ajustes){
            for(int i=0;i<3;i++)Button(OpcionBlanco(i-1),i==0?"ENCAJAR":i==1?"DOBLE":"DOS LADOS",ejercicioFicha==i?gold:uva,13);
        }
        int izq=PuntaVisible(true),der=PuntaVisible(false);
        string consigna=EsDoble?"PON EL DOBLE TRES":DosPuntas?"PRUEBA LOS DOS EXTREMOS":"BUSCA UN CINCO";
        Title(acierto?"EXTREMOS   "+izq+"  Y  "+der:consigna,H*.221f,17,paper);
        float l=EsDoble?Mathf.Min(41,H*.060f):48,y=H*.306f;
        float anchoExtra=acierto?(EsDoble?l:2*l)+4:0;
        float x=200-(DosPuntas?l+2:0)+(pegueIzquierdo?1:-1)*anchoExtra*.5f;
        DibujarFicha(BaseEjemplo,new Vector2(x,y),l,false,paper);
        if(DosPuntas)DibujarFicha(OtraPunta,new Vector2(x+2*l+4,y),l,false,paper);
        if(acierto){
            float pos=pegueIzquierdo?x-l-4-(EsDoble?l*.5f:l):x+(2*l+4)*(DosPuntas?2:1);
            DibujarFicha(Pegada,new Vector2(pos,y),l,EsDoble,gold);
        }
        Color ColorPunta(int n)=>elegidaClase && !acierto && PiezaEjemplo.Tiene(n)?gold:ink;
        Button(LadoClase(true),"IZQUIERDA  "+izq,ColorPunta(izq),16);
        Button(LadoClase(false),"DERECHA  "+der,ColorPunta(der),16);
        for(int i=0;i<2;i++){
            if(acierto && i==IdPieza){
                if(ajustes)Button(RepetirFicha,"REPETIR",jade,14);
                continue;
            }
            var r=Ejemplo(i);
            bool activa=elegidaClase && i==IdPieza;
            Card(r,activa?jade:uva,18);
            DibujarFicha(i==IdPieza?PiezaEjemplo:new Domino.Ficha(2,4),r.center,49,true,activa?gold:paper);
        }
    }
}
