using UnityEngine;

// Cada rival elige una intención y comete un error antes de soltar.
// Una vez en vuelo, el disco solo pasa por la simulación de Tiro.
public static class Rivales {
    public enum Plan { Centro, Monona, Mecha, Choque, Mano }
    public static readonly string[] Rasgo={
        "EL VETERANO","LA ARRIESGADA","EL ACELERADO","EL PICADO","EL CALCULADOR","LA FIRME"
    };
    public static readonly string[] Pista={
        "Apunta al centro con calma","Se la juega por la moñona","Lanza fuerte a la mecha",
        "Intenta sacar tu tejo","Busca ganar por cercanía","Busca la mecha más libre"
    };
    public static readonly string[] Intencion={"AL BOCÍN","POR LA MOÑONA","A LA MECHA","AL CHOQUE","POR LA MANO"};
    public static readonly float[] Ritmo={1.03f,.98f,.56f,.81f,.92f,.89f};
    public static readonly string[] Estilo={"PULSO DE ORO","CON TUMBAO","A TODA MECHA","CON PIQUE","AL MILÍMETRO","MANO FIRME"};
    // Acentos de muñeca en el plano de la cámara. Al soltar se conserva exactamente el tiro elegido.
    public static Vector3 Muneca(int id,float t){
        if(t<=0 || t>=1)return Vector3.zero;
        float peso=Mathf.Sin(t*Mathf.PI),doble=Mathf.Sin(t*2*Mathf.PI);
        switch(id){
            case 0:return new Vector3(0,.035f,12)*peso;
            case 1:return new Vector3(.085f*doble,.028f*Mathf.Cos(t*4*Mathf.PI),24*doble)*peso;
            case 2:return new Vector3(-.038f,.115f,-31)*peso;
            case 3:return new Vector3(.10f*doble,-.036f,37*doble)*peso;
            case 4:return new Vector3(.036f*Mathf.Sin(4*Mathf.PI*t),0,4*doble)*peso;
            default:return new Vector3(.034f,-.067f*Mathf.Abs(doble),-14)*peso;
        }
    }
    public struct Decision {
        public Vector2 blanco;
        public Plan plan;
        public float fuerza,lateral;
    }
    // Radio máximo de error en metros. El segundo y tercer rival pueden variar con el personaje elegido.
    static readonly float[] radio={.338f,.267f,.212f,.151f,.098f};
    static readonly float[] dispersion={1.035f,1f,.99f,.87f,1.02f,.89f};
    public static Decision Elegir(System.Random azar,int id,int etapa,int mascara,Tiro.Disco otro,int desventaja,int rondas){
        bool libre=!otro.dentro;
        bool mover=!otro.fuera && libre && Tiro.Extremo(otro.p)<.37f;
        bool remontar=desventaja>=3*rondas && libre;
        bool ultima=rondas==1;
        bool manoPosible=mascara==15 && libre;
        int elegido=-1;
        float mejor=-1;
        // Descartar el papel consumido y preferir los que deja libres el primer tejo.
        for(int i=0;i<4;i++){
            if((mascara&(1<<i))==0)continue;
            float distancia=otro.fuera?1:Vector2.Distance(Tiro.Mecha(i),otro.p);
            float valor=distancia+(float)azar.NextDouble()*(id==5?.015f:.18f);
            if(valor>mejor){mejor=valor;elegido=i;}
        }
        Vector2 mecha=Tiro.Mecha(Mathf.Max(0,elegido));
        Plan plan=Plan.Mecha;
        double r=azar.NextDouble();
        if(libre){
            switch(id){
                case 0:plan=r<.79?Plan.Centro:Plan.Mecha;break;
                case 1:plan=r<.87?Plan.Monona:Plan.Mecha;break;
                case 2:plan=r<.80?Plan.Mecha:Plan.Monona;break;
                case 3:
                    // El Mono disputa la mano con un choque. Con una mecha en contra necesita anotar.
                    plan=mover && manoPosible && r<.73?Plan.Choque:Plan.Mecha;
                    break;
                case 4:
                    plan=manoPosible && (otro.fuera || otro.p.magnitude>.26f) && (desventaja<=0 || r<.44)?Plan.Mano:Plan.Centro;
                    break;
                case 5:plan=r<.84?Plan.Mecha:Plan.Centro;break;
            }
            // Con el último tiro, buscar los puntos que realmente permiten remontar.
            if(remontar)plan=desventaja>=6*rondas?Plan.Monona:Plan.Centro;
            else if(ultima && desventaja>=1 && plan==Plan.Mano)plan=Plan.Mecha;
            else if(ultima && desventaja==0 && manoPosible && otro.fuera && (id==4 || id==0))plan=Plan.Mano;
            if(elegido<0 && (plan==Plan.Mecha || plan==Plan.Monona))plan=Plan.Centro;
        }
        Vector2 punto;
        switch(plan){
            case Plan.Centro:punto=new Vector2(0,.008f);break;
            case Plan.Monona:punto=mecha.normalized*.029f+Vector2.up*.012f;break;
            case Plan.Choque:punto=otro.p-otro.p.normalized*.062f+Vector2.up*.026f;break;
            case Plan.Mano:punto=new Vector2(otro.p.x>0?-.176f:.176f,-.022f);break;
            default:punto=mecha*(id==2?1.18f:1)+Vector2.up*.013f;break;
        }
        float error=radio[Mathf.Clamp(etapa,0,4)]*dispersion[id];
        float angulo=(float)azar.NextDouble()*Mathf.PI*2;
        punto+=new Vector2(Mathf.Cos(angulo),Mathf.Sin(angulo))*Mathf.Sqrt((float)azar.NextDouble())*error;
        // Invertir la curva de arrastre del jugador, incluidos sus límites de potencia.
        float lo=.12f,hi=1;
        for(int i=0;i<13;i++){
            float f=(lo+hi)*.5f;
            if(Tiro.Apuntar(0,f).y<punto.y)lo=f;else hi=f;
        }
        float x=(Mathf.Sqrt(.09f+.32f*Mathf.Abs(punto.x))-.30f)/.16f;
        float lateral=Mathf.Sign(punto.x)*Mathf.Min(238,2+150*x);
        return new Decision{plan=plan,blanco=Tiro.Apuntar(lateral,hi),fuerza=hi,lateral=lateral};
    }
}
