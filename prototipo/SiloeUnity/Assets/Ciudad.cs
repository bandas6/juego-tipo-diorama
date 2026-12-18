using UnityEngine;

// La posición de los rótulos se expresa en la vista 400 x 580 de Cali.blend.
public sealed partial class Tejo {
    Cali ciudad;
    bool seleccionCiudad;
    int zona;
    float entrar;
    bool directo;
    bool Alameda=>zona==1 && liga.AlamedaAbierta;
    bool Abierto(int i)=>mapaSapo?ligaSapo.Abierta(i):i==0 || (i==1 && liga.AlamedaAbierta);
    bool Disponible=>Abierto(zona);
    int ZonaPrevia=>mapaSapo && zona==2 && Abierto(1)?1:0;
    int Oponente(int paso)=>LigaSiloe.Oponente(jugador,paso,Alameda);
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
    Rect JuegoCali(int i)=>new Rect(19+i*185,MapaH+5,177,44);
    Rect PerfilCali=>new Rect(10,14,106,50);
    Rect JugarZona=>Centrar(MapaH+SelectorH+.608f*PanelCali(H),350,Mathf.Min(67,.245f*PanelCali(H)));
    Rect PieCali(int i)=>new Rect(19+i*184,H-60,178,52);

    void AbrirCiudad(){
        OcultarSolar();
        SalirLiga();
        mode=Mode.Ciudad;
        piezas.Aplicar(decorado);
        paused=false;
        seleccionCiudad=false;
        if(!Disponible)zona=ZonaPrevia;
        entrar=0;
        fondoPatio.SetActive(false);
        sonido.Reiniciar(true);
        Application.targetFrameRate=20;
        ciudad.Mostrar(MapaH/H);
    }
    void AccionCiudad(Vector2 p,bool down){
        bool atras=Input.GetKeyDown(KeyCode.Escape);
        if(atras){zona=0;entrar=0;}
        if(entrar>0){
            entrar+=Time.deltaTime;
            if(entrar>=.37f){
                ciudad.Ocultar();
                if(directo)JugarTorneo();else AbrirLiga();
                return;
            }
        }
        ciudad.Mostrar(MapaH/H,.30f*Mathf.SmoothStep(0,1,entrar/.37f),zona==1,zona==2);
        if(!down || entrar>0)return;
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
        for(int i=0;i<2;i++){
            if(!JuegoCali(i).Contains(p))continue;
            if(mapaSapo==(i==1))return;
            mapaSapo=i==1;
            if(mapaSapo)zona=ligaSapo.ultimaZona;
            else if(!Disponible)zona=ZonaPrevia;
            PlayerPrefs.SetInt(ClaveJuego,i);
            PlayerPrefs.Save();
            return;
        }
        if(PieCali(0).Contains(p)){
            ciudad.Ocultar();Patio();return;
        }
        if(PieCali(1).Contains(p)){
            if(!Disponible)zona=ZonaPrevia;
            directo=false;entrar=.001f;return;
        }
        if(JugarZona.Contains(p)){
            if(!Disponible){zona=ZonaPrevia;return;}
            directo=true;entrar=.001f;return;
        }
        int lugar=BarrioEn(p,MapaH);
        if(lugar==3){ciudad.Ocultar();Patio();}
        else if(lugar==zona && Disponible){directo=false;entrar=.001f;}
        else if(lugar>=0)zona=lugar;
    }
    void IconoCiudad(string nombre,Vector2 centro,float lado,Color tinte){
        GUI.DrawTexture(Cuadro(centro,lado),Arte(nombre),ScaleMode.ScaleToFit,true,0,tinte,0,0);
    }
    void LetreroBarrio(int i){
        bool activo=i==zona;
        Vector2 pos=rotulos[i];
        pos.y*=MapaH/Cali.Alto;
        float w=i==2?153:i==1?131:119;
        float h=activo?41:34;
        var matrix=GUI.matrix;
        if(activo)pos.y+=2*Mathf.Sin(Time.time*3);
        GUI.matrix=matrix*Matrix4x4.TRS(pos,Quaternion.Euler(0,0,-3),Vector3.one);
        Color color=activo?gold:i!=0 && Abierto(i)?red:i==3?jade:new Color32(63,33,76,255);
        if(activo){
            GUI.matrix=matrix*Matrix4x4.TRS(pos+Vector2.down*(h*.48f),Quaternion.Euler(0,0,42),Vector3.one);
            Fill(Cuadro(Vector2.zero,21),ink,3);
            Fill(Cuadro(Vector2.zero,15),gold,2);
            GUI.matrix=matrix*Matrix4x4.TRS(pos,Quaternion.Euler(0,0,-3),Vector3.one);
        }
        Card(new Rect(-w/2,-h/2,w,h),color,9);
        IconoCiudad(Abierto(i)?"copa":i==3?"casa":"llave",new Vector2(-w/2+18,0),activo?23:18,activo?ink:gold);
        Text(new Rect(-w/2+30,-h/2,w-33,h),barrios[i],i==0?19:i==2?14:15,activo?ink:paper);
        GUI.matrix=matrix;
    }
    void PintarCiudad(){
        float panel=PanelCali(H);
        float baseY=MapaH;
        // Cubrir también el borde inferior del viewport en teléfonos con recorte.
        Fill(new Rect(0,baseY-5,400,panel+SelectorH+7),ink);
        var fondo=new Color32(55,25,56,255);
        Fill(new Rect(0,baseY-7,400,panel+SelectorH+29),new Color32(243,140,51,255),23);
        Fill(new Rect(0,baseY-3,400,panel+SelectorH+29),fondo,23);
        if(entrar>0){
            Fill(new Rect(0,0,400,H),new Color(.11f,.05f,.17f,Mathf.SmoothStep(0,1,entrar/.37f)));
            return;
        }
        for(int i=0;i<4;i++)LetreroBarrio(i);
        float ancho=Mathf.Min(195,MapaH*.344f);
        Dibujo(Arte("cali"),Centrar(MapaH*.095f,ancho,ancho*130/210));
        Rect perfil=PerfilCali;
        Fill(new Rect(perfil.x,perfil.y+6,perfil.width,38),ink,19);
        Dibujo(medallas[jugador],Cuadro(new Vector2(32,perfil.center.y),48));
        Text(new Rect(57,perfil.y,55,50),"NIV. "+liga.Nivel,12,paper);
        IconoRocola();
        Fill(new Rect(15,baseY+1,370,52),ink,17);
        for(int i=0;i<2;i++){
            bool elegido=mapaSapo==(i==1);
            var opcion=JuegoCali(i);
            if(elegido)Fill(opcion,gold,14);
            var c=elegido?ink:paper;
            var centroIcono=new Vector2(opcion.x+45,opcion.center.y);
            if(i==0)IconoCiudad("disco",centroIcono,25,c);
            else{
                Dot(centroIcono,10,c);
                Dot(centroIcono,5,elegido?gold:ink);
            }
            Text(new Rect(opcion.x+56,opcion.y,95,44),i==0?"TEJO":"SAPO",17,c);
        }
        baseY+=SelectorH;
        float y=baseY+panel*.216f;
        float tam=Mathf.Min(102,panel*.37f);
        var centro=new Vector2(72,y);
        int actual=mapaSapo?RutaSapo.victorias:Ruta.victorias;
        int rondas=mapaSapo?RutaSapo.rondas:Ruta.rondas;
        if(Disponible){
            int otro=mapaSapo?LigaSapo.Oponente(jugador,zona,actual):Oponente(actual);
            Dibujo(medallas[otro],Cuadro(centro,tam));
            Text(new Rect(126,y-39,248,22),barrios[zona]+"   •   DUELO "+(actual+1)+" DE 5",14,gold);
            Text(new Rect(125,y-19,250,38),Nombres[otro],otro==10?19:otro>=4?23:26,paper);
            string detalle=Ruta.rondas>0?"RONDA "+(Ruta.rondas+1)+"    •    "+Ruta.propio+" - "+Ruta.contrario:otro>=8?Rivales.Origen[otro-6]:Rivales.Rasgo[otro];
            if(mapaSapo)detalle=rondas>0?"RONDA "+(rondas+1)+"   •   "+RutaSapo.propio+" - "+RutaSapo.contrario:
                MesasZona[zona]+"   •   "+LigaSapo.Rondas(actual)+" RONDAS";
            Text(new Rect(125,y+18,250,23),detalle,mapaSapo?12:14,paper);
        }else{
            Dot(centro,tam*.44f,ink);
            IconoCiudad("llave",centro,tam*.54f,gold);
            Text(new Rect(126,y-40,248,24),mapaSapo?"GANA EN "+barrios[zona-1]:zona==1?"GANA LA COPA DE SILOÉ":"PRÓXIMAMENTE",14,gold);
            Text(new Rect(125,y-19,250,38),barrios[zona],23,paper);
            Text(new Rect(125,y+17,250,25),mapaSapo?MesasZona[zona]:zona==1?"LA PLAZA · LUCHO":"EL MIRADOR · VICKY",13,paper);
        }
        var r=JugarZona;
        Rotulo("boton",r.center.y+1,Mathf.Min(371,panel*1.53f));
        Text(r,!Disponible?"VOLVER A "+barrios[ZonaPrevia]:rondas>0?"SEGUIR EL DUELO":actual==4?"JUGAR LA FINAL":"JUGAR EN "+barrios[zona],zona==2?17:zona==1?19:21,ink);
        for(int i=0;i<2;i++){
            var pie=PieCali(i);
            IconoCiudad(i==0?"casa":"mapa",new Vector2(pie.x+31,pie.center.y),23,gold);
            Text(new Rect(pie.x+44,pie.y,116,52),i==0?"MI PATIO":"VER RUTA",15,paper);
        }
        if(paused)PanelSonido();
    }
}
