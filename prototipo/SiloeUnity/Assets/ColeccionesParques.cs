using UnityEngine;

public sealed partial class Tejo {
    static readonly string[] seriesPeon={"DE LA CASA","FAUNA COLOMBIANA","CULTURA DE BARRIO","GASTRONOMÍA"};
    static readonly string[,] nombresPeon={
        {"TUCÁN","RANA","JAGUAR","OSO"},
        {"GUACAMAYA","CHIGÜIRO","TORTUGA","TITÍ"},
        {"RADIO","TROMPO","COMETA","BALÓN"},
        {"AREPA","TINTO","EMPANADA","AGUACATE"}
    };
    int IndicePeon(int i)=>!PartidaLarga && liga.segundoDuo?i+2:i;
    string NombrePeon(int i)=>nombresPeon[liga.fichasParques,IndicePeon(i)];
    bool viendoFichas,otroDuo;
    int muestraFichas,premioFichas;
    // Sapo tiene su propio respaldo. Consultar las tres ligas después de cargarlas
    // permite reconocer copas antiguas sin duplicar el inventario ni los pagos.
    int CopasBarrio(int z)=>liga.Copas(z)+ligaSapo.Copas(z)+LigaMesa.Copas(z);
    bool TengoSerie(int s)=>s==0 || s>=1 && s<=3 && CopasBarrio(s-1)>0;
    int PremioDeFichas(int z)=>CopasBarrio(z)==1?z+1:0;
    bool SerieNueva(int s)=>s>0 && TengoSerie(s) && (liga.fichasVistas&(1<<s))==0;
    int FichasNuevas{
        get{
            for(int s=1;s<=3;s++)if(SerieNueva(s))return s;
            return 0;
        }
    }
    void ValidarFichasParques(){
        if(!TengoSerie(liga.fichasParques)){liga.fichasParques=0;liga.segundoDuo=false;}
        liga.fichasVistas&=14;
    }
    Rect EntradaFichas=>Centrar((H*.62f+PlayButton.y)/2+16,370,Mathf.Clamp(PlayButton.y-H*.62f-46,44,62));
    float InicioSeries=>222+(H-600)*.28f;
    float PasoSerie=>(H-InicioSeries-95)/4;
    Rect FilaSerie(int s)=>Centrar(InicioSeries+(s+.5f)*PasoSerie,364,PasoSerie-12);
    Rect UsarSerie=>Centrar(H-48,358,56);
    bool CambioDeSerie=>muestraFichas!=liga.fichasParques || !mesaTradicional && otroDuo!=liga.segundoDuo;
    Rect DuoRapido(int duo)=>new Rect(22+182*duo,InicioSeries-133,174,123);
    void TocarFichas(Vector2 p){
        if(EnRepeticion){inicioRepeticion=-1;return;}
        if(muestraFichas>0 && TengoSerie(muestraFichas) && RepetirFiesta.Contains(p)){
            inicioRepeticion=Time.time;
            return;
        }
        if(Volver.Contains(p)){viendoFichas=false;return;}
        for(int s=0;s<=3;s++)if(FilaSerie(s).Contains(p)){muestraFichas=s;return;}
        if(!mesaTradicional && TengoSerie(muestraFichas)){
            for(int d=0;d<2;d++)if(DuoRapido(d).Contains(p)){otroDuo=d==1;return;}
        }
        if(!UsarSerie.Contains(p) || !TengoSerie(muestraFichas))return;
        if(CambioDeSerie){
            liga.fichasParques=muestraFichas;
            liga.segundoDuo=otroDuo;
            if(muestraFichas!=0)liga.fichasVistas|=1<<muestraFichas;
            GuardarLocal();
        }
        viendoFichas=false;
    }
    void Muestrario(int s,float x,float y,float ancho){
        for(int i=0;i<4;i++)Dibujo(Efigie(s,i,false),Cuadro(new Vector2(x+i*ancho,y),ancho+3));
    }
    void AccesoFichas(){
        var r=EntradaFichas;
        float y=(H*.62f+r.y)*.5f;
        Text(Centrar(y-9,390,18),mesaTradicional?"4 FICHAS • 68 CASILLAS • CON PARES SALEN TODAS":"2 FICHAS • 44 CASILLAS • CON PARES SALE LA OTRA",11,gold);
        Text(Centrar(y+8,390,18),"La estrella protege. Llega con número exacto.",11,paper);
        Card(r,jade,14);
        Text(new Rect(r.x,r.y,155,r.height),FichasNuevas!=0?"¡NUEVAS FICHAS!":"MIS FICHAS",FichasNuevas!=0?14:17,paper);
        if(mesaTradicional)Muestrario(liga.fichasParques,184,r.center.y,40);
        else for(int i=0;i<2;i++)
            Dibujo(Efigie(liga.fichasParques,(liga.segundoDuo?2:0)+i,false),Cuadro(new Vector2(211+56*i,r.center.y),r.height));
        Dot(new Vector2(358,r.center.y),16,gold);
        Segmento(new Vector2(354,r.center.y-7),new Vector2(362,r.center.y),4,ink);
        Segmento(new Vector2(362,r.center.y),new Vector2(354,r.center.y+7),4,ink);
    }
    void MostrarFichas(){
        PrepararTapete();
        Fill(new Rect(0,0,400,H),ink);
        GUI.DrawTexture(new Rect(-margenUI.x,-margenUI.y,400+2*margenUI.x,H+margenUI.y),fieltro,ScaleMode.StretchToFill,true,0,new Color32(20,92,90,255),0,0);
        Banderas(-44);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Title("MIS FICHAS",43,26,gold);
        int s=muestraFichas,total=0;
        if(s>0 && TengoSerie(s)){
            Card(RepetirFiesta,gold,14);
            IconoCiudad("copa",RepetirFiesta.center-Vector2.up*10,24,ink);
            Text(new Rect(312,48,73,21),"FIESTA",12,ink);
        }
        for(int k=1;k<=3;k++)if(TengoSerie(k))total++;
        Title(total+" DE 3 COLECCIONES GANADAS",67,12,paper);
        bool elegirDuo=!mesaTradicional && TengoSerie(s);
        float y=elegirDuo?DuoRapido(0).y+42:InicioSeries*.56f+24;
        if(!elegirDuo || H>705)Title(seriesPeon[s],elegirDuo?(DuoRapido(0).y+75)*.5f:(y+48)*.5f,18,gold);
        if(elegirDuo)for(int d=0;d<2;d++){
            var r=DuoRapido(d);
            bool elegido=d==(otroDuo?1:0);
            Fill(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),elegido?gold:ink,16);
            Fill(r,elegido?uva:ink,14);
            Text(new Rect(r.x,r.yMax-23,r.width,22),elegido?"DÚO RÁPIDO":"ELEGIR DÚO",12,elegido?gold:paper);
        }
        for(int i=0;i<4;i++){
            float x=65+i*90;
            float salto=CamaraEstable?0:Mathf.Sin(Time.time*3-i)*2;
            Vector2 p=new Vector2(x,y+salto);
            Dot(p+Vector2.up*4,36,ink);
            Dot(p,35,paper);Dot(p,32,esmalte[i]);Dot(p,28,ink);
            bool guino=!CamaraEstable && Mathf.Repeat(Time.time+i*.83f,4.1f)<.115f;
            BailarFicha(s,i,p-Vector2.up*4,71,guino,FaseDeAlbum(i));
            Text(new Rect(x-45,y+(elegirDuo?36:39),90,22),nombresPeon[s,i],12,paper,true);
        }
        for(int k=0;k<4;k++){
            var r=FilaSerie(k);
            bool foco=k==s,libre=TengoSerie(k);
            if(foco)Fill(new Rect(r.x-4,r.y-4,r.width+8,r.height+8),gold,17);
            Fill(r,foco?uva:ink,14);
            float cy=r.center.y;
            Muestrario(k,41,cy,39);
            Text(new Rect(175,cy-24,203,25),seriesPeon[k],15,paper);
            string nota=!libre?"COPA DE "+barrios[k-1]:k==liga.fichasParques?"EN USO":SerieNueva(k)?"¡NUEVA!":"DISPONIBLE";
            Text(new Rect(175,cy,203,24),nota,12,libre?gold:new Color32(222,185,216,255));
        }
        if(TengoSerie(s))Button(UsarSerie,CambioDeSerie?"USAR ESTAS FICHAS":"VOLVER AL PARQUÉS",gold,19);
        else{
            Card(UsarSerie,ink,16);
            Title("GANA UNA COPA EN "+barrios[s-1],H-59,16,gold);
            Title("TEJO, SAPO O DOMINÓ POR PAREJAS",H-36,13,paper);
        }
        if(EnRepeticion){
            Fundir(.82f);
            FiestaFichas(s,H*.47f,Time.time-inicioRepeticion,true);
            Title("TOCA PARA VOLVER",H*.47f+108,14,paper);
        }
    }
}
