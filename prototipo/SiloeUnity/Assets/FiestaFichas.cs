using UnityEngine;

public sealed partial class Tejo {
    const float DuracionFiesta=3.2f;
    float inicioFiesta=-1,inicioRepeticion=-1;
    Rect RepetirFiesta=>new Rect(312,20,73,52);
    bool EnRepeticion=>viendoFichas && inicioRepeticion>=0 && Time.time-inicioRepeticion<DuracionFiesta;

    // Arrancar con el primer cuadro de resultado. Entre liquidar la copa y
    // mostrarla aún hay un festejo en tejo o una última caída de argolla.
    bool PresentarPremio(float y){
        if(premioFichas==0)return false;
        if(inicioFiesta<0)inicioFiesta=Time.time;
        float t=Time.time-inicioFiesta;
        if(t>=DuracionFiesta)return false;
        FiestaFichas(premioFichas,y,t,false);
        return true;
    }
    void FiestaFichas(int s,float y,float t,bool repetir){
        bool quieta=CamaraEstable;
        float amplitud=Mathf.Min(1,H/730);
        float salida=quieta?0:Mathf.SmoothStep(0,1,Mathf.InverseLerp(DuracionFiesta-.28f,DuracionFiesta,t));
        float llegada=quieta?1:Mathf.SmoothStep(0,1,t/.19f);
        y+=(1-llegada)*12-salida*14;
        var previo=GUI.color;
        GUI.color=new Color(1,1,1,(1-salida)*llegada);
        Color color=s==1?jade:s==2?new Color32(147,44,104,255):new Color32(188,64,32,255);
        Card(Centrar(y,348,153*amplitud),gold,24);
        Fill(Centrar(y,340,145*amplitud),ink,20);
        Fill(Centrar(y,332,137*amplitud),color,17);
        if(!quieta){
            // Un solo estallido de papelitos. Nada de física ni emisores activos en reposo.
            for(int i=0;i<24;i++){
                float f=(t-.18f-(i%4)*.12f)/1.9f;
                if(f<0 || f>=1)continue;
                float x=200+(i%2==0?-1:1)*(79+(i*19%45)+74*f);
                float alto=(12+(i*29%36)+72*f-142*f*f)*amplitud;
                float a=i+f*9;
                var p=new Vector2(x,y-alto);
                Segmento(p,p+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*7,3.4f,i%3==0?gold:i%3==1?paper:esmalte[i%4]);
            }
        }
        Title(seriesPeon[s],y-48*amplitud,Mathf.RoundToInt(21*amplitud),gold);
        for(int i=0;i<4;i++){
            float tiempo=t-.10f-i*.14f;
            float entrada=quieta?1:Mathf.Clamp01(tiempo/.34f);
            if(entrada<=0)continue;
            float gesto=quieta?0:Mathf.Clamp01((tiempo-.22f)/1.5f);
            float onda=Mathf.Sin(gesto*Mathf.PI);
            float r=amplitud*30*(Mathf.SmoothStep(0,1,entrada)+.23f*Mathf.Sin(entrada*Mathf.PI));
            var p=new Vector2(86+76*i,y+(6+14*(1-entrada)-8*onda)*amplitud);
            Dot(p-Vector2.up*3,r+2,ink);
            Dot(p,r,paper);Dot(p,r*.9f,esmalte[i]);Dot(p,r*.79f,ink);
            BailarFicha(s,i,p-Vector2.up*(r*.12f),r*2.02f,!quieta && tiempo>1.9f && tiempo<2,gesto);
        }
        Title(repetir?"COPA DE "+barrios[s-1]:"¡4 FICHAS NUEVAS DE PARQUÉS!",y+52*amplitud,Mathf.RoundToInt(14*amplitud),paper);
        GUI.color=previo;
    }
}
