using UnityEngine;

public sealed partial class Tejo {
    const string PreferenciaTaco="siloe.billar.taco";
    bool potenciaBillar,afinandoTaco,barraDerecha,desdeArriba,girandoTaco;
    Vector2 origenTaco,rumboPrevio;
    float fuerzaPrevia,recorridoTaco;
    bool Cargado=>potenciaBillar && recorridoTaco>=.08f;
    float RetiroTaco=>.037f+.15f*(faseBillar==FaseBillar.Apuntar && Humano && !Cargado?0:fuerzaBillar);
    float AlturaTaco=>BillarAncho?149:Mathf.Min(211,H*.29f);
    Rect BarraBillar=>BillarAncho?new Rect(barraDerecha?AnchoVista-57:7,130,50,AlturaTaco+62):new Rect(barraDerecha?344:6,H-AlturaTaco-176,50,AlturaTaco+62);
    Rect CambiarMano=>BillarAncho?new Rect(AnchoVista-91,350,82,44):new Rect(316,H-85,74,54);
    Rect CambiarVista=>BillarAncho?new Rect(9,350,82,44):new Rect(10,H-85,74,54);
    Vector2 CabezaTaco=>new Vector2(BarraBillar.center.x,BarraBillar.y+27);
    void LeerControlesBillar(){
        var ajustesTaco=DatosLocales.GetInt(PreferenciaTaco,CamaraEstable?2:0);
        barraDerecha=(ajustesTaco&1)!=0;
        desdeArriba=(ajustesTaco&2)!=0;
    }
    void CancelarTaco(){
        CerrarEfecto();
        if(potenciaBillar)fuerzaBillar=fuerzaPrevia;
        indicando=potenciaBillar=afinandoTaco=girandoTaco=false;
        recorridoTaco=0;
        ajusteBillar=0;
    }
    void ControlarTaco(Vector2 p,bool down,bool held,bool up,float dt){
        if(down){
            CancelarTaco();
            if(CambiarVista.Contains(p) || CambiarMano.Contains(p)){
                if(CambiarVista.Contains(p))desdeArriba=!desdeArriba;
                else barraDerecha=!barraDerecha;
                DatosLocales.SetInt(PreferenciaTaco,(barraDerecha?1:0)|(desdeArriba?2:0));
                DatosLocales.Save();
                ActualizarVistaBillar();
                return;
            }
            potenciaBillar=BarraBillar.Contains(p);
            afinandoTaco=RuedaBillar.Contains(p);
            ajusteBillar=AjustarBillar(-1).Contains(p)?-1:AjustarBillar(1).Contains(p)?1:0;
            indicando=!potenciaBillar && ZonaBillar.Contains(p);
            origenTaco=p;
            fuerzaPrevia=fuerzaBillar;
            rumboPrevio=dirBillar;
            esperaBillar=.34f;
        }
        if(potenciaBillar){
            if(Mathf.Abs(p.x-origenTaco.x)>93 || (!held && !down && !up)){
                CancelarTaco();
            }else{
                // Partir desde donde se apoyó el pulgar. Hay espacio para llegar
                // al máximo incluso al tomar el taco por la mitad inferior.
                float largo=Mathf.Min(AlturaTaco,H-26-origenTaco.y);
                recorridoTaco=Mathf.Clamp01((p.y-origenTaco.y)/largo);
                if(leccionBillar && Mathf.Abs(recorridoTaco-.91f)<.052f)recorridoTaco=.91f;
                fuerzaBillar=Cargado?recorridoTaco:fuerzaPrevia;
                if(up && Cargado){DarTaco();return;}
            }
        }else if(afinandoTaco && (held || up)){
            dirBillar=GirarBillar(rumboPrevio,(p.x-origenTaco.x)*.018f).normalized;
        }else if(indicando && (held || down || up)){
            if(VistaTaco){
                var delta=p-origenTaco;
                if(delta.sqrMagnitude>36)girandoTaco=true;
                if(girandoTaco)dirBillar=GirarBillar(rumboPrevio,delta.x*.37f).normalized;
                else if(up){
                    if(leccionBillar && (p-BlancoLeccion).sqrMagnitude<23*23)dirBillar=RumboLeccion;
                    else ApuntarEnSala(p);
                }
            }else{
                var delta=p-PosBillar(Tiradora);
                if(leccionBillar && (p-BlancoLeccion).sqrMagnitude<23*23)dirBillar=RumboLeccion;
                else if(delta.sqrMagnitude>144)dirBillar=(DesdePano(p)-Tiradora).normalized;
            }
        }else if(ajusteBillar!=0 && (down || held)){
            esperaBillar-=dt;
            if(down || esperaBillar<0)dirBillar=GirarBillar(dirBillar,ajusteBillar*(down?.20f:dt*7.5f)).normalized;
        }
        if(up || !held)CancelarTaco();
        ColocarBillar(RetiroTaco);
        if(!rumboPrevio.Equals(dirBillar) && (down || held || up))ActualizarVistaBillar();
    }

