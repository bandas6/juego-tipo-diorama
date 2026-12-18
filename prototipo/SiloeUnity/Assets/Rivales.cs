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
    public struct Decision {
        public Vector2 blanco;
        public Plan plan;
        public float fuerza,lateral;
    }
    static readonly float[] dispersion={.80f,1.02f,1.26f,1.05f,.86f,.88f};
    public static Decision Elegir(System.Random azar,int id,int etapa,int mascara,Tiro.Disco otro,int desventaja,int rondas){
        bool libre=!otro.dentro;
        bool mover=!otro.fuera && libre && Tiro.Extremo(otro.p)<.37f;
        bool remontar=desventaja>3*rondas && libre;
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
                case 3:plan=mover && r<.81?Plan.Choque:Plan.Mecha;break;
                case 4:plan=(otro.fuera || otro.p.magnitude>.26f) && r<.70?Plan.Mano:Plan.Centro;break;
                case 5:plan=r<.84?Plan.Mecha:Plan.Centro;break;
            }
            if(remontar)plan=desventaja>=6*rondas?Plan.Monona:Plan.Centro;
            if(elegido<0 && (plan==Plan.Mecha || plan==Plan.Monona))plan=Plan.Centro;
        }
        Vector2 punto;
        switch(plan){
            case Plan.Centro:punto=new Vector2(0,.008f);break;
            case Plan.Monona:punto=mecha.normalized*.029f+Vector2.up*.012f;break;
            case Plan.Choque:punto=otro.p*.88f+Vector2.up*.026f;break;
            case Plan.Mano:punto=new Vector2(otro.p.x>0?-.176f:.176f,-.022f);break;
            default:punto=mecha*(id==2?1.18f:1)+Vector2.up*.013f;break;
        }
        float error=Mathf.Lerp(.34f,.068f,Mathf.Clamp01(etapa/4f))*dispersion[id];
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
