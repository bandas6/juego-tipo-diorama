using System;
using UnityEngine;

public static class PruebasPasaporte {
    static void Ver(bool valido,string caso){if(!valido)throw new Exception("Pasaporte · "+caso);}
    public static void Ejecutar(){
        var liga=LigaSiloe.Leer("{\"experiencia\":99,\"copas\":1}");
        var libreta=liga.pasaporte;
        Ver(libreta.Sellos==0 && liga.experiencia==99 && liga.copas==1,"perfil previo");
        for(int i=0;i<Pasaporte.Total;i++){
            var archivo=Resources.Load<TextAsset>(Pasaporte.Mallas[i]);
            Ver(archivo && archivo.bytes.Length>50000,"escenario");
            Mesh m=Cali.Leer(archivo.bytes);
            Ver(m.vertexCount<100000 && m.bounds.size.x>5,"malla");
            UnityEngine.Object.DestroyImmediate(m);Resources.UnloadAsset(archivo);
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
        var corrupta=LigaSiloe.Leer("{\"pasaporte\":{\"destino\":-1,\"triunfos\":[33,-9],\"marcas\":[9999],\"jugadas\":[0]}}").pasaporte;
        Ver(corrupta.destino==0 && corrupta.Sellos==0 && corrupta.marcas[0]<=480,"límites");
        Debug.Log("Pasaporte OK · tres escenarios, dieciséis protagonistas, perfiles previos y sellos");
    }
}
