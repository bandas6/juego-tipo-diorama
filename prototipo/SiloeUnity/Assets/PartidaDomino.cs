using UnityEngine;

public sealed partial class Tejo {
    Domino domino;
    int elegida=-1,pagina;
    bool ultimoIzq;
    float esperaCPU,golpeFicha;
    string mensajeMesa;
    Rect PausaMesa=>ParquesAncho?new Rect(ColumnaParques.x,12,48,46):BillarAncho?new Rect(7,5,50,44):new Rect(14,17,50,48);
    Rect Extremo(bool izq)=>DominoAncho?new Rect(AnchoVista-149,izq?144:214,132,56):new Rect(14+(izq?0:193),H-218,179,52);
    Rect CentroMesa=>DominoAncho?new Rect(AnchoVista-149,178,132,58):Centrar(H-192,264,52);
    Rect Pagina(int dir)=>DominoAncho?new Rect(AnchoVista-88,dir<0?302:352,78,43):new Rect(dir<0?13:319,H-59,68,48);
    int Paginas=>(ManoVisible.Count+porPagina-1)/porPagina;
    Rect LugarFicha(int i){
        int n=Mathf.Min(porPagina,ManoVisible.Count-pagina*porPagina);
        float centro=DominoAncho?AnchoVista*.5f-5:200;
        return new Rect(centro+PasoMano*(i%porPagina-n*.5f),DominoAncho?304:H-151,PasoMano,89);
    }
    void JugarDomino(bool revancha=false){
        SilencioMesa();
        contandoMesa=false;
        NuevaMano(revancha);
        if(!EnCopaMesa || !RutaMesa.Continuar)Ensenar(2);
        piezas.Ampliar(0,0);
        piezas.muestra.SetActive(false);
        if(viajeMesa)court.SobreMesaDeViaje();else EstacionesPatio.SobreMesa(court.cam);
        mode=Mode.Domino;
        sonido.Reiniciar(false,viajeMesa?3+escalaViaje:EnCopaMesa?zonaMesa:0);
        Application.targetFrameRate=30;
        elegida=-1;pagina=0;
        AjustarMano();
        mensajeMesa=EsSala?TurnoLocal:EnCopaMesa && RutaMesa.Continuar?
            (domino.Turno==0?"TU TURNO":"JUEGA "+Nombres[sillas[domino.Turno]])+" • "+domino.Mesa.Count+" EN MESA":
            salidaMesa!=0?"ABRE "+Nombres[sillas[salidaMesa]]:"ELIGE TU PRIMERA FICHA";
        esperaCPU=.77f;
        golpeFicha=-1;
        CancelarArrastreFicha();
        reparto=EsSala || domino.Mesa.Count>0?-100:Time.time;
    }
    void JugarFicha(int i,bool izq){
        var d=domino;
        int actor=d.Turno;
        actorFicha=actor;
        reparto=-100;
        bool roba=d.Reservas>0;
        if(EsSala && !puestos[actor].Mover(sala.Version,i,izq))return;
        if(i<0){
            if(!EsSala && !d.RobarOPasar())return;
            mensajeMesa=actor==0?(roba?"ROBASTE "+ManoVisible[ManoVisible.Count-1]:"PASASTE"):
                Nombres[sillas[actor]]+(roba?" ROBA":" PASA");
            sonido.FichaDomino(false);
            esperaCPU=roba?.42f:.78f;
        }else{
            if(!EsSala && !d.Poner(i,izq))return;
            ultimoIzq=izq;
            golpeFicha=Time.time;
            mensajeMesa=(actor==0?"JUGASTE":Nombres[sillas[actor]])+"   "+(izq?d.Mesa[0]:d.Mesa[d.Mesa.Count-1]);
            sonido.FichaDomino(true);
            esperaCPU=.79f;
        }
        elegida=-1;
        if(EnCopaMesa && d.Estado==Domino.Fin.EnJuego){
            RutaMesa.Anotar(i,izq);
            GuardarLocal();
        }
        ReaccionFicha(actor,i,roba);
        pagina=Mathf.Max(0,Mathf.Min(pagina,Paginas-1));
        if(d.Estado!=Domino.Fin.EnJuego){
            CerrarMano();
            if(d.Ganador>=0)sonido.CelebrarDomino(sillas[d.Estado==Domino.Fin.Salida && !d.Cincos?d.Turno:d.Ganador]);
            sonido.musica.Final(d.Ganador==0?1:0,d.Ganador==1?1:0);
            Debug.Log($"Siloe dominó {d.Estado} · {d.Mesa.Count} fichas · {d.PuntosEquipo(0)} - {d.PuntosEquipo(1)}");
        }else if(EsSala){
            turn=d.Turno;
            entregar=turn!=actor;
            if(entregar)mensajeMesa=TurnoLocal;
            else if(roba)mensajeMesa="ROBASTE "+ManoVisible[ManoVisible.Count-1];
            pagina=entregar?0:Paginas-1;
            if(d.PuedeJugar)pagina=d.Elegir(out _)/porPagina;
        }else if(d.Turno==0){
            if(i<0 && actor==0)pagina=Paginas-1;
            else if(d.PuedeJugar)pagina=d.Elegir(out _)/porPagina;
        }
    }
    void AccionDomino(Vector2 p,bool down){
        bool fin=domino.Estado!=Domino.Fin.EnJuego;
        if(fin && contandoMesa){
            if(Input.GetKeyDown(KeyCode.Escape) || (down && CerrarCuenta.Contains(p)))contandoMesa=false;
            return;
        }
        if(fin && down && VerCuenta.Contains(p)){contandoMesa=true;return;}
        if(fin && viajeMesa){
            if(down && PausaMesa.Contains(p))CambiarEscala(escalaViaje);
            else AccionResultadoViaje(p,down);
            return;
        }
        if(Input.GetKeyDown(KeyCode.Escape) || (down && PausaMesa.Contains(p))){
            if(fin){VolverDeMesa();return;}
            OcultarManoLocal();
            paused=true;sonido.Pausar(true);return;
        }
        if(fin){
            if(retoMesa){
                if(down && MostrarPostal.Contains(p))VerCodigo();
                else if(down && RepetirPostal.Contains(p))RepetirDesafio();
                else if(down && CerrarPostal.Contains(p))Patio();
                return;
            }
            if(down && PlayButton.Contains(p)){
                if(EnCopaMesa && pasoMesa==LigaDomino.Ruta.Resultado.Copa)zonaMesa=LigaMesa.ultimaZona;
                JugarDomino(true);
            }
            else if(down && BackButton.Contains(p))VolverDeMesa();
            return;
        }
        if(!EsSala && domino.Turno!=0){
            esperaCPU-=Time.deltaTime;
            if(esperaCPU<=0){
                int id=sillas[domino.Turno];
                int nivel=viajeMesa?DominoViaje.Nivel(escalaViaje,domino.Turno):EnCopaMesa?(domino.Turno==2?2:TalentoMesa.Copa(zonaMesa,dueloMesa)):TalentoMesa.Nivel(id);
                int i=retoMesa?domino.Elegir(out bool izq):domino.Elegir(out izq,nivel,id);
                JugarFicha(i,izq);
            }
            return;
        }
        if(!down)return;
        reparto=-100;
        if(pagina>0 && Pagina(-1).Contains(p)){pagina--;elegida=-1;return;}
        if(pagina+1<Paginas && Pagina(1).Contains(p)){pagina++;elegida=-1;return;}
        if(!domino.PuedeJugar){
            if(CentroMesa.Contains(p))JugarFicha(-1,false);
            return;
        }
        for(int i=pagina*porPagina;i<Mathf.Min((pagina+1)*porPagina,ManoVisible.Count);i++){
            if(!LugarFicha(i).Contains(p))continue;
            elegida=(domino.Cabe(i,true) || domino.Cabe(i,false))?i:-1;
            return;
        }
        if(elegida<0)return;
        if(domino.Mesa.Count==0){
            if(CentroMesa.Contains(p))JugarFicha(elegida,false);
        }else for(int k=0;k<2;k++){
            bool izq=k==0;
            if(!domino.Cabe(elegida,izq))continue;
            if(Extremo(izq).Contains(p) || PuntaMesa(izq).Contains(p) || TocaFichaExtrema(p,izq)){
                JugarFicha(elegida,izq);
                return;
            }
        }
    }
    bool TocaFichaExtrema(Vector2 p,bool izq){
        int n=domino.Mesa.Count;
        var centro=PosicionMesa(izq?0:n-1,out float l,out bool vertical,out _);
        var distancia=p-centro;
        if(n==1 && (distancia.x<0)!=izq)return false;
        return Mathf.Abs(distancia.x)<=l*(vertical?.5f:1) && Mathf.Abs(distancia.y)<=l*(vertical?1:.5f);
    }
    void PintarDomino(){
        var d=domino;
        bool fin=d.Estado!=Domino.Fin.EnJuego;
        if(fin && contandoMesa){CuentaMesa();return;}
        bool yo=(EsSala || d.Turno==0) && !fin;
        int otro=EsSala?sillas[1-PuestoVisible]:Rival;
        MesaDeMadera(fin);
        Card(PausaMesa,ink);
        if(fin){Fill(PausaMesa,paper,9);Dibujo(Arte("volver"),Cuadro(PausaMesa.center,28));}
        else for(int i=0;i<2;i++)Fill(new Rect(30+i*12,30,6,22),paper,1);
        CabeceraDomino(otro,yo,fin);
        CadenaDomino();
        if(fin){Button(VerCuenta,"VER CONTEO",uva,14);ResultadoMesa();return;}
        bool puede=yo && d.PuedeJugar;
        bool visible=false;
        for(int i=pagina*porPagina;yo && i<Mathf.Min((pagina+1)*porPagina,ManoVisible.Count);i++)visible|=d.Cabe(i,true) || d.Cabe(i,false);
        string pista=!yo?"TURNO DE "+Nombres[sillas[d.Turno]]:!puede?"NO TIENES CÓMO PEGAR":
            !visible?"HAY JUGADA EN LA PÁGINA "+(1+d.Elegir(out _)/porPagina):elegida<0?"TOCA O ARRASTRA UNA FICHA CLARA":
            d.Mesa.Count==0?"CONFIRMA TU SALIDA":"TOCA UN EXTREMO DORADO";
        if(d.Cincos && yo && elegida<0 && puede && visible)pista="ELIGE UNA FICHA  •  BUSCA MÚLTIPLOS DE 5";
        if(d.Cincos && !puede && yo)pista=d.Reservas>0?"ROBA HASTA QUE PUEDAS PEGAR":"SIN POZO  •  PASA EL TURNO";
        if(DominoAncho){
            string ayuda=!yo?"EN JUEGO":!puede?"SIN JUGADA":!visible?"CAMBIA DE\nPÁGINA":
                elegida<0?"TOCA O\nARRASTRA":d.Mesa.Count==0?"ABRE LA\nMESA":"ELIGE UNA\nPUNTA";
            Text(new Rect(AnchoVista-149,82,132,52),ayuda,15,paper,true);
        }else Title(pista,H-243,d.Cincos?13:15,paper);
        if(!yo)Button(CentroMesa,retoMesa || DominoAncho?"PENSANDO...":TalentoMesa.Pista(sillas[d.Turno],2)+" • PENSANDO",ink,14);
        else if(!puede)Button(CentroMesa,d.Reservas>0?"ROBAR UNA":"PASAR",gold,DominoAncho?15:18);
        else if(d.Mesa.Count==0)Button(CentroMesa,"ABRIR MESA"+VistaPuntos(false),elegida<0?ink:gold,DominoAncho?13:18);
        else for(int k=0;k<2;k++){
            bool izq=k==0;
            string texto=DominoAncho?(izq?"IZQ  "+d.Izq:"DER  "+d.Der):izq?"IZQUIERDA  "+d.Izq:"DERECHA  "+d.Der;
            Button(Extremo(izq),texto+VistaPuntos(izq),d.Cabe(elegida,izq)?gold:ink,d.Cincos?14:16);
        }
        PieDomino(yo);
    }
    string VistaPuntos(bool izq){
        int puntos=domino.Premiar(elegida,izq);
        return puntos>0?"   +"+puntos:"";
    }
    static readonly Color apagada=new Color32(114,166,154,255);
    static readonly Color fileteMesa=new Color32(225,153,65,255);
    void CadenaDomino(){
        var d=domino;
        int n=d.Mesa.Count;
        bool fin=d.Estado!=Domino.Fin.EnJuego;
        if(n==0){
            var c=PanoDomino.center;
            IconoCiudad("casa",c+Vector2.down*25,72,paper);
            Text(new Rect(c.x-180,c.y+12,360,40),d.Cincos?"PUNTAS DE 5":d.Modo==Domino.Regla.Cerrado?"CERRADO":"DOMINÓ",28,gold,true);
            Text(new Rect(c.x-180,c.y+50,360,30),EsSala?"SALA LOCAL • "+TablaSala:retoMesa?(aceptado?"RETO • SUPERA "+Puntaje(visita.marca):"RETO • MARCA TU PUNTAJE"):EnCopaMesa?barrios[zonaMesa]+" • "+RutaMesa.nuestro+" A "+RutaMesa.rivales:viajeMesa?Pasaporte.Nombres[escalaViaje]+" • "+TalentoMesa.Nombre(escalaViaje):PorParejas?"POR PAREJAS":d.Cincos?"GANA EL MAYOR TOTAL":d.Modo==Domino.Regla.Cerrado?"DOS PASES CIERRAN":"CLÁSICO • DOBLE SEIS",15,paper,true);
            return;
        }
        for(int i=0;i<n;i++){
            var pos=PosicionMesa(i,out float lado,out bool vertical,out bool vuelta);
            bool reciente=i==(ultimoIzq?0:n-1) && Time.time-golpeFicha<.85f;
            float entrada=reciente && !CamaraEstable && !fin?1-Mathf.SmoothStep(0,1,(Time.time-golpeFicha)/.22f):0;
            var ahora=pos;
            if(entrada>0){
                var origen=PorParejas?new Vector2(95+(actorFicha==2?0:actorFicha==1?105:210),35):RetratoRivalDomino.center;
                ahora=actorFicha==0 || EsSala?pos+Vector2.up*(entrada*lado*.32f):Vector2.Lerp(pos,origen,entrada);
            }
            var ficha=d.Mesa[i];
            DibujarFicha(vuelta?ficha.Voltear():ficha,ahora,lado*(1+.07f*entrada),vertical,reciente?gold:paper);
        }
        if(fin)return;
        for(int i=0;i<2;i++){
            bool izq=i==0;
            bool activa=d.Cabe(elegida,izq);
            var r=PuntaMesa(izq);
            r.y+=8;r.height=28;
            Fill(r,activa?gold:ink,11);
            Text(r,izq?"IZQ  "+d.Izq:"DER  "+d.Der,14,activa?ink:gold);
        }
    }
}
