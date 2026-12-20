using UnityEngine;

// Coordenadas locales del mueble D. La fuerza elige el alcance sobre el tablero.
// Un paso fijo independiente de los FPS resuelve también los rebotes de la CPU.
public enum MesaSapo { Siloe, Doble, Alameda }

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
    public readonly struct Figura {
        public readonly float x,z,escala,elevacion;
        public readonly Vector3 boca;
        public readonly Vector2 objetivo;
        public readonly int valor;
        public Figura(float x,float z,float escala,int valor,float elevacion=0){
            this.elevacion=elevacion;
            this.x=x;this.z=z;this.escala=escala;this.valor=valor;
            boca=new Vector3(x,Tabla+elevacion+escala*(Altura-Tabla),z+Boca*escala);
            // El blanco de la mira está en el plano del paño. Calcular el
            // alcance necesario para cruzar la boca durante el descenso.
            objetivo=Objetivo(boca);
        }
    }
    static Vector2 Objetivo(Vector3 p){
        float t=(subida+Mathf.Sqrt(subida*subida-2*G*(p.y-Inicio.y)))/G;
        return new Vector2(p.x*Tiempo/t,Inicio.z+(p.z-Inicio.z)*Tiempo/t);
    }
    public const int PuntosPared=40;
    public static int NumeroFiguras(MesaSapo mesa)=>Figuras(mesa).Length;
    public static Figura FiguraEn(MesaSapo mesa,int indice)=>Figuras(mesa)[indice];
    public static Vector3 Pared(float lado)=>new Vector3(Mathf.Sign(lado)*.264f,1.325f,.515f);
    public static Vector2 BlancoPared(float lado)=>Objetivo(Pared(lado));
    public const float FuerzaPared=.94f;
    // Preservar el gesto hasta la última fila. El tramo final da alcance al espaldar.
    const float Cambio=.85f;
    static readonly float fondo=Centro+(Cambio-.65f)*2.15f;
    static readonly float tramo=(BlancoPared(1).y-fondo)/(FuerzaPared-Cambio);
    public static float Fuerza(float alcance)=>alcance<fondo?.65f+(alcance-Centro)/2.15f:Cambio+(alcance-fondo)/tramo;
    static readonly Figura[] siloe={new Figura(0,-.005f,.50f,50)};
    static readonly Figura[] alameda={new Figura(0,-.005f,.46f,50),new Figura(-.462f,-.005f,.40f,80),new Figura(.462f,-.005f,.40f,80)};
    static readonly Figura[] doble={siloe[0],new Figura(0,.49f,.40f,80,.16f)};
    static Figura[] Figuras(MesaSapo mesa)=>mesa==MesaSapo.Alameda?alameda:mesa==MesaSapo.Doble?doble:siloe;
    public static Figura BocaCercana(Vector2 meta,MesaSapo mesa){
        var figuras=Figuras(mesa);
        Figura mejor=figuras[0];
        foreach(var figura in figuras)
            if((figura.objetivo-meta).sqrMagnitude<(mejor.objetivo-meta).sqrMagnitude)mejor=figura;
        return mejor;
    }
    public static float FuerzaAlta=>Fuerza(doble[1].objetivo.y);
    public static int NumeroHuecos(MesaSapo mesa)=>mesa==MesaSapo.Alameda?11:Huecos;
    public static Vector2 Hueco(int i,MesaSapo mesa=MesaSapo.Siloe){
        if(mesa==MesaSapo.Alameda){
            if(i<5)return new Vector2((i-2)*.279f,-.49f);
            if(i>=9)return new Vector2(i==9?-.258f:.258f,.388f);
            return new Vector2((i<7?-1:1)*(i==5 || i==8?.59f:.308f),-.242f);
        }
        if(i<5)return new Vector2((i-2)*.279f,-.388f);
        int n=(i-5)%4;
        return new Vector2((n<2?-1:1)*(n==0 || n==3?.59f:.372f),i<9?-.062f:.361f);
    }
    public static int Valor(int i)=>i<5?10:i<9?20:30;
    public static Vector2 Apuntar(float lado,float fuerza,float pulso)=>
        new Vector2((lado+.63f*pulso)*.006f,fuerza>Cambio?fondo+(fuerza-Cambio)*tramo:Centro+(fuerza-.65f)*2.15f);
    public static Vector2 ApuntarJugador(float lado,float fuerza,float pulso,bool guia,MesaSapo mesa=MesaSapo.Siloe){
        // El pulso desplazado sigue siendo visible. Con guía se amortigua el
        // movimiento fino del pulgar antes de soltar, nunca durante el vuelo.
        float desvio=guia?pulso*(.35f+.45f*Mathf.InverseLerp(12,44,Mathf.Abs(pulso))):pulso;
        var meta=Apuntar(lado,fuerza,desvio);
        if(!guia)return meta;
        var boca=BocaCercana(meta,mesa).objetivo;
        var pared=BlancoPared(meta.x);
        var cercano=(pared-meta).sqrMagnitude<(boca-meta).sqrMagnitude?pared:boca;
        for(int i=0;i<NumeroHuecos(mesa);i++){
            var h=Hueco(i,mesa);
            if((h-meta).sqrMagnitude<(cercano-meta).sqrMagnitude)cercano=h;
        }
        var delta=cercano-meta;
        float ayuda=(cercano==boca?.30f:.44f)*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.055f,.116f,delta.magnitude)));
        return meta+ayuda*delta;
    }
    public static Vector2 Rival(System.Random azar,int rival,int diferencia,int ronda,MesaSapo mesa=MesaSapo.Siloe,int dificultad=-1)=>
        Rival(azar,rival,diferencia,ronda,mesa,dificultad,out _);
    public enum Plan { Centro, Alta, Lateral, Pared, Hueco }
    // Mauro abre por parejas de huecos. Si va perdiendo al cierre arriesga las bocas laterales.
    public static Vector2 TiroMauro(System.Random azar,int ventaja,int tiro,int ronda,int dificultad,out Plan plan){
        bool remontar=ventaja>0 && ronda==2 && tiro>=3;
        if(!remontar && tiro>=2)
            return Rival(azar,Grada.Mauro,ventaja,ronda,MesaSapo.Alameda,dificultad,out plan);
        int lado=(tiro+ronda)%2;
        plan=remontar?Plan.Lateral:Plan.Hueco;
        var blanco=remontar?alameda[1+lado].objetivo:Hueco(9+lado,MesaSapo.Alameda);
        float Error()=>(float)(azar.NextDouble()+azar.NextDouble()-1);
        float dispersion=LigaSapo.Dispersion(dificultad)*(remontar?.72f:.86f);
        return blanco+dispersion*new Vector2(Error()*(remontar?.20f:.086f),Error()*(remontar?.154f:.088f));
    }
    public static Vector2 Rival(System.Random azar,int rival,int diferencia,int ronda,MesaSapo mesa,int dificultad,out Plan plan){
        // El rival que necesita remontar arriesga más tiros a la boca.
        bool boca=azar.Next(100)<(diferencia>=30 && ronda>=4?73:21+5*(rival%4));
        var figuras=Figuras(mesa);
        int figura=figuras.Length>1 && boca && azar.Next(100)<(diferencia>=60?75:48)?azar.Next(1,figuras.Length):0;
        bool pared=!boca && azar.Next(100)<17;
        plan=boca?(figura==0?Plan.Centro:mesa==MesaSapo.Doble?Plan.Alta:Plan.Lateral):pared?Plan.Pared:Plan.Hueco;
        Vector2 meta=boca?figuras[figura].objetivo:pared?BlancoPared(azar.Next(2)*2-1):Hueco(azar.Next(rival%3==1?5:0,NumeroHuecos(mesa)),mesa);
        float Error()=>(float)(azar.NextDouble()+azar.NextDouble()-1);
        // En las variantes hay bocas de cobre más pequeñas.
        float dispersion=mesa!=MesaSapo.Siloe?(boca?.72f:.86f):1;
        if(dificultad>=0){
            // 15 duelos, del principiante al especialista. El error se fija antes de soltar.
            dispersion=LigaSapo.Dispersion(dificultad);
        }
        return meta+dispersion*new Vector2(Error()*(boca?.20f:.086f),Error()*(boca?.154f:.088f));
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
    const float RadioHueco=.092f;
    // Distancia entre centros que deja media corona (radio interior .54 R) sin apoyo.
    const float MediaCorona=.08329f;
    Vector3 ejeCaida;
    public Quaternion Inclinacion=>ejeCaida==Vector3.zero?Quaternion.identity:
        Quaternion.AngleAxis(72f*Mathf.SmoothStep(0,1,entrada/.81f),ejeCaida);
    public static bool Vuelca(Vector2 desdeCentro,Vector2 velocidad){
        float d2=desdeCentro.sqrMagnitude;
        if(d2>MediaCorona*MediaCorona || velocidad.sqrMagnitude>.36f*.36f)return false;
        // El centro de masa queda fuera del arco de apoyo cuando la cuerda
        // de intersección pasa detrás del centro de la argolla.
        float radial=Vector2.Dot(desdeCentro,velocidad);
        if(d2+Radio*Radio<RadioHueco*RadioHueco)return radial<=.08f*Mathf.Sqrt(d2);
        return radial<-.025f*Mathf.Sqrt(d2);
    }
    public bool EnMesa=>!fuera && puntos==0 && p.y>=Tabla;
    public bool TocoBronce {get;private set;}
    bool fuera;
    readonly MesaSapo mesa;
    public Argolla(Vector2 meta,MesaSapo mesa=MesaSapo.Siloe){
        this.mesa=mesa;
        v=Velocidad(meta);
    }
    internal void IniciarCuadro(){contacto=Contacto.Ninguno;}
    internal void Integrar(){
        if(fin)return;
        edad+=Paso;
        if(puntos>0){
            entrada=Mathf.Min(1,entrada+Paso/.18f);
            posicion=Vector3.Lerp(p,destino,ejeCaida==Vector3.zero?entrada:entrada*entrada);
            fin=entrada>=1;
            return;
        }
        Simular();
        posicion=p;
        quieta=rebotes>0 && v.sqrMagnitude<.025f?quieta+Paso:0;
        if(quieta>.08f && puntos==0)fin=true;
        if(!fin)return;
        v=Vector3.zero;
        // El rozamiento puede agotar el impulso de salida en este mismo paso.
        if(EnMesa && p.y<=Base+.001f && edad<3){
            var pos=new Vector2(p.x,p.z);
            for(int i=0;i<NumeroHuecos(mesa);i++){
                var centro=Hueco(i,mesa);
                if(!Vuelca(pos-centro,Vector2.zero))continue;
                fin=false;
                Volcar(centro,i);
                break;
            }
        }
    }
    void Volcar(Vector2 centro,int cercano){
        var dentro=new Vector3(centro.x-p.x,0,centro.y-p.z).normalized;
        ejeCaida=Vector3.Cross(dentro,Vector3.down);
        Anotar(Valor(cercano),p+dentro*.038f+Vector3.down*.10f);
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
    bool GolpearFigura(Figura f,Vector3 anterior){
        float s=f.escala;
        if(p.z<f.boca.z || Mathf.Abs(p.x-f.x)>.39f*s+Radio)return false;
        // Comprobar cada abertura antes del metal, a la altura real de su labio.
        if(anterior.z<f.boca.z){
            var paso=Vector3.Lerp(anterior,p,(f.boca.z-anterior.z)/(p.z-anterior.z));
            // El diámetro de la pieza no cambia al reducir el modelo.
            float margenX=.227f*s-Radio;
            float margenY=.09f*s-.014f;
            var q=new Vector2((paso.x-f.x)/margenX,(paso.y-f.boca.y)/margenY);
            if(q.sqrMagnitude<=1){
                p=paso;
                Anotar(f.valor,f.boca+Vector3.forward*(.2f*s));
                return true;
            }
        }
        float lado=Mathf.Sign(p.x-f.x);
        void Metal(float x,float y,float z,float rx,float ry,float rz){
            Bronce(f.x+s*x,Tabla+f.elevacion+(y-Tabla)*s,f.z+s*z,rx*s,ry*s,rz*s);
        }
        Metal(0,1.298f,-.176f,.245f,.035f,.135f);
        Metal(0,1.375f,-.065f,.291f,.154f,.198f);
        Metal(lado*.165f,1.535f,-.078f,.097f,.097f,.097f);
        if(f.elevacion>0)return false;
        Metal(0,1.29f,.084f,.275f,.217f,.273f);
        Metal(lado*.212f,1.213f,.10f,.1f,.12f,.164f);
        Metal(lado*.238f,1.175f,-.20f,.051f,.063f,.076f);
        return false;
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
            // Al tocar el canto delantero, comprobar por dónde pasaría el centro
            // de la argolla. Un fallo conserva el rebote contra la madera.
            var aro=Pared(p.x);
            float dt=(aro.z-p.z)/v.z;
            if(dt>=0 && dt<.06f){
                var paso=p+v*dt-Vector3.up*(.5f*G*dt*dt);
                var q=new Vector2((paso.x-aro.x)/(.092f-Radio),(paso.y-aro.y)/.048f);
                if(q.sqrMagnitude<=1){
                    Anotar(PuntosPared,aro+Vector3.forward*.09f);
                    return;
                }
            }
            p.z=.523f-Radio;
            Rebotar(Vector3.back,.54f,.84f,Contacto.Respaldo);
        }
        float lado=Mathf.Sign(p.x);
        if(p.y<1.208f && Mathf.Abs(p.x)>.6965f-Radio && lado*v.x>0){
            p.x=lado*(.6965f-Radio);
            Rebotar(Vector3.left*lado,.54f,.8f,Contacto.Baranda);
        }
        foreach(var figura in Figuras(mesa))
            if(GolpearFigura(figura,anterior))return;
        if(p.y>Base || v.y>=0)return;
        p.y=Base;
        Vector2 pos=new Vector2(p.x,p.z);
        int cercano=0;
        float d=float.MaxValue;
        for(int i=0;i<NumeroHuecos(mesa);i++){
            float distancia=(pos-Hueco(i,mesa)).sqrMagnitude;
            if(distancia<d){d=distancia;cercano=i;}
        }
        var centro=Hueco(cercano,mesa);
        const float margen=RadioHueco-Radio;
        if(d<=margen*margen){
            Anotar(Valor(cercano),new Vector3(centro.x,1.056f,centro.y));
            return;
        }
        if(v.y>=-.19f && Vuelca(pos-centro,new Vector2(v.x,v.z))){
            Volcar(centro,cercano);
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
