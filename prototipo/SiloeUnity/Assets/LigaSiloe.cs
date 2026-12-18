using UnityEngine;
using System;

[Serializable]
public sealed class LigaSiloe {
    public const int Duelos=5;
    const string Clave="siloe.liga.v1";
    static readonly int[] orden={2,3,4,5,1,0};
    public int experiencia,copas,campeones,acabado;
    public Ruta[] rutas=new Ruta[6];
    public Ruta[] plaza;
    public int copasPlaza,campeonesPlaza;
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
    public static int Oponente(int jugador,int paso,bool alameda=false){
        if(alameda)return invitados[paso];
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
        if(l.plaza==null || l.plaza.Length!=6)l.plaza=new Ruta[6];
        for(int i=0;i<6;i++)if(l.plaza[i]==null || !l.plaza[i].Valida())l.plaza[i]=new Ruta();
        l.copasPlaza=Mathf.Max(l.copasPlaza,0);
        l.campeonesPlaza&=63;
        if(l.rutas==null || l.rutas.Length!=6)l.rutas=new Ruta[6];
        for(int i=0;i<6;i++)if(l.rutas[i]==null || !l.rutas[i].Valida())l.rutas[i]=new Ruta();
        l.copas=Mathf.Max(l.copas,0);
        l.experiencia=Mathf.Clamp(l.experiencia,0,100000000);
        l.campeones&=63;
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
        public bool copa,subio,desbloqueo;
    }
    public Premio Finalizar(int id,bool torneo,int propios,int otros,bool alameda=false){
        if(alameda && (!torneo || !AlamedaAbierta))throw new InvalidOperationException("Alameda cerrada");
        var ruta=(alameda?plaza:rutas)[id];
        int anterior=Nivel,tintes=Acabados;
        bool victoria=propios>otros;
        bool copa=false;
        if(torneo){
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
        return new Premio{xp=xp,copa=copa,subio=Nivel>anterior,desbloqueo=Acabados>tintes || (alameda && copa && copasPlaza==1)};
    }
}
