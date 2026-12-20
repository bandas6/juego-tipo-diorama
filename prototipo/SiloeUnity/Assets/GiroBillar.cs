using UnityEngine;

// Modelo reducido de giro en el paño. El golpe al centro conserva la
// calibración de las postales y la clase. Un tiro descentrado reparte la
// energía entre avance y rotación. No se combina con un segundo impulso.
public struct GiroBillar {
    Vector2 giro,pendiente;
    float deslizamiento;
    public static bool Valido(Vector2 toque)=>toque.sqrMagnitude<=1.00001f;
    public float Iniciar(float fuerza,Vector2 toque){
        giro=toque;
        pendiente=Vector2.zero;
        deslizamiento=0;
        return fuerza*5.1f/Mathf.Sqrt(1+.19f*toque.sqrMagnitude);
    }
    public bool Deslizando=>deslizamiento>0;
    // La guía estima el primer tramo libre con la misma fricción que en
    // la mesa. Simula solo la tiradora, sin alterar el turno ni las bolas.
    public static Vector2 Prever(Vector2 dir,float distancia,float fuerza,Vector2 toque,Vector2 normal,bool banda){
        var sim=new GiroBillar();
        float inicial=sim.Iniciar(fuerza,toque);
        float final2=inicial*inicial-2*.455f*distancia;
        if(final2<=0)return Vector2.zero;
        float final=Mathf.Sqrt(final2);
        float pasos=(inicial-final)/(.455f*TresBandas.Paso);
        sim.giro.y*=Mathf.Pow(1-.72f*TresBandas.Paso,pasos);
        sim.giro.x*=Mathf.Pow(1-.48f*TresBandas.Paso,pasos);
        var antes=dir*final;
        float normalVel=Vector2.Dot(antes,normal);
        var despues=antes-normal*((banda?1.865f:.978f)*normalVel);
        if(banda)sim.Banda(ref despues,normal,-normalVel);
        else sim.Bola(antes,despues);
        Vector2 avance=Vector2.zero;
        for(int i=0;i<92 && avance.sqrMagnitude<.25f*.25f;i++){
            sim.Avanzar(ref despues);
            despues=Vector2.MoveTowards(despues,Vector2.zero,.455f*TresBandas.Paso);
            avance+=despues*TresBandas.Paso;
        }
        return avance;
    }
    public void Avanzar(ref Vector2 velocidad){
        if(giro.sqrMagnitude>0){
            giro.y*=1-.72f*TresBandas.Paso;
            giro.x*=1-.48f*TresBandas.Paso;
        }
        if(!Deslizando)return;
        float dt=Mathf.Min(TresBandas.Paso,deslizamiento);
        var paso=pendiente*(dt/deslizamiento);
        velocidad+=paso;
        pendiente-=paso;
        deslizamiento-=dt;
    }
    public void Bola(Vector2 antes,Vector2 despues){
        deslizamiento=0;
        if(giro.y==0)return;
        // Recuperar progresivamente parte de la velocidad normal cedida.
        // Un roce fino conserva la tangente y apenas frena la tiradora.
        var cedida=antes-despues;
        pendiente=cedida*(.37f*giro.y);
        giro.y=0;
        deslizamiento=Mathf.Clamp(pendiente.magnitude/6.4f,.045f,.18f);
    }
    public void Banda(ref Vector2 velocidad,Vector2 normal,float impacto){
        deslizamiento=0;
        giro.y*=.32f;
        if(giro.x==0)return;
        // Normal hacia dentro del paño. La fricción lateral depende del
        // sentido de giro y del componente que llega perpendicular a banda.
        float limite=velocidad.magnitude;
        var tangente=new Vector2(-normal.y,normal.x);
        velocidad=Vector2.ClampMagnitude(velocidad+tangente*(impacto*.245f*giro.x),limite);
        giro.x*=.46f;
    }
}
