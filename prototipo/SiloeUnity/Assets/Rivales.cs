using UnityEngine;

// Cada rival elige una intención y comete un error antes de soltar.
// Una vez en vuelo, el disco solo pasa por la simulación de Tiro.
public static class Rivales {
    public enum Plan { Centro, Monona, Mecha, Choque, Mano }
    public static readonly string[] Rasgo={
        "EL VETERANO","LA ARRIESGADA","EL ACELERADO","EL PICADO","EL CALCULADOR","LA FIRME","LA CHISPA","EL PATRÓN","EL DEL VAIVÉN","EL ESTRATEGA","EL REMATADOR","LA MURALISTA","EL BAILARÍN","LA FLORISTA","EL CAFETERO","LA REINA","LA ROTULISTA"
    };
    public static readonly string[] Origen={"ALAMEDA","ALAMEDA","COSTA CARIBE","BUENAVENTURA","MEDELLÍN","SAN ANTONIO","SAN ANTONIO","SAN ANTONIO","SAN ANTONIO","SAN ANTONIO","SALENTO"};
    public static string Perfil(int id)=>id<6?Rasgo[id]:Origen[id-6]+" • "+Rasgo[id];
    public static readonly string[] Pista={
        "Apunta al centro con calma","Se la juega por la moñona","Lanza fuerte a la mecha",
        "Intenta sacar tu tejo","Busca ganar por cercanía","Busca la mecha más libre",
        "Alterna entre mecha y bocín","Busca el centro si vas ganando",
        "Prefiere las mechas de arriba","Si fallas, asegura la mano","Arriesga más al cerrar el duelo",
        "Pinta las mechas de abajo","Alterna el bocín y la moñona","Busca el lado contrario a tu tejo",
        "Defiende el centro si va ganando","Ataca la moñona al cierre","Si va ganando, asegura la mano"
    };
    public static readonly string[] Intencion={"AL BOCÍN","POR LA MOÑONA","A LA MECHA","AL CHOQUE","POR LA MANO"};
    public static readonly float[] Ritmo={1.03f,.98f,.56f,.81f,.92f,.89f,.74f,1.10f,.94f,1.06f,.84f,.76f,.87f,1.12f,.96f,.81f,1.08f};
    public static readonly string[] Estilo={"PULSO DE ORO","CON TUMBAO","A TODA MECHA","CON PIQUE","AL MILÍMETRO","MANO FIRME","CON SABOR","PULSO DE PLAZA","DE LADO A LADO","AL CÁLCULO","AL REMATE","A PINCEL","EN CLAVE","CON FLORES","BIEN CARGADO","CON CORONA","A MANO ALZADA"};
    // Acentos de muñeca en el plano de la cámara. Al soltar se conserva exactamente el tiro elegido.
    public static Vector3 Muneca(int id,float t){
        if(t<=0 || t>=1)return Vector3.zero;
        float peso=Mathf.Sin(t*Mathf.PI),doble=Mathf.Sin(t*2*Mathf.PI);
        switch(id){
            case 11:return new Vector3(.12f*doble,.07f*doble,-17)*peso;
            case 12:return new Vector3(.072f*doble,.09f*Mathf.Abs(doble),35*doble)*peso;
            case 13:return new Vector3(-.05f,-.064f,18)*peso;
            case Grada.Ines:return new Vector3(.063f*doble,.053f,-19*doble)*peso;
            case 14:return new Vector3(.018f,.044f,-8*doble)*peso;
            case 15:return new Vector3(-.083f*doble,.103f,32)*peso;
            case 0:return new Vector3(0,.035f,12)*peso;
            case 1:return new Vector3(.085f*doble,.028f*Mathf.Cos(t*4*Mathf.PI),24*doble)*peso;
            case 2:return new Vector3(-.038f,.115f,-31)*peso;
            case 3:return new Vector3(.10f*doble,-.036f,37*doble)*peso;
            case 8:return new Vector3(.115f*doble,.028f,21*doble)*peso;
            case 9:return new Vector3(0,-.055f,6*doble)*peso;
            case 10:return new Vector3(-.06f,.085f,-33*doble)*peso;
            case 6:return new Vector3(-.072f*doble,.058f*doble,-26)*peso;
            case 7:return new Vector3(.023f,.076f,16*doble)*peso;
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
    static readonly float[] dispersion={1.035f,1f,.99f,.87f,1.02f,.89f,1,1,1,1,1,1,1,1,1,1,1.06f};
    static readonly float[] radioTerraza={.182f,.145f,.112f,.092f,.076f};
    static readonly float[] radioPlaza={.225f,.180f,.141f,.110f,.082f};
    public static Decision Elegir(System.Random azar,int id,int etapa,int mascara,Tiro.Disco otro,int desventaja,int rondas,bool alameda=false,bool mirador=false){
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
            if(id==8 && Tiro.Mecha(i).y>0 && distancia>.12f)valor+=1;
            if(id==11 && Tiro.Mecha(i).y<0 && distancia>.12f)valor+=1;
            if(id==13 && otro.p.x*Tiro.Mecha(i).x<0)valor+=1;
            if(valor>mejor){mejor=valor;elegido=i;}
        }
        Vector2 mecha=Tiro.Mecha(Mathf.Max(0,elegido));
        Plan plan=Plan.Mecha;
        double r=azar.NextDouble();
        if(libre){
            switch(id){
                case 11:plan=r<.75?Plan.Mecha:Plan.Centro;break;
                case 12:plan=rondas%2==1?Plan.Centro:Plan.Monona;break;
                case 13:plan=otro.fuera?Plan.Centro:Plan.Mecha;break;
                case Grada.Ines:plan=desventaja<0 && manoPosible && otro.fuera?Plan.Mano:desventaja>0?Plan.Monona:Plan.Centro;break;
                case 14:plan=desventaja<=0?Plan.Centro:Plan.Monona;break;
                case 15:plan=rondas<=2 || desventaja>0?Plan.Monona:Plan.Centro;break;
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
                case 6:plan=rondas%2==1?Plan.Mecha:Plan.Centro;break;
                case 8:plan=r<.82?Plan.Mecha:Plan.Centro;break;
                case 9:plan=manoPosible && otro.fuera && desventaja<=0?Plan.Mano:Plan.Centro;break;
                case 10:plan=rondas<=2 || r<.42?Plan.Monona:Plan.Mecha;break;
                case 7:plan=desventaja>0?Plan.Centro:r<.6?Plan.Monona:Plan.Mecha;break;
                case 5:plan=r<.84?Plan.Mecha:Plan.Centro;break;
            }
            // Con el último tiro, buscar los puntos que realmente permiten remontar.
            if(remontar)plan=desventaja>=6*rondas?Plan.Monona:Plan.Centro;
            // Disputar la mano solo daría un punto. Al Mono le conviene el papel libre.
            else if(ultima && desventaja>=1 && (plan==Plan.Mano || plan==Plan.Choque))plan=Plan.Mecha;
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
        float error=(mirador?radioTerraza:alameda?radioPlaza:radio)[Mathf.Clamp(etapa,0,4)]*dispersion[id];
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
