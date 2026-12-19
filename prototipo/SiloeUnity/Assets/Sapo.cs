using UnityEngine;

public sealed partial class Tejo {
    enum FaseSapo { Listo, Apunte, Rival, Vuelo, Resultado, Final }
    FaseSapo faseSapo;
    Argolla.Plan planSapo;
    string IntencionSapo=>planSapo switch {
        Argolla.Plan.Centro=>"BUSCA EL SAPO DE 50",
        Argolla.Plan.Alta=>"VA POR EL SAPO DE ARRIBA",
        Argolla.Plan.Lateral=>"APUNTA A UN SAPO LATERAL",
        Argolla.Plan.Pared=>"APUNTA AL ESPALDAR",
        _=>"BUSCA UN HUECO EN LA TABLA"
    };
    Argolla argolla;
    readonly TandaSapo tanda=new TandaSapo();
    Transform mesaSapo,fichaSapo,sombraSapo;
    Mesh carril;
    readonly System.Random azarSapo=new System.Random();
    readonly Transform[] anteriores=new Transform[TandaSapo.Capacidad];
    int rondasSapo=1;
    MesaSapo tipoMesa;
    static readonly string[] nombresMesa={"SILOÉ","DOBLE","ALAMEDA"};
    Rect SelectorMesa(int i)=>new Rect(28+i*117,Mathf.Max(115,H*.16f)-23,110,46);
    static string PorcentajeAlto=>Mathf.RoundToInt(100*Argolla.FuerzaAlta)+"%";
    float ultimoChoque,zoomSalidaSapo;
    bool rapidoSapo,guiaSapo=true;
    Vector3 destello,salidaVisual;
    Rect AcelerarSapo=>AbrirPuntos;
    Rect DuracionSapo(int i)=>new Rect(15+i*117,H*.722f-23,107,46);
    bool ElegirOpcionSapo(Vector2 p){
        if(ElegirArgollas.Contains(p)){AbrirArgollas(ligaSapo.Acabado);return true;}
        for(int i=0;i<nombresMesa.Length;i++){
            if(SelectorMesa(i).Contains(p)){
                tipoMesa=(MesaSapo)i;
                piezas.ElegirMesa(tipoMesa);
                return true;
            }
            if(!DuracionSapo(i).Contains(p))continue;
            rondasSapo=i==0?1:Rounds;
            return true;
        }
        return false;
    }
    void OpcionesSapo(){
        for(int i=0;i<nombresMesa.Length;i++)
            Button(SelectorMesa(i),nombresMesa[i],(int)tipoMesa==i?gold:ink,14);
        Button(ElegirArgollas,"ARGOLLAS",uva,14);
        Button(DuracionSapo(0),"1 RONDA",rondasSapo==1?gold:ink,15);
        Button(DuracionSapo(1),Rounds+" RONDAS",rondasSapo==Rounds?gold:ink,15);
    }

