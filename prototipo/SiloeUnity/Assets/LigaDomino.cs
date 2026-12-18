using System;
using UnityEngine;

[Serializable]
public sealed class LigaDomino {
    [Serializable]
    public class Ruta {
        public int victorias,nuestro,rivales,copas,salida,semilla;
        // Cada letra codifica índice de mano y extremo. El punto representa un pase.
        // En parejas hay siete fichas por puesto y no hay pozo.
        [SerializeField] string jugadas;
        public int Movimientos=>jugadas?.Length??0;
        public bool Continuar=>Movimientos>0 && semilla>0;
        public int Siguiente=>(salida+Movimientos)%4;
        public string Avance=>nuestro+" A "+rivales+" • "+(Siguiente==0?"TU TURNO":Siguiente==2?"JUEGA TU SOCIO":"TURNO RIVAL");
        public void Anotar(int indice,bool izquierda){
            if(semilla<=0 || indice< -1 || indice>=7)throw new InvalidOperationException("Movimiento sin reparto");
            jugadas+=indice<0?'.':(char)((izquierda?'A':'a')+indice);
        }
        public void Revisar(){
            if(semilla<=0){semilla=0;jugadas=null;}
            if(Movimientos>112)jugadas=null;
        }
        public Domino Reconstruir(){
            Revisar();
            var mesa=new Domino(semilla,4,salida);
            if(!Continuar)return mesa;
            foreach(char c in jugadas){
                bool izq=c>='A' && c<='G';
                bool ok=c=='.'?mesa.RobarOPasar():mesa.Poner(c-(izq?'A':'a'),izq);
                if(ok && mesa.Estado==Domino.Fin.EnJuego)continue;
                // Un guardado parcial nunca liquida una mano. Si es incompatible se respeta el reparto.
                jugadas=null;
                return new Domino(semilla,4,salida);
            }
            return mesa;
        }
        public bool Valida=>victorias>=0 && victorias<5 && nuestro>=0 && nuestro<2 && rivales>=0 && rivales<2 &&
            copas>=0 && copas<1000000 && salida>=0 && salida<4;
        public int Repartir(int nueva){
            if(semilla<=0){jugadas=null;semilla=Math.Max(1,nueva);}
            return semilla;
        }
        public enum Resultado { Sigue, Derrota, Victoria, Copa }
        public Resultado Cerrar(int ganador){
            if(ganador< -1 || ganador>1)throw new ArgumentOutOfRangeException(nameof(ganador));
            semilla=0;jugadas=null;
            salida=(salida+1)%4;
            if(ganador==0)nuestro++;
            if(ganador==1)rivales++;
            if(nuestro<2 && rivales<2)return Resultado.Sigue;
            nuestro=rivales=0;
            if(ganador==1)return Resultado.Derrota;
            if(++victorias<5)return Resultado.Victoria;
            victorias=0;copas++;
            return Resultado.Copa;
        }
    }
    public Ruta[] rutas;
    public int ultimaZona,pano;
    public Ruta Actual(int id,int zona)=>rutas[zona*LigaSiloe.Total+id];
    public int Copas(int zona){
        int cantidad=0;
        for(int i=0;i<LigaSiloe.Total;i++)cantidad+=Actual(i,zona).copas;
        return cantidad;
    }
    public bool Campeon(int zona){
        for(int i=0;i<LigaSiloe.Total;i++)if(Actual(i,zona).copas>0)return true;
        return false;
    }
    public bool Abierta(int zona)=>zona==0 || (zona>=1 && zona<=2 && Campeon(zona-1));
    public void Validar(){
        Array.Resize(ref rutas,LigaSiloe.Total*3);
        for(int i=0;i<rutas.Length;i++){
            if(rutas[i]==null || !rutas[i].Valida || !Abierta(i/LigaSiloe.Total))rutas[i]=new Ruta();
            else rutas[i].Revisar();
        }
        if(!Abierta(ultimaZona))ultimaZona=0;
        if(pano<0 || pano>3 || (pano>0 && !Campeon(pano-1)))pano=0;
    }
    // Los rivales rotan entre las cinco parejas locales. El compañero se elige
    // entre los seis fundadores y todos ocupan asientos distintos.
    public static void Sentar(int[] ids,int jugador,int rival,int zona,int paso){
        ids[0]=jugador;
        int usados=1<<jugador;
        for(int i=1;i<4;i++){
            int id;
            if(i==2){
                id=(jugador+1)%6;
                while((usados&(1<<id))!=0)id=(id+1)%6;
            }else if(zona<0){
                id=i==1?rival:(rival+1)%6;
                while((usados&(1<<id))!=0)id=(id+1)%6;
            }else{
                int k=(paso+(i==1?0:2))%5;
                int Candidato(int j)=>zona==0?(j+1)%6:LigaSiloe.Invitado((zona-1)*5+j);
                id=Candidato(k);
                while((usados&(1<<id))!=0){k=(k+1)%5;id=Candidato(k);}
            }
            ids[i]=id;usados|=1<<id;
        }
    }
}
