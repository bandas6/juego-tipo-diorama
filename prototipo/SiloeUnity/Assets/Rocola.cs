using UnityEngine;

// La rocola sigue sonando en los ajustes, pero respeta la suspensión del teléfono.
public sealed class Rocola {
    public enum Pista { Esquina, Verbena, Caricatura, Galeria, Mirador, Cable, Farol, Bahia, Victoria, Derrota, Empate }
    public static readonly string[] Titulos={"SALSA DE ESQUINA","VERBENA DE BARRIO","SALSA CARICATURESCA","SON DE GALERÍA","LUNA DEL MIRADOR","FLORES EN EL CABLE","FAROL DEL CERRO","VELA EN LA BAHÍA"};
    static readonly string[] preferencias={"siloe.patio.cancion","siloe.cancha.cancion","alameda.cancha.cancion","sanantonio.cancha.cancion","medellin.cancha.cancion","bogota.cancha.cancion","cartagena.cancha.cancion"};
    readonly AudioSource[] fuentes=new AudioSource[System.Enum.GetValues(typeof(Pista)).Length];
    readonly float[] mezcla;
    readonly int[] elegidas=new int[preferencias.Length];
    int zona,actual=-1;
    float nivel,atenuacion=1;
    public string Titulo=>Titulos[elegidas[zona]];
    // Pulsos por minuto de los arreglos propios en arte/audio/siloe/musica.
    static readonly int[] tempos={103,96,114,108,144,120,90,100};
    public float Pulso(float reloj){
        int i=elegidas[zona];
        var fuente=fuentes[i];
        float t=fuente.isPlaying?(float)fuente.timeSamples/fuente.clip.frequency:reloj;
        return t*(tempos[i]/60f);
    }
    public static Pista Resultado(int jugador,int rival)=>jugador>rival?Pista.Victoria:jugador<rival?Pista.Derrota:Pista.Empate;
    public static int Siguiente(int indice,int paso)=>(indice+paso+Titulos.Length)%Titulos.Length;
    public static bool Bucle(Pista p)=>(int)p<Titulos.Length;
    public Rocola(GameObject camara){
        mezcla=new float[fuentes.Length];
        for(int i=0;i<elegidas.Length;i++)
            elegidas[i]=Mathf.Clamp(DatosLocales.GetInt(preferencias[i],i>=2?i+1:i),0,Titulos.Length-1);
        for(int i=0;i<fuentes.Length;i++){
            var pista=(Pista)i;
            var fuente=camara.AddComponent<AudioSource>();
            fuente.playOnAwake=false;
            fuente.spatialBlend=0;
            fuente.volume=0;
            fuente.loop=Bucle(pista);
            fuente.clip=Resources.Load<AudioClip>("Musica/"+pista);
            if(!fuente.clip)throw new System.IO.InvalidDataException("Falta música "+pista);
            fuentes[i]=fuente;
        }
    }
    public void Entrar(int espacio){
        zona=espacio;
        atenuacion=1;
        Poner((Pista)elegidas[zona]);
    }
    public void Cambiar(int paso){
        elegidas[zona]=Siguiente(elegidas[zona],paso);
        DatosLocales.SetInt(preferencias[zona],elegidas[zona]);
        Poner((Pista)elegidas[zona]);
    }
    public void Final(int jugador,int rival){
        atenuacion=1;
        Poner(Resultado(jugador,rival));
    }
    void Poner(Pista pista){
        int i=(int)pista;
        if(i==actual && fuentes[i].loop)return;
        if(actual>=0 && mezcla[actual]==0)fuentes[actual].Stop();
        actual=i;
        if(!fuentes[i].isPlaying || !fuentes[i].loop){
            mezcla[i]=fuentes[i].loop?0:1;
            Aplicar(i);
            fuentes[i].Play();
        }
        Debug.Log($"Siloe musica {pista}");
    }
    public void EscucharEnPausa(bool valor){
        foreach(var f in fuentes)f.ignoreListenerPause=valor;
    }
    public void Volumen(float valor){
        nivel=valor;
        for(int i=0;i<fuentes.Length;i++)Aplicar(i);
    }
    void Aplicar(int i){
        float basePista=fuentes[i].loop?(zona==0?.52f:.40f):.55f;
        fuentes[i].volume=nivel*basePista*atenuacion*Mathf.SmoothStep(0,1,mezcla[i]);
    }
    public void Actualizar(float dt,bool foco){
        bool cierre=actual>=0 && !fuentes[actual].loop;
        atenuacion=Mathf.MoveTowards(atenuacion,foco&&!cierre?.28f:1f,dt*(foco?5f:1.24f));
        for(int i=0;i<fuentes.Length;i++){
            if(i!=actual && mezcla[i]<=0)continue;
            mezcla[i]=Mathf.MoveTowards(mezcla[i],i==actual?1:0,dt/(cierre?.16f:.58f));
            Aplicar(i);
            if(mezcla[i]==0 && i!=actual)fuentes[i].Stop();
        }
    }
}
