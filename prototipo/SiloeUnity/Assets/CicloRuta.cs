using UnityEngine;

public sealed partial class Tejo {
    const string ClaveCielo="siloe.cielo.1";
    static readonly string[] Cielos={"AUTO","DÍA","TARDE","NOCHE"};
    static readonly int LuzRuta=Shader.PropertyToID("_LuzRuta");
    int cielo=-1;
    float relojCielo;
    Vector2 luzRuta;
    Rect CambioCielo=>new Rect(264,17,121,49);
    // Tres minutos de visita. Las dos componentes son las mezclas de tarde y noche.
    public static Vector2 LuzDelMapa(float segundos){
        float t=Mathf.Repeat(segundos,180);
        float S(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        float entrada=S(44,65),oscuro=S(87,108),amanecer=S(148,166),dia=S(166,180);
        return new Vector2(entrada-oscuro+amanecer-dia,oscuro-amanecer);
    }
    void CambiarCielo(){
        cielo=(cielo+1)%4;
        DatosLocales.SetInt(ClaveCielo,cielo);DatosLocales.Save();
    }
    void ActualizarCielo(){
        bool mapa=SobreRuta && !viendoRecuerdo;
        bool inicio=cielo<0;
        if(inicio)cielo=Mathf.Clamp(DatosLocales.GetInt(ClaveCielo,0),0,3);
        if(mapa && cielo==0)relojCielo+=Mathf.Min(.1f,Time.deltaTime);
        var destino=cielo==0?LuzDelMapa(relojCielo):cielo==2?Vector2.right:cielo==3?Vector2.up:Vector2.zero;
        luzRuta=inicio?destino:Vector2.MoveTowards(luzRuta,destino,Time.deltaTime*1.35f);
        Shader.SetGlobalVector(LuzRuta,new Vector4(luzRuta.x,luzRuta.y,0,0));
        sonido.Cielo(mapa,luzRuta,Time.deltaTime);
    }
}
