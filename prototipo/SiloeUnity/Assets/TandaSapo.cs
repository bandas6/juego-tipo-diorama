using UnityEngine;

// Un reloj común impide que las colisiones dependan de los FPS o del orden
// de dibujo. Cada pieza conserva sus puntos hasta retirar la tanda completa.
public sealed class TandaSapo {
    public const int Capacidad=6;
    readonly Argolla[] fichas=new Argolla[Capacidad];
    public Argolla this[int i]=>fichas[i];
    public int Cantidad {get;private set;}
    public bool EnJuego {get;private set;}
    public bool Completa=>Cantidad==Capacidad && !EnJuego;
    public int Puntos {get;private set;}
    public int Premio=>Puntos-previo;
    public int Choques {get;private set;}
    public bool Tintineo {get;private set;}
    public float Tiempo {get;private set;}
    public Vector3 Impacto {get;private set;}
    public Argolla Sonora {get;private set;}
    float resto,ultimo;
    int previo;

    MesaSapo mesa;
    public void Recoger(MesaSapo tipo=MesaSapo.Siloe){
        mesa=tipo;
        System.Array.Clear(fichas,0,Capacidad);
        Cantidad=Puntos=previo=Choques=0;
        EnJuego=Tintineo=false;
        Sonora=null;
    }
    public Argolla Lanzar(Vector2 meta){
        if(EnJuego || Completa)throw new System.InvalidOperationException("Tanda ocupada o completa");
        EnJuego=true;
        previo=Puntos;
        Tiempo=resto=0;
        ultimo=-1;
        Choques=0;
        return fichas[Cantidad++]=new Argolla(meta,mesa);
    }
    public void Avanzar(float dt){
        Tintineo=false;
        Sonora=null;
        for(int i=0;i<Cantidad;i++)fichas[i].IniciarCuadro();
        if(!EnJuego)return;
        resto+=dt;
        while(resto>=Argolla.Paso && EnJuego){
            resto-=Argolla.Paso;
            Tiempo+=Argolla.Paso;
            EnJuego=false;
            for(int i=0;i<Cantidad;i++){
                var a=fichas[i];
                int antes=a.puntos;
                a.Integrar();
                Puntos+=a.puntos-antes;
                if(a.contacto!=Argolla.Contacto.Ninguno && (Sonora==null || a.puntos>=Sonora.puntos)){
                    Sonora=a;
                    Impacto=a.impacto;
                }
                EnJuego|=!a.fin;
            }
            for(int i=1;i<Cantidad;i++){
                for(int j=0;j<i;j++){
                    var a=fichas[i];
                    var b=fichas[j];
                    if(!a.Chocar(b))continue;
                    Choques++;
                    if(Tiempo-ultimo<.065f)continue;
                    ultimo=Tiempo;
                    Tintineo=true;
                    Impacto=(a.posicion+b.posicion)*.5f;
                }
            }
            // Límite de seguridad para una pieza atrapada entre otras y el borde.
            if(Tiempo>3.4f)EnJuego=false;
        }
    }
}
