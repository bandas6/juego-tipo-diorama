using UnityEngine;

public sealed partial class Tejo {
    int peonEnMano=-1;
    Vector2 inicioPeon,dedoPeon;
    bool llevandoPeon;
    void CancelarGestoParques(){peonEnMano=-1;llevandoPeon=false;}
    bool PuedePeon(int i)=>parques.Legal(dadoActivo,i) && (!leccionParques || dadoTocado && i==1);
    int PeonCercano(Vector2 p){
        int cerca=-1;
        float mejor=22*22;
        for(int i=0;i<parques.Piezas;i++){
            float d=(p-CentroPeon(turn,i,out _)).sqrMagnitude;
            if(d<mejor){cerca=i;mejor=d;}
        }
        // Si la punta de un paso está dentro del radio táctil de un peón,
        // elegir el centro más cercano. Los empates favorecen al peón.
        for(int i=0;i<parques.Piezas;i++)if(PuedePeon(i) && (p-MetaPeon(i)).sqrMagnitude<mejor)return -1;
        return cerca;
    }
    bool SobreDestino=>peonEnMano>=0 && Vector2.Distance(dedoPeon,MetaPeon(peonEnMano))<=Mathf.Max(22,Celda*.96f);
    void GestoParques(Vector2 p,bool down,bool held,bool up){
        if(down || Input.GetKeyDown(KeyCode.Escape))CancelarGestoParques();
        if(peonEnMano>=0){
            dedoPeon=p;
            llevandoPeon|=(p-inicioPeon).sqrMagnitude>64;
            if(up || !held){
                int i=peonEnMano;
                bool mover=up && (!llevandoPeon || SobreDestino) && PuedePeon(i);
                CancelarGestoParques();
                if(mover)MoverPeon(dadoActivo,i);
                else avisoParques="SUELTA EN EL DESTINO MARCADO";
            }
            return;
        }
        if(down && Humano && !cierreParques && !leyendoDados && animado<0 &&
            parques.Estado==Parques.Fase.Mover && !PausaMesa.Contains(p) && !(leccionParques && SalirEnsayo.Contains(p))){
            // El valor ya es definitivo aunque los dados estén terminando de asentarse.
            if(pausaParques>0)AnimarParques(1);
            int i=PeonCercano(p);
            if(i>=0 && PuedePeon(i)){
                inicioPeon=dedoPeon=p;peonEnMano=i;
                return;
            }
        }
        AccionParques(p,down);
    }
}
