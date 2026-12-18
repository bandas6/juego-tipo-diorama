using UnityEngine;
using System.IO;
using System.Collections.Generic;

// Los clips ya contienen las transformaciones finales de cada hueso en el espacio del patio.
public sealed class Grada {
    public enum Gesto { Respirar, Seguir, Festejar, Asombro, Lamento, Asentir }
    struct Pose {
        public Vector3 p;
        public Quaternion q;
        public Pose(Vector3 p,Quaternion q){this.p=p;this.q=q;}
        public static Pose Mezcla(Pose a,Pose b,float f)=>
            new Pose(Vector3.Lerp(a.p,b.p,f),Quaternion.Lerp(a.q,b.q,f));
    }
    static Vector3 LeerVector(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
    // Cada lámina lleva el cuerpo completo. Al cambiar de dibujo sigue habiendo una sola piel.
    sealed class Laminas {
        readonly Texture reposo,fiesta,asombro,lamento;
        static Texture Cargar(string nombre){
            var textura=Resources.Load<Texture2D>(nombre);
            if(!textura)throw new InvalidDataException("Falta la lámina "+nombre);
            return textura;
        }
        public Laminas(){
            reposo=Cargar("grada");
            fiesta=Cargar("Poses/Fiesta");
            asombro=Cargar("Poses/Asombro");
            lamento=Cargar("Poses/Lamento");
        }
        public Texture Dibujo(Gesto gesto,float cuadro){
            if(gesto==Gesto.Festejar && cuadro>=3 && cuadro<25)return fiesta;
            if(gesto==Gesto.Asombro && cuadro>=1 && cuadro<19)return asombro;
            if(gesto==Gesto.Lamento && cuadro>=4 && cuadro<26)return lamento;
            return reposo;
        }
    }
    sealed class Actor {
        readonly Transform[] huesos;
        readonly Material material;
        readonly Laminas laminas;
        Texture actual;
        readonly Dictionary<Gesto,Pose[,]> clips=new Dictionary<Gesto,Pose[,]>();
        readonly int id;
        readonly Transform raiz;
        readonly Vector3 pies;
        readonly Quaternion frente;
        readonly float alto;
        public void Normal(){
            Visible(false);
            raiz.gameObject.layer=0;
            raiz.localScale=Vector3.one;
            raiz.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            gesto=Gesto.Respirar;
            fase=0;
        }
        public void EnTarima(bool izquierda,float x,float y,float h){
            raiz.gameObject.layer=Capa;
            float s=h/alto;
            bool espejo=izquierda!=(id<2 || Nuevo);
            raiz.localScale=new Vector3(s,s,espejo?-s:s);
            // Las posiciones de los huesos incluyen la ubicación original de la grada.
            var giro=espejo?Quaternion.Euler(0,180,0)*Quaternion.Inverse(frente):frente;
            raiz.SetLocalPositionAndRotation(new Vector3(x,y,0)-giro*Vector3.Scale(pies,raiz.localScale),giro);
            Visible(true);
        }
        public void Gesticular(Gesto g,float inicio){
            gesto=g;fase=inicio;
        }
        public bool Nuevo=>id>=4;
        public int Banco=>Nuevo?id-2:id;
        public void Visible(bool value)=>raiz.gameObject.SetActive(value);
        public void Situar(int puesto){
            bool izquierda=puesto<2;
            bool cerca=puesto==0 || puesto==3;
            bool espejo=izquierda!=(id==4);
            Vector3 p=puesto==0?new Vector3(-1.19f,0,-1.3f):
                puesto==1?new Vector3(-.91f,.07f,-.02f):
                puesto==2?new Vector3(.90f,.07f,.13f):new Vector3(1.18f,0,-1.34f);
            float altura=cerca?1.34f:1.40f;
            raiz.SetLocalPositionAndRotation(p-Vector3.up*.012f,Quaternion.Euler(0,izquierda?-16f:16f,0));
            raiz.localScale=new Vector3(espejo?-altura:altura,altura,altura);
            Visible(true);
        }
        readonly float fps;
        readonly float ritmo;
        float parpadeo;
        public Gesto gesto;
        public float fase;
        public Transform cabeza;
        public Actor(BinaryReader r,Transform padre,Material baseMaterial,int indice,int frecuencia,Laminas dibujos){
            laminas=dibujos;
            id=indice;
            fps=frecuencia;
            ritmo=id==0?1.06f:id==1?1.13f:id==2?.87f:id==4?.83f:id==5?1.09f:.96f;
            var go=new GameObject(r.ReadString());
            raiz=go.transform;
            raiz.SetParent(padre,false);
            int count=r.ReadInt32(),nv=r.ReadInt32(),ni=r.ReadInt32();
            huesos=new Transform[count];
            var bind=new Matrix4x4[count];
            for(int i=0;i<count;i++){
                var h=new GameObject(r.ReadString()).transform;
                h.SetParent(go.transform,false);
                h.localPosition=LeerVector(r);
                bind[i]=Matrix4x4.Translate(-h.localPosition);
                huesos[i]=h;
                if(h.name=="Cabeza")cabeza=h;
            }
            var v=new Vector3[nv];
            var uv=new Vector2[nv];
            var bw=new BoneWeight[nv];
            var idx=new int[ni];
            for(int i=0;i<nv;i++){
                v[i]=LeerVector(r);
                uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
                float w=r.ReadSingle();
                bw[i]=new BoneWeight{boneIndex0=r.ReadByte(),boneIndex1=r.ReadByte(),weight0=w,weight1=1-w};
            }
            for(int i=0;i<ni;i++)idx[i]=r.ReadUInt16();
            var mesh=new Mesh{name=go.name,vertices=v,uv=uv,triangles=idx,bindposes=bind,boneWeights=bw};
            mesh.RecalculateNormals();
            var skin=go.AddComponent<SkinnedMeshRenderer>();
            skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            skin.bones=huesos;
            skin.quality=SkinQuality.Bone2;
            skin.sharedMesh=mesh;
            var bounds=mesh.bounds;
            pies=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            alto=bounds.size.y;
            frente=Quaternion.FromToRotation((v[22]-v[0]).normalized,Vector3.right);
            bounds.Expand(.95f);
            skin.localBounds=bounds;
            material=new Material(baseMaterial);
            if(Nuevo){
                material.SetFloat("_Mode",4);
                material.mainTexture=Resources.Load<Texture2D>("Pareja");
            }
            skin.sharedMaterial=material;
            int acciones=r.ReadInt32();
            for(int a=0;a<acciones;a++){
                Gesto g=(Gesto)System.Enum.Parse(typeof(Gesto),r.ReadString());
                int n=r.ReadInt32();
                var poses=new Pose[n,count];
                for(int j=0;j<n;j++)for(int b=0;b<count;b++){
                    var p=LeerVector(r);
                    var q=new Quaternion(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                    poses[j,b]=new Pose(p,q);
                }
                clips.Add(g,poses);
            }
            if(!cabeza || clips.Count!=6)throw new InvalidDataException(go.name);
            parpadeo=1.4f+id*.71f;
        }
        Pose Muestra(Gesto g,float frame,int b){
            var poses=clips[g];
            int fin=poses.GetLength(0)-1;
            frame=Mathf.Clamp(frame,0,fin);
            int a=(int)frame;
            return Pose.Mezcla(poses[a,b],poses[Mathf.Min(a+1,fin),b],frame-a);
        }
        // Pequeños remates sobre los huesos de Blender, en el espacio local del personaje.
        Pose Remate(Pose pose,int hueso,float t){
            float signo=(id==2 || id==3 || id==5)?-1:1;
            float pulso=Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/20));
            float vaiven=Vaiven(t);
            bool pena=gesto==Gesto.Lamento;
            if(huesos[hueso]==cabeza){
                float giro;
                switch(id){
                    case 0:giro=9*vaiven;break;                 // El Flaco se ríe a saltos.
                    case 1:giro=-11*pulso;break;                // El Mono alza la barbilla.
                    case 2:giro=5*vaiven;break;                 // Gilberto aprueba con dos gestos.
                    case 3:giro=9*pulso;break;                  // Marleny ladea la cabeza.
                    case 4:giro=-6*pulso;break;                 // Efra desafía desde el ala del sombrero.
                    default:giro=8*vaiven;break;                // La Caleña sigue el ritmo.
                }
                pose.q=Quaternion.AngleAxis(signo*(pena?-giro:giro),Vector3.forward)*pose.q;
            }
            // Al fallar el contrincante, cada hincha hace su propio gesto de picardía.
            if(gesto==Gesto.Asentir && huesos[hueso]==cabeza)
                pose.q=Quaternion.AngleAxis((id%2==0?6:-7)*vaiven,Vector3.up)*pose.q;
            if(gesto==Gesto.Festejar || gesto==Gesto.Lamento){
                float lateral=id==5?.051f*vaiven:id==3?.024f*vaiven:0;
                float salto=id==0?.043f*Mathf.Abs(vaiven):id==1?.034f*pulso:0;
                pose.p+=Vector3.right*(alto*lateral)+Vector3.up*(alto*(pena?0:salto));
            }
            return pose;
        }
        static float Vaiven(float t)=>Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/20))*Mathf.Sin(t*.62f);
        public void Animar(float reloj,float dt,float atencion,float vista){
            float quieto=(reloj*fps*ritmo+id*13)%64;
            float espera=id==1?.015f:id==2?.095f:id==0?.060f:.145f;
            float frame=(fase-espera-.31f)*fps*ritmo;
            bool reaccion=gesto!=Gesto.Respirar && frame>=0;
            if(reaccion && frame>=clips[gesto].GetLength(0)-1){
                reaccion=false;
                gesto=Gesto.Respirar;
            }
            for(int b=0;b<huesos.Length;b++){
                var pose=Muestra(Gesto.Respirar,quieto,b);
                if(reaccion)pose=Remate(Muestra(gesto,frame,b),b,frame);
                else if(atencion>0)pose=Pose.Mezcla(pose,Muestra(Gesto.Seguir,atencion*17,b),atencion);
                // Transición de la anticipación al impacto, también al cancelar un tiro.
                var bone=huesos[b];
                var prev=new Pose(bone.localPosition,bone.localRotation);
                var final=Pose.Mezcla(prev,pose,1-Mathf.Exp(-dt*34));
                bone.SetLocalPositionAndRotation(final.p,final.q);
            }
            parpadeo-=dt;
            if(parpadeo<0)parpadeo=2.5f+Mathf.Repeat(reloj*1.63f+id*.91f,2.45f);
            var dibujo=Nuevo?null:laminas.Dibujo(gesto,frame);
            if(!Nuevo && actual!=dibujo){
                actual=dibujo;
                material.mainTexture=dibujo;
            }
            bool sorpresa=gesto==Gesto.Asombro && frame>=1 && frame<19;
            bool risa=gesto==Gesto.Festejar && frame>5+id%4 && frame<11+id%4;
            bool cerrar=parpadeo<.105f || (gesto==Gesto.Lamento && frame>7 && frame<16);
            float mirada=(id==2?-1:1)*atencion;
            float pupila=sorpresa?.80f:1;
            float ojos=risa?2:cerrar && !sorpresa?1:0;
            material.SetVector(Cara,new Vector4(mirada*1.9f,vista*2.8f,ojos,pupila));
            fase+=dt;
        }
    }
    static readonly int Cara=Shader.PropertyToID("_Cara");
    readonly Actor[] actores=new Actor[4],elenco=new Actor[6];
    float reloj,atencion;
    public Grada(Transform raiz,Material material){
        var laminas=new Laminas();
        void Leer(string archivo,int inicio,int cuantos){
            var data=Resources.Load<TextAsset>(archivo);
            using(var r=new BinaryReader(new MemoryStream(data.bytes))){
                int n=r.ReadInt32(),fps=r.ReadInt32();
                if(n!=cuantos)throw new InvalidDataException("Grada incompleta");
                for(int i=inicio;i<inicio+n;i++)elenco[i]=new Actor(r,raiz,material,i,fps,laminas);
                if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("Datos de grada sobrantes");
            }
            Resources.UnloadAsset(data);
        }
        Leer("GradaAnimada",0,4);
        Leer("ParejaAnimada",4,2);
        EnCancha(0,1);
    }
    public static Gesto Elegir(int i,int turno,Tiro.Golpe golpe,int premio){
        // El Flaco y Don Gilberto apoyan al jugador. El Mono y Marleny al rival. Los relevos apoyan según el puesto.
        bool aliado=(i==0 || i==2)==(turno==0);
        if(premio==9)return Gesto.Festejar;
        if(premio>0)return aliado?Gesto.Festejar:Gesto.Asombro;
        if(golpe==Tiro.Golpe.Piso)return aliado?Gesto.Lamento:Gesto.Asentir;
        if(golpe==Tiro.Golpe.Tejo || golpe==Tiro.Golpe.Madera || golpe==Tiro.Golpe.Borde)
            return i==1 || i==3?Gesto.Asombro:Gesto.Lamento;
        return aliado?Gesto.Asentir:Gesto.Respirar;
    }
    public void Impacto(int turno,Tiro.Golpe golpe,int premio){
        for(int i=0;i<4;i++){
            actores[i].gesto=Elegir(i,turno,golpe,premio);
            actores[i].fase=0;
        }
        Debug.Log($"Grada {golpe} +{premio}: {actores[0].gesto}, {actores[1].gesto}, {actores[2].gesto}, {actores[3].gesto}");
    }
    public void Mano(int ganador){
        // La mano solo existe cuando ambos discos se han detenido.
        for(int i=0;i<4;i++)actores[i].Gesticular(i%2==ganador?Gesto.Festejar:Gesto.Lamento,.26f);
    }
    float espera;
    int animador;
    public void Espera(float dt,bool decisiva){
        espera+=dt;
        if(decisiva)atencion=Mathf.MoveTowards(atencion,.58f,dt*5);
        if(espera<(decisiva?2.3f:3.65f))return;
        // Un hincha llama al de la otra orilla y este le responde algo después.
        int a=animador%4;
        actores[a].Gesticular(decisiva?Gesto.Asentir:Gesto.Festejar,.25f);
        actores[(a+2)%4].Gesticular(Gesto.Asentir,-.24f);
        espera=0;
        animador++;
    }
    public void Final(int resultado){
        for(int i=0;i<actores.Length;i++){
            actores[i].gesto=resultado==0?Gesto.Asentir:
                ((i%2==0)==(resultado>0)?Gesto.Festejar:Gesto.Lamento);
            actores[i].fase=.26f;
        }
    }
    public int Banco(int puesto)=>actores[puesto].Banco;
    public bool Relevo(int puesto)=>actores[puesto].Nuevo;
    public void EnCancha(int jugador,int rival){
        // Los índices del selector comienzan con Efra y La Caleña, los de Blender con la grada.
        foreach(var a in elenco)a.Normal();
        bool efra=jugador!=0 && rival!=0;
        for(int i=0;i<4;i++){
            if(i+2==jugador || i+2==rival){
                actores[i]=elenco[efra?4:5];
                actores[i].Situar(i);
                efra=false;
            }else{
                actores[i]=elenco[i];
                actores[i].Visible(true);
            }
        }
        Reposo();
        Actualizar(0,0,0);
    }
    public const int Capa=29;
    int enTarima;
    readonly Actor[] pareja=new Actor[2];
    static readonly Gesto[] saludos={Gesto.Asentir,Gesto.Festejar,Gesto.Festejar,Gesto.Asombro,Gesto.Asentir,Gesto.Asombro};
    public void Presentar(int jugador,int rival,int estado){
        foreach(var a in elenco)a.Normal();
        // Los invitados tienen fichas de cuerpo entero en la interfaz de la tarima.
        enTarima=rival>=6?1:2;
        for(int i=0;i<enTarima;i++){
            int id=i==0?jugador:rival;
            var a=pareja[i]=elenco[(id+4)%6];
            var g=estado==2?saludos[id]:estado==0?Gesto.Asentir:
                (estado>0)==(i==0)?Gesto.Festejar:Gesto.Lamento;
            a.Gesticular(g,.10f-i*.21f);
        }
    }
    public void AnimarPareja(float dt,float t,float h){
        reloj+=dt;
        for(int i=0;i<enTarima;i++){
            var a=pareja[i];
            float llegada=Mathf.SmoothStep(0,1,(t-.09f*i)/.32f);
            float x=(i==0?-1:1)*(102+175*(1-llegada));
            float alto=Mathf.Min(290,h*.343f);
            a.EnTarima(i==0,x*.01f,-h*.106f*.01f,alto*.01f);
            a.Animar(reloj,dt,0,0);
        }
    }
    public void Reposo(){
        foreach(var actor in actores)actor.gesto=Gesto.Respirar;
        atencion=espera=0;
    }
    public void Actualizar(float dt,float interes,float vista){
        reloj+=dt;
        atencion=Mathf.MoveTowards(atencion,interes,dt*3);
        foreach(var actor in actores)actor.Animar(reloj,dt,atencion,vista);
    }
    public Vector3 Frente(int i)=>actores[i].cabeza.TransformPoint(Vector3.up*(actores[i].Nuevo?.345f:i==0?.43f:i==1?.425f:i==2?.396f:.46f));
    public Gesto Accion(int i)=>actores[i].gesto;
}
