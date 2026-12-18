using UnityEngine;

public sealed partial class Tejo {
    // El paño rodea la malla de Blender. Dejar libre el centro permite que
    // el tablero y la vista del patio compartan hasta el último bisel.
    void MarcoParques(){
        PrepararTapete();
        Rect r=AreaTablero;
        float x=-margenUI.x,y=-margenUI.y;
        float w=ParquesAncho?AnchoVista:400;
        var tono=new Color32(20,92,90,255);
        void Tapizar(Rect zona){
            if(zona.width<=0 || zona.height<=0)return;
            Rect uv=new Rect((zona.x-x)/(w-2*x),1-(zona.yMax-y)/(H-y),zona.width/(w-2*x),zona.height/(H-y));
            var previo=GUI.color;
            GUI.color=tono;
            GUI.DrawTextureWithTexCoords(zona,fieltro,uv);
            GUI.color=previo;
        }
        Tapizar(new Rect(x,y,w-2*x,r.y-y+1));
        Tapizar(new Rect(x,r.yMax-1,w-2*x,H-r.yMax+1));
        Tapizar(new Rect(x,r.y,r.x-x+1,r.height));
        Tapizar(new Rect(r.xMax-1,r.y,w-x-r.xMax+1,r.height));
        Fill(new Rect(r.x+2,r.yMax-1,r.width-4,6),new Color32(74,28,28,255),2);
        Fill(new Rect(r.x+4,r.yMax+4,r.width-8,4),new Color(0,0,0,.33f),2);
        if(cierreParques)return;
        var c=ColumnaParques;
        if(ParquesAncho){
            Fill(new Rect(c.x-10,0,c.width+22-x,H),new Color32(37,22,44,255));
            Dibujo(riel,new Rect(c.x-12,0,6,H));
            Fill(new Rect(c.x-12,0,1,H),fileteMesa);
        }else{
            Dibujo(riel,new Rect(0,y,400,7));
            Fill(new Rect(0,y+6,400,1),fileteMesa);
            Fill(new Rect(0,H-199,400,199),new Color32(37,22,44,255));
            Dibujo(riel,new Rect(0,H-203,400,9));
            Fill(new Rect(0,H-195,400,1),fileteMesa);
        }
    }
    void MarcadorParques(){
        var columna=ColumnaParques;
        for(int j=0;j<2;j++){
            float ancho=ParquesAncho?(columna.width-8)*.5f:151;
            var r=ParquesAncho?new Rect(columna.x+j*(ancho+8),70,ancho,82):new Rect(74+j*158,13,ancho,57);
            bool juega=turn==j;
            Color equipo=j==0?gold:new Color32(219,47,65,255);
            Card(r,juega?equipo:ink,15);
            int id=j==0?jugador:Rival;
            var c=juega && j==0?ink:paper;
            float lado=ParquesAncho?42:49;
            var cara=new Vector2(r.x+lado/2+5,r.y+27);
            RetratoMesa(id,Cuadro(cara,lado),cierreParques && parques.Ganador==j);
            string nombre=j==0 && !Dos?"TÚ":Nombres[id];
            Rect nombreR=ParquesAncho?new Rect(r.x,r.y+50,r.width,27):new Rect(r.x+53,r.y+5,96,22);
            Text(nombreR,nombre,nombre.Length>9?10:13,c);
            float cx=ParquesAncho?r.x+47+(r.width-47)/2:r.x+101;
            float cy=ParquesAncho?r.y+26:r.y+41;
            if(ParquesAncho && ancho>=144){
                Text(new Rect(r.x+52,r.y+9,40,35),parques.EnMeta(j)+"/2",14,c);
                cx=r.xMax-30;
            }
            for(int i=0;i<2;i++){
                var p=new Vector2(cx+(i==0?-12:12),cy);
                Dot(p,9,juega?ink:equipo);
                if(parques.Avance(j,i)==Parques.Meta)IconoCiudad("casa",p,13,paper);
                else Dot(p,6,juega?equipo:ink);
            }
        }
    }
    void CabeceraParques(){
        string titulo=retoIndividual?"VENTAJA "+Puntaje(parques.Ventaja):"PARQUÉS  •  "+Mathf.Max(1,parques.Tiradas);
        if(leccionParques){
            if(ParquesAncho){
                Button(SalirEnsayo,"SALTAR",uva,13);
                Text(new Rect(ColumnaParques.x+80,12,ColumnaParques.width-80,46),"PRÁCTICA",16,gold);
                Text(new Rect(ColumnaParques.x,65,ColumnaParques.width,86),parques.Usados==0?"CON PARES SALES\nDE CASA Y REPITES":"TRES PASOS MÁS\nHASTA LA ESTRELLA",15,paper);
            }else TituloEnsayo("PARQUÉS",cierreParques?"3 + 3 • SEIS PASOS AL SEGURO":
                parques.Usados==0?"CON PARES SALES DE CASA Y REPITES":"TRES PASOS MÁS HASTA LA ESTRELLA");
        }else{
            Card(PausaMesa,ink);
            if(cierreParques){Fill(PausaMesa,paper,9);Dibujo(Arte("volver"),Cuadro(PausaMesa.center,28));}
            else for(int i=0;i<2;i++)Fill(new Rect(PausaMesa.center.x+i*12-9,PausaMesa.center.y-11,6,22),paper,1);
            MarcadorParques();
            if(ParquesAncho)Text(new Rect(ColumnaParques.x+49,12,ColumnaParques.width-49,46),titulo,16,gold);
        }
        if(cierreParques || ParquesAncho)return;
        var a=AreaTablero;
        if(a.y>119){
            float y=(a.y+74)*.5f;
            Title(retoIndividual?titulo:"PARQUÉS   •   TIRADA "+Mathf.Max(1,parques.Tiradas),y,17,gold);
            string pista=parques.Estado==Parques.Fase.Mover && Humano?"TOCA O ARRASTRA TU FICHA":
                Humano?"LAS ESTRELLAS SON SEGUROS":"TURNO DE "+Nombres[Rival];
            if(!leccionParques)Title(pista,(a.yMax+H-200)*.5f,13,paper);
        }
    }
    void MedallonPeon(int j,int i,Vector2 p,float r,bool legal){
        Color color=j==0?gold:new Color32(237,48,63,255);
        if(legal){
            Dot(p,r+3.2f,ink);
            Dot(p,r+2.2f,new Color32(84,255,211,255));
        }
        Dot(p+Vector2.up*2.2f,r+.8f,ink);
        Dot(p+Vector2.up*1.5f,r,j==0?new Color32(181,88,13,255):new Color32(122,19,47,255));
        Dot(p,r+.55f,ink);
        Dot(p,r-.7f,paper);
        Dot(p+Vector2.up*.65f,r-1.6f,color);
        Text(Cuadro(p,r*2.15f),(i+1).ToString(),Mathf.RoundToInt(r*1.23f),j==0?ink:paper);
    }
    void Peones(){
        bool mostrar=pausaParques<=0 && Humano && parques.Estado==Parques.Fase.Mover;
        if(mostrar)for(int i=0;i<2;i++){
            if(!PuedePeon(i) || llevandoPeon && i!=peonEnMano)continue;
            var destino=MetaPeon(i);
            for(int k=1;k<parques.Dado(dadoActivo);k++){
                var paso=SitioParques(turn,i,parques.Avance(turn,i)+k);
                Dot(paso,3.8f,ink);Dot(paso,2.3f,paper);
            }
            bool captura=parques.CapturaPosible(dadoActivo,i);
            bool juntar=parques.Avance(turn,i)+parques.Dado(dadoActivo)==parques.Avance(turn,1-i);
            var tono=captura?new Color32(255,98,57,255):new Color32(44,247,196,255);
            float l=Celda*(captura || juntar?1.28f:.93f);
            Fill(Cuadro(destino,l),ink,5);
            Fill(Cuadro(destino,l-3),tono,4);
            if(!captura && !juntar){
                bool juntos=!llevandoPeon && PuedePeon(1-i) && destino==MetaPeon(1-i);
                Text(Cuadro(destino,l),juntos?"?":(i+1).ToString(),Mathf.RoundToInt(l*.58f),ink);
            }
        }
        for(int j=0;j<2;j++)for(int i=0;i<2;i++){
            Vector2 p=CentroPeon(j,i,out float r);
            if(animado==i && j==turn && !leyendoDados && !CamaraEstable){
                float extra=parques.Corono || parques.Capturas>0?.36f:0;
                float t=Mathf.Clamp01((tiempoPaso+.16f+extra-pausaParques)/tiempoPaso)*(destinoPaso-origenPaso);
                if(t<destinoPaso-origenPaso){
                    int salto=Mathf.FloorToInt(t);
                    p=Vector2.Lerp(SitioParques(j,i,origenPaso+salto),SitioParques(j,i,origenPaso+salto+1),t-salto);
                    p.y-=Mathf.Sin((t-salto)*Mathf.PI)*7;
                }
            }
            if(animado>=0 && j!=turn && (regresandoACasa&(1<<i))!=0 && !CamaraEstable){
                float t=Mathf.SmoothStep(0,1,(.52f-pausaParques)/.36f);
                p=Vector2.Lerp(SitioParques(turn,animado,destinoPaso),p,t);
                p.y-=Mathf.Sin(t*Mathf.PI)*27;
            }
            if(llevandoPeon && j==turn && i==peonEnMano)Dot(p,r*.74f,ink);
            else MedallonPeon(j,i,p,r,mostrar && j==turn && PuedePeon(i));
        }
        if(llevandoPeon){
            MedallonPeon(turn,peonEnMano,dedoPeon+Vector2.down*34,18,SobreDestino);
            Dot(dedoPeon,5,SobreDestino?gold:ink);
        }
    }
}
