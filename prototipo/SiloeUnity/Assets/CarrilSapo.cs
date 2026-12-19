using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

public static class CarrilSapo {
    const int FranjasFlechas=6;
    public static float Pendiente(float lateral,float fuerza,float pulso){
        var tiro=Argolla.Apuntar(lateral,fuerza,pulso);
        return tiro.x/(tiro.y-Argolla.Inicio.z);
    }
    public static float Ritmo(float fuerza)=>Mathf.Lerp(.8f,1.85f,fuerza);
    // Las seis franjas finales forman las tres marcas de reposo del tapete.
    public static void OcultarMarcas(Mesh m,bool ocultar){
        var tramo=m.GetSubMesh(0);
        tramo.indexCount=(m.vertexCount/4-(ocultar?FranjasFlechas:0))*6;
        m.SetSubMesh(0,tramo,MeshUpdateFlags.DontRecalculateBounds);
    }
    public static void Encuadrar(Camera cam,Transform mesa,float viaje){
        // Mantener la raya en pantalla al cambiar de proporción. La cámara
        // recorre un arco hasta el borde superior para revelar las entradas.
        float alto=400/cam.aspect;
        var centro=mesa.TransformPoint(Vector3.up*Argolla.Tabla);
        float inclinacion=Mathf.Lerp(6.4f,45,viaje);
        float radio=Mathf.Lerp(7.90f,4.6f,viaje);
        float focal=Mathf.Lerp(Mathf.Min(.85f*alto,780),850,viaje);
        float ajuste=Mathf.Atan(Mathf.Lerp(.084f,.04f,viaje)*alto/focal)*Mathf.Rad2Deg;
        var eje=mesa.rotation*Quaternion.Euler(inclinacion,0,0);
        cam.orthographic=false;
        cam.fieldOfView=2*Mathf.Atan(alto*.5f/focal)*Mathf.Rad2Deg;
        cam.transform.SetPositionAndRotation(centro-eje*Vector3.forward*(radio*EstacionesPatio.EscalaSapo),
            eje*Quaternion.Euler(ajuste,0,0));
    }

    // Tapete desplegable sobre la zona de ampliación, sólo durante el duelo.
    public static Mesh Desplegar(Transform mesa){
        var v=new List<Vector3>();
        var c=new List<Color32>();
        var indices=new List<int>();
        Color32 jade=new Color32(5,118,107,0),oscuro=new Color32(7,86,80,0),
            oro=new Color32(255,192,42,0),tiza=new Color32(255,241,195,0);
        void Franja(float x,float z,float ancho,float fondo,float y,Color32 color,float sesgo=0){
            int n=v.Count;
            for(int i=0;i<4;i++){
                float lado=i==1 || i==2?.5f:-.5f;
                v.Add(new Vector3(x+lado*ancho,y+.009f,z+lado*sesgo+(i<2?-.5f:.5f)*fondo));
                c.Add(color);
            }
            indices.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
        }
        const float linea=Argolla.Linea;
        Franja(0,-3.86f,2.04f,5.48f,.012f,oscuro);
        Franja(0,-2.49f,1.9f,2.53f,.016f,jade);
        Franja(0,linea,2.04f,.096f,.023f,tiza);
        Franja(0,linea-.084f,2.04f,.036f,.023f,oro);
        for(int lado=-1;lado<=1;lado+=2){
            Franja(lado*.93f,-3.86f,.025f,5.39f,.019f,oro);
            for(int i=0;i<5;i++)
                Franja(lado*.824f,linea+.5f*(i+1),.183f,.032f,.021f,tiza);
        }
        for(int lado=-1;lado<=1;lado+=2)
            for(int i=0;i<3;i++)
                Franja(lado*.107f,linea+.81f-.232f*i,.214f,.07f,.022f,Color32.Lerp(jade,tiza,.22f),-lado*.117f);
        var o=new GameObject("Raya de tiro · 3,50 m");
        o.transform.SetParent(mesa,false);
        o.layer=EstacionesPatio.Capa;
        o.AddComponent<MeshFilter>().sharedMesh=new Mesh{vertices=v.ToArray(),colors32=c.ToArray(),triangles=indices.ToArray()};
        var r=o.AddComponent<MeshRenderer>();
        r.sharedMaterial=mesa.parent.GetComponent<MeshRenderer>().sharedMaterial;
        r.shadowCastingMode=ShadowCastingMode.Off;
        r.receiveShadows=false;
        return o.GetComponent<MeshFilter>().sharedMesh;
    }
    // Las flechas quedan tono sobre tono para no competir con el rumbo del tiro.
    public static void Colorear(Mesh carril,int zona){
        var c=carril.colors32;
        Color32 fondo=zona==0?new Color32(101,28,52,0):zona==2?new Color32(23,32,72,0):new Color32(7,86,80,0);
        Color32 frente=zona==0?new Color32(154,46,52,0):zona==2?new Color32(49,63,120,0):new Color32(5,118,107,0);
        for(int i=0;i<4;i++){c[i]=fondo;c[i+4]=frente;}
        var flecha=Color32.Lerp(frente,new Color32(255,241,195,0),.22f);
        for(int i=c.Length-FranjasFlechas*4;i<c.Length;i++)c[i]=flecha;
        carril.colors32=c;
    }
}
