using System;
using UnityEngine;

public static class PruebasPasaporte {
    static void Ver(bool valido,string caso){if(!valido)throw new Exception("Pasaporte · "+caso);}
    // Idénticas situaciones y semillas por parada. Sirve para detectar saltos
    // en la curva de la CPU. No estima la tasa de victoria de personas.
    static void MedirAnfitriones(){
        var tanda=new TandaSapo();
        for(int reserva=0;reserva<2;reserva++){
            float previoTejo=0,previoSapo=0;
            for(int i=0;i<Pasaporte.Total;i++){
                var azar=new System.Random(8383);
                var mesa=LigaSapo.Mesa(i);
                int titular=Pasaporte.Anfitrion(i,-1);
                int rival=reserva==0?titular:Pasaporte.Anfitrion(i,titular);
                int tejo=0,sapo=0;
                const int muestras=1200,tandas=240;
                for(int k=0;k<muestras;k++){
                    var anterior=k%3==0?new Tiro.Disco{fuera=true}:k%3==1?
                        new Tiro.Disco(new Vector2(.24f,.16f)):new Tiro.Disco(Vector2.zero){dentro=true};
                    int activas=k%4==0?15^(1<<(k/4%4)):15;
                    var d=Rivales.Elegir(azar,rival,Pasaporte.PasoTejo(i),activas,anterior,0,1+k%5,i==1,i==2);
                    Ver(d.blanco==Tiro.Apuntar(d.lateral,d.fuerza),"gesto CPU");
                    var vuelo=Tiro.Vuelo.Crear(new Vector3(0,.58f,-3.1f),d.blanco);
                    var tiro=new Tiro(vuelo,activas,anterior);
                    tiro.Avanzar(4);
                    Ver(tiro.Listo,"tejo en reposo");
                    tejo+=tiro.Premio;
                }
                azar=new System.Random(1786);
                for(int j=0;j<tandas;j++){
                    tanda.Recoger(mesa);
                    for(int n=0;n<6;n++){
                        var destino=Argolla.Rival(azar,rival,70-tanda.Puntos,n<3?1:5,mesa,Pasaporte.Dificultad[i]);
                        tanda.Lanzar(destino);tanda.Avanzar(4);
                        Ver(tanda.Tiempo<3.4f,"argolla en reposo");
                    }
                    sapo+=tanda.Puntos;
                }
                float a=tejo/(float)muestras,b=sapo/(float)tandas;
                Debug.Log($"Pasaporte CPU · {Pasaporte.Nombres[i]} rival {rival} · tejo {a:F2} por tiro · sapo {b:F2} por tanda");
                Ver(a>previoTejo && b>previoSapo,"progresión de anfitriones "+i+" rival "+rival);
                previoTejo=a;previoSapo=b;
            }
        }
    }
    public static void Ejecutar(){
        MedirAnfitriones();
        var liga=LigaSiloe.Leer("{\"experiencia\":99,\"copas\":1}");
        var libreta=liga.pasaporte;
        Ver(libreta.Sellos==0 && liga.experiencia==99 && liga.copas==1,"perfil previo");
        for(int i=0;i<Pasaporte.Total;i++){
            var archivo=Resources.Load<TextAsset>(Pasaporte.Mallas[i]);
            Ver(archivo && archivo.bytes.Length>50000,"escenario");
            Mesh m=Cali.Leer(archivo.bytes);
            Ver(m.vertexCount<100000 && m.bounds.size.x>5,"malla");
            UnityEngine.Object.DestroyImmediate(m);Resources.UnloadAsset(archivo);
            archivo=Resources.Load<TextAsset>(Pasaporte.Canchas[i]);
            Ver(archivo && archivo.bytes.Length>50000,"cancha");
            m=Cali.Leer(archivo.bytes);
            Ver(m.vertexCount<65536 && m.bounds.size.x>5,"malla tejo");
            UnityEngine.Object.DestroyImmediate(m);Resources.UnloadAsset(archivo);
            Ver(liga.pasaporteTejo.Registrar(i,9,6) && !liga.pasaporteTejo.Registrar(i,15,15),"tejo por separado");
            for(int jugador=0;jugador<LigaSiloe.Total;jugador++){
                int rival=Pasaporte.Anfitrion(i,jugador);
                Ver(rival>=0 && rival<LigaSiloe.Total && rival!=jugador,"anfitrión distinto");
            }
            Ver(!libreta.Registrar(i,50,50) && !libreta.Registrar(i,60,80),"empate y derrota");
            Ver(libreta.Sellos==i && libreta.marcas[i]==60,"récord");
            Ver(libreta.Registrar(i,100,90) && !libreta.Registrar(i,90,10),"sello una vez");
            Ver(libreta.Sellos==i+1 && libreta.triunfos[i]==2 && libreta.marcas[i]==100,"actualización");
        }
        var copia=LigaSiloe.Leer(JsonUtility.ToJson(liga));
        Ver(copia.copas==1 && copia.pasaporte.Sellos==3 && copia.pasaporte.destino==2,"persistencia");
        Ver(copia.pasaporteTejo.Sellos==3 && copia.pasaporteTejo.marcas[0]==15 && copia.pasaporte.marcas[0]==100,"marcas separadas");
        bool invalida=false;
        try{copia.pasaporteTejo.Registrar(0,46,0);}catch(ArgumentOutOfRangeException){invalida=true;}
        Ver(invalida,"máximo de tejo");
        var corrupta=LigaSiloe.Leer("{\"pasaporte\":{\"destino\":-1,\"triunfos\":[33,-9],\"marcas\":[9999],\"jugadas\":[0]}}").pasaporte;
        Ver(corrupta.destino==0 && corrupta.Sellos==0 && corrupta.marcas[0]<=480,"límites");
        Debug.Log("Pasaporte OK · seis escenarios, dieciséis protagonistas, perfiles previos y sellos");
    }
}
