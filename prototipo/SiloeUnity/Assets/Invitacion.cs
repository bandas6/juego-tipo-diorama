using System;
using System.Globalization;

// Postal de solo lectura. El prefijo identifica la modalidad y la versión.
// El residuo detecta errores de copia. No autentica al jugador ni da premios.
public readonly struct Invitacion {
    public const int Repartos=200000;
    public readonly int semilla,marca,etapa,ambiente,nombre,juego;
    public int Barrio=>semilla%3;
    public static bool Valida(int juego,int semilla,int marca){
        if(semilla<0 || semilla>=Repartos)return false;
        if(juego==4)return marca>=-98 && marca<=98 && marca!=0;
        if(juego==3)return marca>=0 && marca<=5;
        if(juego==2)return marca>=-169 && marca<=169;
        if(juego==0)return marca>=0 && marca<=45 && marca%3==0;
        return juego==1 && marca>=0 && marca<=(semilla%3==0?300:480) && marca%10==0;
    }
    public readonly Decoracion aspecto;
    public Invitacion(int semilla,int marca,int etapa,int ambiente,int nombre,Decoracion aspecto,int juego=2){
        if(!Valida(juego,semilla,marca) ||
            etapa<0 || etapa>2 || ambiente<0 || ambiente>2 || nombre<0 || nombre>8)
            throw new ArgumentOutOfRangeException();
        this.juego=juego;this.semilla=semilla;this.marca=marca;this.etapa=etapa;
        this.ambiente=ambiente;this.nombre=nombre;this.aspecto=aspecto;
    }
    public static int Puntuar(Domino d){
        if(d.Estado==Domino.Fin.EnJuego || d.Jugadores!=2)throw new InvalidOperationException();
        // Una salida con el doble blanco en la mano contraria vale una victoria.
        return d.Puntos(1)-d.Puntos(0)+(d.Ganador==0?1:d.Ganador==1?-1:0);
    }
    public string Codigo(){
        // Se conserva el prefijo 1 y la escala anterior del dominó.
        int valor=juego==4?marca+98:juego==3?marca:juego==2?marca+169:juego==0?marca/3:marca/10;
        long n=semilla*339L+valor;
        n=((n*3+etapa)*3+ambiente)*9+nombre;
        n=(n*128+aspecto.Codigo(1,1,1))*9+aspecto.PosicionesGuardadas;
        n+=(juego>2?juego+1:juego==2?1:juego+2)*10000000000000L;
        return (100*n+n%97).ToString("D16",CultureInfo.InvariantCulture);
    }
    public static string Digitos(string texto){
        if(string.IsNullOrEmpty(texto) || texto.Length>40)return "";
        var temporal=new char[16];
        int i=0;
        foreach(char c in texto){
            if(c=='-' || c==' ' || c=='\n' || c=='\r')continue;
            if(c<'0' || c>'9' || i==16)return "";
            temporal[i++]=c;
        }
        return new string(temporal,0,i);
    }
    public static bool Leer(string texto,out Invitacion visita){
        visita=default;
        string codigo=Digitos(texto);
        if(codigo.Length!=16 || codigo[0]<'1' || codigo[0]>'5')return false;
        int prefijo=codigo[0]-'0',juego=prefijo>3?prefijo-1:prefijo==1?2:prefijo-2;
        long n=long.Parse(codigo,CultureInfo.InvariantCulture);
        if(n%100!=(n/100)%97)return false;
        n=n/100-prefijo*10000000000000L;
        int Sacar(int baseN){int i=(int)(n%baseN);n/=baseN;return i;}
        int sitio=Sacar(9),decorado=Sacar(128),nombre=Sacar(9),ambiente=Sacar(3),etapa=Sacar(3),valor=Sacar(339);
        int marca=juego==4?valor-98:juego==3?valor:juego==2?valor-169:valor*(juego==0?3:10);
        if(n>=Repartos || !Valida(juego,(int)n,marca) || (decorado&80)==80)return false;
        visita=new Invitacion((int)n,marca,etapa,ambiente,nombre,Decoracion.Leer(decorado,1,1,1).ConPosiciones(sitio),juego);
        return true;
    }
}
