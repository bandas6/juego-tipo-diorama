using UnityEngine;

public sealed partial class Tejo {
    // Relieve horneado una sola vez por sesión. La cara y los puntos
    // comparten las mismas proporciones en la mano, el paño y el conteo.
    static Texture2D fieltro,riel,marmol;
    static readonly Texture2D[] puntosFicha=new Texture2D[7];
    static Texture2D TexturaMesa(int ancho,int alto,System.Func<int,int,Color> muestra){
        var t=new Texture2D(ancho,alto,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
        var pixeles=new Color32[ancho*alto];
        for(int y=0;y<alto;y++)for(int x=0;x<ancho;x++)pixeles[(alto-1-y)*ancho+x]=muestra(x,y);
        t.SetPixels32(pixeles);
        t.Apply(true,true);
        return t;
    }
    static void PrepararTapete(){
        if(fieltro)return;
        var ruido=new System.Random(1708);
        fieltro=TexturaMesa(256,512,(x,y)=>{
            float u=(x-128)/128f,v=(y-217)/295f;
            float luz=.98f-.22f*u*u-.28f*v*v+.095f*((float)ruido.NextDouble()-.5f);
            luz+=((x+2*y)%4==0?.022f:-.01f);
            return new Color(luz,luz,luz);
        });
        riel=TexturaMesa(256,64,(x,y)=>{
            float curva=y+2*Mathf.Sin(x*.033f+y*.12f);
            float luz=.58f+.22f*Mathf.Cos(y*.074f-1.6f)+.065f*Mathf.Sin(curva*2.4f)
                +.09f*(float)ruido.NextDouble();
            return new Color(luz,luz*.42f,luz*.22f);
        });
    }
    static void PrepararMarfil(){
        if(marmol)return;
        marmol=TexturaMesa(96,96,(x,y)=>{
            float d=Mathf.Min(Mathf.Min(x,95-x),Mathf.Min(y,95-y));
            float luz=.997f-y*.00072f-x*.00026f;
            if(d<4)luz-=.15f*(1-d/4);
            return new Color(luz,luz,luz);
        });
        for(int n=1;n<=6;n++){
            var tinta=n==1 || n==5?new Color(.72f,.095f,.075f):new Color(.115f,.075f,.135f);
            puntosFicha[n]=TexturaMesa(96,96,(x,y)=>{
                int dx=x-48,dy=y-48;
                // El seis conserva sus dos columnas en coordenadas de pantalla.
                int cx,cy;
                if(n==6){
                    cx=dx<0?-21:21;
                    cy=dy>14?29:dy< -14?-29:0;
                }else{
                    cx=dx>13?26:dx< -13?-26:0;
                    cy=dy>13?26:dy< -13?-26:0;
                    bool centro=cx==0 && cy==0;
                    if(!(centro?n%2==1:cx!=0 && cy!=0 && (n>=4 || n>=2 && cx==cy)))return Color.clear;
                }
                float r=Mathf.Sqrt((dx-cx)*(dx-cx)+(dy-cy)*(dy-cy));
                var color=r>10?(dy>cy?Color.white:new Color(.31f,.2f,.13f)):tinta*(.87f+(dy-cy)*.023f);
                color.a=Mathf.Clamp01(11.25f-r);
                return color;
            });
        }
    }
    void DibujarFicha(Domino.Ficha ficha,Vector2 p,float l,bool vertical,Color c){
        PrepararMarfil();
        var eje=vertical?Vector2.up:Vector2.right;
        var tam=(Vector2.one+eje)*l;
        var cara=new Rect(p-tam*.5f,tam);
        float radio=l*.138f,alto=l*.103f;
        var borde=c==gold?new Color32(170,91,26,255):c==apagada?new Color32(41,83,81,255):new Color32(179,148,110,255);
        Fill(new Rect(cara.position+new Vector2(.5f,alto*1.65f),tam),new Color(0,.012f,.04f,.55f),radio);
        Fill(new Rect(cara.position+Vector2.up*alto,tam),borde,radio);
        GUI.DrawTexture(cara,marmol,ScaleMode.StretchToFill,true,0,c==paper?new Color32(255,250,227,255):c,0,radio);
        Fill(new Rect(cara.x+l*.12f,cara.y+.75f,tam.x-l*.24f,l*.035f),new Color(1,1,1,.58f),1);
        var linea=vertical?new Vector2(l*.79f,1.3f):new Vector2(1.3f,l*.79f);
        Fill(new Rect(p-linea*.5f,linea),new Color(.29f,.18f,.14f,.75f));
        Dot(p,l*.066f,ink);
        Dot(p,l*.045f,gold);
        for(int k=0;k<2;k++){
            int valor=k==0?ficha.a:ficha.b;
            if(valor>0)Dibujo(puntosFicha[valor],Cuadro(p+eje*((k-.5f)*l),l));
        }
    }
    void MesaDeMadera(bool fin){
        PrepararTapete();
        float top=-margenUI.y;
        float w=DominoAncho?AnchoVista:400;
        float extra=DominoAncho?margenUI.x:0;
        if(!viajeMesa){
            Color tono=tela==1?new Color32(149,42,68,255):tela==2?new Color32(35,96,151,255):
                tela==3?new Color32(103,53,145,255):new Color32(14,132,111,255);
            GUI.DrawTexture(new Rect(-extra,top,w+extra*2,H-top),fieltro,ScaleMode.StretchToFill,true,0,tono,0,0);
            // Sello de patio estampado en el paño, por debajo de las fichas.
            if(domino.Mesa.Count>0 && !fin){
                var centro=PanoDomino.center;
                var sello=new Color(.8f,1,.85f,.075f);
                IconoCiudad("casa",centro+Vector2.down*13,89,sello);
                Text(new Rect(centro.x-115,centro.y+27,230,36),"MI PATIO",23,sello);
            }
        }
        for(int i=0;i<2;i++){
            float x=i==0?0:w-10;
            Fill(new Rect(i==0?7:w-14,top,7,H-top),new Color(0,0,0,.2f),2);
            Dibujo(riel,new Rect(x,top,10,H-top));
            Fill(new Rect(x+(i==0?8:1),top,1,H-top),fileteMesa);
            for(int j=0;j<8;j++){
                float y=41+j*(H-86)/7;
                Dot(new Vector2(x+5,y),3.3f,ink);
                Dot(new Vector2(x+5,y-.5f),2.1f,fileteMesa);
            }
        }
        Dibujo(riel,new Rect(-extra,top,w+extra*2,9));
        Fill(new Rect(0,top+8,w,1),fileteMesa);
        if(fin)return;
        if(DominoAncho){
            Fill(new Rect(0,296,w,104),ink);
            Dibujo(riel,new Rect(-extra,299,w+extra*2,101));
            Fill(new Rect(0,299,w,2),fileteMesa);
            Fill(new Rect(83,303,w-183,93),new Color(.11f,.035f,.06f,.64f),8);
            return;
        }
        float baseMano=H-158;
        Fill(new Rect(0,baseMano-3,400,161),ink);
        Dibujo(riel,new Rect(0,baseMano,400,158));
        Fill(new Rect(0,baseMano,400,2),fileteMesa);
        Fill(new Rect(5,H-154,390,98),new Color(.11f,.035f,.06f,.64f),8);
        Fill(new Rect(0,H-57,400,2),fileteMesa);
    }
}
