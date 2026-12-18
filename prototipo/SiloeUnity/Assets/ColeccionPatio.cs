using UnityEngine;

public sealed partial class Tejo {
    int casilla;
    bool recuerdos;
    Rect PaginaVitrina(bool viaje)=>new Rect(viaje?203:80,16,117,49);
    static readonly string[] Miniaturas={"CABINA","SANTUARIO","RELOJ","SILLETA","BICICLETA","VELERO"};
    Pasaporte RegistroCasilla(int i)=>i<3?liga.pasaporteTejo:liga.pasaporte;
    Rect EntradaCopas=>new Rect(205,H*.822f-24,178,48);
    int Ganadas(int i)=>recuerdos?RegistroCasilla(i).triunfos[i%3]:i<3?liga.Copas(i):ligaSapo.Copas(i-3);
    int Expuestas {
        get{int n=0;for(int i=0;i<6;i++)if(Ganadas(i)>0)n++;return n;}
    }
    void AccesoColeccion(){
        var r=EntradaCopas;
        Card(r,uva,12);
        IconoCiudad("copa",new Vector2(r.x+26,r.center.y),32,Color.white);
        int total=Expuestas+liga.pasaporte.Sellos+liga.pasaporteTejo.Sellos;
        Text(new Rect(r.x+42,r.y,130,r.height),"VITRINA "+total+"/12",13,gold);
    }
    int Victorias(int i)=>i<3?liga.Actual(jugador,i).victorias:ligaSapo.Actual(jugador,i-3).victorias;
    bool Alcanzable(int i)=>i<3?liga.Abierta(i):ligaSapo.Abierta(i-3);
    int DestinoCopa {
        get{int i=casilla;while(i%3>0 && !Alcanzable(i))i--;return i;}
    }
    void SugerirCopa(){
        casilla=0;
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
        if(PaginaVitrina(!recuerdos).Contains(p)){
            recuerdos=!recuerdos;
            SugerirCopa();
            VistaPatio();
            return;
        }
        for(int i=0;i<6;i++)if(Hueco(i).Contains(p)){casilla=i;return;}
        if(!IrACopa.Contains(p))return;
        if(recuerdos){
            ReiniciarPaseo();
            OcultarSolar();
            AbrirPasaporte(casilla);
            return;
        }
        int meta=DestinoCopa;
        mapaSapo=meta>=3;
        zona=meta%3;
        PlayerPrefs.SetInt(ClaveJuego,mapaSapo?1:0);
        PlayerPrefs.Save();
        ReiniciarPaseo();
        OcultarSolar();
        AbrirLiga();
    }
    void MostrarColeccion(){
        Button(PaginaVitrina(false),"COPAS",recuerdos?uva:gold,16);
        Button(PaginaVitrina(true),"VIAJES",recuerdos?gold:uva,16);
        Title(Expuestas==6?(recuerdos?"¡SEIS RECUERDOS!":"¡LAS SEIS COPAS!"):Expuestas+" DE 6 • TOCA UN PUESTO",84,14,paper);
        float y=H*.387f;
        for(int i=0;i<6;i++){
            var r=Hueco(i);
            if(i<3)Text(new Rect(r.x-6,y-132,114,29),recuerdos?Pasaporte.Nombres[i]:barrios[i],i==2?12:14,gold,true);
            if(i==casilla){
                for(int j=0;j<2;j++){
                    Fill(new Rect(r.x+4,r.y+j*(r.height-4),r.width-8,4),gold,2);
                    Fill(new Rect(r.x+4+j*(r.width-12),r.y,4,r.height),gold,2);
                }
            }
            if(Ganadas(i)==0){
                Text(r,i<3?"TEJO":"SAPO",14,i==casilla?gold:paper,true);
                if(!recuerdos && !Alcanzable(i))IconoCiudad("llave",r.center+Vector2.down*21,17,gold);
            }
        }
        int meta=DestinoCopa;
        float info=(y+108+H-111)*.5f;
        Card(Centrar(info,356,116),ink,18);
        string juego=casilla<3?"TEJO":"SAPO";
        if(recuerdos){
            int id=casilla%3;
            var libreta=RegistroCasilla(casilla);
            int victorias=Ganadas(casilla);
            Text(Centrar(info-34,350,30),Miniaturas[casilla]+" • "+Pasaporte.Nombres[id],17,gold);
            Text(Centrar(info,350,26),victorias==0?"GANA UN DUELO DE "+juego:juego+" • "+victorias+(victorias==1?" VICTORIA":" VICTORIAS"),14,paper);
            Text(Centrar(info+32,350,25),libreta.jugadas[id]==0?Pasaporte.Lugares[id]:"RÉCORD  "+libreta.marcas[id],14,paper);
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
