using UnityEngine;
using G=Grada.Gesto;

public static class PruebasGrada {
    static void Verificar(bool ok,string mensaje){
        if(!ok)throw new System.Exception("Grada: "+mensaje);
    }
    public static void Ejecutar(){
        for(int i=0;i<4;i++){
            bool aliado=i==0 || i==2;
            Verificar(Grada.Elegir(i,0,Tiro.Golpe.Bocin,9)==G.Festejar,"moñona");
            Verificar(Grada.Elegir(i,0,Tiro.Golpe.Bocin,6)==(aliado?G.Festejar:G.Asombro),"embocinada");
            Verificar(Grada.Elegir(i,1,Tiro.Golpe.Borde,3)==(aliado?G.Asombro:G.Festejar),"mecha rival");
            Verificar(Grada.Elegir(i,1,Tiro.Golpe.Piso,0)==(aliado?G.Asentir:G.Lamento),"tiro corto");
            Verificar(Grada.Elegir(i,0,Tiro.Golpe.Tejo,0)!=G.Festejar,"choque");
        }
        var root=new GameObject("Validar grada");
        var mat=new Material(Resources.Load<Shader>("Siloe"));
        try{
            var grada=new Grada(root.transform,mat);
            var actores=root.GetComponentsInChildren<SkinnedMeshRenderer>();
            Verificar(actores.Length==4,"cantidad de personajes");
            var todos=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Verificar(todos.Length==6,"elenco");
            for(int a=0;a<6;a++)for(int b=0;b<6;b++){
                if(a==b)continue;
                grada.EnCancha(a,b);
                var publico=root.GetComponentsInChildren<SkinnedMeshRenderer>();
                Verificar(publico.Length==4,"cuatro espectadores");
                foreach(var piel in publico){
                    string id=piel.name.ToUpperInvariant();
                    Verificar(id!=Tejo.Nombres[a] && id!=Tejo.Nombres[b],"personaje duplicado "+id);
                    Verificar(piel.bones.Length==13 && piel.sharedMaterial.mainTexture,id);
                }
                foreach(int turno in new[]{0,1}){
                    grada.Impacto(turno,Tiro.Golpe.Bocin,9);
                    for(int k=0;k<21;k++)grada.Actualizar(1f/30,0,0);
                    for(int i=0;i<4;i++)Verificar(grada.Accion(i)==G.Festejar && grada.Frente(i).y>1,"celebración");
                }
            }
            for(int j=0;j<6;j++)for(int rival=6;rival<Tejo.Nombres.Length;rival++){
                grada.Presentar(j,rival,2);
                grada.AnimarPareja(.03f,.8f,820);
                Verificar(root.GetComponentsInChildren<SkinnedMeshRenderer>().Length==1,"tarima con invitado");
                grada.EnCancha(j,rival);
                Verificar(root.GetComponentsInChildren<SkinnedMeshRenderer>().Length==4,"grada de Alameda");
            }
            grada.EnCancha(0,1);
            for(int k=0;k<22;k++)grada.Actualizar(1f/30,0,0);
            foreach(var a in actores){
                Verificar(a.bones.Length==13 && a.sharedMesh.bindposes.Length==13,a.name);
                foreach(var w in a.sharedMesh.boneWeights)
                    Verificar(Mathf.Abs(1-w.weight0-w.weight1)<.001f && w.boneIndex0<13 && w.boneIndex1<13,"pesos");
            }
            grada.Actualizar(1f/30,0,0);
            var reposo=grada.Frente(0);
            grada.Impacto(0,Tiro.Golpe.Bocin,9);
            float salto=0;
            for(int i=0;i<75;i++){
                grada.Actualizar(1f/30,0,0);
                salto=Mathf.Max(salto,grada.Frente(0).y-reposo.y);
                foreach(var a in actores)foreach(var b in a.bones)
                    Verificar(b.position.sqrMagnitude<25 && Mathf.Abs(Quaternion.Dot(b.rotation,b.rotation)-1)<.001f,"pose");
            }
            Verificar(salto>.08f,"salto");
            for(int i=0;i<4;i++)Verificar(grada.Accion(i)==G.Respirar,"retorno a reposo");
            void Laminas(Tiro.Golpe golpe,int premio,string a,string b){
                grada.Impacto(0,golpe,premio);
                for(int k=0;k<75;k++){
                    grada.Actualizar(1f/30,0,0);
                    if(k!=23 && k!=74)continue;
                    for(int i=0;i<4;i++){
                        var t=actores[i].sharedMaterial.mainTexture;
                        var nombre=k==74?"grada":(i==0 || i==2?a:b);
                        Verificar(t && t.name==nombre,actores[i].name+" esperaba "+nombre);
                    }
                }
            }
            Laminas(Tiro.Golpe.Bocin,9,"Fiesta","Fiesta");
            Laminas(Tiro.Golpe.Bocin,6,"Fiesta","Asombro");
            Laminas(Tiro.Golpe.Tejo,0,"Lamento","Asombro");
            grada.Impacto(1,Tiro.Golpe.Borde,0);
            for(int k=0;k<24;k++)grada.Actualizar(1f/30,0,0);
            Verificar(actores[1].sharedMaterial.mainTexture.name=="Asombro","sorpresa de El Mono");
            for(int turno=0;turno<=1;turno++){
                foreach(var golpe in new[]{Tiro.Golpe.Bocin,Tiro.Golpe.Piso}){
                    grada.Impacto(turno,golpe,golpe==Tiro.Golpe.Bocin?6:0);
                    for(int k=0;k<24;k++)grada.Actualizar(1f/30,0,0);
                    for(int i=0;i<4;i++){
                        bool aliado=(i==0 || i==2)==(turno==0);
                        string nombre=golpe==Tiro.Golpe.Piso?(aliado?"Lamento":"grada"):(aliado?"Fiesta":"Asombro");
                        Verificar(actores[i].sharedMaterial.mainTexture.name==nombre,"turno y pose de "+i);
                    }
                }
            }
            grada.Reposo();
            grada.Actualizar(1f/30,0,0);
            foreach(var a in actores)Verificar(a.sharedMaterial.mainTexture.name=="grada","reinicio");
            for(int ganador=0;ganador<2;ganador++){
                grada.Mano(ganador);
                for(int i=0;i<4;i++)Verificar(grada.Accion(i)==(i%2==ganador?G.Festejar:G.Lamento),"reacción a mano");
            }
            Debug.Log("Siloe OK: 30 duelos, 6 personajes, 4 espectadores, 78 huesos, reacciones y retorno a reposo.");
        }finally{
            foreach(var a in root.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
                Object.DestroyImmediate(a.sharedMesh);
                Object.DestroyImmediate(a.sharedMaterial);
            }
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(mat);
        }
    }
}
