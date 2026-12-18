using UnityEngine;
using Lugar=EstacionesPatio.Lugar;

public sealed partial class Tejo {
    // La invitación describe el juego y el aspecto del patio. La mesa y los
    // ángulos de la visita son temporales e independientes de la casa propia.
    static readonly Lugar[] destinosVisita={Lugar.Tejo,Lugar.Sapo,Lugar.Domino,Lugar.Billar,Lugar.Parques};
    Lugar LugarVisita=>destinosVisita[visita.juego];
    float giroVisita,giroJuegoVisita,zoomVisita;
    bool cercaVisita;
    Rect AcercarVisita=>new Rect(17,H*.828f-29,128,58);
    void MarcoVisita(){
        if(zoomVisita<=0)return;
        var fondo=ink;
        fondo.a=Mathf.SmoothStep(0,1,zoomVisita);
        Fill(new Rect(0,0,400,H*.201f),fondo);
        Fill(new Rect(0,H*.65f,400,H*.35f),fondo);
    }
    void RecibirVisita(){
        notaPostal="";
        hoja=Hoja.Visita;
        cercaVisita=tocandoSolar=false;
        zoomVisita=giroVisita=giroJuegoVisita=0;
        piezas.ElegirMesa(visita.juego==1?LigaSapo.Mesa(visita.Barrio):MesaSapo.Siloe);
        piezas.Aplicar(visita.aspecto);
        VistaPatio();
        if(visita.juego==3)salon.Colocar(TresBandas.Postal(visita.semilla),0,Vector2.up,-1);
    }
    void DespedirVisita(){
        if(visita.juego==3)salon.Colocar(new TresBandas(),0,Vector2.up,-1);
        hoja=Hoja.Retos;
        tocandoSolar=cercaVisita=false;
        zoomVisita=0;
        piezas.ElegirMesa(tipoMesa);
        piezas.Aplicar(decorado);
    }
    void AccionVisita(Vector2 p,bool down,bool held,bool up){
        if(down && BotonPostal.Contains(p)){
            DespedirVisita();
            IniciarReto(true);
            return;
        }
        if(down && AcercarVisita.Contains(p)){
            cercaVisita=!cercaVisita;
            tocandoSolar=false;
        }else if(down){
            origenGiro=cercaVisita?giroJuegoVisita:giroVisita;
            arrastre=false;
            tocandoSolar=p.y<H*.65f && zoomVisita==(cercaVisita?1:0);
        }
        if(Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled) || (!held && !up))
            tocandoSolar=false;
        if(tocandoSolar && (p-press).sqrMagnitude>64)arrastre=true;
        if(up){
            if(tocandoSolar && !arrastre && !cercaVisita){
                var rayo=court.cam.ViewportPointToRay(new Vector3(p.x/400,1-p.y/H,0));
                var objetivo=visita.juego>=2?Lugar.Domino:LugarVisita;
                cercaVisita=EstacionesPatio.Tocar(rayo,EtapaVisible)==objetivo;
            }
            tocandoSolar=false;
        }
        float meta=cercaVisita?1:0;
        if(zoomVisita!=meta){
            zoomVisita=CamaraEstable?meta:Mathf.MoveTowards(zoomVisita,meta,Time.unscaledDeltaTime/.62f);
            VistaPatio();
        }else if(tocandoSolar && arrastre){
            float giro=origenGiro+(p.x-press.x)*.17f;
            if(cercaVisita)giroJuegoVisita=Mathf.Clamp(giro,-14,14);
            else giroVisita=Mathf.Clamp(giro,-22,22);
            VistaPatio();
        }
    }
}
