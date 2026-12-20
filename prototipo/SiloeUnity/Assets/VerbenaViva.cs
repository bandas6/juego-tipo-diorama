using UnityEngine;
using System.Collections.Generic;

// Un único lote transparente para los halos, las polillas y el papel picado.
// La animación usa el reloj de la partida, incluido al detenerse en la pausa.
public sealed class VerbenaViva {
    static readonly int Tiempo=Shader.PropertyToID("_PatioSiloe");
    float reloj,edad=5,intensidad,lado;
    public void Actualizar(float dt){
        reloj+=dt;
        edad+=dt;
        Shader.SetGlobalVector(Tiempo,new Vector4(reloj,edad,intensidad,lado));
    }
    public void Celebrar(int equipo,int puntos,bool vuelco){
        edad=0;
        intensidad=puntos==9?1:vuelco?.78f:puntos==6?.55f:.36f;
        lado=equipo==0?-1:1;
    }
    public void Reiniciar(){
        edad=5;
        intensidad=0;
        Actualizar(0);
    }
    public static SortedDictionary<int,Bounds> Bombillos(Vector3[] v,Vector2[] uv){
        var luces=new SortedDictionary<int,Bounds>();
        for(int i=0;i<v.Length;i++){
            if(uv[i].x!=2)continue;
            int k=(int)uv[i].y;
            if(!luces.TryGetValue(k,out var b))b=new Bounds(v[i],Vector3.zero);
            b.Encapsulate(v[i]);
            luces[k]=b;
        }
        return luces;
    }
    public VerbenaViva(Transform padre,Vector3[] v,Vector2[] uv){
        Reiniciar();
        var puntos=new List<Vector3>();
        var esquinas=new List<Vector2>();
        var datos=new List<Vector2>();
        var caras=new List<int>();
        void Lamina(Vector3 p,int tipo,int indice){
            int n=puntos.Count;
            for(int i=0;i<4;i++){
                puntos.Add(p);
                esquinas.Add(new Vector2(i==0 || i==3?-1:1,i<2?-1:1));
                datos.Add(new Vector2(tipo,indice));
            }
            caras.Add(n);caras.Add(n+1);caras.Add(n+2);
            caras.Add(n);caras.Add(n+2);caras.Add(n+3);
        }
        foreach(var luz in Bombillos(v,uv)){
            var p=luz.Value.center;
            Lamina(p,0,luz.Key);
            if(luz.Key%3==1)Lamina(p,1,luz.Key);
        }
        for(int i=0;i<48;i++)Lamina(new Vector3(i%2==0?-1:1,1.15f,-.64f),2,i);
        var m=new Mesh{name="Aire de verbena"};
        m.SetVertices(puntos);
        m.SetUVs(0,esquinas);m.SetUVs(1,datos);m.SetTriangles(caras,0);
        m.bounds=new Bounds(new Vector3(0,1,-2),new Vector3(8,7,7));
        m.UploadMeshData(true);
        var go=new GameObject(m.name);
        go.transform.SetParent(padre,false);
        go.AddComponent<MeshFilter>().sharedMesh=m;
        var r=go.AddComponent<MeshRenderer>();
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        r.sharedMaterial=new Material(Resources.Load<Shader>("Aire"));
    }
}