    // Previsualizar únicamente el primer contacto y unos centímetros de salida.
    // La copia reutiliza su trazo y nunca escribe en el marcador o la partida.
    readonly TresBandas previa=new TresBandas{Trazo=new TrazoBillar()};
    readonly Vector2[] origenGuia=new Vector2[3];
    Vector2 direccionGuia,salidaTiradora,salidaObjetivo;
    float potenciaGuia;
    Vector2 efectoGuia;
    void CalcularGuia(){
        if(previa.Tiradora==turn && efectoGuia.Equals(efectoTaco) && direccionGuia.Equals(dirBillar) && potenciaGuia==fuerzaBillar &&
            origenGuia[0].Equals(carambola.p[0]) && origenGuia[1].Equals(carambola.p[1]) &&
            origenGuia[2].Equals(carambola.p[2]))return;
        efectoGuia=efectoTaco;
        direccionGuia=dirBillar;
        potenciaGuia=fuerzaBillar;
        for(int i=0;i<3;i++)origenGuia[i]=carambola.p[i];
        previa.CopiarReposo(carambola);
        previa.Tirar(turn,dirBillar,fuerzaBillar,efectoTaco);
        while(previa.Rodando && previa.Golpes==0)previa.Actualizar();
        var choque=previa.Trazo[1].centro;
        int otra=previa.Trazo[1].bola;
        salidaTiradora=choque;
        if(otra>=0)salidaObjetivo=origenGuia[otra];
        if(previa.Golpes!=1)return;
        // Detener las dos flechas si otra colisión cambia la dirección.
        while(previa.Rodando && previa.Golpes==1 && (previa.p[turn]-choque).sqrMagnitude<.30f*.30f &&
            (otra<0 || (previa.p[otra]-origenGuia[otra]).sqrMagnitude<.30f*.30f)){
            previa.Actualizar();
            if(previa.Golpes>1)break;
            salidaTiradora=previa.p[turn];
            if(otra>=0)salidaObjetivo=previa.p[otra];
        }
    }
    void FlechaTaco(Vector2 a,Vector2 b,Color color,float radio=0){
        var d=(b-a).normalized;
        a+=d*((radio>0?radio:TresBandas.Radio*EscalaBillar)+2);
        if(Vector2.Dot(b-a,d)<8)return;
        var ala=new Vector2(-d.y,d.x)*3.5f;
        Segmento(a,b,3.6f,new Color(0,0,.12f,.46f));
        Segmento(a,b,2,color);
        Segmento(b-d*6+ala,b,2,color);
        Segmento(b-d*6-ala,b,2,color);
    }
    void GuiaBillar(){
        CalcularGuia();
        if(VistaTaco){GuiaPerspectiva();return;}
        var inicio=PosBillar(carambola.p[turn]);
        var marca=previa.Trazo[1];
        var fin=PosBillar(marca.centro);
        float radio=EscalaBillar*TresBandas.Radio;
        var rumbo=(fin-inicio).normalized;
        float largo=(fin-inicio).magnitude;
        var tono=turn==0?paper:gold;
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6+Time.time*.55f;
            Dot(inicio+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*(radio+5),1.25f,tono);
        }
        if(largo>2*radio+10){
            var desde=inicio+rumbo*(radio+8);
            var hasta=fin-rumbo*(radio+1);
            Segmento(desde,hasta,1.45f,new Color(1,1,1,.74f));
            for(float t=radio+22;t<largo-radio-4;t+=26)Dot(inicio+rumbo*t,1.65f,tono);
        }
        if(largo>2*radio){
            Dot(fin,radio+1,tono);
            Dot(fin,radio-.8f,salon.FondoPaño);
        }
        if(marca.banda==0 && marca.bola<0)return;
        FlechaTaco(fin,PosBillar(salidaTiradora),gold);
        if(marca.bola>=0){
            int i=marca.bola;
            FlechaTaco(PosBillar(origenGuia[i]),PosBillar(salidaObjetivo),i==2?new Color32(255,111,107,255):i==1?gold:paper);
        }
    }
    void PanelTaco(){
        var barra=BarraBillar;
        var cabeza=CabezaTaco;
        float x=cabeza.x,y=cabeza.y;
        float carga=recorridoTaco*AlturaTaco;
        Card(barra,ink,21);
        Fill(new Rect(x-19,y-19,38,AlturaTaco+40),uva,17);
        for(int i=0;i<=10;i++){
            var h=y+i*AlturaTaco/10;
            Fill(new Rect(x-15,h-1,i%5==0?30:10,2),new Color(1,.9f,.74f,.62f),1);
        }
        if(leccionBillar)Fill(new Rect(x-18,y+AlturaTaco*.91f-2,36,4),gold,2);
        Fill(new Rect(x-6,y-1,12,carga+2),Cargado?jade:ink,5);
        float punta=y+carga;
        float mango=Mathf.Min(AlturaTaco-carga,78);
        if(mango>5){
            Fill(new Rect(x-5,punta,10,mango),new Color32(232,143,48,255),4);
            Fill(new Rect(x-3,punta,3,mango),paper,1);
        }
        Dot(new Vector2(x,punta),18,ink);
        Dot(new Vector2(x,punta),15,Cargado?jade:gold);
        for(int lado=-1;lado<=1;lado+=2)Segmento(new Vector2(x+lado*8,punta-4),new Vector2(x,punta+5),3.5f,Cargado?paper:ink);
        Button(CambiarVista,VistaTaco?"ARRIBA":"3D",jade,VistaTaco?13:19);
        Button(CambiarMano,barraDerecha?"TACO IZQ.":"TACO DER.",uva,12);
        Button(AjustarBillar(-1),"-",uva,24);
        Button(AjustarBillar(1),"+",uva,24);
        var r=RuedaBillar;
        if(potenciaBillar){
            Card(r,Cargado?jade:uva,11);
            Text(r,Cargado?Mathf.RoundToInt(fuerzaBillar*100)+" %":"CANCELAR",Cargado?22:14,paper);
        }else{
            Card(r,afinandoTaco?jade:uva,11);
            float giro=Mathf.Repeat(Mathf.Atan2(dirBillar.x,dirBillar.y)*Mathf.Rad2Deg/.018f+4,8)-4;
            for(int k=-5;k<=5;k++){
                Fill(new Rect(r.center.x+8*k+giro-1,r.y+(BillarAncho?5:8),2,BillarAncho?14:17),paper,1);
            }
            Fill(new Rect(r.center.x-2,r.y+(BillarAncho?3:4),4,BillarAncho?18:25),gold,2);
            Text(new Rect(r.x,r.y+(BillarAncho?21:28),r.width,21),"AFINAR",12,paper);
        }
        string ayuda=potenciaBillar?(Cargado?"SUELTA PARA TIRAR • SUBE PARA CANCELAR":"BAJA EL TACO PARA CARGAR"):
            leccionBillar?((dirBillar-RumboLeccion).sqrMagnitude>1e-8f?"1 • TOCA EL ARO DORADO":"2 • BAJA EL TACO AL 91 % Y SUELTA"):
            afinandoTaco || ajusteBillar!=0?"DESLIZA PARA AFINAR • PASOS DE 0,2°":
            VistaTaco?"DESLIZA PARA GIRAR • BAJA EL TACO Y SUELTA":"TOCA PARA APUNTAR • BAJA EL TACO Y SUELTA";
        if(!potenciaBillar && !afinandoTaco && efectoTaco!=Vector2.zero)ayuda=TipoEfecto(efectoTaco)+"   •   BAJA EL TACO Y SUELTA";
        if(BillarAncho){
            float w=AnchoVista*.5f-216;
            if(w>=116)Text(new Rect(94,351,w,42),efectoTaco!=Vector2.zero?TipoEfecto(efectoTaco):VistaTaco?"DESLIZA PARA GIRAR":"TOCA PARA APUNTAR",w<155?10:12,paper);
            if(w>=116)Text(new Rect(AnchoVista-94-w,351,w,42),potenciaBillar?"SUBE PARA CANCELAR":"BAJA EL TACO Y SUELTA",w<155?10:12,gold);
        }else Title(ayuda,H-11,12,paper);
        if(!leccionBillar)DibujarEfecto();
    }
    void LucesTaco(bool contar){
        float y=H-63;
        Text(new Rect(20,y-15,88,30),carambola.Libre?"LIBRE":"BANDAS",15,paper);
        Text(new Rect(202,y-15,86,30),"BOLAS",15,paper);
        for(int i=0;!carambola.Libre && i<3;i++){
            var p=new Vector2(122+i*25,y);
            bool activa=contar && carambola.Bandas>i;
            Dot(p,10,activa?gold:uva);
            Text(Cuadro(p,20),(i+1).ToString(),12,activa?ink:paper);
        }
        for(int i=0;i<2;i++){
            int bola=i==0?1-turn:2;
            var p=new Vector2(308+i*30,y);
            bool tocada=contar && (carambola.Tocadas==2 || carambola.Primera==bola);
            Dot(p,11,tocada?jade:uva);
            Dot(p,tocada?8:5,bola==0?paper:bola==1?gold:red);
            if(tocada)Dot(p+new Vector2(-2,-3),2,Color.white);
        }
    }
}
