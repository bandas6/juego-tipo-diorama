using System;
using UnityEngine;
public static class PruebasNegocio {
    static void Ver(bool ok,string caso){if(!ok)throw new Exception("Mi negocio · "+caso);}
    public static void Ejecutar(){
        var anterior=LigaSiloe.Leer("{\"experiencia\":170,\"copas\":1,\"copasPlaza\":1}");
        var n=anterior.negocio;
        Ver(n.monedas==60 && n.reputacion==10 && anterior.experiencia==170,"migración");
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
        n.letrero=5;n.ambiente=2;
        anterior.negocio=n;
        var copia=LigaSiloe.Leer(JsonUtility.ToJson(anterior)).negocio;
        Ver(copia.etapa==2 && copia.letrero==5 && copia.ambiente==2 && copia.monedas==n.monedas,"persistencia");
        var roto=LigaSiloe.Leer("{\"negocio\":{\"monedas\":-20,\"etapa\":15,\"letrero\":98,\"ambiente\":99}}").negocio;
        Ver(roto.etapa==0 && roto.monedas==0 && roto.ambiente==0 && roto.letrero==0,"límites");
        foreach(string json in new[]{JsonUtility.ToJson(anterior),JsonUtility.ToJson(LigaSapo.Leer(""))}){
            const string rotoJSON="{\"rutas\":[";
            Ver(Respaldo.Elegir(json,"","",out var ok)==Respaldo.Origen.Principal && ok==json,"leer original");
            Ver(Respaldo.Elegir(rotoJSON,json,"",out ok)==Respaldo.Origen.Copia && ok==json,"recuperar la última copia");
            Ver(Respaldo.Elegir("{}",rotoJSON,json,out ok)==Respaldo.Origen.Anterior && ok==json,"generación anterior");
            Ver(Respaldo.Elegir("","","",out ok)==Respaldo.Origen.Vacio,"apertura inicial");
        }
        Debug.Log("Mi negocio OK · guardado, migración, bonos, calendario y ampliaciones");
    }
}
