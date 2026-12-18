using UnityEngine;

public sealed partial class Tejo {
    [System.Serializable] sealed class AvisoPatio {
        public string titulo,fecha,desarrollador,correo;
        public SeccionPatio[] secciones;
    }
    [System.Serializable] sealed class SeccionPatio {
        public string nombre,texto;
    }
    AvisoPatio avisoDatos;
    int paginaDatos=-1;
    GUIStyle lecturaAviso;
    Rect PrivacidadJuegos=>new Rect(237,H-75,147,54);
    Rect PrivacidadAjustes=>new Rect(12,H*.104f-25,109,50);
    Rect AnteriorAviso=>new Rect(18,H-76,159,52);
    Rect SiguienteAviso=>new Rect(188,H-76,194,52);
    void AbrirAviso(){
        if(avisoDatos==null)avisoDatos=JsonUtility.FromJson<AvisoPatio>(Resources.Load<TextAsset>("Privacidad").text);
        paginaDatos=0;
    }
    void TocarAviso(Vector2 p,bool down,bool atras){
        if(atras || down && Volver.Contains(p)){paginaDatos=-1;return;}
        if(!down || Input.touchCount>1)return;
        if(AnteriorAviso.Contains(p))paginaDatos--;
        else if(SiguienteAviso.Contains(p)){
            paginaDatos++;
            if(paginaDatos==avisoDatos.secciones.Length)paginaDatos=-1;
        }
    }
    void PintarAviso(){
        Fill(new Rect(0,0,400,H),new Color32(50,25,60,255));
        Banderas(-52);
        Card(Volver,paper,14);
        Dibujo(Arte("volver"),Cuadro(Volver.center,30));
        Mascota(new Vector2(354,49),46);
        Text(Centrar(49,232,38),"PRIVACIDAD",23,gold);
        Text(Centrar(90,374,22),avisoDatos.titulo,12,paper);
        int total=avisoDatos.secciones.Length;
        float paso=352f/total;
        for(int i=0;i<total;i++)Fill(new Rect(24+i*paso,106,paso-4,6),i<=paginaDatos?gold:uva,3);
        var seccion=avisoDatos.secciones[paginaDatos];
        Card(new Rect(16,128,368,H-226),paper,18);
        Text(new Rect(27,142,286,34),seccion.nombre,17,ink);
        Fill(new Rect(319,142,50,32),ink,12);
        Text(new Rect(319,142,50,32),(paginaDatos+1)+" / "+total,12,paper);
        if(lecturaAviso==null){
            lecturaAviso=new GUIStyle{font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),
                alignment=TextAnchor.UpperLeft,wordWrap=true,richText=false};
            lecturaAviso.normal.textColor=ink;
        }
        var espacio=new Rect(35,188,330,H-360);
        textoLegible.text=seccion.texto;
        lecturaAviso.fontSize=H<690?18:20;
        while(lecturaAviso.fontSize>15 && lecturaAviso.CalcHeight(textoLegible,espacio.width)>espacio.height)
            lecturaAviso.fontSize--;
#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
        if(lecturaAviso.CalcHeight(textoLegible,espacio.width)>espacio.height)
            throw new System.Exception("Texto de privacidad recortado en "+seccion.nombre);
#endif
        GUI.Label(espacio,textoLegible,lecturaAviso);
        Fill(new Rect(36,H-161,328,2),new Color32(204,167,129,255));
        Text(Centrar(H-144,344,24),avisoDatos.desarrollador+"  •  "+avisoDatos.fecha,11,ink);
        Text(Centrar(H-120,330,24),avisoDatos.correo,15,ink);
        Button(AnteriorAviso,paginaDatos==0?"VOLVER":"ANTERIOR",uva,15);
        Button(SiguienteAviso,paginaDatos==total-1?"CERRAR":"SIGUIENTE",gold,17);
    }
}
