using UnityEngine;

// El pasaporte presenta el propio escenario de juego desde la raya.
public sealed partial class Tejo {
    int escalaViaje=-1,rivalCasa,rondasCasa;
    MesaSapo mesaCasa;
    bool selloNuevo;
    float llegadaViaje;
    Pasaporte Libreta=>liga.pasaporte;
    bool EnGira=>escalaViaje>=0;
    bool EstadioSapo=>EnGira || EnCopaSapo;
    float PieViaje=>Mathf.Clamp(H*.335f,232,292);
    float AlturaViaje=>H-PieViaje;
    Rect EscalaViaje(int i)=>new Rect(13+i*126,AlturaViaje+10,120,52);
    Rect SalidaViaje=>Centrar(H-61,348,62);
    Rect RegresarCali=>new Rect(13,17,83,50);
    Rect SiguienteEscala=>Centrar(H*.819f,327,57);
    Rect RepetirCiudad=>new Rect(17,H*.935f-24,171,48);
    Rect VerCiudades=>new Rect(204,H*.935f-24,178,48);
    static readonly Color[] tintasGira={new Color32(12,132,101,255),new Color32(80,59,130,255),new Color32(186,46,66,255)};
    void AbrirPasaporte(){
        ciudad.Ocultar();
        rivalCasa=Rival;
        mesaCasa=tipoMesa;
        rondasCasa=rondasSapo;
        CambiarEscala(Libreta.destino);
    }
    void CambiarEscala(int id){
        paused=false;entregar=false;
        mode=Mode.Viaje;
        escalaViaje=id;
        selloNuevo=false;
        if(mesaSapo)mesaSapo.gameObject.SetActive(false);
        ReiniciarPaseo();
        lugar=EstacionesPatio.Lugar.Sapo;
        acercamiento=1;
        Rival=Pasaporte.Anfitrion(id,jugador);
        tipoMesa=LigaSapo.Mesa(id);
        rondasSapo=Pasaporte.Rondas(id);
        piezas.EscenarioViaje(id);
        court.grada.EnCancha(jugador,Rival,liga.Nivel,Pasaporte.Dificultad[id],id==1,id==2);
        court.grada.Reposo();
        VistaPatio();
        sonido.Reiniciar(false,id+3);
        Application.targetFrameRate=30;
        llegadaViaje=1;
        VistaViaje();
    }
    void VistaViaje(){
        var cam=court.cam;
        cam.orthographic=false;
        cam.rect=new Rect(0,PieViaje/H,1,AlturaViaje/H);
        cam.aspect=400/AlturaViaje;
        float t=Mathf.SmoothStep(0,1,llegadaViaje);
        var giro=EstacionesPatio.GiroSapo*Quaternion.Euler(6+4*t,5*t,0);
        var centro=EstacionesPatio.BaseSapo+Vector3.up*((1.50f+.28f*t)*EstacionesPatio.EscalaSapo);
        var pos=centro-giro*Vector3.forward*(EstacionesPatio.EscalaSapo*(5.39f+1.63f*t));
        cam.fieldOfView=2*Mathf.Atan(.5f*AlturaViaje/Mathf.Min(430,.985f*AlturaViaje))*Mathf.Rad2Deg;
        cam.transform.SetPositionAndRotation(pos,giro);
        float alto=35*Mathf.Tan(cam.fieldOfView*.5f*Mathf.Deg2Rad);
        fondoPatio.transform.localScale=new Vector3(alto*cam.aspect,alto,1);
        court.grada.EnPatio(giro,0,true,true);
    }
    void SalirPasaporte(){
        escalaViaje=-1;
        Rival=rivalCasa;
        tipoMesa=mesaCasa;rondasSapo=rondasCasa;
        piezas.ElegirMesa(tipoMesa);
        if(mesaSapo)mesaSapo.gameObject.SetActive(false);
        ReiniciarPaseo();
        court.cam.rect=new Rect(0,0,1,1);
        court.cam.ResetAspect();
        AbrirCiudad();
        revelar=DuracionLlegada;
    }
    void IniciarEscala(){
        selloNuevo=false;
        court.cam.rect=new Rect(0,0,1,1);
        court.cam.ResetAspect();
        JugarSapo();
        revelar=DuracionLlegada;
    }
    void AccionViaje(Vector2 p,bool down){
        if(Input.GetKeyDown(KeyCode.Escape) || down && RegresarCali.Contains(p)){
            SalirPasaporte();return;
        }
        if(llegadaViaje>0){
            llegadaViaje=Mathf.Max(0,llegadaViaje-Time.deltaTime/.65f);
            VistaViaje();
            if(llegadaViaje==0)Application.targetFrameRate=20;
        }
        if(!down)return;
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
        if(ganado)Dibujo(medallas[Pasaporte.Anfitrion(id,-1)],Cuadro(pos,radio*1.8f));
        else Text(Cuadro(pos,radio*1.7f),(id+1).ToString(),Mathf.RoundToInt(radio*.87f),paper);
    }
    void PintarViaje(){
        int id=escalaViaje;
        Button(RegresarCali,"CALI",ink,16);
        var r=Centrar(42,186,50);
        Card(r,ink,18);Text(r,"PASAPORTE",20,gold);
        Card(new Rect(306,17,80,50),tintasGira[id],16);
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
        float y=AlturaViaje+(PieViaje-30)*.5f;
        Dibujo(medallas[Rival],Cuadro(new Vector2(61,y),Mathf.Min(88,PieViaje-158)));
        Text(new Rect(108,y-39,269,23),Pasaporte.Lugares[id],14,gold);
        Text(new Rect(108,y-18,269,33),"VS. "+Nombres[Rival],Rival==10?18:21,paper);
        Text(new Rect(102,y+15,282,23),"SAPO   •   "+MesasZona[id]+"   •   "+rondasSapo+(rondasSapo==1?" RONDA":" RONDAS"),12,paper);
        var placa=Centrar(AlturaViaje-26,290,34);
        Card(placa,tintasGira[id],16);
        Text(placa,Libreta.jugadas[id]==0?"GANA EL DUELO PARA SELLAR":"RÉCORD "+Libreta.marcas[id]+"  •  VICTORIAS "+Libreta.triunfos[id],14,paper);
        Button(SalidaViaje,"JUGAR EN "+Pasaporte.Nombres[id],gold,19);
    }
    void ResultadoViaje(){
        int id=escalaViaje;
        bool gana=points[0]>points[1];
        float y=H*.661f;
        Card(Centrar(y,352,117),ink,20);
        Sello(new Vector2(72,y),id,Libreta.triunfos[id]>0,33);
        Text(new Rect(108,y-45,249,28),Pasaporte.Nombres[id]+" • "+Libreta.Sellos+"/3",15,paper);
        Text(new Rect(108,y-18,249,33),selloNuevo?"¡NUEVO SELLO!":gana?"¡GANASTE!":points[0]==points[1]?"EMPATE":"GANÓ EL RIVAL",19,gold);
        Text(new Rect(108,y+15,249,29),"RÉCORD  "+Libreta.marcas[id],15,paper);
        Button(SiguienteEscala,id==Pasaporte.Total-1?"VOLVER A CALI":"IR A "+Pasaporte.Nombres[id+1],gold,18);
        Button(RepetirCiudad,"REVANCHA",jade,15);
        Button(VerCiudades,"PASAPORTE",uva,15);
    }
    void AccionResultadoViaje(Vector2 p,bool down){
        if(Input.GetKeyDown(KeyCode.Escape) || down && VerCiudades.Contains(p)){CambiarEscala(escalaViaje);return;}
        if(!down)return;
        if(RepetirCiudad.Contains(p))IniciarEscala();
        else if(SiguienteEscala.Contains(p)){
            if(escalaViaje+1==Pasaporte.Total)SalirPasaporte();else CambiarEscala(escalaViaje+1);
        }
    }
}
