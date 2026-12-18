using UnityEngine;

// La posición de los rótulos se expresa en la vista 400 x 580 de Cali.blend.
public sealed partial class Tejo {
    Cali ciudad;
    bool seleccionCiudad;
    int zona;
    float entrar,revelar;
    int destinoCali;
    const float DuracionSalida=.83f,DuracionRegreso=.54f,DuracionLlegada=.20f;
    void Viajar(int destino,bool jugar=false){
        destinoCali=destino;
        directo=jugar;
        entrar=CamaraEstable?1:.001f;
        Application.targetFrameRate=30;
    }
    bool directo;
    bool Alameda=>zona==1 && liga.AlamedaAbierta;
    bool Mirador=>zona==2 && liga.Abierta(2);
    bool Abierto(int i)=>mapaDomino?LigaMesa.Abierta(i):mapaSapo?ligaSapo.Abierta(i):liga.Abierta(i);
    bool Disponible=>Abierto(zona);
    int ZonaPrevia=>zona==2 && Abierto(1)?1:0;
    int Oponente(int paso)=>LigaSiloe.Oponente(jugador,paso,zona);
    static readonly string[] barrios={"SILOÉ","ALAMEDA","SAN ANTONIO","MI PATIO"};
    static readonly Rect[] sitios={
        new Rect(8,370,179,187),new Rect(209,243,172,172),
        new Rect(16,121,175,162),new Rect(226,421,159,142)
    };
    static readonly Vector2[] rotulos={
        new Vector2(95,531),new Vector2(293,381),new Vector2(103,256),new Vector2(308,538)
    };
    public static int BarrioEn(Vector2 p,float alto){
        p.y*=Cali.Alto/alto;
        for(int i=0;i<sitios.Length;i++)if(sitios[i].Contains(p))return i;
        return -1;
    }
    static float PanelCali(float h)=>Mathf.Clamp(.326f*h,222,292);
    const float SelectorH=54;
    float MapaH=>H-PanelCali(H)-SelectorH;
    float ProporcionMapa=>(MapaH+margenUI.y)/AltoPantalla;
    Rect JuegoCali(int i)=>new Rect(19+i*121,MapaH+5,120,44);
    Rect PerfilCali=>new Rect(10,14,106,50);
    Rect JugarZona{
        get{
            float panel=PanelCali(H);
            float alto=Mathf.Min(67,.245f*panel);
            float centro=Mathf.Min(MapaH+SelectorH+.608f*panel,PieCali(2).y-7-alto*.5f);
            return Centrar(centro,350,alto);
        }
    }
    Rect PieCali(int i)=>new Rect(10+(i==0?0:i==1?2:1)*128,H-60,122,52);

