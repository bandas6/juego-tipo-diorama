using UnityEngine;
using System;

public static class PruebasTalento {
    static void Ver(bool ok,string mensaje){
        if(!ok)throw new Exception("Estrategia · "+mensaje);
    }
    static int Dados(int nivel,int n){
        int gana=0;
        for(int s=0;s<n;s++){
            var p=new Parques(1500+s/2);
            int lado=s%2;
            int turnos=0;
            while(p.Ganador<0){
                Ver(++turnos<1500,"fin de parqués");
                if(p.Estado==Parques.Fase.Tirar){Ver(p.Tirar(),"dados");continue;}
                int d=p.Turno==lado?p.Decidir(out int f,(TalentoMesa.Estilo)(s/2%4),nivel):p.Elegir(out f);
                Ver(p.Legal(d,f) && p.Mover(d,f),"decisión de parqués");
            }
            if(p.Ganador==lado)gana++;
        }
        return gana;
    }
    static int Fichas(int nivel,int n){
        int gana=0;
        var sillas=new int[4];
        for(int s=0;s<n;s++){
            int lado=s%2;
            LigaDomino.Sentar(sillas,s/2%16,1,s/32%3,s/96%5);
            var d=new Domino(9300+s/2,4,s/2%4);
            int turnos=0;
            while(d.Estado==Domino.Fin.EnJuego){
                Ver(++turnos<=116,"fin de dominó");
                int i=d.Turno%2==lado?d.Elegir(out bool izq,nivel,sillas[d.Turno]):d.Elegir(out izq);
                Ver(i<0?d.RobarOPasar():d.Poner(i,izq),"decisión de dominó");
            }
            if(d.Ganador==lado)gana++;
        }
        return gana;
    }
    static void Bandas(){
        var azar=new System.Random(441);
        var calculo=new TresBandas();
        int[] aciertos=new int[3],hallados=new int[3];
        const int cantidad=120;
        for(int s=0;s<cantidad;s++){
            var mesa=new TresBandas();
            for(int j=0;j<3;j++){
                bool separada;
                do{
                    mesa.p[j]=new Vector2((float)(azar.NextDouble()-.5)*1.25f,(float)(azar.NextDouble()-.5)*2.64f);
                    separada=true;
                    for(int k=0;k<j;k++)if((mesa.p[j]-mesa.p[k]).magnitude<.064f)separada=false;
                }while(!separada);
            }
            var estilo=(TalentoMesa.Estilo)(s%4);
            Vector2 dir=default;
            float fuerza=0,mejor=-1;
            float error=(float)(2*azar.NextDouble()-1);
            int prueba=0;
            for(int nivel=0;nivel<3;nivel++){
                for(;prueba<TalentoMesa.Candidatas(nivel);prueba++){
                    float v=calculo.Ensayar(mesa,1,TalentoMesa.Corte(prueba,estilo),out var d,out float f);
                    if(v>mejor){mejor=v;dir=d;fuerza=f;}
                }
                if(mejor>=100)hallados[nivel]++;
                var real=new TresBandas();
                Array.Copy(mesa.p,real.p,3);
                float a=error*TalentoMesa.Margen(nivel)*Mathf.Deg2Rad;
                var giro=new Vector2(dir.x*Mathf.Cos(a)+dir.y*Mathf.Sin(a),dir.y*Mathf.Cos(a)-dir.x*Mathf.Sin(a));
                Ver(real.Tirar(1,giro,fuerza),"taco");
                for(int k=0;k<4000 && real.Rodando;k++)real.Actualizar();
                Ver(!real.Rodando,"fin del tiro");
                if(real.Punto)aciertos[nivel]++;
            }
        }
        Ver(hallados[0]<=hallados[1] && hallados[1]<=hallados[2] && aciertos[2]>aciertos[0],"dificultad de billar");
        Debug.Log($"Talento billar OK · por {cantidad} mesas, soluciones {string.Join("/",hallados)}, aciertos {string.Join("/",aciertos)}");
    }
    public static void Ejecutar(){
        for(int id=0;id<LigaSiloe.Total;id++){
            var cortes=new bool[56];
            for(int j=0;j<56;j++){
                int i=TalentoMesa.Corte(j,TalentoMesa.Tipo(id));
                Ver(!cortes[i],"corte repetido");
                cortes[i]=true;
            }
            Ver(TalentoMesa.Nivel(id)>=0 && TalentoMesa.Nivel(id)<=2,"perfil");
            for(int juego=2;juego<=4;juego++)Ver(TalentoMesa.Pista(id,juego).Length>0,"pista");
        }
        int dados=0,fichas=0;
        for(int i=0;i<3;i++){
            int p=Dados(i,2400),d=Fichas(i,2400);
            Debug.Log($"Talento {i} · 2400 partidas por juego, parqués {p}, dominó {d}");
            Ver(p>dados && d>fichas,"progresión en las dos mesas");
            dados=p;fichas=d;
        }
        Bandas();
    }
}
