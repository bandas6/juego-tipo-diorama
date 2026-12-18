using System;
using UnityEngine;

// Pertenece al perfil, nunca a un personaje concreto. No afecta a las físicas ni a la IA.
[Serializable]
public sealed class Negocio {
    public int monedas,reputacion,etapa,dia,diarias,triunfos,jugados,letrero,ambiente,mesa,bebida;
    public const int Maximo=100000000;
    public static readonly string[] Nombres={"MI PATIO","LA ESQUINA","EL PARCHE","LA CANCHA","EL SOLAR","LA VERBENA","EL CHONTADURO","LA SUCURSAL","LA TERRAZA"};
    public static readonly string[] Ambientes={"DÍA","TARDE","NOCHE"};
    public static readonly string[] Locales={"PATIO DE CASA","PUESTO DE JUGOS","TARIMA DE SALSA"};
    public static readonly string[] Juegos={"TEJO","SAPO","DOMINÓ","BILLAR","PARQUÉS"};
    public static int Hoy=>DateTime.Today.Subtract(new DateTime(2020,1,1)).Days;
    public static int Precio(int nivel)=>nivel==1?75:nivel==2?220:0;
    public static int Requisito(int nivel)=>nivel==1?5:nivel==2?25:0;
    public bool Disponible(int nivel)=>nivel==etapa+1 && nivel<=2 && monedas>=Precio(nivel) && reputacion>=Requisito(nivel);
    public bool Ampliar(int nivel){
        if(!Disponible(nivel))return false;
        monedas-=Precio(nivel);
        etapa=nivel;
        return true;
    }
    public void Validar(){
        monedas=Mathf.Clamp(monedas,0,Maximo);
        reputacion=Mathf.Clamp(reputacion,0,Maximo);
        if(bebida<0 || bebida>2)bebida=0;
        if(mesa<0 || mesa>2)mesa=0;
        if(etapa<0 || etapa>2)etapa=0;
        if(letrero<0 || letrero>=Nombres.Length)letrero=0;
        if(ambiente<0 || ambiente>=Ambientes.Length)ambiente=0;
        int mascara=(1<<Juegos.Length)-1;
        diarias&=mascara;triunfos&=mascara;jugados&=mascara;
        ValidarSemana(mascara);
    }
    // El día 0 es el miércoles 1 de enero de 2020. Las semanas van de lunes a domingo.
    public int diasSemana,juegosSemana,semanasCompletas,cometa;
    public static readonly string[] Cometas={"SIN COMETA","TRICOLOR","MARIPOSA","GUACAMAYA"};
    public bool Ganada(int modelo)=>modelo>=0 && modelo<Cometas.Length && modelo<=semanasCompletas;
    public bool Equipar(int modelo){
        if(!Ganada(modelo))return false;
        cometa=modelo;
        return true;
    }
    public bool mechaDiaria;
    public int DiaSemana=>(dia+2)%7;
    public int DiasJugados{
        get{
            int cuenta=0;
            for(int i=0;i<7;i++)if((diasSemana&(1<<i))!=0)cuenta++;
            return cuenta;
        }
    }
    public bool HoyCuenta=>(diasSemana&(1<<DiaSemana))!=0;
    public bool AlcanzaSemana=>DiasJugados+6-DiaSemana+(HoyCuenta?0:1)>=3;
    public int JuegosDelDia{
        get{
            int jugadosHoy=0;
            for(int i=0;i<Juegos.Length;i++)if((diarias&(1<<i))!=0)jugadosHoy++;
            return jugadosHoy;
        }
    }
    // Solo sugiere una mesa. Se conservan las elecciones de rival y personaje.
    public int Sugerir(bool semana){
        if(semana && (VueltaLista || !AlcanzaSemana))return -1;
        int registro=semana?juegosSemana:diarias;
        for(int i=0;i<Juegos.Length;i++)if((registro&(1<<i))==0)return i;
        if(semana)return HoyCuenta?-1:0;
        if(!mechaDiaria)return 0;
        for(int i=0;i<Juegos.Length;i++)if((triunfos&(1<<i))==0)return i;
        return -1;
    }
    public string PistaSemana(bool relojAnterior){
        if(relojAnterior)return "REVISA LA FECHA DEL TELÉFONO";
        if(VueltaLista)return "YA RECIBISTE EL PREMIO DE ESTA SEMANA";
        if(!AlcanzaSemana)return "AÚN PUEDES GANAR LOS BONOS DE HOY";
        if(DiasJugados>=3)return "YA TIENES LOS DÍAS • COMPLETA LOS JUEGOS";
        if(!HoyCuenta)return "TERMINA UN DUELO PARA SUMAR HOY";
        return DiasJugados==2?"JUEGA OTRO DÍA PARA LLEGAR A TRES":"FALTAN DOS DÍAS DE JUEGO";
    }
    public bool VueltaLista=>juegosSemana==(1<<Juegos.Length)-1 && DiasJugados>=3;
    public const int BonoVuelta=40,BonoMecha=5;
    void ValidarSemana(int mascara){
        if(dia<0 || dia>36525){dia=0;diarias=0;diasSemana=juegosSemana=0;mechaDiaria=false;}
        diasSemana&=(1<<(DiaSemana+1))-1;
        juegosSemana&=mascara;
        semanasCompletas=Mathf.Clamp(semanasCompletas,0,Maximo);
        if(!Ganada(cometa))cometa=0;
        // Las versiones anteriores guardaban los juegos del día, sin historial semanal.
        if(diarias!=0){diasSemana|=1<<DiaSemana;juegosSemana|=diarias;}
        if((diarias&1)==0)mechaDiaria=false;
    }
    public void NuevoDia(int fecha){
        if(fecha<=dia || fecha>36525)return;
        if((fecha+2)/7!=(dia+2)/7){diasSemana=0;juegosSemana=0;}
        dia=fecha;diarias=0;mechaDiaria=false;
    }
    public readonly struct Pago {
        public readonly int monedas,rep,xp;
        public readonly bool primera,hoy,mecha,vuelta;
        public Pago(int monedas,int rep,int xp,bool primera,bool hoy,bool mecha,bool vuelta){
            this.monedas=monedas;this.rep=rep;this.xp=xp;this.primera=primera;this.hoy=hoy;
            this.mecha=mecha;this.vuelta=vuelta;
        }
    }
    public Pago Completar(int juego,int resultado,bool copa,int fecha,bool revento=false){
        if(juego<0 || juego>=Juegos.Length)throw new ArgumentOutOfRangeException(nameof(juego));
        NuevoDia(fecha);
        int bit=1<<juego;
        bool gana=resultado>0;
        bool primera=gana && (triunfos&bit)==0;
        bool hoy=fecha==dia && (diarias&bit)==0;
        bool mecha=fecha==dia && juego==0 && revento && !mechaDiaria;
        bool vueltaPrevia=VueltaLista;
        if(fecha==dia){
            mechaDiaria|=mecha;
            diarias|=bit;
            diasSemana|=1<<DiaSemana;
            juegosSemana|=bit;
        }
        bool vuelta=!vueltaPrevia && VueltaLista;
        if(vuelta)semanasCompletas=Math.Min(Maximo,semanasCompletas+1);
        jugados|=bit;
        if(gana)triunfos|=bit;
        int ingreso=(gana?20:resultado==0?14:10)+(hoy?10:0)+(primera?15:0)+(copa?30:0);
        ingreso+=(mecha?BonoMecha:0)+(vuelta?BonoVuelta:0);
        int fama=(gana?3:1)+(copa?5:0);
        // El torneo y los duelos de tejo ya liquidan su XP en LigaSiloe.Finalizar.
        int xp=juego==0?0:(gana?18:10)+(copa?30:0);
        monedas=Math.Min(Maximo,monedas+ingreso);
        reputacion=Math.Min(Maximo,reputacion+fama);
        return new Pago(ingreso,fama,xp,primera,hoy,mecha,vuelta);
    }
}
