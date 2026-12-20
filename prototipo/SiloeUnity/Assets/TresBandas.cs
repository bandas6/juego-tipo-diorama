using UnityEngine;

// Modelo plano de tres bolas de igual masa. Unidades en metros y segundos.
// El contador se cierra en el primer contacto con la segunda bola distinta.
public sealed class TresBandas {
    public const float Radio=.03075f, X=.71f-Radio, Y=1.42f-Radio, Paso=1f/240;
    public readonly Vector2[] p=new Vector2[3],v=new Vector2[3];
    public int Tiradora{get;private set;}
    public int Bandas{get;private set;}
    public int Tocadas{get;private set;}
    public bool Libre{get;private set;}
    public bool Punto=>Tocadas==2 && (Libre || Bandas>=3);
    public bool Rodando{get;private set;}
    public float Impulso{get;private set;}
    public bool Choque{get;private set;}
    public int Golpes{get;private set;}
    public float DistanciaFinal{get;private set;}
    public TrazoBillar Trazo{get;set;}
    public int Primera=>primera;
    int primera;
    public TresBandas(bool libre=false){
        Libre=libre;
        p[0]=new Vector2(-.20f,-.71f);
        p[1]=new Vector2(0,-.71f);
        p[2]=new Vector2(0,.71f);
    }
    public static TresBandas Postal(int semilla){
        var mesa=new TresBandas();
        // Misma separación de las dos bolas de salida y tres apoyos de la roja.
        float reflejo=semilla%2==0?1:-1;
        mesa.p[0].x*=reflejo;
        mesa.p[2].x=((semilla/2)%3-1)*.145f;
        return mesa;
    }
    GiroBillar giro;
    public bool Tirar(int bola,Vector2 direccion,float fuerza,Vector2 toque=default){
        if(Rodando || !GiroBillar.Valido(toque) || bola<0 || bola>1 || !(fuerza>=.08f && fuerza<=1) ||
            !(direccion.sqrMagnitude>.0001f && direccion.sqrMagnitude<10000))return false;
        Tiradora=bola;
        Trazo?.Iniciar(p[bola]);
        Bandas=Tocadas=Golpes=0;primera=-1;
        DistanciaFinal=4;
        v[bola]=direccion.normalized*giro.Iniciar(fuerza,toque);
        Rodando=true;
        return true;
    }
    void Impacto(float fuerza,bool bola){
        if(fuerza>Impulso){Impulso=fuerza;Choque=bola;}
        Golpes++;
    }
    void Borde(int i,float rapidez,Vector2 hasta,bool vertical,float limite){
        if(i==Tiradora && Tocadas<2){
            Bandas++;
            if(Trazo!=null){
                var desde=p[i];
                float t=vertical?(limite-desde.x)/(hasta.x-desde.x):(limite-desde.y)/(hasta.y-desde.y);
                var centro=Vector2.Lerp(desde,hasta,t);
                centro.x=Mathf.Clamp(centro.x,-X,X);
                centro.y=Mathf.Clamp(centro.y,-Y,Y);
                Trazo.Agregar(centro,Bandas);
            }
        }
        Impacto(Mathf.Abs(rapidez),false);
    }
    void Avanzar(int i){
        var u=v[i];
        if(i==Tiradora)giro.Avanzar(ref u);
        float rapidez=u.magnitude;
        if(rapidez<=0)return;
        u*=Mathf.Max(0,1-.455f*Paso/rapidez);
        var q=p[i]+u*Paso;
        if(q.x>X || q.x< -X){
            float borde=q.x>0?X:-X;
            if(u.x*borde>0){
                float golpe=u.x;
                Borde(i,golpe,q,true,borde);
                u.x*=-.865f;
                if(i==Tiradora)giro.Banda(ref u,Vector2.left*Mathf.Sign(borde),Mathf.Abs(golpe));
            }
            q.x=borde-(q.x-borde)*.865f;
        }
        if(q.y>Y || q.y< -Y){
            float borde=q.y>0?Y:-Y;
            if(u.y*borde>0){
                float golpe=u.y;
                Borde(i,golpe,q,false,borde);
                u.y*=-.865f;
                if(i==Tiradora)giro.Banda(ref u,Vector2.down*Mathf.Sign(borde),Mathf.Abs(golpe));
            }
            q.y=borde-(q.y-borde)*.865f;
        }
        p[i]=q;v[i]=u;
    }
    internal static float Chocar(Vector2[] p,Vector2[] v,int a,int b,out float tiempo,float radio=Radio,float transferencia=.978f){
        tiempo=0;
        var delta=p[b]-p[a];
        float d2=delta.sqrMagnitude;
        if(d2>=4*radio*radio)return 0;
        // Reconstruir la normal en el instante de contacto, antes de que
        // el solapamiento de un paso altere el ángulo de un roce fino.
        var dv=v[a]-v[b];
        float proyeccion=Vector2.Dot(dv,delta);
        float velocidad2=dv.sqrMagnitude;
        float resto=4*radio*radio-d2;
        tiempo=proyeccion>0 && velocidad2>1e-8f?
            Mathf.Min(Paso,resto/(Mathf.Sqrt(proyeccion*proyeccion+velocidad2*resto)+proyeccion)):0;
        var inicial=delta+dv*tiempo;
        float d=inicial.magnitude;
        var normal=d<.000001f?Vector2.right:inicial/d;
        var apartar=normal*((2*radio-d)*.5f);
        p[a]-=apartar;p[b]+=apartar;
        float relativo=Vector2.Dot(dv,normal);
        if(relativo<=0)return 0;
        var impulso=normal*(relativo*transferencia);
        v[a]-=impulso;v[b]+=impulso;
        p[a]-=impulso*tiempo;p[b]+=impulso*tiempo;
        return relativo;
    }
    void Contacto(int a,int b){
        var antes=v[Tiradora];
        float relativo=Chocar(p,v,a,b,out float tiempo);
        if(relativo<=0)return;
        Impacto(relativo,true);
        if(a!=Tiradora && b!=Tiradora)return;
        giro.Bola(antes,v[Tiradora]);
        if(Tocadas==2)return;
        int otra=Tiradora==a?b:a;
        Trazo?.Agregar(p[Tiradora]-v[Tiradora]*tiempo,0,primera==otra?-1:otra);
        if(primera==otra)return;
        if(Tocadas==0)primera=otra;
        Tocadas++;
    }
    public void Actualizar(){
        Impulso=0;
        if(!Rodando)return;
        if(giro.Deslizando && Tocadas<2 && Trazo!=null &&
           (Trazo[Trazo.Cuenta-1].centro-p[Tiradora]).sqrMagnitude>.0009f)
            Trazo.Agregar(p[Tiradora]);
        for(int i=0;i<3;i++)Avanzar(i);
        Contacto(0,1);Contacto(0,2);Contacto(1,2);
        Rodando=giro.Deslizando;
        for(int i=0;i<3;i++){
            p[i]=new Vector2(Mathf.Clamp(p[i].x,-X,X),Mathf.Clamp(p[i].y,-Y,Y));
            if(v[i].sqrMagnitude>.000025f || i==Tiradora && giro.Deslizando)Rodando=true;else v[i]=Vector2.zero;
        }
        if(!Rodando && Tocadas<2)Trazo?.Agregar(p[Tiradora]);
        if(Tocadas==1 && (Libre || Bandas>=3))DistanciaFinal=Mathf.Min(DistanciaFinal,(p[Tiradora]-p[3-Tiradora-primera]).magnitude);
    }
    // La guía puede reiniciar un ensayo en pleno movimiento al cambiar de rumbo.
    internal void CopiarReposo(TresBandas original){
        Libre=original.Libre;
        Rodando=false;
        for(int i=0;i<3;i++){p[i]=original.p[i];v[i]=Vector2.zero;}
    }
    // Evalúa un candidato sin cambiar la mesa de juego. El rival distribuye
    // las pruebas entre fotogramas y golpea con las mismas reglas que la persona.
    public float Ensayar(TresBandas original,int bola,int candidato,out Vector2 dir,out float fuerza){
        CopiarReposo(original);
        int k=candidato/2;
        int otra=candidato%2==0?2:1-bola;
        var delta=p[otra]-p[bola];
        float lado=k%2==0?1:-1;
        float roce=.3f+.64f*((k/2)%7)/6;
        var perpendicular=new Vector2(-delta.y,delta.x).normalized;
        dir=(delta+lado*perpendicular*(2*Radio*roce)).normalized;
        fuerza=k<14?.83f:.97f;
        Tirar(bola,dir,fuerza);
        for(int i=0;i<3900 && Rodando;i++)Actualizar();
        return Punto?100:Mathf.Min(3,Bandas)+Tocadas*2+(4-DistanciaFinal)*2;
    }
}
