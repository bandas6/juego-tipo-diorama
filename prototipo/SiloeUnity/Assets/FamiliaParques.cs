using UnityEngine;

public sealed partial class Tejo {
    bool mesaTradicional;
    int plazasParques=2;
    Mesh placaRapida,placaTradicional;
    readonly int[] asientosParques=new int[4];
    readonly string[] coloresParques={"AMARILLAS","VERDES","ROJAS","AZULES"};
    int IdParques(int j)=>asientosParques[j];
    string NombreParques(int j)=>Dos?"J"+(j+1):j==0?"TÚ":Nombres[IdParques(j)];
    void ReunirParques(){
        asientosParques[0]=jugador;asientosParques[1]=Rival;
        int siguiente=2;
        for(int i=0;i<Nombres.Length && siguiente<parques.Jugadores;i++)
            if(i!=jugador && i!=Rival && liga.Disponible(i))asientosParques[siguiente++]=i;
    }
    void VestirParques(bool grande){
        if(!placaParques)return;
        var filtro=placaParques.GetComponent<MeshFilter>();
        if(!placaRapida)placaRapida=filtro.sharedMesh;
        if(grande && !placaTradicional)placaTradicional=PiezasPatio.Pieza("ParquesTradicional");
        filtro.sharedMesh=grande?placaTradicional:placaRapida;
        peonesParques.SetActive(!grande && mode!=Mode.Parques);
    }
    Rect ReglaParques(int i)=>new Rect(13+191*i,94,183,44);
    Rect PlazasParques(int n)=>new Rect(14+126*(n-2),Mathf.Max(147,H*.238f-24),118,44);
    bool ElegirParques(Vector2 p){
        for(int i=0;i<2;i++)if(ReglaParques(i).Contains(p)){
            mesaTradicional=i==1;VestirParques(mesaTradicional);serieLocal=default;
            return true;
        }
        if(mesaTradicional)for(int n=2;n<=4;n++)if(PlazasParques(n).Contains(p)){
            plazasParques=n;
            return true;
        }
        return false;
    }
    void ElegirFamilia(){
        Button(ReglaParques(0),"RÁPIDA",mesaTradicional?ink:gold,16);
        Button(ReglaParques(1),"TRADICIONAL",mesaTradicional?gold:ink,16);
        if(mesaTradicional){
            for(int n=2;n<=4;n++)Button(PlazasParques(n),n+" JUGADORES",plazasParques==n?jade:ink,12);
        }else Button(EntrenarBillar,"ENSAYAR UN TURNO",jade,15);
        Card(Centrar(H*.697f,374,88),ink,15);
        Title(mesaTradicional?"4 FICHAS  •  68 CASILLAS":"2 FICHAS  •  44 CASILLAS",H*.697f-24,15,gold);
        Title(mesaTradicional?"Con pares salen todas y repites.":"Una ficha afuera. Saca pares para liberar la otra.",H*.697f,12,paper);
        Title("La estrella protege. Llega con número exacto.",H*.697f+23,12,paper);
    }
    Vector2 CeldaFamilia(int j,int i,int avance){
        Vector2 p;
        if(avance<0)p=new Vector2(1.84f+3.32f*(i%2),1.84f+3.32f*(i/2));
        else if(avance>=68)p=new Vector2(avance-67,9);
        else{
            int n=(avance+1)%68,k=n%17;
            p=k==0?new Vector2(0,9):k<=8?new Vector2(k-1,8):new Vector2(8,16-k);
            for(int v=0;v<n/17;v++)p=new Vector2(18-p.y,p.x);
        }
        for(int v=0;v<parques.ColorDe(j);v++)p=new Vector2(18-p.y,p.x);
        return p-Vector2.one*9;
    }
    void MarcadorFamilia(){
        var col=ColumnaParques;
        int n=parques.Jugadores;
        float ancho=(ParquesAncho?col.width:314)/n;
        for(int j=0;j<n;j++){
            var r=new Rect((ParquesAncho?col.x:74)+ancho*j,ParquesAncho?69:10,ancho-4,ParquesAncho?81:62);
            Card(r,j==turn?EquipoPeon(j):ink,10);
            var tinta=j==turn && j==0?ink:paper;
            int id=IdParques(j);
            var c=new Vector2(r.center.x,r.y+(ParquesAncho?22:19));
            Dot(c,18,EquipoPeon(j));
            RetratoMesa(id,Cuadro(c,32),cierreParques && j==parques.Ganador);
            string nombre=NombreParques(j);
            if(nombre.Length>8 && ancho<105)nombre="J"+(j+1);
            if(ParquesAncho)Text(new Rect(r.x,r.y+40,r.width,19),nombre,ancho<85?9:11,tinta);
            Text(new Rect(r.x,r.yMax-24,r.width,22),(!ParquesAncho?"J"+(j+1)+"  ":"")+parques.EnMeta(j)+"/4",12,tinta);
        }
    }
    void ResultadoFamilia(){
        float y=H*.44f;
        Card(Centrar(y,364,324),ink,22);
        Title("¡GANÓ "+NombreParques(parques.Ganador)+"!",y-131,21,gold);
        Title(parques.Tiradas+" TIRADAS   •   FICHAS EN META",y-99,13,paper);
        for(int j=0;j<parques.Jugadores;j++){
            float fila=y-63+53*j;
            int id=IdParques(j);
            Dot(new Vector2(55,fila),22,EquipoPeon(j));
            RetratoMesa(id,Cuadro(new Vector2(55,fila),38),j==parques.Ganador);
            Text(new Rect(80,fila-20,193,40),(Dos?"J"+(j+1)+"  ":"")+Nombres[id],14,paper);
            Text(new Rect(267,fila-20,90,40),parques.EnMeta(j)+" / 4",18,EquipoPeon(j));
        }
        Button(PlayButton,"REVANCHA",gold,21);
        Button(BackButton,"MI PATIO",uva,17);
    }
}
