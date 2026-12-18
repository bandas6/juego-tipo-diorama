using UnityEngine;
using Estante=PiezasPatio.Estante;

public sealed partial class Tejo {
    int casilla;
    Estante estante;
    bool giraMesa=>estante==Estante.Gira;
    bool recuerdos=>estante==Estante.Viajes || giraMesa;
    Rect SubViajes(bool mesa)=>new Rect(mesa?157:14,76,mesa?109:137,44);
    Rect SubPatios=>new Rect(272,76,114,44);
    int TotalNorte=>(Local.victoriasMauro>0?1:0)+(Local.victoriasVera>0?1:0)+(Local.victoriasFinca>0?1:0);
    bool dobles=>estante==Estante.Domino;
    Rect PaginaVitrina(Estante id)=>new Rect(75+(int)id*85,19,81,49);
    static readonly string[] seccionesVitrina={"COPAS","DOMINÓ","VIAJES"};
    static readonly string[] Miniaturas={"CABINA","SANTUARIO","RELOJ","SILLETA","BICICLETA","VELERO","ORQUÍDEA","CHOCOLATE","TAMBOR"};
    Pasaporte RegistroCasilla(int i)=>giraMesa?liga.pasaporteDomino:i<3?liga.pasaporteTejo:liga.pasaporte;
    Rect EntradaCopas=>new Rect(205,H*.822f-24,178,48);
    int Ganadas(int i)=>dobles?LigaMesa.Copas(i%3):recuerdos?RegistroCasilla(i).triunfos[i%3]:i<3?liga.Copas(i):ligaSapo.Copas(i-3);
    int Expuestas {
        get{int n=0;for(int i=0;i<(dobles||giraMesa?3:6);i++)if(Ganadas(i)>0)n++;return n;}
    }
    void AccesoColeccion(){
        var r=EntradaCopas;
        Card(r,uva,12);
        IconoCiudad("copa",new Vector2(r.x+26,r.center.y),32,Color.white);
        int total=Expuestas+liga.pasaporte.Sellos+liga.pasaporteTejo.Sellos+liga.pasaporteDomino.Sellos;
        for(int i=0;i<3;i++)if(LigaMesa.Campeon(i))total++;
        Text(new Rect(r.x+42,r.y,130,r.height),"VITRINA "+(total+TotalNorte) +"/21",13,gold);
    }
    int Victorias(int i)=>dobles?LigaMesa.Actual(jugador,i%3).victorias:i<3?liga.Actual(jugador,i).victorias:ligaSapo.Actual(jugador,i-3).victorias;
    bool Alcanzable(int i)=>dobles?LigaMesa.Abierta(i%3):i<3?liga.Abierta(i):ligaSapo.Abierta(i-3);
    int DestinoCopa {
        get{int i=dobles?casilla%3:casilla;while(i%3>0 && !Alcanzable(i))i--;return i;}
    }
    void SugerirCopa(){
        casilla=0;
        if(dobles){
            casilla=LigaMesa.ultimaZona;
            return;
        }
        if(recuerdos){
            for(int i=0;i<6;i++)if(Ganadas(i)>0){casilla=i;break;}
            return;
        }
        int mejor=-1;
        for(int z=0;z<3;z++)for(int j=0;j<2;j++){
            int i=z+3*j;
            if(Ganadas(i)>0 || !Alcanzable(i) || Victorias(i)<=mejor)continue;
            casilla=i;mejor=Victorias(i);
        }
    }
    Rect Hueco(int i){
        var pos=Project(piezas.vitrina.transform.TransformPoint((i%3-1)*.938f,i<3?1.19f:.477f,-.19f));
        return new Rect(pos.x-51,pos.y-39,102,78);
    }
    Rect IrACopa=>Centrar(H-64,341,60);
    void TocarColeccion(Vector2 p){
        for(int j=0;j<3;j++){
            if(!PaginaVitrina((Estante)j).Contains(p))continue;
            if(estante==(Estante)j || j==2 && recuerdos)return;
            estante=(Estante)j;
            SugerirCopa();
            VistaPatio();
            return;
        }
        if(recuerdos && SubPatios.Contains(p)){
            VerNorte(Local.RecuerdosNorte==4?2:Local.RecuerdosNorte==2?1:0);
            return;
        }
        if(recuerdos && SubViajes(!giraMesa).Contains(p)){
            estante=giraMesa?Estante.Viajes:Estante.Gira;
            SugerirCopa();
            VistaPatio();
            return;
        }
        for(int i=0;i<6;i++)if(Hueco(i).Contains(p)){casilla=i;return;}
        if(!IrACopa.Contains(p))return;
        if(recuerdos){
            int destino=giraMesa?6+casilla%3:casilla;
            ReiniciarPaseo();
            OcultarSolar();
            AbrirPasaporte(destino);
            return;
        }
        int meta=DestinoCopa;
        if(dobles){
            if(casilla>=3 && LigaMesa.Campeon(casilla%3)){
                int id=casilla%3+1;
                tela=tela==id?0:id;
                GuardarLocal();
                return;
            }
            ReiniciarPaseo();
            lugar=EstacionesPatio.Lugar.Domino;
            acercamiento=1;
            modalidadMesa=2;
            zonaMesa=meta;
            ReunirMesa();
            VistaPatio();
            return;
        }
        mapaSapo=meta>=3;
        zona=meta%3;
        DatosLocales.SetInt(ClaveJuego,mapaSapo?1:0);
        DatosLocales.Save();
        ReiniciarPaseo();
        OcultarSolar();
        AbrirLiga();
    }
    void MostrarColeccion(){
        for(int i=0;i<3;i++)Button(PaginaVitrina((Estante)i),seccionesVitrina[i],(int)estante==i || i==2 && recuerdos?gold:uva,12);
        if(recuerdos){
            Button(SubViajes(false),"TEJO Y SAPO  "+(liga.pasaporte.Sellos+liga.pasaporteTejo.Sellos)+"/6",giraMesa?uva:gold,11);
            Button(SubViajes(true),"DOMINÓ  "+liga.pasaporteDomino.Sellos+"/3",giraMesa?gold:uva,11);
            Button(SubPatios,"PATIOS "+TotalNorte+"/3",jade,12);
        }else Title(dobles?Expuestas+"/3 COPAS • PAÑO "+telas[tela]:Expuestas==6?"¡LAS SEIS COPAS!":Expuestas+" DE 6 • TOCA UN PUESTO",87,14,paper);
        float y=H*.387f;
        for(int i=0;i<6;i++){
            var r=Hueco(i);
            if(i<3)Text(new Rect(r.x-6,y-(recuerdos?118:132),114,29),recuerdos?Pasaporte.Nombres[i]:barrios[i],i==2?12:14,gold,true);
            if(i==casilla){
                for(int j=0;j<2;j++){
                    Fill(new Rect(r.x+4,r.y+j*(r.height-4),r.width-8,4),gold,2);
                    Fill(new Rect(r.x+4+j*(r.width-12),r.y,4,r.height),gold,2);
                }
            }
            if(Ganadas(i)==0){
                Text(r,giraMesa?i<3?"DOMINÓ":"INSIGNIA":dobles?i<3?"COPA":"PAÑO":i<3?"TEJO":"SAPO",14,i==casilla?gold:paper,true);
                if(!recuerdos && !Alcanzable(i))IconoCiudad("llave",r.center+Vector2.down*21,17,gold);
            }
        }
        int meta=DestinoCopa;
        float info=(y+108+H-111)*.5f;
        Card(Centrar(info,356,116),ink,18);
        if(dobles){
            int id=casilla%3;
            var ruta=LigaMesa.Actual(jugador,id);
            bool usar=casilla>=3 && LigaMesa.Campeon(id);
            string premio=casilla<3?"COPA":telas[id+1];
            string avance=id!=meta?"PRIMERO GANA EN "+barrios[meta]:
                usar?"PREMIO DE LA COPA":Ganadas(id)>0?"COPAS GANADAS • "+Ganadas(id):"DUELO "+(ruta.victorias+1)+" DE 5";
            Text(Centrar(info-34,350,30),premio+" • "+barrios[id],18,gold);
            Text(Centrar(info,350,26),avance,15,paper);
            Text(Centrar(info+32,350,25),usar?"PAÑO ACTUAL • "+telas[tela]:
                id==meta?Nombres[jugador]+" • MANOS "+ruta.nuestro+" A "+ruta.rivales:"PREMIO • PAÑO "+telas[id+1],13,paper);
            Button(IrACopa,usar?tela==id+1?"VOLVER AL VERDE":"USAR PAÑO "+telas[id+1]:"IR A COPA • "+barrios[meta],gold,17);
            return;
        }
        string juego=giraMesa?"DOMINÓ":casilla<3?"TEJO":"SAPO";
        if(recuerdos){
            int id=casilla%3;
            var libreta=RegistroCasilla(casilla);
            int victorias=Ganadas(casilla);
            Text(Centrar(info-34,350,30),Miniaturas[giraMesa?6+id:casilla]+" • "+Pasaporte.Nombres[id],17,gold);
            Text(Centrar(info,350,26),victorias==0?"GANA UN DUELO DE "+juego:juego+" • "+victorias+(victorias==1?" VICTORIA":" VICTORIAS"),14,paper);
            Text(Centrar(info+32,350,25),libreta.jugadas[id]==0 || giraMesa && victorias==0?Pasaporte.Lugares[id]:"RÉCORD  "+libreta.marcas[id]+(giraMesa?" PUNTOS AL RIVAL":""),14,paper);
            Button(IrACopa,"VIAJAR • "+juego,gold,18);
            return;
        }
        Text(Centrar(info-34,350,30),juego+" • "+barrios[casilla%3],19,gold);
        int n=Ganadas(casilla);
        string estado=meta!=casilla?"PRIMERO GANA EN "+barrios[meta%3]:
            n>0?(n==1?"1 COPA GANADA":n+" COPAS GANADAS"):"DUELO "+(Victorias(meta)+1)+" DE 5";
        Text(Centrar(info,350,26),estado,15,paper);
        Text(Centrar(info+32,350,25),Nombres[jugador]+" • "+Victorias(meta)+" DE 5 VICTORIAS",13,paper);
        Button(IrACopa,"IR A "+barrios[meta%3]+" • "+juego,gold,18);
    }
}
