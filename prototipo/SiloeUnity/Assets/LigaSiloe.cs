using UnityEngine;
using System;

[Serializable]
public sealed class LigaSiloe {
    public const int Duelos=5,Iniciales=6,Total=Iniciales+Duelos;
    const int Mascara=(1<<Total)-1;
    const string Clave="siloe.liga.v1";
    static readonly int[] orden={2,3,4,5,1,0};
    public int experiencia,copas,campeones,acabado;
    public Ruta[] rutas=new Ruta[Total];
    public Ruta[] plaza;
    public int copasPlaza,campeonesPlaza;
    // Por pareja y barrio, con la perspectiva del usuario. No inferir duelos de copas antiguas.
    [Serializable]
    public struct Cruce {
        public int jugador,rival,ganados,perdidos,empates,racha;
        public bool alameda;
        public bool Jugado=>ganados+perdidos+empates>0;
        public string Desafio=>racha<=-2?"ROMPE LA RACHA":racha<0?"TU REVANCHA":
            racha>=2?"DEFIENDE TU RACHA":racha>0?"QUIERE REVANCHA":"DESEMPATE";
        public string Cuenta=>"TÚ "+ganados+"   •   "+perdidos+" RIVAL"+(empates>0?"   •   "+empates+" EMP.":"");
    }
    public Cruce[] cruces=Array.Empty<Cruce>();
    int Buscar(int j,int r,bool plaza){
        for(int i=0;i<cruces.Length;i++){
            var c=cruces[i];
            if(c.jugador==j && c.rival==r && c.alameda==plaza)return i;
        }
        return -1;
    }
    public Cruce Historial(int j,int r,bool plaza){
        int i=Buscar(j,r,plaza);
        return i<0?default:cruces[i];
    }
    void Registrar(int j,int rival,bool plaza,int resultado){
        int i=Buscar(j,rival,plaza);
        if(i<0){
            i=cruces.Length;
            Array.Resize(ref cruces,i+1);
            cruces[i]=new Cruce{jugador=j,rival=rival,alameda=plaza};
        }
        ref var c=ref cruces[i];
        if(resultado>0)c.ganados++;
        else if(resultado<0)c.perdidos++;
        else c.empates++;
        c.racha=resultado==0?0:c.racha*resultado>0?c.racha+resultado:resultado;
    }
    public bool AlamedaAbierta=>copas>0;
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
        public void Registrar(int puntos,int rival,int categoria){
            if(rondas>=4 || categoria<0 || categoria>5)throw new InvalidOperationException("Ronda fuera de rango");
            historial|=categoria<<(3*rondas++);
            propio=puntos;contrario=rival;
        }
        public int Categoria(int i)=>(historial>>(3*i))&7;
        public void LimpiarDuelo(){rondas=propio=contrario=historial=0;}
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
    static readonly int[] invitados={6,8,9,10,7};
    static readonly int[] suplentes={2,3,4,5,0};
    public static int Invitado(int paso)=>invitados[paso];
    public static int Etapa(int id)=>Array.IndexOf(invitados,id);
    // Las victorias completas se conservan hasta ganar la copa, incluso al reintentar un duelo.
    [NonSerialized] public int invitadosSapo;
    public int Ganados{
        get{
            if(!AlamedaAbierta)return invitadosSapo;
            if(copasPlaza>0)return Duelos;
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
        Migrar(ref l.plaza);
        Migrar(ref l.rutas);
        l.copasPlaza=Mathf.Max(l.copasPlaza,0);
        l.campeonesPlaza&=Mascara;
        l.copas=Mathf.Max(l.copas,0);
        l.experiencia=Mathf.Clamp(l.experiencia,0,100000000);
        l.campeones&=Mascara;
        l.acabado=Mathf.Clamp(l.acabado,0,l.Acabados-1);
        return l;
    }
    public static LigaSiloe Cargar()=>Leer(PlayerPrefs.GetString(Clave,""));
    public void Guardar(){
        PlayerPrefs.SetString(Clave,JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }
    public struct Premio {
        public int xp;
        public bool copa,subio,desbloqueo,nuevoJugador;
    }
    public Premio Finalizar(int id,bool torneo,int propios,int otros,bool alameda=false){
        if(alameda && (!torneo || !AlamedaAbierta))throw new InvalidOperationException("Alameda cerrada");
        if(!Disponible(id))throw new InvalidOperationException("Personaje pendiente");
        int antes=Ganados;
        var ruta=(alameda?plaza:rutas)[id];
        int anterior=Nivel,tintes=Acabados;
        bool victoria=propios>otros;
        bool copa=false;
        if(torneo){
            Registrar(id,Oponente(id,ruta.victorias,alameda),alameda,propios.CompareTo(otros));
            ruta.LimpiarDuelo();
            if(victoria && ++ruta.victorias==Duelos){
                copa=true;
                if(alameda){copasPlaza++;campeonesPlaza|=1<<id;}
                else{copas++;campeones|=1<<id;}
                ruta.victorias=0;
            }
        }
        int xp=10+propios+(victoria?15:propios==otros?5:0)+(torneo && victoria?15:0)+(copa?50:0);
        experiencia+=xp;
        return new Premio{nuevoJugador=Ganados>antes,xp=xp,copa=copa,subio=Nivel>anterior,desbloqueo=Acabados>tintes || (alameda && copa && copasPlaza==1)};
    }
}
