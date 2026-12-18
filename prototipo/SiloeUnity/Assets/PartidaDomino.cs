using UnityEngine;

public sealed partial class Tejo {
    Domino domino;
    int elegida=-1,pagina;
    bool ultimoIzq;
    float esperaCPU,golpeFicha;
    string mensajeMesa;
    Rect PausaMesa=>BillarAncho?new Rect(7,5,50,44):new Rect(14,17,50,48);
    Rect Extremo(bool izq)=>new Rect(14+(izq?0:193),H-218,179,52);
    Rect CentroMesa=>Centrar(H-192,264,52);
    Rect Pagina(int dir)=>new Rect(dir<0?13:319,H-59,68,48);
    int Paginas=>(ManoVisible.Count+6)/7;
    Rect LugarFicha(int i){
        int n=Mathf.Min(7,ManoVisible.Count-pagina*7);
        return new Rect(200-27*n+54*(i%7),H-151,54,89);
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
        mensajeMesa=EsSala?TurnoLocal:EnCopaMesa && RutaMesa.Continuar?
            (domino.Turno==0?"TU TURNO":"JUEGA "+Nombres[sillas[domino.Turno]])+" • "+domino.Mesa.Count+" EN MESA":
            salidaMesa!=0?"ABRE "+Nombres[sillas[salidaMesa]]:"ELIGE TU PRIMERA FICHA";
        esperaCPU=.77f;
        golpeFicha=-1;
    }
    void JugarFicha(int i,bool izq){
        var d=domino;
        int actor=d.Turno;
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
            if(d.PuedeJugar)pagina=d.Elegir(out _)/7;
        }else if(d.Turno==0){
            if(i<0 && actor==0)pagina=Paginas-1;
            else if(d.PuedeJugar)pagina=d.Elegir(out _)/7;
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
        if(pagina>0 && Pagina(-1).Contains(p)){pagina--;elegida=-1;return;}
        if(pagina+1<Paginas && Pagina(1).Contains(p)){pagina++;elegida=-1;return;}
        if(!domino.PuedeJugar){
            if(CentroMesa.Contains(p))JugarFicha(-1,false);
            return;
        }
        for(int i=pagina*7;i<Mathf.Min(pagina*7+7,ManoVisible.Count);i++){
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
        if(PorParejas)MarcadorParejas();
        else{
        Card(new Rect(76,14,219,55),ink,19);
        RetratoMesa(otro,new Rect(79,16,51,51),!EsSala && fin && d.Ganador==1);
        Text(new Rect(129,17,163,26),Nombres[otro],otro==10?13:15,paper);
        Text(new Rect(130,41,162,22),d.Cantidad(1-PuestoVisible)+(d.Cantidad(1-PuestoVisible)==1?" FICHA":" FICHAS"),13,gold);
        Card(new Rect(307,14,78,55),uva,12);
        bool cerrado=d.Modo==Domino.Regla.Cerrado;
        Text(new Rect(308,15,76,23),cerrado?"CERRADO":"POZO",12,paper);
        Text(new Rect(308,34,76,31),cerrado?"SIN ROBO":d.Reservas.ToString(),cerrado?11:21,gold);
        }
        bool sigue=EnCopaMesa && pasoMesa==LigaDomino.Ruta.Resultado.Sigue;
        if(d.Cincos && !fin){
            Card(Centrar(96,350,31),ink,12);
            Text(new Rect(29,80,89,32),"TÚ  "+d.Anotados(0),14,gold);
            Text(Centrar(96,150,32),d.UltimaSuma>0?(d.Turno==0?"CPU":"TÚ")+"  +"+d.UltimaSuma:"PUNTAS DE 5",13,d.UltimaSuma>0?gold:paper);
            Text(new Rect(282,80,89,32),"CPU  "+d.Anotados(1),14,paper);
        }else Title(fin?(EsSala?"SALA LOCAL • MANO "+sala.Ronda:retoMesa?Comparacion:sigue?"GANA DOS MANOS PARA AVANZAR":Recibo):mensajeMesa,97,16,fin?gold:paper);
        CadenaDomino();
        if(fin){Button(VerCuenta,"VER CONTEO",uva,14);ResultadoMesa();return;}
        bool puede=yo && d.PuedeJugar;
        bool visible=false;
        for(int i=pagina*7;yo && i<Mathf.Min(pagina*7+7,ManoVisible.Count);i++)visible|=d.Cabe(i,true) || d.Cabe(i,false);
        string pista=!yo?"TURNO DE "+Nombres[sillas[d.Turno]]:!puede?"NO TIENES CÓMO PEGAR":
            !visible?"HAY JUGADA EN LA PÁGINA "+(1+d.Elegir(out _)/7):elegida<0?"TOCA UNA FICHA CLARA":
            d.Mesa.Count==0?"CONFIRMA TU SALIDA":"TOCA UN EXTREMO DORADO";
        if(d.Cincos && yo && elegida<0 && puede && visible)pista="ELIGE UNA FICHA  •  BUSCA MÚLTIPLOS DE 5";
        if(d.Cincos && !puede && yo)pista=d.Reservas>0?"ROBA HASTA QUE PUEDAS PEGAR":"SIN POZO  •  PASA EL TURNO";
        Title(pista,H-243,d.Cincos?13:15,paper);
        if(!yo)Button(CentroMesa,retoMesa?"PENSANDO...":TalentoMesa.Pista(sillas[d.Turno],2)+" • PENSANDO",ink,14);
        else if(!puede)Button(CentroMesa,d.Reservas>0?"ROBAR UNA":"PASAR",gold);
        else if(d.Mesa.Count==0)Button(CentroMesa,"ABRIR MESA"+VistaPuntos(false),elegida<0?ink:gold,18);
        else for(int k=0;k<2;k++){
            bool izq=k==0;
            string texto=izq?"IZQUIERDA  "+d.Izq:"DERECHA  "+d.Der;
            Button(Extremo(izq),texto+VistaPuntos(izq),d.Cabe(elegida,izq)?gold:ink,d.Cincos?14:16);
        }
        for(int i=pagina*7;i<Mathf.Min(pagina*7+7,ManoVisible.Count);i++){
            bool legal=!yo || d.Cabe(i,true) || d.Cabe(i,false);
            var pos=LugarFicha(i).center;
            if(i==elegida)pos.y-=5;
            DibujarFicha(ManoVisible[i],pos,43,true,i==elegida?gold:legal?paper:apagada);
            if(i==elegida)Fill(new Rect(pos.x-16,pos.y+46,32,4),gold,2);
        }
        if(pagina>0){Button(Pagina(-1),"ATRÁS",gold,13);}
        if(pagina+1<Paginas){Button(Pagina(1),"MÁS",gold,14);}
        RetratoMesa(sillas[PuestoVisible],new Rect(86,H-54,40,40));
        Text(new Rect(128,H-54,184,40),Paginas>1?"MANO "+(pagina+1)+" / "+Paginas:(EsSala?"J"+(PuestoVisible+1):d.Cincos?"EN MANO":"TÚ")+" • "+d.Puntos(PuestoVisible)+" PUNTOS",d.Cincos?13:15,paper,true);
    }
    string VistaPuntos(bool izq){
        int puntos=domino.Premiar(elegida,izq);
        return puntos>0?"   +"+puntos:"";
    }
    static readonly Color apagada=new Color32(114,166,154,255);
    static readonly Color fileteMesa=new Color32(225,153,65,255);
    // En mesas amplias una ficha completa une cada par de filas. En
    // pantallas cortas se compactan los codos antes de reducir los puntos.
    Vector2 PosicionMesa(int i,out float lado,out bool vertical,out bool vuelta){
        int n=domino.Mesa.Count;
        bool fin=domino.Estado!=Domino.Fin.EnJuego;
        float alto=(fin?VerCuenta.yMin-6:H-267)-117;
        float libre=alto-(fin?5:70);
        int niveles=((n-1)/6)*3+(n%6==0?3:1);
        bool compacto=libre/niveles<21;
        int largo=compacto?5:6;
        int fila=i/largo,col=i%largo;
        vertical=col==5;
        vuelta=fila%2==1 && !vertical;
        int filas=(n+4)/5;
        float paso=compacto?Mathf.Min(36,libre/filas):Mathf.Min(n<5?42:35,libre/niveles);
        lado=compacto?paso*.77f:paso*.945f;
        float x=vertical?(fila%2==0?4.5f:-4.5f):(2*col-Mathf.Min(n,5)+1)*(vuelta?-1:1);
        float y=compacto?fila-(filas-1)*.5f:fila*3+(vertical?1.5f:0)-(niveles-1)*.5f;
        return new Vector2(200+x*(compacto?lado+1:paso),117+alto*.5f+y*paso);
    }
    Rect PuntaMesa(bool izq){
        int n=domino.Mesa.Count;
        var pos=PosicionMesa(izq?0:n-1,out float l,out bool vertical,out _);
        float y=pos.y+(izq?-1:1)*(l*(vertical?1:.5f)+19);
        float x=n==1?200+(izq?-55:55):Mathf.Clamp(pos.x,51,349);
        return new Rect(x-36,y-22,72,44);
    }
    void CadenaDomino(){
        var d=domino;
        int n=d.Mesa.Count;
        bool fin=d.Estado!=Domino.Fin.EnJuego;
        float alto=(fin?VerCuenta.yMin-6:H-267)-117;
        float centro=117+alto/2;
        if(n==0){
            IconoCiudad("casa",new Vector2(200,centro-25),72,paper);
            Title(d.Cincos?"PUNTAS DE 5":d.Modo==Domino.Regla.Cerrado?"CERRADO":"DOMINÓ",centro+34,28,gold);
            Title(EsSala?"SALA LOCAL • "+TablaSala:retoMesa?(aceptado?"RETO • SUPERA "+Puntaje(visita.marca):"RETO • MARCA TU PUNTAJE"):EnCopaMesa?barrios[zonaMesa]+" • "+RutaMesa.nuestro+" A "+RutaMesa.rivales:viajeMesa?Pasaporte.Nombres[escalaViaje]+" • "+TalentoMesa.Nombre(escalaViaje):PorParejas?"POR PAREJAS":d.Cincos?"GANA EL MAYOR TOTAL":d.Modo==Domino.Regla.Cerrado?"DOS PASES CIERRAN":"CLÁSICO • DOBLE SEIS",centro+64,15,paper);
            return;
        }
        for(int i=0;i<n;i++){
            var pos=PosicionMesa(i,out float lado,out bool vertical,out bool vuelta);
            if(i>0 && i%5==0 && !vertical){
                var otra=PosicionMesa(i-1,out _,out bool antes,out _);
                if(!antes && otra.y<pos.y-1)
                    Fill(new Rect(pos.x+(vuelta?.5f:-.5f)*lado-2,otra.y,4,pos.y-otra.y),fileteMesa,2);
            }
            bool reciente=i==(ultimoIzq?0:n-1) && Time.time-golpeFicha<.85f;
            float entrada=reciente?1-Mathf.SmoothStep(0,1,(Time.time-golpeFicha)/.21f):0;
            var ahora=pos+Vector2.up*(i==0?1:-1)*entrada*lado*.32f;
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
