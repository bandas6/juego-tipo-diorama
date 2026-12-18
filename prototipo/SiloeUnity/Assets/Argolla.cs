using UnityEngine;

// Coordenadas locales del mueble D. La fuerza elige el alcance sobre el tablero.
// Un paso fijo independiente de los FPS resuelve también los rebotes de la CPU.
public sealed class Argolla {
    public enum Contacto { Ninguno, Tabla, Baranda, Respaldo, Bronce, Aro, Entrada, Piso }
    public const float Radio=.05f, Tabla=1.11f, Tiempo=.90f, Boca=-.30f;
    internal const float Paso=1f/360;
    const float G=9.81f, Base=Tabla+.018f, Altura=1.374f;
    // Distancia medida en el patio desde el borde frontal, no desde el sapo.
    public const float Linea=-.62f-3.5f/EstacionesPatio.EscalaSapo;
    public static readonly Vector3 Inicio=new Vector3(0,1.06f,Linea-.17f);
    static readonly float subida=(Base-Inicio.y)/Tiempo+.5f*G*Tiempo;
    static readonly float cruce=(subida+Mathf.Sqrt(subida*subida-2*G*(Altura-Inicio.y)))/G;
    public static readonly float Centro=Inicio.z+(Boca-Inicio.z)*Tiempo/cruce;
    public const int Huecos=13;
    public static Vector2 Hueco(int i){
        if(i<5)return new Vector2((i-2)*.279f,-.388f);
        int n=(i-5)%4;
        return new Vector2((n<2?-1:1)*(n==0 || n==3?.59f:.372f),i<9?-.062f:.361f);
    }
    public static int Valor(int i)=>i<5?10:i<9?20:30;
    public static Vector2 Apuntar(float lado,float fuerza,float pulso)=>
        new Vector2((lado+.63f*pulso)*.006f,Centro+(fuerza-.65f)*2.15f);
    public static Vector2 ApuntarJugador(float lado,float fuerza,float pulso,bool guia){
        // El pulso desplazado sigue siendo visible. Con guía se amortigua el
        // movimiento fino del pulgar antes de soltar, nunca durante el vuelo.
        float desvio=guia?pulso*(.35f+.45f*Mathf.InverseLerp(12,44,Mathf.Abs(pulso))):pulso;
        var meta=Apuntar(lado,fuerza,desvio);
        if(!guia)return meta;
        var centro=new Vector2(0,Centro);
        var cercano=centro;
        for(int i=0;i<Huecos;i++){
            var h=Hueco(i);
            if((h-meta).sqrMagnitude<(cercano-meta).sqrMagnitude)cercano=h;
        }
        var delta=cercano-meta;
        float ayuda=.44f*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.055f,.116f,delta.magnitude)));
        return meta+ayuda*delta;
    }
    public static Vector2 Rival(System.Random azar,int rival,int diferencia,int ronda){
        // El rival que necesita remontar arriesga más tiros a la boca.
        bool boca=azar.Next(100)<(diferencia>=30 && ronda>=4?73:21+5*(rival%4));
        Vector2 meta=boca?new Vector2(0,Centro):Hueco(azar.Next(rival%3==1?5:0,Huecos));
        float Error()=>(float)(azar.NextDouble()+azar.NextDouble()-1);
        return meta+new Vector2(Error()*(boca?.20f:.086f),Error()*(boca?.154f:.088f));
    }
    public static Vector3 Trayectoria(Vector2 meta,float t)=>
        Inicio+Velocidad(meta)*t-Vector3.up*(.5f*G*t*t);
    static Vector3 Velocidad(Vector2 meta)=>new Vector3(meta.x/Tiempo,subida,(meta.y-Inicio.z)/Tiempo);

    public Vector3 posicion {get;private set;}=Inicio;
    public Vector3 impacto {get;private set;}
    public float edad {get;private set;}
    public int puntos {get;private set;}
    public int rebotes {get;private set;}
    public bool fin {get;private set;}
    public Contacto contacto {get;private set;}
    public float entrada {get;private set;}
    Vector3 v,p=Inicio,destino;
    float quieta,ultimo=-1;
    public bool EnMesa=>!fuera && puntos==0 && p.y>=Tabla;
    public bool TocoBronce {get;private set;}
    bool fuera;
    public Argolla(Vector2 meta){v=Velocidad(meta);}
    internal void IniciarCuadro(){contacto=Contacto.Ninguno;}
    internal void Integrar(){
        if(fin)return;
        edad+=Paso;
        if(puntos>0){
            entrada=Mathf.Min(1,entrada+Paso/.18f);
            posicion=Vector3.Lerp(p,destino,entrada);
            fin=entrada>=1;
            return;
        }
        Simular();
        posicion=p;
        quieta=rebotes>0 && v.sqrMagnitude<.025f?quieta+Paso:0;
        if(quieta>.08f)fin=true;
        if(fin)v=Vector3.zero;
    }
    // Dos arandelas de igual masa. El espesor limita los contactos en altura.
    // Separamos los cantos aun si ya se alejan, pero sólo hay impulso al acercarse.
    internal bool Chocar(Argolla otra){
        if((fin && otra.fin) || !EnMesa || !otra.EnMesa)return false;
        var delta=p-otra.p;
        if(Mathf.Abs(delta.y)>.029f)return false;
        var plano=new Vector3(delta.x,0,delta.z);
        if(plano.sqrMagnitude>=4*Radio*Radio)return false;
        float d=plano.magnitude;
        var eje=d>.0001f?plano/d:Vector3.back;
        var separar=eje*(Radio-.5f*d+.00005f);
        var normal=(eje+Vector3.up*(delta.y/.023f)).normalized;
        float velocidad=Vector3.Dot(v-otra.v,normal);
        var impulso=normal*Mathf.Max(0,-.74f*velocidad);
        Desplazar(separar,impulso);
        otra.Desplazar(-separar,-impulso);
        return velocidad<-.12f;
    }
    void Desplazar(Vector3 mover,Vector3 impulso){
        if(fin){edad=0;ultimo=-1;fin=false;}
        quieta=0;
        posicion=p+=mover;
        v+=impulso;
        if(p.y<=Base+.001f && v.y<0)v.y=0;
    }
    void Anotar(int valor,Vector3 fondo){
        puntos=valor;
        destino=fondo;
        impacto=p;
        contacto=Contacto.Entrada;
    }
    void Rebotar(Vector3 normal,float restitucion,float roce,Contacto superficie){
        float vn=Vector3.Dot(v,normal);
        if(vn>=0)return;
        v=(v-normal*vn)*roce-normal*(vn*restitucion);
        if(vn>-.18f)return;
        rebotes++;
        if(superficie==Contacto.Bronce)TocoBronce=true;
        if(edad-ultimo<.048f)return;
        ultimo=edad;
        impacto=p;
        contacto=superficie;
    }
    void Bronce(float x,float y,float z,float rx,float ry,float rz){
        Vector3 centro=new Vector3(x,y,z);
        var inv=new Vector3(1/(rx+Radio),1/(ry+.014f),1/(rz+Radio));
        Vector3 q=Vector3.Scale(p-centro,inv);
        if(q.sqrMagnitude>=1)return;
        var salida=centro+(p-centro)/Mathf.Max(.001f,q.magnitude);
        if(salida.y<Base){
            // En la unión de la figura con la tabla sólo se puede salir de lado.
            q.y=0;
            q=q.normalized;
            float h=(Base-y)*inv.y;
            float r=Mathf.Sqrt(Mathf.Max(0,1-h*h))+.001f;
            salida=new Vector3(x+q.x*r/inv.x,Base,z+q.z*r/inv.z);
        }
        p=salida;
        Rebotar(Vector3.Scale(q,inv).normalized,.51f,.78f,Contacto.Bronce);
    }
    void Simular(){
        Vector3 anterior=p;
        p+=v*Paso-Vector3.up*(.5f*G*Paso*Paso);
        v.y-=G*Paso;
        if(edad>=3){fin=true;return;}
        if(p.y<.018f){
            p.y=.018f;
            contacto=Contacto.Piso;
            impacto=p;
            fin=true;
            return;
        }
        if(fuera)return;
        if(p.z<-.62f || Mathf.Abs(p.x)>.76f || p.z>.625f){
            if(p.y<Base && v.y<=0)fuera=true;
            return;
        }
        if(p.y<1.94f && p.z>.523f-Radio && v.z>0){
            p.z=.523f-Radio;
            Rebotar(Vector3.back,.54f,.84f,Contacto.Respaldo);
        }
        float lado=Mathf.Sign(p.x);
        if(p.y<1.208f && Mathf.Abs(p.x)>.6965f-Radio && lado*v.x>0){
            p.x=lado*(.6965f-Radio);
            Rebotar(Vector3.left*lado,.54f,.8f,Contacto.Baranda);
        }
        // Intersección del segmento con el plano de la boca antes de resolver
        // el metal. El óvalo útil descuenta el borde exterior de la argolla.
        if(anterior.z<Boca && p.z>=Boca){
            var paso=Vector3.Lerp(anterior,p,(Boca-anterior.z)/(p.z-anterior.z));
            var q=new Vector2(paso.x/.124f,(paso.y-Altura)/.044f);
            if(q.sqrMagnitude<=1){
                p=paso;
                Anotar(50,new Vector3(0,Altura,-.10f));
                return;
            }
        }
        if(p.z>=Boca && Mathf.Abs(p.x)<.44f){
            Bronce(0,1.298f,-.176f,.245f,.035f,.135f);
            Bronce(0,1.375f,-.065f,.291f,.154f,.198f);
            Bronce(0,1.29f,.084f,.275f,.217f,.273f);
            Bronce(lado*.165f,1.535f,-.078f,.097f,.097f,.097f);
            Bronce(lado*.212f,1.213f,.10f,.1f,.12f,.164f);
            Bronce(lado*.238f,1.175f,-.20f,.051f,.063f,.076f);
        }
        if(p.y>Base || v.y>=0)return;
        p.y=Base;
        Vector2 pos=new Vector2(p.x,p.z);
        int cercano=0;
        float d=float.MaxValue;
        for(int i=0;i<Huecos;i++){
            float distancia=(pos-Hueco(i)).sqrMagnitude;
            if(distancia<d){d=distancia;cercano=i;}
        }
        var centro=Hueco(cercano);
        const float margen=.092f-Radio;
        if(d<=margen*margen){
            Anotar(Valor(cercano),new Vector3(centro.x,1.056f,centro.y));
            return;
        }
        if(d<.145f*.145f && v.y<-.55f){
            var borde=(pos-centro).normalized*.25f;
            Rebotar(new Vector3(borde.x,1,borde.y).normalized,.36f,.66f,Contacto.Aro);
        }else if(v.y<-.19f)Rebotar(Vector3.up,.26f,.57f,Contacto.Tabla);
        else{
            // Un empujón puede hacer deslizar una ficha dormida hasta un hueco.
            v.y=0;
            v=Vector3.MoveTowards(v,Vector3.zero,5.1f*Paso);
        }
        if(v.sqrMagnitude<.0064f)fin=true;
    }
}
