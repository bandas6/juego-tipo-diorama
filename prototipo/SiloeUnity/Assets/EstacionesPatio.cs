using UnityEngine;

// Coordenadas de D · 01 en Blender. La vista de cada mueble y la selección
// comparten el mismo espacio 3D incluso cuando el jugador gira el patio.
public static class EstacionesPatio {
    public const int Capa=28,Anexos=21;
    public enum Lugar { Patio, Tejo, Sapo, Domino, Vitrina, Billar, Parques, Jugos, Tarima }
    static readonly Vector3 caja=new Vector3(-1.23f,.67f,.446f);
    public static readonly Vector3 BaseSapo=new Vector3(2.283f,.046f,.661f);
    public static readonly Quaternion GiroSapo=Quaternion.Euler(0,.128f*Mathf.Rad2Deg,0);
    public const float EscalaSapo=1.12f;
    static readonly Vector3 mesa=new Vector3(BaseSapo.x,1.22f,BaseSapo.z);
    static readonly Bounds bocin=new Bounds(caja,new Vector3(2.37f,1.95f,1.97f));
    static readonly Bounds carril=new Bounds(new Vector3(-1.23f,.17f,-1.364f),new Vector3(2.43f,.44f,5.89f));
    static readonly Bounds sapo=new Bounds(mesa,new Vector3(2.30f,2.51f,1.95f));
    public const int Exhibicion=27;
    public static readonly Vector3 Tablero=new Vector3(2.30f,.97f,-3.57f);
    public static readonly Vector3 Repisa=new Vector3(.407f,.89f,1.75f);
    static readonly Bounds parcela=new Bounds(Tablero-Vector3.up*.28f,new Vector3(3.19f,1.36f,1.85f));
    public static readonly Vector3 Barra=new Vector3(-5.39f,1.25f,-.86f);
    public static readonly Vector3 Escenario=new Vector3(5.39f,1.65f,.03f);
    static readonly Bounds jugos=new Bounds(new Vector3(-5.39f,1.2f,0),new Vector3(2.72f,2.4f,5.48f));
    static readonly Bounds tarima=new Bounds(Escenario,new Vector3(2.72f,3.27f,5.48f));
    static readonly Bounds estante=new Bounds(Repisa,new Vector3(3.15f,1.68f,.49f));
    public static void SobreMesa(Camera cam){
        cam.transform.SetPositionAndRotation(Tablero+Vector3.up*5,Quaternion.Euler(90,0,0));
        cam.orthographic=true;
        cam.orthographicSize=.68f;
        cam.cullingMask=1<<Capa;
    }
    public static Lugar Tocar(Ray dedo,int nivel=0){
        if(bocin.IntersectRay(dedo) || carril.IntersectRay(dedo))return Lugar.Tejo;
        if(sapo.IntersectRay(dedo))return Lugar.Sapo;
        if(parcela.IntersectRay(dedo))return Lugar.Domino;
        if(estante.IntersectRay(dedo))return Lugar.Vitrina;
        if(nivel>0 && jugos.IntersectRay(dedo))return Lugar.Jugos;
        if(nivel>1 && tarima.IntersectRay(dedo))return Lugar.Tarima;
        return Lugar.Patio;
    }
    public static void Encuadrar(Camera cam,Lugar sitio,float avance,float giro,float giroDetalle,bool taller=false,int nivel=0,bool visita=false,float topeMetas=0){
        bool vitrina=sitio==Lugar.Vitrina,domino=sitio==Lugar.Domino || sitio==Lugar.Parques || sitio==Lugar.Billar;
        bool anexo=sitio==Lugar.Jugos || sitio==Lugar.Tarima;
        cam.cullingMask=anexo && avance>=1?1<<Anexos:
            (1<<Exhibicion) | (vitrina && avance>=1?0:(1<<Capa)|(1<<Anexos));
        cam.orthographic=true;
        bool esTejo=sitio==Lugar.Tejo,barra=sitio==Lugar.Jugos,baile=sitio==Lugar.Tarima;
        float f=Mathf.SmoothStep(0,1,avance);
        var origen=Quaternion.Euler(0,giro,0)*new Vector3(4.25f,17.38f,-19);
        var inicial=Quaternion.LookRotation(-origen);
        var detalle=barra || baile?Quaternion.Euler(barra?19:14,giroDetalle,0):vitrina?Quaternion.Euler(5,0,0):domino?Quaternion.Euler(visita?72:Mathf.Lerp(52,62,Mathf.InverseLerp(640,854,400/cam.aspect)),giroDetalle,0):Quaternion.Euler(esTejo?37:40,(esTejo?0:7.334f)+giroDetalle,0);
        var rot=Quaternion.Slerp(inicial,detalle,f);
        // Compensar el aumento de la diagonal al girar y respetar el panel del taller.
        float alto=400/cam.aspect;
        float espacio=taller?alto-Mathf.Clamp(alto*.40f,254,342)-143:alto*.47f;
        float ancho=Mathf.Max(12.02f+.057f*Mathf.Abs(giro),400*11.3f/Mathf.Max(espacio,160));
        if(nivel>0){
            ancho=Mathf.Max(ancho,(nivel==1?14.38f:16.91f)+.037f*Mathf.Abs(giro));
        }
        float cerca=barra || baile?Mathf.Max(3.85f,400*4.4f/(alto*.55f)):vitrina?3.59f:sitio==Lugar.Billar?4.14f:sitio==Lugar.Parques?2.62f:domino?3.78f:esTejo?5.25f:2.73f;
        // Las mesas de visita se ven desde arriba para distinguir las piezas.
        // Dejar margen al girar el tablero y alinear el mueble con la franja libre.
        if(visita){
            if(sitio==Lugar.Billar)cerca=3.88f;
            if(sitio==Lugar.Domino)cerca=3.17f;
            if(sitio==Lugar.Sapo)cerca=3.30f+.018f*Mathf.Abs(giroDetalle)*Mathf.InverseLerp(740,640,alto);
            if(sitio==Lugar.Parques)cerca=2.87f;
        }
        if(domino && !visita){
            // La diagonal crece al girar. Mantener las cuatro esquinas entre
            // los controles también en el formato corto.
            float ajuste=Mathf.InverseLerp(860,640,alto);
            cerca*=1+ajuste*(.035f+.013f*Mathf.Abs(giroDetalle));
        }
        float escala=ancho*Mathf.Pow(cerca/ancho,f);
        cam.orthographicSize=escala/(2*cam.aspect);
        float centro=taller?(espacio*.5f+76)/alto:Mathf.Lerp(.422f,barra || baile?.391f:vitrina?.387f:esTejo?.396f:.446f,f);
        if(visita)centro=Mathf.Lerp(.422f,domino?Mathf.Lerp(.408f,.383f,Mathf.InverseLerp(640,854,alto)):.423f,f);
        if(!visita && domino && !taller)centro=Mathf.Lerp(.422f,sitio==Lugar.Domino?.495f:.456f,f);
        if(topeMetas>0){
            // Entre el saldo y el rótulo de las metas. Si apenas queda
            // una línea de aire, dejar el patio detrás del panel opaco.
            float arriba=116,abajo=topeMetas-48;
            if(abajo-arriba>=100){
                centro=(arriba+abajo)*.5f/alto;
                cam.orthographicSize=Mathf.Max(escala,400*(11.3f+.04f*Mathf.Abs(giro))/(abajo-arriba))/(2*cam.aspect);
            }else centro=.74f;
        }
        var punto=Vector3.Lerp(new Vector3(nivel==1?-1:0,1.02f,0),barra?Barra:baile?Escenario:vitrina?Repisa:domino?Tablero:esTejo?caja:mesa,f);
        punto+=rot*Vector3.up*((centro-.5f)*2*cam.orthographicSize);
        cam.transform.SetPositionAndRotation(punto-rot*Vector3.forward*19,rot);
    }
}
