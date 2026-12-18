using UnityEngine;
using System;

public static class PruebasBillar {
    static void Ver(bool ok,string caso){if(!ok)throw new Exception("Billar · "+caso);}
    static void Resolver(TresBandas juego){
        int i=0;
        float energia=30;
        while(juego.Rodando){
            juego.Actualizar();
            float total=0;
            for(int j=0;j<3;j++){
                var p=juego.p[j];
                Ver(Mathf.Abs(p.x)<=TresBandas.X && Mathf.Abs(p.y)<=TresBandas.Y,"fuera del paño");
                total+=juego.v[j].sqrMagnitude;
            }
            Ver(total<=energia+.0001f,"aumento de energía");
            energia=total;
            Ver(++i<4000,"reposo");
        }
    }
    public static void Ejecutar(){
        var mesa=new TresBandas();
        Ver(!mesa.Tirar(2,Vector2.up,1) && !mesa.Tirar(0,Vector2.zero,1) && !mesa.Tirar(1,Vector2.up,float.NaN),"golpes inválidos");
        Ver(mesa.Tirar(0,Vector2.right,.20f) && !mesa.Tirar(1,Vector2.left,1),"tiro doble");
        Resolver(mesa);
        Ver(mesa.Tocadas==1 && !mesa.Punto && mesa.p[1].x>.2f,"transferencia frontal");
        // Segundo contacto rápido antes de tres bandas. Ningún rebote posterior cuenta.
        mesa=new TresBandas();
        mesa.p[0]=new Vector2(-.34f,0);
        mesa.p[1]=new Vector2(0,-.044f);
        mesa.p[2]=new Vector2(.26f,.28f);
        mesa.Tirar(0,Vector2.right,1);Resolver(mesa);
        Ver(mesa.Tocadas==2 && mesa.Bandas==0 && !mesa.Punto,"carambola prematura");
        var libre=new TresBandas(true);
        libre.p[0]=new Vector2(-.34f,0);
        libre.p[1]=new Vector2(0,-.044f);
        libre.p[2]=new Vector2(.26f,.28f);
        libre.Tirar(0,Vector2.right,1);Resolver(libre);
        Ver(libre.Punto && libre.Bandas==0,"libre sin bandas");
        PruebasPool.Ejecutar();
        PruebasEfecto.Ejecutar();
        int aciertos=0;
        var registro=new TrazoBillar();
        for(int i=0;i<720;i++){
            var m=new TresBandas();
            float a=i*Mathf.PI/360;
            m.Tirar(0,new Vector2(Mathf.Sin(a),Mathf.Cos(a)),.91f);
            Resolver(m);
            var real=new TresBandas{Trazo=registro};
            real.Tirar(0,new Vector2(Mathf.Sin(a),Mathf.Cos(a)),.91f);
            Resolver(real);
            int contactos=0,bandas=0;
            Ver(registro.Cuenta>=2 && registro[0].centro==new Vector2(-.2f,-.71f),"salida");
            for(int j=1;j<registro.Cuenta;j++){
                var marca=registro[j];
                if(marca.banda>0){
                    Ver(marca.banda==++bandas,"orden de bandas");
                    Ver(Mathf.Abs(Mathf.Abs(marca.centro.x)-TresBandas.X)<.0001f ||
                        Mathf.Abs(Mathf.Abs(marca.centro.y)-TresBandas.Y)<.0001f,"centro al rebotar");
                }
                if(marca.bola>=0){
                    Ver(marca.bola==(contactos==0?real.Primera:3-real.Primera),"color de bola");
                    contactos++;
                    Ver(contactos<2 || j==registro.Cuenta-1,"terminar en el segundo contacto");
                }
            }
            Ver(contactos==m.Tocadas && bandas==m.Bandas && m.Punto==real.Punto,"conteo del recorrido");
            for(int j=0;j<3;j++)Ver(m.p[j]==real.p[j],"mismo final con y sin recorrido");
            if(m.Punto){
                if(aciertos==0)Debug.Log("Primer tiro válido "+i+" medios grados a 91%, bandas "+m.Bandas);
                aciertos++;
            }
        }
        Ver(aciertos>0 && aciertos<130,"dificultad");
        var rival=new TresBandas();
        mesa=new TresBandas();
        for(int i=0;i<56;i++){
            float valor=rival.Ensayar(mesa,1,i,out var d,out float f);
            Ver(valor>=0 && !rival.Rodando && f<=1 && d.sqrMagnitude>.99f && !mesa.Rodando,"planificación de CPU");
        }
        Debug.Log($"Billar OK · transferencia, carambola prematura, 720 salidas con y sin recorrido, {aciertos} de tres bandas y 56 candidatas CPU");
    }
}
