using UnityEngine;

public sealed partial class Tejo {
    // Cada medallón se hornea en dos gestos. Las vistas pequeñas usan los
    // mipmaps de la misma ilustración que se enseña en el álbum.
    static readonly Texture2D[] premiosPeon=new Texture2D[24];
    static Texture2D Efigie(int serie,int i,bool guino){
        if(serie==0)return Mascota(i,guino);
        int id=(serie-1)*4+i,indice=id+(guino?12:0);
        if(premiosPeon[indice])return premiosPeon[indice];
        Color tinta=new Color32(34,17,45,255),crema=new Color32(255,248,221,255),
            sol=new Color32(255,208,44,255),oro=new Color32(240,131,24,255),
            rojo=new Color32(240,45,65,255),coral=new Color32(255,116,96,255),
            cacao=new Color32(114,53,44,255),miel=new Color32(210,129,65,255),
            trigo=new Color32(255,201,126,255),azul=new Color32(40,102,213,255),
            cielo=new Color32(100,226,250,255),verde=new Color32(8,135,101,255),
            lima=new Color32(156,225,61,255),menta=new Color32(20,200,162,255);
        premiosPeon[indice]=TexturaMesa(112,112,(px,py)=>{
            float x=(px+.5f)*100/112,y=(py+.5f)*100/112,u=Mathf.Abs(x-50);
            Color c=Color.clear;
            void Oval(float a,float b,float w,float h,Color color,bool par=false){
                float dx=((par?u:x)-a)/w,dy=(y-b)/h;
                if(dx*dx+dy*dy<=1)c=color;
            }
            void Caja(float a,float b,float w,float h,float radio,Color color){
                float dx=Mathf.Max(0,Mathf.Abs(x-a)-w+radio),dy=Mathf.Max(0,Mathf.Abs(y-b)-h+radio);
                if(dx*dx+dy*dy<=radio*radio)c=color;
            }
            void Trazo(float a,float b,float d,float e,float r,Color color){
                float vx=d-a,vy=e-b,t=Mathf.Clamp01(((x-a)*vx+(y-b)*vy)/(vx*vx+vy*vy));
                Oval(a+t*vx,b+t*vy,r,r,color);
            }
            void Ojos(float sep,float alto,float r=6){
                Oval(sep,alto,r,guino?1.8f:r*1.22f,tinta,true);
                if(!guino)Oval(sep-1.4f,alto-r*.46f,r*.38f,r*.42f,Color.white,true);
            }
            void Cara(float alto,float sep=16){
                Oval(sep+5,alto+9,5,3,coral,true);
                Ojos(sep,alto);
                if(u<7 && Mathf.Abs(y-alto-10+u*u*.09f)<2)c=tinta;
            }
            switch(id){
                case 0: // Guacamaya bandera, cachetes de pluma blanca y pico curvo.
                    Trazo(44,24,34,8,7,tinta);Trazo(50,26,56,8,7,tinta);
                    Trazo(44,24,34,8,4,rojo);Trazo(50,26,56,8,4,coral);
                    Oval(50,55,43,41,tinta);Oval(50,55,39,37,azul);
                    Oval(50,49,39,34,sol);Oval(50,44,38,30,rojo);
                    Oval(17,47,16,15,crema,true);
                    Oval(50,66,14,16,tinta);
                    Oval(50,60,15,14,tinta);Oval(50,60,11,10,trigo);
                    if(y>58 && x<50)Oval(44,62,5,10,trigo);
                    Ojos(19,45,7);Oval(33,29,9,3,coral);
                    break;
                case 1: // Chigüiro, orejas cortas, hocico ancho y mandarina.
                    Oval(29,31,12,13,tinta,true);Oval(29,31,8,9,cacao,true);
                    Caja(50,56,43,36,27,tinta);Caja(50,56,39,32,23,miel);
                    Oval(50,68,31,22,cacao);Oval(50,67,27,18,trigo);
                    Oval(10,63,4,5,tinta,true);
                    if(u<14 && Mathf.Abs(y-75+.02f*u*u)<1.8f)c=tinta;
                    Ojos(23,45);
                    Trazo(49,16,59,6,4,verde);
                    Oval(50,17,16,12,tinta);Oval(50,17,13,9,oro);Oval(45,14,5,3,sol);
                    break;
                case 2: // Tortuga marina asomada entre las aletas.
                    Oval(50,63,43,33,tinta);Oval(50,63,39,29,verde);
                    Oval(30,75,16,13,tinta,true);Oval(30,75,12,9,menta,true);
                    Oval(50,47,40,37,tinta);Oval(50,47,36,33,lima);
                    Oval(50,61,28,16,new Color32(244,240,125,255));
                    Oval(50,23,5,5,verde);Oval(13,29,4,4,verde,true);
                    Oval(21,47,12,13,crema,true);Ojos(21,47,8);
                    Oval(5,53,1.8f,2,verde,true);
                    if(u<11 && Mathf.Abs(y-66+.045f*u*u)<2)c=tinta;
                    break;
                case 3: // Tití cabeciblanco.
                    Oval(35,57,14,17,tinta,true);Oval(35,57,10,12,coral,true);
                    Oval(50,49,40,44,tinta);Oval(50,49,36,40,crema);
                    Oval(24,31,18,19,tinta,true);Oval(24,31,14,15,crema,true);
                    Oval(50,56,32,33,tinta);Oval(50,56,28,29,cacao);
                    Oval(50,69,18,13,trigo);Oval(50,62,6,4,tinta);
                    Oval(14,48,12,13,trigo,true);Ojos(14,48,9);
                    if(u<7 && Mathf.Abs(y-73+.06f*u*u)<1.8f)c=tinta;
                    break;
                case 4: // Radio de tienda con asa, dial y dos parlantes.
                    Trazo(66,31,89,5,4,tinta);Trazo(66,31,89,5,2,crema);
                    Caja(50,27,26,16,8,tinta);Caja(50,27,20,11,4,sol);
                    Caja(50,28,16,8,3,tinta);
                    Caja(50,56,48,32,10,tinta);Caja(50,56,44,28,7,rojo);
                    Caja(50,53,43,25,7,coral);Caja(38,37,26,5,4,tinta);
                    Caja(35,37,19,2,2,cielo);Caja(43,37,2,4,2,sol);
                    Oval(28,37,5,5,tinta,true);
                    Oval(23,61,17,17,tinta,true);Oval(23,61,13,13,sol,true);
                    Ojos(23,60,9);
                    if(u<7 && Mathf.Abs(y-68+.07f*u*u)<2)c=tinta;
                    break;
                case 5: // Trompo de madera pintada.
                    Caja(50,16,10,13,5,tinta);Caja(50,16,6,9,4,oro);
                    Trazo(50,80,50,94,5,tinta);Trazo(50,80,50,93,2,crema);
                    if(y>=42 && y+u*1.22f<94)c=tinta;
                    if(y<43)Oval(50,42,42,30,tinta);
                    if(y>=42 && y+u*1.22f<87)c=y<61?sol:y<69?rojo:y<75?sol:azul;
                    if(y<43)Oval(50,42,37,25,y<25?rojo:y<33?azul:sol);
                    Cara(44);Oval(50,22,12,2,crema);
                    break;
                case 6: // Cometa de papel con moños en la cola.
                    Trazo(50,69,55,85,3,tinta);Trazo(55,85,74,93,3,tinta);
                    if(Mathf.Abs(x-61)<10 && Mathf.Abs(y-87)<3+Mathf.Abs(x-61)*.45f)c=rojo;
                    if(u*.83f+Mathf.Abs(y-42)<40)c=tinta;
                    if(u*.83f+Mathf.Abs(y-42)<35)c=y<42?(x<50?sol:coral):(x<50?menta:azul);
                    if(u*.83f+Mathf.Abs(y-42)<31 && (u<1.6f || Mathf.Abs(y-42)<1.6f))c=crema;
                    Oval(50,43,24,16,crema);Cara(40,13);
                    break;
                case 7: // Balón de microfútbol.
                    Oval(50,50,44,44,tinta);Oval(50,50,40,40,cielo);
                    Oval(50,46,39,36,crema);
                    if((u*u+(y-50)*(y-50))<1600){
                        if(y+u*.56f<28 || y-u*.45f>74 || (u>28 && Mathf.Abs(y-47)<10+(u-28)*.55f))c=tinta;
                        if(Mathf.Abs(y-22-.53f*u)<1.2f || Mathf.Abs(y-77+.64f*u)<1.2f)c=azul;
                    }
                    Cara(44);break;
                case 8: // Arepa asada.
                    Oval(50,53,46,40,tinta);Oval(50,53,42,36,oro);
                    Oval(50,48,41,32,sol);Oval(50,46,37,28,trigo);
                    Trazo(25,37,37,25,2.6f,miel);Trazo(41,35,53,23,2.6f,miel);
                    Trazo(57,35,68,24,2.6f,miel);
                    Oval(50,72,12,2,crema);Cara(49);
                    break;
                case 9: // Pocillo de tinto.
                    Trazo(31,21,36,8,3,crema);Trazo(45,21,50,6,3,crema);
                    Oval(79,54,19,20,tinta);Oval(79,54,15,16,crema);Oval(79,54,9,10,tinta);
                    Oval(50,83,44,12,tinta);Oval(50,83,39,8,cielo);
                    Caja(43,58,37,30,21,tinta);Caja(43,56,33,28,18,crema);
                    Oval(43,35,37,14,tinta);Oval(43,35,33,10,trigo);Oval(43,37,30,8,cacao);
                    Oval(34,35,9,2,trigo);
                    if(y>=49 && y<=53 && x>=11 && x<=75)c=azul;
                    u=Mathf.Abs(x-43);Cara(63,14);break;
                case 10: // Empanada, repulgue dorado y media luna.
                    if(y<71)Oval(50,70,42,42,tinta);
                    Caja(50,71,47,10,8,tinta);Caja(50,71,43,6,5,oro);
                    if(y<71)Oval(50,70,38,38,sol);
                    for(int k=-3;k<=3;k++)Oval(50+11*k,71,5,4,trigo);
                    Trazo(26,49,35,41,3,crema);Cara(51);
                    break;
                case 11: // Aguacate con pepa.
                    Oval(50,37,29,33,tinta);Oval(50,60,39,37,tinta);
                    Oval(50,37,25,29,verde);Oval(50,60,35,33,verde);
                    Oval(50,37,21,25,lima);Oval(50,60,31,29,lima);
                    Oval(50,65,23,22,sol);Oval(50,66,19,18,cacao);
                    Oval(49,63,16,14,miel);Oval(43,59,6,4,trigo);
                    Cara(30,12);break;
            }
            return c;
        });
        return premiosPeon[indice];
    }
}
