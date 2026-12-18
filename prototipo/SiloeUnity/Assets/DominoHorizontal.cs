using UnityEngine;

public sealed partial class Tejo {
    // Los paneles compartidos mantienen su tamaño lógico y el mismo origen táctil.
    bool PanelDomino=>mode==Mode.Domino && VistaAncha && (paused || entregar || ajustes ||
        leccion>=0 || domino.Estado!=Domino.Fin.EnJuego || AnchoVista<520);
    bool DominoAncho=>mode==Mode.Domino && VistaAncha && !PanelDomino;
    const float EscalaPanelDomino=400f/600f;
    Vector2 OrigenPanelDomino=>Vector2.right*(AnchoVista-400*EscalaPanelDomino)*.5f;
    int porPagina=7;
    float PasoMano=>DominoAncho?Mathf.Min(59,(AnchoVista-183)/Mathf.Max(7,Mathf.Min(porPagina,ManoVisible.Count-pagina*porPagina))):54;
    void AjustarMano(){
        int primera=elegida>=0?elegida:pagina*porPagina;
        porPagina=VistaAncha?Mathf.Clamp(Mathf.FloorToInt((AnchoVista-183)/47),7,14):7;
        pagina=Mathf.Clamp(primera/porPagina,0,Mathf.Max(0,Paginas-1));
    }
    Rect RetratoRivalDomino=>new Rect(74,9,60,60);
    Rect RetratoJugadorDomino=>DominoAncho?new Rect(15,308,58,58):new Rect(79,H-55,49,49);
    void CaraDeTurno(int id,Rect r,bool turno,bool ganador=false){
        Dot(r.center,r.width*.5f+3,turno?gold:ink);
        RetratoMesa(id,r,ganador);
    }
    void CabeceraDomino(int otro,bool yo,bool fin){
        var d=domino;
        if(PorParejas)MarcadorParejas();
        else{
            Card(new Rect(76,13,219,54),ink,19);
            CaraDeTurno(otro,RetratoRivalDomino,!yo && !fin,!EsSala && fin && d.Ganador==1);
            Text(new Rect(135,15,157,26),Nombres[otro],otro==10?13:15,paper);
            int cantidad=d.Cantidad(1-PuestoVisible);
            Text(new Rect(135,40,157,22),cantidad+(cantidad==1?" FICHA":" FICHAS"),13,gold);
            Card(new Rect(307,14,78,54),uva,12);
            bool cerrado=d.Modo==Domino.Regla.Cerrado;
            Text(new Rect(308,15,76,23),cerrado?"CERRADO":"POZO",12,paper);
            Text(new Rect(308,34,76,31),cerrado?"SIN ROBO":d.Reservas.ToString(),cerrado?11:21,gold);
        }
        if(DominoAncho){
            var r=new Rect(396,14,AnchoVista-411,54);
            Card(r,ink,12);
            string estado=d.Cincos?"TÚ  "+d.Anotados(0)+"    •    CPU  "+d.Anotados(1):
                EsSala?TablaSala:mensajeMesa;
            Text(new Rect(r.x,r.y+2,r.width,25),estado,d.Cincos?16:12,gold);
            Text(new Rect(r.x,r.y+25,r.width,25),d.Cincos && d.UltimaSuma>0?(yo?"CPU":"TÚ")+"  +"+d.UltimaSuma:
                d.Cincos?"PUNTAS DE 5":yo?"TU TURNO":"TURNO DE "+Nombres[sillas[d.Turno]],13,paper);
            return;
        }
        bool sigue=EnCopaMesa && pasoMesa==LigaDomino.Ruta.Resultado.Sigue;
        if(d.Cincos && !fin){
            Card(Centrar(96,350,31),ink,12);
            Text(new Rect(29,80,89,32),"TÚ  "+d.Anotados(0),14,gold);
            Text(Centrar(96,150,32),d.UltimaSuma>0?(d.Turno==0?"CPU":"TÚ")+"  +"+d.UltimaSuma:"PUNTAS DE 5",13,d.UltimaSuma>0?gold:paper);
            Text(new Rect(282,80,89,32),"CPU  "+d.Anotados(1),14,paper);
        }else Title(fin?(EsSala?"SALA LOCAL • MANO "+sala.Ronda:retoMesa?Comparacion:sigue?"GANA DOS MANOS PARA AVANZAR":Recibo):mensajeMesa,97,16,fin?gold:paper);
    }
    void PieDomino(bool yo){
        if(pagina>0)Button(Pagina(-1),"ATRÁS",gold,13);
        if(pagina+1<Paginas)Button(Pagina(1),"MÁS",gold,14);
        CaraDeTurno(sillas[PuestoVisible],RetratoJugadorDomino,yo);
        string mano=Paginas>1?"MANO "+(pagina+1)+" / "+Paginas:(EsSala?"J"+(PuestoVisible+1):domino.Cincos?"EN MANO":"TÚ")+" • "+domino.Puntos(PuestoVisible)+" PUNTOS";
        if(DominoAncho){
            Text(new Rect(5,370,80,26),EsSala?"J"+(PuestoVisible+1):"TÚ",15,yo?gold:paper);
            if(Paginas==1)Text(new Rect(AnchoVista-96,310,90,80),domino.Puntos(PuestoVisible)+"\nPUNTOS",16,paper);
        }else Text(new Rect(128,H-54,184,40),mano,domino.Cincos?13:15,paper,true);
        FichasEnMano(yo);
    }
}
