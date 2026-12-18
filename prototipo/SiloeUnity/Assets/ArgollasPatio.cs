using UnityEngine;

// La vista ampliada usa la malla de juego y se dibuja con la propia cámara del patio.
public sealed partial class Tejo {
    const int CapaAros=22;
    readonly Transform[] modelosAro=new Transform[5];
    bool viendoArgollas,rotandoAro;
    int candidatoAro,capaAnteriorAro,mascaraAro;
    float giroAro,ultimoAro;
    Rect ElegirArgollas=>new Rect(249,H*.722f-23,136,46);
    Rect PremioArgolla=>Centrar(H*.456f,303,48);
    Rect GuardarArgolla=>Centrar(H-60,348,60);
    Rect OpcionArgolla(int i)=>new Rect(12+i*95,H*.565f,90,110);
    void AbrirArgollas(int modelo){
        if(viendoArgollas)return;
        viendoArgollas=true;
        tocandoSolar=rotandoAro=false;
        mascaraAro=court.cam.cullingMask;
        capaAnteriorAro=fondoPatio.layer;
        for(int i=0;i<modelosAro.Length;i++){
            if(!modelosAro[i]){
                var t=FichaSapo.Crear(court.cam.transform,false,i%4);
                t.gameObject.layer=CapaAros;
                modelosAro[i]=t;
            }
            modelosAro[i].gameObject.SetActive(true);
        }
        ProbarArgolla(modelo);
    }
    void ProbarArgolla(int id){
        giroAro=0;
        candidatoAro=id;
        modelosAro[4].GetComponent<MeshFilter>().sharedMesh=FichaSapo.Modelo(id);
        EncuadrarArgollas();
    }
    void EncuadrarArgollas(){
        var cam=court.cam;
        cam.cullingMask=1<<CapaAros;
        fondoPatio.layer=CapaAros;
        const float distancia=5;
        float unidad=(cam.orthographic?cam.orthographicSize*2:distancia*2*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f))/H;
        for(int i=0;i<modelosAro.Length;i++){
            bool grande=i==4;
            float radio=grande?Mathf.Min(111,H*.149f):29;
            var pos=grande?new Vector2(200,H*.296f):OpcionArgolla(i).center-Vector2.up*20;
            var o=modelosAro[i];
            o.localPosition=new Vector3((pos.x-200)*unidad,(H*.5f-pos.y)*unidad,distancia);
            o.localScale=Vector3.one*(radio*unidad/Argolla.Radio);
            o.localRotation=Quaternion.Euler(grande?-58:-66,0,0)*Quaternion.Euler(0,grande?giroAro:18,0);
        }
    }
    void CerrarArgollas(){
        viendoArgollas=rotandoAro=false;
        foreach(var modelo in modelosAro)modelo.gameObject.SetActive(false);
        fondoPatio.layer=capaAnteriorAro;
        court.cam.cullingMask=mascaraAro;
        if(mode==Mode.Sapo)VistaSapo(true);else VistaPatio();
    }
    void AccionArgollas(Vector2 p,bool down,bool held,bool up){
        if(Input.GetKeyDown(KeyCode.Escape) || down && Volver.Contains(p)){CerrarArgollas();return;}
        if(down){
            if(GuardarArgolla.Contains(p)){
                if(candidatoAro!=ligaSapo.Acabado && ligaSapo.Equipar(candidatoAro))ligaSapo.Guardar();
                CerrarArgollas();return;
            }
            for(int i=0;i<4;i++){
                if(!OpcionArgolla(i).Contains(p))continue;
                ProbarArgolla(i);return;
            }
            rotandoAro=p.y>90 && p.y<H*.55f;
            ultimoAro=p.x;
        }
        if(up || !held || Input.touchCount>1)rotandoAro=false;
        if(rotandoAro){
            giroAro+=p.x-ultimoAro;
            ultimoAro=p.x;
        }else if(!CamaraEstable)giroAro=Mathf.Repeat(giroAro+Time.unscaledDeltaTime*24,360);
    }
    void PintarArgollas(){
        Banderas(-38);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Card(Centrar(49,225,57),ink,16);
        Title("MIS ARGOLLAS",40,19,gold);
        Title("MISMO PESO Y TAMAÑO",65,11,paper);
        Title(FichaSapo.Nombres[candidatoAro],H*.476f,26,gold);
        Title("DESLIZA PARA GIRAR",H*.52f,12,paper);
        for(int i=0;i<4;i++){
            var r=OpcionArgolla(i);
            bool elegida=i==candidatoAro;
            bool libre=ligaSapo.Disponible(i);
            var nombre=new Rect(r.x+3,r.y+70,r.width-6,35);
            Fill(nombre,elegida?gold:uva,9);
            Text(nombre,FichaSapo.Nombres[i],13,elegida?ink:paper);
            if(!libre)IconoCiudad("llave",new Vector2(r.xMax-11,r.y+11),18,paper);
            else if(i==ligaSapo.Acabado){
                var sitio=new Vector2(r.xMax-11,r.y+11);
                Dot(sitio,11,ink);Dot(sitio,9,gold);
                IconoCiudad("listo",sitio,16,ink);
            }
        }
        bool actual=candidatoAro==ligaSapo.Acabado;
        bool disponible=ligaSapo.Disponible(candidatoAro);
        string detalle=!disponible?"GANA LA COPA DE SAPO DE "+barrios[candidatoAro-1]:
            actual?"EQUIPADA • LAS SEIS ARGOLLAS":candidatoAro==0?"ACABADO ORIGINAL":"COPA DE SAPO • "+barrios[candidatoAro-1];
        Title(detalle,(OpcionArgolla(0).yMax+GuardarArgolla.y)*.5f,14,paper);
        Button(GuardarArgolla,actual?"VOLVER":!disponible?"VOLVER SIN CAMBIOS":"USAR "+FichaSapo.Nombres[candidatoAro],disponible?gold:uva,18);
    }
}
