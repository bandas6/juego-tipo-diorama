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
            if(d.Ganador>=0)sonido.CelebrarDomino(sillas[d.Estado==Domino.Fin.Salida?d.Turno:d.Ganador]);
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
        }else if(Extremo(true).Contains(p))JugarFicha(elegida,true);
        else if(Extremo(false).Contains(p))JugarFicha(elegida,false);
    }
    void PintarDomino(){
        var d=domino;
        bool fin=d.Estado!=Domino.Fin.EnJuego;
        if(fin && contandoMesa){CuentaMesa();return;}
        bool yo=(EsSala || d.Turno==0) && !fin;
        int otro=EsSala?sillas[1-PuestoVisible]:Rival;
        if(!viajeMesa && tela>0)Fill(new Rect(0,0,400,H),tela==1?new Color32(121,35,54,255):tela==2?new Color32(25,78,124,255):new Color32(80,42,114,255));
        MarcoDomino();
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
        Text(new Rect(308,15,76,23),"POZO",12,paper);
        Text(new Rect(308,34,76,31),d.Reservas.ToString(),21,gold);
        }
        bool sigue=EnCopaMesa && pasoMesa==LigaDomino.Ruta.Resultado.Sigue;
        Title(fin?(EsSala?"SALA LOCAL • MANO "+sala.Ronda:retoMesa?Comparacion:sigue?"GANA DOS MANOS PARA AVANZAR":Recibo):mensajeMesa,97,16,fin?gold:paper);
        CadenaDomino();
        if(fin){Button(VerCuenta,"VER CONTEO",uva,14);ResultadoMesa();return;}
        bool puede=yo && d.PuedeJugar;
        bool visible=false;
        for(int i=pagina*7;yo && i<Mathf.Min(pagina*7+7,ManoVisible.Count);i++)visible|=d.Cabe(i,true) || d.Cabe(i,false);
        string pista=!yo?"TURNO DE "+Nombres[sillas[d.Turno]]:!puede?"NO TIENES CÓMO PEGAR":
            !visible?"HAY JUGADA EN LA PÁGINA "+(1+d.Elegir(out _)/7):elegida<0?"TOCA UNA FICHA CLARA":
            d.Mesa.Count==0?"CONFIRMA TU SALIDA":"TOCA UN EXTREMO DORADO";
        Title(pista,H-243,15,paper);
        if(!yo)Button(CentroMesa,retoMesa?"PENSANDO...":TalentoMesa.Pista(sillas[d.Turno],2)+" • PENSANDO",ink,14);
        else if(!puede)Button(CentroMesa,d.Reservas>0?"ROBAR UNA":"PASAR",gold);
        else if(d.Mesa.Count==0)Button(CentroMesa,"ABRIR MESA",elegida<0?ink:gold,18);
        else for(int k=0;k<2;k++){
            bool izq=k==0;
            string texto=izq?"IZQUIERDA  "+d.Izq:"DERECHA  "+d.Der;
            Button(Extremo(izq),texto,d.Cabe(elegida,izq)?gold:ink,16);
        }
        for(int i=pagina*7;i<Mathf.Min(pagina*7+7,ManoVisible.Count);i++){
            bool legal=!yo || d.Cabe(i,true) || d.Cabe(i,false);
            var pos=LugarFicha(i).center;
            DibujarFicha(ManoVisible[i],pos,43,true,i==elegida?gold:legal?paper:apagada);
            if(i==elegida)Fill(new Rect(pos.x-16,pos.y+46,32,4),gold,2);
        }
        if(pagina>0){Button(Pagina(-1),"ATRÁS",gold,13);}
        if(pagina+1<Paginas){Button(Pagina(1),"MÁS",gold,14);}
        RetratoMesa(sillas[PuestoVisible],new Rect(86,H-54,40,40));
        Text(new Rect(128,H-54,184,40),Paginas>1?"MANO "+(pagina+1)+" / "+Paginas:(EsSala?"J"+(PuestoVisible+1):"TÚ")+" • "+d.Puntos(PuestoVisible)+" PUNTOS",15,paper,true);
    }
    static readonly Color apagada=new Color32(114,166,154,255);
    static readonly Color maderaMesa=new Color32(119,53,37,255),fileteMesa=new Color32(225,153,65,255);
    void MarcoDomino(){
        // Listones y taches del mueble prolongados hasta los bordes del paño.
        for(int k=0;k<2;k++){
            float x=k==0?0:393;
            Fill(new Rect(x,0,7,H),maderaMesa);
            Fill(new Rect(k==0?6:392,0,2,H),fileteMesa);
            float y=k==0?0:H-6;
            Fill(new Rect(0,y,400,6),maderaMesa);
            Fill(new Rect(7,k==0?5:H-7,386,2),fileteMesa);
            for(int i=0;i<=6;i++)Dot(new Vector2(x+3.5f,9+(H-18)*i/6),2,fileteMesa);
        }
    }
    void CadenaDomino(){
        var d=domino;
        int n=d.Mesa.Count;
        bool fin=d.Estado!=Domino.Fin.EnJuego;
        float alto=(fin?VerCuenta.yMin-6:H-267)-117;
        float centro=117+alto/2;
        if(n==0){
            IconoCiudad("casa",new Vector2(200,centro-25),72,paper);
            Title("DOMINÓ",centro+34,28,gold);
            Title(EsSala?"SALA LOCAL • "+TablaSala:retoMesa?(aceptado?"RETO • SUPERA "+Puntaje(visita.marca):"RETO • MARCA TU PUNTAJE"):EnCopaMesa?barrios[zonaMesa]+" • "+RutaMesa.nuestro+" A "+RutaMesa.rivales:viajeMesa?Pasaporte.Nombres[escalaViaje]+" • "+TalentoMesa.Nombre(escalaViaje):PorParejas?"POR PAREJAS":"DOBLE SEIS",centro+64,15,paper);
            return;
        }
        int filas=(n+4)/5;
        float paso=Mathf.Min(54,(alto-(fin?0:63))/filas);
        float lado=Mathf.Min(paso*.8f,32);
        for(int i=0;i<n;i++){
            int fila=i/5;
            bool vuelta=fila%2==1;
            int columna=vuelta?4-i%5:i%5;
            var pos=new Vector2(200+(columna-(Mathf.Min(5,n)-1)*.5f)*(lado*2+3),centro+(fila-(filas-1)*.5f)*paso);
            if(fila>0 && i%5==0)Fill(new Rect(pos.x+(vuelta?.5f:-.5f)*lado-3,pos.y-paso+lado*.5f,6,paso-lado+1),gold,3);
            bool reciente=i==(ultimoIzq?0:n-1) && Time.time-golpeFicha<.85f;
            var ficha=d.Mesa[i];
            float entrada=reciente?1-Mathf.SmoothStep(0,1,(Time.time-golpeFicha)/.21f):0;
            var ahora=pos+Vector2.up*(i==0?1:-1)*entrada*lado*.23f;
            DibujarFicha(vuelta?ficha.Voltear():ficha,ahora,lado*(1+.07f*entrada),false,reciente?gold:paper);
            if(!fin && (i==0 || i==n-1)){
                float y=pos.y+(i==0?-1:1)*(lado*.5f+18);
                string s=n==1?"IZQ  "+d.Izq+"   •   "+d.Der+"  DER":i==0?"IZQ "+d.Izq:"DER "+d.Der;
                var r=new Rect(pos.x-(n==1?80:26),y-13,n==1?160:52,26);
                Fill(r,ink,9);Text(r,s,14,gold);
            }
        }
    }
    void DibujarFicha(Domino.Ficha ficha,Vector2 p,float l,bool vertical,Color c){
        Vector2 eje=vertical?Vector2.up:Vector2.right;
        var tam=(Vector2.one+eje)*l;
        var r=new Rect(p-tam*.5f,tam);
        Fill(new Rect(r.position+new Vector2(0,3),r.size),ink,5);
        Fill(r,c,5);
        var linea=vertical?new Vector2(l*.8f,1.5f):new Vector2(1.5f,l*.8f);
        Fill(new Rect(p-linea*.5f,linea),ink);
        Dot(p,2,jade);
        for(int k=0;k<2;k++){
            int n=k==0?ficha.a:ficha.b;
            var o=p+eje*((k-.5f)*l);
            float paso=l*.272f,radio=l*.091f;
            Color tinta=n==1 || n==5?red:ink;
            if(n%2==1)Dot(o,radio,tinta);
            if(n<2)continue;
            for(int signo=-1;signo<=1;signo+=2){
                float a=signo*paso;
                Dot(o+new Vector2(a,a),radio,tinta);
                if(n>=4)Dot(o+new Vector2(a,-a),radio,tinta);
                if(n==6)Dot(o+new Vector2(a,0),radio,tinta);
            }
        }
    }
}
