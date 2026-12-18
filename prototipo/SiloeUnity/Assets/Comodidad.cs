using UnityEngine;

// Preferencias locales de presentación. No modifican la puntería ni las recompensas.
public sealed partial class Tejo {
    const string ClaveAyudas="siloe.comodidad.1";
    bool viendoAyudas;
    int preferenciasVista;
    bool CamaraEstable=>(preferenciasVista&1)!=0;
    bool AltoContraste=>(preferenciasVista&2)!=0;
    bool Vibracion=>(preferenciasVista&4)==0;
    readonly GUIContent textoLegible=new GUIContent();
    Rect AbrirAyudas=>new Rect(289,H*.104f-25,98,50);
    Rect AyudaJuego(int i)=>Centrar(H*(.302f+.214f*i),350,60);
    static readonly string[] opcionesVista={"CÁMARA FIJA","FONDO DE TEXTO","VIBRACIÓN"};
    static readonly string[] leyendasVista={
        "Sin zoom automático al lanzar ni sacudidas.",
        "Un fondo oscuro detrás de los avisos.",
        "Al acertar en tejo, si el teléfono lo permite."
    };
    void LeerAyudas(){
#if !PRUEBA_PATIO
        preferenciasVista=PlayerPrefs.GetInt(ClaveAyudas,0)&7;
#endif
    }
    void PanelAyudas(){
        Title("AYUDAS",H*.104f,29,gold);
        Title("SE GUARDAN EN ESTE TELÉFONO",H*.175f,13,paper);
        for(int i=0;i<3;i++){
            var r=AyudaJuego(i);
            bool activo=i==0?CamaraEstable:i==1?AltoContraste:Vibracion;
            Card(r,activo?jade:uva,15);
            Text(new Rect(r.x+5,r.y,250,60),opcionesVista[i],17,paper);
            var estado=new Rect(r.xMax-91,r.y+8,81,44);
            Fill(estado,activo?gold:ink,13);
            Text(estado,activo?"SÍ":"NO",17,activo?ink:paper);
            Text(Centrar(r.center.y+53,386,32),leyendasVista[i],13,paper);
        }
        Button(FinPractica,"VOLVER A AJUSTES",gold,18);
    }
    void AccionAyudas(Vector2 p,bool down){
        if(Input.GetKeyDown(KeyCode.Escape) || down && FinPractica.Contains(p)){viendoAyudas=false;return;}
        if(!down)return;
        for(int i=0;i<3;i++){
            if(!AyudaJuego(i).Contains(p))continue;
            preferenciasVista^=1<<i;
#if !PRUEBA_PATIO
            PlayerPrefs.SetInt(ClaveAyudas,preferenciasVista);
            PlayerPrefs.Save();
#endif
            return;
        }
    }
    void PlacaTexto(Rect r,string mensaje,int tam){
        textoLegible.text=mensaje;
        Vector2 medida=type.CalcSize(textoLegible);
        float ancho=Mathf.Min(r.width+8,medida.x+14);
        float altura=Mathf.Min(r.height+4,Mathf.Max(tam*1.42f,medida.y+4));
        Fill(new Rect(r.center.x-ancho/2,r.center.y-altura/2,ancho,altura),ink,7);
    }
}
