using UnityEngine;

public sealed partial class Tejo {
    enum FaseSapo { Listo, Apunte, Rival, Vuelo, Resultado, Final }
    FaseSapo faseSapo;
    Argolla argolla;
    Transform mesaSapo,fichaSapo,sombraSapo;
    readonly System.Random azarSapo=new System.Random();
    float ultimoChoque;
    Vector3 salidaVisual;

    void JugarSapo(){
        if(mesaSapo==null){
            mesaSapo=new GameObject("Sapo · juego").transform;
            mesaSapo.SetParent(piezas.solar.transform,false);
            mesaSapo.localPosition=EstacionesPatio.BaseSapo;
            mesaSapo.localRotation=EstacionesPatio.GiroSapo;
            mesaSapo.localScale=Vector3.one*EstacionesPatio.EscalaSapo;
            CarrilSapo.Desplegar(mesaSapo);
            fichaSapo=FichaSapo.Crear(mesaSapo,false);
            sombraSapo=FichaSapo.Crear(mesaSapo,true);
        }
        mesaSapo.gameObject.SetActive(true);
        Shader.SetGlobalFloat("_CarrilSapo",1);
        mode=Mode.Sapo;
        giroDetalle=0;
        sonido.Reiniciar(false);
        Application.targetFrameRate=30;
        points[0]=points[1]=turn=0;
        round=1;
        zoom=1;
        PrepararArgolla();
        VistaSapo();
    }
    void PrepararArgolla(){
        argolla=null;
        elapsed=power=lateral=desvio=0;
        ultimoChoque=-1;
        faseSapo=turn==0?FaseSapo.Listo:FaseSapo.Rival;
        punteria=new Punteria(0,round,false,false);
        if(turn==1){
            target=Argolla.Rival(azarSapo,Rival,points[0]-points[1],round);
            sonido.Turno(Rival,round);
        }
    }
    void SoltarArgolla(){
        faseSapo=FaseSapo.Vuelo;
        salidaVisual=fichaSapo.localPosition;
        argolla=new Argolla(target);
        sonido.Soltar(power);
        elapsed=0;
    }
    void AccionSapo(Vector2 p,bool down,bool held,bool up){
        bool atras=Input.GetKeyDown(KeyCode.Escape);
        if(faseSapo==FaseSapo.Final){
            if(atras || (down && BackButton.Contains(p)))Patio();
            else if(down && PlayButton.Contains(p))JugarSapo();
            return;
        }
        if(atras || (down && PauseButton.Contains(p))){
            if(faseSapo==FaseSapo.Apunte)PrepararArgolla();
            paused=true;
            sonido.Pausar(true);
            return;
        }
        if(down && HelpButton.Contains(p) && faseSapo!=FaseSapo.Apunte){assist=!assist;return;}
        elapsed+=Time.deltaTime;
        switch(faseSapo){
            case FaseSapo.Listo:
                if(down && p.y>.36f*H && p.y<H-.125f*H){
                    recorrido=Mathf.Min(.24f*H,H-press.y-28);
                    inicioApunte=Time.unscaledTimeAsDouble;
                    desvio=punteria.Desvio(0);
                    faseSapo=FaseSapo.Apunte;
                }
                break;
            case FaseSapo.Apunte:
                if((!held && !up) || Input.touchCount>1 ||
                    (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
                    PrepararArgolla();
                    break;
                }
                power=Mathf.Clamp01((p.y-press.y)/recorrido);
                lateral=Mathf.Clamp(press.x-p.x,-170,170);
                if(!up)desvio=punteria.Desvio((float)(Time.unscaledTimeAsDouble-inicioApunte));
                if(up){
                    if(power<.12f)PrepararArgolla();
                    else{
                        target=Argolla.Apuntar(lateral,power,desvio);
                        SoltarArgolla();
                    }
                }
                break;
            case FaseSapo.Rival:
                float f=Mathf.SmoothStep(0,1,elapsed/.84f);
                power=f*(.65f+(target.y-Argolla.Centro)/2.15f);
                lateral=f*target.x/.006f;
                if(elapsed>=.92f)SoltarArgolla();
                break;
            case FaseSapo.Vuelo:
                argolla.Avanzar(Time.deltaTime);
                if(argolla.contacto!=Argolla.Contacto.Ninguno){
                    ultimoChoque=argolla.edad;
                    sonido.GolpeSapo(argolla,turn==0?jugador:Rival);
                }
                if(argolla.fin){
                    points[turn]+=argolla.puntos;
                    Debug.Log($"Siloe Sapo R{round} jugador {turn} +{argolla.puntos} rebotes {argolla.rebotes} marcador {points[0]}-{points[1]}");
                    faseSapo=FaseSapo.Resultado;
                    elapsed=0;
                }
                break;
            case FaseSapo.Resultado:
                if(elapsed<1.05f)break;
                if(turn==1 && round==Rounds){
                    faseSapo=FaseSapo.Final;
                    sonido.musica.Final(points[0],points[1]);
                    sonido.Entrada(true,Ganador,points[0]>points[1]);
                }else{
                    if(turn==1)round++;
                    turn=1-turn;
                    PrepararArgolla();
                }
                break;
        }
        VistaSapo();
    }

    Vector2 PantallaMesa(Vector3 p)=>Project(mesaSapo.TransformPoint(p));
    Vector3 PosicionVuelo(Vector3 p,float t)=>
        p+(salidaVisual-Argolla.Inicio)*(1-Mathf.SmoothStep(0,1,t/.245f));

    void VistaSapo(){
        var cam=court.cam;
        float edad=argolla?.edad??0;
        if(argolla!=null)zoom=Mathf.Clamp01((edad-.19f)/.65f);
        else zoom=Mathf.MoveTowards(zoom,0,Time.deltaTime/.61f);
        CarrilSapo.Encuadrar(cam,mesaSapo,Mathf.SmoothStep(0,1,zoom));
        float altoFondo=35*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f);
        fondoPatio.transform.localScale=new Vector3(altoFondo*cam.aspect,altoFondo,1);
        court.grada.EnPatio(cam.transform.rotation,zoom,true);
        // Preparación en la mano, detrás de la línea. A la salida se enlaza
        // con el tramo balístico sin alterar el punto de impacto.
        const float profundidad=1.73f;
        if(argolla==null){
            var mano=new Vector3(.5f-lateral*.00074f,.209f-.026f*power,profundidad);
            salidaVisual=mesaSapo.InverseTransformPoint(cam.ViewportToWorldPoint(mano));
        }
        float entrada=argolla?.entrada??0;
        Vector3 pos=argolla==null?salidaVisual:PosicionVuelo(argolla.posicion,edad);
        fichaSapo.gameObject.SetActive(entrada<1 && faseSapo!=FaseSapo.Final);
        fichaSapo.localPosition=pos;
        float enMano=1-Mathf.SmoothStep(0,1,edad/.26f);
        float escalaMano=28*profundidad*(2*altoFondo/35)/(H*EstacionesPatio.EscalaSapo*Argolla.Radio);
        float escala=Mathf.Lerp(1,escalaMano,enMano);
        fichaSapo.localScale=Vector3.one*escala*(1-entrada*.62f);
        float giro=argolla==null?Time.time*60:edad*790;
        float balanceo=argolla==null?-lateral*.12f:Mathf.Sin(edad*31)*Mathf.Clamp01((pos.y-Argolla.Tabla)*4)*13;
        fichaSapo.localRotation=Quaternion.Euler(-27*enMano,0,balanceo)*Quaternion.Euler(0,giro,0);
        bool sombra=entrada==0 && pos.y>=Argolla.Tabla && Mathf.Abs(pos.x)<.65f && pos.z>-.56f && pos.z<.46f;
        sombraSapo.gameObject.SetActive(sombra && faseSapo!=FaseSapo.Final);
        if(sombra)sombraSapo.localPosition=new Vector3(pos.x,Argolla.Tabla+.003f,pos.z);
    }

