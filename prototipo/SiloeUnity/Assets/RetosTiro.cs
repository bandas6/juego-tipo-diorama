using UnityEngine;

// Cada reto usa las reglas de su juego. Se compara la marca local
// y se conserva la economía y la progresión de las ligas.
public sealed partial class Tejo {
    bool retoIndividual,guiaAnterior,asistenciaAnterior;
    int canchaAnterior,pasoAnterior,rondasAnteriores;
    MesaSapo muebleAnterior;
    int juegoPostal=2,zonaPostal;
    readonly string[] postales={"","","","",""};
    static readonly string[] clavesPostal={"siloe.postal.tejo.1","siloe.postal.sapo.1",ClaveInvitacion,"siloe.postal.billar.1","siloe.postal.parques.1"};
    Rect CambiarReto(int id)=>new Rect(9+77*id,Mathf.Max(85,H*.168f-25),73,51);
    Rect LugarReto(int id)=>new Rect(14+126*id,H*.449f-25,120,50);
    Rect MostrarPostal=>Centrar(H*.799f,349,58);
    Rect RepetirPostal=>new Rect(18,H*.922f-25,177,50);
    Rect CerrarPostal=>new Rect(205,H*.922f-25,177,50);
    string ultimaPostal {
        get=>postales[juegoPostal];
        set=>postales[juegoPostal]=value;
    }
    void ElegirPostal(int id){
        juegoPostal=id;
        notaPostal="";
        ultimaPostal=DatosLocales.GetString(clavesPostal[id],"");
        if(!Invitacion.Leer(ultimaPostal,out var datos) || datos.juego!=id)ultimaPostal="";
    }
    void PrepararRetoIndividual(){
        retoIndividual=true;
        canchaAnterior=canchaLibre;
        pasoAnterior=paso;
        muebleAnterior=tipoMesa;rondasAnteriores=rondasSapo;
        guiaAnterior=guiaSapo;asistenciaAnterior=assist;
        ReiniciarPaseo();
        ReintentarPostal();
    }
    void ReintentarPostal(){
        guiaSapo=assist=true;
        if(juegoPostal==0){
            canchaLibre=zonaPostal;
            Play();
        }else if(juegoPostal==3){
            SalonVisible(true);
            JugarBillar();
        }else if(juegoPostal==4){
            MostrarParques(true);
            piezas.Ampliar(0,0);
            IniciarParques(semillaReto);
        }else{
            tipoMesa=LigaSapo.Mesa(zonaPostal);
            rondasSapo=1;
            lugar=EstacionesPatio.Lugar.Sapo;
            acercamiento=1;
            piezas.EscenarioCopa(zonaPostal);
            court.grada.EnCancha(jugador,Rival,liga.Nivel,zonaPostal*5,zonaPostal==1,zonaPostal==2);
            VistaPatio();
            JugarSapo();
        }
    }
    void SalirRetoIndividual(bool verCodigo){
        retoIndividual=false;
        canchaLibre=canchaAnterior;
        paso=pasoAnterior;
        tipoMesa=muebleAnterior;rondasSapo=rondasAnteriores;
        guiaSapo=guiaAnterior;assist=asistenciaAnterior;
        piezas.ElegirMesa(tipoMesa);
        Patio();
        AbrirRetos();
        if(verCodigo)hoja=Hoja.Codigo;
    }
    void FinRetoIndividual(){
        marcaReto=juegoPostal==4?parques.Ventaja:points[0];
        GuardarPostal();
        int meta=aceptado?visita.marca:0;
        if(juegoPostal<2)court.grada.Final(marcaReto.CompareTo(meta));
        sonido.musica.Final(marcaReto,meta);
    }
    void AccionFinReto(Vector2 p,bool down){
        if(Input.GetKeyDown(KeyCode.Escape) || down && CerrarPostal.Contains(p)){SalirRetoIndividual(false);return;}
        if(!down)return;
        if(MostrarPostal.Contains(p))SalirRetoIndividual(true);
        else if(RepetirPostal.Contains(p))RepetirDesafio();
    }
    void MarcadorReto(){
        bool tejo=juegoPostal==0;
        var r=Centrar(54,358,60);
        Card(r,ink,16);
        Dibujo(caras[jugador],Cuadro(new Vector2(53,54),46),18);
        Text(new Rect(79,26,126,54),"TÚ   "+points[0],21,gold);
        var derecha=new Rect(206,30,163,48);
        Fill(derecha,aceptado?jade:uva,12);
        Text(derecha,aceptado?"META  "+visita.marca:"TU RETO",17,paper);
        var ficha=Centrar(102,290,30);
        Card(ficha,ink,10);
        Text(ficha,barrios[zonaPostal]+"   •   "+(tejo?"TIRO  "+round+" / 5":"ARGOLLA  "+NumeroSapo+" / 6"),13,paper);
    }
    void ResultadoReto(){
        float y=H*.614f;
        Card(Centrar(y,364,133),ink,20);
        Title(Comparacion,y-37,18,gold);
        Title(aceptado?"TÚ  "+marcaReto+"   •   META  "+visita.marca:juegoPostal==3?"CARAMBOLAS EN CINCO TIROS":juegoPostal==4?"VENTAJA EN CASILLAS":Negocio.Juegos[juegoPostal]+"   •   "+barrios[zonaPostal],y,17,paper);
        Title(mejorMarca>marcaReto?"TU MEJOR MARCA   "+Puntaje(mejorMarca):"SIN MONEDAS NI COPAS",y+35,13,paper);
        Button(MostrarPostal,AccionCodigo,gold,19);
        Button(RepetirPostal,"REPETIR",jade,16);
        Button(CerrarPostal,"RETOS",uva,16);
    }
    static string DetalleReto(Invitacion datos){
        switch(datos.juego){
            case 2:return "LAS MISMAS FICHAS Y EL MISMO POZO";
            case 3:return "MISMA SALIDA • 5 TIROS CON LA BLANCA";
            case 4:return "MISMA SECUENCIA DE DADOS • VS. CPU";
            default:return barrios[datos.Barrio]+(datos.juego==0?" • 5 TIROS":" • 6 ARGOLLAS");
        }
    }
    void CabeceraRetos(){
        for(int i=0;i<5;i++)Button(CambiarReto(i),Negocio.Juegos[i],juegoPostal==i?gold:uva,i>=2?11:13);
        if(juegoPostal>=3){
            bool billar=juegoPostal==3;
            Title(billar?"CINCO TIROS CON LA BLANCA":"PARQUÉS CONTRA LA CPU",H*.305f,18,gold);
            Title(billar?"La posición de salida es la misma para los dos.":"Los dados siguen la misma secuencia.",H*.376f,12,paper);
            Title(billar?"Haz tres bandas y toca las otras dos bolas.":"Termina con tus dos fichas en la meta.",H*.431f,13,paper);
            Title(billar?"Tu marca es el número de carambolas.":"Tu marca es la ventaja en casillas.",H*.48f,13,gold);
            return;
        }
        if(juegoPostal==2){
            DibujarFicha(new Domino.Ficha(5,6),new Vector2(200,H*.295f),42,false,paper);
            Title("MISMA MANO DE DOMINÓ",H*.380f,18,gold);
            Title("Misma CPU y mismas fichas para los dos.",H*.434f,13,paper);
            Title("Diferencia de puntos, +1 al ganar o -1 al perder.",H*.481f,12,paper);
        }else{
            Title(juegoPostal==0?"CINCO LANZAMIENTOS":"SEIS ARGOLLAS",H*.279f,19,gold);
            Title(juegoPostal==0?"Mecha 3 • Bocín 6 • Moñona 9":MesasZona[zonaPostal]+" • UN SOLO TURNO",H*.344f,15,paper);
            for(int i=0;i<3;i++)Button(LugarReto(i),barrios[i],zonaPostal==i?jade:uva,i==2?12:14);
        }
    }
}