    void AbrirCiudad(){
        BuscarDuelos();
        bool volver=mode==Mode.Liga || mode==Mode.Patio || mode==Mode.Sapo || mode==Mode.Domino || enLiga;
        destinoCali=mode==Mode.Patio?3:zona;
        OcultarSolar();
        SalirLiga();
        mode=Mode.Ciudad;
        piezas.Aplicar(decorado);
        paused=false;
        seleccionCiudad=false;
        if(!Disponible)zona=ZonaPrevia;
        volver&=!CamaraEstable;
        entrar=volver?-1:0;
        revelar=0;
        fondoPatio.SetActive(false);
        sonido.Reiniciar(true);
        Application.targetFrameRate=volver?30:20;
        if(volver)ciudad.Viajar(ProporcionMapa,AltoPantalla,destinoCali,1);
        else ciudad.Mostrar(ProporcionMapa);
    }
    void AccionCiudad(Vector2 p,bool down){
        bool atras=Input.GetKeyDown(KeyCode.Escape);
        if(entrar!=0){
            if(atras && entrar>0)entrar=-entrar;
            if(entrar<0){
                entrar=Mathf.Min(0,entrar+Time.unscaledDeltaTime/DuracionRegreso);
                if(entrar==0)Application.targetFrameRate=20;
            }else{
                entrar=down?1:Mathf.Min(1,entrar+Time.unscaledDeltaTime/DuracionSalida);
                if(entrar>=1){
                    ciudad.Ocultar();
                    entrar=0;
                    if(destinoCali==3)Patio();
                    else if(directo)JugarTorneo();
                    else AbrirLiga();
                    revelar=DuracionLlegada;
                    return;
                }
            }
            ciudad.Viajar(ProporcionMapa,AltoPantalla,destinoCali,Mathf.Abs(entrar));
            return;
        }
        if(verDuelos){TocarDuelos(p,down,atras);return;}
        if(down && cantidadDuelos>0 && BotonDuelos.Contains(p)){paginaDuelos=0;verDuelos=true;return;}
        if(atras)zona=0;
        ciudad.Mostrar(ProporcionMapa);
        if(!down)return;
        if(PerfilCali.Contains(p)){
            seleccionCiudad=true;
            ciudad.Ocultar();
            court.cam.cullingMask=0;
            fichaVista=jugador;
            mode=Mode.Seleccion;
            cambio=Time.time;
            return;
        }
        if(BotonRocola.Contains(p)){
            paused=true;
            sonido.Pausar(true);
            return;
        }
        for(int i=0;i<3;i++){
            if(!JuegoCali(i).Contains(p))continue;
            if(juegoCali==i)return;
            juegoCali=i;
            zona=UltimaCali;
            DatosLocales.SetInt(ClaveJuego,i);
            DatosLocales.Save();
            return;
        }
        if(PieCali(2).Contains(p)){AbrirPasaporte();return;}
        if(PieCali(0).Contains(p)){
            Viajar(3);return;
        }
        if(PieCali(1).Contains(p)){
            if(!Disponible)zona=ZonaPrevia;
            Viajar(zona);return;
        }
        if(JugarZona.Contains(p)){
            if(!Disponible){zona=ZonaPrevia;return;}
            Viajar(zona,true);return;
        }
        int lugar=BarrioEn(p+margenUI,MapaH+margenUI.y);
        if(lugar==3){Viajar(3);}
        else if(lugar==zona && Disponible){Viajar(zona);}
        else if(lugar>=0)zona=lugar;
    }
    void IconoCiudad(string nombre,Vector2 centro,float lado,Color tinte){
        GUI.DrawTexture(Cuadro(centro,lado),Arte(nombre),ScaleMode.ScaleToFit,true,0,tinte,0,0);
    }
    void LetreroBarrio(int i){
        bool activo=i==zona;
        Vector2 pos=rotulos[i];
        pos.y=Mathf.Min(pos.y*(MapaH+margenUI.y)/Cali.Alto-margenUI.y,MapaH-37);
        float w=i==2?153:i==1?131:119;
        float h=activo?41:34;
        var matrix=GUI.matrix;
        if(activo)pos.y+=2*Mathf.Sin(Time.time*3);
        // Mantener las coordenadas locales dentro del recorte de IMGUI.
        var inclinacion=matrix*Matrix4x4.TRS(pos,Quaternion.Euler(0,0,-3),Vector3.one)*Matrix4x4.Translate(-pos);
        GUI.matrix=inclinacion;
        Color color=activo?gold:i!=0 && Abierto(i)?red:i==3?jade:new Color32(63,33,76,255);
        if(activo){
            Vector2 punta=pos+Vector2.down*(h*.48f);
            GUI.matrix=matrix*Matrix4x4.TRS(punta,Quaternion.Euler(0,0,42),Vector3.one)*Matrix4x4.Translate(-punta);
            Fill(Cuadro(punta,21),ink,3);
            Fill(Cuadro(punta,15),gold,2);
            GUI.matrix=inclinacion;
        }
        Card(new Rect(pos.x-w/2,pos.y-h/2,w,h),color,9);
        IconoCiudad(Abierto(i)?"copa":i==3?"casa":"llave",new Vector2(pos.x-w/2+18,pos.y),activo?23:18,activo?ink:gold);
        Text(new Rect(pos.x-w/2+30,pos.y-h/2,w-33,h),barrios[i],i==0?19:i==2?14:15,activo?ink:paper);
        GUI.matrix=matrix;
    }
    void PintarCiudad(){
        if(verDuelos){DuelosEnCurso();return;}
        if(entrar!=0){
            float t=Mathf.Abs(entrar);
            float pie=H*(1-court.cam.rect.height);
            if(pie>0)Fill(new Rect(0,H-pie-1,400,pie+2),ink);
            float yViaje=H-Mathf.Max(pie*.54f,78);
            Card(Centrar(yViaje,212,47),ink,17);
            Title(barrios[destinoCali],yViaje,21,gold);
            Fundir(Mathf.SmoothStep(0,1,(t-.72f)/.28f));
            return;
        }
        float panel=PanelCali(H);
        float baseY=MapaH;
        // Cubrir también el borde inferior del viewport en teléfonos con recorte.
        Fill(new Rect(0,baseY-5,400,panel+SelectorH+7),ink);
        var fondo=new Color32(55,25,56,255);
        Fill(new Rect(0,baseY-7,400,panel+SelectorH+29),new Color32(243,140,51,255),23);
        Fill(new Rect(0,baseY-3,400,panel+SelectorH+29),fondo,23);
        for(int i=0;i<4;i++)LetreroBarrio(i);
        bool hay=cantidadDuelos>0;
        float ancho=Mathf.Min(hay?137:195,MapaH*.344f);
        var logo=Centrar(MapaH*.095f,ancho,ancho*130/210);
        if(hay){logo.x-=12;AvisoDuelos();}
        Dibujo(Arte("cali"),logo);
        Rect perfil=PerfilCali;
        Fill(new Rect(perfil.x,perfil.y+6,perfil.width,38),ink,19);
        Dibujo(medallas[jugador],Cuadro(new Vector2(32,perfil.center.y),48));
        Text(new Rect(57,perfil.y,55,50),"NIV. "+liga.Nivel,12,paper);
        IconoRocola();
        Fill(new Rect(15,baseY+1,370,52),ink,17);
        for(int i=0;i<3;i++){
            bool elegido=juegoCali==i;
            var opcion=JuegoCali(i);
            if(elegido)Fill(opcion,gold,14);
            var c=elegido?ink:paper;
            var centroIcono=new Vector2(opcion.x+(i==2?18:24),opcion.center.y);
            if(i==0)IconoCiudad("disco",centroIcono,25,c);
            else if(i==2)DibujarFicha(new Domino.Ficha(2,3),centroIcono,13,true,paper);
            else{
                Dot(centroIcono,10,c);
                Dot(centroIcono,5,elegido?gold:ink);
            }
            Text(new Rect(opcion.x+30,opcion.y,86,44),Negocio.Juegos[i],i==2?14:16,c);
        }
        baseY+=SelectorH;
        float y=baseY+panel*.216f;
        float tam=Mathf.Min(102,panel*.37f);
        var centro=new Vector2(72,y);
        int actual=DuelosCali;
        int rondas=mapaDomino?(SeguirMesa?1:0):mapaSapo?RutaSapo.rondas:Ruta.rondas;
        bool continuar=mapaDomino?SeguirMesa:mapaSapo?RutaSapo.EnCurso:Ruta.rondas>0 || Ruta.FaltaRival;
        if(mapaDomino && Disponible)MostrarParejaMapa(y,tam);
        else if(Disponible){
            int otro=mapaSapo?LigaSapo.Oponente(jugador,zona,actual):Oponente(actual);
            Dibujo(medallas[otro],Cuadro(centro,tam));
            Text(new Rect(126,y-39,248,22),barrios[zona]+"   •   DUELO "+(actual+1)+" DE 5",14,gold);
            Text(new Rect(125,y-19,250,38),Nombres[otro],otro==10?19:otro>=4?23:26,paper);
            string detalle=Ruta.FaltaRival?Ruta.Avance:Ruta.rondas>0?"RONDA "+(Ruta.rondas+1)+"    •    "+Ruta.propio+" - "+Ruta.contrario:otro>=8 && otro<11?Rivales.Origen[otro-6]:Rivales.Rasgo[otro];
            if(mapaSapo)detalle=RutaSapo.Jugadas>0?RutaSapo.Avance:rondas>0?"RONDA "+(rondas+1)+"   •   "+RutaSapo.propio+" - "+RutaSapo.contrario:
                MesasZona[zona]+"   •   "+LigaSapo.Rondas(actual)+" RONDAS";
            Text(new Rect(125,y+18,250,23),detalle,mapaSapo?12:14,paper);
        }else{
            Dot(centro,tam*.44f,ink);
            IconoCiudad("llave",centro,tam*.54f,gold);
            Text(new Rect(126,y-40,248,24),mapaSapo?"GANA EN "+barrios[zona-1]:zona==1?"GANA LA COPA DE SILOÉ":"GANA LA COPA DE ALAMEDA",14,gold);
            Text(new Rect(125,y-19,250,38),barrios[zona],23,paper);
            Text(new Rect(125,y+17,250,25),mapaDomino?"DOMINÓ • PAÑO "+telas[zona+1]:mapaSapo?MesasZona[zona]:zona==1?"LA PLAZA · LUCHO":"EL MIRADOR · VICKY",13,paper);
        }
        var r=JugarZona;
        // La textura incluye sombra y margen transparente. Encajarla entre
        // el retrato y el acceso a Viajar incluso con 600 puntos de alto.
        Dibujo(Arte("boton"),Centrar(r.center.y+1,Mathf.Min(371,panel*1.53f),r.height*1.38f));
        Text(r,!Disponible?"VOLVER A "+barrios[ZonaPrevia]:continuar?"SEGUIR EL DUELO":actual==4?"JUGAR LA FINAL":"JUGAR EN "+barrios[zona],zona==2?17:zona==1?19:21,ink);
        for(int i=0;i<3;i++){
            var pie=PieCali(i);
            if(i==2)Fill(new Rect(pie.x,pie.y+4,pie.width,43),jade,14);
            IconoCiudad(i==0?"casa":i==1?"mapa":"copa",new Vector2(pie.x+17,pie.center.y),22,gold);
            Text(new Rect(pie.x+27,pie.y,92,52),i==0?"MI PATIO":i==1?"VER RUTA":"VIAJAR",14,paper);
        }
        if(paused)PanelSonido();
    }
}
