using UnityEngine;
using System;

[Serializable]
public sealed class LigaSiloe {
    public const int Duelos=5,Iniciales=6,Total=Iniciales+2*Duelos;
    const int Mascara=(1<<Total)-1;
    const string Clave="siloe.liga.v1";
    static readonly int[] orden={2,3,4,5,1,0};
    public int experiencia,copas,campeones,acabado;
    public int fichasParques,fichasVistas;
    public bool segundoDuo;
    public Negocio negocio;
    public Pasaporte pasaporte,pasaporteTejo,pasaporteDomino;
    public LigaDomino dominos;
    public Ruta[] rutas=new Ruta[Total];
    public Ruta[] plaza,terraza;
    public int copasTerraza,campeonesTerraza,ultimaZona;
    public int copasPlaza,campeonesPlaza;
    // Por pareja y barrio, con la perspectiva del usuario. No inferir duelos de copas antiguas.
    [Serializable]
    public struct Cruce {
        public int jugador,rival,ganados,perdidos,empates,racha;
        public bool alameda,mirador;
        public int Zona=>mirador?2:alameda?1:0;
        public bool Jugado=>ganados+perdidos+empates>0;
        public string Desafio=>racha<=-2?"ROMPE LA RACHA":racha<0?"TU REVANCHA":
            racha>=2?"DEFIENDE TU RACHA":racha>0?"QUIERE REVANCHA":"DESEMPATE";
        public string Cuenta=>"TÚ "+ganados+"   •   "+perdidos+" RIVAL"+(empates>0?"   •   "+empates+" EMP.":"");
    }
    public Cruce[] cruces=Array.Empty<Cruce>();
    int Buscar(int j,int r,int zona){
        for(int i=0;i<cruces.Length;i++){
            var c=cruces[i];
            if(c.jugador==j && c.rival==r && c.Zona==zona)return i;
        }
        return -1;
    }
    public Cruce Historial(int j,int r,bool plaza)=>Historial(j,r,plaza?1:0);
    public Cruce Historial(int j,int r,int zona){
        int i=Buscar(j,r,zona);
        return i<0?default:cruces[i];
    }
    void Registrar(int j,int rival,int zona,int resultado){
        int i=Buscar(j,rival,zona);
        if(i<0){
            i=cruces.Length;
            Array.Resize(ref cruces,i+1);
            cruces[i]=new Cruce{jugador=j,rival=rival,alameda=zona==1,mirador=zona==2};
        }
        ref var c=ref cruces[i];
        if(resultado>0)c.ganados++;
        else if(resultado<0)c.perdidos++;
        else c.empates++;
        c.racha=resultado==0?0:c.racha*resultado>0?c.racha+resultado:resultado;
    }
    public bool AlamedaAbierta=>copas>0;
    public bool Abierta(int z)=>z==0 || (AlamedaAbierta && (z==1 || (z==2 && copasPlaza>0)));
    public Ruta Actual(int jugador,int z)=>(z==2?terraza:z==1?plaza:rutas)[jugador];
    public int Copas(int z)=>z==2?copasTerraza:z==1?copasPlaza:copas;
    public bool Campeon(int id,int z)=>z==2?(campeonesTerraza&(1<<id))!=0:Campeon(id,z==1);
    public int Nivel=>1+experiencia/100;
    public bool Campeon(int id,bool alameda=false)=>((alameda?campeonesPlaza:campeones)&(1<<id))!=0;
    public int Acabados=>copas>0?4:experiencia>=200?3:experiencia>=100?2:1;
    public static readonly string[] Esmaltes={"CLÁSICO","PACÍFICO","GUAYABA","ORO"};
    public static Color Tinte(int id){
        switch(id){
            case 1:return new Color(.42f,.91f,1);
            case 2:return new Color(1,.55f,.76f);
            case 3:return new Color(1,.84f,.33f);
            default:return Color.white;
        }
    }
    [Serializable]
    public sealed class Ruta {
        public int victorias,rondas,propio,contrario;
        // Tres bits por lanzamiento para reconstruir el resumen al reanudar.
        public int historial;
        // Guardar el vuelo del primer tejo y la semilla de la respuesta.
        // Una ronda cerrada ya tiene su resultado en el historial.
        [SerializeField] int[] salida;
        public bool FaltaRival=>salida!=null && salida.Length==9;
        public int Parcial=>propio+(FaltaRival?salida[6]:0);
        public string Avance=>"R"+(rondas+1)+" • TURNO RIVAL • "+Parcial+"-"+contrario;
        public System.Random AzarRival()=>new System.Random(salida[5]);
        public void GuardarSalida(Tiro t,Vector2 blanco,System.Random azar){
            if(!t.Listo || FaltaRival)throw new InvalidOperationException("Primer tiro de ronda pendiente");
            var p=t.vuelo.inicio;
            int Bits(float valor)=>BitConverter.SingleToInt32Bits(valor);
            salida=new[]{Bits(p.x),Bits(p.y),Bits(p.z),Bits(blanco.x),Bits(blanco.y),
                azar.Next(1,int.MaxValue),t.Premio,t.mecha,t.actual.fuera?1:0};
        }
        float Coordenada(int i)=>BitConverter.Int32BitsToSingle(salida[i]);
        public void RevisarSalida(){
            if(!FaltaRival || salida[5]<=0 || salida[6]<0 || salida[6]>9 || salida[6]%3!=0 ||
                salida[7]<-1 || salida[7]>3 || (salida[8]!=0 && salida[8]!=1)){salida=null;return;}
            for(int i=0;i<5;i++)if(!(Mathf.Abs(Coordenada(i))<=(i<3?12:1))){salida=null;return;}
        }
        public Tiro Reconstruir(){
            if(!FaltaRival)return null;
            var inicio=new Vector3(Coordenada(0),Coordenada(1),Coordenada(2));
            var blanco=new Vector2(Coordenada(3),Coordenada(4));
            var t=new Tiro(Tiro.Vuelo.Crear(inicio,blanco),15,new Tiro.Disco{fuera=true});
            t.Avanzar(6);
            if(t.Listo && t.Premio==salida[6] && t.mecha==salida[7] && t.actual.fuera==(salida[8]==1))return t;
            salida=null;
            Debug.LogWarning("Tejo · se conserva la última ronda completa por cambio de trayectoria");
            return null;
        }
        public void Registrar(int puntos,int rival,int categoria){
            if(rondas>=4 || categoria<0 || categoria>5)throw new InvalidOperationException("Ronda fuera de rango");
            salida=null;
            historial|=categoria<<(3*rondas++);
            propio=puntos;contrario=rival;
        }
        public int Categoria(int i)=>(historial>>(3*i))&7;
        public void LimpiarDuelo(){salida=null;rondas=propio=contrario=historial=0;}
        public bool Valida(){
            if(victorias<0 || victorias>=Duelos || rondas<0 || rondas>4 ||
               propio<0 || contrario<0 || propio>9*rondas || contrario>9*rondas ||
               historial<0 || (historial>>(3*rondas))!=0)return false;
            int total=0;
            for(int i=0;i<rondas;i++){
                int k=Categoria(i);
                if(k>5)return false;
                total+=k==0?9:k==1?6:k==2?3:k==3?1:0;
            }
            return total==propio;
        }
    }
    static readonly int[] invitados={6,8,9,10,7,11,12,13,14,15};
    static readonly int[] suplentes={2,3,4,5,0};
    public static int Invitado(int paso)=>invitados[paso];
    public static int Etapa(int id)=>Array.IndexOf(invitados,id);
    // Las victorias completas se conservan hasta ganar la copa, incluso al reintentar un duelo.
    [NonSerialized] public int invitadosSapo;
    public int Ganados{
        get{
            if(!AlamedaAbierta)return invitadosSapo;
            if(copasPlaza>0){
                if(copasTerraza>0)return 2*Duelos;
                int max=0;
                foreach(var r in terraza)max=Math.Max(max,r.victorias);
                return Duelos+max;
            }
            int n=invitadosSapo;
            foreach(var ruta in plaza)n=Math.Max(n,ruta.victorias);
            return n;
        }
    }
    public bool Disponible(int id)=>id>=0 && id<Total && (id<Iniciales || Etapa(id)<Ganados);
    static void Migrar(ref Ruta[] anteriores){
        Array.Resize(ref anteriores,Total);
        for(int i=0;i<Total;i++)
            if(anteriores[i]==null || !anteriores[i].Valida())anteriores[i]=new Ruta();
            else anteriores[i].RevisarSalida();
    }
    public static int Oponente(int jugador,int paso,int z){
        if(z!=2)return Oponente(jugador,paso,z==1);
        int id=invitados[Duelos+paso];
        return jugador==id?invitados[paso]:id;
    }
    public static int Oponente(int jugador,int paso,bool alameda=false){
        if(alameda)return jugador==invitados[paso]?suplentes[paso]:invitados[paso];
        foreach(int id in orden)if(id!=jugador && paso--==0)return id;
        throw new ArgumentOutOfRangeException(nameof(paso));
    }
    public static LigaSiloe Leer(string json){
        LigaSiloe l=null;
        if(!string.IsNullOrEmpty(json)){
            try{l=JsonUtility.FromJson<LigaSiloe>(json);}
            catch(ArgumentException){Debug.LogWarning("Siloé: datos de torneo ilegibles");}
        }
        if(l==null)l=new LigaSiloe();
        if(l.cruces==null)l.cruces=Array.Empty<Cruce>();
        Migrar(ref l.terraza);
        l.copasTerraza=Mathf.Max(l.copasTerraza,0);
        l.campeonesTerraza&=Mascara;
        if(!l.Abierta(l.ultimaZona))l.ultimaZona=0;
        Migrar(ref l.plaza);
        Migrar(ref l.rutas);
        l.copasPlaza=Mathf.Max(l.copasPlaza,0);
        l.campeonesPlaza&=Mascara;
        l.copas=Mathf.Max(l.copas,0);
        l.experiencia=Mathf.Clamp(l.experiencia,0,100000000);
        l.campeones&=Mascara;
        l.acabado=Mathf.Clamp(l.acabado,0,l.Acabados-1);
        // JsonUtility puede inicializar una clase embebida aunque el campo no exista en el JSON antiguo.
        if(l.negocio==null || string.IsNullOrEmpty(json) || json.IndexOf("\"negocio\"",StringComparison.Ordinal)<0){
            int copasPrevias=Math.Min(l.copas,6)+Math.Min(l.copasPlaza,6)+Math.Min(l.copasTerraza,6);
            l.negocio=new Negocio{reputacion=copasPrevias*5,monedas=copasPrevias*30,jugados=l.experiencia>0?1:0};
        }
        l.negocio.Validar();
        if(l.pasaporte==null)l.pasaporte=new Pasaporte();
        l.pasaporte.Validar();
        if(l.pasaporteTejo==null)l.pasaporteTejo=new Pasaporte();
        l.pasaporteTejo.Validar(true);
        if(l.pasaporteDomino==null)l.pasaporteDomino=new Pasaporte();
        l.pasaporteDomino.Validar(parejas:true);
        if(l.dominos==null)l.dominos=new LigaDomino();
        l.dominos.Validar();
        return l;
    }
    static readonly Respaldo respaldo=new Respaldo(Clave);
    public static LigaSiloe Cargar()=>Leer(respaldo.Cargar());
    public void Guardar(){
        respaldo.Guardar(JsonUtility.ToJson(this));
    }
    public struct Premio {
        public int xp;
        public bool copa,subio,desbloqueo,nuevoJugador;
    }
    public Premio Finalizar(int id,bool torneo,int propios,int otros,bool alameda=false)=>
        Finalizar(id,torneo,propios,otros,alameda?1:0);
    public Premio Finalizar(int id,bool torneo,int propios,int otros,int z){
        if(!Abierta(z) || (!torneo && z!=0))throw new InvalidOperationException("Barrio cerrado");
        if(!Disponible(id))throw new InvalidOperationException("Personaje pendiente");
        int antes=Ganados;
        var ruta=Actual(id,z);
        int anterior=Nivel,tintes=Acabados;
        bool victoria=propios>otros;
        bool copa=false;
        if(torneo){
            Registrar(id,Oponente(id,ruta.victorias,z),z,propios.CompareTo(otros));
            ruta.LimpiarDuelo();
            if(victoria && ++ruta.victorias==Duelos){
                copa=true;
                if(z==2){copasTerraza++;campeonesTerraza|=1<<id;}
                else if(z==1){copasPlaza++;campeonesPlaza|=1<<id;}
                else{copas++;campeones|=1<<id;}
                ruta.victorias=0;
            }
        }
        int xp=10+propios+(victoria?15:propios==otros?5:0)+(torneo && victoria?15:0)+(copa?50:0);
        experiencia+=xp;
        return new Premio{nuevoJugador=Ganados>antes,xp=xp,copa=copa,subio=Nivel>anterior,desbloqueo=Acabados>tintes || (copa && Copas(z)==1)};
    }
}