    void JugarSapo(){
        PrepararMarcador();
        if(mesaSapo==null){
            mesaSapo=new GameObject("Sapo · juego").transform;
            mesaSapo.SetParent(piezas.solar.transform,false);
            mesaSapo.localPosition=EstacionesPatio.BaseSapo;
            mesaSapo.localRotation=EstacionesPatio.GiroSapo;
            mesaSapo.localScale=Vector3.one*EstacionesPatio.EscalaSapo;
            carril=CarrilSapo.Desplegar(mesaSapo);
            fichaSapo=FichaSapo.Crear(mesaSapo,false);
            sombraSapo=FichaSapo.Crear(mesaSapo,true);
            for(int i=0;i<anteriores.Length;i++)
                anteriores[i]=Instantiate(fichaSapo,mesaSapo,false);
        }
        var modelo=FichaSapo.Modelo(ligaSapo.Acabado);
        fichaSapo.GetComponent<MeshFilter>().sharedMesh=modelo;
        foreach(var anterior in anteriores)anterior.GetComponent<MeshFilter>().sharedMesh=modelo;
        CarrilSapo.Colorear(carril,retoIndividual?zonaPostal:EnMauro?1:EnGira?escalaViaje:EnCopaSapo?zona:-1);
        mesaSapo.gameObject.SetActive(true);
        Shader.SetGlobalFloat("_CarrilSapo",1);
        piezas.Ampliar(0,0);
        piezas.MostrarClub(false,false);
        puntosAbiertos=false;
        mode=Mode.Sapo;
        giroDetalle=0;
        sonido.Reiniciar(false,EnMauro?1:EnGira?escalaViaje+3:tipoMesa==MesaSapo.Alameda?1:tipoMesa==MesaSapo.Doble?2:0);
        Application.targetFrameRate=30;
        points[0]=points[1]=turn=0;
        entregar=Dos;
        round=1;
        if(EnCopaSapo){
            round+=RutaSapo.rondas;
            if(RutaSapo.Reanudar(tanda,tipoMesa,points))turn=RutaSapo.Turno;

            Debug.Log($"Siloe Copa Sapo {barrios[zona]} mesa {tipoMesa} duelo {paso+1} rival {Nombres[Rival]} ronda {round}");
        }
        zoom=Dos || (EnCopaSapo && RutaSapo.Jugadas>0)?0:1;
        if(!EnCopaSapo)tanda.Recoger(tipoMesa);
        PrepararArgolla();
        if(!Dos)Ensenar(1);
        VistaSapo();
    }
    void PrepararArgolla(){
        argolla=null;
        elapsed=power=lateral=desvio=0;
        ultimoChoque=-1;
        faseSapo=Humano?FaseSapo.Listo:FaseSapo.Rival;
        int dificultad=retoIndividual?zonaPostal*5:EnGira?Pasaporte.Dificultad[escalaViaje]:EnCopaSapo?zona*LigaSapo.Duelos+paso:-1;
        punteria=new Punteria(EstadioSapo?dificultad/3:0,1+tanda.Cantidad+(round-1)*TandaSapo.Capacidad,false,false,retoIndividual?semillaReto+1:0);
        if(!Humano){
            int tramo=round==rondasSapo && tanda.Cantidad>=3?5:Mathf.Min(round,3);
            if(EnMauro)target=Argolla.TiroMauro(azarSapo,points[0]-points[1],tanda.Cantidad,round,dificultad,out planSapo);
            else target=Argolla.Rival(EnCopaSapo?RutaSapo.AzarRival():azarSapo,Rival,points[0]-points[1],tramo,tipoMesa,dificultad,out planSapo);
            if(EnMauro && tanda.Cantidad%2==0)court.grada.PrepararLocal();
            if(tanda.Cantidad==0)sonido.Turno(Rival,round);
        }
    }
    void SoltarArgolla(){
        faseSapo=FaseSapo.Vuelo;
        zoomSalidaSapo=zoom;
        salidaVisual=fichaSapo.localPosition;
        argolla=tanda.Lanzar(target);
        sonido.Soltar(power);
        elapsed=0;
    }
    void AccionSapo(Vector2 p,bool down,bool held,bool up){
        bool atras=Input.GetKeyDown(KeyCode.Escape);
        if(ConsultarPuntos(p,down,atras))return;
        if(faseSapo==FaseSapo.Final){
            if(retoIndividual){AccionFinReto(p,down);return;}
            if(EnGira){AccionResultadoViaje(p,down);return;}
            if(EnCopaSapo && copaSapo && down && PremioArgolla.Contains(p)){AbrirArgollas(zona+1);return;}
            if(atras || (down && BackButton.Contains(p)))SalirDelDuelo();
            else if(down && PlayButton.Contains(p)){
                if(EnCopaSapo)ContinuarCopaSapo();else JugarSapo();
            }
            return;
        }
        if(atras || (down && PauseButton.Contains(p))){
            if(faseSapo==FaseSapo.Apunte)PrepararArgolla();
            paused=true;
            sonido.Pausar(true);
            return;
        }
        if(down && HelpButton.Contains(p) && !EsperarSapo && faseSapo!=FaseSapo.Apunte){guiaSapo=!guiaSapo;return;}
        if(!Humano && down && AcelerarSapo.Contains(p)){rapidoSapo=!rapidoSapo;return;}
        float dt=Time.deltaTime*(!Humano && rapidoSapo?2:1);
        elapsed+=dt;
        switch(faseSapo){
            case FaseSapo.Listo:
                if(down && p.y>.36f*H && p.y<H-.125f*H){
                    recorrido=Mathf.Min(.24f*H,H-press.y-28);
                    inicioApunte=Time.unscaledTimeAsDouble;
                    cicloRumbo=0;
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
                if(MostrarFlechas)cicloRumbo=Mathf.Repeat(cicloRumbo+dt*CarrilSapo.Ritmo(power),1);
                lateral=Mathf.Clamp(press.x-p.x,-170,170);
                if(!up)desvio=punteria.Desvio((float)(Time.unscaledTimeAsDouble-inicioApunte));
                if(up){
                    if(power<.12f)PrepararArgolla();
                    else{
                        target=Argolla.ApuntarJugador(lateral,power,desvio,guiaSapo,tipoMesa);
                        SoltarArgolla();
                    }
                }
                break;
            case FaseSapo.Rival:
                float f=Mathf.SmoothStep(0,1,elapsed/.55f);
                power=f*Argolla.Fuerza(target.y);
                lateral=f*target.x/.006f;
                if(elapsed>=(EnMauro && tanda.Cantidad%2==0?.91f:.62f))SoltarArgolla();
                break;
            case FaseSapo.Vuelo:
                tanda.Avanzar(dt);
                if(tanda.Sonora!=null || tanda.Tintineo){
                    ultimoChoque=tanda.Tiempo;
                    destello=tanda.Impacto;
                    if(tanda.Tintineo)sonido.ChoqueArgollas(destello.x);
                    if(tanda.Sonora!=null)sonido.GolpeSapo(tanda.Sonora);
                }
                if(!tanda.EnJuego){
                    points[turn]+=tanda.Premio;
                    if(tanda.Completa && !EstadioSapo)balance[turn].CerrarTanda(tanda);
                    if(EnCopaSapo){
                        if(turn==1 && tanda.Completa)GuardarCopaSapo();
                        else{
                            RutaSapo.Anotar(target,points[0],points[1],azarSapo);
                            ligaSapo.ultimaZona=zona;
                            ligaSapo.Guardar();
                        }
                    }
                    if(!Dos && turn==1 && tanda.Completa && round==rondasSapo){
                        if(EnMauro)premioNorte=Local.RegistrarNorte(false,points[0],points[1]);
                        else if(EnGira)selloNuevo=Libreta.Registrar(escalaViaje,points[0],points[1]);
                        Pagar(1,points[0].CompareTo(points[1]),EnCopaSapo && copaSapo);
                    }
                    bool especial=tanda.Choques>0 || argolla.puntos>=50;
                    court.grada.ReaccionSapo(turn,tanda.Premio,argolla.puntos>=50,tanda.Choques>0,argolla.TocoBronce);
                    sonido.ReaccionSapo(turn==0?jugador:Rival,turn,tanda.Premio,
                        especial || (argolla.TocoBronce && tanda.Cantidad%3==0));
                    Debug.Log($"Siloe Sapo R{round} jugador {turn} tiro {tanda.Cantidad} +{tanda.Premio} choques {tanda.Choques} tanda {tanda.Puntos} marcador {points[0]}-{points[1]}");
                    faseSapo=FaseSapo.Resultado;
                    elapsed=0;
                }
                break;
            case FaseSapo.Resultado:
                if(EsperarSapo?!(down && HelpButton.Contains(p)):elapsed<(tanda.Completa?1.42f:Humano?1.06f:.88f))break;
                if(tanda.Completa){
                    if(retoIndividual){
                        faseSapo=FaseSapo.Final;
                        FinRetoIndividual();
                        break;
                    }
                    if(turn==1 && round==rondasSapo){
                        faseSapo=FaseSapo.Final;
                        if(Dos)serieLocal.Anotar(points[0],points[1]);
                        court.grada.Final(points[0]-points[1]);
                        sonido.musica.Final(points[0],points[1]);
                        sonido.Entrada(true,Ganador,points[0]>points[1]);
                        break;
                    }
                    CambioSapo();
                }
                PrepararArgolla();
                break;
        }
        VistaSapo();
    }

    Vector2 PantallaMesa(Vector3 p)=>Project(mesaSapo.TransformPoint(p));
    Vector3 PosicionVuelo(Vector3 p,float t)=>
        p+(salidaVisual-Argolla.Inicio)*(1-Mathf.SmoothStep(0,1,t/.245f));

    void VistaSapo(bool conservarZoom=false){
        if(rumboVisible!=MostrarFlechas){
            rumboVisible=MostrarFlechas;
            CarrilSapo.OcultarMarcas(carril,rumboVisible);
        }
        var cam=court.cam;
        float edad=argolla?.edad??0;
        float original=zoom;
        if(faseSapo==FaseSapo.Vuelo)zoom=Mathf.Lerp(zoomSalidaSapo,1,(edad-.19f)/.65f);
        else if(faseSapo==FaseSapo.Resultado)zoom=1-Mathf.Clamp01((elapsed-.22f)/.52f);
        else{
            float acercar=faseSapo==FaseSapo.Apunte && guiaSapo?.38f*Mathf.Clamp01(power/.36f):0;
            zoom=Mathf.MoveTowards(zoom,acercar,Time.deltaTime/.55f);
        }
        if(conservarZoom)zoom=original;
        if(CamaraEstable)zoom=0;
        float detalle=puntosAbiertos?1:zoom;
        CarrilSapo.Encuadrar(cam,mesaSapo,Mathf.SmoothStep(0,1,detalle));
        float altoFondo=35*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f);
        fondoPatio.transform.localScale=new Vector3(altoFondo*cam.aspect,altoFondo,1);
        court.grada.EnPatio(cam.transform.rotation,detalle,true,EstadioSapo);
        // Preparación en la mano, detrás de la línea. A la salida se enlaza
        // con el tramo balístico sin alterar el punto de impacto.
        const float profundidad=1.73f;
        if(argolla==null && !puntosAbiertos){
            var mano=new Vector3(.5f-lateral*.00074f,.209f-.026f*power,profundidad);
            salidaVisual=mesaSapo.InverseTransformPoint(cam.ViewportToWorldPoint(mano));
        }
        // Las que se quedaron siguen en la mesa y pueden volver a moverse.
        for(int i=0;i<anteriores.Length;i++){
            var vieja=tanda[i];
            var obj=anteriores[i];
            bool mostrar=vieja!=null && vieja!=argolla && vieja.entrada<1 && (vieja.EnMesa || !vieja.fin || vieja.puntos>0);
            if(mostrar!=obj.gameObject.activeSelf)obj.gameObject.SetActive(mostrar);
            if(!mostrar)continue;
            obj.localPosition=vieja.posicion;
            obj.localScale=Vector3.one*(1-vieja.entrada*.62f);
            obj.localRotation=vieja.Inclinacion*Quaternion.Euler(0,vieja.edad*790,0);
        }
        float entrada=argolla?.entrada??0;
        Vector3 pos=argolla==null?salidaVisual:PosicionVuelo(argolla.posicion,edad);
        fichaSapo.gameObject.SetActive(!puntosAbiertos && entrada<1 && faseSapo!=FaseSapo.Final);
        fichaSapo.localPosition=pos;
        float enMano=1-Mathf.SmoothStep(0,1,edad/.26f);
        float escalaMano=28*profundidad*(2*altoFondo/35)/(H*EstacionesPatio.EscalaSapo*Argolla.Radio);
        float escala=Mathf.Lerp(1,escalaMano,enMano);
        fichaSapo.localScale=Vector3.one*escala*(1-entrada*.62f);
        float giro=argolla==null?Time.time*60:edad*790;
        float balanceo=argolla==null?-lateral*.12f:Mathf.Sin(edad*31)*Mathf.Clamp01((pos.y-Argolla.Tabla)*4)*13;
        fichaSapo.localRotation=(argolla?.Inclinacion??Quaternion.identity)*Quaternion.Euler(-27*enMano,0,balanceo)*Quaternion.Euler(0,giro,0);
        bool sombra=entrada==0 && pos.y>=Argolla.Tabla && Mathf.Abs(pos.x)<.65f && pos.z>-.56f && pos.z<.46f;
        sombraSapo.gameObject.SetActive(!puntosAbiertos && sombra && faseSapo!=FaseSapo.Final);
        if(sombra)sombraSapo.localPosition=new Vector3(pos.x,Argolla.Tabla+.003f,pos.z);
    }

