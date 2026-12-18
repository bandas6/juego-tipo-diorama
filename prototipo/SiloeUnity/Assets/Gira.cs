using UnityEngine;

// El pasaporte presenta el propio escenario de juego desde la raya.
public sealed partial class Tejo {
    int escalaViaje=-1,rivalCasa,rondasCasa;
    MesaSapo mesaCasa;
    bool selloNuevo;
    int juegoGira;
    bool viajeTejo=>EnGira && (EnSalento || !VisitaLocal && juegoGira==0);
    int pasoCasa;
    Rect JuegoGira(int i)=>new Rect(84+i*74,17,65,48);
    float llegadaViaje;
    Pasaporte Libreta=>juegoGira==2?liga.pasaporteDomino:juegoGira==0?liga.pasaporteTejo:liga.pasaporte;
    bool EnGira=>escalaViaje>=0;
    bool EstadioSapo=>EnGira || EnCopaSapo || (retoIndividual && juegoPostal==1);
    float PieViaje=>PlazaNorte?PanelCali+SelectorH:Mathf.Clamp(H*.335f,232,292)+42;
    float AlturaViaje=>H-PieViaje;
    Rect EscalaViaje(int i)=>new Rect(13+i*126,AlturaViaje+10,120,52);
    Rect SalidaViaje=>PlazaNorte && !viendoRecuerdo?JugarZona:Centrar(H-(viendoRecuerdo?61:103),348,62);
    Rect RegresarCali=>new Rect(10,17,64,48);
    Rect SiguienteEscala=>Centrar(H*.819f,327,57);
    Rect RepetirCiudad=>new Rect(17,H*.935f-24,171,48);
    Rect VerCiudades=>new Rect(204,H*.935f-24,178,48);
    static readonly Color[] tintasGira={new Color32(12,132,101,255),new Color32(80,59,130,255),new Color32(186,46,66,255)};
    void AbrirPasaporte(int puesto=-1,int destino=-1){
        ciudad.Ocultar();
        rivalCasa=Rival;
        pasoCasa=paso;
        desdeVitrina=puesto>=0;
        juegoGira=desdeVitrina?puesto/3:juegoCali;
        modalidadCasa=modalidadMesa;
        mesaCasa=tipoMesa;
        rondasCasa=rondasSapo;
        CambiarEscala(destino>=0?destino:puesto<0?Libreta.destino:puesto%3);
    }
    void CambiarEscala(int id){
        if(id!=escalaViaje)catalogoRural=false;
        pausaRural=false;
        if(ciudad.Maqueta.gameObject.activeSelf)ciudad.Ocultar();
        paused=false;entregar=false;
        mode=Mode.Viaje;
        gestoRuta=false;
        dentroZaguan=id==escalaViaje && VisitaLocal;
        plazaCiudad=false;
        canicas=null;puertas=null;
        escalaViaje=id;
        selloNuevo=false;
        if(mesaSapo)mesaSapo.gameObject.SetActive(false);
        ReiniciarPaseo();
        lugar=EstacionesPatio.Lugar.Sapo;
        acercamiento=1;
        Rival=Pasaporte.Anfitrion(id,jugador);
        if(EnFinca){
            court.GuardarMesa();
            OcultarSolar();
            llegadaViaje=0;dentroZaguan=false;
            sonido.Reiniciar(false,4);
            Application.targetFrameRate=20;
            VistaViaje();
            return;
        }
        if(!EnSalento){
            tipoMesa=EnMauro?MesaSapo.Alameda:EnVera?MesaSapo.Siloe:LigaSapo.Mesa(id);
            rondasSapo=Pasaporte.Rondas(id);
        }
        modalidadMesa=modalidadCasa;
        if(viajeMesa)PrepararMesaDeViaje(id);
        else{
            court.GuardarMesa();
            LlenarGrada();
        }
        if(viajeTejo){
            OcultarSolar();
            piezas.Aplicar(default);
            court.Escenario(3+id);
            court.Diorama(false);
            ResetShot();
            foreach(var d in court.discs)d.gameObject.SetActive(false);
            foreach(var mecha in court.fuses)mecha.SetActive(true);
        }else if(!viajeMesa){
            piezas.EscenarioViaje(id);
            VistaPatio();
        }
        sonido.Reiniciar(false,VisitaLocal?1:id+3);
        Application.targetFrameRate=30;
        llegadaViaje=CamaraEstable || VisitaLocal?0:1;
        if(llegadaViaje==0)Application.targetFrameRate=20;
        VistaViaje();
    }
    void VistaViaje(){
        if(EnFinca && dentroZaguan){
            ciudad.Recorrer(1-PieViaje/AltoPantalla,ParadaActual,.54f);
            return;
        }
        if(CalleRuta || (VisitaLocal && dentroZaguan && llegadaViaje>.72f)){
            float puerta=CalleRuta?0:Mathf.SmoothStep(0,1,(1-llegadaViaje)/.28f);
            ciudad.Recorrer(1-PieViaje/AltoPantalla,ParadaActual,puerta);
            return;
        }
        if(ciudad.Maqueta.gameObject.activeSelf)ciudad.Ocultar();
        if(VisitaLocal && !EnSalento && court.cam.cullingMask==-1)VistaPatio();
        var cam=court.cam;
        cam.orthographic=false;
        cam.rect=new Rect(0,PieViaje/AltoPantalla,1,1-PieViaje/AltoPantalla);
        cam.aspect=400/(AlturaViaje+margenUI.y);
        float t=Mathf.SmoothStep(0,1,llegadaViaje);
        if(EnSalento){VistaSalento();return;}
        if(viajeMesa){PresentarMesa(t);return;}
        if(viajeTejo){
            var rot=Quaternion.Euler(10+5*t,-5*t,0);
            cam.fieldOfView=2*Mathf.Atan(.5f*AlturaViaje/385)*Mathf.Rad2Deg;
            cam.transform.SetPositionAndRotation(new Vector3(0,.92f+.21f*t,0)-rot*Vector3.forward*(4.51f+1.28f*t),rot);
            return;
        }
        var giro=EstacionesPatio.GiroSapo*Quaternion.Euler(6+4*t,5*t,0);
        var centro=EstacionesPatio.BaseSapo+Vector3.up*((1.50f+.28f*t)*EstacionesPatio.EscalaSapo);
        var pos=centro-giro*Vector3.forward*(EstacionesPatio.EscalaSapo*(5.39f+1.63f*t));
        cam.fieldOfView=2*Mathf.Atan(.5f*AlturaViaje/Mathf.Min(430,.985f*AlturaViaje))*Mathf.Rad2Deg;
        cam.transform.SetPositionAndRotation(pos,giro);
        float alto=35*Mathf.Tan(cam.fieldOfView*.5f*Mathf.Deg2Rad);
        fondoPatio.transform.localScale=new Vector3(alto*cam.aspect,alto,1);
        court.grada.EnPatio(giro,0,true,true);
        if(canicas!=null)VistaCanicas();
    }
    void SalirPasaporte(){
        CancelarRuta();
        if(ciudad.Maqueta.gameObject.activeSelf)ciudad.Ocultar();
        plazaCiudad=false;
        int destino=escalaViaje;
        escalaViaje=-1;
        modalidadMesa=modalidadCasa;
        court.GuardarMesa();
        paso=pasoCasa;
        Rival=rivalCasa;
        tipoMesa=mesaCasa;rondasSapo=rondasCasa;
        piezas.ElegirMesa(tipoMesa);
        if(mesaSapo)mesaSapo.gameObject.SetActive(false);
        ReiniciarPaseo();
        court.cam.rect=new Rect(0,0,1,1);
        court.cam.ResetAspect();
        if(desdeVitrina){
            int local=destino==Pasaporte.Altagracia?0:destino==Pasaporte.Caldas?1:destino==Pasaporte.Cucunuba?2:-1;
            if(destino>=Pasaporte.Total)destino=0;
            desdeVitrina=false;
            Patio();
            lugar=EstacionesPatio.Lugar.Vitrina;
            acercamiento=1;
            estante=juegoGira==2?PiezasPatio.Estante.Gira:PiezasPatio.Estante.Viajes;
            casilla=juegoGira==1?3+destino:destino;
            if(local>=0){estante=PiezasPatio.Estante.Viajes;casilla=0;}
            VistaPatio();
            if(local>=0)VerNorte(local);
        }else AbrirCiudad();
        revelar=DuracionLlegada;
    }
    void IniciarEscala(){
        selloNuevo=false;
        court.cam.rect=new Rect(0,0,1,1);
        court.cam.ResetAspect();
        if(EnFinca){AbrirPuertas(false);return;}
        if(EnVera){IniciarCanicas(false);return;}
        if(viajeMesa)JugarDomino();else if(viajeTejo)Play();else JugarSapo();
        revelar=DuracionLlegada;
    }
    void AccionViaje(Vector2 p,bool down,bool up=false){
        bool atras=Input.GetKeyDown(KeyCode.Escape);
        if((canicas!=null || puertas!=null) && GestionarPausaRural(p,down,atras))return;
        if(puertas!=null){TirarPuertas(p,down,up,atras);return;}
        if(canicas!=null){AccionCanicas(p,down,up,atras);return;}
        if(ActualizarTramo(atras))return;
        if(panelRuta!=PanelRuta.Mapa){TocarPanelRuta(p,down,atras);return;}
        if(verDuelos){TocarDuelos(p,down,atras);return;}
        if(catalogoRural && (atras || down && RegresarCali.Contains(p))){
            DejarVisita();
            panelRuta=PanelRuta.Juegos;
            return;
        }
        if(atras && VisitaLocal && dentroZaguan){dentroZaguan=false;llegadaViaje=0;VistaViaje();return;}
        if(down && RegresarCali.Contains(p) && CalleSalento && !desdeVitrina){
            IrPorCarretera(-1);return;
        }
        if(atras || down && RegresarCali.Contains(p)){
            SalirPasaporte();return;
        }
        if(llegadaViaje>0){
            llegadaViaje=Mathf.Max(0,llegadaViaje-Time.deltaTime/(VisitaLocal && dentroZaguan?1.45f:.65f));
            VistaViaje();
            if(llegadaViaje==0)Application.targetFrameRate=20;
        }
        if(GestoRuta(p,down,up,true) || !down)return;
        if(TocarPieRuta(p))return;
        if(cantidadDuelos>0 && BotonDuelos.Contains(p)){paginaDuelos=0;verDuelos=true;return;}
        if(PlazaNorte){
            if(EnVera && dentroZaguan && llegadaViaje==0 && EnsayoBolas.Contains(p)){IniciarCanicas(false,true);return;}
            if((EnVera || EnMauro || EnFinca) && llegadaViaje==0 && FichaNorte.Contains(p)){VerNorte(EnFinca?2:EnVera?1:0);return;}
            if(SalidaViaje.Contains(p)){
                if(!dentroZaguan)EntrarZaguan();
                else if(llegadaViaje==0)IniciarEscala();
            }else if(dentroZaguan && VolverCalle.Contains(p)){
                catalogoRural=false;dentroZaguan=false;llegadaViaje=0;VistaViaje();
            }
            return;
        }
        if(InsigniaViaje.Contains(p) || FichaDelViaje.Contains(p)){VerRecuerdo();return;}
        for(int i=0;i<3;i++){
            if(i==juegoGira || !JuegoGira(i).Contains(p))continue;
            juegoGira=i;
            CambiarEscala(escalaViaje);
            return;
        }
        for(int i=0;i<Pasaporte.Total;i++){
            if(!EscalaViaje(i).Contains(p))continue;
            if(i!=escalaViaje)CambiarEscala(i);
            return;
        }
        if(SalidaViaje.Contains(p))IniciarEscala();
    }
    void Sello(Vector2 pos,int id,bool ganado,float radio){
        Dot(pos,radio+2,ink);
        Dot(pos,radio,ganado?gold:uva);
        Dot(pos,radio-3,ganado?tintasGira[id]:ink);
        if(ganado)Dibujo(medallas[Rival],Cuadro(pos,radio*1.8f));
        else Text(Cuadro(pos,radio*1.7f),(id+1).ToString(),Mathf.RoundToInt(radio*.87f),paper);
    }
    void PintarViaje(){
        int id=escalaViaje;
        if(puertas!=null || canicas!=null){
            if(puertas!=null)PintarPuertas();else PintarCanicas();
            if(pausaRural)PintarPausaRural();
            return;
        }
        if(panelRuta!=PanelRuta.Mapa){PintarPanelRuta();return;}
        if(verDuelos){DuelosEnCurso();return;}
        if(recorriendo)IndicadorTramo();
        else{
            if(cantidadDuelos>0)AvisoDuelos();
            Button(RegresarCali,catalogoRural?"JUEGOS":desdeVitrina?"VITRINA":"CALI",ink,desdeVitrina || catalogoRural?11:15);
        }
        if(PlazaNorte){PintarSalento();return;}
        for(int j=0;j<3;j++)Button(JuegoGira(j),Negocio.Juegos[j],juegoGira==j?gold:ink,j==2?11:13);
        PistaRuta(Pasaporte.Posicion(id)+1);
        Card(InsigniaViaje,tintasGira[id],16);
        IconoCiudad("copa",new Vector2(324,42),23,gold);
        Text(new Rect(336,17,47,50),Libreta.Sellos+"/3",14,paper);
        Fill(new Rect(0,AlturaViaje-4,400,PieViaje+28),gold,23);
        Fill(new Rect(0,AlturaViaje,400,PieViaje+25),ink,22);
        for(int i=0;i<Pasaporte.Total;i++){
            var opcion=EscalaViaje(i);
            bool activa=i==id;
            Fill(opcion,activa?gold:uva,13);
            Text(new Rect(opcion.x,opcion.y+2,opcion.width,26),Pasaporte.Nombres[i],i==2?13:15,activa?ink:paper);
            Text(new Rect(opcion.x,opcion.y+27,opcion.width,20),Libreta.triunfos[i]==0?"SIN SELLO":"¡SELLADO!",11,activa?ink:gold);
        }
        float y=AlturaViaje+(PieViaje-72)*.5f;
        Dibujo(medallas[Rival],Cuadro(new Vector2(61,y),Mathf.Min(88,PieViaje-200)));
        Text(new Rect(108,y-39,269,23),viajeMesa?"CON "+Nombres[sillas[2]]+" • "+TalentoMesa.Nombre(id):Pasaporte.Lugares[id],14,gold);
        Text(new Rect(108,y-18,269,33),viajeMesa?"VS. "+Nombres[Rival]+" Y "+Nombres[sillas[3]]:"VS. "+Nombres[Rival],viajeMesa?12:Rival==10?18:21,paper);
        Text(new Rect(102,y+15,282,23),viajeMesa?"DOMINÓ   •   GANA UNA MANO":viajeTejo?"TEJO   •   5 RONDAS":"SAPO   •   "+MesasZona[id]+"   •   "+rondasSapo+(rondasSapo==1?" RONDA":" RONDAS"),12,paper);
        var placa=FichaDelViaje;
        Card(placa,tintasGira[id],16);
        var ver=new Rect(placa.xMax-125,placa.y+4,121,38);
        Fill(ver,gold,12);
        Text(ver,"VER PREMIO",14,ink);
        Text(new Rect(placa.x,placa.y,236,46),Libreta.jugadas[id]==0?"GANA PARA SELLAR":
            viajeMesa?Libreta.triunfos[id]+" GANADAS DE "+Libreta.jugadas[id]:"RÉCORD "+Libreta.marcas[id]+"  •  VICTORIAS "+Libreta.triunfos[id],12,paper);
        Button(SalidaViaje,"JUGAR "+Negocio.Juegos[juegoGira]+" EN "+Pasaporte.Nombres[id],gold,17);
        PintarPieRuta();
    }
    void ResultadoViaje(){
        if(EnMauro){ResultadoMauro();return;}
        if(EnSalento){ResultadoSalento();return;}
        int id=escalaViaje;
        bool gana=points[0]>points[1];
        float y=H*.661f;
        if(viajeTejo){
            var recibo=Centrar(y-80,344,34);
            Card(recibo,ink,13);
            Text(recibo,Recibo+"  •  +"+premio.xp+" XP",14,gold);
        }
        Card(Centrar(y,352,117),ink,20);
        Sello(new Vector2(72,y),id,Libreta.triunfos[id]>0,33);
        Text(new Rect(108,y-45,249,28),Pasaporte.Nombres[id]+" • "+Libreta.Sellos+"/3",15,paper);
        Text(new Rect(108,y-18,249,33),selloNuevo?"¡NUEVO SELLO!":gana?"¡GANASTE!":points[0]==points[1]?"EMPATE":"GANÓ EL RIVAL",19,gold);
        Text(new Rect(108,y+15,249,29),selloNuevo?"VER "+Miniaturas[IdRecuerdo]+" EN 3D":"RÉCORD  "+Libreta.marcas[id],selloNuevo?13:15,paper);
        BotonesViaje();
    }
    void BotonesViaje(){
        int id=escalaViaje;
        Button(SiguienteEscala,id==Pasaporte.Total-1?(desdeVitrina?"VOLVER A VITRINA":"VOLVER A CALI"):"IR A "+Pasaporte.Nombres[id+1],gold,18);
        Button(RepetirCiudad,"REVANCHA",jade,15);
        Button(VerCiudades,"PASAPORTE",uva,15);
    }
    void AccionResultadoViaje(Vector2 p,bool down){
        if(PlazaNorte){
            if(EnMauro && down && Local.victoriasMauro>0 && RegaloMauro.Contains(p)){VerNorte(0);return;}
            if(Input.GetKeyDown(KeyCode.Escape) || down && VerCiudades.Contains(p))CambiarEscala(escalaViaje);
            else if(down && RepetirCiudad.Contains(p))IniciarEscala();
            else if(down && SiguienteEscala.Contains(p))MoverRuta(Pasaporte.Posicion(escalaViaje)+1);
            return;
        }
        if(Input.GetKeyDown(KeyCode.Escape) || down && VerCiudades.Contains(p)){CambiarEscala(escalaViaje);return;}
        if(!down)return;
        if(selloNuevo && PremioDelViaje.Contains(p)){VerRecuerdo();return;}
        if(RepetirCiudad.Contains(p))IniciarEscala();
        else if(SiguienteEscala.Contains(p)){
            if(escalaViaje+1==Pasaporte.Total)SalirPasaporte();else CambiarEscala(escalaViaje+1);
        }
    }
}
