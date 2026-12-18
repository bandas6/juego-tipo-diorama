using UnityEngine;

public static class PruebasEfecto {
    static void Ver(bool ok,string caso){
        if(!ok)throw new System.Exception("Efectos · "+caso);
    }
    static float Comparar(float efecto){
        var m=new PoolBarrio(false);
        for(int i=2;i<=15;i++)m.fuera[i]=true;
        var c=new TresBandas(true);
        m.p[0]=c.p[0]=Vector2.left*.42f;
        m.p[1]=c.p[1]=Vector2.right*.12f;
        c.p[2]=Vector2.up;
        var e=Vector2.up*efecto;
        const float f=.36f;
        Ver(m.Tirar(0,Vector2.right,f,e) && c.Tirar(0,Vector2.right,f,e),"tiro");
        float maxima=f*5.1f;
        int pasos=0,sonidos=0,animados=0;
        float profundidad=0;
        bool comparar=true;
        while(m.Rodando){
            m.Actualizar();c.Actualizar();
            if(m.fuera[1])comparar=false;
            if(comparar)Ver((m.p[0]-c.p[0]).sqrMagnitude<1e-8f,"misma transferencia");
            Ver(m.v[0].sqrMagnitude+m.v[1].sqrMagnitude<=maxima*maxima+.0001f,"energía del taco");
            var caida=m.caidas[1];
            if(caida.Activa){
                Ver(m.Rodando && m.Metidas==1 && m.fuera[1],"caída contabilizada una vez");
                Ver(caida.Descenso>=profundidad && (caida.Posicion-PoolBarrio.Boca(3)).magnitude<.09f,"trayectoria");
                profundidad=caida.Descenso;
                animados++;
            }
            if(m.SonidoTronera!=0)sonidos++;
            Ver(++pasos<3500,"reposo");
        }
        Ver(m.Metidas==1 && sonidos==1 && animados>=70 && !m.caidas[1].Activa,"animación y sonido");
        return m.p[0].x;
    }
    public static void Ejecutar(){
        float retro=Comparar(-1),centro=Comparar(0),sigue=Comparar(1);
        Ver(retro<centro-.10f && sigue>centro+.10f,"retroceso y seguimiento");
        var prueba=new PoolBarrio(true);
        Ver(!prueba.Tirar(0,Vector2.right,1,Vector2.one) && !prueba.Tirar(0,Vector2.right,1,new Vector2(float.NaN,0)),"límites");
        for(int lado=-1;lado<=1;lado+=2){
            var m=new PoolBarrio(true);
            m.p[0]=Vector2.zero;
            var e=Vector2.right*lado;
            m.Tirar(0,Vector2.down,.38f,e);
            for(int i=0;i<600 && m.v[0].y<=0;i++)m.Actualizar();
            Ver(m.v[0].y>0 && m.v[0].x*lado<-.1f,"efecto en banda inferior");
            var salida=GiroBillar.Prever(Vector2.down,TresBandas.Y,.38f,e,Vector2.up,true);
            Ver(Vector2.Angle(salida,m.v[0])<.2f,"guía lateral");
        }
        var falta=new PoolBarrio(false);
        falta.p[0]=Vector2.zero;
        falta.Tirar(0,Vector2.left,.24f,Vector2.right);
        for(int t=0;t<3500 && falta.Rodando;t++){
            falta.Actualizar();
            if(falta.caidas[0].Activa)Ver(falta.fuera[0] && !falta.Falta,"esperar a la blanca");
        }
        Ver(falta.Falta && !falta.fuera[0] && !falta.caidas[0].Activa,"reposición al fondo");
        Debug.Log($"Giro OK · x en metros, retroceso {retro:F3}, centro {centro:F3}, seguimiento {sigue:F3}. Caída, reposición y bandas.");
    }
}
