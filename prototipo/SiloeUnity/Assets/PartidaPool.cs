using UnityEngine;

public sealed partial class Tejo {
    enum VarianteBillar { Bandas, Libre, Ocho, Nueve }
    VarianteBillar variante,modalidadActiva;
    static bool EsPool(VarianteBillar modo)=>modo==VarianteBillar.Ocho || modo==VarianteBillar.Nueve;
    static readonly string[] modalidades={"3 BANDAS","LIBRE","BOLA 8","BOLA 9"};
    string NombreBillar=>modalidadActiva==VarianteBillar.Bandas?"TRES BANDAS":modalidadActiva==VarianteBillar.Libre?"CARAMBOLA LIBRE":modalidades[(int)modalidadActiva];
    PoolBarrio pool;
    bool colocandoBlanca;
    Vector2 Tiradora=>pool!=null?pool.p[0]:carambola.p[turn];
    void ColocarBillar(float retiro){
        if(pool!=null)salon.Colocar(pool,dirBillar,colocandoBlanca?-1:retiro,efectoTaco);
        else salon.Colocar(carambola,turn,dirBillar,retiro,efectoTaco);
    }
    Rect OpcionBillar(int i)=>new Rect(9+97*i,Mathf.Max(140,H*.257f-22),91,44);
    void MostrarVariante(){
        if(salon==null)salon=new MuebleBillar(piezas.solar.transform);
        if(EsPool(variante))salon.Colocar(new PoolBarrio(variante==VarianteBillar.Nueve),Vector2.up,-1);
        else salon.Colocar(new TresBandas(),0,Vector2.up,-1);
    }
    void SalidaBillar(){
        for(int i=0;i<3;i++)Button(OpcionSalon(i),barrios[i],barrioBillar==i?gold:ink,i==2?12:14);
        for(int i=0;i<4;i++)Button(OpcionBillar(i),modalidades[i],(int)variante==i?jade:ink,13);
        float y=H*.697f;
        Card(Centrar(y,376,86),ink,14);
        if(variante==VarianteBillar.Bandas){
            Text(new Rect(17,y-37,235,26),"TRES BANDAS • 5 TIROS",15,gold);
            Text(new Rect(17,y-12,235,24),"Rebota al menos tres veces",12,paper);
            Text(new Rect(17,y+10,235,24),"antes de tocar la segunda bola.",11,paper);
            Button(EntrenarBillar,"ENSAYAR",jade,14);
        }else if(variante==VarianteBillar.Libre){
            Title("CARAMBOLA LIBRE • 5 TIROS POR PERSONA",y-24,14,gold);
            Title("Toca las otras dos bolas en un tiro. Sin mínimo de bandas.",y,11,paper);
            Title(Dos?"J1 usa la blanca. J2, la amarilla.":"Tú usas la blanca. Tu rival, la amarilla.",y+22,12,paper);
        }else{
            bool nueve=variante==VarianteBillar.Nueve;
            Title(nueve?"BOLA 9 • POR ORDEN":"BOLA 8 • LISAS Y RAYADAS",y-24,16,gold);
            Title(nueve?"Toca primero la bola de menor número.":"La primera que metas tras el saque define tu grupo.",y,12,paper);
            Title(nueve?"Gana quien meta la 9, incluso por combinación.":"Mete las tuyas y luego la negra. Si te adelantas, pierdes.",y+22,11,paper);
        }
    }
    void FinGolpePool(){
        balance[turn].aciertos+=pool.Metidas;
        if(pool.Falta)balance[turn].faltas++;
        int actor=turn==0?jugador:Rival;
        if(pool.Ganador==turn || pool.Repite){
            sonido.CelebrarDomino(actor);
            Expresar(actor,Animo.Aplauso);
            Expresar(turn==0?Rival:jugador,Animo.Susto);
        }else if(pool.Falta || pool.Ganador>=0)Expresar(actor,Animo.Pena);
        faseBillar=FaseBillar.Resultado;
        aperturaBillar=1;
        ActualizarVistaBillar();
        esperaBillar=1.75f;
    }
    void SiguientePool(){
        if(pool.Ganador>=0){
            points[pool.Ganador]=1;
            faseBillar=FaseBillar.Final;
            if(Dos)serieLocal.Anotar(points[0],points[1]);
            else Pagar(3,points[0].CompareTo(points[1]),false);
            sonido.musica.Final(points[0],points[1]);
            return;
        }
        round++;
        if(!pool.Repite)turn=1-turn;
        if(pool.Falta && !Humano)pool.UbicarCPU(turn);
        TurnoBillar();
        if(pool.Repite)entregar=false;
    }
    Rect SeguirPool=>BillarAncho?new Rect(AnchoVista-136,350,124,44):Centrar(H-28,225,43);
    Rect ConfirmarBlanca=>BillarAncho?CentroAncho(372,190,44):Centrar(H-44,258,52);
    void MoverBlanca(Vector2 p,bool down,bool held){
        if(down && ConfirmarBlanca.Contains(p)){
            colocandoBlanca=false;
            CancelarTaco();
            ColocarBillar(RetiroTaco);
            ActualizarVistaBillar();
        }else if((down || held) && ZonaBillar.Contains(p)){
            var q=DesdePano(p);
            if(pool.ColocarBlanca(q)){
                dirBillar=pool.Apuntar(turn,false,out fuerzaBillar);
                ColocarBillar(-1);
            }
        }
    }
    string ObjetivoPool(int j){
        if(pool.Ganador>=0)return NombreBillar;
        if(pool.nueve)return "PRIMERO LA "+pool.Menor;
        if(pool.GrupoUno==0)return pool.Tiros==0?"SAQUE":"MESA ABIERTA";
        if(pool.Restan(j)==0)return "A POR LA 8";
        return (pool.Grupo(j)==1?"LISAS":"RAYADAS")+" • "+pool.Restan(j);
    }
    void FichaPool(Vector2 p,int n,float r){
        Dot(p,r+1,paper);
        Dot(p,r,MuebleBillar.Colores[n>8?n-8:n]);
        if(n>8)for(int s=-1;s<=1;s+=2)Fill(new Rect(p.x-r*.6f,p.y+s*r*.72f-r*.12f,r*1.2f,r*.24f),paper,2);
        Dot(p,r*.64f,paper);
        Text(Cuadro(p,2*r),n.ToString(),(int)(r*.93f),ink);
    }
    void MarcadorPool(){
        Card(new Rect(72,13,314,55),ink,15);
        for(int j=0;j<2;j++){
            float x=99+j*228;
            bool activo=pool.Ganador>=0?pool.Ganador==j:j==turn;
            RetratoMesa(j==0?jugador:Rival,Cuadro(new Vector2(x,40),39),activo);
            Text(new Rect(x+19,18,39,44),Dos?"J"+(j+1):j==0?"TÚ":"CPU",12,activo?gold:paper);
            if(activo)Fill(new Rect(x-14,63,65,3),gold,2);
        }
        Text(new Rect(148,15,127,22),NombreBillar,12,paper);
        Text(new Rect(148,34,127,29),ObjetivoPool(turn),13,gold);
        if(faseBillar==FaseBillar.Apuntar && Humano && !colocandoBlanca && !entregar){
            int n=pool.Guia(dirBillar,out _);
            if(n!=0){
                var p=new Vector2(291,39);
                Dot(p,18,pool.Legal(turn,n)?jade:red);
                FichaPool(p,n,14);
            }
        }else if(pool.Ganador<0 && (pool.nueve || pool.GrupoUno>0 && pool.Restan(turn)==0))
            FichaPool(new Vector2(294,39),pool.nueve?pool.Menor:8,14);
    }
    void GuiaPool(){
        Vector2 Pantalla(Vector2 p)=>VistaTaco?Project(salon.Mundo(p)):PosBillar(p);
        float Radio(Vector2 p)=>VistaTaco?Vector2.Distance(Pantalla(p),Project(salon.Mundo(p)+court.cam.transform.right*TresBandas.Radio)):EscalaBillar*TresBandas.Radio;
        int n=pool.Guia(dirBillar,out var fin);
        var a=Pantalla(Tiradora);
        var b=Pantalla(fin);
        var d=(b-a).normalized;
        float r=Radio(fin);
        bool legal=n>0 && pool.Legal(turn,n);
        Color color=n==0?paper:legal?gold:red;
        if(Vector2.Distance(a,b)>Radio(Tiradora)+r+4){
            Segmento(a+d*(Radio(Tiradora)+2),b-d*r,1.6f,paper);
            Dot(b,r+1,color);
            Dot(b,Mathf.Max(1,r-1),salon.FondoPaño);
        }
        if(n==0){
            if(efectoTaco.x==0)return;
            for(int k=0;k<6;k++)if((fin-PoolBarrio.Boca(k)).sqrMagnitude<.011f)return;
            var hacia=Mathf.Abs(fin.x)>=TresBandas.X-.0001f?
                Vector2.left*Mathf.Sign(fin.x):Vector2.down*Mathf.Sign(fin.y);
            var rebote=GiroBillar.Prever(dirBillar,Vector2.Distance(fin,Tiradora),fuerzaBillar,efectoTaco,hacia,true);
            FlechaTaco(b,Pantalla(fin+rebote),gold,r);
            return;
        }
        var objetivo=pool.p[n];
        var normal=(objetivo-fin).normalized;
        var salida=GiroBillar.Prever(dirBillar,Vector2.Distance(fin,Tiradora),fuerzaBillar,efectoTaco,normal,false);
        FlechaTaco(b,Pantalla(fin+salida),paper,r);
        FlechaTaco(Pantalla(objetivo),Pantalla(objetivo+normal*.23f),color,Radio(objetivo));
    }
    void PintarPool(bool listo){
        if(listo && Humano){
            Fill(new Rect(0,H-97,400,100),ink,17);
            if(colocandoBlanca){
                Title("BLANCA EN MANO • TOCA EL PAÑO PARA UBICARLA",H-81,12,gold);
                Button(ConfirmarBlanca,"APUNTAR",jade,16);
            }else{GuiaPool();PanelTaco();}
            return;
        }
        Fill(new Rect(0,H-110,400,115),ink,17);
        bool fin=faseBillar==FaseBillar.Resultado;
        Title(fin?pool.Motivo:listo?Nombres[Rival]+" APUNTA":"BOLAS EN JUEGO",H-87,18,gold);
        Title(fin && pool.Falta && pool.Ganador<0?"FALTA • BLANCA EN MANO":listo?ObjetivoPool(turn):
            "PRIMER TOQUE  "+(pool.Primera==0?"—":pool.Primera.ToString())+"     •     ENTRARON  "+pool.Metidas,EsperarBillar?H-64:H-55,13,paper);
        if(EsperarBillar)Button(SeguirPool,"SEGUIR",gold,16);
        else if(!fin)Title("TIRO "+(listo?pool.Tiros+1:pool.Tiros),H-26,12,paper);
    }
}
