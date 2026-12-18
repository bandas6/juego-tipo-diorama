using UnityEngine;

public sealed partial class Tejo {
    static readonly string[] partidasMesa={"1 VS. CPU","PAREJAS","COPA","2 LOCAL"};
    static readonly string[] reglasMesa={"CLÁSICO","CERRADO","PUNTAS DE 5"};
    Domino.Regla reglaMesa;
    bool IndividualMesa=>modalidadMesa==0 && !retoMesa;
    static readonly string[] telas={"VERDE","VINOTINTO","AZUL","VIOLETA"};
    readonly int[] sillas=new int[4];
    int modalidadMesa,zonaMesa,salidaMesa,dueloMesa;
    int tela{get=>LigaMesa.pano;set=>LigaMesa.pano=value;}
    string balanceMesa;
    bool EnCopaMesa=>modalidadMesa==2;
    bool PorParejas=>modalidadMesa==1 || EnCopaMesa;
    LigaDomino LigaMesa=>liga.dominos;
    LigaDomino.Ruta RutaMesa=>LigaMesa.Actual(jugador,zonaMesa);
    LigaDomino.Ruta.Resultado pasoMesa;
    Rect ModalidadMesa(int i)=>new Rect(13+i*95,Mathf.Max(94,H*.134f),89,46);
    Rect BarrioMesa(int i)=>new Rect(15+i*125,ModalidadMesa(i).yMax+8,120,44);
    Rect CambiarEquipo=>new Rect(14,H*.945f-23,184,46);
    Rect CambiarTela=>new Rect(208,H*.945f-23,178,46);
    void ReunirMesa(){
        if(viajeMesa){DominoViaje.Sentar(sillas,jugador,escalaViaje);return;}
        dueloMesa=EnCopaMesa?RutaMesa.victorias:0;
        LigaDomino.Sentar(sillas,jugador,Rival,EnCopaMesa?zonaMesa:-1,dueloMesa);
    }
    bool ElegirDomino(Vector2 p){
        for(int i=0;i<4;i++){
            if(ModalidadMesa(i).Contains(p)){
                modalidadMesa=i;
                zonaMesa=LigaMesa.ultimaZona;
                ReunirMesa();
                return true;
            }
            if(EnCopaMesa && i<3 && BarrioMesa(i).Contains(p)){
                if(LigaMesa.Abierta(i))zonaMesa=i;
                ReunirMesa();
                return true;
            }
            if(IndividualMesa && i<3 && BarrioMesa(i).Contains(p)){
                reglaMesa=(Domino.Regla)i;
                return true;
            }
        }
        if(CambiarEquipo.Contains(p)){
            if(!EnCopaMesa){SiguienteRival();VistaPatio();ReunirMesa();}
            return true;
        }
        if(CambiarTela.Contains(p) && LigaMesa.Campeon(0)){
            do{tela=(tela+1)%4;}while(tela!=0 && !LigaMesa.Campeon(tela-1));
            GuardarLocal();
            return true;
        }
        return false;
    }
    void ReglasDomino(){
        for(int i=0;i<4;i++){
            Button(ModalidadMesa(i),partidasMesa[i],modalidadMesa==i?gold:ink,12);
            if(IndividualMesa && i<3)Button(BarrioMesa(i),reglasMesa[i],(int)reglaMesa==i?jade:uva,13);
            if(!EnCopaMesa || i==3)continue;
            bool abierta=LigaMesa.Abierta(i);
            Button(BarrioMesa(i),abierta?barrios[i]:"GANA EN "+barrios[i-1],zonaMesa==i?gold:uva,abierta?12:10);
        }
        float y=(EnCopaMesa || IndividualMesa?BarrioMesa(0):ModalidadMesa(0)).yMax+26;
        Card(Centrar(y,366,34),ink,13);
        Text(Centrar(y,366,34),EnCopaMesa?"DUELO "+(RutaMesa.victorias+1)+" / 5  •  "+RutaMesa.nuestro+" A "+RutaMesa.rivales+(RutaMesa.Continuar?"  •  SEGUIR MANO":"  •  GANA 2 MANOS"):
            EsSala?"DOS PERSONAS • UN CELULAR":PorParejas?"TÚ Y TU SOCIO CONTRA DOS RIVALES":TalentoMesa.Nombre(TalentoMesa.Nivel(Rival))+" • "+TalentoMesa.Pista(Rival,2),14,gold);
        Card(Centrar(H*.707f,370,76),ink,16);
        if(IndividualMesa && reglaMesa!=Domino.Regla.Clasico){
            bool cinco=reglaMesa==Domino.Regla.Puntas;
            Text(Centrar(H*.707f-21,362,24),cinco?"DOS PUNTAS • UNA MANO":"7 FICHAS CADA UNO • SIN POZO",14,gold);
            Text(Centrar(H*.707f+2,362,22),cinco?"Suma 5, 10, 15 o 20 con los extremos.":"Si no puedes pegar, pasa. Dos pases cierran.",12,paper);
            Text(Centrar(H*.707f+22,362,22),cinco?"Resta tu mano al 5 más cercano. Gana el mayor total.":"Gana quien sale o queda con menos puntos.",11,paper);
        }else{
            Text(Centrar(H*.707f-21,362,24),EsSala?"PÁSENSE EL CELULAR EN CADA TURNO":PorParejas?"CON "+Nombres[sillas[2]]+" VS.":"UNE NÚMEROS Y QUÉDATE SIN FICHAS",14,gold);
            Text(Centrar(H*.707f+2,362,22),EsSala?"Solo quien juega ve sus fichas.":PorParejas?Nombres[sillas[1]]+" Y "+Nombres[sillas[3]]:"Si no encajas, roba hasta poder jugar.",13,paper);
            Text(Centrar(H*.707f+22,362,22),EsSala?"3 por ganar y 1 por empatar. Sin monedas ni copas.":PorParejas?"7 por persona. 4 pases cierran. Gana la menor suma.":"Sin pozo, pasa. Al cierre gana la menor suma.",11,paper);
        }
        if(EnCopaMesa){
            Text(CambiarEquipo,LigaMesa.Campeon(zonaMesa)?"¡COPA GANADA!":"PREMIO • "+telas[zonaMesa+1],13,gold,true);
        }else Button(CambiarEquipo,EsSala?"J2 • "+Nombres[Rival]:PorParejas?"CAMBIAR EQUIPO":"VS. "+Nombres[Rival],uva,13);
        if(LigaMesa.Campeon(0))Button(CambiarTela,"PAÑO • "+telas[tela],jade,13);
        else Text(CambiarTela,"PAÑOS EN LA COPA",12,paper,true);
    }
    void NuevaMano(bool revancha){
        ReunirMesa();
        int cantidad=PorParejas?4:2;
        int semilla=UnityEngine.Random.Range(1,int.MaxValue);
        if(EsSala){AbrirSala(semilla,revancha);return;}
        if(retoMesa){
            semilla=semillaReto;
            salidaMesa=0;
        }else if(EnCopaMesa){
            LigaMesa.ultimaZona=zonaMesa;
            semilla=RutaMesa.Repartir(semilla);
            salidaMesa=RutaMesa.salida;
        }else salidaMesa=revancha?(salidaMesa+1)%cantidad:0;
        domino=EnCopaMesa?RutaMesa.Reconstruir():new Domino(semilla,cantidad,salidaMesa,IndividualMesa?reglaMesa:Domino.Regla.Clasico);
        if(EnCopaMesa)GuardarLocal();
        balanceMesa="";
    }
    void CerrarMano(){
        if(EsSala)return;
        if(retoMesa){SellarPostal();return;}
        int ganador=domino.Ganador;
        bool copa=false;
        if(viajeMesa)selloNuevo=Libreta.Mano(escalaViaje,ganador,domino.PuntosEquipo(1));
        if(EnCopaMesa){
            var ruta=RutaMesa;
            int a=ruta.nuestro+(ganador==0?1:0),b=ruta.rivales+(ganador==1?1:0);
            pasoMesa=ruta.Cerrar(ganador);
            balanceMesa="DUELO "+(dueloMesa+1)+"   •   "+a+" A "+b;
            if(pasoMesa==LigaDomino.Ruta.Resultado.Sigue){GuardarLocal();return;}
            copa=pasoMesa==LigaDomino.Ruta.Resultado.Copa;
            if(copa){
                tela=zonaMesa+1;
                LigaMesa.ultimaZona=Mathf.Min(2,zonaMesa+1);
            }
        }
        Pagar(2,ganador==0?1:ganador==1?-1:0,copa);
    }
    void MarcadorParejas(){
        for(int i=1;i<=3;i++){
            int asiento=i==1?2:i==2?1:3;
            bool aliado=asiento==2;
            var r=new Rect(74+(i-1)*105,13,100,59);
            bool fin=domino.Estado!=Domino.Fin.EnJuego;
            bool juega=domino.Turno==asiento && !fin;
            bool festejo=fin && domino.Ganador==asiento%2;
            Card(r,juega?gold:aliado?jade:uva,12);
            var c=juega?ink:paper;
            RetratoMesa(sillas[asiento],new Rect(r.x+4,r.y+3,34,34),festejo);
            Text(new Rect(r.x+38,r.y+4,60,31),(aliado?"SOCIO ":"RIVAL ")+domino.Cantidad(asiento),11,c);
            Text(new Rect(r.x+1,r.y+34,98,21),Nombres[sillas[asiento]],Nombres[sillas[asiento]].Length>=12?9:11,c);
        }
    }
    void ResultadoMesa(){
        if(viajeMesa){ResumenGiraMesa();return;}
        if(EsSala){ResultadoSala();return;}
        var d=domino;
        bool copa=EnCopaMesa && pasoMesa==LigaDomino.Ruta.Resultado.Copa;
        if(copa)PresentarPremio(H*.35f);
        Card(Centrar(H*(retoMesa?.626f:.658f),350,142),ink,22);
        string titulo=copa?"¡COPA DE "+barrios[zonaMesa]+"!":d.Ganador<0?"EMPATE":d.Ganador==0?
            (PorParejas?"¡GANARON!":"¡GANASTE!"):PorParejas?"GANARON LOS RIVALES":"GANÓ "+Nombres[Rival];
        Title(titulo,H*(retoMesa?.626f:.658f)-43,titulo.Length>16?17:22,gold);
        if(d.Cincos){
            Title("TÚ  "+d.Total(0)+"    •    RIVAL  "+d.Total(1),H*.658f-3,19,paper);
            Title("PUNTAS DE 5  •  DESCUENTO DE MANO",H*.658f+37,13,gold);
        }else{
            Title((d.Estado==Domino.Fin.Cierre?"CIERRE":"SALIDA")+" • "+d.PuntosEquipo(0)+" A "+d.PuntosEquipo(1)+" EN MANO",H*(retoMesa?.626f:.658f)-3,15,paper);
            Title(retoMesa?(aceptado?"TU MARCA "+Puntaje(marcaReto)+"   •   RETO "+Puntaje(visita.marca):"SIN MONEDAS NI COPAS"):copa?"PAÑO • "+telas[tela]:EnCopaMesa?balanceMesa:PorParejas?"TU PAREJA • "+Nombres[sillas[2]]:d.Estado==Domino.Fin.Cierre?"GANA LA SUMA MÁS BAJA":"GANA QUIEN SALE PRIMERO",H*(retoMesa?.626f:.658f)+37,14,gold);
        }
        if(retoMesa)Button(MostrarPostal,AccionCodigo,gold,18);
        else if(EnCopaMesa){
            string accion=copa?(zonaMesa<2?"IR A "+barrios[zonaMesa+1]:"DEFENDER LA COPA"):
                pasoMesa==LigaDomino.Ruta.Resultado.Derrota?"REINTENTAR DUELO":pasoMesa==LigaDomino.Ruta.Resultado.Victoria?"SIGUIENTE DUELO":"SIGUIENTE MANO";
            Button(PlayButton,accion,gold,19);
        }else Rotulo("revancha",PlayButton.center.y,326);
        if(retoMesa){
            Button(RepetirPostal,"REPETIR",jade,16);
            Button(CerrarPostal,"MI PATIO",uva,16);
        }else Button(BackButton,mesaDesdeCali?"VOLVER A CALI":"MI PATIO",ink,16);
    }
}
