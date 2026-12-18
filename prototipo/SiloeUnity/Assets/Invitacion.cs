using System;
using System.Globalization;

// Postal de solo lectura. El prefijo identifica la modalidad y la versión.
// El residuo detecta errores de copia. No autentica al jugador ni da premios.
public readonly struct Invitacion {
    public const int Repartos=200000;
    public readonly int semilla,marca,etapa,ambiente,nombre;
    public readonly Decoracion aspecto;
    public Invitacion(int semilla,int marca,int etapa,int ambiente,int nombre,Decoracion aspecto){
        if(semilla<0 || semilla>=Repartos || marca< -169 || marca>169 ||
            etapa<0 || etapa>2 || ambiente<0 || ambiente>2 || nombre<0 || nombre>8)
            throw new ArgumentOutOfRangeException();
        this.semilla=semilla;this.marca=marca;this.etapa=etapa;
        this.ambiente=ambiente;this.nombre=nombre;this.aspecto=aspecto;
    }
    public static int Puntuar(Domino d){
        if(d.Estado==Domino.Fin.EnJuego || d.Jugadores!=2)throw new InvalidOperationException();
        // Una salida con el doble blanco en la mano contraria vale una victoria.
        return d.Puntos(1)-d.Puntos(0)+(d.Ganador==0?1:d.Ganador==1?-1:0);
    }
    public string Codigo(){
        long n=semilla*339L+marca+169;
        n=((n*3+etapa)*3+ambiente)*9+nombre;
        n=(n*128+aspecto.Codigo(1,1,1))*9+aspecto.PosicionesGuardadas;
        n+=10000000000000L;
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
        if(codigo.Length!=16 || codigo[0]!='1')return false;
        long n=long.Parse(codigo,CultureInfo.InvariantCulture);
        if(n%100!=(n/100)%97)return false;
        n=n/100-10000000000000L;
        int Sacar(int baseN){int i=(int)(n%baseN);n/=baseN;return i;}
        int sitio=Sacar(9),decorado=Sacar(128),nombre=Sacar(9),ambiente=Sacar(3),etapa=Sacar(3),marca=Sacar(339)-169;
        if(n>=Repartos || (decorado&80)==80)return false;
        visita=new Invitacion((int)n,marca,etapa,ambiente,nombre,Decoracion.Leer(decorado,1,1,1).ConPosiciones(sitio));
        return true;
    }
}
