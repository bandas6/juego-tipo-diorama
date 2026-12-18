using UnityEngine;

public sealed partial class Tejo {
    bool vistaSemana;
    Rect DiaOSemana(bool semana)=>new Rect(semana?204:16,InicioLocal+66,180,45);
    Rect FichaSemanal(int i)=>new Rect(15+i*74,InicioLocal+145,70,53);
    static readonly string[] letrasDia={"L","M","X","J","V","S","D"};
    void PintarCalendario(){
        for(int i=0;i<2;i++){
            bool activa=(i==1)==vistaSemana;
            var r=DiaOSemana(i==1);
            Fill(r,activa?paper:uva,13);
            Text(r,i==0?"HOY":"SEMANA",14,activa?ink:paper);
        }
        float y=InicioLocal+112;
        if(!vistaSemana){
            for(int i=0;i<Negocio.Juegos.Length;i++){
                var r=FilaLocal(i);
                bool hecho=(Local.diarias&(1<<i))!=0;
                bool gana=(Local.triunfos&(1<<i))!=0;
                Text(new Rect(r.x,r.y,88,r.height),Negocio.Juegos[i],15,paper);
                Text(new Rect(r.x+88,r.y,111,r.height),hecho?"LISTO":"JUEGA +10",13,hecho?gold:paper);
                Text(new Rect(r.x+199,r.y,162,r.height),gana?"PRIMER TRIUNFO":"1ª VICTORIA +15",12,gana?gold:paper);
                if(i+1<Negocio.Juegos.Length)Fill(new Rect(r.x,r.yMax-1,365,1),uva);
            }
            Text(Centrar(H-104,370,29),Local.mechaDiaria?"MECHA DEL DÍA • +5 GANADAS":"REVIENTA UNA MECHA EN TEJO • +5",14,gold);
            return;
        }
        Text(Centrar(y+15,378,28),"JUEGA LOS CINCO CONTRA LA CPU",14,paper);
        for(int i=0;i<5;i++){
            bool hecho=(Local.juegosSemana&(1<<i))!=0;
            var r=FichaSemanal(i);
            Fill(r,hecho?jade:uva,10);
            Text(new Rect(r.x,r.y,r.width,29),Negocio.Juegos[i],i>1?11:13,paper);
            Text(new Rect(r.x,r.y+24,r.width,26),hecho?"LISTO":"JUGAR",11,hecho?paper:gold);
        }
        Text(Centrar(y+104,373,24),"JUEGA EN 3 DÍAS DISTINTOS   •   "+Mathf.Min(3,Local.DiasJugados)+" / 3",14,paper);
        for(int i=0;i<7;i++){
            bool hecho=(Local.diasSemana&(1<<i))!=0;
            var r=new Rect(23+i*51,y+122,46,36);
            if(i==Local.DiaSemana)Fill(new Rect(r.x-3,r.y-3,52,42),gold,11);
            Fill(r,hecho?jade:uva,9);
            Text(r,letrasDia[i],16,paper);
        }
        int vueltas=Local.semanasCompletas;
        string premio=Local.VueltaLista && vueltas>0 && vueltas<=3?Negocio.Cometas[vueltas]+" EN ESTILO":
            vueltas<3?"SIGUE • "+Negocio.Cometas[vueltas+1]:"3 COMETAS EN ESTILO";
        Text(Centrar((y+161+H-80)*.5f,374,28),"VUELTAS "+vueltas+"   •   "+premio,13,gold);
    }
    void IrDesdeCalendario(int juego){
        mode=Mode.Patio;VistaPatio();
        Visitar(juego==0?EstacionesPatio.Lugar.Tejo:juego==1?EstacionesPatio.Lugar.Sapo:
                juego==2?EstacionesPatio.Lugar.Domino:juego==3?EstacionesPatio.Lugar.Billar:EstacionesPatio.Lugar.Parques);
    }
}
