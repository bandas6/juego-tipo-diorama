using UnityEngine;

// Un barrido de muñeca, medido en las mismas unidades de arrastre que el dedo.
// No consume el azar del rival ni modifica el vuelo después de soltar.
public readonly struct Punteria {
    public readonly float amplitud,semiperiodo;
    readonly float fase;
    public const float Centro=16;
    public bool Guiado=>amplitud==0;
    public Punteria(int paso,int ronda,bool alameda,bool tutorial,int codigo=0){
        int grado=paso+(alameda?3:0);
        amplitud=tutorial?0:44+5*grado;
        semiperiodo=1.39f-.062f*grado;
        // Cada ronda entra por un punto distinto del vaivén.
        // Para retos, la misma clave fija el comienzo del barrido en cada dispositivo.
        float desplazamiento=codigo==0?0:((codigo*37L+ronda*53L)%997)*(2f/997);
        fase=.52f+1.4f*(ronda-1)+.23f*grado+desplazamiento;
    }
    public float Desvio(float segundos)=>amplitud*Mathf.Sin(Mathf.PI*(fase+segundos/semiperiodo));
    public static string Lectura(Vector2 blanco){
        if(Mathf.Abs(blanco.x)>Mathf.Abs(blanco.y))return blanco.x<0?"A LA IZQUIERDA":"A LA DERECHA";
        return blanco.y<0?"TE QUEDASTE CORTO":"TE PASASTE DE FUERZA";
    }
}
