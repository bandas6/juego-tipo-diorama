using UnityEngine;
using System.Collections.Generic;
using Golpe=Tiro.Golpe;

public sealed class Sonidos {
    public const int Pasos=5;
    static readonly string[] claves={"efectos","grada","ambiente","musica"};
    static readonly int[] defecto={4,4,3,3};
    public readonly Rocola musica;
    public static readonly string[] Fondos={"Audio/Patio","Ambientes/Loma","Ambientes/Plaza","Ambientes/Terraza","Ambientes/Flores","Ambientes/Cerros","Ambientes/Muelle"};
    readonly AudioSource[] fondos=new AudioSource[Fondos.Length];
    public static readonly string[] Ciclo={"Ambientes/Manana","Ambientes/Ocaso","Ambientes/Grillos"};
    readonly AudioSource[] paisaje=new AudioSource[Ciclo.Length];
    readonly float[] nivelCielo=new float[Ciclo.Length];
    float enMapa;
    public void Cielo(bool mapa,Vector2 luz,float dt){
        float nuevo=Mathf.MoveTowards(enMapa,mapa?1:0,dt*1.5f);
        if(nuevo==0 && enMapa==0)return;
        bool cambio=enMapa!=nuevo;
        enMapa=nuevo;
        for(int i=0;i<3;i++){
            var a=paisaje[i];
            float nivel=enMapa*(i==0?Mathf.Max(0,1-luz.x-luz.y):i==1?luz.x:luz.y);
            if(nivelCielo[i]==nivel)continue;
            nivelCielo[i]=nivel;cambio=true;
            if(nivel==0)a.Stop();
            else if(!a.isPlaying)a.Play();
        }
        if(cambio)Mezclar();
    }
    readonly float[] mezcla=new float[Fondos.Length];
    int espacio;
    // En orden de los archivos de animación de la grada.
    public static readonly string[] Actores={"Flaco","Mono","Gilberto","Marleny","Efra","Calena","Nina","Lucho","Coste","Tureno","Javier","Meli","Toto","Luz","Beto","Vicky"};
    static readonly string[] reacciones={"Fiesta","Susto","Pena"};
    public static readonly string[] Efectos={"Vuelo","Estallido","Borde","Bocin","Tejo","Madera","Greda","Piso","Vasos","Destape","Palmas","Patio"};
    readonly int[] niveles=new int[claves.Length];
    readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
    // Cada combinación de personaje y gesto lleva su propia alternancia.
    public sealed class Variantes {
        readonly HashSet<string> segundas=new HashSet<string>();
        public string Elegir(string gesto){
            if(segundas.Remove(gesto))return gesto+"2";
            segundas.Add(gesto);
            return gesto;
        }
    }
    readonly Variantes variantes=new Variantes();
    readonly int[] lado={0,1};
    int siguiente,aciertos;
    readonly AudioSource viento,material,polvora,gesto,publico,eco,barra;
    readonly System.Random azar=new System.Random();
    float tiempoBarra=4.5f,duck=1,tiempoGolpe;
    bool botella;
    public bool Silencio {get;private set;}
    public int Nivel(int i)=>niveles[i];
    public void Ajustar(int i,int paso){
        niveles[i]=Mathf.Clamp(paso,0,Pasos);
        DatosLocales.SetInt("siloe."+claves[i],niveles[i]);
        Mezclar();
    }
    public void Silenciar(){
        Silencio=!Silencio;
        DatosLocales.SetInt("siloe.silencio",Silencio?1:0);
        Mezclar();
    }
    public Sonidos(GameObject camara){
        camara.AddComponent<AudioListener>();
        foreach(string s in Efectos)Cargar(s);
        for(int i=0;i<Tejo.Nombres.Length;i++)Cargar("Turno"+i);
        foreach(string actor in Actores)
            foreach(string reaccion in reacciones){
                Cargar(actor+reaccion);
                Cargar(actor+reaccion+"2");
            }
        for(int i=0;i<claves.Length;i++)niveles[i]=Mathf.Clamp(DatosLocales.GetInt("siloe."+claves[i],defecto[i]),0,Pasos);
        Silencio=DatosLocales.GetInt("siloe.silencio",0)!=0;
        AudioSource Canal(float pan=0){
            var a=camara.AddComponent<AudioSource>();
            a.playOnAwake=false;
            a.spatialBlend=0;
            a.panStereo=pan;
            return a;
        }
        viento=Canal();
        material=Canal();
        polvora=Canal();
        gesto=Canal();
        publico=Canal(.12f);
        for(int i=0;i<paisaje.Length;i++){
            var a=paisaje[i]=Canal(i==1?.2f:-.18f);
            a.loop=true;a.volume=0;
            a.clip=Resources.Load<AudioClip>(Ciclo[i]);
        }
        for(int i=0;i<fondos.Length;i++){
            var a=fondos[i]=Canal(.12f);
            a.volume=0;
            a.loop=true;
            a.clip=Resources.Load<AudioClip>(Fondos[i]);
            if(!a.clip)throw new System.IO.InvalidDataException("Falta "+Fondos[i]);
        }
        eco=Canal();
        barra=Canal(-.48f);
        musica=new Rocola(camara);
        Mezclar();

    }
    void Cargar(string nombre){
        var clip=Resources.Load<AudioClip>("Audio/"+nombre);
        if(!clip)throw new System.IO.InvalidDataException("Falta el clip "+nombre);
        clips.Add(nombre,clip);
    }

