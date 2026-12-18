using UnityEngine;

public sealed partial class Tejo {
    bool pulsandoTaco,jalandoTaco,afinandoTaco,cancelarAlSoltar;
    float origenTaco,fuerzaPrevia;
    Vector2 rumboPrevio;
    float RetiroTaco=>.035f+.205f*fuerzaBillar;
    float PotenciaTaco(float valor)=>leccionBillar && Mathf.Abs(valor-.91f)<.052f?.91f:Mathf.Clamp(valor,.16f,1);
    void CancelarTaco(){
        if(pulsandoTaco)fuerzaBillar=fuerzaPrevia;
        pulsandoTaco=jalandoTaco=afinandoTaco=cancelarAlSoltar=false;
        indicando=potenciaBillar=false;
        ajusteBillar=0;
    }

    // Previsualizar únicamente el primer contacto y unos centímetros de salida.
    // La copia reutiliza su trazo y nunca escribe en el marcador o la partida.
    readonly TresBandas previa=new TresBandas{Trazo=new TrazoBillar()};
    readonly Vector2[] origenGuia=new Vector2[3];
    Vector2 direccionGuia,salidaTiradora,salidaObjetivo;
    float potenciaGuia;
    void CalcularGuia(){
        if(previa.Tiradora==turn && direccionGuia.Equals(dirBillar) && potenciaGuia==fuerzaBillar &&
            origenGuia[0].Equals(carambola.p[0]) && origenGuia[1].Equals(carambola.p[1]) &&
            origenGuia[2].Equals(carambola.p[2]))return;
        direccionGuia=dirBillar;
        potenciaGuia=fuerzaBillar;
        for(int i=0;i<3;i++)origenGuia[i]=carambola.p[i];
        previa.CopiarReposo(carambola);
        previa.Tirar(turn,dirBillar,fuerzaBillar);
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
    void FlechaTaco(Vector2 a,Vector2 b,Color color){
        var d=(b-a).normalized;
        a+=d*(TresBandas.Radio*EscalaBillar+2);
        if(Vector2.Dot(b-a,d)<8)return;
        var ala=new Vector2(-d.y,d.x)*3.5f;
        Segmento(a,b,3.6f,new Color(0,0,.12f,.46f));
        Segmento(a,b,2,color);
        Segmento(b-d*6+ala,b,2,color);
        Segmento(b-d*6-ala,b,2,color);
    }
    void GuiaBillar(){
        CalcularGuia();
#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
        if(mesaPerspectiva){GuiaPerspectiva();return;}
#endif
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
            Dot(fin,radio-.8f,new Color32(18,92,132,255));
        }
        if(marca.banda==0 && marca.bola<0)return;
        FlechaTaco(fin,PosBillar(salidaTiradora),gold);
        if(marca.bola>=0){
            int i=marca.bola;
            FlechaTaco(PosBillar(origenGuia[i]),PosBillar(salidaObjetivo),i==2?new Color32(255,111,107,255):i==1?gold:paper);
        }
    }
    void PanelTaco(){
        float y=BarraBillar.center.y;
        Fill(BarraBillar,uva,13);
        Fill(new Rect(32,y-15,336*fuerzaBillar,30),jade,7);
        for(int i=0;i<=20;i++){
            float x=32+16.8f*i;
            Fill(new Rect(x-1,y+9,2,i%5==0?9:5),i%5==0?paper:new Color(1,1,1,.5f));
        }
        if(leccionBillar)Fill(new Rect(32+336*.91f-2,y-20,4,40),paper,2);
        Fill(new Rect(29+336*fuerzaBillar,y-19,6,38),gold,3);
        Title("FUERZA  "+Mathf.RoundToInt(fuerzaBillar*100)+" %",y-3,15,paper);
        Button(AjustarBillar(-1),"-",uva,24);
        Button(AjustarBillar(1),"+",uva,24);
        var r=RuedaBillar;
        Card(r,afinandoTaco?jade:uva,11);
        float giro=Mathf.Repeat(Mathf.Atan2(dirBillar.x,dirBillar.y)*Mathf.Rad2Deg/.018f+4,8)-4;
        for(int k=-5;k<=5;k++){
            Fill(new Rect(r.center.x+8*k+giro-1,r.y+8,2,17),paper,1);
        }
        Fill(new Rect(r.center.x-2,r.y+4,4,25),gold,2);
        Text(new Rect(r.x,r.y+28,r.width,24),"AFINAR",13,paper);
        Button(BotonBillar,cancelarAlSoltar?"CANCELAR":jalandoTaco?"SOLTAR":Dos?"GOLPEAR • J"+(turn+1):"GOLPEAR",cancelarAlSoltar?uva:gold,17);
        string gesto=(dirBillar-RumboLeccion).sqrMagnitude>1e-8f?"1 • TOCA EL ARO DORADO":
            Mathf.Abs(fuerzaBillar-.91f)>.001f?"2 • LLEVA LA BARRA AL 91 %":"3 • GOLPEA CON LA BLANCA";
        string ayuda=jalandoTaco?"SUBE AL PAÑO PARA CANCELAR":afinandoTaco || ajusteBillar!=0?"DESLIZA PARA AFINAR  •  PASOS DE 0,2°":
            leccionBillar?gesto:indicando?"DESLIZA PARA APUNTAR":"APUNTA EN EL PAÑO • TOCA O JALA A LA IZQUIERDA";
        Title(ayuda,H-11,12,paper);
    }
    void LucesTaco(bool contar){
        float y=H-63;
        Text(new Rect(20,y-15,88,30),"BANDAS",15,paper);
        Text(new Rect(202,y-15,86,30),"BOLAS",15,paper);
        for(int i=0;i<3;i++){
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
