using UnityEngine;

// En la ruta s es la profundidad proyectada de Blender. Cada pieza vive en el
// mismo diorama que la carretera. No se crean cámaras ni colliders adicionales.
public sealed partial class Cali {
    static readonly int RelojRuta=Shader.PropertyToID("_RelojRuta");
    readonly Transform[] transito=new Transform[8];
    readonly Transform[] peatones=new Transform[5];
    readonly Transform[] mariposas=new Transform[6];
    readonly Transform[] cabinas=new Transform[3];
    static readonly Vector2[] plazas={
        new Vector2(-113,77),new Vector2(0,659),new Vector2(-28,1163),
        new Vector2(29,1683),new Vector2(-23,2207)
    };
    static readonly Vector2[] flores={
        new Vector2(90,275),new Vector2(-115,575),new Vector2(103,1194),
        new Vector2(-103,1703),new Vector2(81,1737),new Vector2(-91,2220)
    };
    Material movimiento;
    float estacionCampero,relojCalle;

    Transform Figura(string nombre){
        var go=Pieza("Ruta"+nombre,Maqueta);
        go.GetComponent<MeshRenderer>().sharedMaterial=movimiento;
        return go.transform;
    }
    Transform Otra(Transform modelo)=>Object.Instantiate(modelo,Maqueta,false);
    void PrepararVida(){
        movimiento=new Material(Resources.Load<Shader>("VidaRuta"));
        cabinas[0]=Figura("Cabina");
        for(int i=1;i<cabinas.Length;i++)cabinas[i]=Otra(cabinas[0]);
        transito[0]=Figura("Chiva");
        transito[1]=Figura("Frutera");
        for(int i=2;i<transito.Length;i++)transito[i]=Otra(transito[i%2]);
        peatones[0]=Figura("Mensajero");
        peatones[1]=Figura("Cafetero");
        peatones[2]=Otra(peatones[1]);
        peatones[3]=Otra(peatones[0]);
        peatones[4]=Figura("Florista");
        var puesto=Figura("Tinto");
        puesto.localPosition=new Vector3(-79,3.6f,1161/Pendiente);
        puesto.localRotation=Quaternion.Euler(0,-17,0);
        mariposas[0]=Figura("Mariposa");
        for(int i=1;i<mariposas.Length;i++)mariposas[i]=Otra(mariposas[0]);
    }
    // El tránsito sale y entra bajo las plataformas de cada pueblo.
    static float Tunel(float s,float inicio,float fin){
        return Mathf.Clamp01(Mathf.Min(s-inicio,fin-s)/23);
    }
    static float BajoPlaza(float s){
        if(s>3205)return Mathf.Clamp01((s-3205)/22);
        if(s>2600)return Tunel(s,2690,2850);
        if(s>2168)return Tunel(s,2168,2350);
        if(s>1500)return Tunel(s,1650,1815);
        if(s>1000)return Tunel(s,1130,1220);
        return Tunel(s,636,785);
    }
    void Trafico(){
        float ceder=0;
        for(int i=0;i<transito.Length;i++){
            var coche=transito[i];
            float s=3226-Mathf.Repeat(3226-326-i*421+relojCalle*32,3368);
            float tunel=BajoPlaza(s);
            bool activo=tunel<1 && ALaVista(s,52);
            if(coche.gameObject.activeSelf!=activo)coche.gameObject.SetActive(activo);
            if(!activo)continue;
            // A la altura del campero, dos carriles estrechos con margen para los espejos.
            float cruce=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(40,98,Mathf.Abs(s-estacionCampero)));
            ceder=Mathf.Max(ceder,cruce);
            coche.localScale=Vector3.one*Mathf.Lerp(.98f,.66f,cruce);
            SobreCalzada(coche,s,-8.8f*cruce,true,2.55f-tunel*42);
        }
        campero.localScale=Vector3.one*Mathf.Lerp(1,.57f,ceder);
        SobreCalzada(campero,estacionCampero,8.8f*ceder,false,1.25f);
    }
    float centroVisible,radioVisible;
    bool ALaVista(float s,float margen)=>Mathf.Abs(s-centroVisible)<radioVisible+margen;
    public void AnimarCalle(float dt,bool fija){
        if(!fija)relojCalle+=Mathf.Min(.1f,dt);
        tinta.SetFloat(RelojRuta,relojCalle);
        movimiento.SetFloat(RelojRuta,relojCalle);
        centroVisible=Vector3.Dot(cam.transform.localPosition,cam.transform.up);
        radioVisible=cam.orthographicSize;
        Trafico();
        // La cabina completa sale del encuadre antes de reaparecer al otro lado.
        for(int i=0;i<cabinas.Length;i++){
            float x=Mathf.Repeat(151+165*i+relojCalle*14,495)-247.5f;
            var vagon=cabinas[i];
            vagon.localPosition=new Vector3(x,145+.2f*x,2254/Pendiente)-giro*Vector3.forward*94;
            vagon.localRotation=Quaternion.Euler(0,0,2.2f*Mathf.Sin(relojCalle*2.1f+i));
        }
        float paso=relojCalle*.8f;
        for(int i=0;i<peatones.Length;i++){
            var p=plazas[i];
            if(!ALaVista(p.y,60))continue;
            float sentido=i%2==0?1:-1;
            float x=p.x+sentido*(i==0?12:24)*Mathf.Sin(paso);
            float angulo=-sentido*62*Mathf.Clamp(Mathf.Cos(paso)*3,-1,1);
            var vecino=peatones[i];
            vecino.localPosition=new Vector3(x,3.55f+.6f*Mathf.Abs(Mathf.Sin(relojCalle*6.6f)*Mathf.Cos(paso)),p.y/Pendiente);
            vecino.localRotation=Quaternion.Euler(0,angulo,0);
        }
        for(int i=0;i<mariposas.Length;i++){
            var p=flores[i];
            if(!ALaVista(p.y,90))continue;
            float t=relojCalle*1.3f+2*i;
            var b=mariposas[i];
            b.localPosition=new Vector3(p.x+17*Mathf.Sin(t),42+9*Mathf.Cos(t*1.7f),(p.y+7*Mathf.Sin(2*t))/Pendiente);
            b.localRotation=Quaternion.Euler(-21,52*Mathf.Cos(t),13);
        }
    }
}
