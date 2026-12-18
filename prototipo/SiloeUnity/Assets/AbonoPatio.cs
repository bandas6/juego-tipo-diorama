using UnityEngine;

public sealed partial class Tejo {
    bool viendoAbono;
    bool SaldoEnCabecera=>fichaLocal==1 && InicioLocal<156;
    Rect VerAbono=>SaldoEnCabecera?new Rect(84,23,262,48):new Rect(76,62,248,47);
    Rect CerrarAbono=>Centrar(H-53,348,58);
    void SaldoLocal(){
        var r=VerAbono;
        Fill(r,ink,14);
        Dot(new Vector2(r.x+20,r.center.y),10,gold);
        Dot(new Vector2(r.x+20,r.center.y),6,new Color32(218,128,24,255));
        if(Local.monedas+Local.reputacion>9999){
            Text(Centrar(r.y+13,175,21),Local.monedas+" MONEDAS",13,gold);
            Text(Centrar(r.y+33,175,21),Local.reputacion+" FAMA",12,paper);
        }else Text(Centrar(r.center.y,188,42),Local.monedas+" MONEDAS  •  "+Local.reputacion+" FAMA",12,paper);
        Text(new Rect(r.xMax-30,r.y,28,r.height),">",19,gold);
    }
    void PintarAbono(){
        Fill(new Rect(0,0,400,H),new Color(.09f,.035f,.14f,.97f));
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Title("MIS MONEDAS",47,22,gold);
        bool tiene=pago.bruto>0;
        Title(tiene?"ÚLTIMO ABONO • "+Negocio.Juegos[pago.juego]:"JUEGA CONTRA LA CPU",H*.166f,17,paper);
        float paso=H*.08f;
        void Fila(int i,string concepto,string detalle,int valor,bool ganado){
            float y=H*.239f+i*paso;
            var r=Centrar(y,364,paso-5);
            Fill(r,tiene && ganado?jade:uva,11);
            Text(new Rect(26,y-22,260,24),concepto,14,paper);
            Text(new Rect(26,y+1,260,20),detalle,11,paper);
            Text(new Rect(282,y-21,94,42),tiene && !ganado?"0":"+"+valor,19,gold);
        }
        if(tiene){
            Fila(0,pago.resultado>0?"VICTORIA":pago.resultado==0?"EMPATE":"DERROTA",
                "Por el resultado del duelo",pago.porJugar,true);
        }else{
            for(int i=0;i<3;i++){
                float y=H*.239f,x=18+i*123;
                Fill(new Rect(x,y-(paso-5)*.5f,118,paso-5),uva,11);
                Text(new Rect(x,y-21,118,20),i==0?"GANAS":i==1?"EMPATAS":"PIERDES",12,paper);
                Text(new Rect(x,y-3,118,25),"+"+Negocio.PorJugar(1-i),17,gold);
            }
        }
        Fila(1,"JUEGO DEL DÍA","Una vez al día en cada juego",Negocio.BonoDia,pago.hoy);
        Fila(2,"PRIMERA VICTORIA","Una sola vez por juego",Negocio.BonoVictoria,pago.primera);
        Fila(3,"MECHA DEL DÍA","La primera en tejo",Negocio.BonoMecha,pago.mecha);
        Fila(4,"COPA GANADA","Al completar los cinco duelos",Negocio.BonoCopa,pago.copa);
        Fila(5,"VUELTA SEMANAL","Cinco juegos y tres días distintos",Negocio.BonoVuelta,pago.vuelta);
        string total=tiene?"ABONO +"+pago.monedas+"   •   SALDO "+Local.monedas:"SALDO "+Local.monedas+" MONEDAS";
        Title(total,H*.734f,17,gold);
        string pista=tiene?(pago.monedas<pago.bruto?"Límite de saldo alcanzado":"Último duelo con premio de esta sesión"):
            "Recibes monedas aunque pierdas";
        Title(pista,H*.789f,12,paper);
        Title("Práctica, retos y duelos locales sin monedas",H*.832f,12,paper);
        Button(CerrarAbono,"VOLVER A MI LOCAL",gold,18);
    }
}
