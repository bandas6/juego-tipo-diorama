using UnityEngine;

// Trayectoria de una bola que ya cruzó el labio. Se integra con el reloj
// de la mesa, incluso cuando es la última bola que queda en movimiento.
public struct CaidaTronera {
    Vector2 entrada,centro,desvio;
    float duracion,tiempo;
    public bool Activa=>tiempo<duracion;
    public float Progreso=>duracion>0?Mathf.Clamp01(tiempo/duracion):0;
    public Vector2 Posicion{
        get{
            float t=Progreso;
            return Vector2.Lerp(entrada,centro,t*(2-t))+desvio*(4*t*(1-t));
        }
    }
    public float Descenso=>.158f*Progreso*Progreso;
    public void Entrar(Vector2 origen,Vector2 velocidad,Vector2 boca){
        entrada=origen;centro=boca;
        var radial=(boca-origen).normalized;
        var tangente=velocidad-radial*Vector2.Dot(velocidad,radial);
        desvio=Vector2.ClampMagnitude(tangente*.021f,.019f);
        duracion=Mathf.Lerp(.43f,.30f,Mathf.Clamp01(velocidad.magnitude/3));
        tiempo=0;
    }
    public bool Avanzar(){
        float antes=tiempo;
        tiempo+=TresBandas.Paso;
        // El sonido coincide con la llegada al fondo de la cazoleta.
        return antes<duracion*.76f && tiempo>=duracion*.76f;
    }
}
