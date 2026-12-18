using UnityEngine;
using System;

public static class PruebasSapo {
    static void Comprobar(bool ok,string mensaje){
        if(!ok)throw new InvalidOperationException("Sapo · "+mensaje);
    }
    static Argolla Tirar(Vector2 meta,int fps=30){
        var a=new Argolla(meta);
        for(int i=0;i<4*fps && !a.fin;i++)a.Avanzar(1f/fps);
        Comprobar(a.fin && a.edad<3,"atasco "+meta.ToString("F5")+" "+a.rebotes+" "+a.posicion.ToString("F5"));
        var p=a.posicion;
        int puntos=a.puntos;
        a.Avanzar(.2f);
        Comprobar(p==a.posicion && puntos==a.puntos && a.contacto==Argolla.Contacto.Ninguno,"entrada repetida");
        return a;
    }
    static void VerificarMesa(){
        var m=Cali.Leer(Resources.Load<TextAsset>("PatioD").bytes);
        try{
            int[] aros=new int[Argolla.Huecos];
            var inv=Quaternion.Inverse(EstacionesPatio.GiroSapo);
            foreach(var vertice in m.vertices){
                var p=inv*(vertice-EstacionesPatio.BaseSapo)/EstacionesPatio.EscalaSapo;
                if(Mathf.Abs(p.y-1.118f)>.0001f)continue;
                for(int i=0;i<aros.Length;i++){
                    float d=Vector2.Distance(new Vector2(p.x,p.z),Argolla.Hueco(i));
                    if(Mathf.Abs(d-.092f)<.0001f)aros[i]++;
                }
            }
            for(int i=0;i<aros.Length;i++)Comprobar(aros[i]>=24,"desajuste con Blender en hueco "+i);
        }finally{UnityEngine.Object.DestroyImmediate(m);}
    }
    static void VerificarRaya(){
        var mesa=new GameObject("Mesa de prueba").transform;
        var cam=new GameObject("Raya de prueba").AddComponent<Camera>();
        try{
            mesa.localScale=Vector3.one*EstacionesPatio.EscalaSapo;
            mesa.SetPositionAndRotation(EstacionesPatio.BaseSapo,EstacionesPatio.GiroSapo);
            Vector3 frente=mesa.TransformPoint(new Vector3(0,0,-.62f));
            Vector3 raya=mesa.TransformPoint(new Vector3(0,0,Argolla.Linea));
            Comprobar(Mathf.Abs(Vector3.Distance(frente,raya)-3.5f)<.0001f &&
                Argolla.Inicio.z<Argolla.Linea,"distancia de tiro");
            foreach(float h in new[]{640f,712,800,854,890}){
                cam.aspect=400/h;
                CarrilSapo.Encuadrar(cam,mesa,0);
                float y=cam.WorldToViewportPoint(raya).y;
                Comprobar(y>.25f && y<.35f,"raya visible "+h);
                float previo=1;
                for(int i=0;i<=24;i++){
                    CarrilSapo.Encuadrar(cam,mesa,i/24f);
                    var borde=cam.WorldToViewportPoint(mesa.TransformPoint(new Vector3(-.77f,1.11f,-.62f)));
                    Comprobar(borde.x>0 && borde.x<previo,"mesa en cuadro "+h+" "+i);
                    previo=borde.x;
                }
            }
        }finally{
            UnityEngine.Object.DestroyImmediate(cam.gameObject);
            UnityEngine.Object.DestroyImmediate(mesa.gameObject);
        }
    }
    static void ProbarRebotes(){
        int superficies=0,tiros=0;
        for(int i=0;i<=42;i++){
            for(int j=0;j<=44;j++){
                var a=new Argolla(Argolla.Apuntar((i-21)*6,.12f+.02f*j,0));
                for(int cuadro=0;cuadro<180 && !a.fin;cuadro++){
                    a.Avanzar(1f/60);
                    superficies|=1<<(int)a.contacto;
                }
                Comprobar(a.fin && a.edad<3,"tiro fuera de rango "+i+" "+j);
                tiros++;
            }
        }
        foreach(Argolla.Contacto c in Enum.GetValues(typeof(Argolla.Contacto)))
            Comprobar((superficies & (1<<(int)c))!=0,"falta contacto "+c);
        Debug.Log($"Sapo · {tiros} tiros, todas las superficies y 13 aros verificados en PatioD");
    }
    public static void Ejecutar(){
        VerificarRaya();
        VerificarMesa();
        ProbarRebotes();
        int directos=0;
        for(int i=0;i<Argolla.Huecos;i++){
            var p=Argolla.Hueco(i);
            float fuerza=.65f+(p.y-Argolla.Centro)/2.15f;
            Comprobar(fuerza>=.12f && fuerza<=1,"alcance "+i);
            var a=Tirar(Argolla.Apuntar(p.x/.006f,fuerza,0));
            if(a.puntos==(i<5?10:i<9?20:30) && a.rebotes==0)directos++;
            else Debug.Log("Sapo · revisar "+i+" "+a.puntos+" "+a.rebotes+" "+a.posicion);
        }
        Comprobar(Tirar(Argolla.Apuntar(0,.65f,0)).puntos==50,"boca");
        Comprobar(Tirar(Argolla.Apuntar(0,.16f,0)).puntos==0,"corto");
        Comprobar(Tirar(Argolla.Apuntar(165,.8f,0)).puntos==0,"fuera");
        int rebotes=0,carambolas=0;
        var rng=new System.Random(91834);
        int suma=0;
        for(int i=0;i<1800;i++){
            Vector2 meta=Argolla.Rival(rng,i%11,i%70,i%5+1);
            var a=Tirar(meta,20);
            var b=Tirar(meta,60);
            Comprobar(a.puntos==b.puntos && a.rebotes==b.rebotes && a.posicion==b.posicion,"FPS "+i);
            if(a.rebotes>0){
                rebotes++;
                if(a.puntos>0)carambolas++;
            }
            suma+=a.puntos;
        }
        Debug.Log($"Sapo · {directos} directos, {rebotes} rebotes, {carambolas} carambolas, media CPU {suma/1800f:F2}");
        Comprobar(directos==13 && rebotes>0 && carambolas>0,"revisar geometría");
    }
}
