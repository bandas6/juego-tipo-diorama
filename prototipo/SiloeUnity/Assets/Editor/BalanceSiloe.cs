using UnityEngine;
using System;

// Repetir las mismas manos del jugador en cada puesto, con azar separado del rival.
public static class BalanceSiloe {
    const float aspecto=720f/1538;
    static readonly Quaternion rotacion=Quaternion.LookRotation(new Vector3(0,-1.11f,4.65f));
    static readonly float tangente=Mathf.Tan(Mathf.Atan(.45f/aspecto)-14*Mathf.Deg2Rad);
    static Tiro Lanzar(float lateral,float fuerza,int activas,Tiro.Disco previo){
        float z=Mathf.Min(1.75f,1.1f/tangente);
        var inicio=new Vector3(0,1.58f,-4.65f)+rotacion*new Vector3(-lateral*.00128f*aspecto*tangente*z,(-.37f-.142f*fuerza)*tangente*z,z);
        var tiro=new Tiro(Tiro.Vuelo.Crear(inicio,Tiro.Apuntar(lateral,fuerza)),activas,previo);
        tiro.Avanzar(4);
        if(!tiro.Listo)throw new Exception("Tiro sin resolver");
        return tiro;
    }
    static float Ruido(System.Random rng){
        return (float)(rng.NextDouble()+rng.NextDouble()+rng.NextDouble()-1.5)*2;
    }
    public static void Medir(){
        Torneo(false);
        Torneo(true);
    }
    static void Torneo(bool plaza){
        const int muestras=400;
        foreach(float error in new[]{1.6f,1f,.60f}){
            int anterior=int.MaxValue;
            for(int paso=0;paso<5;paso++){
                int ganadas=0,empates=0,a=0,b=0;
                int primeraRuta=0;
                string detalle="";
                for(int k=0;k<2;k++){
                    // Siloé alterna dos rivales. En Alameda repetir con otra secuencia de lanzamientos.
                    int id=LigaSiloe.Oponente(k==0?0:2,paso,plaza);
                    var ia=new System.Random(3945+(plaza?k:0));
                    var humano=new System.Random(1108+(plaza?k:0));
                    int victorias=0,puntos=0;
                    for(int j=0;j<muestras;j++){
                        int yo=0,rival=0;
                        for(int n=5;n>0;n--){
                            float lateral=Ruido(humano)*32*error;
                            float fuerza=Mathf.Clamp(.68f+Ruido(humano)*.08f*error,.12f,1);
                            var primero=Lanzar(lateral,fuerza,15,new Tiro.Disco{fuera=true});
                            yo+=primero.Premio;
                            int mascara=primero.mecha<0?15:15^(1<<primero.mecha);
                            var d=Rivales.Elegir(ia,id,paso,mascara,primero.actual,yo-rival,n,plaza);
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
                    else if(!plaza && Math.Abs(victorias-primeraRuta)>.10f*muestras)
                        throw new Exception("Diferencia entre rivales superior a diez puntos porcentuales");
                    b+=puntos;ganadas+=victorias;
                    detalle+=$" id{id} {100f*victorias/muestras:F1}% ({(float)puntos/muestras:F1})";
                }
                int total=2*muestras;
                if((plaza || error>=1f) && ganadas>=anterior)throw new Exception("La dificultad retrocede");
                anterior=ganadas;
                if(error==1 && paso==4 && (ganadas<(plaza?.27f:.32f)*total || ganadas>(plaza?.42f:.55f)*total))
                    throw new Exception("Revisar dificultad de la final");
                Debug.Log($"Balance {(plaza?"Alameda":"Siloé")} {error:F1} paso {paso+1}: gana {100f*ganadas/total:F1}% empata {100f*empates/total:F1}% tantos {(float)a/total:F1}-{(float)b/total:F1} |{detalle}");
            }
        }
        Debug.Log((plaza?"Alameda":"Siloe")+" OK: 12000 duelos de cinco rondas, tres precisiones.");
    }
}
