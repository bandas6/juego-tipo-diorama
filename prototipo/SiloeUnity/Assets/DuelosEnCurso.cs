using UnityEngine;

// Acceso a las copas interrumpidas desde Cali. Reutiliza los perfiles y la transición del mapa.
public sealed partial class Tejo {
    struct Pendiente {
        public int id,juego,barrio;
    }
    const int PorPagina=4;
    readonly Pendiente[] enCurso=new Pendiente[9*LigaSiloe.Total];
    int cantidadDuelos,paginaDuelos;
    bool verDuelos;
    Rect BotonDuelos=>mode==Mode.Viaje?new Rect(149,78,100,44):new Rect(222,17,101,50);
    Rect PasarDuelos(int lado)=>new Rect(lado<0?27:315,H-81,58,54);
    Rect FilaDuelo(int i){
        float paso=Mathf.Min(126,(H-226)/PorPagina);
        int visibles=Mathf.Min(PorPagina,cantidadDuelos-paginaDuelos*PorPagina);
        float y=119+Mathf.Max(0,(H-226-paso*visibles)*.5f);
        return new Rect(15,y+i*paso,370,paso-9);
    }
    int PaginasDuelos=>(cantidadDuelos+PorPagina-1)/PorPagina;
    bool PendienteEn(int id,int juego,int barrio){
        if(juego==0){
            var r=liga.Actual(id,barrio);
            return liga.Abierta(barrio) && (r.rondas>0 || r.FaltaRival);
        }
        if(juego==1)return ligaSapo.Abierta(barrio) && ligaSapo.Actual(id,barrio).EnCurso;
        var d=LigaMesa.Actual(id,barrio);
        return LigaMesa.Abierta(barrio) && (d.semilla>0 || d.nuestro+d.rivales>0);
    }
    void BuscarDuelos(){
        cantidadDuelos=paginaDuelos=0;verDuelos=false;
        for(int n=0;n<LigaSiloe.Total;n++){
            int id=(jugador+n)%LigaSiloe.Total;
            if(!liga.Disponible(id))continue;
            for(int j=0;j<3;j++)for(int z=0;z<3;z++){
                if(PendienteEn(id,j,z))enCurso[cantidadDuelos++]=new Pendiente{id=id,juego=j,barrio=z};
            }
        }
    }
    void AbrirGuardado(Pendiente p){
        verDuelos=false;
        if(!liga.Disponible(p.id) || !PendienteEn(p.id,p.juego,p.barrio)){BuscarDuelos();return;}
        DejarVisita();
        CambiarProtagonista(p.id);
        juegoCali=p.juego;zona=p.barrio;
        DatosLocales.SetInt(ClaveJuego,juegoCali);
        DatosLocales.Save();
        BuscarDuelos();
        Viajar(zona,true);
    }
    void TocarDuelos(Vector2 p,bool down,bool atras){
        if(atras || down && Volver.Contains(p)){verDuelos=false;return;}
        if(!down)return;
        if(cantidadDuelos==1){if(PlayButton.Contains(p))AbrirGuardado(enCurso[0]);return;}
        if(PaginasDuelos>1){
            if(PasarDuelos(-1).Contains(p)){paginaDuelos=(paginaDuelos+PaginasDuelos-1)%PaginasDuelos;return;}
            if(PasarDuelos(1).Contains(p)){paginaDuelos=(paginaDuelos+1)%PaginasDuelos;return;}
        }
        int basePagina=paginaDuelos*PorPagina;
        for(int i=0;i<PorPagina && basePagina+i<cantidadDuelos;i++){
            if(FilaDuelo(i).Contains(p)){AbrirGuardado(enCurso[basePagina+i]);return;}
        }
    }
    void AvisoDuelos(){
        var r=BotonDuelos;
        if(mode==Mode.Viaje){
            Fill(r,jade,15);
            Text(r,"CONTINUAR "+cantidadDuelos,11,paper);
            return;
        }
        Card(r,jade,15);
        Text(new Rect(r.x,r.y+1,r.width,27),cantidadDuelos.ToString(),18,gold);
        Text(new Rect(r.x,r.y+25,r.width,22),"CONTINUAR",11,paper);
    }
    string ProgresoDuelo(Pendiente p){
        if(p.juego==0){
            var r=liga.Actual(p.id,p.barrio);
            return r.FaltaRival?r.Avance:"RONDA "+(r.rondas+1)+" DE 5 • "+r.propio+"-"+r.contrario;
        }
        if(p.juego==1){
            var r=ligaSapo.Actual(p.id,p.barrio);
            return r.Jugadas>0?r.Avance:"RONDA "+(r.rondas+1)+" DE "+LigaSapo.Rondas(r.victorias)+" • "+r.propio+"-"+r.contrario;
        }
        var d=LigaMesa.Actual(p.id,p.barrio);
        return d.Continuar?d.Avance:d.nuestro+" A "+d.rivales+" • "+(d.semilla>0?"REPARTO":"SIGUIENTE MANO");
    }
    void UnDuelo(Pendiente datos){
        int j=datos.juego,z=datos.barrio,id=datos.id;
        int paso=j==0?liga.Actual(id,z).victorias:j==1?ligaSapo.Actual(id,z).victorias:LigaMesa.Actual(id,z).victorias;
        Title(Negocio.Juegos[j]+" • "+barrios[z],H*.228f,23,gold);
        float y=H*.393f;
        if(j==2){
            LigaDomino.Sentar(parejaCali,id,Rival,z,paso);
            for(int i=0;i<4;i++){
                var c=new Vector2((i%2==0?70:284)+(i/2)*46,y+(i<2?-23:23));
                Dibujo(medallas[parejaCali[i]],Cuadro(c,92));
            }
        }else{
            int otro=j==0?LigaSiloe.Oponente(id,paso,z):LigaSapo.Oponente(id,z,paso);
            Dibujo(medallas[id],Cuadro(new Vector2(96,y),139));
            Dibujo(medallas[otro],Cuadro(new Vector2(304,y),139));
        }
        Dot(new Vector2(200,y),24,red);
        Title("VS",y,17,paper);
        Card(Centrar(H*.667f,352,H*.198f),ink,18);
        Title(paso==4?"LA FINAL":"DUELO "+(paso+1)+" DE 5",H*.611f,15,gold);
        Title("JUEGAS CON "+Nombres[id],H*.667f,id==10?16:19,paper);
        Title(ProgresoDuelo(datos),H*.723f,15,gold);
        Button(PlayButton,"SEGUIR EL DUELO",gold,20);
    }
    void DuelosEnCurso(){
        Dibujo(Arte("fondo"),new Rect(0,0,400,H));
        Banderas(-37);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Text(new Rect(81,24,308,46),"SEGUIR JUGANDO",24,gold,true);
        if(cantidadDuelos==1){UnDuelo(enCurso[0]);return;}
        Title("RETOMA EL DUELO CON SU PERSONAJE",91,13,paper);
        int inicio=paginaDuelos*PorPagina;
        for(int i=0;i<PorPagina && i+inicio<cantidadDuelos;i++){
            var datos=enCurso[i+inicio];
            var r=FilaDuelo(i);
            float y=r.center.y;
            Card(r,ink,18);
            var c=new Vector2(61,y);
            Dot(c,34,datos.id==jugador?gold:jade);
            Dibujo(medallas[datos.id],Cuadro(c,64));
            Text(new Rect(97,y-37,242,24),Negocio.Juegos[datos.juego]+" • "+barrios[datos.barrio],14,gold);
            Text(new Rect(97,y-16,242,32),Nombres[datos.id],datos.id==10?16:19,paper);
            Text(new Rect(97,y+13,242,25),ProgresoDuelo(datos),13,paper);
            var boton=new Vector2(356,y);
            Dot(boton,19,gold);
            Punta(boton,true);
        }
        if(PaginasDuelos>1){
            for(int d=-1;d<=1;d+=2){
                var r=PasarDuelos(d);
                Card(r,paper,15);Punta(r.center,d==1);
            }
            Title((paginaDuelos+1)+" / "+PaginasDuelos,H-53,20,gold);
        }else{
            Title("LAS COPAS SE GUARDAN EN ESTE EQUIPO",H-50,12,paper);
        }
    }
}
