// Las postales siguen usando la estrategia neutral de su versión original.
// En las partidas libres se cambia de contrincante con el selector del patio.
public static class TalentoMesa {
    public enum Estilo { Calma, Ataque, Carrera, Calculo }
    static readonly Estilo[] gustos={
        Estilo.Calma,Estilo.Ataque,Estilo.Carrera,Estilo.Ataque,Estilo.Calculo,Estilo.Calma,
        Estilo.Carrera,Estilo.Calma,Estilo.Ataque,Estilo.Calculo,Estilo.Carrera,Estilo.Calculo,
        Estilo.Ataque,Estilo.Calma,Estilo.Carrera,Estilo.Calculo
    };
    static readonly int[] niveles={1,1,0,0,2,1,0,1,1,2,2,1,1,2,2,2};
    public static Estilo Tipo(int personaje)=>gustos[personaje];
    public static int Nivel(int personaje)=>niveles[personaje];
    public static int Copa(int zona,int duelo)=>System.Math.Min(2,zona+duelo/3);
    public static string Nombre(int nivel)=>nivel==0?"SUAVE":nivel==1?"MEDIO":"DIFÍCIL";
    static readonly string[] domino={"DOBLES","CIERRA PUNTAS","FICHAS ALTAS","CONECTA"};
    static readonly string[] parques={"A SEGUROS","A CAPTURAR","A CORONAR","MIDE RIESGOS"};
    static readonly string[] billar={"TOQUE SUAVE","TIRO FUERTE","ROJA PRIMERO","BLANCA PRIMERO"};
    public static string Pista(int id,int juego)=>(juego==2?domino:juego==3?billar:parques)[(int)Tipo(id)];
    public static int Candidatas(int nivel)=>nivel==0?8:12+12*nivel;
    public static float Margen(int nivel)=>nivel==0?1.24f:nivel==1?.3f:.085f;
    // Se comparan primero los cortes que prefiere cada rival. El resto explora
    // ambos lados, las dos bolas y los dos impulsos sin repetir candidatos.
    public static int Corte(int intento,Estilo estilo){
        int grupo=intento/4;
        int opcion=intento%4;
        bool fuerte=estilo==Estilo.Ataque;
        bool blanca=estilo==Estilo.Calculo;
        int baseCorte=(grupo*3%7)*4+(grupo%2)*2;
        if(estilo==Estilo.Carrera || blanca)opcion=(opcion%2)*2+opcion/2;
        return baseCorte+(((opcion&2)!=0)^fuerte?28:0)+((opcion&1)^(blanca?1:0));
    }
}
