using UnityEngine;
using System;

public static class PruebasLigaSapo {
    static void Exigir(bool ok,string caso){
        if(!ok)throw new InvalidOperationException("Liga de sapo · "+caso);
    }
    static LigaSapo Recargar(LigaSapo liga)=>LigaSapo.Leer(JsonUtility.ToJson(liga));
    public static void Ejecutar(){
        var viejas=new string[33];
        for(int i=0;i<viejas.Length;i++)viejas[i]="{}";
        viejas[0]=viejas[11]="{\"copas\":1}";
        viejas[21]="{\"victorias\":2,\"rondas\":1,\"propio\":50}";
        viejas[23]="{\"victorias\":4,\"rondas\":2,\"contrario\":70}";
        var migrada=Recargar(LigaSapo.Leer("{\"ultimaZona\":2,\"rutas\":["+string.Join(",",viejas)+"]}"));
        Exigir(migrada.ultimaZona==2 && migrada.Actual(10,1).propio==50 &&
            migrada.Actual(1,2).contrario==70 && migrada.Actual(11,0).copas==0,"preservar bloques v1");
        Exigir(migrada.Acabado==0 && migrada.Equipar(1) && migrada.Equipar(2) && !migrada.Equipar(3),"copas anteriores y acabados");
        Exigir(Recargar(migrada).Acabado==2 && !migrada.Equipar(-1) && !migrada.Equipar(4),"persistir, rechazar fuera de rango");
        Exigir(LigaSapo.Leer("{\"acabado\":3}").Acabado==0,"recuperar latón sin copa");
        var baseAro=FichaSapo.Modelo(0);
        var verts=baseAro.vertices;
        var tri=baseAro.triangles;
        var baseColor=baseAro.colors32;
        for(int i=1;i<=3;i++){
            var m=FichaSapo.Modelo(i);
            var v=m.vertices;var t=m.triangles;var color=m.colors32;
            Exigir(v.Length==verts.Length && t.Length==tri.Length && m==FichaSapo.Modelo(i),"reutilizar malla");
            int distintos=0;
            for(int j=0;j<v.Length;j++){
                Exigir(v[j]==verts[j],"misma forma");
                if(!color[j].Equals(baseColor[j]))distintos++;
            }
            for(int j=0;j<t.Length;j++)Exigir(t[j]==tri[j],"misma topología");
            Exigir(distintos>100,"esmalte distinto");
        }
        var tejo=LigaSiloe.Leer("");
        var antes=JsonUtility.ToJson(tejo);
        var liga=LigaSapo.Leer("");
        Exigir(liga.Abierta(0) && !liga.Abierta(1) && !liga.Abierta(2),"inicio");
        Exigir(LigaSapo.Mesa(0)==MesaSapo.Siloe && LigaSapo.Mesa(1)==MesaSapo.Alameda &&
            LigaSapo.Mesa(2)==MesaSapo.Doble,"muebles");
        for(int zona=0;zona<3;zona++){
            for(int id=0;id<LigaSiloe.Total;id++){
                int vistos=1<<id;
                for(int i=0;i<5;i++){
                    int r=LigaSapo.Oponente(id,zona,i);
                    Exigir((vistos & (1<<r))==0 && r<LigaSiloe.Total,"rival repetido");
                    vistos|=1<<r;
                }
            }
            Exigir(liga.Abierta(zona) && !liga.Abierta(zona+1),"apertura");
            for(int i=0;i<5;i++){
                foreach(int marcador in new[]{60,50,70}){
                    for(int j=0;j<LigaSapo.Rondas(i);j++){
                        var ruta=liga.Actual(0,zona);
                        Exigir(ruta.rondas==j && ruta.victorias==i && ruta.propio==j*marcador &&
                            ruta.contrario==60*j,"reanudación");
                        bool copa=ruta.Registrar(marcador*(j+1),60*(j+1));
                        Exigir(copa==(i==4 && marcador>60 && j==2),"final");
                        liga=Recargar(liga);
                    }
                }
                if(zona==1){
                    tejo.invitadosSapo=liga.Invitados();
                    Exigir(tejo.Ganados==i+1 && tejo.Disponible(LigaSiloe.Invitado(i)),"invitados");
                }
            }
            Exigir(liga.Copas(zona)==1 && liga.Actual(0,zona).victorias==0 &&
                liga.Actual(1,zona).copas==0,"copa y personaje");
        }
        Exigir(antes==JsonUtility.ToJson(tejo) && !tejo.AlamedaAbierta,"independencia del tejo");
        liga.Actual(1,0).rondas=9;
        liga=Recargar(liga);
        Exigir(liga.Actual(1,0).rondas==0 && liga.Copas(2)==1,"recuperación parcial");
        Debug.Log("Liga Sapo · 15 duelos, empates, derrotas, reanudación, copas, invitados y 16 personajes verificados");
        Interrupciones();
        Medir();
    }
    static void Interrupciones(){
        var azar=new System.Random(91225);
        var a=new TandaSapo();
        var b=new TandaSapo();
        int pruebas=0,golpes=0,empujadas=0;
        for(int z=0;z<3;z++){
            var mueble=LigaSapo.Mesa(z);
            for(int serie=0;serie<30;serie++){
                var ruta=new LigaSapo.Ruta{victorias=serie%5,rondas=1,propio=50,contrario=40};
                a.Recoger(mueble);
                int[] puntos={50,40},copia=new int[2];
                for(int k=0;k<12;k++){
                    int j=k/6;
                    var meta=new Vector2((float)azar.NextDouble()*.55f+.08f,(float)azar.NextDouble()*.85f-.45f);
                    var ficha=a.Lanzar(meta);
                    while(a.EnJuego)a.Avanzar(1f/(k%2==0?60:20));
                    puntos[j]+=a.Premio;
                    golpes+=a.Choques;
                    if(a.Premio>ficha.puntos)empujadas++;
                    if(k==11){
                        ruta.Registrar(puntos[0],puntos[1]);
                        Exigir(ruta.Jugadas==0 && ruta.Valida(),"cerrar al duodécimo tiro");
                        break;
                    }
                    ruta.Anotar(meta,puntos[0],puntos[1],azar);
                    if(k==5)a.Recoger(mueble);
                    int semilla=ruta.AzarRival().Next();
                    ruta=JsonUtility.FromJson<LigaSapo.Ruta>(JsonUtility.ToJson(ruta));
                    ruta.RevisarTanda();
                    Exigir(ruta.Reanudar(b,mueble,copia) && ruta.Jugadas==k+1 && ruta.Turno==(k+1)/6,"turno");
                    Exigir(semilla==ruta.AzarRival().Next(),"rival estable");
                    Exigir(copia[0]==puntos[0] && copia[1]==puntos[1] && a.Cantidad==b.Cantidad,"marcador");
                    for(int i=0;i<a.Cantidad;i++)Exigir(a[i].posicion==b[i].posicion && a[i].puntos==b[i].puntos &&
                        a[i].rebotes==b[i].rebotes && a[i].EnMesa==b[i].EnMesa,"recuperar contactos y entradas");
                    pruebas++;
                }
            }
        }
        foreach(var mal in new[]{"[1]","[2143289344,0]","[0,2139095040]","[1077936128,0]"}){
            var rota=LigaSapo.Leer("{\"rutas\":[{\"victorias\":2,\"rondas\":1,\"propio\":60,\"semilla\":1,\"blancos\":"+mal+"}]}").Actual(0,0);
            Exigir(rota.Jugadas==0 && rota.propio==60 && rota.rondas==1 && rota.victorias==2,"descartar solo el parcial ilegible");
        }
        Exigir(empujadas>0,"cobertura empujones");
        Debug.Log($"Reanudar sapo OK · {pruebas} cortes en 90 rondas, {golpes} choques y {empujadas} entradas por empuje");
    }
    static void Medir(){
        var t=new TandaSapo();
        // Igual cantidad de tandas para cada personaje, incluidos los nuevos.
        const int series=60*LigaSiloe.Total;
        float anterior=0;
        int anteriorDuelo=0;
        for(int zona=0;zona<3;zona++){
            var mesa=LigaSapo.Mesa(zona);
            int puntos=0;
            string curva="";
            for(int paso=0;paso<5;paso++){
                int subtotal=0;
                var azar=new System.Random(957);
                for(int n=0;n<series;n++){
                    t.Recoger(mesa);
                    int rival=LigaSapo.Oponente(n%LigaSiloe.Total,zona,paso);
                    for(int tiro=0;tiro<6;tiro++){
                        var meta=Argolla.Rival(azar,rival,70-t.Puntos,tiro<3?1:5,mesa,5*zona+paso);
                        t.Lanzar(meta);
                        t.Avanzar(4);
                        Exigir(t.Tiempo<3.4f,"atasco "+mesa);
                    }
                    subtotal+=t.Puntos;
                }
                Exigir(subtotal>anteriorDuelo,"progresión "+mesa+" duelo "+(paso+1));
                anteriorDuelo=subtotal;
                puntos+=subtotal;
                curva+=" "+(subtotal/(float)series).ToString("F1");
            }
            float media=puntos/(5f*series);
            Debug.Log($"Liga Sapo · {mesa} puntos por tanda {curva}, media {media:F1}");
            Exigir(media>anterior,"dificultad de barrio "+mesa);
            anterior=media;
        }
    }
}
