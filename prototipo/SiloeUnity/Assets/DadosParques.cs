using UnityEngine;

public sealed partial class Tejo {
    void DadoVista(int d,int valor,bool activo,bool usado,bool listo){
        Rect r=DadoParques(d);
        var c=r.center;
        float s=activo?53:47;
        if(!listo)Card(r,activo?gold:usado?ink:uva,15);
        else c.x+=(d==0?1:-1)*(r.width/2-31);
        var original=GUI.matrix;
        float t=leyendoDados && !CamaraEstable?Mathf.Clamp01(pausaParques/.38f):0;
        float giro=(d==0?-1:1)*(listo?9:240*t*t);
        c.y-=Mathf.Abs(Mathf.Sin(t*6.283f))*t*23;
        if(giro!=0){
            GirarUI(original,c,giro,Vector2.one*65);
            c=Vector2.one*65;
        }
        Fill(Cuadro(c+Vector2.up*4,s+2),ink,10);
        Fill(Cuadro(c+Vector2.up*3,s),usado?jade:new Color32(178,120,74,255),10);
        Fill(Cuadro(c,s),usado?apagada:new Color32(255,245,211,255),10);
        Fill(new Rect(c.x-s*.34f,c.y-s*.46f,s*.68f,2),new Color(1,1,1,.7f),1);
        void Punto(float a,float b){
            Vector2 p=c+new Vector2(a,b)*(s*.267f);
            Dot(p+Vector2.up*.8f,s*.085f,paper);
            Dot(p,s*.081f,valor==1?red:ink);
        }
        if(valor==0)Text(Cuadro(c,s),"?",26,ink);
        if(valor%2==1)Punto(0,0);
        if(valor>=2)for(int signo=-1;signo<=1;signo+=2){
            Punto(signo,signo);
            if(valor>=4)Punto(signo,-signo);
            if(valor==6)Punto(signo,0);
        }
        GUI.matrix=original;
        if(usado){
            var check=new Vector2(r.xMax-14,r.y+15);
            Dot(check,10,jade);
            Segmento(check+new Vector2(-5,0),check+new Vector2(-1,4),2.6f,paper);
            Segmento(check+new Vector2(-1,4),check+new Vector2(6,-4),2.6f,paper);
        }
    }
    void ControlesParques(){
        var col=ColumnaParques;
        bool mover=parques.Estado==Parques.Fase.Mover;
        bool listo=!leyendoDados && !mover && pausaParques<=0;
        bool decidir=mover && Humano && animado<0 && !leyendoDados;
        var mensaje=new Rect(col.x,ParquesAncho?155:H-196,col.width,ParquesAncho?67:27);
        string aviso=llevandoPeon?SobreDestino?"SUELTA PARA MOVER":"LLEVA LA FICHA A SU NÚMERO":avisoParques;
        if(!Humano && listo)aviso="TURNO DE "+NombreParques(turn);
        if(ParquesAncho && col.width<305 && aviso.Length>21){
            int corte=aviso.LastIndexOf(' ',Mathf.Min(19,aviso.Length-1));
            if(corte>0)aviso=aviso.Substring(0,corte)+"\n"+aviso.Substring(corte+1);
        }
        Text(mensaje,aviso,aviso.Length>29?12:14,gold);
        for(int i=0;i<2;i++){
            int valor=leyendoDados?1+(i*3+(int)(Time.time*18))%6:parques.Dado(i);
            DadoVista(i,valor,decidir && (!leccionParques || dadoTocado) && dadoActivo==i,
                !listo && !leyendoDados && (parques.Usados&(1<<i))!=0,listo);
        }
        if(listo){
            Button(LanzarDados,Humano?"TIRAR DADOS":"PENSANDO...",Humano?gold:uva,20);
            if(retoIndividual && aceptado)Text(new Rect(col.x,H-29,col.width,27),"META "+Puntaje(visita.marca)+" • VENTAJA "+Puntaje(parques.Ventaja),12,paper);
        }else if(animado>=0){
            PasoEnCurso(col);
        }else if(decidir){
            for(int i=0;i<parques.Piezas;i++){
                Rect r=FichaParques(i);
                bool legal=PuedePeon(i);
                Card(r,legal?jade:ink,14);
                if(PartidaLarga){
                    var p=r.center-Vector2.up*12;
                    MedallonPeon(turn,i,p,15,false);
                    string accion=legal?LeyendaPeon(i).Split(' ')[0]:parques.Avance(turn,i)<0?"CASA":parques.Avance(turn,i)==parques.Llegada?"META":"NO CABE";
                    if(accion=="¡LLEGAS")accion="¡META!";
                    Text(new Rect(r.x,r.y+39,r.width,23),accion,r.width<70?8:11,legal?gold:paper);
                    continue;
                }
                bool corto=r.width<155;
                string detalle=leccionParques && !legal?dadoTocado?"EN ESPERA":"ELIGE DADO":LeyendaPeon(i);
                if(corto && detalle=="¡LLEGAS A META!")detalle="¡META!";
                MedallonPeon(turn,i,new Vector2(r.x+(corto?19:27),r.center.y),corto?14:20,false);
                float dx=corto?33:47;
                Text(new Rect(r.x+dx,r.y+4,r.width-dx,28),NombrePeon(i),corto?10:15,legal?paper:apagada);
                Text(new Rect(r.x+dx,r.y+32,r.width-dx,26),detalle,corto?9:12,legal?gold:paper);
            }
        }else{
            Text(new Rect(col.x,H-86,col.width,48),Humano?(Dos?"JUEGA J"+(turn+1):"TU TURNO"):NombreParques(turn)+" JUEGA",16,paper);
            if(!Humano && !retoIndividual)Text(new Rect(col.x,H-44,col.width,32),TalentoMesa.Pista(IdParques(turn),4)+" • "+TalentoMesa.Nombre(TalentoMesa.Nivel(IdParques(turn))),12,gold);
        }
    }
}
