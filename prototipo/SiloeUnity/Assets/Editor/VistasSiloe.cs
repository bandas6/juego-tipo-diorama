using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

// Exportación opcional de las mismas mallas, cámaras y tintas que usa la partida.
// No modifica la escena de juego. Se ejecuta en el editor por línea de comandos.
public static class VistasSiloe {
    static string destino="../../docs/diseno/siloe-interfaz/arte";
    static void Foto(Camera cam,string nombre,bool recortar=false){
        cam.Render();
        var rt=cam.targetTexture;
        RenderTexture.active=rt;
        var original=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);
        original.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
        original.Apply();
        if(recortar){
            var p=original.GetPixels32();
            int w=rt.width,h=rt.height,x0=w,y0=h,x1=0,y1=0;
            for(int i=0;i<p.Length;i++){
                if(p[i].a<16)continue;
                int x=i%w,y=i/w;
                x0=Mathf.Min(x,x0);x1=Mathf.Max(x,x1);
                y0=Mathf.Min(y,y0);y1=Mathf.Max(y,y1);
            }
            if(x0>x1)throw new System.Exception(nombre);
            var copia=new Texture2D(x1-x0+1,y1-y0+1,TextureFormat.RGBA32,false);
            copia.SetPixels(original.GetPixels(x0,y0,copia.width,copia.height));
            copia.Apply();
            Object.DestroyImmediate(original);
            original=copia;
        }
        File.WriteAllBytes(Path.Combine(destino,nombre+".png"),original.EncodeToPNG());
        Debug.Log("Siloe UI "+nombre+" "+original.width+"x"+original.height);
        Object.DestroyImmediate(original);
        RenderTexture.active=null;
    }
    // Reproductor de pruebas para comprobar la interfaz IMGUI sin un teléfono.
    public static void PruebaEscritorio(){
        IconoPatio.Configurar();
        PruebasNegocio.Ejecutar();
        PruebasFluidez.Ejecutar();
        PruebasDomino.Ejecutar();
        PruebasRetos.Ejecutar();
        PruebasSala.Ejecutar();
        PruebasBillar.Ejecutar();
        PruebasParques.Ejecutar();
        PruebasPasaporte.Ejecutar();
        PruebasSala.DosConexiones();
        var informe=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{"Assets/Patio.unity"},target=BuildTarget.StandaloneWindows64,
            extraScriptingDefines=new[]{"PRUEBA_PATIO"},locationPathName="Logs/Ensayo/Patio.exe"
        });
        if(informe.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Compilación local de prueba");
    }
    public static void RevisarClub(){
        PruebasDomino.Ejecutar();
        PruebasVerbena.Ejecutar();
        destino="Logs/Club";
        Directory.CreateDirectory(destino);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var raiz=new GameObject("Mi Patio").transform;
        var court=new Cancha(raiz);
        var piezas=new PiezasPatio(raiz,new GameObject("Cali").transform);
        var c=court.cam;
        c.enabled=false;c.allowHDR=false;
        c.backgroundColor=new Color(.31f,.104f,.30f);
        piezas.solar.SetActive(true);
        piezas.Aplicar(new Decoracion{flores=3});
        court.grada.EnCancha(0,1);
        foreach(int alto in new[]{640,854}){
            var rt=new RenderTexture(800,alto*2,24,RenderTextureFormat.ARGB32);
            c.targetTexture=rt;c.aspect=400f/alto;
            foreach(var sitio in new[]{EstacionesPatio.Lugar.Patio,EstacionesPatio.Lugar.Vitrina,EstacionesPatio.Lugar.Domino,EstacionesPatio.Lugar.Tejo,EstacionesPatio.Lugar.Sapo}){
                bool sapo=sitio==EstacionesPatio.Lugar.Sapo;
                int f=sitio==EstacionesPatio.Lugar.Patio?0:1;
                EstacionesPatio.Encuadrar(c,sitio,f,0,0);
                court.grada.EnPatio(c.transform.rotation,f,sapo,false);
                piezas.MostrarClub(true,!sapo);
                for(int i=0;i<3;i++)piezas.Premios(i,0,0);
                if(sitio==EstacionesPatio.Lugar.Vitrina)Foto(c,"Vacia"+alto);
                for(int i=0;i<3;i++)piezas.Premios(i,1,1);
                Foto(c,sitio.ToString()+alto);
            }
            c.targetTexture=null;rt.Release();
        }
    }
    // Prueba visual de los puestos de la grada sin cambiar la partida del teléfono.
    public static void RevisarTarima(){
        PruebasLiga.Ejecutar();
        PruebasGrada.Ejecutar();
        destino="Logs/tarima";
        Directory.CreateDirectory(destino);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var court=new Cancha(new GameObject("Duelo").transform);
        var c=court.cam;
        c.enabled=false;c.allowHDR=false;
        var rt=new RenderTexture(640,1320,24,RenderTextureFormat.ARGB32);
        c.targetTexture=rt;c.aspect=640f/1320;
        c.orthographic=true;c.orthographicSize=4.125f;
        c.transform.SetPositionAndRotation(Vector3.back*10,Quaternion.identity);
        c.cullingMask=1<<Grada.Capa;
        c.backgroundColor=new Color(.31f,.104f,.30f);
        for(int i=0;i<6;i++){
            court.grada.Presentar(i,(i+1)%6,2);
            for(int k=0;k<27;k++)court.grada.AnimarPareja(1/30f,k/30f,825);
            Foto(c,"versus"+i);
            court.grada.EnCancha(i,(i+1)%6);
        }
        c.targetTexture=null;rt.Release();
    }
    // Un cierre por personaje. Misma cámara y encuadre vertical, sin los rótulos del marcador.
    public static void RevisarVictorias(){
        destino="Logs/Victorias";
        Directory.CreateDirectory(destino);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var court=new Cancha(new GameObject("Tarima").transform);
        var c=court.cam;
        c.enabled=false;c.allowHDR=false;
        var rt=new RenderTexture(480,984,24,RenderTextureFormat.ARGB32);
        c.targetTexture=rt;c.aspect=480f/984;
        c.orthographic=true;c.orthographicSize=4.1f;
        c.transform.SetPositionAndRotation(Vector3.back*10,Quaternion.identity);
        c.cullingMask=1<<Grada.Capa;
        c.backgroundColor=new Color(.22f,.10f,.26f);
        for(int i=0;i<LigaSiloe.Total;i++){
            int otro=(i+5)%LigaSiloe.Total;
            if(i%2==0)court.grada.Presentar(i,otro,1);
            else court.grada.Presentar(otro,i,-1);
            for(int j=0;j<58;j++){
                court.grada.AnimarPareja(1/30f,j/30f,820);
                Foto(c,"f"+(i*58+j).ToString("D3"));
            }
        }
        c.targetTexture=null;rt.Release();
    }
    public static void RevisarInvitados()=>Invitados(false);
    public static void RevisarMirador(){
        PruebasSonido.Ejecutar();
        PruebasVerbena.Ejecutar();
        Invitados(true);
        BalanceSiloe.Mirador();
        PruebasLigaSapo.Ejecutar();
    }
    static void Invitados(bool mirador){
        PruebasLiga.Ejecutar();
        PruebasGrada.Ejecutar();
        destino=mirador?"Logs/Mirador":"Logs/Invitados";
        Directory.CreateDirectory(destino);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var raiz=new GameObject(mirador?"San Antonio":"Alameda").transform;
        var court=new Cancha(raiz);
        var c=court.cam;
        c.enabled=false;c.allowHDR=false;
        var rt=new RenderTexture(480,984,24,RenderTextureFormat.ARGB32);
        c.targetTexture=rt;c.aspect=480f/984;
        if(mirador){
            var ciudad=new Cali(raiz,c);
            var piezas=new PiezasPatio(raiz,ciudad.Maqueta);
            piezas.Aplicar(Decoracion.Leer(76,1,1,1));
            for(int d=0;d<4;d++)for(int i=0;i<=5;i++){
                ciudad.Viajar(.61f,820,d,i/5f);
                Foto(c,"viaje"+d+"-"+i);
            }
            ciudad.Ocultar();
            c.aspect=480f/984;
            court.Escenario(2);court.Diorama(false);
            court.grada.EnCancha(0,15,6,4,false,true);
            court.discs[1].gameObject.SetActive(false);
            court.discs[0].position=new Vector3(0,.02f,-2.68f);
            for(int i=0;i<5;i++)court.grada.Actualizar(1/30f,0,0);
            Foto(c,"premio");
            piezas.solar.SetActive(true);
            EstacionesPatio.Encuadrar(c,EstacionesPatio.Lugar.Patio,0,0,0);
            court.grada.EnPatio(c.transform.rotation,0,false);
            Foto(c,"patioEstrellas");
            piezas.solar.SetActive(false);
            piezas.Aplicar(default);
        }
        court.Escenario(mirador?2:1);
        court.discs[1].gameObject.SetActive(false);
        Shader.SetGlobalVector("_Discos",new Vector4(9,9,9,9));
        for(int etapa=0;etapa<5;etapa++){
            int rival=LigaSiloe.Invitado(etapa+(mirador?5:0));
            court.Diorama(false);
            c.cullingMask=-1;
            court.grada.EnCancha(1,rival,5,etapa,!mirador,mirador);
            for(int j=0;j<24;j++)court.grada.Actualizar(1/30f,0,0);
            Foto(c,"duelo"+etapa);
            c.orthographic=true;c.orthographicSize=4.1f;
            c.transform.SetPositionAndRotation(Vector3.back*10,Quaternion.identity);
            c.cullingMask=1<<Grada.Capa;
            c.backgroundColor=new Color(.22f,.10f,.26f);
            court.grada.Presentar(mirador?1:LigaSiloe.Invitado((etapa+1)%5),rival,2);
            for(int j=0;j<54;j++){
                court.grada.AnimarPareja(1/30f,j/30f,820);
                Foto(c,"f"+(etapa*54+j).ToString("D3"));
                if(j==24)Foto(c,"tarima"+etapa);
            }
        }
        c.targetTexture=null;rt.Release();
    }
    public static void RevisarPatioD(){
        PruebasVerbena.Ejecutar();
        destino="Logs/Patios";
        Directory.CreateDirectory(destino);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var go=new GameObject("Solar");
        var cancha=new Cancha(go.transform);
        var c=cancha.cam;
        var ciudad=new Cali(go.transform,c);
        var piezas=new PiezasPatio(go.transform,ciudad.Maqueta);
        var rt=new RenderTexture(720,1538,24,RenderTextureFormat.ARGB32);
        c.enabled=false;c.allowHDR=false;c.targetTexture=rt;c.aspect=720f/1538;
        piezas.solar.SetActive(true);
        piezas.Aplicar(Decoracion.Leer(0,1,1));
        cancha.grada.EnCancha(1,5,14);
        foreach(var sitio in new[]{EstacionesPatio.Lugar.Patio,EstacionesPatio.Lugar.Tejo,EstacionesPatio.Lugar.Sapo}){
            float nivel=sitio==EstacionesPatio.Lugar.Patio?0:1;
            foreach(int giro in new[]{-22,0,22}){
                EstacionesPatio.Encuadrar(c,sitio,nivel,giro,giro);
                cancha.grada.EnPatio(c.transform.rotation,nivel,sitio==EstacionesPatio.Lugar.Sapo);
                for(int i=0;i<8;i++)cancha.grada.Actualizar(1/30f,0,0);
                Foto(c,sitio.ToString()+giro);
            }
        }
        var mesa=new GameObject("Sapo").transform;
        mesa.SetParent(piezas.solar.transform,false);
        mesa.localPosition=EstacionesPatio.BaseSapo;
        mesa.localRotation=EstacionesPatio.GiroSapo;
        mesa.localScale=Vector3.one*EstacionesPatio.EscalaSapo;
        var carril=CarrilSapo.Desplegar(mesa);
        Shader.SetGlobalFloat("_CarrilSapo",1);
        for(int i=0;i<=4;i++){
            CarrilSapo.Encuadrar(c,mesa,i*.25f);
            cancha.grada.EnPatio(c.transform.rotation,i*.25f,true);
            cancha.grada.Actualizar(1/30f,0,0);
            Foto(c,"Raya"+i);
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-verCarambola")>=0)
            GrabarCarambola(c,mesa);
        piezas.ElegirMesa(MesaSapo.Doble);
        CarrilSapo.Encuadrar(c,mesa,1);
        Foto(c,"Doble");
        CarrilSapo.Encuadrar(c,mesa,0);
        Foto(c,"DobleRaya");
        piezas.ElegirMesa(MesaSapo.Alameda);
        CarrilSapo.Encuadrar(c,mesa,1);
        Foto(c,"TresSapos");
        CarrilSapo.Encuadrar(c,mesa,0);
        cancha.grada.EnPatio(c.transform.rotation,0,true);
        cancha.grada.Actualizar(1/30f,0,0);
        Foto(c,"TresSaposRaya");
        for(int zona=0;zona<LigaSapo.Zonas;zona++){
            piezas.EscenarioCopa(zona);
            CarrilSapo.Colorear(carril,zona);
            cancha.grada.EnCancha(1,LigaSapo.Oponente(1,zona,0),14,zona*5,zona==1);
            for(int i=0;i<4;i++){
                float t=i==0?0:i==1?.3235f:1;
                mesa.gameObject.SetActive(i!=3);
                if(i==3)EstacionesPatio.Encuadrar(c,EstacionesPatio.Lugar.Sapo,1,0,0);
                else CarrilSapo.Encuadrar(c,mesa,t);
                cancha.grada.EnPatio(c.transform.rotation,i==1?.38f:t,true,true);
                cancha.grada.Actualizar(1/30f,0,0);
                Foto(c,PiezasPatio.Escenarios[zona]+i);
            }
        }
        piezas.ElegirMesa(MesaSapo.Siloe);
        if(piezas.solar.GetComponent<MeshFilter>().sharedMesh.name!="PatioD")
            throw new System.Exception("No se recuperó Mi Patio");
        Shader.SetGlobalFloat("_CarrilSapo",0);
        Object.DestroyImmediate(mesa.gameObject);
        piezas.Aplicar(Decoracion.Leer(63,1,1));
        EstacionesPatio.Encuadrar(c,EstacionesPatio.Lugar.Patio,0,0,0,true);
        cancha.grada.EnPatio(c.transform.rotation,0,false);
        Foto(c,"taller");
        c.targetTexture=null;rt.Release();
    }
    // Verificación visual opcional de una carambola en el mismo mueble.
    // La cámara queda en el encuadre de impacto para seguir ambas entradas.
    static void GrabarCarambola(Camera c,Transform mesa){
        var t=new TandaSapo();
        var a=new Vector2(.5292670f,.0566679f);
        var b=new Vector2(.5310135f,-.0273721f);
        var figuras=new[]{FichaSapo.Crear(mesa,false),FichaSapo.Crear(mesa,false)};
        figuras[1].gameObject.SetActive(false);
        int cuadro=0;
        foreach(var meta in new[]{a,b}){
            t.Lanzar(meta);
            t.Avanzar(.63f);
            for(int pausa=0;t.EnJuego || pausa<16;){
                if(!t.EnJuego)pausa++;
                t.Avanzar(1/90f);
                for(int j=0;j<t.Cantidad;j++){
                    var pieza=t[j];
                    var f=figuras[j];
                    f.gameObject.SetActive(pieza.entrada<1);
                    f.localPosition=pieza.posicion;
                    f.localScale=Vector3.one*(1-pieza.entrada*.62f);
                    float balanceo=Mathf.Sin(pieza.edad*31)*Mathf.Clamp01((pieza.posicion.y-Argolla.Tabla)*4)*13;
                    f.localRotation=Quaternion.Euler(0,0,balanceo)*Quaternion.Euler(0,pieza.edad*790,0);
                }
                Foto(c,"Choque"+(cuadro++).ToString("D3"));
            }
        }
        if(t.Choques==0 || t[0].puntos!=30 || t[1].puntos!=30 || t.Premio!=60)
            throw new System.Exception("La segunda argolla debe empujar a la primera y sumar 30 + 30");
        Debug.Log($"Carambola verificada · {cuadro} cuadros a 90 Hz");
    }
    // Cinco segundos de cada cancha y carril. Dos secuencias sin interfaz a 24 fps.
    public static void RevisarBarrios(){
        PruebasSonido.Ejecutar();
        destino="Logs/Vida";
        Directory.CreateDirectory(destino);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var go=new GameObject("Barrios");
        var cancha=new Cancha(go.transform);
        var c=cancha.cam;
        var ciudad=new Cali(go.transform,c);
        var piezas=new PiezasPatio(go.transform,ciudad.Maqueta);
        var rt=new RenderTexture(432,924,24,RenderTextureFormat.ARGB32);
        c.enabled=false;c.allowHDR=false;c.targetTexture=rt;c.aspect=432f/924;
        cancha.discs[1].gameObject.SetActive(false);
        cancha.discs[0].position=new Vector3(0,.02f,-2.68f);
        Shader.SetGlobalVector("_Discos",new Vector4(9,9,9,9));
        var mesa=new GameObject("Sapo").transform;
        mesa.SetParent(piezas.solar.transform,false);
        mesa.localPosition=EstacionesPatio.BaseSapo;
        mesa.localRotation=EstacionesPatio.GiroSapo;
        mesa.localScale=Vector3.one*EstacionesPatio.EscalaSapo;
        var carril=CarrilSapo.Desplegar(mesa);
        for(int z=0;z<LigaSapo.Zonas;z++){
            cancha.Escenario(z);
            piezas.EscenarioCopa(z);
            CarrilSapo.Colorear(carril,z);
            for(int juego=0;juego<2;juego++){
                bool sapo=juego==1;
                piezas.solar.SetActive(sapo);
                Shader.SetGlobalFloat("_CarrilSapo",sapo?1:0);
                cancha.grada.EnCancha(1,LigaSapo.Oponente(1,z,0),14,z*5,z==1);
                if(sapo){
                    EstacionesPatio.Encuadrar(c,EstacionesPatio.Lugar.Sapo,1,0,0);
                    CarrilSapo.Encuadrar(c,mesa,0);
                    cancha.grada.EnPatio(c.transform.rotation,0,true,true);
                }else{
                    c.cullingMask=-1;
                    cancha.Diorama(false);
                }
                for(int i=0;i<120;i++){
                    Shader.SetGlobalFloat("_TiempoBarrio",(i+1)/24f);
                    cancha.ambiente.Actualizar(1/24f);
                    cancha.grada.Actualizar(1/24f,0,0);
                    Foto(c,(sapo?"Sapo":"Tejo")+(z*120+i).ToString("D3"));
                }
            }
        }
        c.targetTexture=null;rt.Release();
    }
    public static void RevisarPatio(){
        destino="Logs/miPatio";
        Directory.CreateDirectory(destino);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var go=new GameObject("Personalizar");
        var cancha=new Cancha(go.transform);
        var c=cancha.cam;
        var ciudad=new Cali(go.transform,c);
        var piezas=new PiezasPatio(go.transform,ciudad.Maqueta);
        var rt=new RenderTexture(720,1538,24,RenderTextureFormat.ARGB32);
        c.enabled=false;c.allowHDR=false;c.targetTexture=rt;
        cancha.discs[1].gameObject.SetActive(false);
        cancha.discs[0].position=new Vector3(0,.02f,-2.68f);
        cancha.grada.EnCancha(2,5);
        for(int i=0;i<20;i++)cancha.grada.Actualizar(1/30f,0,0);
        Shader.SetGlobalVector("_Discos",new Vector4(9,9,9,9));
        foreach(int valor in new[]{0,13,30}){
            piezas.Aplicar(Decoracion.Leer(valor,1));
            cancha.Diorama(true);
            Foto(c,"patio"+valor);
            cancha.Diorama(false);
            Foto(c,"cancha"+valor);
        }
        piezas.Aplicar(default);
        for(int i=0;i<3;i++){
            cancha.Escenario(i);
            cancha.Diorama(false);
            Shader.SetGlobalFloat("_TiempoBarrio",.72f);
            Foto(c,"Tejo"+i);
            cancha.Zoom(1);
            Foto(c,"TejoCerca"+i);
        }
        cancha.Escenario(1);
        cancha.Diorama(false);
        Foto(c,"alameda");
        cancha.Zoom(1);
        Foto(c,"apuntar");
        cancha.Escenario(0);
        piezas.Aplicar(Decoracion.Leer(61,1,1));
        cancha.Diorama(false);
        Foto(c,"canastas");
        c.targetTexture=null;rt.Release();
        var vertical=new RenderTexture(800,1160,24,RenderTextureFormat.ARGB32);
        c.targetTexture=vertical;
        ciudad.Mostrar(1);
        Foto(c,"mapa");
        c.targetTexture=null;vertical.Release();
    }
    public static void RevisarCali(){
        destino="Logs/cali";
        Directory.CreateDirectory(destino);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var go=new GameObject("Cali");
        var c=new GameObject("Cámara").AddComponent<Camera>();
        c.enabled=false;c.allowHDR=false;
        c.clearFlags=CameraClearFlags.SolidColor;
        var rt=new RenderTexture(800,1160,24,RenderTextureFormat.ARGB32);
        c.targetTexture=rt;
        var ciudad=new Cali(go.transform,c);
        ciudad.Mostrar(1);
        Foto(c,"ciudad");
        ciudad.Mostrar(1,.3f);
        Foto(c,"entrada");
        ciudad.Ocultar();
        c.targetTexture=null;
        rt.Release();
    }
    public static void RevisarGrada(){
        destino="Logs/grada";
        Directory.CreateDirectory(destino);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var go=new GameObject("Grada");
        var court=new Cancha(go.transform);
        var c=court.cam;
        c.enabled=false;
        c.allowHDR=false;
        var rt=new RenderTexture(720,1476,24,RenderTextureFormat.ARGB32);
        c.targetTexture=rt;
        c.aspect=(float)rt.width/rt.height;
        court.Diorama(false);
        court.discs[1].gameObject.SetActive(false);
        Shader.SetGlobalVector("_Discos",new Vector4(9,9,9,9));
        foreach(int a in new[]{0,1,2,3,4,5})for(int b=a+1;b<6;b++){
            court.grada.EnCancha(a,b);
            for(int i=0;i<20;i++)court.grada.Actualizar(1f/30,0,0);
            court.ambiente.Reiniciar();
            court.ambiente.Actualizar(.65f);
            Foto(c,$"duelo-{a}-{b}");
            court.grada.Impacto(0,Tiro.Golpe.Bocin,9);
            for(int i=0;i<21;i++)court.grada.Actualizar(1f/30,0,0);
            court.ambiente.Celebrar(0,9,false);
            court.ambiente.Actualizar(.70f);
            Foto(c,$"salto-{a}-{b}");
        }
        c.targetTexture=null;
        rt.Release();
    }
    public static void Exportar(){
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        Directory.CreateDirectory(destino);
        var go=new GameObject("Siloé");
        var court=new Cancha(go.transform);
        var c=court.cam;
        c.enabled=false;
        c.backgroundColor=Color.clear;
        c.allowHDR=false;
        var rt=new RenderTexture(960,2050,24,RenderTextureFormat.ARGB32);
        c.targetTexture=rt;
        c.aspect=(float)rt.width/rt.height;
        Shader.SetGlobalVector("_Discos",new Vector4(9,9,9,9));
        court.discs[1].gameObject.SetActive(false);
        var disco=court.discs[0];
        disco.SetPositionAndRotation(new Vector3(0,.02f,-2.68f),Quaternion.identity);
        for(int i=0;i<10;i++)court.grada.Actualizar(1f/30,0,0);
        court.Diorama(true,0);
        Foto(c,"patio",true);
        court.Diorama(true,22);
        Foto(c,"patio-giro",true);
        court.Diorama(true,-22);
        Foto(c,"patio-lado",true);
        court.Diorama(false);
        disco.gameObject.SetActive(false);
        Foto(c,"cancha");
        court.grada.Impacto(0,Tiro.Golpe.Bocin,9);
        for(int i=0;i<23;i++)court.grada.Actualizar(1f/30,0,0);
        Foto(c,"fiesta");
        court.grada.Reposo();
        for(int i=0;i<16;i++)court.grada.Actualizar(1f/30,0,0);
        var skins=go.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach(Transform t in go.transform)t.gameObject.SetActive(false);
        disco.gameObject.SetActive(true);
        float depth=Mathf.Min(1.75f,1.1f/Mathf.Tan(.5f*c.fieldOfView*Mathf.Deg2Rad));
        disco.SetPositionAndRotation(c.ViewportToWorldPoint(new Vector3(.5f,.315f,depth)),Quaternion.Euler(-12,0,0));
        disco.localScale=Vector3.one*(depth*Mathf.Tan(.5f*c.fieldOfView*Mathf.Deg2Rad)*c.aspect*2.48f);
        Foto(c,"tejo",true);
        disco.gameObject.SetActive(false);
        for(int i=0;i<skins.Length;i++){
            var actor=skins[i];
            actor.gameObject.SetActive(true);
            actor.updateWhenOffscreen=true;
            var mesh=new Mesh();
            actor.BakeMesh(mesh);
            mesh.RecalculateBounds();
            var center=actor.transform.TransformPoint(mesh.bounds.center);
            c.orthographic=true;
            c.orthographicSize=Mathf.Max(mesh.bounds.extents.x/c.aspect,mesh.bounds.extents.y)*1.09f;
            c.transform.SetPositionAndRotation(center+Vector3.back*5,Quaternion.identity);
            Foto(c,"grada-"+i,true);
            actor.gameObject.SetActive(false);
            Object.DestroyImmediate(mesh);
        }
        c.targetTexture=null;
        rt.Release();
    }
}
