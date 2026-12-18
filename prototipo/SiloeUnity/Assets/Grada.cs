using UnityEngine;
using System.IO;
using System.Collections.Generic;

// Los clips ya contienen las transformaciones finales de cada hueso en el espacio del patio.
public sealed partial class Grada {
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
            marcha=0;
            raiz.gameObject.layer=0;
            raiz.localScale=Vector3.one;
            raiz.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            gesto=Gesto.Respirar;
            fase=0;
        }
        public void Ubicar(bool izquierda,Vector3 punto,float h,Quaternion orientacion,int capa){
            raiz.gameObject.layer=capa;
            float s=h/alto;
            bool espejo=izquierda!=(id<2 || id==4 || id==5);
            raiz.localScale=new Vector3(s,s,espejo?-s:s);
            // Las posiciones de los huesos incluyen la ubicación original de la grada.
            var giro=espejo?Quaternion.Euler(0,180,0)*Quaternion.Inverse(frente):frente;
            giro=orientacion*giro;
            raiz.SetLocalPositionAndRotation(punto-giro*Vector3.Scale(pies,raiz.localScale),giro);
            Visible(true);
        }
        public void Gesticular(Gesto g,float inicio){
            gesto=g;fase=inicio;
        }
        public bool Nuevo=>id>=4;
        static readonly float[] tempos={1.06f,1.13f,.87f,.96f,.83f,1.09f,1.14f,.78f,1.04f,.92f,.98f,1.10f,1.05f,.86f,.80f,.99f,.91f,1.08f,.96f,1.11f};
        public void Visible(bool value){
            if(raiz.gameObject.activeSelf!=value)raiz.gameObject.SetActive(value);
        }
        public void Situar(int puesto){
            bool izquierda=puesto<2;
            bool cerca=puesto==0 || puesto==3;
            bool espejo=izquierda!=(id==4);
            Vector3 p=puesto==0?new Vector3(-1.19f,0,-1.3f):
                puesto==1?new Vector3(-.91f,.07f,-.02f):
                puesto==2?new Vector3(.90f,.07f,.13f):new Vector3(1.18f,0,-1.34f);
            float altura=cerca?1.34f:1.40f;
            if(id>=6){
                altura*=id==8?1.08f:id==9?1.04f:id==10?.98f:1;
                p.y-=altura*(id==6?.003f:id==7?.009f:.016f);
                if(!cerca)p.x+=izquierda?-.04f:.04f;
            }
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
        // El diorama comparte la malla, texturas y clips con la cancha. Solo la pose
        // y la expresión son independientes, para poder entrar al patio sin cambiar su grada.
        public Actor(Actor modelo,Transform padre){
            id=modelo.id;fps=modelo.fps;ritmo=modelo.ritmo;
            laminas=modelo.laminas;clips=modelo.clips;
            pies=modelo.pies;frente=modelo.frente;alto=modelo.alto;
            raiz=Object.Instantiate(modelo.raiz,padre,false);
            var skin=raiz.GetComponent<SkinnedMeshRenderer>();
            huesos=skin.bones;
            cabeza=raiz.Find("Cabeza");
            material=new Material(modelo.material);
            material.EnableKeyword("VECINO_RUTA");
            if(id>=6)ConfigurarOjos(material,id);
            skin.sharedMaterial=material;
            parpadeo=1.1f+id*.28f;
            Normal();
        }
        public Actor(BinaryReader r,Transform padre,Material baseMaterial,int indice,int frecuencia,Laminas dibujos){
            laminas=dibujos;
            id=indice;
            fps=frecuencia;
            ritmo=tempos[id];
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
            if(id>=6){
                material.SetFloat("_Mode",5);
                material.mainTexture=Resources.Load<Texture2D>("Verbena/cuerpo"+id);
                ConfigurarOjos(material,id);
            }else if(Nuevo){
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
        // Los trece huesos leen los mismos dos fotogramas de cada clip.
        readonly struct Lectura {
            readonly Pose[,] poses;
            readonly int a,b;
            readonly float mezcla;
            public Lectura(Pose[,] poses,float frame){
                this.poses=poses;
                int fin=poses.GetLength(0)-1;
                frame=Mathf.Clamp(frame,0,fin);
                a=(int)frame;
                b=Mathf.Min(a+1,fin);
                mezcla=frame-a;
            }
            public Pose Hueso(int indice)=>Pose.Mezcla(poses[a,indice],poses[b,indice],mezcla);
        }
        // Pequeños remates sobre los huesos de Blender, en el espacio local del personaje.
        Pose Remate(Pose pose,int hueso,float pulso,float vaiven){
            // Las poses de los visitantes ya incluyen sus remates individuales.
            if(id>=6)return pose;
            float signo=(id==2 || id==3 || id==5)?-1:1;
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
        public void Caminar(float fasePaso,float intensidad){
            // Los clips están horneados en espacio del actor. Mezclar un paso de apoyo
            // y otro de avance con la respiración, sin acumular offsets de un cuadro a otro.
            paso=fasePaso;marcha=intensidad;
        }
        float paso,marcha;
        public void Animar(float reloj,float dt,float atencion,float vista){
            float quieto=(reloj*fps*ritmo+id*13)%64;
            float espera=id==1?.015f:id==2?.095f:id==0?.060f:.145f;
            float frame=(fase-espera-.31f)*fps*ritmo;
            bool reaccion=gesto!=Gesto.Respirar && frame>=0;
            if(reaccion && frame>=clips[gesto].GetLength(0)-1){
                reaccion=false;
                gesto=Gesto.Respirar;
            }
            var basePose=new Lectura(clips[reaccion?gesto:Gesto.Respirar],reaccion?frame:quieto);
            bool seguir=!reaccion && atencion>0;
            var seguimiento=seguir?new Lectura(clips[Gesto.Seguir],atencion*17):default;
            float pulso=reaccion && id<6?Mathf.Sin(Mathf.PI*Mathf.Clamp01(frame/20)):0;
            float vaiven=pulso!=0?pulso*Mathf.Sin(frame*.62f):0;
            float peso=1-Mathf.Exp(-dt*34);
            float pasoX=marcha>0?Mathf.Cos(paso):0;
            float pasoY=marcha>0?Mathf.Sin(paso):0;
            var inversa=marcha>0?Quaternion.Inverse(frente):Quaternion.identity;
            for(int b=0;b<huesos.Length;b++){
                var pose=basePose.Hueso(b);
                if(reaccion)pose=Remate(pose,b,pulso,vaiven);
                else if(seguir)pose=Pose.Mezcla(pose,seguimiento.Hueso(b),atencion);
                // Transición de la anticipación al impacto, también al cancelar un tiro.
                var bone=huesos[b];
                if(marcha>0 && b>=7 && b<=12){
                    float signo=b<10?1:-1;
                    float apoyo=pasoX*signo;
                    float levanta=Mathf.Max(0,pasoY*signo);
                    float tramo=(b-7)%3;
                    float avance=apoyo*marcha*alto*.063f*(.18f+tramo*.41f);
                    float sube=levanta*marcha*alto*.031f*tramo;
                    pose.p+=inversa*(Vector3.right*avance+Vector3.up*sube);
                }
                bone.GetLocalPositionAndRotation(out var p,out var q);
                var final=Pose.Mezcla(new Pose(p,q),pose,peso);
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
    // Centro y radios de los párpados en el recorte de 384 por 768.
    static void ConfigurarOjos(Material m,int id){
        Vector4 a,b;
        Color piel;
        switch(id){
            case 6:a=new Vector4(118,155,14,16);b=new Vector4(158,161,19,17);piel=new Color32(215,106,43,255);break;
            case 7:a=new Vector4(151,119,15,17);b=new Vector4(181,129,18,19);piel=new Color32(255,151,73,255);break;
            case 8:a=new Vector4(183,111,15,16);b=new Vector4(215,119,18,18);piel=new Color32(255,152,68,255);break;
            case 9:a=new Vector4(151,106,17,15);b=new Vector4(185,114,19,18);piel=new Color32(170,81,34,255);break;
            case 11:a=new Vector4(140,139,14,16);b=new Vector4(178,143,19,18);piel=new Color32(255,151,72,255);break;
            case 12:a=new Vector4(148,119,14,16);b=new Vector4(182,126,18,18);piel=new Color32(182,84,39,255);break;
            case 13:a=new Vector4(133,139,16,16);b=new Vector4(171,147,19,18);piel=new Color32(255,150,70,255);break;
            case 14:a=new Vector4(161,107,15,16);b=new Vector4(190,114,18,18);piel=new Color32(255,150,68,255);break;
            case 15:a=new Vector4(113,140,15,16);b=new Vector4(153,145,19,18);piel=new Color32(202,86,39,255);break;
            case 16:a=new Vector4(170,126,14,15);b=new Vector4(201,133,19,18);piel=new Color32(255,149,66,255);break;
            case 18:a=new Vector4(167,117,14,15);b=new Vector4(198,124,18,18);piel=new Color32(213,107,46,255);break;
            case 19:a=new Vector4(111,125,13,15);b=new Vector4(142,131,18,18);piel=new Color32(251,158,84,255);break;
            case 17:a=new Vector4(121,125,14,15);b=new Vector4(151,134,18,18);piel=new Color32(229,111,53,255);break;
            default:a=new Vector4(139,149,17,17);b=new Vector4(178,158,19,19);piel=new Color32(255,153,70,255);break;
        }
        m.SetVector("_OjoA",a);m.SetVector("_OjoB",b);m.SetColor("_Piel",piel);
    }
    static readonly int Cara=Shader.PropertyToID("_Cara");
    public const int Ines=16,Nico=17,Mauro=18,Vera=19;
    readonly Actor[] actores=new Actor[4],elenco=new Actor[Vera+1];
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
        Leer("AlamedaAnimada",6,5);
        Leer("MiradorAnimado",11,5);
        Leer("SalentoAnimado",Ines,2);
        Leer("NorteAnimado",Mauro,2);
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
    bool ApoyaJugador(int i)=>puestos[2]==Mauro || puestos[2]==Vera?i==1 || i==0:i%2==0;
    public void PrepararLocal(){
        espera=0;
        actores[2].Gesticular(Gesto.Asentir,.39f);
    }
    public void ReaccionSapo(int turno,int puntos,bool boca,bool choque,bool cerca){
        espera=0;
        for(int i=0;i<actores.Length;i++){
            bool aliado=ApoyaJugador(i)==(turno==0);
            if(puestos[2]==Vera && i==2 && turno==1 && puntos==0)cerca=true;
            Gesto g;
            if(boca || (choque && puntos>0))g=aliado?Gesto.Festejar:Gesto.Asombro;
            else if(puntos>0)g=aliado?Gesto.Festejar:Gesto.Asentir;
            else if(cerca || choque)g=aliado?Gesto.Lamento:Gesto.Asombro;
            else g=aliado?Gesto.Lamento:Gesto.Asentir;
            // Arranca la reacción cuando la cámara regresa a la raya.
            actores[i].Gesticular(g,aliado?-.04f:-.16f);
        }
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
                (ApoyaJugador(i)==(resultado>0)?Gesto.Festejar:Gesto.Lamento);
            actores[i].fase=.26f;
        }
    }
    public int Banco(int puesto)=>Indice(Audio(puestos[puesto]));
    public static int Audio(int id)=>id==Ines?13:id==Nico?12:id==Mauro?7:id==Vera?11:id;
    public static int Indice(int id)=>id<6?(id+4)%6:id;
    // Los cuatro titulares tienen su puesto propio en Blender. Los relevos se ubican en cualquier puesto.
    public static void Publico(int[] puestos,int jugador,int rival,int nivel,int duelo,bool plaza,bool mirador=false){
        int turno=(nivel-1)+duelo;
        int ocupados=(1<<jugador)|(1<<rival);
        int baseZona=mirador?5:0;
        int visitantes=plaza || mirador?3:nivel>1 || duelo>0?1+(turno%2):0;
        for(int k=0;k<4;k++){
            int lugar=(k+turno)%4;
            int id=2+lugar;
            if(k<visitantes){
                int indice=(turno+k)%5;
                while((ocupados&(1<<LigaSiloe.Invitado(baseZona+indice)))!=0)indice=(indice+1)%5;
                id=LigaSiloe.Invitado(baseZona+indice);
            }else if((ocupados&(1<<id))!=0){
                id=(ocupados&1)==0?0:1;
            }
            ocupados|=1<<id;
            puestos[lugar]=id;
        }
    }
    readonly int[] puestos=new int[4];
    readonly Actor[] clientes=new Actor[4];
    int nClientes;
    int ultimoSaludo=-1;
    public void RetirarClientes(){
        for(int i=0;i<nClientes;i++){clientes[i].Normal();clientes[i]=null;}
        nClientes=0;ultimoSaludo=-1;
    }
    public void Recibir(int jugador,int rival,int fama,int etapa){
        // Las vistas previas de obras se pueden abrir con cero de fama.
        // La pareja de la mesa siempre entra junta antes que los demás visitantes.
        int cantidad=fama<2?0:2+Mathf.Clamp(etapa,0,2);
        if(cantidad==nClientes)return;
        RetirarClientes();
        int usados=(1<<jugador)|(1<<rival);
        foreach(int id in puestos)usados|=1<<id;
        for(int i=0;i<cantidad;i++){
            int id=(6+fama/5+i*3)%LigaSiloe.Total;
            while((usados&(1<<id))!=0)id=(id+1)%LigaSiloe.Total;
            usados|=1<<id;
            clientes[nClientes++]=elenco[Indice(id)];
        }
    }
    public void Brindar(){
        if(nClientes>=3)clientes[2].Gesticular(Gesto.Festejar,0);
    }
    public void AnimarClientes(Quaternion camara,float dt,float pulso=0){
        if(nClientes==0)return;
        int saludo=Mathf.FloorToInt(reloj/1.83f);
        if(saludo!=ultimoSaludo){
            ultimoSaludo=saludo;
            int turno=saludo%2;
            clientes[turno].Gesticular(saludo%4==1?Gesto.Asombro:Gesto.Asentir,.12f);
            clientes[1-turno].Gesticular(saludo%3==0?Gesto.Festejar:Gesto.Asentir,-.31f);
            if(nClientes>=3)clientes[2].Gesticular(Gesto.Asentir,.2f);
            if(nClientes>=4)clientes[3].Gesticular(Gesto.Festejar,.22f);
        }
        for(int i=0;i<nClientes;i++){
            var actor=clientes[i];
            Vector3 pos;
            bool izquierda=i==0;
            if(i<2)pos=new Vector3(i==0?1.38f:3.22f,.066f,-2.58f);
            else if(i==2){
                float t=reloj*1.16f;
                float movimiento=Mathf.Cos(t);
                izquierda=true;
                float peso=Mathf.Abs(movimiento);
                actor.Caminar(4.2f*reloj,peso);
                pos=new Vector3(-5.835f+.082f*Mathf.Sin(t),.068f+.029f*peso*Mathf.Abs(Mathf.Sin(4.2f*reloj)),-1.49f);
            }else{
                float fase=Mathf.PI*pulso;
                actor.Caminar(fase,pulso>0?.49f:0);
                pos=new Vector3(5.39f+.21f*Mathf.Sin(fase),.565f+.069f*Mathf.Abs(Mathf.Sin(fase)),-.73f);
            }
            actor.Ubicar(izquierda,pos,i==3?1.76f:1.62f,camara,i>=2?EstacionesPatio.Anexos:EstacionesPatio.Capa);
            actor.Animar(reloj,dt,0,0);
        }
    }
    public void EnCancha(int jugador,int rival,int nivel=1,int duelo=0,bool plaza=false,bool mirador=false){
        RetirarClientes();
        foreach(var a in elenco)a.Normal();
        Publico(puestos,jugador,rival,nivel,duelo,plaza,mirador);
        if(rival==Ines)puestos[3]=Nico;
        if(rival==Mauro || rival==Vera)puestos[2]=rival;
        for(int i=0;i<4;i++){
            var actor=actores[i]=elenco[Indice(puestos[i])];
            if(actor.Nuevo)actor.Situar(i);
            else actor.Visible(true);
        }
        Reposo();
        Actualizar(0,0,0);
    }
    public const int Capa=29;
    readonly Actor[] pareja=new Actor[2];
    static readonly Gesto[] saludos=new Gesto[Vera+1]{Gesto.Asentir,Gesto.Festejar,Gesto.Festejar,Gesto.Asombro,Gesto.Asentir,Gesto.Asombro,
        Gesto.Festejar,Gesto.Asentir,Gesto.Festejar,Gesto.Asombro,Gesto.Asentir,
        Gesto.Festejar,Gesto.Asentir,Gesto.Asombro,Gesto.Asentir,Gesto.Festejar,
        Gesto.Asentir,Gesto.Festejar,Gesto.Asentir,Gesto.Asombro};
    int ganador=-1,ladoGanador;
    public void Presentar(int jugador,int rival,int estado){
        ladoGanador=estado==1?0:1;
        ganador=estado==1?jugador:estado==-1?rival:-1;
        foreach(var a in elenco)a.Normal();
        for(int i=0;i<pareja.Length;i++){
            int id=i==0?jugador:rival;
            var a=pareja[i]=elenco[Indice(id)];
            var g=estado==2?saludos[id]:estado==0?Gesto.Asentir:
                (estado>0)==(i==0)?Gesto.Festejar:Gesto.Lamento;
            a.Gesticular(g,.10f-i*.21f);
        }
    }
    // Pasos de victoria alrededor del apoyo de los pies. La malla conserva su pose de Blender.
    public static Vector3 Paso(int id,float t){
        float u=Mathf.Clamp01((t-.35f)/1.42f);
        if(u<=0 || u>=1)return Vector3.zero;
        float arco=Mathf.Sin(Mathf.PI*u),ritmo=Mathf.Sin(4*Mathf.PI*u);
        float rebote=Mathf.Abs(Mathf.Sin(3*Mathf.PI*u));
        switch(id){
            case 0:return new Vector3(3*arco,0,-4*arco);                       // Efra saluda de frente.
            case 1:return new Vector3(14*ritmo,4*rebote,-3*ritmo)*arco;       // Paso de salsa.
            case 2:return new Vector3(6*ritmo,21*rebote,2*ritmo)*arco;        // Tres brincos.
            case 3:return new Vector3(9*arco,24*arco*arco,-5*arco);           // Salto sostenido.
            case 4:return new Vector3(0,0,-3*rebote)*arco;                    // Tres venias.
            case 5:return new Vector3(7*ritmo,0,4*ritmo)*arco;                // Balanceo con pies firmes.
            case 6:return new Vector3(10*ritmo,17*Mathf.Abs(ritmo),-3*ritmo)*arco;
            case 7:return new Vector3(0,7*arco,3*arco);                       // Pecho arriba.
            case 8:return new Vector3(15*ritmo,6*(1-ritmo),2*ritmo)*arco;     // Vaivén del Coste.
            case 9:return new Vector3(11*arco,5*rebote,-2*rebote*arco);       // Paso al frente.
            case 11:return new Vector3(9*arco,16*rebote,6*ritmo)*arco;
            case 12:return new Vector3(18*ritmo,6*rebote,-7*ritmo)*arco;
            case 13:return new Vector3(-6*ritmo,8*arco,4*rebote)*arco;
            case 14:return new Vector3(4*arco,4*rebote,-5*arco)*arco;
            case 15:return new Vector3(12*ritmo,19*arco*arco,6*ritmo)*arco;
            case Ines:return new Vector3(13*ritmo,8*rebote,-6*ritmo)*arco;
            default:return new Vector3(5*ritmo,22*Mathf.Max(0,-ritmo),4*ritmo)*arco;
        }
    }
    public void AnimarPareja(float dt,float t,float h){
        reloj+=dt;
        for(int i=0;i<pareja.Length;i++){
            var a=pareja[i];
            float llegada=Mathf.SmoothStep(0,1,(t-.09f*i)/.32f);
            float x=(i==0?-1:1)*(102+175*(1-llegada));
            float alto=Mathf.Min(290,h*.343f);
            bool celebra=ganador>=0 && i==ladoGanador;
            var paso=celebra?Paso(ganador,t):Vector3.zero;
            float signo=i==0?1:-1;
            a.Ubicar(i==0,new Vector3(x+signo*paso.x,-h*.106f+paso.y,0)*.01f,alto*.01f,
                Quaternion.AngleAxis(signo*paso.z,Vector3.forward),Capa);
            a.Animar(reloj,dt,0,0);
        }
    }
    static readonly Vector3[] patio={
        new Vector3(-3.182f,.052f,.477f),new Vector3(.354f,.052f,-1.274f),
        new Vector3(3.437f,.052f,-1.104f),new Vector3(.518f,.052f,.786f)
    };
    static readonly int PasoPatio=Shader.PropertyToID("_PasoPatio");
    static readonly int FondoPatio=Shader.PropertyToID("_FondoPatio");
    internal static Vector3 PosicionPatio(int i,Vector4 pasos,float fondo=0)=>
        patio[i]+Vector3.right*pasos[i]+Vector3.forward*(i==1 || i==2?fondo:0);
    public void EnPatio(Quaternion camara,float cerca,bool sapo,bool copa=false,bool visita=false,bool mesa=false){
        var pasos=(sapo?new Vector4(0,-.24f,.45f,0):new Vector4(0,0,0,.24f))*cerca;
        // Dejar un vecino a cada lado del carril. Los otros dos permanecen
        // fuera de cuadro como en la vista de detalle de la mesa.
        if(copa)pasos+=new Vector4(0,.29f*(1-cerca),.04f*(1-cerca),-3.6f);
        // En la visita el plano más ancho y el giro dejan entrar a los vecinos
        // por los dos bordes. Apartar cada cuerpo y su sombra en el mismo paso.
        if(visita && sapo)pasos=new Vector4(0,-1.76f,1.82f,-1.12f)*cerca;
        // Al entrar en una mesa del patio, los dos vecinos del frente
        // avanzan hacia la cancha y salen por arriba junto con sus sombras.
        float fondo=mesa?1.52f*cerca:0;
        Shader.SetGlobalFloat(FondoPatio,fondo);
        Shader.SetGlobalVector(PasoPatio,pasos);
        for(int i=0;i<4;i++){
            var p=PosicionPatio(i,pasos,fondo);
            actores[i].Ubicar(i==0 || i==1,p,1.88f,camara,EstacionesPatio.Capa);
        }
    }
    public void PrepararMesa(){
        RetirarClientes();
        foreach(var a in elenco)a.Normal();
        espera=atencion=0;
    }
    public void MesaDeViaje(int[] sillas,Quaternion camara){
        for(int i=0;i<4;i++){
            int puesto=i==0?0:i==1?2:i==2?1:3;
            int id=puestos[i]=sillas[puesto];
            var actor=actores[i]=elenco[Indice(id)];
            int lado=i<2?-1:1;
            bool cerca=i==0 || i==3;
            var p=new Vector3(lado*(cerca?1.36f:.78f),.03f,cerca?-.84f:.97f);
            actor.Ubicar(lado<0,p,cerca?1.59f:1.79f,camara,Cancha.FondoMesaGira);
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
    // Los vecinos se quedan en su lado del salón al girar el taco.
    static readonly Vector3[] barraBillar={
        new Vector3(2.62f,0,.31f),new Vector3(2.63f,0,-.9f),
        new Vector3(-2.48f,0,.43f),new Vector3(.35f,0,-2.1f)
    };
    public void EnBillar(Vector3 centro){
        for(int i=0;i<4;i++){
            var p=barraBillar[i];
            actores[i].Ubicar(i%2==0,centro+p,1.56f,Quaternion.LookRotation(p),MuebleBillar.CapaSala);
        }
        Actualizar(0,0,0);
    }
}
