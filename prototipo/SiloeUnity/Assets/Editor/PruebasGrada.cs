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
            var camara=Quaternion.Euler(46,12,0);
            for(int fama=0;fama<=2;fama++){
                for(int nivel=0;nivel<=2;nivel++){
                    grada.EnCancha(0,1);
                    grada.EnPatio(camara,0,false);
                    grada.Recibir(0,1,fama,nivel);
                    for(int j=0;j<80;j++){
                        grada.Actualizar(.05f,0,0);
                        grada.AnimarClientes(camara,.05f);
                    }
                    var gente=root.GetComponentsInChildren<SkinnedMeshRenderer>();
                    int extra=fama<2?0:2+nivel;
                    Verificar(gente.Length==4+extra,"clientes por fama en la vista previa");
                    foreach(var piel in gente){
                        Verificar(piel.name!=Tejo.Nombres[0] && piel.name!=Tejo.Nombres[1],"jugadores repetidos");
                        foreach(var b in piel.bones)
                            Verificar(Mathf.Abs(Quaternion.Dot(b.rotation,b.rotation)-1)<.001f,"giro de clientes");
                    }
                    grada.RetirarClientes();
                    Verificar(root.GetComponentsInChildren<SkinnedMeshRenderer>().Length==4,"retirar clientes");
                }
            }
            grada.EnCancha(0,1);
            Debug.Log("Clientes OK · nueve combinaciones de fama y ampliaciones, retirada y poses");
            var todos=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Verificar(todos.Length==LigaSiloe.Total+4 && todos.Length==Grada.Vera+1,"elenco");
            foreach(var actor in todos)Verificar(actor.bones.Length==13 && actor.sharedMaterial.mainTexture,actor.name);
            for(int a=0;a<LigaSiloe.Total;a++)for(int b=0;b<LigaSiloe.Total;b++){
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
            var movimientos=new System.Collections.Generic.HashSet<Vector3>();
            for(int id=0;id<LigaSiloe.Total;id++){
                Verificar(Grada.Paso(id,.25f)==Vector3.zero && Grada.Paso(id,1.85f)==Vector3.zero,"anclaje");
                Verificar(movimientos.Add(Grada.Paso(id,.88f)),"paso de victoria repetido");
            }
            var puestos=new int[4];
            for(int j=0;j<LigaSiloe.Total;j++)for(int rival=0;rival<LigaSiloe.Total;rival++){
                if(j==rival)continue;
                grada.Presentar(j,rival,2);
                grada.AnimarPareja(.03f,.8f,820);
                Verificar(root.GetComponentsInChildren<SkinnedMeshRenderer>().Length==2,"tarima");
                for(int zona=0;zona<3;zona++)for(int paso=0;paso<5;paso++){
                    int anterior=-1;
                    for(int nivel=1;nivel<=20;nivel++){
                        Grada.Publico(puestos,j,rival,nivel,paso,zona==1,zona==2);
                        int vistos=(1<<j)|(1<<rival),orden=0;
                        foreach(int id in puestos){
                            Verificar(id>=0 && id<LigaSiloe.Total && (vistos&(1<<id))==0,"grada sin duplicados");
                            vistos|=1<<id;
                            orden=orden*LigaSiloe.Total+id;
                        }
                        Verificar(orden!=anterior,"rotación por nivel");
                        anterior=orden;
                    }
                }
                grada.EnCancha(j,rival,5,3,true);
                for(int k=0;k<4;k++)Verificar(grada.Banco(k)>=0 && grada.Banco(k)<Sonidos.Actores.Length,"banco de audio");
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
            for(int lado=0;lado<2;lado++){
                grada.ReaccionSapo(lado,50,true,false,false);
                for(int k=0;k<25;k++)grada.Actualizar(1f/30,0,0);
                for(int i=0;i<4;i++){
                    string nombre=i%2==lado?"Fiesta":"Asombro";
                    Verificar(actores[i].sharedMaterial.mainTexture.name==nombre,"boca y grada "+i);
                }
                grada.ReaccionSapo(lado,0,false,true,false);
                for(int i=0;i<4;i++)
                    Verificar(grada.Accion(i)==(i%2==lado?G.Lamento:G.Asombro),"choque sin puntos");
                grada.ReaccionSapo(lado,30,false,true,false);
                for(int i=0;i<4;i++)
                    Verificar(grada.Accion(i)==(i%2==lado?G.Festejar:G.Asombro),"carambola y grada");
            }
            grada.EnCancha(0,Grada.Ines);
            Verificar(root.GetComponentsInChildren<SkinnedMeshRenderer>().Length==4,"grada de Salento");
            grada.Presentar(0,Grada.Ines,2);
            grada.AnimarPareja(.03f,.7f,600);
            Verificar(root.GetComponentsInChildren<SkinnedMeshRenderer>().Length==2,"tarima de Inés");
            foreach(int rival in new[]{Grada.Mauro,Grada.Vera}){
                grada.EnCancha(0,rival);
                grada.ReaccionSapo(1,30,true,false,false);
                Verificar(grada.Accion(2)==G.Festejar && grada.Accion(1)==G.Asombro,"anfitrión a la derecha");
            }
            Debug.Log("Siloe OK: 240 parejas, 20 personajes, 4 espectadores y reacciones.");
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
