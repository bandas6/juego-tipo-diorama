#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using System.IO;
using UnityEngine;

// Se compila exclusivamente en el reproductor de pruebas local. Sin perfiles simulados en Android.
public sealed partial class Tejo {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void IniciarEnsayo(){
        Application.runInBackground=true;
        AudioListener.volume=0;
        Application.logMessageReceived+=(msg,trace,tipo)=>{
            if(tipo==LogType.Exception || tipo==LogType.Assert || tipo==LogType.Error)Application.Quit(2);
        };
        var go=new GameObject("Revisión").AddComponent<EnsayoClub>();
        go.StartCoroutine(Ensayar());
    }
    class EnsayoClub:MonoBehaviour{}
    static IEnumerator Ensayar(){
        yield return null;
        yield return null;
        var juego=FindFirstObjectByType<Tejo>();
        yield return juego.Ensayo();
        Debug.Log("Ensayo completo");
        Application.Quit();
    }
    IEnumerator Captura(string nombre){
        var rt=new RenderTexture(Screen.width,Screen.height,24);
        court.cam.targetTexture=rt;
        yield return null;
        yield return new WaitForEndOfFrame();
        court.cam.Render();
        court.cam.targetTexture=null;
        RenderTexture.active=rt;
        GL.PushMatrix();
        GL.LoadPixelMatrix(0,Screen.width,Screen.height,0);
        // El reproductor de Windows omite OnGUI al estar oculto. Pintar la misma
        // pasada de IMGUI en el destino de cámara de la prueba.
        const System.Reflection.BindingFlags flags=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic;
        var gui=typeof(GUIUtility);
        var owner=ScriptableObject.CreateInstance<GUISkin>();
        gui.GetMethod("BeginContainerFromOwner",flags).Invoke(null,new object[]{owner});
        Event.current=new Event{type=EventType.Repaint};
        try{
            GUI.skin=null;
            GUI.BeginClip(new Rect(0,0,Screen.width,Screen.height));
            OnGUI();
            GUI.EndClip();
        }finally{
            gui.GetMethod("EndContainer",flags).Invoke(null,null);
            Destroy(owner);
            GL.PopMatrix();
        }
        string archivo=Path.GetFullPath("Logs/Club/"+nombre+Mathf.RoundToInt(H)+".png");
        var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        RenderTexture.active=rt;
        tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
        tex.Apply();
        RenderTexture.active=null;
        rt.Release();Destroy(rt);
        var bytes=tex.EncodeToPNG();
        if(bytes.Length<10000)throw new System.Exception("Vista sin contenido "+nombre);
        File.WriteAllBytes(archivo,bytes);
        Destroy(tex);
        Debug.Log(archivo);
    }
    IEnumerator Ensayo(){
        void Exigir(bool ok,string msg){if(!ok)throw new System.Exception(msg);}
        ciudad.Ocultar();
        Patio();
        yield return Captura("Local");
        int floresIniciales=decorado.flores;
        AccionPatio(DecorarPatio.center,true,true,false);
        AccionTaller(Pestana(1).center,true,true,false);
        AccionTaller(Variante(0).center,true,true,false);
        AccionTaller(PuntoAdorno(0),true,true,false);
        AccionTaller(PuntoAdorno(0),true,true,false);
        AccionTaller(PuntoAdorno(4),false,false,true);
        Exigir(borrador.flores==2 && borrador.Sitio(1)==1,"Arrastrar");
        AccionTaller(Deshacer.center,true,true,false);
        Exigir(borrador.flores==1,"Deshacer");
        AccionTaller(PuntoAdorno(5),true,true,false);
        yield return Captura("Mover");
        AccionTaller(Volver.center,true,true,false);
        Exigir(mode==Mode.Patio && decorado.flores==floresIniciales,"Cancelar");
        AccionPatio(EntradaCopas.center,true,true,false);
        while(EnMovimiento)yield return null;
        yield return Captura("Coleccion");
        for(int i=0;i<6;i++){
            AccionPatio(Hueco(i).center,true,true,false);
            Exigir(casilla==i && Alcanzable(DestinoCopa) && DestinoCopa/3==i/3,"Destino de copa");
        }
        yield return Captura("Objetivo");
        // Perfiles efímeros del reproductor. Nunca llamar a Guardar con ellos.
        var vieja=liga;
        var otra=ligaSapo;
        liga=LigaSiloe.Leer("");
        ligaSapo=LigaSapo.Leer("");
        liga.copas=liga.copasPlaza=liga.copasTerraza=1;
        for(int i=0;i<3;i++)ligaSapo.Actual(jugador,i).copas=1;
        VistaPatio();
        Exigir(Expuestas==6,"Seis premios");
        yield return Captura("Premios");
        liga=vieja;
        ligaSapo=otra;
        Patio();
        AccionPatio(AccesoJuego(2).center,true,true,false);
        while(EnMovimiento)yield return null;
        yield return Captura("Reglas");
        AccionPatio(PlayButton.center,true,true,false);
        Exigir(mode==Mode.Domino,"Abrir mesa");
        domino=new Domino(4);
        yield return Captura("Salida");
        int tomadas=0;
        for(int n=0;n<80 && domino.Estado==Domino.Fin.EnJuego;n++){
            if(domino.Turno==1){
                esperaCPU=0;
                AccionDomino(default,false);
                continue;
            }
            int i=domino.Elegir(out bool izq);
            if(i<0){
                AccionDomino(CentroMesa.center,true);
                continue;
            }
            for(int j=0;j<3 && i/7!=pagina;j++)AccionDomino(Pagina(i/7>pagina?1:-1).center,true);
            Exigir(i/7==pagina,"Página");
            AccionDomino(LugarFicha(i).center,true);
            Exigir(elegida==i,"Selección");
            if(domino.Mesa.Count>6 && tomadas++==0){
                yield return new WaitForSeconds(.24f);
                yield return Captura("Mano");
            }
            AccionDomino(domino.Mesa.Count==0?CentroMesa.center:Extremo(izq).center,true);
        }
        Exigir(domino.Estado!=Domino.Fin.EnJuego,"Fin del duelo");
        yield return Captura("ResultadoMesa");
        AccionDomino(PlayButton.center,true);
        Exigir(domino.Turno==1 && domino.Mesa.Count==0,"Revancha");
        // Barrer los límites de la interfaz con manos deterministas.
        int maximo=0,larga=0;
        golpeFicha=-1;
        for(int s=0;s<300 && (maximo<15 || larga<24);s++){
            domino=new Domino(s);
            pagina=0;elegida=-1;
            while(domino.Estado==Domino.Fin.EnJuego){
                int i=domino.Elegir(out bool izq);
                if(i<0)domino.RobarOPasar();else domino.Poner(i,izq);
                if(domino.Estado!=Domino.Fin.EnJuego || domino.Turno!=0)continue;
                if(domino.Mano.Count>=15 && maximo<15){
                    maximo=domino.Mano.Count;
                    mensajeMesa="TU TURNO";
                    yield return Captura("Muchos");
                    AccionDomino(Pagina(1).center,true);
                    Exigir(pagina==1,"Avanzar mano");
                    AccionDomino(Pagina(-1).center,true);
                    Exigir(pagina==0,"Retroceder mano");
                }
                if(domino.Mesa.Count>=24 && larga<24){
                    larga=domino.Mesa.Count;
                    mensajeMesa="TU TURNO";
                    yield return Captura("Larga");
                }
            }
        }
        Exigir(maximo>=15 && larga>=24,"Repartos largos");
        Debug.Log($"Máximos de interfaz {maximo} y {larga}");
        Patio();
        Exigir(piezas.muestra.activeSelf,"Reponer la mesa");
        AccionPatio(AccesoJuego(1).center,true,true,false);
        while(EnMovimiento)yield return null;
        AccionPatio(PlayButton.center,true,true,false);
        yield return new WaitForSeconds(.8f);
        Exigir(mode==Mode.Sapo && !piezas.domino.activeInHierarchy && !piezas.vitrina.activeInHierarchy,"Carril de sapo");
        yield return Captura("RayaSapo");
        Patio();
        AccionPatio(AccesoJuego(0).center,true,true,false);
        while(EnMovimiento)yield return null;
        AccionPatio(PlayButton.center,true,true,false);
        yield return new WaitForSeconds(2.9f);
        Exigir(mode==Mode.Ready && !piezas.solar.activeInHierarchy,"Cancha de tejo");
        yield return Captura("RayaTejo");
        Patio();
    }
}
#endif
