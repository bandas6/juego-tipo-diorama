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
        int aciertos=0;
        for(int i=0;i<720;i++){
            var m=new TresBandas();
            float a=i*Mathf.PI/360;
            m.Tirar(0,new Vector2(Mathf.Sin(a),Mathf.Cos(a)),.91f);
            Resolver(m);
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
        Debug.Log($"Billar OK · transferencia, carambola prematura, 720 salidas, {aciertos} de tres bandas y 56 candidatas CPU");
    }
}
