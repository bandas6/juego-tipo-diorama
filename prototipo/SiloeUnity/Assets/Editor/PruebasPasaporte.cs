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
    static void MedirParejas(LigaSiloe perfil){
        var sillas=new int[4];
        var viajes=perfil.pasaporteDomino;
        Ver(viajes.Sellos==0,"perfil anterior a la gira de parejas");
        for(int id=0;id<3;id++){
            for(int jugador=0;jugador<LigaSiloe.Total;jugador++){
                DominoViaje.Sentar(sillas,jugador,id);
                Ver(sillas[0]==jugador && sillas[1]==Pasaporte.Anfitrion(id,jugador),"anfitrión y jugador");
                for(int j=0;j<4;j++){
                    Ver(sillas[j]>=0 && sillas[j]<LigaSiloe.Total,"personaje válido");
                    for(int k=0;k<j;k++)Ver(sillas[j]!=sillas[k],"sin duplicados");
                }
            }
            int ganadas=0,empates=0;
            for(int semilla=1;semilla<=1000;semilla++){
                DominoViaje.Sentar(sillas,semilla%LigaSiloe.Total,id);
                var d=new Domino(semilla,4,0);
                for(int paso=0;d.Estado==Domino.Fin.EnJuego;paso++){
                    Ver(paso<116,"finito");
                    int pos=d.Turno;
                    int i=pos==0?d.Elegir(out bool izq):d.Elegir(out izq,DominoViaje.Nivel(id,pos),sillas[pos]);
                    Ver(i<0?d.RobarOPasar():d.Poner(i,izq),"jugada válida");
                }
                if(d.Ganador==0)ganadas++;
                if(d.Ganador<0)empates++;
            }
            Debug.Log($"Dominó gira · {Pasaporte.Nombres[id]} · IA de referencia {ganadas}/1000 victorias, {empates} empates");
            Ver(ganadas>0 && ganadas+empates<1000,"ambas parejas pueden ganar");
            Ver(!viajes.Mano(id,-1,27) && !viajes.Mano(id,1,30) && viajes.marcas[id]==0,"derrota o empate sin sello ni marca");
            Ver(viajes.Mano(id,0,24) && !viajes.Mano(id,0,28) && !viajes.Mano(id,0,19),"solo un sello");
            Ver(viajes.Sellos==id+1 && viajes.marcas[id]==28 && viajes.jugadas[id]==5 && viajes.triunfos[id]==3,"estadísticas");
        }
        var copia=LigaSiloe.Leer(JsonUtility.ToJson(perfil));
        Ver(copia.pasaporteDomino.Sellos==3 && copia.pasaporteDomino.marcas[2]==28 && copia.pasaporteDomino.destino==2,"persistencia de dominó");
        int errores=0;
        try{viajes.Mano(0,0,169);}catch(ArgumentOutOfRangeException){errores++;}
        try{viajes.Mano(1,2,33);}catch(ArgumentOutOfRangeException){errores++;}
        try{viajes.Registrar(0,6,3);}catch(ArgumentOutOfRangeException){errores++;}
        try{copia.pasaporte.Mano(0,0,0);}catch(ArgumentOutOfRangeException){errores++;}
        Ver(errores==4,"rechazar resultados imposibles");
        Ver(copia.pasaporte.Sellos==3 && copia.pasaporteTejo.Sellos==3,"nueve sellos independientes");
    }
    static void ProbarCanicas(){
        var mauro=new System.Random(82);
        Argolla.TiroMauro(mauro,20,0,1,1,out var seguro);
        Argolla.TiroMauro(mauro,20,5,2,1,out var apuesta);
        Ver(seguro==Argolla.Plan.Hueco && apuesta==Argolla.Plan.Lateral,"Mauro al remontar");
        var previa=LigaSiloe.Leer("{\"negocio\":{\"visitasMauro\":1,\"victoriasMauro\":1}}").negocio;
        Ver(previa.EnRepisa==1 && !previa.RegistrarNorte(false,100,90),"victoria anterior y premio único");
        Ver(!previa.RegistrarNorte(true,2,2) && previa.RegistrarNorte(true,4,3) && previa.EnRepisa==3,"empate y primer triunfo");
        var ensayo=new Canicas(0,true);
        ensayo.Guia(Vector2.down,.16f,out var id,out var corta);
        Ver(id==-1 && corta,"falta fuerza");
        ensayo.Lanzar(Vector2.down,.16f);
        ensayo.Avanzar(3);
        Ver(ensayo.fin && ensayo.quedoCorta && ensayo.contactos==0 && ensayo.tiros==1,"alcance");
        var desvio=new Canicas(0,true);
        desvio.Lanzar(new Vector2(.7f,-1),1);
        desvio.Avanzar(3);
        Ver(desvio.fin && !desvio.quedoCorta && desvio.contactos==0,"distinguir desvío de falta de fuerza");
        var par=new Canicas(0);
        par.Lanzar(Vector2.down,0);
        Ver(!par.rodando,"cancelar");
        for(int i=1;i<8;i++)par.p[i]=new Vector2(90,120);
        par.p[1]=new Vector2(0,50);
        par.p[2]=new Vector2(0,-40);
        for(int i=3;i<8;i++)par.fuera[i]=true;
        Ver(Mathf.Abs(par.Contacto(Vector2.down).y-72)<.01f,"primer contacto");
        par.Lanzar(Vector2.down,1);
        par.Avanzar(3);
        Ver(par.fuera[2] && par.puntos[0]==1 && par.autor[2]==1 && par.contactos>=2 && !par.rodando,"doble choque");
        var cero=new Canicas(0);
        for(int i=0;i<12;i++){
            cero.Lanzar(Vector2.down,.16f);
            cero.Avanzar(3);
        }
        Ver(cero.fin && cero.puntos[0]+cero.puntos[1]==0,"empate sin salidas");
        for(int k=0;k<200;k++){
            var a=new Canicas(0);var b=new Canicas(1);
            var az=new System.Random(k);var bz=new System.Random(k);
            for(int j=0;j<12 && !a.fin;j++){
                a.ApuntarCPU(az);b.ApuntarCPU(bz);
                a.Avanzar(3);
                for(int paso=0;paso<90;paso++)b.Avanzar(1f/30);
                Ver(!a.rodando && !b.rodando && a.puntos[0]==b.puntos[1] && a.puntos[1]==b.puntos[0],"simetría");
                Ver(a.puntos[0]+a.puntos[1]==Array.FindAll(a.fuera,x=>x).Length && !a.fuera[0],"una salida por objetivo");
            }
            Ver(a.fin && b.fin,"límite de tiros");
        }
        Debug.Log("Canicas OK · 400 duelos, contacto, simetría y empate");
    }
    public static void Ejecutar(){
        for(int i=0;i<7;i++)Ver(Cucunuba.Paso(Cucunuba.Centro(i))==i,"puerta");
        Ver(Cucunuba.Paso(8)<0 && Cucunuba.Paso(23)<0,"bordes de la puerta");
        for(int i=0;i<200;i++){
            var a=new Cucunuba(0);var b=new Cucunuba(1);
            var uno=new System.Random(i);var dos=new System.Random(i);
            for(int j=0;j<10;j++){
                a.Cpu(uno);b.Cpu(dos);a.Avanzar(4);
                for(int k=0;k<240 && b.rodando;k++)b.Avanzar(1f/60);
                Ver(!a.rodando && !b.rodando && a.puerta==b.puerta,"tiro de finca");
                a.Siguiente();b.Siguiente();
            }
            Ver(a.Fin && b.Fin && a.puntos[0]==b.puntos[1] && a.puntos[1]==b.puntos[0],"simetría de la finca");
        }
        Debug.Log("Cucunubá OK · 400 partidas y siete puertas");
        ProbarCanicas();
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
        MedirParejas(copia);
        Debug.Log("Pasaporte OK · nueve viajes, dieciséis protagonistas, perfiles previos y sellos");
    }
}
