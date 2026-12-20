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
        2.42f,2.18f,2.06f,1.70f,1.62f,
        1.10f,1.02f,.94f,.90f,.81f,
        .80f,.74f,.71f,.66f,.58f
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
        // El marcador de rondas completas queda separado de la ronda en curso.
        // Guardar los bits de cada blanco evita redondear un roce al serializar JSON.
        [SerializeField] int[] blancos;
        [SerializeField] int semilla,parcial,otro;
        public int Jugadas=>(blancos?.Length??0)/2;
        public int Turno=>Jugadas/TandaSapo.Capacidad;
        public bool EnCurso=>Jugadas>0 || rondas>0;
        public string Avance=>"R"+(rondas+1)+" • "+(Turno==0?"TÚ":"RIVAL")+" "+(Jugadas%6+1)+"/6 • "+(propio+parcial)+"-"+(contrario+otro);
        public System.Random AzarRival()=>new System.Random(unchecked(semilla+104729*Jugadas));
        public void Anotar(Vector2 blanco,int puntos,int rival,System.Random azar){
            int n=Jugadas;
            if(n>=TandaSapo.Capacidad*2-1)throw new InvalidOperationException("Falta cerrar la ronda de sapo");
            if(n==0)semilla=azar.Next(1,int.MaxValue);
            Array.Resize(ref blancos,2*(n+1));
            blancos[n*2]=BitConverter.SingleToInt32Bits(blanco.x);
            blancos[n*2+1]=BitConverter.SingleToInt32Bits(blanco.y);
            parcial=puntos-propio;
            otro=rival-contrario;
        }
        Vector2 Blanco(int i)=>new Vector2(BitConverter.Int32BitsToSingle(blancos[i*2]),BitConverter.Int32BitsToSingle(blancos[i*2+1]));
        void LimpiarTanda(){
            blancos=null;
            semilla=parcial=otro=0;
        }
        public void RevisarTanda(){
            int n=Jugadas;
            if(n<1 || n>=2*TandaSapo.Capacidad || blancos.Length!=2*n || semilla<=0 ||
               parcial<0 || parcial%10!=0 || parcial>80*Math.Min(6,n) ||
               otro<0 || otro%10!=0 || otro>80*Math.Max(0,n-6)){
                LimpiarTanda();return;
            }
            for(int i=0;i<n;i++){
                var p=Blanco(i);
                if(!(Mathf.Abs(p.x)<=2 && Mathf.Abs(p.y)<=3)){LimpiarTanda();return;}
            }
        }
        public bool Reanudar(TandaSapo mesa,MesaSapo tipo,int[] puntos){
            mesa.Recoger(tipo);
            puntos[0]=propio;puntos[1]=contrario;
            if(Jugadas==0)return false;
            // El paso fijo reproduce incluso una ficha que entró empujada por otra.
            for(int i=0;i<Jugadas;i++){
                mesa.Lanzar(Blanco(i));
                mesa.Avanzar(4);
                if(mesa.Completa){
                    puntos[0]+=mesa.Puntos;
                    mesa.Recoger(tipo);
                }
            }
            puntos[Turno]+=mesa.Puntos;
            if(puntos[0]==propio+parcial && puntos[1]==contrario+otro)return true;
            LimpiarTanda();
            mesa.Recoger(tipo);
            puntos[0]=propio;puntos[1]=contrario;
            Debug.LogWarning("Sapo · se conserva la última ronda completa por cambio de trayectoria");
            return false;
        }
        // Solo se registra una ronda al terminar las dos tandas.
        public bool Registrar(int puntos,int rival){
            LimpiarTanda();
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
            else r.RevisarTanda();
        }
        if(!liga.Disponible(liga.acabado))liga.acabado=0;
        if(!liga.Abierta(liga.ultimaZona))liga.ultimaZona=0;
        return liga;
    }
    static readonly Respaldo respaldo=new Respaldo(Clave);
    public static LigaSapo Cargar()=>Leer(respaldo.Cargar());
    public void Guardar(){
        respaldo.Guardar(JsonUtility.ToJson(this));
    }
}