    void Mezclar(){
        float escala=Silencio?0:1f/Pasos;
        float efectos=niveles[0]*escala,grada=niveles[1]*escala,ambiente=niveles[2]*escala;
        musica.Volumen(niveles[3]*escala);
        viento.volume=.21f*efectos;
        material.volume=.61f*efectos;
        polvora.volume=.80f*efectos;
        gesto.volume=.49f*grada;
        eco.volume=.27f*grada;
        publico.volume=.39f*grada;
        for(int i=0;i<fondos.Length;i++)fondos[i].volume=(i==0?.104f:.15f)*ambiente*duck*mezcla[i]*(1-.78f*enMapa);
        for(int i=0;i<3;i++)paisaje[i].volume=.25f*ambiente*duck*nivelCielo[i];
        barra.volume=.157f*ambiente*duck;
    }
    AudioClip campana;
    public void CampanaTaller(){
        if(!campana){
            const int hz=22050;
            var ondas=new float[hz];
            for(int i=0;i<hz;i++){
                float t=i/(float)hz;
                float a=2*Mathf.PI*928*t;
                ondas[i]=Mathf.Min(1,350*t)*Mathf.Exp(-6*t)*(.51f*Mathf.Sin(a)+.21f*Mathf.Sin(a*2.71f)+.11f*Mathf.Sin(a*4.19f));
            }
            campana=AudioClip.Create("Campana de Inés",hz,1,hz,false);
            campana.SetData(ondas,0);
        }
        material.panStereo=0;
        material.pitch=1;
        material.PlayOneShot(campana,.38f);
    }
    public void Reiniciar(bool patio,int barrio=0){
        tiempoGolpe=0;
        gesto.Stop();eco.Stop();publico.Stop();polvora.Stop();material.Stop();viento.Stop();
        Pausar(false);
        int destino=patio?0:1+barrio;
        if(espacio!=destino && mezcla[espacio]==0)fondos[espacio].Stop();
        espacio=destino;
        barra.Stop();
        if(!fondos[espacio].isPlaying)fondos[espacio].Play();
        musica.Entrar(espacio);
        duck=1;
        Mezclar();
    }
    public void Pausar(bool activo,bool suspendido=false){
        musica.EscucharEnPausa(activo && !suspendido);
        AudioListener.pause=activo || suspendido;
        if(!activo || suspendido)DatosLocales.Save();
    }
    public void Actualizar(float dt,bool concentrado){
        tiempoGolpe-=dt;
        bool foco=concentrado || tiempoGolpe>0 || gesto.isPlaying || eco.isPlaying;
        musica.Actualizar(dt,foco);
        float nivel=Mathf.MoveTowards(duck,foco?.24f:1f,dt*(foco?7:1.12f));
        bool cambio=nivel!=duck;
        for(int i=0;i<mezcla.Length;i++){
            float valor=Mathf.MoveTowards(mezcla[i],i==espacio?1:0,dt*1.75f);
            if(valor==mezcla[i])continue;
            mezcla[i]=valor;
            cambio=true;
            if(valor==0)fondos[i].Stop();
        }
        if(cambio){duck=nivel;Mezclar();}
        if(espacio>1 || enMapa>0)return;
        tiempoBarra-=dt;
        if(tiempoBarra<=0 && !foco){
            barra.pitch=.96f+(float)azar.NextDouble()*.08f;
            barra.PlayOneShot(clips[botella?"Destape":"Vasos"]);
            botella=!botella;
            tiempoBarra=7f+6f*(float)azar.NextDouble();
        }
    }
    public void Entrada(bool cierre,int ganador,bool izquierda){
        ganador=Grada.Audio(ganador);
        if(!cierre){if(espacio<2)material.PlayOneShot(clips["Vasos"],.44f);return;}
        publico.PlayOneShot(clips["Palmas"],.53f);
        if(ganador<0)return;
        publico.PlayOneShot(clips["Turno"+ganador],.59f);
        Reaccion(gesto,izquierda?0:3,Actores[Grada.Indice(ganador)]+"Fiesta",.38f);
    }
    public void Turno(int rival,int ronda){
        rival=Grada.Audio(rival);
        // La percusión se reserva para la entrada y el cierre. Hereda el volumen de la grada.
        if(ronda==1 || ronda==5)publico.PlayOneShot(clips["Turno"+rival],ronda==1?.79f:.64f);
    }
    public void Mano(){
        publico.PlayOneShot(clips["Palmas"],.32f);
    }
    public void Soltar(float fuerza){
        viento.panStereo=0;
        viento.pitch=.87f+.24f*fuerza;
        viento.PlayOneShot(clips["Vuelo"],.54f+.46f*fuerza);
    }
    public static string Elegir(int actor,int turno,Golpe golpe,int puntos,int banco=-1){
        if(banco<0)banco=actor;
        switch(Grada.Elegir(actor,turno,golpe,puntos)){
            case Grada.Gesto.Festejar:return Actores[banco]+"Fiesta";
            case Grada.Gesto.Asombro:return Actores[banco]+"Susto";
            case Grada.Gesto.Lamento:return Actores[banco]+"Pena";
            default:return null;
        }
    }
    void Reaccion(AudioSource canal,int actor,string nombre,float demora){
        canal.panStereo=actor<2?-.28f:.28f;
        canal.pitch=.98f+(float)azar.NextDouble()*.04f;
        canal.clip=clips[variantes.Elegir(nombre)];
        canal.PlayDelayed(demora);
        Debug.Log($"Audio grada {canal.clip.name}");
    }
    public void SorpresaMesa(int id,bool derecha){
        Reaccion(gesto,derecha?3:0,Actores[Grada.Indice(id)]+"Susto",.16f);
    }
    public void CelebrarDomino(int id){
        Reaccion(gesto,0,Actores[Grada.Indice(id)]+"Fiesta",.21f);
    }
    public void ToqueBillar(float fuerza,bool bola,float x){
        material.panStereo=Mathf.Clamp(x,-.5f,.5f);
        material.pitch=bola?2.31f:1.56f;
        material.PlayOneShot(clips["Madera"],Mathf.Clamp(fuerza*.19f,.11f,.78f));
    }
    public void FondoTronera(float x){
        viento.panStereo=Mathf.Clamp(x,-.48f,.48f);
        viento.pitch=.86f;
        viento.PlayOneShot(clips["Madera"],.85f);
    }
    public void FichaDomino(bool colocar){
        material.panStereo=0;
        material.pitch=colocar?1.74f:1.33f;
        material.PlayOneShot(clips["Madera"],colocar?.58f:.27f);
    }
    public void ChoqueArgollas(float x){
        material.panStereo=Mathf.Clamp(x,-.48f,.48f);
        material.pitch=1.84f;
        material.PlayOneShot(clips["Tejo"],.63f);
    }
    public void ReaccionSapo(int actor,int equipo,int premio,bool especial){
        if(!especial && premio<30)return;
        string muestra=premio>0?"Fiesta":"Pena";
        Reaccion(gesto,equipo,Actores[Grada.Indice(Grada.Audio(actor))]+muestra,.17f);
    }
    public void GolpeSapo(Argolla a){
        var c=a.contacto;
        if(c==Argolla.Contacto.Ninguno)return;
        bool entro=c==Argolla.Contacto.Entrada;
        bool metal=c==Argolla.Contacto.Bronce || c==Argolla.Contacto.Aro;
        material.panStereo=Mathf.Clamp(a.impacto.x,-.48f,.48f);
        material.pitch=entro?1.47f:metal?1.68f:1.3f;
        material.PlayOneShot(clips[entro?"Bocin":metal?"Borde":c==Argolla.Contacto.Piso?"Piso":"Madera"],
            entro?.86f:a.rebotes<2?.65f:.28f);
        if(!entro)return;
        tiempoGolpe=.55f;
        publico.PlayOneShot(clips["Palmas"],a.puntos>=50?.8f:.37f);

    }
    public void Impacto(Golpe golpe,int puntos,Vector2 punto,int turno,Grada grada){
        if(golpe==Golpe.Ninguno)return;
        bool mecha=puntos==3 || puntos==9;
        tiempoGolpe=.67f;
        float pan=Mathf.Clamp(punto.x,-.45f,.45f);
        material.panStereo=polvora.panStereo=pan;
        material.pitch=.962f+(float)azar.NextDouble()*.076f;
        material.PlayOneShot(clips[golpe.ToString()],mecha?.32f:1f);
        if(mecha)polvora.PlayOneShot(clips["Estallido"]);
        if(puntos>0)publico.PlayOneShot(clips["Palmas"],puntos==9?1:puntos==6?.76f:.52f);
        // A veces se oye el asombro rival en vez del festejo. En la moñona festejan ambos.
        int equipo=turno;
        if(puntos>0 && puntos<9 && ++aciertos%3==0)equipo=1-turno;
        bool porEquipo=puntos>0 || golpe==Golpe.Piso;
        int actor=porEquipo?equipo+2*lado[equipo]:siguiente;
        string nombre=Elegir(actor,turno,golpe,puntos,grada.Banco(actor));
        if(golpe==Golpe.Piso){
            // Réplica breve desde la grada rival sin tapar el lamento.
            int burlon=(actor+1)%4;
            string risa=Actores[grada.Banco(burlon)]+"Fiesta";
            Reaccion(eco,burlon,risa,.70f);
        }
        if(nombre==null)return;
        if(porEquipo)lado[equipo]=1-lado[equipo];
        else siguiente=(siguiente+1)%4;
        Reaccion(gesto,actor,nombre,mecha?.29f:.16f);
        if(puntos==9){
            int otro=3-actor;
            Reaccion(eco,otro,Elegir(otro,turno,golpe,puntos,grada.Banco(otro)),.46f);
        }
    }
}
