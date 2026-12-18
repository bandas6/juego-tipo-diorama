using UnityEngine;

public sealed partial class Tejo {
    Vector2 efectoTaco,borradorEfecto;
    bool eligiendoEfecto,moviendoEfecto;
    Rect BotonEfecto=>new Rect(BarraBillar.x,BarraBillar.y-74,50,63);
    float CentroEfecto=>BillarAncho?200:Mathf.Min(H*.59f,H-222);
    Vector2 BolaEfecto=>new Vector2(AnchoVista*.5f,CentroEfecto-(BillarAncho?18:14));
    Rect FichaEfecto=>BillarAncho?CentroAncho(199,360,380):Centrar(CentroEfecto,334,404);
    Rect CentrarEfecto=>new Rect(AnchoVista*.5f-148,CentroEfecto+(BillarAncho?127:130),139,50);
    Rect UsarEfecto=>new Rect(AnchoVista*.5f+1,CentroEfecto+(BillarAncho?127:130),147,50);
    const float RadioEfecto=80;
    void CerrarEfecto(){eligiendoEfecto=moviendoEfecto=false;}
    void TocarEfecto(Vector2 p,bool down,bool held,bool up){
        if(down){
            if(UsarEfecto.Contains(p)){
                efectoTaco=borradorEfecto;
                CerrarEfecto();
                ColocarBillar(RetiroTaco);
                return;
            }
            if(!FichaEfecto.Contains(p)){CerrarEfecto();return;}
            if(CentrarEfecto.Contains(p)){borradorEfecto=Vector2.zero;return;}
            moviendoEfecto=Vector2.Distance(p,BolaEfecto)<=RadioEfecto+16;
        }
        if(moviendoEfecto && (down || held || up)){
            var d=(p-BolaEfecto)/RadioEfecto;
            // Ejes fáciles de encontrar al arrastrar con el pulgar.
            if(Mathf.Abs(d.x)<.10f)d.x=0;
            if(Mathf.Abs(d.y)<.10f)d.y=0;
            borradorEfecto=Vector2.ClampMagnitude(new Vector2(d.x,-d.y),1);
        }
        if(up || !held)moviendoEfecto=false;
    }
    string TipoEfecto(Vector2 giro){
        if(giro==Vector2.zero)return "CENTRO";
        string vertical=giro.y>0?"SEGUIMIENTO":giro.y<0?"RETROCESO":"BANDA";
        return vertical+(giro.x>0?" DER.":giro.x<0?" IZQ.":"")+"  "+Mathf.RoundToInt(giro.magnitude*100)+" %";
    }
    void DibujarEfecto(){
        var boton=BotonEfecto;
        var c=boton.center-Vector2.up*8;
        Card(boton,efectoTaco==Vector2.zero?ink:jade,14);
        Color bola=pool==null && turn==1?gold:paper;
        Dot(c,17,bola);
        Dot(c+new Vector2(efectoTaco.x,-efectoTaco.y)*11,5,red);
        Text(new Rect(boton.x,boton.y+40,50,18),"EFECTO",10,paper);
        if(!eligiendoEfecto)return;
        Fill(new Rect(0,0,AnchoVista,H),new Color(.045f,.018f,.09f,.64f));
        Card(FichaEfecto,ink,22);
        float y=CentroEfecto;
        void RotuloEfecto(string texto,float altura,int tam,Color tono){
            Text(CentroAncho(altura,328,tam*2),texto,tam,tono);
        }
        RotuloEfecto("PUNTO DE GOLPE",y-169,21,gold);
        RotuloEfecto("Arrastra el punto rojo y confirma",y-148,13,paper);
        RotuloEfecto("SEGUIMIENTO",y-122,12,gold);
        c=BolaEfecto;
        Dot(c,99,uva);
        Dot(c,94,Color.Lerp(bola,ink,.35f));
        Dot(c-Vector2.up*3,91,bola);
        Dot(c+new Vector2(-39,-49),17,new Color(1,1,1,.60f));
        Dot(c+new Vector2(-14,-63),6,new Color(1,1,1,.68f));
        for(int i=-1;i<=1;i+=2){
            var tono=new Color(.14f,.05f,.21f,.35f);
            Segmento(c,c+Vector2.up*i*84,1.6f,tono);
            Segmento(c,c+Vector2.right*i*84,1.6f,tono);
            for(int j=1;j<=3;j++){
                Dot(c+Vector2.up*i*j*21,2,tono);
                Dot(c+Vector2.right*i*j*21,2,tono);
            }
            Text(Cuadro(c+Vector2.right*i*129,49),i<0?"IZQ.":"DER.",13,paper);
        }
        Dot(c,4,ink);
        var punto=c+new Vector2(borradorEfecto.x,-borradorEfecto.y)*RadioEfecto;
        Dot(punto,14,ink);Dot(punto,11,red);Dot(punto,4,paper);
        RotuloEfecto("RETROCESO",y+95,12,gold);
        RotuloEfecto(borradorEfecto==Vector2.zero?"CENTRO":"INTENSIDAD   "+Mathf.RoundToInt(borradorEfecto.magnitude*100)+" %",y+116,13,paper);
        Button(CentrarEfecto,"CENTRAR",uva,15);
        Button(UsarEfecto,"LISTO",gold,17);
    }
}
