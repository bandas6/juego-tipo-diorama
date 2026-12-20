using UnityEngine;

public sealed partial class Tejo {
    // Datos de esta partida. Solo se leen en la pantalla de duelo libre.
    struct Balance {
        public int aciertos,faltas,bocas,dosBolas,bandas,pares,capturas;
        public void CerrarTanda(TandaSapo tanda){
            // Una argolla que quedó sobre la mesa puede entrar varios tiros después.
            for(int i=0;i<tanda.Cantidad;i++){
                int valor=tanda[i].puntos;
                if(valor>0)aciertos++;
                if(valor>=50)bocas++;
            }
        }
        public void CerrarTiro(TresBandas mesa){
            if(mesa.Tocadas==2)dosBolas++;
            if(mesa.Bandas>=3)bandas++;
        }
    }
    readonly Balance[] balance=new Balance[4];
    string ConsejoLibre(){
        var yo=balance[0];
        if(mode==Mode.Sapo){
            if(yo.aciertos==0)return "PRUEBA LOS HUECOS DE LA PRIMERA FILA";
            if(yo.bocas==0)return "BUSCA LA BOCA DEL CENTRO AL 65%";
            if(tipoMesa==MesaSapo.Alameda)return "LAS BOCAS DE LOS LADOS VALEN 80";
            if(tipoMesa==MesaSapo.Doble)return "APUNTA ARRIBA AL "+PorcentajeAlto+" PARA SUMAR 80";
            return "PRUEBA LOS HUECOS DE LA PARED AL 94%";
        }
        if(mode==Mode.Billar){
            if(pool!=null)return pool.Motivo;
            if(carambola.Libre)return "ROZA LA PRIMERA PARA LLEGAR A LA SEGUNDA";
            if(yo.dosBolas>points[0])return "ROZA LA PRIMERA PARA BUSCAR MÁS BANDAS";
            if(yo.bandas>points[0])return "AJUSTA EL ÁNGULO DE 0,2° EN 0,2°";
            return points[0]>0?"MIRA LOS REBOTES EN VER RECORRIDO":"EMPIEZA ROZANDO EL BORDE DE UNA BOLA";
        }
        if(balance[1].capturas>0)return "EN UNA ESTRELLA NO PUEDEN CAPTURARTE";
        if(parques.EnMeta(0)==1)return "RESERVA EL DADO EXACTO PARA LA META";
        return "COMPARA LOS DOS DADOS ANTES DE MOVER";
    }
    void ResultadoLibre(){
        bool fichas=mode==Mode.Parques,sapo=mode==Mode.Sapo;
        int a=fichas?parques.EnMeta(0):points[0],b=fichas?parques.EnMeta(1):points[1];
        float y=H*.5f;
        Card(Centrar(y,360,302),ink,20);
        Text(Centrar(y-123,350,36),a==b?"¡EMPATE!":a>b?"¡GANASTE!":"GANÓ "+Nombres[Rival],a<b && Rival==10?19:23,gold);
        for(int j=0;j<2;j++){
            float x=85+j*230;
            int id=j==0?jugador:Rival;
            Dibujo(caras[id],Cuadro(new Vector2(x,y-75),48),24);
            Text(new Rect(x-62,y-49,124,24),j==0?"TÚ":Nombres[id],id==10 && j==1?11:13,paper);
        }
        Text(Centrar(y-78,156,41),a+" - "+b,sapo?23:29,paper);
        Text(Centrar(y-43,152,23),fichas?parques.Tiradas+" TIRADAS":sapo?"PUNTOS":pool!=null?NombreBillar:"CARAMBOLAS",13,gold);
        void Fila(float alto,string titulo,int propio,int rival){
            Fill(Centrar(alto,330,31),uva,8);
            Text(Centrar(alto,186,28),titulo,13,paper);
            Text(new Rect(46,alto-14,78,28),propio.ToString(),17,gold);
            Text(new Rect(276,alto-14,78,28),rival.ToString(),17,gold);
        }
        var yo=balance[0];var otro=balance[1];
        if(fichas){
            Fila(y-3,"PARES",yo.pares,otro.pares);
            Fila(y+34,"FICHAS CAPTURADAS",yo.capturas,otro.capturas);
        }else if(sapo){
            Fila(y-3,"ARGOLLAS CON PUNTOS",yo.aciertos,otro.aciertos);
            Fila(y+34,"EN LA BOCA",yo.bocas,otro.bocas);
        }else if(pool!=null){
            Fila(y-3,"EMBOCADAS",yo.aciertos,otro.aciertos);
            Fila(y+34,"FALTAS",yo.faltas,otro.faltas);
        }else{
            Fila(y-3,"AMBAS BOLAS",yo.dosBolas,otro.dosBolas);
            Fila(y+34,"3 O MÁS BANDAS",yo.bandas,otro.bandas);
        }
        Text(Centrar(y+77,348,35),Recibo,14,gold);
        var consejo=Centrar(y+122,344,37);
        Fill(Centrar(y+100,312,2),uva);
        Text(consejo,ConsejoLibre(),12,paper);
        Button(PlayButton,"REVANCHA",gold,22);
        Button(BackButton,"VOLVER AL PATIO",uva,16);
    }
}
