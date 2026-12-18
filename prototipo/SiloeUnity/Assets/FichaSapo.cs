using UnityEngine;
using UnityEngine.Rendering;

// Una arandela hueca biselada. Los destellos pintados giran con la pieza.
public static class FichaSapo {
    public static Transform Crear(Transform mesa,bool sombra){
        const int n=36;
        float[] radio=sombra?new[]{0f,1f}:new[]{.54f,.54f,.62f,.9f,1f,1f,.9f,.54f};
        float[] altura=sombra?new[]{0f,0f}:new[]{-.17f,.12f,.20f,.20f,.11f,-.11f,-.17f,-.17f};
        var vertices=new Vector3[n*radio.Length];
        var color=new Color32[vertices.Length];
        var indices=new int[6*n*(radio.Length-1)];
        int k=0;
        for(int j=0;j<radio.Length;j++){
            for(int i=0;i<n;i++){
                int a=n*j+i,b=n*j+(i+1)%n;
                float t=i*2*Mathf.PI/n;
                vertices[a]=new Vector3(radio[j]*Mathf.Cos(t),altura[j],radio[j]*Mathf.Sin(t))*Argolla.Radio;
                bool brillo=i%18<4;
                color[a]=sombra?new Color32(73,37,31,0):
                    j==0 || j>=5?new Color32(85,28,24,0):
                    j==1 || j==4?new Color32(214,88,17,0):
                    brillo?new Color32(255,255,223,0):new Color32(255,204,38,0);
                if(j==0)continue;
                indices[k++]=a-n;indices[k++]=a;indices[k++]=b;
                indices[k++]=b;indices[k++]=b-n;indices[k++]=a-n;
            }
        }
        var objeto=new GameObject(sombra?"Sombra":"Argolla");
        objeto.layer=EstacionesPatio.Capa;
        objeto.transform.SetParent(mesa,false);
        objeto.AddComponent<MeshFilter>().sharedMesh=new Mesh{vertices=vertices,colors32=color,triangles=indices};
        var r=objeto.AddComponent<MeshRenderer>();
        r.sharedMaterial=mesa.parent.GetComponent<MeshRenderer>().sharedMaterial;
        r.shadowCastingMode=ShadowCastingMode.Off;
        r.receiveShadows=false;
        return objeto.transform;
    }
}
