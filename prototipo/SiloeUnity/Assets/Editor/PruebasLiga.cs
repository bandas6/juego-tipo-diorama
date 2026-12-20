using UnityEngine;
using System;

public static class PruebasLiga {
    static void Exigir(bool ok,string caso){
        if(!ok)throw new Exception("El Rey de Siloé: "+caso);
    }
    static void ProbarTerraza(){
        var l=LigaSiloe.Leer("{\"copas\":1}");
        Exigir(!l.Abierta(2),"mirador cerrado");
        bool impidio=false;
        try{l.Finalizar(0,true,5,1,2);}catch(InvalidOperationException){impidio=true;}
        Exigir(impidio,"no jugar una copa bloqueada");
        for(int i=0;i<5;i++)l.Finalizar(1,true,6,3,1);
        Exigir(l.Abierta(2) && l.Ganados==5,"apertura del mirador");
        l.ultimaZona=2;
        int[] puntos=new int[5];
        var rng=new System.Random(723);
        for(int paso=0;paso<5;paso++){
            int rival=LigaSiloe.Oponente(0,paso,2);
            Exigir(!l.Disponible(rival) && rival==11+paso,"orden y bloqueo");
            l.Actual(0,2).Registrar(6,3,1);
            l=LigaSiloe.Leer(JsonUtility.ToJson(l));
            Exigir(l.ultimaZona==2 && l.Actual(0,2).propio==6 && l.Actual(0,0).rondas==0,"marcador separado");
            l.Finalizar(0,true,6,9,2);
            l.Finalizar(0,true,6,6,2);
            Exigir(l.Actual(0,2).victorias==paso && !l.Disponible(rival),"revancha");
            var ganado=l.Finalizar(0,true,9,6,2);
            Exigir(ganado.nuevoJugador && l.Disponible(rival) && ganado.copa==(paso==4),"desbloquear");
            Exigir(l.Historial(0,rival,2).ganados==1 && !l.Historial(0,rival,1).Jugado,"historial");
            for(int i=0;i<1200;i++){
                var otro=i%3==0?new Tiro.Disco{fuera=true}:i%3==1?new Tiro.Disco(new Vector2(.21f,.14f)):new Tiro.Disco(Vector2.zero){dentro=true};
                int mascara=15^(1<<(i%4));
                var d=Rivales.Elegir(rng,rival,paso,mascara,otro,0,1+i%5,false,true);
                var tiro=new Tiro(Tiro.Vuelo.Crear(new Vector3(0,.58f,-3.1f),d.blanco),mascara,otro);
                tiro.Avanzar(4);
                puntos[paso]+=tiro.Premio;
            }
        }
        Debug.Log("Mirador puntos por 1200 tiros "+string.Join("/",puntos));
        for(int p=1;p<5;p++)Exigir(puntos[p]>puntos[p-1],"precisión del mirador");
        l=LigaSiloe.Leer(JsonUtility.ToJson(l));
        Exigir(!l.Finalizar(0,true,6,3,2).nuevoJugador,"no repetir un premio al defender la copa");
        Exigir(l.Campeon(0,2) && l.copasTerraza==1 && l.Ganados==10 && l.Actual(0,2).victorias==1,"premio permanente");
        for(int i=0;i<LigaSiloe.Total;i++){
            int usados=1<<i;
            for(int p=0;p<5;p++){
                int bit=1<<LigaSiloe.Oponente(i,p,2);
                Exigir((usados&bit)==0,"suplentes");
                usados|=bit;
            }
        }
    }
    static void Interrumpir(){
        var azar=new System.Random(865);
        var origen=new Vector3(0,.58f,-3.1f);
        int n=0,papeles=0,fuera=0;
        for(int i=0;i<300;i++){
            var ruta=new LigaSiloe.Ruta();
            var p=Tiro.Apuntar(azar.Next(-140,141),azar.Next(18,101)*.01f);
            var t=new Tiro(Tiro.Vuelo.Crear(origen,p),15,new Tiro.Disco{fuera=true});
            t.Avanzar(6);
            ruta.GuardarSalida(t,p,azar);
            int siguiente=ruta.AzarRival().Next();
            ruta=JsonUtility.FromJson<LigaSiloe.Ruta>(JsonUtility.ToJson(ruta));
            ruta.RevisarSalida();
            var r=ruta.Reconstruir();
            Exigir(r!=null && r.mecha==t.mecha && r.actual.fuera==t.actual.fuera &&
                r.actual.dentro==t.actual.dentro && r.actual.p==t.actual.p && r.Premio==t.Premio &&
                r.actual.altura==t.actual.altura && r.actual.v==t.actual.v,"reconstrucción del primer tiro");
            Exigir(ruta.AzarRival().Next()==siguiente,"mismo azar rival");
            if(t.mecha>=0)papeles++;
            if(t.actual.fuera)fuera++;
            ruta.Registrar(0,0,5);
            Exigir(!ruta.FaltaRival,"se borra al anotar");
            n++;
        }
        var mal=LigaSiloe.Leer("{\"rutas\":[{\"victorias\":3,\"rondas\":1,\"propio\":6,\"historial\":1,\"salida\":[2143289344,0,0,0,0,5,6,-1,0]}]}").Actual(0,0);
        Exigir(mal.victorias==3 && mal.propio==6 && !mal.FaltaRival,"aislar vuelo inválido");
        Exigir(papeles>0 && fuera>0,"cobertura");
        Debug.Log($"Reanudar tejo OK · {n} vuelos, {papeles} mechas y {fuera} fuera de la caja");
    }
    public static void Ejecutar(){
        Interrumpir();
        ProbarTerraza();
        // La versión anterior tenía seis rutas por mapa. Conservar las dos partidas.
        var legado=LigaSiloe.Leer("{\"copas\":1,\"rutas\":[{},{},{},{},{},{\"victorias\":2,\"rondas\":1,\"propio\":9}],\"plaza\":[{},{\"victorias\":3,\"rondas\":1,\"propio\":9},{},{},{},{}]}");
        Exigir(legado.Ganados==3 && legado.Disponible(6) && legado.Disponible(8) && legado.Disponible(9)
            && !legado.Disponible(10) && !legado.Disponible(7),"desbloqueo retroactivo");
        Exigir(legado.rutas[5].propio==9 && legado.plaza[1].propio==9 && legado.rutas[5].victorias==2,"migrar marcadores");
        legado.Finalizar(6,true,9,0,true);
        Exigir(legado.Ganados==3 && legado.plaza[1].rondas==1,"el nuevo personaje conserva la otra ruta");
        int oponente=LigaSiloe.Oponente(1,0,true);
        var duelo=LigaSiloe.Leer("{\"copas\":1}");
        duelo.Finalizar(1,false,0,8);
        Exigir(!duelo.Historial(1,oponente,true).Jugado,"amistoso");
        duelo.Finalizar(1,true,0,4,true);
        duelo.Finalizar(1,true,3,6,true);
        duelo=LigaSiloe.Leer(JsonUtility.ToJson(duelo));
        Exigir(duelo.Historial(1,oponente,true).racha==-2 && !duelo.Historial(0,oponente,true).Jugado
            && !duelo.Historial(1,oponente,false).Jugado,"racha por pareja y zona");
        duelo.Finalizar(1,true,5,5,true);
        Exigir(duelo.Historial(1,oponente,true).racha==0,"empate corta racha");
        duelo.Finalizar(1,true,6,3,true);
        var cruce=duelo.Historial(1,oponente,true);
        Exigir(cruce.racha==1 && cruce.ganados==1 && cruce.perdidos==2 && cruce.empates==1,"revancha");
        var progreso=LigaSiloe.Leer("{\"copas\":1}");
        for(int i=0;i<5;i++){
            int invitado=LigaSiloe.Invitado(i);
            progreso.Finalizar(1,false,12,0);
            progreso.Finalizar(1,true,2,2,true);
            progreso.Finalizar(1,true,1,3,true);
            Exigir(!progreso.Disponible(invitado),"no desbloquear por empate, derrota ni duelo libre");
            var victoria=progreso.Finalizar(1,true,12,2,true);
            progreso=LigaSiloe.Leer(JsonUtility.ToJson(progreso));
            Exigir(victoria.nuevoJugador && progreso.Disponible(invitado) && progreso.Ganados==i+1,"ganar y recargar");
        }
        Exigir(!progreso.Finalizar(1,true,9,0,true).nuevoJugador,"evitar repetir el premio");
        foreach(bool plaza in new[]{false,true})for(int j=6;j<11;j++){
            int vistos=1<<j;
            for(int i=0;i<5;i++){
                int r=LigaSiloe.Oponente(j,i,plaza);
                Exigir((vistos&(1<<r))==0,"duplicado o duelo contra sí mismo");
                vistos|=1<<r;
                progreso.Finalizar(j,true,10,6,plaza);
            }
            progreso=LigaSiloe.Leer(JsonUtility.ToJson(progreso));
            Exigir(progreso.Campeon(j,plaza),"campeón invitado");
        }
        Debug.Log("Elenco OK: diez premios, dieciséis personajes, conservación de perfiles y suplentes");
        var viejo=LigaSiloe.Leer("{\"experiencia\":101,\"copas\":1,\"campeones\":4,\"acabado\":3}");
        Exigir(viejo.AlamedaAbierta && viejo.Campeon(2) && viejo.acabado==3 && viejo.plaza[2].rondas==0,"migración");
        Exigir(!LigaSiloe.Leer("").AlamedaAbierta,"bloqueo inicial");
        for(int j=0;j<6;j++){
            viejo.rutas[j].Registrar(3,0,2);
            int rivales=1<<j;
            for(int i=0;i<5;i++){
                int rival=LigaSiloe.Oponente(j,i,true);
                Exigir((rivales&(1<<rival))==0 && (i!=0 || rival==6) && (i!=4 || rival==7),"ruta de Alameda");
                rivales|=1<<rival;
                viejo.plaza[j].Registrar(1,0,3);
                viejo=LigaSiloe.Leer(JsonUtility.ToJson(viejo));
                Exigir(viejo.plaza[j].propio==1 && viejo.rutas[j].propio==3,"dos marcadores");
                viejo.Finalizar(j,true,3,4,true);
                Exigir(viejo.plaza[j].victorias==i,"reintento en Alameda");
                Exigir(viejo.Finalizar(j,true,7,4,true).copa==(i==4),"final de Alameda");
            }
            Exigir(viejo.copas==1 && viejo.copasPlaza==j+1 && viejo.Campeon(j,true),"copas independientes");
        }
        Debug.Log("Alameda OK: 6 rutas, reanudación, migración y premios");
        var semilla=new System.Random(413);
        var disco=new Tiro.Disco(new Vector2(.23f,0));
        for(int id=0;id<Tejo.Nombres.Length;id++){
            Exigir(Rivales.Muneca(id,0)==Vector3.zero && Rivales.Muneca(id,1)==Vector3.zero,"gesto al soltar");
            Exigir(Rivales.Muneca(id,.33f).magnitude>0 && Rivales.Ritmo[id]>.5f,"preparación");
            Exigir(Rivales.Elegir(semilla,id,4,15,disco,6,1).plan==Rivales.Plan.Monona,"necesita nueve");
            Exigir(Rivales.Elegir(semilla,id,4,15,disco,3,1).plan==Rivales.Plan.Centro,"necesita seis");
        }
        for(int i=0;i<100;i++){
            Exigir(Rivales.Elegir(semilla,3,1,15,new Tiro.Disco(new Vector2(.27f,0)),2,1).plan==Rivales.Plan.Mecha,"remontar con mecha");
            Exigir(Rivales.Elegir(semilla,3,1,7,disco,0,3).plan!=Rivales.Plan.Choque,"mecha contra el Mono");
            Exigir(Rivales.Elegir(semilla,4,1,7,disco,0,3).plan!=Rivales.Plan.Mano,"mano ya perdida");
        }
        var liga=LigaSiloe.Leer("");
        Exigir(liga.Acabados==1 && liga.Nivel==1,"perfil inicial");
        for(int jugador=0;jugador<6;jugador++){
            int vistos=1<<jugador;
            for(int paso=0;paso<5;paso++){
                int rival=LigaSiloe.Oponente(jugador,paso);
                Exigir((vistos&(1<<rival))==0,"rival repetido");
                vistos|=1<<rival;
                var ruta=liga.rutas[jugador];
                ruta.Registrar(9,3,0);ruta.Registrar(10,3,3);
                liga=LigaSiloe.Leer(JsonUtility.ToJson(liga));
                ruta=liga.rutas[jugador];
                Exigir(ruta.rondas==2 && ruta.propio==10 && ruta.contrario==3 && ruta.Categoria(1)==3,"reanudación");
                liga.Finalizar(jugador,false,42,0);
                Exigir(ruta.rondas==2 && ruta.victorias==paso,"aislar duelo libre");
                liga.Finalizar(jugador,true,11,11);
                liga.Finalizar(jugador,true,3,12);
                Exigir(ruta.rondas==0 && ruta.victorias==paso,"empate y derrota");
                int xp=liga.experiencia;
                var premio=liga.Finalizar(jugador,true,18,9);
                Exigir(liga.experiencia==xp+premio.xp && premio.copa==(paso==4),"premio");
                Exigir(ruta.victorias==(paso+1)%5,"avance");
                liga=LigaSiloe.Leer(JsonUtility.ToJson(liga));
            }
            Exigir(vistos==63 && liga.Campeon(jugador) && liga.copas==jugador+1,"colección");
        }
        Exigir(liga.Acabados==4 && liga.campeones==63,"desbloqueos");
        liga.rutas[3].rondas=4;liga.rutas[3].propio=35;
        liga=LigaSiloe.Leer(JsonUtility.ToJson(liga));
        Exigir(liga.rutas[3].rondas==0 && liga.copas==6,"reparar solo ruta inválida");
        var azar=new System.Random(3117);
        int[] totales=new int[5];
        var vacio=new Tiro.Disco{fuera=true};
        for(int nivel=0;nivel<5;nivel++)for(int id=0;id<6;id++){
            int suma=0;
            for(int i=0;i<400;i++){
                var otro=i%3==0?vacio:i%3==1?new Tiro.Disco(new Vector2(.24f,.16f)):new Tiro.Disco(Vector2.zero){dentro=true};
                int mascara=15^(1<<(i%4));
                var d=Rivales.Elegir(azar,id,nivel,mascara,otro,0,4);
                Exigir(d.blanco==Tiro.Apuntar(d.lateral,d.fuerza) && d.fuerza>=.12 && d.fuerza<=1,"mismo control");
                Exigir(!otro.dentro || d.plan==Rivales.Plan.Mecha,"bocín ocupado");
                var tiro=new Tiro(Tiro.Vuelo.Crear(new Vector3(0,.58f,-3.1f),d.blanco),mascara,otro);
                tiro.Avanzar(4);
                Exigir(tiro.Listo && tiro.mecha!=i%4,"física y mechas activas");
                suma+=tiro.Premio;
            }
            totales[nivel]+=suma;
            Debug.Log($"IA paso {nivel+1} rival {id} puntos por tiro {suma/400f:F2}");
        }
        for(int i=1;i<5;i++)Exigir(totales[i]>totales[i-1],"progresión "+i);
        Debug.Log("Siloe OK: 12000 tiros de IA, progreso por etapa "+string.Join("/",totales)+", 6 copas, guardado, revancha y acabados");
    }
}
