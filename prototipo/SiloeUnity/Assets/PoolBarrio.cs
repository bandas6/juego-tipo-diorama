using UnityEngine;
using static TresBandas;

// Una mesa, una partida. Las reglas de casa se resuelven después del reposo.
public sealed class PoolBarrio {
    public readonly Vector2[] p=new Vector2[16],v=new Vector2[16];
    public readonly bool[] fuera=new bool[16];
    public readonly CaidaTronera[] caidas=new CaidaTronera[16];
    public float SonidoTronera{get;private set;}
    GiroBillar giro;
    public readonly bool nueve;
    public readonly int total;
    public int Ganador{get;private set;}=-1;
    public int GrupoUno{get;private set;} // 0 abierta, 1 lisas, 2 rayadas
    public int Primera{get;private set;}
    public int Metidas{get;private set;}
    public int Tiros{get;private set;}
    public bool Falta{get;private set;}
    public bool Repite{get;private set;}
    public bool Rodando{get;private set;}
    public bool Choque{get;private set;}
    public float Impulso{get;private set;}
    public string Motivo{get;private set;}
    public int Grupo(int j)=>GrupoUno==0?0:j==0?GrupoUno:3-GrupoUno;
    static int Tipo(int i)=>i==8?0:i<8?1:2;
    int turno,inicial,banda,primeraDentro,objetivo;
    bool tocoBanda;
    public PoolBarrio(bool bola9){
        nueve=bola9;
        total=nueve?9:15;
        int[] bolas=nueve?new[]{1,3,6,2,9,7,5,4,8}:new[]{1,11,6,3,8,14,12,7,10,4,5,13,2,15,9};
        p[0]=new Vector2(0,-.79f);
        int indice=0;
        for(int fila=0;fila<5;fila++){
            int cantidad=nueve?3-Mathf.Abs(2-fila):fila+1;
            for(int j=0;j<cantidad;j++)
                p[bolas[indice++]]=new Vector2((2*j-cantidad+1)*(Radio+.0001f),.71f+(fila-(nueve?2:0))*.05345f);
        }
    }
    public int Menor{
        get{for(int i=1;i<=total;i++)if(!fuera[i])return i;return 0;}
    }
    public int Restan(int j){
        int cuenta=0;
        for(int i=1;i<=total;i++)if(!fuera[i] && Tipo(i)==Grupo(j))cuenta++;
        return cuenta;
    }
    public bool Legal(int j,int i){
        if(i<1 || i>total || fuera[i])return false;
        if(nueve)return i==Menor;
        if(GrupoUno==0)return i!=8;
        return Restan(j)==0?i==8:Tipo(i)==Grupo(j);
    }
    public bool Tirar(int j,Vector2 dir,float fuerza,Vector2 toque=default){
        if(Rodando || !GiroBillar.Valido(toque) || Ganador>=0 || fuera[0] || !(fuerza>=.08f && fuerza<=1) || !(dir.sqrMagnitude>.0001f))return false;
        turno=j;
        objetivo=nueve?Menor:GrupoUno==0?0:Restan(j)==0?8:-Grupo(j);
        Primera=Metidas=banda=primeraDentro=0;
        inicial=0;
        for(int i=1;i<=total;i++)if(fuera[i])inicial|=1<<i;
        Falta=Repite=tocoBanda=false;
        v[0]=dir.normalized*giro.Iniciar(fuerza,toque);
        Tiros++;
        Rodando=true;
        return true;
    }
    public static Vector2 Boca(int k)=>new Vector2(k%2==0?-.71f:.71f,(k/2-1)*1.42f);
    public static float Apertura(int k)=>k==2 || k==3?.09f:.098f;
    void Impacto(float f,bool bola){
        if(f<=Impulso)return;
        Impulso=f;Choque=bola;
    }
    void Rebotar(int i,Vector2 normal,float profundidad){
        p[i]+=normal*profundidad;
        float velocidad=-Vector2.Dot(v[i],normal);
        if(velocidad<=0)return;
        v[i]+=normal*(1.865f*velocidad);
        if(i==0)giro.Banda(ref v[i],normal,velocidad);
        if(Primera!=0){tocoBanda=true;if(i!=0)banda|=1<<i;}
        Impacto(velocidad,false);
    }
    void Borde(int i){
        var q=p[i];
        float x=Mathf.Abs(q.x),y=Mathf.Abs(q.y);
        if(x<X-.055f && y<Y-.055f)return;
        float sx=Mathf.Sign(q.x),sy=Mathf.Sign(q.y);
        bool lateral=y<.71f;
        var boca=new Vector2(.71f*sx,lateral?0:1.42f*sy);
        float r=Apertura(lateral?2:0);
        if((q-boca).sqrMagnitude<(r-.024f)*(r-.024f) || x>.71f || y>1.42f){
            fuera[i]=true;
            caidas[i].Entrar(q,v[i],boca);
            v[i]=Vector2.zero;
            if(i!=0){Metidas++;if(primeraDentro==0)primeraDentro=i;}
            return;
        }
        // Extremos redondeados. Un roce con el labio puede devolver la bola.
        if(x>X){
            var extremo=new Vector2(sx*.71f,sy*Mathf.Clamp(y,.09f,1.42f-.098f));
            var n=q-extremo;
            if(n.sqrMagnitude<Radio*Radio)Rebotar(i,n.normalized,Radio-n.magnitude);
        }
        if(y>Y){
            var extremo=new Vector2(Mathf.Clamp(q.x,-.612f,.612f),sy*1.42f);
            var n=p[i]-extremo;
            if(n.sqrMagnitude<Radio*Radio)Rebotar(i,n.normalized,Radio-n.magnitude);
        }
    }
    public void Actualizar(){
        Impulso=SonidoTronera=0;
        if(!Rodando)return;
        for(int i=0;i<=total;i++){
            if(fuera[i]){
                if(caidas[i].Activa && caidas[i].Avanzar())SonidoTronera=caidas[i].Posicion.x;
                continue;
            }
            if(i==0)giro.Avanzar(ref v[0]);
            float rapidez=v[i].magnitude;
            if(rapidez>0){
                v[i]*=Mathf.Max(0,1-.455f*Paso/rapidez);
                p[i]+=v[i]*Paso;
            }
            Borde(i);
        }
        for(int a=0;a<total;a++){
            if(fuera[a])continue;
            for(int b=a+1;b<=total;b++){
                if(fuera[b] || Mathf.Abs(p[a].x-p[b].x)>=2*Radio)continue;
                var antes=v[0];
                float f=Chocar(p,v,a,b,out _);
                if(f<=0)continue;
                if(a==0){
                    giro.Bola(antes,v[0]);
                    if(Primera==0)Primera=b;
                }
                Impacto(f,true);
            }
        }
        Rodando=false;
        for(int i=0;i<=total;i++){
            if(caidas[i].Activa || i==0 && !fuera[0] && giro.Deslizando || v[i].sqrMagnitude>.000025f)
                Rodando=true;
            else v[i]=Vector2.zero;
        }
        if(!Rodando)Resolver();
    }
    bool Entro(int i)=>fuera[i] && (inicial&(1<<i))==0;
    void Resolver(){
        int bandas=0;
        for(int m=banda;m!=0;m&=m-1)bandas++;
        bool saque=Tiros==1;
        bool incorrecta=objetivo==0?Primera==8:objetivo>0?Primera!=objetivo:Tipo(Primera)!=-objetivo;
        Motivo=fuera[0]?"CAYÓ LA BLANCA":Primera==0?"SIN CONTACTO":incorrecta?"PRIMERA BOLA INCORRECTA":
            Metidas==0 && saque && bandas<4?"SAQUE CORTO":Metidas==0 && !tocoBanda?"FALTÓ BANDA":null;
        Falta=Motivo!=null;
        if(nueve && Entro(9)){
            if(Falta)Reponer(9);
            else{Ganador=turno;Motivo="¡ENTRÓ LA 9!";}
        }
        if(!nueve && Entro(8)){
            if(saque){Reponer(8);Repite=!Falta;}
            else{
                bool victoria=objetivo==8 && !Falta;
                Ganador=victoria?turno:1-turno;
                Motivo=victoria?"¡ENTRÓ LA 8!":objetivo!=8?"8 ANTES DE TIEMPO":"FALTA CON LA 8";
            }
        }
        if(Ganador>=0)return;
        if(Falta){Reponer(0);return;}
        if(!nueve && !saque && GrupoUno==0 && primeraDentro>0)
            GrupoUno=turno==0?Tipo(primeraDentro):3-Tipo(primeraDentro);
        for(int i=1;i<=total;i++)
            if(Entro(i) && (nueve || saque || Tipo(i)==Grupo(turno)))Repite=true;
        Motivo=Repite?"¡SIGUES EN LA MESA!":"CAMBIO DE TURNO";
    }
    bool Ubicar(int bola,Vector2 q){
        if(Mathf.Abs(q.x)>X || Mathf.Abs(q.y)>Y)return false;
        for(int i=0;i<6;i++)if((q-Boca(i)).sqrMagnitude<.011f)return false;
        for(int i=0;i<=total;i++)if(i!=bola && !fuera[i] && (q-p[i]).sqrMagnitude<.004f)return false;
        p[bola]=q;fuera[bola]=false;return true;
    }
    public bool ColocarBlanca(Vector2 q)=>Falta && !Rodando && Ubicar(0,q);
    public void UbicarCPU(int j){
        // Buscar una línea de tiro despejada tras la falta con las mismas
        // restricciones de colocación que tiene el jugador.
        if(!Falta || Rodando)return;
        for(int i=1;i<=total;i++){
            if(!Legal(j,i))continue;
            for(int k=0;k<6;k++){
                var boca=Boca(k);
                var dir=(p[i]-boca).normalized;
                if(!Despejado(p[i],boca,i))continue;
                var q=p[i]+dir*.26f;
                if(Despejado(p[i],q,i) && ColocarBlanca(q))return;
            }
        }
    }
    void Reponer(int bola){
        for(int i=0;i<41;i++){
            float y=bola==0?-.71f:.71f;
            if(Ubicar(bola,new Vector2(0,y+(i%2==0?1:-1)*((i+1)/2)*.067f)))return;
        }
        for(int i=-4;i<=4;i++)
            for(int j=-8;j<=8;j++)if(Ubicar(bola,new Vector2(i*.15f,j*.15f)))return;
    }
    // Primer contacto geométrico. La guía termina en la banda o en la boca.
    public int Guia(Vector2 dir,out Vector2 fin){
        var q=p[0];
        float limite=Mathf.Min(Mathf.Abs(dir.x)<1e-6f?10:(Mathf.Sign(dir.x)*X-q.x)/dir.x,
            Mathf.Abs(dir.y)<1e-6f?10:(Mathf.Sign(dir.y)*Y-q.y)/dir.y);
        int bola=0;
        for(int i=1;i<=total;i++){
            if(fuera[i])continue;
            var d=p[i]-q;
            float a=Vector2.Dot(d,dir);
            float h=4*Radio*Radio-d.sqrMagnitude+a*a;
            if(a<=0 || h<0)continue;
            float t=a-Mathf.Sqrt(h);
            if(t<limite){bola=i;limite=t;}
        }
        fin=q+dir*Mathf.Max(0,limite);
        return bola;
    }
    bool Despejado(Vector2 a,Vector2 b,int objetivo){
        Vector2 d=b-a;
        for(int i=1;i<=total;i++){
            if(fuera[i] || i==objetivo)continue;
            var q=p[i]-a;
            if((q-d*Mathf.Clamp01(Vector2.Dot(q,d)/Mathf.Max(.00001f,d.sqrMagnitude))).sqrMagnitude<4*Radio*Radio)return false;
        }
        return true;
    }
    public Vector2 Apuntar(int j,bool cpu,out float fuerza){
        fuerza=.94f;
        if(Tiros==0)return Vector2.up;
        float mejor=float.NegativeInfinity;
        Vector2 dir=Vector2.up;
        for(int i=1;i<=total;i++){
            if(!Legal(j,i))continue;
            var d=p[i]-p[0];
            float valor=(Despejado(p[0],p[i],i)?0:-5)-d.magnitude;
            if(valor>mejor){mejor=valor;dir=d.normalized;fuerza=.58f;}
            if(!cpu)continue;
            for(int k=0;k<6;k++){
                var b=Boca(k);
                var camino=b-p[i];
                var golpe=p[i]-camino.normalized*(2*Radio);
                var entrada=golpe-p[0];
                float cos=Vector2.Dot(entrada.normalized,camino.normalized);
                if(cos<.38f || Mathf.Abs(golpe.x)>X || Mathf.Abs(golpe.y)>Y ||
                    !Despejado(p[0],golpe,i) || !Despejado(p[i],b,i))continue;
                float merito=6+cos*2-entrada.magnitude-camino.magnitude;
                if(merito<=mejor)continue;
                mejor=merito;dir=entrada.normalized;
                fuerza=Mathf.Clamp(.16f+Mathf.Sqrt(entrada.magnitude+camino.magnitude/(cos*cos))*.20f,.34f,.88f);
            }
        }
        return dir;
    }
}