    void PintarSapo(){
        Board();
        if(faseSapo==FaseSapo.Final){
            Card(Centrar(H*.675f,326,94),ink,16);
            Title(points[0]==points[1]?"¡EMPATE!":points[0]>points[1]?"¡GANASTE!":"GANÓ "+Nombres[Rival],H*.675f-15,22,gold);
            Title("SAPO   •   "+points[0]+"  A  "+points[1],H*.675f+18,17,paper);
            Button(PlayButton,"REVANCHA",gold,24);
            Button(BackButton,"VOLVER AL PATIO",jade,16);
            return;
        }
        float alto=Mathf.Max(149,H*.193f);
        if(faseSapo==FaseSapo.Apunte){
            Medidor(Mathf.Clamp(H*.46f-181,138,alto),power<.29f || power>.94f);
            if(assist && power>=.12f){
                var mira=Argolla.Apuntar(lateral,power,0);
                for(int i=1;i<=8;i++){
                    float t=Argolla.Tiempo*i/12;
                    var punto=PantallaMesa(PosicionVuelo(Argolla.Trayectoria(mira,t),t));
                    Dot(punto,3.3f,ink);Dot(punto,2.2f,paper);
                }
                var meta=PantallaMesa(new Vector3(mira.x,Argolla.Tabla,mira.y));
                Dot(meta,7,ink);Dot(meta,5,gold);Dot(meta,2,ink);
            }
        }else if(faseSapo==FaseSapo.Listo){
            if(zoom>0){ControlesTiro();return;}
            Title("TU TURNO",alto-7,21,gold);
            Title("BOCA +50   •   FUERZA 65%",alto+17,14,paper);
            Title("FILAS   10   /   20   /   30",alto+38,12,paper);
            Title("JALA HACIA ABAJO Y SUELTA",H*.855f,16,paper);
        }else{
            Title(turn==0?"TU TIRO":"TIRA "+Nombres[Rival],alto,18,paper);
            if(faseSapo==FaseSapo.Resultado){
                string marca=argolla.puntos==50?"¡SAPO! +50":argolla.puntos>0?
                    (argolla.rebotes>0?"¡DE REBOTE! +":"¡ENTRÓ! +")+argolla.puntos:"SIN PUNTOS";
                Title(marca,H*.743f,26,argolla.puntos>0?gold:paper);
            }
            if(argolla!=null && ultimoChoque>=0){
                float t=(argolla.edad-ultimoChoque+(argolla.fin?elapsed:0))/.36f;
                if(t<1){
                    var c=PantallaMesa(argolla.impacto);
                    for(int i=0;i<10;i++){
                        float a=i*2.4f;
                        Dot(c+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(12+40*t),3*(1-t),i%2==0?gold:paper);
                    }
                }
            }
        }
        ControlesTiro();
    }
}
