using UnityEngine;
using System.Collections.Generic;

// Los puntos son cambios de dirección reales de la bola que golpeó el taco.
// La simulación de candidatos de la CPU no lleva registro.
public sealed class TrazoBillar {
    public readonly struct Marca {
        public readonly Vector2 centro;
        public readonly int banda,bola;
        public Marca(Vector2 p,int n,int id){centro=p;banda=n;bola=id;}
    }
    readonly List<Marca> marcas=new List<Marca>(32);
    public int Cuenta=>marcas.Count;
    public Marca this[int i]=>marcas[i];
    public void Iniciar(Vector2 origen){marcas.Clear();Agregar(origen);}
    public void Agregar(Vector2 centro,int banda=0,int bola=-1)=>marcas.Add(new Marca(centro,banda,bola));
}

public sealed partial class Tejo {
    readonly TrazoBillar trazo=new TrazoBillar();
    bool mirandoBillar;
    Rect BotonRecorrido=>BillarAncho?new Rect(AnchoVista-(EsperarBillar?270:172),350,160,44):EsperarBillar?new Rect(23,H-61,201,49):Centrar(H-36,306,49);
    Rect SeguirBillar=>BillarAncho?new Rect(AnchoVista-102,350,90,44):new Rect(237,H-61,140,49);
    static readonly string[] nombreBola={"BLANCA","AMARILLA","ROJA"};
    string MotivoBillar(){
        if(carambola.Tocadas==0)return "SIN CONTACTO";
        if(carambola.Tocadas==1)return "FALTÓ LA "+nombreBola[3-turn-carambola.Primera];
        if(!carambola.Punto)return carambola.Bandas==2?"FALTÓ UNA BANDA":"FALTARON "+(3-carambola.Bandas)+" BANDAS";
        return "¡CARAMBOLA! +1";
    }
    readonly List<Vector2> rotulosBanda=new List<Vector2>(24);
    Vector2 SitioBanda(Vector2 p,Vector2 centro){
        bool vertical=Mathf.Abs(Mathf.Abs(centro.x)-TresBandas.X)<.0001f;
        var normal=vertical?Vector2.right*Mathf.Sign(centro.x):Vector2.down*Mathf.Sign(centro.y);
        if(BillarAncho)normal=new Vector2(-normal.y,normal.x);
        var eje=vertical!=BillarAncho?Vector2.up:Vector2.right;
        Vector2 r=p;
        for(int i=0;i<32;i++){
            float salto=((i+1)/2)*(i%2==0?23:-23);
            r=p+normal*14+eje*salto;
            if(r.x<14 || r.x>AnchoVista-14 || r.y<(BillarAncho?63:87) || r.y>H-(BillarAncho?64:156))continue;
            bool libre=true;
            foreach(var otro in rotulosBanda)if((r-otro).sqrMagnitude<22*22){libre=false;break;}
            if(libre)return r;
        }
        return p;
    }
    void DibujarRecorrido(){
        var marca=trazo[0];
        var inicial=PosBillar(marca.centro);
        var color=turn==0?paper:gold;
        // El mapa colorea los contactos en el instante del choque. Las tres
        // bolas físicas siguen quietas en el paño al volver a jugar.
        var fondo=salon.FondoPaño;
        fondo.a=.95f;
        var pano=BillarAncho?CentroAncho(CentroBillar,EscalaBillar*2.84f,EscalaBillar*1.42f):Centrar(CentroBillar,EscalaBillar*1.42f,EscalaBillar*2.84f);
        pano.center=new Vector2(CentroXBillar,CentroBillar);
        Fill(pano,fondo);
        var previo=inicial;
        for(int i=1;i<trazo.Cuenta;i++){
            var p=PosBillar(trazo[i].centro);
            Segmento(previo,p,2.3f,color,true);
            previo=p;
        }
        rotulosBanda.Clear();
        Dot(inicial,7,ink);Dot(inicial,5,color);Dot(inicial,2,ink);
        for(int i=1;i<trazo.Cuenta;i++){
            var n=trazo[i];
            var p=PosBillar(n.centro);
            if(n.banda>0){
                var r=SitioBanda(p,n.centro);
                rotulosBanda.Add(r);
                Segmento(p,r,3,ink);
                Dot(p,4,ink);Dot(p,2.5f,gold);
                p=r;
                Dot(p,11,ink);Dot(p,9,n.banda<=3?gold:paper);
                Text(new Rect(p.x-13,p.y-10,26,20),n.banda.ToString(),12,ink);
            }else if(n.bola>=0){
                Dot(p,10,ink);
                Dot(p,7,n.bola==2?red:n.bola==1?gold:paper);
                Dot(p+new Vector2(-2,-2),1.75f,Color.white);
            }else Dot(p,3.3f,ink);
        }
    }
}
