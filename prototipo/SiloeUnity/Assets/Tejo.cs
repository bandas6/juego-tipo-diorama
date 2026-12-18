using UnityEngine;

public sealed partial class Tejo : MonoBehaviour {
    enum Mode { Patio, Seleccion, Ready, Aim, Flying, Impact, Finished }
    Mode mode;
    Cancha court;
    int round,turn;
    const int Rounds=5;
    readonly int[] points=new int[2];
    Tiro tiro;
    Tiro.Disco previo;
    Sonidos sonido;
    int activas;
    int anotador=-1;
    float lateral,recorrido;
    Quaternion orientacion;
    bool assist=true,paused;
    float elapsed,orbit,zoom,power,spin,readyScale;
    Vector2 press,target;
    Vector3 start;
    string result;
    int frames;
    float seconds;
    float Unit=>Screen.width/400f;
    float H=>Screen.height/Unit;
    Transform Disc=>court.discs[turn];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){new GameObject("El Patio").AddComponent<Tejo>();}
    void Start(){
        QualitySettings.antiAliasing=0;
        if(Application.platform==RuntimePlatform.Android && Screen.width>720){
            Screen.SetResolution(720,Mathf.RoundToInt(720f*Screen.height/Screen.width),true);
        }
        court=new Cancha(transform);
        LoadUI();
        sonido=new Sonidos(court.cam.gameObject);
        Patio();
    }
    void Patio(){
        paused=false;
        sonido.Reiniciar(true);
        mode=Mode.Patio;
        ResetShot();
        Application.targetFrameRate=20;
        court.cam.cullingMask=-1;
        court.grada.EnCancha(jugador,Rival);
        VistaPatio();
        court.discs[0].gameObject.SetActive(true);
        foreach(var f in court.fuses) f.SetActive(true);
        court.discs[1].gameObject.SetActive(false);
        court.discs[0].SetPositionAndRotation(new Vector3(0,.02f,-2.68f),Quaternion.identity);
        court.discs[0].localScale=Vector3.one;
    }
    void Play(){
        court.cam.cullingMask=-1;
        fondoPatio.SetActive(false);
        court.grada.EnCancha(jugador,Rival);
        resumen.Reiniciar();
        sonido.Reiniciar(false);
        Application.targetFrameRate=30;
        points[0]=points[1]=round=0;
        court.Diorama(false);
        NewRound();
    }
    void NewRound(){
        round++;
        ResetShot();
        turn=0;
        elapsed=zoom=0;
        mode=Mode.Ready;
        foreach(var f in court.fuses) f.SetActive(true);
        court.discs[0].gameObject.SetActive(true);
        court.discs[1].gameObject.SetActive(false);
        PositionDisc();
    }
    void ResetShot(){
        tiro=null;
        previo=new Tiro.Disco{fuera=true};
        activas=15;
        power=lateral=0;
        burst=-1;
        anotador=-1;
        court.grada.Reposo();
        Shader.SetGlobalVector("_Discos",new Vector4(9,9,9,9));
    }
    void PositionDisc(){
        court.Zoom(zoom);
        var cam=court.cam;
        float depth=Mathf.Min(1.75f,1.1f/Mathf.Tan(.5f*cam.fieldOfView*Mathf.Deg2Rad));
        start=cam.ViewportToWorldPoint(new Vector3(.5f-lateral*.00064f,.315f-power*.071f,depth));
        readyScale=depth*Mathf.Tan(.5f*cam.fieldOfView*Mathf.Deg2Rad)*cam.aspect*2.48f;
        orientacion=Quaternion.Euler(-12-power*15,lateral*.25f,-lateral*.08f);
        Disc.SetPositionAndRotation(start,orientacion);
        Disc.localScale=Vector3.one*readyScale;
    }
    void Update(){
        frames++;
        seconds+=Time.unscaledDeltaTime;
        if(seconds>=4){
            Debug.Log($"Siloe {mode} {Screen.width}x{Screen.height} {frames/seconds:F1} fps");
            frames=0; seconds=0;
        }
        Vector2 p=Input.mousePosition;
        p=new Vector2(p.x,Screen.height-p.y)/Unit;
        bool down=Input.GetMouseButtonDown(0),held=Input.GetMouseButton(0),up=Input.GetMouseButtonUp(0);
        if(down)press=p;
        if(!paused)sonido.Actualizar(Time.deltaTime,mode==Mode.Aim || mode==Mode.Flying);
        if(paused){
            sonido.musica.Actualizar(Time.unscaledDeltaTime,false);
            if((down && PlayButton.Contains(p)) || Input.GetKeyDown(KeyCode.Escape)){
                paused=false;
                sonido.Pausar(false);
            }
            else if(mode!=Mode.Patio && down && BackButton.Contains(p))Patio();
            else if(down)AjustarSonido(p);
            return;
        }
        if(mode==Mode.Seleccion){
            if(Input.GetKeyDown(KeyCode.Escape) || (down && Volver.Contains(p)))CerrarSeleccion();
            else if(down && PlayButton.Contains(p))Play();
            else if(down)Elegir(p);
            return;
        }
        if(mode==Mode.Patio){
            if(down && BotonRocola.Contains(p)){
                paused=true;
                sonido.Pausar(true);
                return;
            }
            if(down && PlayButton.Contains(p)){ Play();return; }
            if(down && CambiarRival.Contains(p)){SiguienteRival();return;}
            if(down && Ficha.Contains(p)){
                mode=Mode.Seleccion;
                court.cam.cullingMask=0;
                cambio=Time.time;
                return;
            }
            if(held){
                orbit=Mathf.Clamp(orbit+(p.x-press.x)*.17f,-22,22);
                VistaPatio();
                press=p;
            }
            return;
        }
        if(mode==Mode.Finished){
            if(down && PlayButton.Contains(p))Play();
            else if((down && BackButton.Contains(p)) || Input.GetKeyDown(KeyCode.Escape))Patio();
            return;
        }
        if((down && PauseButton.Contains(p)) || Input.GetKeyDown(KeyCode.Escape)){
            if(mode==Mode.Aim)mode=Mode.Ready;
            paused=true;
            sonido.Pausar(true);
            return;
        }
        if(down && HelpButton.Contains(p)){assist=!assist;return;}
        elapsed+=Time.deltaTime;
        switch(mode){
            case Mode.Ready:
                zoom=Mathf.MoveTowards(zoom,0,Time.deltaTime*3);
                power=lateral=0;
                PositionDisc();
                if(down && p.y>.36f*H && p.y<H-.125f*H){
                    recorrido=Mathf.Min(.24f*H,H-press.y-28);
                    mode=Mode.Aim;
                }
                break;
            case Mode.Aim:
                if((!held&&!up) || Input.touchCount>1 ||
                    (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
                    mode=Mode.Ready;
                    break;
                }
                power=Mathf.Clamp01((p.y-press.y)/recorrido);
                lateral=Mathf.Clamp(press.x-p.x,-238,238);
                target=Tiro.Apuntar(lateral,power);
                zoom=Mathf.MoveTowards(zoom,Mathf.SmoothStep(0,1,Mathf.Clamp01(power*2.8f)),Time.deltaTime*4);
                PositionDisc();
                if(up){
                    if(power<.12f)mode=Mode.Ready;
                    else Fire();
                }
                break;
            case Mode.Flying:
                Simulate();
                break;
            case Mode.Impact:
                if(elapsed<1.23f)break;
                if(turn==0){
                    turn=1;
                    Vector2 jitter=Random.insideUnitCircle*Random.Range(.18f,.46f);
                    target=Tiro.Mecha(Random.Range(0,4))*.88f+jitter;
                    power=.68f;
                    lateral=0;
                    Disc.gameObject.SetActive(true);
                    PositionDisc();
                    Fire();
                }else if(round==Rounds){
                    mode=Mode.Finished;
                    elapsed=0;
                    court.grada.Final(points[0].CompareTo(points[1]));
                    sonido.musica.Final(points[0],points[1]);
                }
                else NewRound();
                break;
        }
    }
    void OnApplicationPause(bool value){
        if(value && mode==Mode.Aim)mode=Mode.Ready;
        if(sonido!=null)sonido.Pausar(paused,value);
    }
    void LateUpdate(){
        if(paused || court==null || mode==Mode.Seleccion)return;
        if(mode==Mode.Finished)elapsed+=Time.deltaTime;
        bool vuelo=mode==Mode.Flying && tiro.golpe==Tiro.Golpe.Ninguno;
        float interes=vuelo?1:mode==Mode.Aim?Mathf.Clamp01(power*1.3f):0;
        float mirada=vuelo?Mathf.Cos(tiro.tiempo/tiro.vuelo.duracion*Mathf.PI*2):interes;
        court.grada.Actualizar(Time.deltaTime,interes,mirada);
        if(mode==Mode.Impact){
            // Mantener el detalle del contacto, luego revelar la reacción de la grada.
            zoom=Encuadre(tiro.DesdeGolpe+elapsed);
            court.Zoom(zoom);
        }
    }
    static float Encuadre(float edad)=>Mathf.SmoothStep(1.48f,-.085f,Mathf.Clamp01((edad-.16f)/.47f));
    void Fire(){
        elapsed=0;
        anotador=-1;
        mode=Mode.Flying;
        burst=-1;
        spin=(turn==0?1:-1)*(360+power*360);
        tiro=new Tiro(Tiro.Vuelo.Crear(start,target),activas,previo);
        sonido.Soltar(power);
    }
    void Simulate(){
        bool volando=tiro.golpe==Tiro.Golpe.Ninguno;
        tiro.Avanzar(Mathf.Min(Time.deltaTime,.1f));
        float t=Mathf.Clamp01(tiro.tiempo/tiro.vuelo.duracion);
        bool contacto=tiro.golpe!=Tiro.Golpe.Ninguno;
        if(volando && contacto){
            burst=tiro.mecha;
            if(burst>=0){
                activas&=~(1<<burst);
                court.fuses[burst].SetActive(false);
            }
            sonido.Impacto(tiro.golpe,tiro.Premio,tiro.actual.p,turn,court.grada);
            court.grada.Impacto(turn,tiro.golpe,tiro.Premio);
            if(tiro.actual.fuera)Disc.gameObject.SetActive(false);
        }
        zoom=Mathf.MoveTowards(zoom,1.48f,Time.deltaTime*2.2f);
        float edad=tiro.DesdeGolpe;
        if(contacto)zoom=Encuadre(edad);
        float golpe=contacto?Mathf.Max(0,1-edad*6):0;
        court.Zoom(zoom+golpe*(burst>=0?.11f:.044f)*Mathf.Sin(edad*46));
        Disc.position=tiro.Posicion;
        Disc.localScale=Vector3.one*Mathf.Lerp(readyScale,1,Mathf.SmoothStep(0,1,t*1.7f));
        float giro=contacto?tiro.contacto/tiro.vuelo.duracion+.11f*(1-Mathf.Exp(-edad*9)):t;
        var baseGiro=Quaternion.Slerp(orientacion,Quaternion.Euler(-30,0,0),Mathf.Clamp01(t*1.25f));
        Disc.rotation=baseGiro*Quaternion.Euler(0,spin*giro,0);
        if(turn==1 && !previo.fuera){
            var otro=court.discs[0];
            otro.position=Cancha.OnClay(tiro.anterior.p,tiro.anterior.altura);
            otro.Rotate(0,tiro.anterior.v.x*Time.deltaTime*330f,0,Space.Self);
        }
        Vector2 a=contacto && !tiro.actual.fuera?tiro.actual.p:Vector2.one*9;
        Vector2 b=previo.fuera?Vector2.one*9:tiro.anterior.p;
        Shader.SetGlobalVector("_Discos",new Vector4(a.x,a.y,b.x,b.y));
        if(tiro.Listo)Score();
    }
    void Score(){
        elapsed=0;
        mode=Mode.Impact;
        int prize=tiro.Premio;
        if(prize>0)anotador=turn;
        points[turn]+=prize;
        result=prize==9?"¡MOÑONA!  +9":prize==6?"¡EMBOCINADA!  +6":prize==3?"¡MECHA!  +3":
            tiro.actual.fuera?"¡AFUERA!":tiro.golpe==Tiro.Golpe.Madera?"AL MARCO":
            tiro.golpe==Tiro.Golpe.Borde?"¡AL BORDE!":tiro.golpe==Tiro.Golpe.Tejo?"¡CHOQUE!":"EN GREDA";
        if(turn==0){
            resumen.Anotar(prize,tiro.actual.fuera);
            firstPrize=prize;
            previo=tiro.actual;
        }else if(firstPrize+prize==0 && (!tiro.anterior.fuera || !tiro.actual.fuera)){
            int winner=!tiro.anterior.fuera && (tiro.actual.fuera || tiro.anterior.p.sqrMagnitude<=tiro.actual.p.sqrMagnitude)?0:1;
            points[winner]++;
            if(winner==0)resumen.Mano();
            anotador=winner;
            result=winner==0?"TU MANO  +1":"SU MANO  +1";
        }
        Debug.Log($"Siloe ronda {round}, turno {turn}, {tiro.golpe} mira {target:F3} final {tiro.actual.p:F3} {result} {points[0]}-{points[1]}");
    }
    int firstPrize,burst=-1;
}