    bool rumboVisible;
    float cicloRumbo;
    bool MostrarFlechas=>faseSapo==FaseSapo.Apunte && !guiaSapo && power>=.12f;
    void MarcaRumbo(Vector2 centro,float giro,float ancho,float grosor,Color color){
        var m=GUI.matrix;
        GirarUI(m,centro,giro,new Vector2(32,12));
        Fill(new Rect(32-ancho*.5f,12-grosor*.5f,ancho,grosor),color,grosor*.5f);
        GUI.matrix=m;
    }
    void MostrarRumbo(){
        // Anclar la marca a la raya real, incluso en pantallas cortas.
        var raya=PantallaMesa(new Vector3(0,.032f,Argolla.Linea));
        float pendiente=CarrilSapo.Pendiente(lateral,power,desvio);
        float giro=Mathf.Atan(pendiente)*Mathf.Rad2Deg;
        float escala=Mathf.Clamp(H/850f,.74f,1);
        raya.x+=pendiente*74*escala;
        MarcaRumbo(raya,giro,30*escala,13*escala,ink);
        MarcaRumbo(raya,giro,24*escala,7*escala,gold);
        for(int i=0;i<3;i++){
            float luz=.5f+.5f*Mathf.Cos(2*Mathf.PI*(cicloRumbo-i*.24f));
            float y=(37+i*25)*escala;
            var centro=raya+new Vector2(pendiente*y,-y);
            float largo=(30-3*i)*escala;
            var color=Color.Lerp(paper,gold,i==2?1:.65f*luz);
            color.a=.55f+.12f*i+.21f*luz;
            for(int capa=0;capa<2;capa++)for(int lado=-1;lado<=1;lado+=2){
                float angulo=giro+lado*(23+3*i);
                var tramo=Quaternion.Euler(0,0,angulo)*Vector3.right;
                MarcaRumbo(centro+(Vector2)tramo*(lado*largo*.5f),angulo,
                    largo+(capa==0?12:7)*escala,(capa==0?12:7)*escala,capa==0?ink:color);
            }
        }
    }
    int NumeroSapo=>tanda.Cantidad+(argolla==null?1:0);
    void ContadorSapo(){
        int n=NumeroSapo;
        var barra=Centrar(108,312,32);
        Fill(barra,ink,10);
        Text(new Rect(48,94,85,28),EnGira && rondasSapo==1?Pasaporte.Nombres[escalaViaje]:rondasSapo==1?nombresMesa[(int)tipoMesa]:"RONDA "+round+"/"+rondasSapo,12,paper);
        for(int i=0;i<TandaSapo.Capacidad;i++){
            var p=new Vector2(146+21*i,108);
            var a=tanda[i];
            bool actual=i==n-1 && (argolla==null || faseSapo==FaseSapo.Vuelo);
            if(actual)Dot(p,10,paper);
            Dot(p,actual?8:7,actual?gold:a==null?paper:a.puntos>0?jade:new Color32(107,76,84,255));
            Dot(p,4,ink);
            if(!actual && a!=null && a.puntos>0)Dot(p,2,gold);
        }
        Text(new Rect(263,94,86,28),"+"+tanda.Puntos,15,gold);
    }
    string ConsejoSapo(){
        var figura=Argolla.BocaCercana(target,tipoMesa);
        var error=target-figura.objetivo;
        if(argolla.TocoBronce && Mathf.Abs(error.x)<.23f*figura.escala){
            if(Mathf.Abs(error.x)>.105f*figura.escala)
                return error.x<0?"MUEVE LA MIRA A LA DERECHA":"MUEVE LA MIRA A LA IZQUIERDA";
            return error.y<0?"UN POCO MÁS DE FUERZA":"UN POCO MENOS DE FUERZA";
        }
        if(target.y>.54f){
            if(figura.elevacion>0 && Mathf.Abs(target.x)<.14f)return "ARRIBA AL "+PorcentajeAlto;
            if(Mathf.Abs(target.y-Argolla.BlancoPared(1).y)>.045f)return "PARED AL 94%";
            return Mathf.Abs(target.x)<.26f?"ABRE UN POCO EL TIRO":"ACERCA LA MIRA AL CENTRO";
        }
        if(Mathf.Abs(target.x)>.645f)return target.x<0?"MUEVE LA MIRA A LA DERECHA":"MUEVE LA MIRA A LA IZQUIERDA";
        if(target.y<-.43f)return "TE QUEDASTE CORTO";
        if(target.y>.41f)return "PRUEBA CON MENOS FUERZA";
        return "BUSCA EL CENTRO DEL ARO";
    }
    void PintarSapo(){
        Board();
        if(puntosAbiertos){PuntosDeMesa();return;}
        if(faseSapo==FaseSapo.Final){
            if(retoIndividual){ResultadoReto();return;}
            if(Dos){ResultadoDos();return;}
            if(!EstadioSapo){ResultadoLibre();return;}
            Title(Recibo,H*.542f,15,gold);
            if(EnGira)ResultadoViaje();else ResultadoCopaSapo();
            return;
        }
        float alto=Mathf.Max(149,H*.193f);
        if(faseSapo==FaseSapo.Apunte){
            Medidor(Mathf.Clamp(H*.46f-181,138,alto),power<.29f || power>.97f);
            if(MostrarFlechas)MostrarRumbo();
            if(guiaSapo && power>=.12f){
                var mira=Argolla.ApuntarJugador(lateral,power,desvio,true,tipoMesa);
                for(int i=1;i<=8;i++){
                    float t=Argolla.Tiempo*i/12;
                    var punto=PantallaMesa(PosicionVuelo(Argolla.Trayectoria(mira,t),t));
                    Dot(punto,3.3f,ink);Dot(punto,2.2f,paper);
                }
                var figura=Argolla.BocaCercana(mira,tipoMesa);
                var desajuste=mira-figura.objetivo;
                bool boca=Mathf.Abs(desajuste.x)<.15f*figura.escala && Mathf.Abs(desajuste.y)<.07f*figura.escala;
                bool altoDoble=figura.elevacion>0 && Mathf.Abs(mira.x)<.14f;
                bool pared=mira.y>.54f && !altoDoble;
                Vector3 puntoFinal=boca?figura.boca+new Vector3(desajuste.x,desajuste.y,0):
                    new Vector3(mira.x,Argolla.Tabla,mira.y);
                if(pared || altoDoble){
                    float z=pared?Argolla.Pared(1).z:figura.boca.z;
                    float tiempo=Argolla.Tiempo*(z-Argolla.Inicio.z)/(mira.y-Argolla.Inicio.z);
                    puntoFinal=Argolla.Trayectoria(mira,tiempo);
                }
                var meta=PantallaMesa(puntoFinal);
                Dot(meta,7,ink);Dot(meta,5,gold);Dot(meta,2,ink);
                string referencia=pared?"PARED 94%":altoDoble?"ARRIBA "+PorcentajeAlto:figura.valor==80?"LATERAL 65%":"BOCA 65%";
                Title(referencia+"   •   ARGOLLA "+NumeroSapo+"/6",H*.685f,14,paper);
            }
        }else if(faseSapo==FaseSapo.Listo){
            if(zoom>0){ControlesTiro();return;}
            if(EstadioSapo){
                alto=144;
                Fill(Centrar(157,302,61),new Color32(32,19,37,226),14);
            }else{
                Fill(Centrar(alto+15,332,68),new Color32(32,19,37,228),14);
            }
            Title(retoIndividual?MesasZona[zonaPostal]:(Dos?"J"+(turn+1)+" • ":EnCopaSapo?barrios[zona]+"   •   ":EnGira?Pasaporte.Nombres[escalaViaje]+" • ":"TU ")+"ARGOLLA "+(tanda.Cantidad+1)+" / 6",alto-5,EstadioSapo?15:19,gold);
            string pista=tipoMesa==MesaSapo.Alameda?"CENTRO +50   •   LADOS +80   •   65%":
                tipoMesa==MesaSapo.Doble?"ABAJO +50 AL 65%   •   ARRIBA +80 AL "+PorcentajeAlto:"BOCA +50   •   FUERZA 65%";
            Title(pista,alto+(EstadioSapo?13:17),13,paper);
            Title("FILAS 10 / 20 / 30    •    PARED +40 AL 94%",alto+(EstadioSapo?31:38),12,paper);
            Title("JALA HACIA ABAJO Y SUELTA",H*.855f,16,paper);
        }else{
            bool plan=!Humano && (faseSapo==FaseSapo.Rival || faseSapo==FaseSapo.Vuelo);
            string tirador=(Dos?"J"+(turn+1):turn==0?"TU TIRO":NombreTejo(Rival))+"  "+NumeroSapo+"/6";
            if(plan){
                Fill(Centrar(156,288,55),ink,13);
                Text(Centrar(144,280,24),tirador,16,paper);
                Text(Centrar(168,280,22),EnMauro && planSapo==Argolla.Plan.Lateral?"¡SE LA JUEGA POR 80!":IntencionSapo,13,gold);
            }else Title(tirador,alto,18,paper);
            if(faseSapo==FaseSapo.Resultado){
                string marca=tanda.Premio==0?(tanda.Choques>0?"¡CHOQUE!":"SIN PUNTOS"):
                    (tanda.Premio>argolla.puntos?"¡CARAMBOLA!":argolla.puntos==40?"¡PARED!":
                    argolla.puntos==80?(tipoMesa==MesaSapo.Doble?"¡ARRIBA!":"¡LATERAL!"):argolla.puntos==50?"¡SAPO!":
                    tanda.Choques>0 || argolla.rebotes>0?"¡DE REBOTE!":"¡ENTRÓ!")+" +"+tanda.Premio;
                Title(marca,H*.744f,23,tanda.Premio>0?gold:paper);
                if(tanda.Completa)Title("TOTAL DEL TURNO   "+tanda.Puntos,H*.811f,17,gold);
                else if(Humano && tanda.Premio==0)Title(ConsejoSapo(),H*.811f,14,paper);
            }
            if(argolla!=null && ultimoChoque>=0){
                float t=(tanda.Tiempo-ultimoChoque+(faseSapo==FaseSapo.Resultado?elapsed:0))/.36f;
                if(t<1){
                    var c=PantallaMesa(destello);
                    for(int i=0;i<10;i++){
                        float a=i*2.4f;
                        Dot(c+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(12+40*t),3*(1-t),i%2==0?gold:paper);
                    }
                }
            }
        }
        ControlesTiro();
        if(PuedeConsultar)Button(AbrirPuntos,"PUNTAJES",ink,14);
        if(!Humano)Button(AcelerarSapo,rapidoSapo?"RIVAL  X2":"RIVAL  X1",rapidoSapo?gold:ink,14);
    }
}
