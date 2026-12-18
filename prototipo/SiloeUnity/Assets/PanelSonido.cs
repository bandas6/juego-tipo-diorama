using UnityEngine;

public sealed partial class Tejo {
    static readonly string[] canales={"GOLPES","GRADA","AMBIENTE","MÚSICA"};
    Rect BotonRocola=>new Rect(330,16,54,54);
    float PanelY=>Mathf.Max(4,(H-164-464)*.5f);
    Rect ControlAudio(int i,bool subir)=>new Rect(subir?308:128,PanelY+158+i*56,48,48);
    Rect CambiarCancion(bool siguiente)=>new Rect(siguiente?308:44,PanelY+68,48,48);
    Rect TodoAudio=>PausaDeJuego?new Rect(26,PanelY+400,169,48):new Rect(47,PanelY+400,306,48);
    void IconoRocola(){
        var r=BotonRocola;
        Vector2 c=r.center;
        Dot(c+Vector2.up*4,28,ink);Dot(c,28,ink);Dot(c,25,gold);
        Color color=sonido.Silencio||sonido.Nivel(3)==0?red:ink;
        Dot(c+new Vector2(-9,9),5,color);Dot(c+new Vector2(6,6),5,color);
        Fill(new Rect(c.x-8,c.y-9,4,18),color);
        Fill(new Rect(c.x+7,c.y-12,4,18),color);
        Fill(new Rect(c.x-8,c.y-12,19,6),color,1);
    }
    void Flecha(bool siguiente){
        var r=CambiarCancion(siguiente);
        Fill(r,gold,12);
        Punta(r.center,siguiente);
    }
    void Punta(Vector2 centro,bool siguiente){
        var baseUI=GUI.matrix;
        for(int i=-1;i<=1;i+=2){
            GirarUI(baseUI,centro+new Vector2(0,i*5),i*(siguiente?-45:45),new Vector2(16,16));
            Fill(new Rect(7,13.5f,18,5),ink,2);
        }
        GUI.matrix=baseUI;
    }
    void AjustarSonido(Vector2 p){
        if(CambiarCancion(false).Contains(p) || CambiarCancion(true).Contains(p)){
            sonido.musica.Cambiar(p.x<200?-1:1);
            return;
        }
        if(TodoAudio.Contains(p)){
            sonido.Silenciar();
            return;
        }
        for(int i=0;i<canales.Length;i++){
            int delta=ControlAudio(i,true).Contains(p)?1:ControlAudio(i,false).Contains(p)?-1:0;
            if(delta==0)continue;
            if(sonido.Silencio)sonido.Silenciar();
            sonido.Ajustar(i,sonido.Nivel(i)+delta);
            return;
        }
    }
    void PanelSonido(){
        if(leyendoReglas){ReglasEnPausa();return;}
        Fill(new Rect(0,0,400,H),new Color(.09f,.04f,.12f,.65f));
        bool patio=mode==Mode.Patio || mode==Mode.Ciudad;
        Title(patio?"LA ROCOLA":"PAUSA",PanelY+19,31,gold);
        Card(new Rect(26,PanelY+52,348,80),ink,16);
        Flecha(false);Flecha(true);
        Text(new Rect(93,PanelY+61,214,25),mode==Mode.Ciudad?"EN CALI":patio?"EN EL PATIO":"ROCOLA DE LA CANCHA",12,gold);
        Text(new Rect(93,PanelY+84,214,34),sonido.musica.Titulo,sonido.musica.Titulo.Length>=18?12:14,paper);
        Card(new Rect(26,PanelY+146,348,242),ink,16);
        for(int i=0;i<canales.Length;i++){
            Rect menos=ControlAudio(i,false),mas=ControlAudio(i,true);
            float y=menos.center.y;
            Text(new Rect(34,y-20,90,40),canales[i],13,paper);
            Fill(menos,paper,8);Fill(mas,paper,8);
            Fill(new Rect(menos.x+15,y-2,18,4),ink,2);
            Fill(new Rect(mas.x+15,y-2,18,4),ink,2);
            Fill(new Rect(mas.x+22,y-9,4,18),ink,2);
            for(int k=0;k<Sonidos.Pasos;k++){
                float h=15+k*4;
                Fill(new Rect(184+k*23,y+15-h,18,h),!sonido.Silencio && k<sonido.Nivel(i)?gold:new Color(.34f,.24f,.34f),3);
            }
        }
        Button(TodoAudio,sonido.Silencio?"ACTIVAR SONIDO":"SILENCIAR TODO",sonido.Silencio?gold:red,patio?16:13);
        if(!patio)Button(BotonReglas,"CÓMO JUGAR",jade,15);
        Button(PlayButton,patio?"LISTO":"CONTINUAR",gold);
        if(patio)Button(BackButton,"AJUSTES Y PRÁCTICA",uva,15);
        else Button(BackButton,retoIndividual || retoMesa?"VOLVER A RETOS":EnGira?"VER PASAPORTE":enLiga || mesaDesdeCali?"VOLVER A CALI":"VOLVER AL PATIO",red,15);
    }
}
