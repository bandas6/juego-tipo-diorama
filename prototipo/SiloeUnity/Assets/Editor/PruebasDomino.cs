using System;
using System.Collections.Generic;
public static class PruebasDomino {
    static void Exigir(bool ok,int semilla){
        if(!ok)throw new Exception("Dominó · reparto "+semilla);
    }
    static void Interrupciones(){
        int cortes=0,pases=0,cierres=0;
        for(int s=1;s<=200;s++){
            var ruta=new LigaDomino.Ruta{semilla=s,salida=s%4,victorias=2,nuestro=1};
            var d=new Domino(s,4,s%4);
            while(d.Estado==Domino.Fin.EnJuego){
                int i=d.Elegir(out bool izq);
                Exigir(i<0?d.RobarOPasar():d.Poner(i,izq),s);
                if(d.Estado!=Domino.Fin.EnJuego)break;
                ruta.Anotar(i,izq);
                if(i<0)pases++;
                ruta=UnityEngine.JsonUtility.FromJson<LigaDomino.Ruta>(UnityEngine.JsonUtility.ToJson(ruta));
                var copia=ruta.Reconstruir();
                Exigir(ruta.Continuar && ruta.Siguiente==d.Turno && d.Turno==copia.Turno && d.Mesa.Count==copia.Mesa.Count,s);
                for(int k=0;k<4;k++)Exigir(copia.Puntos(k)==d.Puntos(k) && copia.Cantidad(k)==d.Cantidad(k),s);
                for(int k=0;k<d.Mesa.Count;k++)Exigir(d.Mesa[k].a==copia.Mesa[k].a && d.Mesa[k].b==copia.Mesa[k].b,s);
                Exigir(d.Elegir(out bool a)==copia.Elegir(out bool b) && a==b,s);
                cortes++;
            }
            if(d.Estado==Domino.Fin.Cierre)cierres++;
            ruta.Cerrar(d.Ganador);
            Exigir(ruta.Movimientos==0 && ruta.semilla==0,s);
        }
        foreach(var invalido in new[]{".","Z","G?","aaaaaaaaaaaaaaaaaaaaaaaaaaaa",new string('a',113)}){
            var rota=UnityEngine.JsonUtility.FromJson<LigaDomino.Ruta>("{\"semilla\":43,\"salida\":1,\"victorias\":2,\"rivales\":1,\"jugadas\":\""+invalido+"\"}");
            var limpia=rota.Reconstruir();
            Exigir(limpia.Turno==1 && limpia.Mesa.Count==0 && !rota.Continuar && rota.semilla==43 && rota.victorias==2 && rota.rivales==1,-4);
        }
        Exigir(pases>0 && cierres>0,-5);
        UnityEngine.Debug.Log($"Reanudar dominó OK · {cortes} cortes con {pases} pases, 200 manos, {cierres} por cierre");
    }
    static void Parejas(){
        Interrupciones();
        int cierres=0,pases=0,victorias=0;
        for(int s=0;s<4000;s++){
            var d=new Domino(s,4,s%4);
            int n=0,seguidos=0;
            while(d.Estado==Domino.Fin.EnJuego){
                int t=d.Turno;
                int i=d.Elegir(out bool izq,t%2==0?2:s%3);
                if(i<0){
                    seguidos++;pases++;
                    Exigir(d.RobarOPasar(),s);
                }else{
                    seguidos=0;
                    Exigir(!d.RobarOPasar() && d.Poner(i,izq),s);
                }
                int total=d.Mesa.Count;
                for(int j=0;j<4;j++)total+=d.Cantidad(j);
                Exigir(total==28 && d.Reservas==0 && ++n<=116,s);
                if(d.Estado==Domino.Fin.EnJuego)Exigir(d.Turno==(t+1)%4,s);
                for(int j=1;j<d.Mesa.Count;j++)Exigir(d.Mesa[j-1].b==d.Mesa[j].a,s);
            }
            if(d.Estado==Domino.Fin.Cierre){
                int a=d.Puntos(0)+d.Puntos(2),b=d.Puntos(1)+d.Puntos(3);
                Exigir(seguidos==4 && d.Ganador==(a==b?-1:a<b?0:1),s);cierres++;
            }else Exigir(d.Cantidad(d.Turno)==0 && d.Ganador==d.Turno%2,s);
            if(d.Ganador==0)victorias++;
        }
        Exigir(cierres>0 && pases>0 && victorias>0 && victorias<4000,-2);
        var perfil=LigaSiloe.Leer("");
        var ids=new int[4];
        for(int z=0;z<3;z++){
            Exigir(perfil.dominos.Abierta(z) && !perfil.dominos.Abierta(z+1),z);
            for(int j=0;j<5;j++){
                for(int id=0;id<LigaSiloe.Total;id++){
                    LigaDomino.Sentar(ids,id,(id+1)%LigaSiloe.Total,z,j);
                    Exigir(new HashSet<int>(ids).Count==4,j);
                }
                var r=perfil.dominos.Actual(0,z);
                r.Cerrar(1);r.Cerrar(-1);r.Cerrar(1);
                Exigir(r.victorias==j && r.rivales==0,j);
                r.Cerrar(0);
                r.Repartir(30);
                perfil=LigaSiloe.Leer(UnityEngine.JsonUtility.ToJson(perfil));
                r=perfil.dominos.Actual(0,z);
                Exigir(r.nuestro==1 && r.Repartir(999)==30,j);
                var fin=r.Cerrar(0);
                Exigir((fin==LigaDomino.Ruta.Resultado.Copa)==(j==4) && r.semilla==0,j);
            }
            Exigir(perfil.dominos.Campeon(z) && perfil.dominos.Actual(1,z).copas==0,z);
        }
        UnityEngine.Debug.Log($"Dominó parejas · 4000 manos · {cierres} cierres · {pases} pases · 15 duelos y tres copas");
    }
    static void Individuales(){
        int cierres=0,aperturas=0,dobles=0,distintos=0;
        for(int s=0;s<1200;s++){
            var cerrado=new Domino(s,2,s%2,Domino.Regla.Cerrado);
            var cinco=new Domino(s,2,s%2,Domino.Regla.Puntas);
            var clasico=new Domino(s,2,s%2);
            for(int j=0;j<7;j++)Exigir(cerrado.Mano[j].Equals(clasico.Mano[j]) && cinco.Mano[j].Equals(clasico.Mano[j]),s);
            foreach(var d in new[]{cerrado,cinco}){
                int[] puntos={0,0};
                int pasos=0,pases=0;
                while(d.Estado==Domino.Fin.EnJuego){
                    int actor=d.Turno;
                    int i=d.Elegir(out bool izq,s%3,s%16);
                    int premio=d.Premiar(i,izq);
                    if(i<0){
                        int quedan=d.Reservas;
                        Exigir(d.RobarOPasar() && d.UltimaSuma==0,s);
                        if(quedan==0)pases++;
                        if(!d.Cincos)Exigir(d.Reservas==0 && (d.Turno!=actor || d.Estado==Domino.Fin.Cierre),s);
                    }else{
                        pases=0;
                        Exigir(!d.RobarOPasar() && d.Poner(i,izq),s);
                        var a=d.Mesa[0];var b=d.Mesa[d.Mesa.Count-1];
                        int suma=d.Mesa.Count==1?a.a+a.b:a.a+b.b+(a.a==a.b?a.a:0)+(b.a==b.b?b.b:0);
                        int real=d.Cincos && suma%5==0?suma:0;
                        if(real>0 && d.Mesa.Count==1)aperturas++;
                        if(real>0 && d.Mesa.Count>1 && (a.a==a.b || b.a==b.b))dobles++;
                        Exigir(premio==real && d.UltimaSuma==real,s);
                        puntos[actor]+=real;
                    }
                    Exigir(d.Cantidad(0)+d.Cantidad(1)+d.Mesa.Count+d.Reservas+d.Apartadas==28 && ++pasos<=80,s);
                    Exigir(d.Anotados(0)==puntos[0] && d.Anotados(1)==puntos[1],s);
                }
                if(d.Estado==Domino.Fin.Cierre){Exigir(pases==2,s);cierres++;}
                if(d.Cincos){
                    for(int j=0;j<2;j++)Exigir(d.Total(j)==puntos[j]-5*(int)Math.Round(d.Puntos(j)/5.0),s);
                    int gana=d.Total(0)==d.Total(1)?-1:d.Total(0)>d.Total(1)?0:1;
                    Exigir(gana==d.Ganador,s);
                    if(d.Estado==Domino.Fin.Salida && gana>=0 && gana!=d.Turno)distintos++;
                }
            }
        }
        Exigir(cierres>0 && aperturas>0 && dobles>0 && distintos>0,-7);
        UnityEngine.Debug.Log($"Reglas individuales OK · 2400 manos · {cierres} cierres, {aperturas} aperturas y {dobles} sumas con doble");
    }
    public static void Ejecutar(){
        Individuales();
        Parejas();
        int cierres=0,empates=0,robos=0,pases=0,maximo=0;
        var vistos=new HashSet<int>();
        for(int s=0;s<5000;s++){
            var d=new Domino(s,s%2==1);
            Exigir(d.Mano.Count==7 && d.Rival==7 && d.Reservas==14 && d.Turno==s%2,s);
            int t=0;
            while(d.Estado==Domino.Fin.EnJuego){
                Exigir(t++<80 && !d.Poner(-1,false) && !d.Poner(28,true),s);
                int antes=d.Turno,indice=d.Elegir(out bool izq);
                if(indice>=0){
                    Exigir(!d.RobarOPasar() && d.Poner(indice,izq),s);
                    var f=izq?d.Mesa[0]:d.Mesa[d.Mesa.Count-1];
                    Exigir(vistos.Add(Math.Min(f.a,f.b)*7+Math.Max(f.a,f.b)),s);
                    for(int i=1;i<d.Mesa.Count;i++)Exigir(d.Mesa[i-1].b==d.Mesa[i].a,s);
                }else{
                    int r=d.Reservas;
                    Exigir(d.RobarOPasar(),s);
                    if(r>0){Exigir(d.Reservas==r-1 && antes==d.Turno,s);robos++;}
                    else pases++;
                }
                maximo=Math.Max(maximo,Math.Max(d.Mano.Count,d.Rival));
                Exigir(d.Mano.Count+d.Rival+d.Reservas+d.Mesa.Count==28,s);
            }
            vistos.Clear();
            Exigir(!d.RobarOPasar() && !d.Poner(0,false),s);
            if(d.Estado==Domino.Fin.Cierre){
                cierres++;
                int a=d.Puntos(0),b=d.Puntos(1);
                Exigir(d.Reservas==0 && d.Ganador==(a==b?-1:a<b?0:1),s);
                if(a==b)empates++;
            }else Exigir(d.Ganador==0?d.Mano.Count==0:d.Ganador==1 && d.Rival==0,s);
        }
        Exigir(robos>0 && pases>0 && cierres>0 && empates>0 && maximo>7,-1);
        UnityEngine.Debug.Log($"Dominó · 5000 manos · {cierres} cierres · {empates} empates · {robos} robos · {pases} pases · máximo {maximo} fichas");
    }
}
