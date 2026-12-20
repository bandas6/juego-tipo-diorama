using UnityEngine;
public static class PruebasPool {
    static void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Pool · "+caso);}
    static void Golpe(PoolBarrio m,Vector2 d,float f=.45f,int j=0){
        Ver(m.Tirar(j,d,f) && !m.Tirar(j,d,f),"golpe doble");
        int pasos=0;
        float energia=27;
        while(m.Rodando){
            m.Actualizar();
            float suma=0;
            for(int i=0;i<=m.total;i++){
                if(!m.fuera[i])Ver(Mathf.Abs(m.p[i].x)<=.74f && Mathf.Abs(m.p[i].y)<=1.45f,"fuera del paño");
                suma+=m.v[i].sqrMagnitude;
            }
            Ver(suma<=energia+.0001f && ++pasos<4000,"energía o reposo");
            energia=suma;
        }
    }
    static PoolBarrio Abierta(bool nueve){
        var m=new PoolBarrio(nueve);
        Golpe(m,Vector2.left,.08f);
        Ver(m.Falta && !m.ColocarBlanca(m.p[1]) && m.ColocarBlanca(Vector2.zero),"blanca en mano");
        return m;
    }
    public static void Ejecutar(){
        for(int k=0;k<6;k++){
            var m=Abierta(false);
            var b=PoolBarrio.Boca(k);
            var d=new Vector2(Mathf.Sign(b.x),b.y==0?0:Mathf.Sign(b.y)).normalized;
            m.p[1]=b-d*.21f;m.p[0]=b-d*.46f;
            Golpe(m,d);
            Ver(m.fuera[1] && m.GrupoUno==1 && m.Repite && !m.Falta,"boca "+k);
            m.p[8]=b-d*.21f;m.p[0]=b-d*.46f;
            if(k%2==1)for(int i=1;i<8;i++)m.fuera[i]=true;
            Golpe(m,d);
            Ver(m.Ganador==(k%2==1?0:1),"negra temprana o legal");
        }
        var nueve=Abierta(true);
        nueve.p[9]=new Vector2(.5f,0);
        Golpe(nueve,Vector2.right);
        Ver(nueve.Falta && !nueve.fuera[9] && nueve.Ganador<0,"reponer la 9");
        nueve.p[1]=new Vector2(.25f,0);nueve.p[9]=new Vector2(.5f,0);nueve.p[0]=Vector2.zero;
        Golpe(nueve,Vector2.right);
        Ver(nueve.Ganador==0 && nueve.Primera==1,"combinación legal");
        var blanca=Abierta(false);
        Golpe(blanca,Vector2.right);
        Ver(blanca.Falta && !blanca.fuera[0] && blanca.Motivo=="CAYÓ LA BLANCA","blanca repuesta");
        for(int i=0;i<24;i++){
            var m=new PoolBarrio(i%2==0);
            Golpe(m,new Vector2((i/2-5)*.003f,1),1);
            Ver(m.Primera==1,"romper con la 1");
            if(i<2)Debug.Log("Saque "+m.total+" · "+m.Motivo+" · "+m.Metidas);
            int j=m.Repite?0:1;
            for(int k=0;k<5 && m.Ganador<0;k++){
                var d=m.Apuntar(j,true,out float f);
                Golpe(m,d,f,j);
                if(!m.Repite)j=1-j;
            }
        }
        Debug.Log("Pool OK · seis troneras, negra, blanca, grupos, combinación, 24 saques y CPU");
    }
}
