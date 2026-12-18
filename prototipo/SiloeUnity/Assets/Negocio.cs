using System;
using UnityEngine;

// Pertenece al perfil, nunca a un personaje concreto. No afecta a las físicas ni a la IA.
[Serializable]
public sealed class Negocio {
    public int monedas,reputacion,etapa,dia,diarias,triunfos,jugados,letrero,ambiente;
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
        if(etapa<0 || etapa>2)etapa=0;
        if(letrero<0 || letrero>=Nombres.Length)letrero=0;
        if(ambiente<0 || ambiente>=Ambientes.Length)ambiente=0;
        if(dia<0 || dia>36525){dia=0;diarias=0;}
        int mascara=(1<<Juegos.Length)-1;
        diarias&=mascara;triunfos&=mascara;jugados&=mascara;
    }
    public void NuevoDia(int fecha){
        if(fecha<=dia)return;
        dia=fecha;diarias=0;
    }
    public readonly struct Pago {
        public readonly int monedas,rep,xp;
        public readonly bool primera,hoy;
        public Pago(int monedas,int rep,int xp,bool primera,bool hoy){
            this.monedas=monedas;this.rep=rep;this.xp=xp;this.primera=primera;this.hoy=hoy;
        }
    }
    public Pago Completar(int juego,int resultado,bool copa,int fecha){
        if(juego<0 || juego>=Juegos.Length)throw new ArgumentOutOfRangeException(nameof(juego));
        NuevoDia(fecha);
        int bit=1<<juego;
        bool gana=resultado>0;
        bool primera=gana && (triunfos&bit)==0;
        bool hoy=(diarias&bit)==0;
        diarias|=bit;jugados|=bit;
        if(gana)triunfos|=bit;
        int ingreso=(gana?20:resultado==0?14:10)+(hoy?10:0)+(primera?15:0)+(copa?30:0);
        int fama=(gana?3:1)+(copa?5:0);
        // El torneo y los duelos de tejo ya liquidan su XP en LigaSiloe.Finalizar.
        int xp=juego==0?0:(gana?18:10)+(copa?30:0);
        monedas=Math.Min(Maximo,monedas+ingreso);
        reputacion=Math.Min(Maximo,reputacion+fama);
        return new Pago(ingreso,fama,xp,primera,hoy);
    }
}
