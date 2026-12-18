using UnityEngine;

// Miniaturas de esmalte. El mismo dibujo en el tablero, el selector y los
// botones. Las cuatro siluetas y sus parpadeos se generan una vez por sesión.
public sealed partial class Tejo {
    static readonly string[] nombrePeon={"TUCÁN","RANA","JAGUAR","OSO"};
    static readonly Texture2D[] mascotas=new Texture2D[8];
    static readonly Color[] esmalte={new Color32(255,202,36,255),new Color32(0,190,157,255),
        new Color32(237,48,69,255),new Color32(69,147,255,255)};
    Color EquipoPeon(int j)=>esmalte[parques.ColorDe(j)];
    static Texture2D Mascota(int id,bool guino){
        int indice=id+(guino?4:0);
        if(mascotas[indice])return mascotas[indice];
        var noche=new Color32(29,17,41,255);
        var nieve=new Color32(255,247,216,255);
        var sol=new Color32(255,201,45,255);
        var mango=new Color32(246,105,22,255);
        var rosa=new Color32(255,111,102,255);
        var verde=new Color32(113,215,70,255);
        var selva=new Color32(11,118,81,255);
        var mora=new Color32(56,44,86,255);
        mascotas[indice]=TexturaMesa(112,112,(px,py)=>{
            float x=(px-55.5f)/54,y=(py-55.5f)/54;
            float u=Mathf.Abs(x);
            Color color=Color.clear;
            void Oval(float a,float b,float w,float h,Color c,bool par=false){
                float dx=((par?u:x)-a)/w,dy=(y-b)/h;
                if(dx*dx+dy*dy<=1)color=c;
            }
            void Ojo(float a,float b,float r,bool par=true){
                if(guino){
                    Oval(a,b,r,.045f,noche,par);
                    return;
                }
                Oval(a,b,r,r*1.2f,noche,par);
                Oval(a-r*.24f,b-r*.42f,r*.39f,r*.41f,Color.white,par);
            }
            if(id==0){
                // Pico de tucán en perfil, una mejilla clara y un único ojo.
                Oval(-.2f,.02f,.7f,.86f,noche);
                Oval(-.21f,-.04f,.6f,.71f,mora);
                Oval(-.09f,.12f,.53f,.61f,nieve);
                Oval(-.08f,.35f,.48f,.39f,sol);
                Oval(.48f,.01f,.53f,.44f,noche);
                Oval(.49f,.02f,.44f,.34f,mango);
                if(y<.11f)Oval(.47f,.02f,.43f,.34f,sol);
                if(x>.76f)Oval(.44f,.02f,.52f,.41f,noche);
                Oval(.42f,-.19f,.21f,.048f,nieve);
                Oval(-.24f,-.18f,.3f,.32f,new Color32(51,200,192,255));
                Ojo(-.24f,-.18f,.186f,false);
            }else if(id==1){
                Oval(0,.18f,.96f,.69f,noche);
                Oval(.46f,-.39f,.45f,.48f,noche,true);
                Oval(0,.18f,.875f,.6f,selva);
                Oval(.46f,-.39f,.36f,.39f,verde,true);
                Oval(0,.09f,.85f,.55f,verde);
                Oval(0,.42f,.59f,.3f,new Color32(221,239,114,255));
                Oval(.45f,-.32f,.309f,.32f,nieve,true);
                Ojo(.425f,-.29f,.183f);
                Oval(.58f,.168f,.14f,.088f,rosa,true);
                if(u<.34f && Mathf.Abs(y-.35f+u*u*1.3f)<.05f)color=noche;
            }else{
                bool gato=id==2;
                Color pelaje=gato?sol:mora;
                Oval(.59f,-.51f,.362f,.38f,noche,true);
                Oval(.59f,-.51f,.253f,.27f,pelaje,true);
                Oval(.59f,-.51f,.155f,.16f,gato?mango:noche,true);
                Oval(0,.04f,.91f,.86f,noche);
                Oval(0,.04f,.817f,.755f,gato?mango:noche);
                Oval(0,-.04f,.806f,.68f,pelaje);
                if(gato){
                    Oval(0,-.5f,.081f,.126f,noche);
                    Oval(.25f,-.46f,.078f,.084f,noche,true);
                    Oval(.663f,.22f,.085f,.07f,noche,true);
                    Oval(.67f,-.18f,.072f,.11f,mango,true);
                }else{
                    Oval(.36f,-.063f,.35f,.362f,nieve,true);
                    Oval(.34f,-.035f,.257f,.246f,new Color32(162,107,70,255),true);
                }
                Oval(.156f,.425f,.302f,.243f,nieve,true);
                Ojo(.36f,-.045f,.137f);
                Oval(0,.273f,.172f,.112f,noche);
                if(u<.22f && Mathf.Abs(y-.49f+5*(u-.119f)*(u-.119f))<.033f)color=noche;
            }
            return color;
        });
        return mascotas[indice];
    }
    void MedallonPeon(int j,int i,Vector2 p,float r,bool legal){
        var equipo=EquipoPeon(j);
        bool chico=r<8;
        bool parpadeo=!CamaraEstable && Mathf.Repeat(Time.time+j*1.06f+i*.69f,4.1f)<.115f;
        float pulso=legal && !CamaraEstable?Mathf.Sin(5*Time.time+i)*.7f:0;
        if(legal)Dot(p,r+3+pulso,paper);
        Dot(p+Vector2.up*(r*.16f),r+1.1f,ink);
        Dot(p,r+1,ink);Dot(p,r,equipo);
        float alto=r*(chico?1.93f:2.04f);
        Vector2 cara=p-Vector2.up*(r*.22f);
        Dibujo(Mascota(i,parpadeo),Cuadro(cara,alto));
        if(!chico && r>=10 && !llevandoPeon){
            var n=p+new Vector2(.68f,.65f)*r;
            Dot(n,r*.47f,ink);
            Dot(n,r*.389f,equipo);
            Text(Cuadro(n,r*1.14f),(i+1).ToString(),Mathf.RoundToInt(r*.66f),j==0?ink:Color.white);
        }
    }
    static float SegundosPeon(int i)=>i==0?.18f:i==1?.19f:i==2?.17f:.20f;
    float ProgresoPeon{
        get{
            float extra=parques.Corono || parques.Capturas>0?.36f:0;
            return tiempoPaso<=0?1:Mathf.Clamp01((tiempoPaso+.16f+extra-pausaParques)/tiempoPaso);
        }
    }
    void PasoEnCurso(Rect col){
        int pasos=destinoPaso-origenPaso;
        int actual=Mathf.Clamp(1+Mathf.FloorToInt(ProgresoPeon*pasos),1,pasos);
        float ancho=Mathf.Min(col.width,292);
        var r=new Rect(col.center.x-ancho*.5f,H-86,ancho,67);
        Card(r,ink,15);
        MedallonPeon(turn,animado,new Vector2(r.x+33,r.center.y),23,false);
        Text(new Rect(r.x+60,r.y+4,ancho-65,29),nombrePeon[animado]+"   "+actual+" / "+pasos,15,paper);
        for(int i=0;i<pasos;i++){
            var p=new Vector2(r.center.x+26+(i-(pasos-1)*.5f)*19,r.yMax-18);
            Dot(p,6,i<actual?EquipoPeon(turn):uva);
        }
    }
    Vector2 SaltoPeon(int i,float tiempo){
        int salto=Mathf.FloorToInt(tiempo);
        float fase=tiempo-salto;
        var a=SitioParques(turn,i,origenPaso+salto);
        var b=SitioParques(turn,i,origenPaso+salto+1);
        float t=Mathf.Clamp01(fase/.87f);
        float arco=4*t*(1-t);
        var p=Vector2.Lerp(a,b,Mathf.SmoothStep(0,1,t));
        float altura=i==0?.29f:i==1?.43f:i==2?.22f:.16f;
        p.y-=Celda*altura*arco;
        if(i==3)p.x+=Mathf.Cos(salto*Mathf.PI)*arco*Celda*.13f;
        return p;
    }
}
