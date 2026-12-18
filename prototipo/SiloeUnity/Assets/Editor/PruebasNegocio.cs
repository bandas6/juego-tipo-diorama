using System;
using UnityEngine;
public static class PruebasNegocio {
    static void Ver(bool ok,string caso){if(!ok)throw new Exception("Mi negocio · "+caso);}
    public static void Ejecutar(){
        var limite=new Negocio{monedas=Negocio.Maximo-3,reputacion=Negocio.Maximo-1};
        var parcial=limite.Completar(0,1,true,5,true);
        Ver(parcial.bruto==80 && parcial.monedas==3 && parcial.rep==1 && limite.monedas==Negocio.Maximo &&
            limite.reputacion==Negocio.Maximo && limite.Completar(1,0,false,6).monedas==0,"abono limitado al saldo disponible");
        var anterior=LigaSiloe.Leer("{\"experiencia\":170,\"copas\":1,\"copasPlaza\":1}");
        var n=anterior.negocio;
        Ver(n.bebida==0 && n.mesa==0 && n.monedas==60 && n.reputacion==10 && anterior.experiencia==170,"migración");
        n.monedas=9;
        Ver(LigaSiloe.Leer(JsonUtility.ToJson(anterior)).negocio.monedas==9,"migración sin repetir bonos");
        n=LigaSiloe.Leer("").negocio;
        Ver(!n.Ampliar(1) && !n.Ampliar(2) && !n.Ampliar(0),"sin saldo");
        var a=n.Completar(0,-1,false,2);
        var b=n.Completar(0,1,false,2);
        var c=n.Completar(0,1,false,2);
        Ver(a.hoy && !b.hoy && !a.primera && b.primera && !c.primera && c.xp==0,"bonos únicos");
        Ver(n.monedas==75 && n.reputacion==7 && !n.Ampliar(2),"costo y orden");
        Ver(n.Ampliar(1) && !n.Ampliar(1) && n.monedas==0,"compra única");
        Ver(!n.Completar(0,1,false,1).hoy && n.Completar(0,0,false,3).hoy,"cambio de día");
        for(int j=1;j<3;j++)Ver(n.Completar(j,1,false,3).xp==18,"XP");
        Ver(n.triunfos==7 && n.diarias==7,"tres actividades");
        var billar=n.Completar(3,1,false,3);
        n.Validar();
        Ver(billar.xp==18 && billar.primera && n.triunfos==15 && n.diarias==15 && !n.Completar(3,1,false,3).hoy,"bono de billar");
        var carrera=n.Completar(4,1,false,3);
        n.Validar();
        Ver(carrera.xp==18 && n.triunfos==31 && n.diarias==31,"bono de parqués");
        n.monedas=250;
        n.reputacion=Negocio.Requisito(2)-1;
        Ver(!n.Ampliar(2),"fama insuficiente");
        n.Completar(1,-1,false,3);
        Ver(n.Disponible(2),"ampliar con fama exacta");
        for(int i=0;i<6;i++)n.Completar(1,1,true,4);
        int antes=n.monedas;
        Ver(n.Ampliar(2) && n.monedas==antes-220 && !n.Ampliar(3),"último local");
        n.letrero=5;n.ambiente=2;n.mesa=1;n.bebida=2;
        anterior.negocio=n;
        var copia=LigaSiloe.Leer(JsonUtility.ToJson(anterior)).negocio;
        Ver(copia.bebida==2 && copia.mesa==1 && copia.etapa==2 && copia.letrero==5 && copia.ambiente==2 && copia.monedas==n.monedas,"persistencia");
        var roto=LigaSiloe.Leer("{\"negocio\":{\"monedas\":-20,\"etapa\":15,\"letrero\":98,\"ambiente\":99,\"mesa\":-5,\"bebida\":9}}").negocio;
        Ver(roto.bebida==0 && roto.mesa==0 && roto.etapa==0 && roto.monedas==0 && roto.ambiente==0 && roto.letrero==0,"límites");
        foreach(string json in new[]{JsonUtility.ToJson(anterior),JsonUtility.ToJson(LigaSapo.Leer(""))}){
            const string rotoJSON="{\"rutas\":[";
            Ver(Respaldo.Elegir(json,"","",out var ok)==Respaldo.Origen.Principal && ok==json,"leer original");
            Ver(Respaldo.Elegir(rotoJSON,json,"",out ok)==Respaldo.Origen.Copia && ok==json,"recuperar la última copia");
            Ver(Respaldo.Elegir("{}",rotoJSON,json,out ok)==Respaldo.Origen.Anterior && ok==json,"generación anterior");
            Ver(Respaldo.Elegir("","","",out ok)==Respaldo.Origen.Vacio,"apertura inicial");
        }
        Semana();
        CruceDeLigas();
        Debug.Log("Mi negocio OK · guardado, migración, bonos, calendario y ampliaciones");
    }
    static void CruceDeLigas(){
        var liga=LigaSiloe.Leer("");
        var sapo=LigaSapo.Leer("");
        int id=0;
        for(int z=0;z<3;z++){
            for(int i=0;i<5;i++){
                // Alternar juegos y volver a cargar todo el perfil entre manos.
                var ruta=liga.Actual(id,z);
                ruta.Registrar(9,0,0);
                var mesa=liga.dominos.Actual(id,z);
                int reparto=mesa.Repartir(18+z*5+i);
                var rana=sapo.Actual(id,z);
                Ver(!rana.Registrar(40,10),"sapo en juego");
                liga=LigaSiloe.Leer(JsonUtility.ToJson(liga));
                sapo=LigaSapo.Leer(JsonUtility.ToJson(sapo));
                Ver(liga.Actual(id,z).propio==9 && liga.Actual(id,z).victorias==i,"tejo en juego");
                Ver(liga.dominos.Actual(id,z).Repartir(120)==reparto,"reparto guardado");
                Ver(sapo.Actual(id,z).propio==40 && sapo.Actual(id,z).victorias==i,"sapo guardado");
                Ver(liga.dominos.Actual(id,z).Cerrar(0)==LigaDomino.Ruta.Resultado.Sigue,"primera mano");
                bool final=i==4;
                Ver(liga.Finalizar(id,true,18,6,z).copa==final,"copa de tejo");
                liga.negocio.Completar(0,1,final,5+z*7);
                for(int j=2;j<=LigaSapo.Rondas(i);j++){
                    bool copa=sapo.Actual(id,z).Registrar(40*j,10*j);
                    Ver(copa==(final && j==LigaSapo.Rondas(i)),"copa de sapo");
                }
                liga.negocio.Completar(1,1,final,6+z*7);
                liga=LigaSiloe.Leer(JsonUtility.ToJson(liga));
                Ver(liga.dominos.Actual(id,z).nuestro==1,"mano en curso tras cobrar las dos copas");
                var resultado=liga.dominos.Actual(id,z).Cerrar(0);
                Ver(resultado==(final?LigaDomino.Ruta.Resultado.Copa:LigaDomino.Ruta.Resultado.Victoria),"copa por parejas");
                liga.negocio.Completar(2,1,final,7+z*7);
            }
            liga.negocio.Completar(3,0,false,7+z*7);
            liga.negocio.Completar(4,1,false,8+z*7);
            Ver(liga.negocio.Equipar(z+1),"cometa de la semana");
            liga.dominos.pano=z+1;
            var previa=liga.negocio.monedas;
            liga=LigaSiloe.Leer(JsonUtility.ToJson(liga));
            sapo=LigaSapo.Leer(JsonUtility.ToJson(sapo));
            Ver(liga.negocio.monedas==previa && liga.negocio.cometa==z+1 && liga.dominos.pano==z+1,"cometa y paño independientes");
            for(int k=0;k<=z;k++)Ver(liga.Copas(k)==1 && sapo.Copas(k)==1 && liga.dominos.Copas(k)==1,"nueve copas");
            id=2+z;
        }
        Ver(liga.Ganados==10 && liga.negocio.semanasCompletas==3,"invitados y semanas");
        Debug.Log("Ligas cruzadas OK · 45 duelos, 9 copas, 3 semanas y 3 personajes");
    }
    static void Semana(){
        var anterior=LigaSiloe.Leer("{\"negocio\":{\"dia\":5,\"diarias\":3}}").negocio;
        Ver(anterior.DiaSemana==0 && anterior.DiasJugados==1 && anterior.juegosSemana==3,"lunes y migración del día");
        var n=new Negocio();
        var r=new ResumenSiloe();
        r.Anotar(6,false);
        Ver(!r.Mecha,"el bocín sin mecha no da premio diario");
        r.Anotar(9,false);
        var a=n.Completar(0,-1,false,5,r.Mecha);
        Ver(a.mecha && a.monedas==25 && !n.Completar(0,-1,false,5,true).mecha,"una moñona por día");
        r.Reiniciar();r.Restaurar(2);
        Ver(r.Mecha && !n.Completar(1,0,false,5,true).mecha,"mecha restaurada, sapo sin bono de tejo");
        for(int i=2;i<5;i++)n.Completar(i,1,false,5);
        Ver(!n.VueltaLista && n.juegosSemana==31 && n.DiasJugados==1,"faltan dos días");
        n.Completar(4,1,false,7);
        Ver(!n.mechaDiaria && !n.Completar(0,-1,false,6,true).mecha && n.DiasJugados==2,"reloj hacia atrás");
        var b=n.Completar(0,0,false,11,true);
        Ver(b.mecha && b.vuelta && b.monedas==69 && n.semanasCompletas==1 && n.DiaSemana==6,"doble bono el domingo");
        var l=LigaSiloe.Leer("");l.negocio=n;
        n=LigaSiloe.Leer(JsonUtility.ToJson(l)).negocio;
        Ver(n.VueltaLista && n.semanasCompletas==1 && n.mechaDiaria && n.Completar(0,0,false,11,true).monedas==14,"persistencia y sin doble pago");
        n.NuevoDia(12);
        Ver(n.DiaSemana==0 && n.diasSemana==0 && n.juegosSemana==0 && !n.mechaDiaria && n.semanasCompletas==1,"renovación el lunes");
        for(int i=0;i<5;i++)Ver(n.Completar(i,1,false,12+i).vuelta==(i==4),"último juego activa meta");
        Ver(n.semanasCompletas==2 && !n.Completar(0,1,false,18).vuelta,"una vez por vuelta");
        Ver(n.Equipar(2) && !n.Equipar(3) && !n.Equipar(-1) && n.cometa==2,"solo cometas ganadas");
        l.negocio=n;
        Ver(LigaSiloe.Leer(JsonUtility.ToJson(l)).negocio.cometa==2,"guardar cometa");
        n.cometa=3;n.Validar();
        Ver(n.cometa==0 && n.semanasCompletas==2,"cometa no ganada");
        for(int i=1;i<=3;i++){
            var m=PiezasPatio.Pieza(new[]{"","CometaTricolor","CometaMariposa","CometaGuacamaya"}[i]);
            Ver(m.vertexCount>100 && m.vertexCount<=2300 && m.bounds.max.y>5 && m.bounds.min.x>=2,"malla de cometa "+i);
            UnityEngine.Object.DestroyImmediate(m);
        }
        var fecha=new DateTime(2020,1,1);
        for(int i=0;i<36525;i++){
            n.NuevoDia(100+i);
            if(100+i<=36525)Ver((int)fecha.AddDays(100+i).DayOfWeek==(n.DiaSemana+1)%7,"calendario");
        }
        Debug.Log("Calendario OK · días, semanas, migración, reloj atrasado, premios y reanudación");
    }
}
