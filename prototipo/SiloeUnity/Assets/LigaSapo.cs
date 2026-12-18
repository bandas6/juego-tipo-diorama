using System;
using UnityEngine;

// Las copas abren barrios para el perfil. Cada personaje lleva su propio marcador.
[Serializable]
public sealed class LigaSapo {
    const string Clave="siloe.sapo.liga.v1";
    public const int Zonas=3, Duelos=5;
    static readonly MesaSapo[] mesas={MesaSapo.Siloe,MesaSapo.Alameda,MesaSapo.Doble};
    // Calibración por mueble y rival medida con tandas de seis, de menor a mayor puntería.
    static readonly float[] errores={
        1.86f,1.74f,1.65f,1.54f,1.47f,
        1.06f,.99f,.91f,.87f,.78f,
        .78f,.72f,.69f,.64f,.56f
    };
    public static float Dispersion(int dificultad)=>errores[dificultad];
    static readonly int[] mirador={5,8,10,1,0,7};
    public static MesaSapo Mesa(int zona)=>mesas[zona];
    public static int Rondas(int duelo)=>duelo==Duelos-1?3:2;
    public static int Oponente(int id,int zona,int duelo){
        if(zona!=2)return LigaSiloe.Oponente(id,duelo,zona==1);
        foreach(int rival in mirador)if(id!=rival && duelo--==0)return rival;
        throw new ArgumentOutOfRangeException(nameof(duelo));
    }

    [Serializable]
    public sealed class Ruta {
        public int victorias,rondas,propio,contrario,copas;
        public bool Valida(){
            if(victorias<0 || victorias>=Duelos || copas<0 || rondas<0 || rondas>=Rondas(victorias))return false;
            int max=80*TandaSapo.Capacidad*rondas;
            return propio>=0 && propio<=max && propio%10==0 &&
                   contrario>=0 && contrario<=max && contrario%10==0;
        }
        // Solo se registra una ronda al terminar las dos tandas.
        public bool Registrar(int puntos,int rival){
            if(++rondas<Rondas(victorias)){
                propio=puntos;
                contrario=rival;
                return false;
            }
            rondas=propio=contrario=0;
            if(puntos<=rival)return false;
            if(++victorias<Duelos)return false;
            victorias=0;
            copas++;
            return true;
        }
    }
    public int ultimaZona;
    [SerializeField] int acabado;
    public int Acabado=>acabado;
    public bool Disponible(int modelo)=>modelo==0 || modelo>0 && modelo<=Zonas && Copas(modelo-1)>0;
    public bool Equipar(int modelo){
        if(!Disponible(modelo))return false;
        acabado=modelo;
        return true;
    }
    [SerializeField] Ruta[] rutas;
    public Ruta Actual(int id,int zona)=>rutas[zona*LigaSiloe.Total+id];
    public int Copas(int zona){
        int n=0;
        for(int i=0;i<LigaSiloe.Total;i++)n+=Actual(i,zona).copas;
        return n;
    }
    public bool Abierta(int zona)=>zona==0 || (zona>0 && zona<Zonas && Copas(zona-1)>0);
    public int Invitados(){
        if(!Abierta(1))return 0;
        if(Copas(1)>0)return Duelos;
        int n=0;
        for(int i=0;i<LigaSiloe.Total;i++)n=Math.Max(n,Actual(i,1).victorias);
        return n;
    }
    public static LigaSapo Leer(string json){
        LigaSapo liga=null;
        if(!string.IsNullOrEmpty(json)){
            try{liga=JsonUtility.FromJson<LigaSapo>(json);}
            catch(ArgumentException){Debug.LogWarning("Sapo · guardado ilegible");}
        }
        if(liga==null)liga=new LigaSapo();
        // v1 guardaba tres bloques de 11 jugadores. Ampliar cada barrio por separado.
        int ancho=liga.rutas==null?0:liga.rutas.Length/Zonas;
        if(ancho==11 && liga.rutas.Length==Zonas*ancho){
            var previas=liga.rutas;
            liga.rutas=new Ruta[Zonas*LigaSiloe.Total];
            for(int z=0;z<Zonas;z++)Array.Copy(previas,z*ancho,liga.rutas,z*LigaSiloe.Total,ancho);
        }else Array.Resize(ref liga.rutas,Zonas*LigaSiloe.Total);
        for(int i=0;i<liga.rutas.Length;i++){
            var r=liga.rutas[i];
            if(r==null || !r.Valida() || !liga.Abierta(i/LigaSiloe.Total))liga.rutas[i]=new Ruta();
        }
        if(!liga.Disponible(liga.acabado))liga.acabado=0;
        if(!liga.Abierta(liga.ultimaZona))liga.ultimaZona=0;
        return liga;
    }
    public static LigaSapo Cargar()=>Leer(Respaldo.Cargar(Clave));
    public void Guardar(){
        Respaldo.Guardar(Clave,JsonUtility.ToJson(this));
    }
}
