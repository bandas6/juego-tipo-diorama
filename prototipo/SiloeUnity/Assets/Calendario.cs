using UnityEngine;

public sealed partial class Tejo {
    bool vistaSemana,relojAnterior;
    Rect DiaOSemana(bool semana)=>new Rect(semana?204:16,InicioLocal+66,180,45);
    Rect FichaSemanal(int i)=>new Rect(15+i*74,InicioLocal+157,70,60);
    static readonly string[] letrasDia={"L","M","X","J","V","S","D"};
    void RevisarFecha(int fecha){
        Local.NuevoDia(fecha);
        relojAnterior=fecha<Local.dia;
        actualizarMetas=Time.unscaledTime+1;
    }
    bool VerCometa=>vistaSemana && Local.VueltaLista && Local.semanasCompletas>=1 && Local.semanasCompletas<=3;
    int Sugerido=>relojAnterior?-1:Local.Sugerir(vistaSemana);
    string EncabezadoMetas(){
        if(relojAnterior)return "FECHA ANTERIOR • CALENDARIO EN PAUSA";
        if(!vistaSemana)return "HOY "+Local.JuegosDelDia+" / 5   •   +10 POR JUEGO VS. CPU";
        if(Local.VueltaLista)return "¡VUELTA COMPLETA! +40 GANADAS";
        return Local.AlcanzaSemana?"LUN A DOM • VUELTA +40 MONEDAS":"NUEVA VUELTA EL LUNES";
    }
    string AccionMetas(){
        if(VerCometa)return "VER COMETA "+Negocio.Cometas[Local.semanasCompletas];
        int juego=Sugerido;
        if(juego>=0)return "IR A "+Negocio.Juegos[juego];
        if(!vistaSemana)return "VER SEMANA";
        return !Local.VueltaLista?"VER METAS DE HOY":"VOLVER AL PATIO";
    }
    void SeguirMeta(){
        if(VerCometa){
            CambiarPaginaLocal(2);
            cometaLocal=Local.semanasCompletas;
            VistaPatio();
        }else if(Sugerido>=0)IrDesdeCalendario(Sugerido);
        else if(vistaSemana && Local.VueltaLista){mode=Mode.Patio;VistaPatio();}
        else vistaSemana=!vistaSemana;
    }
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
                Fill(new Rect(r.x,r.y+2,r.width,r.height-4),hecho?jade:uva,11);
                Text(new Rect(r.x,r.y,100,r.height),Negocio.Juegos[i],14,paper);
                Text(new Rect(r.x+100,r.y,87,r.height),hecho?"LISTO":relojAnterior?"PAUSA":"+10 HOY",12,hecho?paper:gold);
                Text(new Rect(r.x+187,r.y,149,r.height),gana?"YA GANASTE":"1ª VICTORIA +15",12,paper);
                Text(new Rect(r.x+335,r.y,26,r.height),">",18,gold);
            }
            string mecha=Local.mechaDiaria?"MECHA DEL DÍA • +5 GANADAS":"REVIENTA UNA MECHA EN TEJO • +5";
            Text(Centrar(H-104,370,29),relojAnterior?"REVISA LA FECHA DEL TELÉFONO":mecha,14,gold);
            return;
        }
        Text(Centrar(y+23,378,28),"TERMINA LOS CINCO CONTRA LA CPU",14,paper);
        for(int i=0;i<Negocio.Juegos.Length;i++){
            bool hecho=(Local.juegosSemana&(1<<i))!=0;
            var r=FichaSemanal(i);
            Fill(r,hecho?jade:uva,10);
            Text(new Rect(r.x,r.y+3,r.width,29),Negocio.Juegos[i],i>1?11:13,paper);
            Text(new Rect(r.x,r.y+28,r.width,26),hecho?"LISTO":"JUGAR",11,hecho?paper:gold);
        }
        Text(Centrar(y+130,373,24),"JUEGA EN 3 DÍAS DISTINTOS   •   "+Mathf.Min(3,Local.DiasJugados)+" / 3",14,paper);
        for(int i=0;i<7;i++){
            bool hecho=(Local.diasSemana&(1<<i))!=0;
            var r=new Rect(23+i*51,y+153,46,36);
            if(i==Local.DiaSemana)Fill(new Rect(r.x-3,r.y-3,52,42),gold,11);
            Fill(r,hecho?jade:uva,9);
            Text(r,letrasDia[i],16,paper);
        }
        int vueltas=Local.semanasCompletas;
        string premio=VerCometa?Negocio.Cometas[vueltas]+" EN ESTILO":
            vueltas<3?"SIGUE • "+Negocio.Cometas[vueltas+1]:"3 COMETAS EN ESTILO";
        Text(Centrar(y+219,374,26),Local.PistaSemana(relojAnterior),13,paper);
        Text(Centrar((y+233+H-80)*.5f,378,28),"VUELTAS "+vueltas+"   •   "+premio,13,gold);
    }
    void IrDesdeCalendario(int juego){
        mode=Mode.Patio;VistaPatio();
        Visitar(juego==0?EstacionesPatio.Lugar.Tejo:juego==1?EstacionesPatio.Lugar.Sapo:
                juego==2?EstacionesPatio.Lugar.Domino:juego==3?EstacionesPatio.Lugar.Billar:EstacionesPatio.Lugar.Parques);
    }
}
