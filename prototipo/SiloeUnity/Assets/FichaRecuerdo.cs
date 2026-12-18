using UnityEngine;

// Se amplía la misma miniatura que se exhibe en Mi Patio. No se crea una
// segunda cámara y el gesto nunca modifica el estante ni el pasaporte.
public sealed partial class Tejo {
    const int CapaRecuerdo=20;
    bool viendoRecuerdo,girandoRecuerdo;
    float anguloRecuerdo,dedoRecuerdo;
    MeshFilter recuerdoGrande;
    Rect marcoPrevio;
    float altoPrevio,aspectoPrevio;
    bool ortograficaPrevia;
    int mascaraPrevia;
    Color fondoPrevio;
    Rect InsigniaViaje=>new Rect(307,17,79,48);
    Rect FichaDelViaje=>Centrar(AlturaViaje-32,364,46);
    Rect PremioDelViaje=>Centrar(H*(viajeMesa?.653f:.661f),350,viajeMesa?135:117);
    int IdRecuerdo=>piezaNorte>=0?9+piezaNorte:3*juegoGira+escalaViaje;
    void VerRecuerdo(){
        if(viendoRecuerdo || (!EnGira && piezaNorte<0))return;
        var cam=court.cam;
        marcoPrevio=cam.rect;aspectoPrevio=cam.aspect;
        ortograficaPrevia=cam.orthographic;altoPrevio=cam.orthographicSize;
        mascaraPrevia=cam.cullingMask;fondoPrevio=cam.backgroundColor;
        if(!recuerdoGrande){
            var obj=new GameObject("Recuerdo de la gira"){layer=CapaRecuerdo};
            obj.transform.SetParent(cam.transform,false);
            recuerdoGrande=obj.AddComponent<MeshFilter>();
            var render=obj.AddComponent<MeshRenderer>();
            render.sharedMaterial=piezas.domino.GetComponent<MeshRenderer>().sharedMaterial;
            render.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            render.receiveShadows=false;
        }
        recuerdoGrande.sharedMesh=piezas.Recuerdo(IdRecuerdo);
        recuerdoGrande.gameObject.SetActive(true);
        viendoRecuerdo=true;
        girandoRecuerdo=false;
        anguloRecuerdo=-18;
        MostrarRecuerdo();
    }
    void MostrarRecuerdo(){
        var cam=court.cam;
        cam.rect=new Rect(0,0,1,1);
        cam.cullingMask=1<<CapaRecuerdo;
        cam.orthographic=true;
        cam.orthographicSize=H*.005f;
        cam.aspect=400/H;
        cam.backgroundColor=Color.Lerp(ink,piezaNorte>=0?(piezaNorte==0?jade:uva):tintasGira[escalaViaje],.39f);
        var m=recuerdoGrande.transform;
        var b=recuerdoGrande.sharedMesh.bounds;
        float escala=Mathf.Min(2.63f,H*(piezaNorte>=0?.0037f:.00294f))/Mathf.Max(.001f,b.size.magnitude);
        m.localScale=Vector3.one*escala;
        m.localRotation=Quaternion.Euler(-14,0,0)*Quaternion.Euler(0,anguloRecuerdo,0);
        m.localPosition=new Vector3(0,H*(piezaNorte>=0?.00156f:.00184f),6)-m.localRotation*b.center*escala;
    }
    void CerrarRecuerdo(){
        viendoRecuerdo=girandoRecuerdo=false;
        piezaNorte=-1;
        recuerdoGrande.gameObject.SetActive(false);
        var cam=court.cam;
        cam.backgroundColor=fondoPrevio;
        cam.rect=marcoPrevio;cam.aspect=aspectoPrevio;
        cam.cullingMask=mascaraPrevia;
        cam.orthographic=ortograficaPrevia;cam.orthographicSize=altoPrevio;
        if(mode==Mode.Viaje)VistaViaje();
    }
    void AccionRecuerdo(Vector2 p,bool down,bool held,bool up){
        if(Input.GetKeyDown(KeyCode.Escape) || down && Volver.Contains(p)){CerrarRecuerdo();return;}
        if(down && piezaNorte>=0 && TocarRecuerdoNorte(p))return;
        if(down && piezaNorte<0 && SalidaViaje.Contains(p)){
            CerrarRecuerdo();
            if(mode==Mode.Viaje)IniciarEscala();
            return;
        }
        if(down){
            girandoRecuerdo=p.y>H*.15f && p.y<H*.54f;
            dedoRecuerdo=p.x;
        }
        if(!held || up || Input.touchCount>1 || Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)girandoRecuerdo=false;
        if(!girandoRecuerdo)return;
        anguloRecuerdo=Mathf.Repeat(anguloRecuerdo-(p.x-dedoRecuerdo)*1.35f,360);
        dedoRecuerdo=p.x;
        MostrarRecuerdo();
    }
    void FichaRecuerdo(){
        if(piezaNorte>=0){PintarRecuerdoNorte();return;}
        int id=escalaViaje;
        bool ganado=Libreta.triunfos[id]>0;
        Banderas(-34);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Text(new Rect(79,23,308,46),Pasaporte.Nombres[id]+" • "+Negocio.Juegos[juegoGira],19,gold,true);
        Title(Miniaturas[IdRecuerdo],H*.141f,22,paper);
        Title("DESLIZA PARA GIRAR",H*.471f,12,paper);
        var estado=Centrar(H*.533f,333,40);
        Card(estado,ganado?gold:uva,17);
        Text(estado,ganado?"EN TU VITRINA • "+Libreta.triunfos[id]+(Libreta.triunfos[id]==1?" VICTORIA":" VICTORIAS"):
            viajeMesa?"GANA LA MANO PARA CONSEGUIRLO":"GANA EL DUELO PARA CONSEGUIRLO",14,ganado?ink:paper);
        float y=H*.68f;
        Card(Centrar(y,356,Mathf.Min(H*.18f,135)),ink,18);
        Dibujo(medallas[Rival],Cuadro(new Vector2(74,y),85));
        Text(new Rect(119,y-44,247,26),Nombres[Rival],Rival==10?16:18,gold);
        Text(new Rect(119,y-17,247,26),Rivales.Rasgo[Rival]+" • "+TalentoMesa.Nombre(id),12,paper);
        string dato=viajeTejo?Rivales.Pista[Rival]:viajeMesa?TalentoMesa.Pista(Rival,2):
            id==0?"La boca central da 50":id==1?"Las bocas laterales dan 80":"La boca superior da 80";
        Text(new Rect(118,y+14,250,27),dato,12,paper);
        string detalle=viajeMesa?"TU SOCIO • "+Nombres[sillas[2]]:Pasaporte.Lugares[id];
        Title(detalle,(y+Mathf.Min(H*.09f,67.5f)+SalidaViaje.y)*.5f,14,gold);
        Button(SalidaViaje,mode==Mode.Viaje?"JUGAR EN "+Pasaporte.Nombres[id]:"VOLVER AL RESULTADO",gold,18);
    }
}
