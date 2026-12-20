using System;

// La rápida mantiene las semillas y el circuito de los retos existentes.
// En la tradicional los colores se reparten en sentido horario.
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
    readonly int[] fichas;
    public bool Tradicional{get;}
    public int Jugadores{get;}
    public int Piezas=>Tradicional?4:2;
    public int Circuito=>Tradicional?68:Vuelta;
    public int Llegada=>Tradicional?76:Meta;
    public int Bajas{get;private set;}
    public int ColorDe(int j)=>Jugadores==2?2*j:j;
    public Parques(int semilla,int jugadores=2,bool tradicional=false){
        if(jugadores<2 || jugadores>4 || !tradicional && jugadores!=2)throw new ArgumentOutOfRangeException();
        Jugadores=jugadores;Tradicional=tradicional;
        azar=new Random(semilla);
        fichas=new int[jugadores*Piezas];
        for(int k=0;k<fichas.Length;k++)fichas[k]=tradicional || k%2==1?-1:0;
    }
    public int Avance(int j,int i)=>fichas[Piezas*j+i];
    public int Sitio(int j,int p)=>!Tradicional?Casilla(j,p):p<0 || p>=Circuito?-1:(p+ColorDe(j)*17+1)%68;
    public bool EsSeguro(int c)=>!Tradicional?Seguro(c):c>=0 && c<68 && (c%17==1 || c%17==8 || c%17==13);
    // Una ficha en casa aún no ha recorrido ninguna casilla.
    int Recorrido(int j)=>Math.Max(0,Avance(j,0))+Math.Max(0,Avance(j,1));
    public int Ventaja=>Recorrido(0)-Recorrido(1);
    public int Dado(int d)=>dados[d];
    public int EnMeta(int j){
        int total=0;
        for(int i=0;i<Piezas;i++)if(Avance(j,i)==Llegada)total++;
        return total;
    }
    public static int Casilla(int j,int paso)=>paso<0 || paso>=Vuelta?-1:(paso+j*22+1)%Vuelta;
    public static bool Seguro(int sitio)=>sitio>=0 && sitio<Vuelta && (sitio%11==1 || sitio%11==7);
    public bool Tirar()=>Estado==Fase.Tirar && Lanzar(azar.Next(1,7),azar.Next(1,7));
    public bool Lanzar(int a,int b){
        if(Estado!=Fase.Tirar || a<1 || a>6 || b<1 || b>6)return false;
        dados[0]=a;dados[1]=b;
        Tiradas++;
        Usados=Capturas=Bajas=0;
        Salieron=Corono=false;
        bool activa=false;
        for(int i=0;i<Piezas;i++){
            if(Pares && Avance(Turno,i)<0){fichas[Turno*Piezas+i]=0;Salieron=true;}
            activa|=Avance(Turno,i)>=0 && Avance(Turno,i)<Llegada;
        }
        if(!activa){
            if(++Intentos==3)Pasar();
            return true;
        }
        Intentos=0;
        Estado=Fase.Mover;
        Revisar();
        return true;
    }
    void Pasar(){Intentos=0;Turno=(Turno+1)%Jugadores;Estado=Fase.Tirar;}
    void Revisar(){
        if(EnMeta(Turno)==Piezas){Ganador=Turno;Estado=Fase.Terminado;return;}
        if(Disponible(0) || Disponible(1))return;
        if(Pares)Estado=Fase.Tirar;else Pasar();
    }
    public bool Legal(int d,int i){
        if(Estado!=Fase.Mover || d<0 || d>1 || i<0 || i>=Piezas || (Usados&(1<<d))!=0)return false;
        int p=Avance(Turno,i);
        return p>=0 && p+dados[d]<=Llegada;
    }
    public bool Disponible(int d){
        for(int i=0;i<Piezas;i++)if(Legal(d,i))return true;
        return false;
    }
    int Caza(int destino){
        int c=Sitio(Turno,destino);
        if(c<0 || EsSeguro(c))return 0;
        int mascara=0;
        for(int j=0;j<Jugadores;j++)if(j!=Turno)for(int i=0;i<Piezas;i++)
            if(Sitio(j,Avance(j,i))==c)mascara|=1<<(Tradicional?j*Piezas+i:i);
        return mascara;
    }
    public bool CapturaPosible(int d,int i)=>Legal(d,i) && Caza(Avance(Turno,i)+dados[d])!=0;
    public bool Mover(int d,int i){
        if(!Legal(d,i))return false;
        Capturas=0;
        int destino=fichas[Turno*Piezas+i]+=dados[d];
        Usados|=1<<d;
        Corono=destino==Llegada;
        Bajas=Caza(destino);
        if(!Tradicional)Bajas<<=(1-Turno)*Piezas;
        for(int k=0;k<fichas.Length;k++)if((Bajas&(1<<k))!=0){
            fichas[k]=-1;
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
        if(Tradicional)return ElegirTradicional(out ficha,estilo,nivel);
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
    int ElegirTradicional(out int ficha,TalentoMesa.Estilo estilo,int nivel){
        int mejor=-1,maximo=int.MinValue;
        ficha=-1;
        for(int d=0;d<2;d++)for(int i=0;i<Piezas;i++){
            if(!Legal(d,i))continue;
            int p=Avance(Turno,i)+dados[d],c=Sitio(Turno,p);
            int valor=p+dados[d]+(p==Llegada?300:0);
            if(Caza(p)!=0)valor+=estilo==TalentoMesa.Estilo.Ataque?150:80;
            if(EsSeguro(c))valor+=estilo==TalentoMesa.Estilo.Calma?48:18;
            if(nivel>=1 && c>=0 && !EsSeguro(c)){
                for(int j=0;j<Jugadores;j++)if(j!=Turno)for(int k=0;k<Piezas;k++){
                    int otro=Sitio(j,Avance(j,k));
                    if(otro>=0 && (c-otro+Circuito)%Circuito<=6)valor-=16;
                }
            }
            if(nivel>=2 && Usados==0 && p+dados[1-d]<=Llegada){
                int fin=p+dados[1-d];
                if(fin==Llegada)valor+=160;
                if((Caza(fin)&~Caza(p))!=0)valor+=52;
                if(EsSeguro(Sitio(Turno,fin)))valor+=13;
            }
            if(valor>maximo){maximo=valor;mejor=d;ficha=i;}
        }
        return mejor;
    }
    public int Elegir(out int ficha){
        if(Tradicional)return ElegirTradicional(out ficha,TalentoMesa.Estilo.Carrera,1);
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
