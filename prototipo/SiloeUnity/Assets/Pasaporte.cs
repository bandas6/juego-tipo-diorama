using System;

// Marcas de viaje compartidas por el perfil. No se modifican las rutas de Cali.
[Serializable]
public sealed class Pasaporte {
    // Las tres ciudades conservan sus índices en las nueve pruebas del pasaporte.
    public const int Total=3,Salento=3,Altagracia=4,Caldas=5,Cucunuba=6;
    public static readonly int[] Ruta={Salento,Altagracia,Caldas,0,Cucunuba,1,2};
    public static int Posicion(int id)=>Array.IndexOf(Ruta,id);
    public static readonly string[] Nombres={"MEDELLÍN","BOGOTÁ","CARTAGENA","SALENTO","ALTAGRACIA","CALDAS","CUCUNUBÁ"};
    public static readonly string[] Mallas={"ViajeMedellin","ViajeBogota","ViajeCartagena",null,"ViajeAltagracia","ViajeCaldas"};
    public static readonly string[] Canchas={"TejoViajeMedellin","TejoViajeBogota","TejoViajeCartagena","TejoViajeSalento"};
    public static readonly string[] Lugares={"MIRADOR DE FLORES","PATIO DEL CERRO","BALCÓN DE LA BAHÍA","EL ZAGUÁN DE INÉS","LA TERRAZA DE MAURO","EL PASAJE DE VERA","LA FINCA DEL TELAR"};
    public static readonly int[] Dificultad={1,6,11,0,5,6};
    static readonly int[] anfitriones={10,13,8},reservas={6,4,9};
    public static int Anfitrion(int ciudad,int jugador)=>ciudad==Salento?Grada.Ines:ciudad==Altagracia?Grada.Mauro:ciudad==Caldas?Grada.Vera:ciudad==Cucunuba?(jugador==5?4:5):anfitriones[ciudad]==jugador?reservas[ciudad]:anfitriones[ciudad];
    public static int PasoTejo(int ciudad)=>ciudad==Salento?1:1+ciudad;
    public static int Rondas(int ciudad)=>ciudad==0?1:2;
    public int destino;
    public int[] triunfos=new int[Total],marcas=new int[Total],jugadas=new int[Total];
    public int Sellos{
        get{int n=0;foreach(int cantidad in triunfos)if(cantidad>0)n++;return n;}
    }
    [NonSerialized] bool tejo,domino;
    int Maximo(int ciudad)=>domino?168:tejo?45:Rondas(ciudad)*6*80;
    public void Validar(bool esTejo=false,bool parejas=false){
        tejo=esTejo;domino=parejas;
        if(destino<0 || destino>=Total)destino=0;
        Array.Resize(ref triunfos,Total);
        Array.Resize(ref marcas,Total);
        Array.Resize(ref jugadas,Total);
        for(int i=0;i<Total;i++){
            jugadas[i]=Math.Max(0,Math.Min(jugadas[i],1000000));
            triunfos[i]=Math.Max(0,Math.Min(triunfos[i],jugadas[i]));
            marcas[i]=Math.Max(0,Math.Min(marcas[i],Maximo(i)));
        }
    }
    public bool Registrar(int id,int propio,int contrario){
        if(domino || id<0 || id>=Total || propio<0 || contrario<0 || Math.Max(propio,contrario)>Maximo(id))
            throw new ArgumentOutOfRangeException();
        return Terminar(id,propio>contrario,propio);
    }
    // En una salida gana la pareja que logra salir, incluso si su socio
    // se queda con muchos puntos. La marca solo cuenta manos ganadas.
    public bool Mano(int id,int ganador,int tantosRival){
        if(!domino || id<0 || id>=Total || ganador< -1 || ganador>1 || tantosRival<0 || tantosRival>168)
            throw new ArgumentOutOfRangeException();
        return Terminar(id,ganador==0,ganador==0?tantosRival:0);
    }
    bool Terminar(int id,bool gana,int propio){
        bool nuevo=gana && triunfos[id]==0;
        jugadas[id]=Math.Min(1000000,jugadas[id]+1);
        marcas[id]=Math.Max(propio,marcas[id]);
        if(gana)triunfos[id]=Math.Min(1000000,triunfos[id]+1);
        destino=nuevo && id<Total-1?id+1:id;
        return nuevo;
    }
}
