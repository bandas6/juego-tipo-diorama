using System;

// Parqués rápido de la casa. Dos fichas, una en salida y otra en casa.
// Cada jugador cuenta desde su salida. A partir de 44 la ruta es privada.
public sealed class Parques {
    public const int Vuelta=44,Meta=49;
    public enum Fase { Tirar, Mover, Terminado }
    public Fase Estado{get;private set;}
    public int Turno{get;private set;}
    public int Ganador{get;private set;}=-1;
    public int Intentos{get;private set;}
    public int Usados{get;private set;}
    public int Tiradas{get;private set;}
    public bool Pares=>dados[0]==dados[1];
    public bool Salieron{get;private set;}
    public int Capturas{get;private set;}
    public bool Corono{get;private set;}
    readonly Random azar;
    readonly int[] dados=new int[2];
    readonly int[] fichas={0,-1,0,-1};
    public Parques(int semilla){azar=new Random(semilla);}
    public int Avance(int j,int i)=>fichas[2*j+i];
    // Una ficha en casa aún no ha recorrido ninguna casilla.
    int Recorrido(int j)=>Math.Max(0,Avance(j,0))+Math.Max(0,Avance(j,1));
    public int Ventaja=>Recorrido(0)-Recorrido(1);
    public int Dado(int d)=>dados[d];
    public int EnMeta(int j)=>(Avance(j,0)==Meta?1:0)+(Avance(j,1)==Meta?1:0);
    public static int Casilla(int j,int paso)=>paso<0 || paso>=Vuelta?-1:(paso+j*22+1)%Vuelta;
    public static bool Seguro(int sitio)=>sitio>=0 && sitio<Vuelta && (sitio%11==1 || sitio%11==7);
    public bool Tirar()=>Estado==Fase.Tirar && Lanzar(azar.Next(1,7),azar.Next(1,7));
    public bool Lanzar(int a,int b){
        if(Estado!=Fase.Tirar || a<1 || a>6 || b<1 || b>6)return false;
        dados[0]=a;dados[1]=b;
        Tiradas++;
        Usados=Capturas=0;
        Salieron=Corono=false;
        if(Pares)for(int i=0;i<2;i++)if(Avance(Turno,i)<0){
            fichas[Turno*2+i]=0;Salieron=true;
        }
        if(Avance(Turno,0)<0 && Avance(Turno,1)<0 ||
            Avance(Turno,0)<0 && Avance(Turno,1)==Meta ||
            Avance(Turno,1)<0 && Avance(Turno,0)==Meta){
            if(++Intentos==3)Pasar();
            return true;
        }
        Intentos=0;
        Estado=Fase.Mover;
        Revisar();
        return true;
    }
    void Pasar(){Intentos=0;Turno=1-Turno;Estado=Fase.Tirar;}
    void Revisar(){
        if(EnMeta(Turno)==2){Ganador=Turno;Estado=Fase.Terminado;return;}
        if(Disponible(0) || Disponible(1))return;
        if(Pares)Estado=Fase.Tirar;else Pasar();
    }
    public bool Legal(int d,int i){
        if(Estado!=Fase.Mover || d<0 || d>1 || i<0 || i>1 || (Usados&(1<<d))!=0)return false;
        int p=Avance(Turno,i);
        return p>=0 && p+dados[d]<=Meta;
    }
    public bool Disponible(int d)=>Legal(d,0) || Legal(d,1);
    int Caza(int destino){
        int c=Casilla(Turno,destino);
        if(c<0 || Seguro(c))return 0;
        int mascara=0;
        for(int i=0;i<2;i++)if(Casilla(1-Turno,Avance(1-Turno,i))==c)mascara|=1<<i;
        return mascara;
    }
    public bool CapturaPosible(int d,int i)=>Legal(d,i) && Caza(Avance(Turno,i)+dados[d])!=0;
    public bool Mover(int d,int i){
        if(!Legal(d,i))return false;
        Capturas=0;
        int destino=fichas[Turno*2+i]+=dados[d];
        Usados|=1<<d;
        Corono=destino==Meta;
        int mascara=Caza(destino);
        for(int k=0;k<2;k++)if((mascara&(1<<k))!=0){
            fichas[(1-Turno)*2+k]=-1;
            Capturas++;
        }
        Revisar();
        return true;
    }
    // No se tiran dados durante la búsqueda. El rival experto compara también
    // el destino tras el segundo dado y descuenta a los peones ya capturados.
    int Posicion(int p,int bajas,TalentoMesa.Estilo estilo){
        if(p<0)return 0;
        if(p==Meta)return 190;
        if(p>=Vuelta)return 34;
        int c=Casilla(Turno,p);
        if(Seguro(c))return estilo==TalentoMesa.Estilo.Calma?24:9;
        int peligro=0;
        for(int k=0;k<2;k++){
            int a=Avance(1-Turno,k);
            if((bajas&(1<<k))!=0 || a<0 || a>=Vuelta)continue;
            int distancia=(c-Casilla(1-Turno,a)+Vuelta)%Vuelta;
            if(distancia>0 && distancia<=12 && a+distancia<Vuelta)
                peligro+=distancia<=6?8+p/3:3+p/6;
        }
        return estilo==TalentoMesa.Estilo.Ataque?-peligro/2:-peligro;
    }
    int Ganancia(int primero,int segundo,int bajas,TalentoMesa.Estilo estilo){
        int total=Posicion(primero,bajas,estilo)+Posicion(segundo,bajas,estilo);
        for(int k=0;k<2;k++)if((bajas&(1<<k))!=0)
            total+=42+2*Avance(1-Turno,k)+(estilo==TalentoMesa.Estilo.Ataque?70:0);
        if(estilo==TalentoMesa.Estilo.Carrera)total+=Math.Max(primero,segundo);
        return total;
    }
    public int Decidir(out int ficha,int personaje)=>Decidir(out ficha,TalentoMesa.Tipo(personaje),TalentoMesa.Nivel(personaje));
    public int Decidir(out int ficha,TalentoMesa.Estilo estilo,int nivel){
        int mejor=-1,maximo=int.MinValue;
        ficha=-1;
        for(int d=0;d<2;d++)for(int i=0;i<2;i++){
            if(!Legal(d,i))continue;
            int p=Avance(Turno,i)+dados[d],otro=Avance(Turno,1-i);
            int bajas=Caza(p);
            bool seguro=Seguro(Casilla(Turno,p));
            int v=(p==Meta?200:0)+dados[d]+(p>=Vuelta?15:0);
            if(estilo==TalentoMesa.Estilo.Calma && seguro)v+=30;
            if(estilo==TalentoMesa.Estilo.Ataque && bajas!=0)v+=120;
            if(estilo==TalentoMesa.Estilo.Carrera)v+=p;
            if(nivel==1)v+=(bajas!=0?90:0)+(seguro?22:0);
            if(nivel>=2){
                int siguiente=dados[1-d];
                bool mismo=Usados==0 && p+siguiente<=Meta;
                bool dividir=Usados==0 && Legal(1-d,1-i);
                int valor=mismo?Ganancia(p+siguiente,otro,bajas|Caza(p+siguiente),estilo):int.MinValue;
                if(dividir)valor=Math.Max(valor,Ganancia(p,otro+siguiente,bajas|Caza(otro+siguiente),estilo));
                if(!mismo && !dividir)valor=Ganancia(p,otro,bajas,estilo)-(Usados==0?siguiente*5:0);
                v=valor*10+dados[d];
            }
            if(v>maximo){maximo=v;mejor=d;ficha=i;}
        }
        return mejor;
    }
    public int Elegir(out int ficha){
        int mejor=-1,valor=int.MinValue;
        ficha=-1;
        for(int d=0;d<2;d++)for(int i=0;i<2;i++){
            if(!Legal(d,i))continue;
            int p=Avance(Turno,i)+dados[d];
            int v=(p==Meta?250:0)+(Caza(p)!=0?130:0)+(Seguro(Casilla(Turno,p))?35:0)
                +(p>=Vuelta?20:0)+dados[d]+p/4;
            // Evitar desechar el otro dado al entrar al pasillo.
            if((Usados&(1<<(1-d)))==0 && p+dados[1-d]>Meta && !Legal(1-d,1-i))v-=15;
            if(v>valor){valor=v;mejor=d;ficha=i;}
        }
        return mejor;
    }
}
