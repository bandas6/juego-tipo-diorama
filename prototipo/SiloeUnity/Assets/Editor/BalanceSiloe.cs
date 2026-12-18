using UnityEngine;
using System;

// Repetir las mismas manos del jugador en cada puesto, con azar separado del rival.
public static class BalanceSiloe {
    const float aspecto=720f/1538;
    static readonly Quaternion rotacion=Quaternion.LookRotation(new Vector3(0,-1.11f,4.65f));
    static readonly float tangente=Mathf.Tan(Mathf.Atan(.45f/aspecto)-14*Mathf.Deg2Rad);
    static Tiro Lanzar(float lateral,float fuerza,int activas,Tiro.Disco previo,float desvio=0){
        float z=Mathf.Min(1.75f,1.1f/tangente);
        var inicio=new Vector3(0,1.58f,-4.65f)+rotacion*new Vector3(-lateral*.00128f*aspecto*tangente*z,(-.37f-.142f*fuerza)*tangente*z,z);
        var tiro=new Tiro(Tiro.Vuelo.Crear(inicio,Tiro.Apuntar(lateral+desvio,fuerza)),activas,previo);
        tiro.Avanzar(4);
        if(!tiro.Listo)throw new Exception("Tiro sin resolver");
        return tiro;
    }
    static float Ruido(System.Random rng){
        return (float)(rng.NextDouble()+rng.NextDouble()+rng.NextDouble()-1.5)*2;
    }
    // Mismo dedo y fuerza, con y sin barrido. Aislar la entrada de la estrategia de CPU.
    static void ProbarPulso(){
        var vacio=new Tiro.Disco{fuera=true};
        foreach(bool plaza in new[]{false,true})foreach(int paso in new[]{0,4}){
            int antes=0,ahora=0,alCentro=0,n=0,puntos=0;
            for(int ronda=1;ronda<=5;ronda++){
                var mira=new Punteria(paso,ronda,plaza,false);
                foreach(int fps in new[]{20,30,60,120}){
                    bool centrado=false;
                    for(int i=1;i<=fps*2;i++){
                        float d=mira.Desvio((float)i/fps);
                        if(Mathf.Abs(d)<=Punteria.Centro){
                            centrado=Lanzar(0,.68f,15,vacio,d).actual.dentro;
                            if(!centrado)throw new Exception("Centro impreciso");
                            break;
                        }
                    }
                    if(!centrado)throw new Exception("Sin ventana de precisión");
                    alCentro++;
                }
                for(int i=0;i<60;i++){
                    float t=i/30f;
                    if(Lanzar(0,.68f,15,vacio).actual.dentro)antes++;
                    var tiro=Lanzar(0,.68f,15,vacio,mira.Desvio(t));
                    if(tiro.actual.dentro)ahora++;
                    puntos+=tiro.Premio;
                    n++;
                }
            }
            if(antes!=n || ahora>=n*.45f || ahora==0)throw new Exception("Revisar puntería");
            Debug.Log($"Pulso {(plaza?"Alameda":"Siloé")} paso {paso+1}: {antes}/{n} antes, {ahora}/{n} con barrido, {alCentro}/20 en verde, {(float)puntos/n:F2} tantos directos por tiro");
        }
    }
    public static void Medir(){
        ProbarPulso();
        Torneo(false);
        Torneo(true);
        Torneo(false,true);
        Torneo(true,true);
        Mirador();
    }
    public static void Mirador(){
        Torneo(true,false,true);
        Torneo(true,true,true);
    }
    static void Torneo(bool plaza,bool pulso=false,bool mirador=false){
        const int muestras=400;
        foreach(float error in new[]{1.6f,1f,.60f}){
            if(pulso && error!=1)continue;
            int anterior=int.MaxValue;
            for(int paso=0;paso<5;paso++){
                int ganadas=0,empates=0,a=0,b=0;
                int primeraRuta=0;
                string detalle="";
                for(int k=0;k<2;k++){
                    // Siloé alterna dos rivales. En Alameda repetir con otra secuencia de lanzamientos.
                    int id=LigaSiloe.Oponente(k==0?0:2,paso,mirador?2:plaza?1:0);
                    var ia=new System.Random(3945+(plaza?k:0));
                    var humano=new System.Random(1108+(plaza?k:0));
                    var reloj=new System.Random(521+k);
                    int victorias=0,puntos=0;
                    for(int j=0;j<muestras;j++){
                        int yo=0,rival=0;
                        for(int n=5;n>0;n--){
                            float lateral=Ruido(humano)*32*error;
                            float fuerza=Mathf.Clamp(.68f+Ruido(humano)*.08f*error,.12f,1);
                            // Error de sincronización de 100 ms alrededor del cruce por el centro.
                            var mira=new Punteria(paso,6-n,plaza,false);
                            float desfase=.1f*Ruido(reloj);
                            float desvio=pulso?mira.amplitud*Mathf.Sin(Mathf.PI*desfase/mira.semiperiodo):0;
                            var primero=Lanzar(lateral,fuerza,15,new Tiro.Disco{fuera=true},desvio);
                            yo+=primero.Premio;
                            int mascara=primero.mecha<0?15:15^(1<<primero.mecha);
                            var d=Rivales.Elegir(ia,id,paso,mascara,primero.actual,yo-rival,n,plaza,mirador);
                            var segundo=Lanzar(d.lateral,d.fuerza,mascara,primero.actual);
                            rival+=segundo.Premio;
                            int mano=segundo.Mano(primero.Premio);
                            if(mano==0)yo++;
                            if(mano==1)rival++;
                        }
                        if(yo>rival)victorias++;
                        if(yo==rival)empates++;
                        a+=yo;puntos+=rival;
                    }
                    if(k==0)primeraRuta=victorias;
                    else if(!pulso && !plaza && Math.Abs(victorias-primeraRuta)>.10f*muestras)
                        throw new Exception("Diferencia entre rivales superior a diez puntos porcentuales");
                    b+=puntos;ganadas+=victorias;
                    detalle+=$" id{id} {100f*victorias/muestras:F1}% ({(float)puntos/muestras:F1})";
                }
                int total=2*muestras;
                if((plaza || error>=1f) && ganadas>=anterior)throw new Exception("La dificultad retrocede");
                anterior=ganadas;
                if(!pulso && error==1 && paso==4 && (ganadas<(mirador?.18f:plaza?.27f:.32f)*total || ganadas>(mirador?.36f:plaza?.42f:.55f)*total))
                    throw new Exception("Revisar dificultad de la final");
                Debug.Log($"Balance {(pulso?"100ms ":"")}{(mirador?"Mirador":plaza?"Alameda":"Siloé")} {error:F1} paso {paso+1}: gana {100f*ganadas/total:F1}% empata {100f*empates/total:F1}% tantos {(float)a/total:F1}-{(float)b/total:F1} |{detalle}");
            }
        }
        Debug.Log((mirador?"Mirador":plaza?"Alameda":"Siloe")+(pulso?" OK: 4000 duelos con pulso.":" OK: 12000 duelos de cinco rondas, tres precisiones."));
    }
}
