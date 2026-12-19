using UnityEngine;
using System;

public static class PruebasSapo {
    static void Comprobar(bool ok,string mensaje){
        if(!ok)throw new InvalidOperationException("Sapo · "+mensaje);
    }
    static Argolla Tirar(Vector2 meta,int fps=30){
        var t=new TandaSapo();
        var a=t.Lanzar(meta);
        for(int i=0;i<4*fps && !a.fin;i++)t.Avanzar(1f/fps);
        Comprobar(a.fin && a.edad<3,"atasco "+meta.ToString("F5")+" "+a.rebotes+" "+a.posicion.ToString("F5"));
        var p=a.posicion;
        int puntos=a.puntos;
        t.Avanzar(.2f);
        Comprobar(p==a.posicion && puntos==a.puntos && a.contacto==Argolla.Contacto.Ninguno,"entrada repetida");
        return a;
    }
    const MesaSapo Alameda=MesaSapo.Alameda;
    static void VerificarMesa(MesaSapo mesa=MesaSapo.Siloe,string recurso=null){
        var m=Cali.Leer(Resources.Load<TextAsset>(recurso??(mesa==MesaSapo.Siloe?"PatioD":"Sapo"+mesa)).bytes);
        try{
            if(recurso!=null){
                Comprobar(m.subMeshCount==1 && m.vertexCount<125000,"presupuesto de geometría "+recurso);
                Debug.Log($"Sapo escenario {recurso} · {m.vertexCount} vértices, {m.GetIndexCount(0)/3} triángulos");
            }
            int[] aros=new int[Argolla.NumeroHuecos(mesa)];
            int[] pared=new int[2];
            var inv=Quaternion.Inverse(EstacionesPatio.GiroSapo);
            foreach(var vertice in m.vertices){
                var p=inv*(vertice-EstacionesPatio.BaseSapo)/EstacionesPatio.EscalaSapo;
                if(Mathf.Abs(p.z-.515f)<.0001f && Mathf.Abs(Vector3.Distance(p,Argolla.Pared(p.x))-.092f)<.0001f)
                    pared[p.x<0?0:1]++;
                if(Mathf.Abs(p.y-1.118f)>.0001f)continue;
                for(int i=0;i<aros.Length;i++){
                    float d=Vector2.Distance(new Vector2(p.x,p.z),Argolla.Hueco(i,mesa));
                    if(Mathf.Abs(d-.092f)<.0001f)aros[i]++;
                }
            }
            Comprobar(pared[0]>=24 && pared[1]>=24,"aros en espaldar "+mesa);
            for(int i=0;i<aros.Length;i++)Comprobar(aros[i]>=24,"desajuste con Blender en hueco "+i);
        }finally{UnityEngine.Object.DestroyImmediate(m);}
    }
    static void VerificarRaya(){
        var m=new Mesh();
        try{
            m.vertices=new Vector3[40];
            m.triangles=new int[60];
            CarrilSapo.OcultarMarcas(m,true);
            Comprobar(m.GetIndexCount(0)==24,"ocultar solo los tres pares de franjas");
            CarrilSapo.OcultarMarcas(m,false);
            Comprobar(m.GetIndexCount(0)==60,"restaurar el tapete");
        }finally{UnityEngine.Object.DestroyImmediate(m);}
        Comprobar(CarrilSapo.Ritmo(.12f)<CarrilSapo.Ritmo(1),"ritmo según fuerza");
        foreach(float fuerza in new[]{.12f,.65f,.94f,1f})
        foreach(float lado in new[]{-170f,0,170})
        foreach(float pulso in new[]{-44f,0,44}){
            var meta=Argolla.ApuntarJugador(lado,fuerza,pulso,false);
            float x=CarrilSapo.Pendiente(lado,fuerza,pulso)*(meta.y-Argolla.Inicio.z);
            Comprobar(Mathf.Abs(x-meta.x)<.0001f,"rumbo sin asistencia");
        }
        Debug.Log("Sapo · 36 rumbos, ritmo y retorno del tapete OK");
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
                var t=new TandaSapo();
                var a=t.Lanzar(Argolla.Apuntar((i-21)*6,.12f+.02f*j,0));
                for(int cuadro=0;cuadro<180 && !a.fin;cuadro++){
                    t.Avanzar(1f/60);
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
    static void VerificarTandas(){
        var azar=new System.Random(6398);
        int golpes=0,empujadas=0,multiples=0;
        var a=new TandaSapo();
        var b=new TandaSapo();
        for(int serie=0;serie<400;serie++){
            int puntos=0;
            for(int i=0;i<6;i++){
                var meta=serie==0?new Vector2(0,Argolla.Centro):
                    new Vector2((float)azar.NextDouble()*.55f+.08f,(float)azar.NextDouble()*.85f-.45f);
                var ficha=a.Lanzar(meta);
                b.Lanzar(meta);
                for(int j=0;j<90 && a.EnJuego;j++)a.Avanzar(1f/20);
                for(int j=0;j<270 && b.EnJuego;j++)b.Avanzar(1f/60);
                Comprobar(!a.EnJuego && a.Tiempo<3.4f && ficha.fin,"reposo "+serie+" "+i);
                Comprobar(a.Premio==b.Premio && a.Choques==b.Choques,"choques y FPS");
                int entradas=0;
                for(int j=0;j<=i;j++){
                    Comprobar(a[j].posicion==b[j].posicion && a[j].fin,"posición final "+serie+"/"+i+"/"+j);
                    entradas+=a[j].puntos;
                }
                golpes+=a.Choques;
                if(a.Premio>ficha.puntos){
                    empujadas++;
                    if(ficha.puntos>0)multiples++;
                }
                puntos+=a.Premio;
                Comprobar(puntos==entradas && a.Puntos==puntos,"conteo por lanzamiento");
                Comprobar(a.Completa==(i==5),"seis argollas");
                a.Avanzar(1);
                Comprobar(a.Puntos==puntos && !a.EnJuego,"doble conteo");
            }
            if(serie==0)Comprobar(puntos==300,"seis bocas");
            bool rechazo=false;
            try{a.Lanzar(Vector2.zero);}catch(InvalidOperationException){rechazo=true;}
            Comprobar(rechazo,"séptima argolla");
            a.Recoger();b.Recoger();
            Comprobar(a.Cantidad==0 && a.Puntos==0 && a[0]==null,"limpiar entre turnos");
        }
        Debug.Log($"Sapo · 400 tandas, {golpes} choques, {empujadas} tiros con fichas previas anotadas, {multiples} múltiples");
        Comprobar(golpes>0 && empujadas>0,"carambolas");
    }
    static void PrecisionBocas(){
        var t=new TandaSapo();
        for(int blanco=0;blanco<4;blanco++){
            var plaza=blanco==0?MesaSapo.Siloe:blanco==3?MesaSapo.Doble:Alameda;
            int premio=blanco>=2?80:50;
            var rng=new System.Random(337);
            int libres=0,guiados=0;
            for(int i=0;i<500;i++){
                float lado=(blanco==2?80:0)+((float)rng.NextDouble()-.5f)*24;
                float fuerza=(blanco==3?.92f:.65f)+((float)rng.NextDouble()-.5f)*.08f;
                float pulso=(float)rng.NextDouble()*48-24;
                for(int ayuda=0;ayuda<2;ayuda++){
                    t.Recoger(plaza);
                    var a=t.Lanzar(Argolla.ApuntarJugador(lado,fuerza,pulso,ayuda==1,plaza));
                    t.Avanzar(4);
                    if(a.puntos!=premio)continue;
                    if(ayuda==0)libres++;else guiados++;
                }
            }
            Comprobar(libres>0 && guiados>libres && guiados<300,"margen de puntería "+blanco);
            Debug.Log($"Sapo precisión · blanco {blanco}, libres {libres}, guiados {guiados} de 500");
        }
    }
    static void VerificarGuia(){
        int libres=0,guiados=0;
        var rng=new System.Random(506);
        for(int i=0;i<600;i++){
            var punto=i%3==0?new Vector2(0,Argolla.Centro):Argolla.Hueco(i%13);
            float dedo=punto.x/.006f+16*((float)rng.NextDouble()-.5f);
            float fuerza=.65f+(punto.y-Argolla.Centro)/2.15f+.08f*((float)rng.NextDouble()-.5f);
            float pulso=(float)rng.NextDouble()*64-32;
            var libre=Argolla.ApuntarJugador(dedo,fuerza,pulso,false);
            Comprobar(libre==Argolla.Apuntar(dedo,fuerza,pulso),"guía apagada");
            if(Tirar(libre).puntos>0)libres++;
            if(Tirar(Argolla.ApuntarJugador(dedo,fuerza,pulso,true)).puntos>0)guiados++;
        }
        Debug.Log($"Sapo · 600 gestos simulados, {libres} con puntos sin guía, {guiados} con guía");
        Comprobar(guiados>libres && guiados<600,"precisión de la ayuda");
    }
    static void ProbarAlameda(){
        VerificarMesa(Alameda);
        var tanda=new TandaSapo();
        int directos=0;
        for(int i=-3;i<11;i++){
            var boca=Argolla.BocaCercana(new Vector2((i+2)*.5f,0),Alameda);
            Vector2 meta=i<0?boca.objetivo:Argolla.Hueco(i,Alameda);
            float fuerza=.65f+(meta.y-Argolla.Centro)/2.15f;
            var mira=Argolla.ApuntarJugador(meta.x/.006f,fuerza,0,true,Alameda);
            int premio=i<0?(i==-2?50:80):Argolla.Valor(i);
            tanda.Recoger(Alameda);
            var ficha=tanda.Lanzar(mira);
            tanda.Avanzar(4);
            if(ficha.rebotes==0 && tanda.Premio==premio && fuerza<=1 && fuerza>=.12f)directos++;
            else Debug.Log($"Revisar Alameda {i}, mira {mira}, fuerza {fuerza}, puntos {ficha.puntos}, impacto {ficha.impacto}");
        }
        Debug.Log($"Sapo Alameda · {directos}/14 directos");
        Comprobar(directos==14,"blancos Alameda");
        // El usuario ve porcentajes redondeados en el teléfono.
        foreach(int gesto in new[]{-80,0,80}){
            tanda.Recoger(Alameda);
            var mira=Argolla.ApuntarJugador(gesto,.65f,0,true,Alameda);
            tanda.Lanzar(mira);
            tanda.Avanzar(4);
            Comprobar(tanda.Premio==(gesto==0?50:80),"referencia visible Alameda");
        }
        var rng=new System.Random(423);
        var espejo=new TandaSapo();
        int centros=0,lados=0,choques=0,puntos=0;
        for(int serie=0;serie<240;serie++){
            tanda.Recoger(Alameda);
            espejo.Recoger(Alameda);
            int total=0;
            for(int i=0;i<6;i++){
                var meta=Argolla.Rival(rng,serie%11,serie%100,serie%5+1,Alameda);
                var ficha=tanda.Lanzar(meta);
                espejo.Lanzar(meta);
                while(tanda.EnJuego)tanda.Avanzar(1f/20);
                while(espejo.EnJuego)espejo.Avanzar(1f/60);
                Comprobar(tanda.Tiempo<3.4f && ficha.fin,"atasco Alameda "+meta);
                Comprobar(tanda.Premio==espejo.Premio && tanda.Choques==espejo.Choques,"FPS Alameda");
                total+=tanda.Premio;
                choques+=tanda.Choques;
                if(ficha.puntos==50)centros++;
                if(ficha.puntos==80)lados++;
            }
            Comprobar(tanda.Completa && tanda.Puntos==total,"suma Alameda");
            puntos+=total;
        }
        Comprobar(centros>0 && lados>0 && choques>0,"variedad de tiros Alameda");
        Debug.Log($"Sapo Alameda · 240 tandas, {centros} centros, {lados} laterales, {choques} choques, media CPU {puntos/1440f:F2}");
    }
    static void ProbarPared(){
        VerificarMesa(MesaSapo.Doble);
        foreach(MesaSapo mesa in Enum.GetValues(typeof(MesaSapo))){
            foreach(int lado in new[]{-1,1}){
                foreach(bool guia in new[]{false,true}){
                    var t=new TandaSapo();
                    t.Recoger(mesa);
                    var ficha=t.Lanzar(Argolla.ApuntarJugador(lado*47,.94f,0,guia,mesa));
                    t.Avanzar(4);
                    Comprobar(ficha.puntos==40 && ficha.rebotes==0 && t.Puntos==40,"pared "+mesa);
                    t.Lanzar(Argolla.Apuntar(lado*62,.94f,0));
                    t.Avanzar(4);
                    Comprobar(t.Premio!=40,"fuera del aro en pared");
                }
            }
        }
        var alta=Mathf.Round(Argolla.FuerzaAlta*100)/100;
        for(int i=0;i<Argolla.Huecos+2;i++){
            var t=new TandaSapo();
            t.Recoger(MesaSapo.Doble);
            var meta=i<Argolla.Huecos?Argolla.Hueco(i):Argolla.ApuntarJugador(0,i==Argolla.Huecos?.65f:alta,0,true,MesaSapo.Doble);
            int premio=i<Argolla.Huecos?Argolla.Valor(i):i==Argolla.Huecos?50:80;
            var ficha=t.Lanzar(meta);
            t.Avanzar(4);
            Comprobar(ficha.puntos==premio && ficha.rebotes==0,"doble "+i+" premio "+ficha.puntos);
        }
        Debug.Log($"Sapo · pared en tres mesas y doble a {alta:P0} verificados");
    }
    public static void Ejecutar(){
        for(int z=0;z<LigaSapo.Zonas;z++)VerificarMesa(LigaSapo.Mesa(z),PiezasPatio.Escenarios[z]);
        ProbarPared();
        PrecisionBocas();
        ProbarAlameda();
        VerificarGuia();
        VerificarTandas();
        VerificarRaya();
        VerificarMesa();
        ProbarRebotes();
        var mitad=new Vector2(.082f,0);
        Comprobar(Argolla.Vuelca(new Vector2(.075f,0),Vector2.zero),"sin apoyo");
        Comprobar(!Argolla.Vuelca(mitad,Vector2.zero) && Argolla.Vuelca(mitad,Vector2.left*.12f),"impulso entrante");
        Comprobar(!Argolla.Vuelca(mitad,Vector2.right*.12f) && !Argolla.Vuelca(mitad,Vector2.left),"salida o cruce rápido");
        var bordeReal=Argolla.Apuntar(-123,.40f,0);
        foreach(int fps in new[]{30,60}){
            var ficha=Tirar(bordeReal,fps);
            Comprobar(ficha.puntos==20 && ficha.Inclinacion!=Quaternion.identity,"caída tras rebote "+fps);
        }
        Debug.Log("Sapo · apoyo y caída OK");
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
