using System;
using UnityEngine;

// Pertenece al perfil, nunca a un personaje concreto. No afecta a las físicas ni a la IA.
[Serializable]
public sealed class Negocio {
    public int monedas,reputacion,etapa,dia,diarias,triunfos,jugados,letrero,ambiente,mesa,bebida;
    public const int Maximo=100000000;
    public static readonly string[] Nombres={"MI PATIO","LA ESQUINA","EL PARCHE","LA CANCHA","EL SOLAR","LA VERBENA","EL CHONTADURO","LA SUCURSAL","LA TERRAZA","EL ZAGUÁN"};
    public int visitasSalento,victoriasSalento,marcaSalento;
    public int visitasMauro,victoriasMauro,marcaMauro,visitasVera,victoriasVera,marcaVera;
    // Derivar la propiedad de las victorias incorpora también perfiles de la primera ruta.
    public int recuerdosGuardados,visitasFinca,victoriasFinca,marcaFinca;
    public bool RegistrarFinca(int puntos,int rival){
        bool nuevo=victoriasFinca==0 && puntos>rival;
        visitasFinca++;
        if(puntos>rival)victoriasFinca++;
        marcaFinca=Mathf.Max(puntos,marcaFinca);
        Validar();
        return nuevo;
    }
    public int RecuerdosNorte=>(victoriasMauro>0?1:0)|(victoriasVera>0?2:0)|(victoriasFinca>0?4:0);
    public int EnRepisa=>RecuerdosNorte & ~recuerdosGuardados;
    public bool RegistrarNorte(bool vera,int propio,int rival){
        int anteriores=RecuerdosNorte;
        if(vera){
            visitasVera++;
            if(propio>rival)victoriasVera++;
            marcaVera=Math.Max(marcaVera,propio);
        }else{
            visitasMauro++;
            if(propio>rival)victoriasMauro++;
            marcaMauro=Math.Max(marcaMauro,propio);
        }
        Validar();
        return anteriores!=RecuerdosNorte;
    }
    public int AvisosDisponibles=>victoriasSalento>0?Nombres.Length:Nombres.Length-1;
    public bool RegistrarSalento(int propio,int rival){
        visitasSalento=Math.Min(1000000,visitasSalento+1);
        marcaSalento=Math.Max(marcaSalento,propio);
        if(propio<=rival)return false;
        victoriasSalento=Math.Min(1000000,victoriasSalento+1);
        return victoriasSalento==1;
    }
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
        visitasSalento=Math.Max(0,Math.Min(1000000,visitasSalento));
        victoriasSalento=Math.Max(0,Math.Min(visitasSalento,victoriasSalento));
        marcaSalento=Math.Max(0,Math.Min(45,marcaSalento));
        visitasMauro=Mathf.Clamp(visitasMauro,0,1000000);
        victoriasMauro=Mathf.Clamp(victoriasMauro,0,visitasMauro);
        marcaMauro=Mathf.Clamp(marcaMauro,0,960);
        visitasVera=Mathf.Clamp(visitasVera,0,1000000);
        victoriasVera=Mathf.Clamp(victoriasVera,0,visitasVera);
        marcaVera=Mathf.Clamp(marcaVera,0,7);
        visitasFinca=Mathf.Clamp(visitasFinca,0,1000000);
        victoriasFinca=Mathf.Clamp(victoriasFinca,0,visitasFinca);
        marcaFinca=Mathf.Clamp(marcaFinca,0,50);
        recuerdosGuardados&=RecuerdosNorte;
        if(letrero<0 || letrero>=AvisosDisponibles)letrero=0;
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
    public const int BonoDia=10,BonoVictoria=15,BonoCopa=30;
    public static int PorJugar(int resultado)=>resultado>0?20:resultado==0?14:10;
    public readonly struct Pago {
        public readonly int monedas,rep,xp,bruto,porJugar,juego,resultado;
        public readonly bool primera,hoy,mecha,vuelta,copa;
        public Pago(int juego,int resultado,bool copa,bool primera,bool hoy,bool mecha,bool vuelta,int saldo,int fama){
            this.juego=juego;this.resultado=resultado;this.copa=copa;
            this.primera=primera;this.hoy=hoy;this.mecha=mecha;this.vuelta=vuelta;
            porJugar=PorJugar(resultado);
            bruto=porJugar+(hoy?BonoDia:0)+(primera?BonoVictoria:0)+(copa?BonoCopa:0)
                +(mecha?BonoMecha:0)+(vuelta?BonoVuelta:0);
            monedas=Math.Min(Maximo-saldo,bruto);
            rep=Math.Min(Maximo-fama,(resultado>0?3:1)+(copa?5:0));
            // LigaSiloe.Finalizar ya liquida la experiencia del tejo.
            xp=juego==0?0:(resultado>0?18:10)+(copa?30:0);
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
        var pago=new Pago(juego,resultado,copa,primera,hoy,mecha,vuelta,monedas,reputacion);
        monedas+=pago.monedas;
        reputacion+=pago.rep;
        return pago;
    }
}
