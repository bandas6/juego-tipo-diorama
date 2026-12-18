using UnityEngine;

public sealed partial class Tejo {
    bool sujetandoFicha,arrastrandoFicha;
    Vector2 inicioFicha,dedoFicha;
    float reparto;
    int actorFicha;
    void CancelarArrastreFicha(){sujetandoFicha=arrastrandoFicha=false;}
    int DestinoArrastreDomino(Vector2 p){
        if(domino.Mesa.Count==0)return PanoDomino.Contains(p) || CentroMesa.Contains(p)?1:-1;
        int elegido=-1;
        float distancia=0;
        for(int k=0;k<2;k++){
            bool izq=k==0;
            if(Extremo(izq).Contains(p) || PuntaMesa(izq).Contains(p) || TocaFichaExtrema(p,izq))return k;
            var pos=PosicionMesa(izq?0:domino.Mesa.Count-1,out _,out _,out _);
            if(domino.Mesa.Count==1 && (p.x<pos.x)!=izq)continue;
            float d=Mathf.Min(Vector2.Distance(p,pos),Vector2.Distance(p,PuntaMesa(izq).center));
            if(d<=42 && (elegido<0 || d<distancia)){elegido=k;distancia=d;}
        }
        return elegido;
    }
    void GestoDomino(Vector2 p,bool down,bool held,bool up){
        if(down || Input.GetKeyDown(KeyCode.Escape))CancelarArrastreFicha();
        if(sujetandoFicha){
            dedoFicha=p;
            arrastrandoFicha|=(p-inicioFicha).sqrMagnitude>81;
            if(up || !held){
                int destino=up && arrastrandoFicha?DestinoArrastreDomino(p):-1;
                bool cancelar=arrastrandoFicha;
                CancelarArrastreFicha();
                if(destino>=0 && domino.Cabe(elegida,destino==0))JugarFicha(elegida,destino==0);
                else if(cancelar)elegida=-1;
            }
            return;
        }
        AccionDomino(p,down);
        if(!down || paused || entregar || elegida<0 || !LugarFicha(elegida).Contains(p))return;
        inicioFicha=dedoFicha=p;
        sujetandoFicha=true;
    }
    void FichasEnMano(bool yo){
        float t=Time.time-reparto;
        for(int i=pagina*porPagina;i<Mathf.Min((pagina+1)*porPagina,ManoVisible.Count);i++){
            bool legal=!yo || domino.Cabe(i,true) || domino.Cabe(i,false);
            var pos=LugarFicha(i).center;
            if(i==elegida && arrastrandoFicha){
                Fill(new Rect(pos.x-21,pos.y-41,42,82),ink,6);
                continue;
            }
            if(i==elegida)pos.y-=5;
            float entrada=CamaraEstable?1:Mathf.SmoothStep(0,1,(t-i*.049f)/.24f);
            if(entrada<=0)continue;
            if(entrada<1)pos=Vector2.Lerp(PanoDomino.center,pos,entrada);
            DibujarFicha(ManoVisible[i],pos,(DominoAncho?40:43)*Mathf.Lerp(.54f,1,entrada),true,i==elegida?gold:legal?paper:apagada);
            if(i==elegida)Fill(new Rect(pos.x-16,pos.y+45,32,4),gold,2);
        }
        if(arrastrandoFicha && elegida>=0){
            int destino=DestinoArrastreDomino(dedoFicha);
            bool legal=destino>=0 && domino.Cabe(elegida,destino==0);
            Vector2 pos=new Vector2(Mathf.Clamp(dedoFicha.x,24,AnchoVista-24),Mathf.Clamp(dedoFicha.y-58,47,H-46));
            DibujarFicha(ManoVisible[elegida],pos,43,true,legal?gold:paper);
            Dot(dedoFicha,7,ink);
            Dot(dedoFicha,5,legal?gold:paper);
        }
    }
}
