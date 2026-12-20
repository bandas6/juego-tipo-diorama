using UnityEngine;

// Metros y segundos. X e Y siguen la greda inclinada, Z es la distancia a la greda.
public sealed class Tiro {
    public enum Golpe { Ninguno, Greda, Madera, Borde, Bocin, Tejo, Piso }
    public const float Radio=.0664f, Alto=.019f, Limite=.5f-Radio;
    const float Labio=.089f+Radio, Paso=1f/240, Gravedad=9.81f;
    static readonly Vector2[] direcciones={
        new Vector2(1,1).normalized,new Vector2(-1,1).normalized,
        new Vector2(-1,-1).normalized,new Vector2(1,-1).normalized
    };
    public struct Disco {
        public Vector2 p,v;
        public float altura,subida;
        public bool fuera,dentro;
        public Disco(Vector2 pos) : this(){p=pos;altura=Alto;}
    }
    public struct Vuelo {
        public Vector3 inicio,velocidad;
        public float duracion;
        public Vector3 En(float s)=>inicio+velocidad*s+Vector3.down*(.5f*Gravedad*s*s);
        public static Vuelo Crear(Vector3 desde,Vector2 blanco){
            Vector3 delta=Cancha.OnClay(blanco,Alto)-desde;
            float t=Mathf.Clamp(.48f+delta.z*.076f,.56f,.85f);
            return new Vuelo{inicio=desde,velocidad=delta/t+Vector3.up*(Gravedad*t*.5f),duracion=t};
        }
    }
    public static float Pendiente(Vector3 salida,Vector2 blanco){
        var v=Vuelo.Crear(salida,blanco).velocidad;
        return v.x/v.z;
    }
    public static Vector2 Apuntar(float lateral,float fuerza){
        // La pendiente suave cerca del centro conserva el control fino al soltar.
        float x=Mathf.Max(0,Mathf.Abs(lateral)-2f)/150f;
        float y=fuerza-.68f;
        return new Vector2(Mathf.Sign(lateral)*Mathf.Min(.69f,.30f*x+.08f*x*x),
            Mathf.Clamp(1.28f*y+7f*y*y*y,-.74f,.64f));
    }
    // Se llama al detenerse el segundo tejo. -1 indica que no hay mano.
    public int Mano(int primero){
        if(primero+Premio!=0 || (anterior.fuera && actual.fuera))return -1;
        return !anterior.fuera && (actual.fuera || anterior.p.sqrMagnitude<=actual.p.sqrMagnitude)?0:1;
    }
    public static float Extremo(Vector2 p)=>Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.y));
    public static Vector2 Mecha(int i)=>direcciones[i]*.151f;
    static float Distancia2(Vector2 p,Vector2 a,Vector2 b){
        Vector2 e=b-a;
        return (p-a-e*Mathf.Clamp01(Vector2.Dot(p-a,e)/e.sqrMagnitude)).sqrMagnitude;
    }
    // Desde el centro del bocín a la punta y de ahí a la media base, en metros.
    public const float PuntaPapel=.077f,LargoPapel=.118f,SemibasePapel=.068f;
    // La cara de cada papel mide 118 mm de largo y 136 mm en la base.
    public static int Papel(Vector2 p,int mascara){
        float mejor=Radio*Radio;
        int indice=-1;
        for(int i=0;i<4;i++){
            if((mascara & (1<<i))==0)continue;
            Vector2 n=direcciones[i];
            Vector2 q=new Vector2(Vector2.Dot(p,n)-PuntaPapel,Mathf.Abs(p.y*n.x-p.x*n.y));
            Vector2 b=new Vector2(LargoPapel,SemibasePapel);
            float d=q.x<=b.x && q.y*b.x<=q.x*b.y?0:
                Mathf.Min(Distancia2(q,Vector2.zero,b),Distancia2(q,b,new Vector2(b.x,0)));
            if(d<mejor){mejor=d;indice=i;}
        }
        return indice;
    }

    public Disco actual,anterior;
    public Golpe golpe {get;private set;}
    public int mecha {get;private set;}=-1;
    public float tiempo {get;private set;}
    public float contacto {get;private set;}
    public float DesdeGolpe=>tiempo-contacto;
    public bool Listo=>golpe!=Golpe.Ninguno && DesdeGolpe>.39f && Quieto(actual) && Quieto(anterior);
    public int Premio=>(actual.dentro?6:0)+(mecha>=0?3:0);
    public Vector3 Posicion=>golpe==Golpe.Ninguno?vuelo.En(tiempo):Cancha.OnClay(actual.p,actual.altura);
    public Vector3 punto {get;private set;}
    public readonly Vuelo vuelo;
    readonly int activas;
    readonly Disco enCaja;
    public Tiro Repetir()=>new Tiro(vuelo,activas,enCaja);
    float resto;

    public Tiro(Vuelo v,int mascara,Disco previo){
        vuelo=v;activas=mascara;anterior=enCaja=previo;
    }
    static bool Quieto(Disco d)=>d.fuera || (d.subida==0 && d.v.sqrMagnitude<.0001f);
    public void Avanzar(float dt){
        resto+=dt;
        while(resto>=Paso && !Listo){
            resto-=Paso;
            tiempo+=Paso;
            if(golpe==Golpe.Ninguno)BuscarContacto();
            else{
                Mover(ref actual);
                Mover(ref anterior);
                if(!anterior.fuera && !actual.fuera){
                    Separar();
                    Ajustar(ref actual);
                    Ajustar(ref anterior);
                }
            }
        }
    }
    void BuscarContacto(){
        Vector3 w=vuelo.En(tiempo);
        Vector2 p=new Vector2(w.x,(w.y-.38f)*.5f+w.z*.8660254f);
        float h=(w.y-.38f)*.8660254f-w.z*.5f;
        float borde=Extremo(p);
        bool respaldo=w.z>=.512f-Radio && Mathf.Abs(w.x)<.61f;
        bool piso=w.y<=Alto;
        bool madera=borde>Limite && borde<.568f+Radio;
        bool choca=!anterior.fuera && !anterior.dentro && (p-anterior.p).sqrMagnitude<4*Radio*Radio;
        int papel=h<=.045f?Papel(p,activas):-1;
        float nivel=choca?3*Alto:madera?Alto+.028f:papel>=0?.04f:p.magnitude<Labio?.032f:Alto;
        if(!respaldo && !piso && h>nivel)return;
        contacto=tiempo;
        punto=w;
        Vector3 entrada=vuelo.velocidad+Vector3.down*(Gravedad*tiempo);
        Vector2 tangente=new Vector2(entrada.x,entrada.y*.5f+entrada.z*.8660254f);
        float rapidez=Mathf.Clamp(.5f*entrada.z-.8660254f*entrada.y,1,8);
        actual=new Disco(p){altura=h};
        if(piso || (borde>.568f && !respaldo)){
            golpe=Golpe.Piso;
            actual.fuera=true;
            return;
        }
        if(choca){
            golpe=Golpe.Tejo;
            actual.v=tangente*.33f;
            actual.subida=rapidez*.19f;
            // Un contacto sobre la cara empuja ambos discos en direcciones opuestas.
            Vector2 n=Normal(p-anterior.p);
            float impulso=rapidez*Mathf.Lerp(.32f,.1f,Vector2.Distance(p,anterior.p)/(2*Radio));
            actual.v+=n*impulso;
            anterior.v-=n*impulso;
            return;
        }
        if(respaldo || madera){
            golpe=Golpe.Madera;
            Vector2 n=Normal(p-Acotar(p));
            actual.v=tangente*.12f-n*rapidez*.28f;
            actual.subida=respaldo?0:rapidez*.18f;
            return;
        }
        mecha=papel;
        if(p.magnitude<=.043f && !anterior.dentro){
            // Ayuda de centrado del modo arcade. El tejo encaja al fondo del aro.
            golpe=Golpe.Bocin;
            actual.dentro=true;
        }else if(p.magnitude<Labio){
            golpe=Golpe.Borde;
            actual.v=Normal(p)*rapidez*.24f+tangente*.12f;
            actual.subida=rapidez*.22f;
        }else{
            golpe=Golpe.Greda;
            actual.v=tangente*.14f;
            actual.subida=rapidez*.055f;
        }
    }
    static Vector2 Normal(Vector2 v)=>v.sqrMagnitude<.000001f?Vector2.down:v.normalized;
    static Vector2 Acotar(Vector2 p)=>new Vector2(Mathf.Clamp(p.x,-Limite,Limite),Mathf.Clamp(p.y,-Limite,Limite));
    static void Mover(ref Disco d){
        if(d.fuera)return;
        if(d.dentro){
            d.p=Vector2.MoveTowards(d.p,Vector2.zero,Paso*.6f);
            d.altura=Mathf.MoveTowards(d.altura,-.035f,Paso*.83f);
            return;
        }
        d.subida-=Gravedad*Paso;
        d.altura+=d.subida*Paso;
        d.p+=d.v*Paso;
        if(d.altura<=Alto){
            d.altura=Alto;
            d.subida=0;
            d.v=Vector2.MoveTowards(d.v,Vector2.zero,12f*Paso);
        }else d.v.y-=.5f*Gravedad*Paso;
        Ajustar(ref d);
    }
    static void Ajustar(ref Disco d){
        if(d.dentro)return;
        if(d.altura<Alto+.028f){
            Vector2 pared=d.p-Acotar(d.p);
            if(pared.sqrMagnitude>0){
                Vector2 n=Normal(pared);
                d.p-=pared;
                d.v-=1.38f*Mathf.Max(0,Vector2.Dot(n,d.v))*n;
            }
        }
        if(d.altura<.032f && d.p.sqrMagnitude<Labio*Labio){
            Vector2 n=Normal(d.p);
            d.p=n*Labio;
            d.v-=1.25f*Mathf.Min(0,Vector2.Dot(d.v,n))*n;
        }
    }
    void Separar(){
        if(actual.dentro || anterior.dentro || Mathf.Abs(actual.altura-anterior.altura)>2*Alto)return;
        Vector2 delta=actual.p-anterior.p;
        float solape=2*Radio-delta.magnitude;
        if(solape<=0)return;
        Vector2 n=Normal(delta);
        actual.p+=n*(solape*.5f);
        anterior.p-=n*(solape*.5f);
        float impulso=Mathf.Max(0,Vector2.Dot(anterior.v-actual.v,n))*.68f;
        actual.v+=n*impulso;
        anterior.v-=n*impulso;
    }
}
