using UnityEngine;
using System;

public static class PruebasParques {
    static void Ver(bool ok,string mensaje){if(!ok)throw new Exception("Parqués · "+mensaje);}
    public static void Ejecutar(){
        ProbarTradicional();
        var inicio=new Parques(1);
        Ver(!inicio.Lanzar(0,7) && !inicio.Mover(0,0),"entrada inválida");
        Ver(inicio.Lanzar(2,2) && inicio.Salieron && inicio.Avance(0,1)==0,"sacar con pares");
        Ver(inicio.Mover(0,0) && !inicio.Mover(0,0) && inicio.Mover(1,1) &&
            inicio.Estado==Parques.Fase.Tirar && inicio.Turno==0,"repetir con pares");
        Ver(inicio.Lanzar(3,1) && inicio.Mover(0,1) && inicio.Mover(1,1) && inicio.Turno==1,"usar ambos en una ficha");
        int total=0,max=0,victorias=0,comidas=0,seguros=0,carcel=0,exactas=0;
        for(int s=0;s<3000;s++){
            var p=new Parques(93+s);
            int eventos=0;
            while(p.Estado!=Parques.Fase.Terminado){
                Ver(++eventos<1600,"límite de movimientos");
                int turno=p.Turno;
                if(p.Estado==Parques.Fase.Tirar){
                    int previos=p.Intentos;
                    Ver(p.Tirar() && p.Dado(0)>0 && p.Dado(0)<=6 && p.Dado(1)>0 && p.Dado(1)<=6,"dados");
                    if(p.Intentos>0){carcel++;Ver(p.Intentos<=2 && p.Turno==turno && p.Intentos==previos+1,"intentos");}
                    if(previos==2 && !p.Pares)Ver(p.Turno!=turno && p.Intentos==0,"tres intentos");
                    continue;
                }
                int d=p.Elegir(out int ficha);
                Ver(p.Legal(d,ficha) && !p.Mover(-1,ficha) && !p.Tirar(),"reglas de entrada");
                int final=p.Avance(turno,ficha)+p.Dado(d);
                int casilla=Parques.Casilla(turno,final);
                int cap=0;
                for(int j=0;j<2;j++){
                    if(casilla<0 || casilla!=Parques.Casilla(1-turno,p.Avance(1-turno,j)))continue;
                    if(Parques.Seguro(casilla))seguros++;else cap++;
                }
                Ver(p.Mover(d,ficha) && p.Avance(turno,ficha)==final && final<=Parques.Meta,"avance");
                Ver(p.Capturas==cap,"estrella y captura");
                if(p.Corono){exactas++;Ver(final==Parques.Meta,"llegada exacta");}
                comidas+=cap;
            }
            Ver(p.EnMeta(p.Ganador)==2 && !p.Tirar() && !p.Mover(0,1),"cierre");
            victorias+=p.Ganador==0?1:0;
            total+=p.Tiradas;max=Math.Max(max,p.Tiradas);
        }
        Ver(comidas>0 && seguros>0 && carcel>0 && exactas>=6000,"cobertura");
        Debug.Log($"Parqués OK · 3000 partidas, {victorias} gana J1, {total/3000f:F1} tiradas, máximo {max}, {comidas} capturas, {seguros} seguros, {exactas} llegadas");
    }
    static void ProbarTradicional(){
        int bajas=0,partidas=0;
        for(int n=2;n<=4;n++){
            var prueba=new Parques(8,n,true);
            for(int d=0;d<3;d++)Ver(prueba.Lanzar(1,2),"intentos de salida");
            Ver(prueba.Turno==1 && prueba.Lanzar(3,3) && prueba.Salieron,"cambiar turno y liberar");
            for(int f=0;f<4;f++)Ver(prueba.Avance(1,f)==0,"salen todas");
            for(int s=0;s<100;s++){
                var p=new Parques(s,n,true);
                int eventos=0;
                while(p.Estado!=Parques.Fase.Terminado){
                    Ver(++eventos<5000,"fin tradicional");
                    if(p.Estado==Parques.Fase.Tirar){Ver(p.Tirar(),"dados");continue;}
                    int j=p.Turno;
                    int d=p.Decidir(out int i,(j+s)%6);
                    Ver(p.Legal(d,i),"decisión CPU tradicional");
                    int hasta=p.Avance(j,i)+p.Dado(d),c=p.Sitio(j,hasta),mascara=0;
                    if(c>=0 && !p.EsSeguro(c))for(int u=0;u<n;u++)if(u!=j)for(int f=0;f<4;f++){
                        if(p.Sitio(u,p.Avance(u,f))==c)mascara|=1<<(4*u+f);
                    }
                    Ver(p.Mover(d,i) && p.Avance(j,i)==hasta && p.Bajas==mascara,"avance y captura");
                    bajas+=p.Capturas;
                }
                Ver(p.EnMeta(p.Ganador)==4,"cuatro coronas");
                partidas++;
            }
        }
        Debug.Log($"Tradicional OK · {partidas} partidas, {bajas} capturas, 2 a 4 puestos");
    }
}
