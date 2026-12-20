using UnityEngine;

public sealed partial class Tejo {
    LigaSiloe liga;
    LigaSiloe.Ruta Ruta=>liga.Actual(jugador,zona);
    int CopasZona=>liga.Copas(zona);
    LigaSiloe.Premio premio;
    LigaSiloe.Cruce cruce;
    int Ganador=>points[0]==points[1]?-1:points[0]>points[1]?jugador:Rival;
    bool enLiga;
    int rivalLibre,paso;
    Rivales.Decision decision;
    readonly System.Random dado=new System.Random();
    Material metal;
    Rect EntradaTorneo=>new Rect(13,16,104,52);
    Rect Copas=>new Rect(277,.226f*H-25,94,50);
    Rect Acabado=>Centrar(.737f*H,336,54);
    Rect Omitir=>Centrar(.90f*H,270,54);
    static readonly Color jade=new Color32(4,131,113,255);
    void InsigniaTorneo(){
        var r=EntradaTorneo;
        Card(r,ink,17);
        IconoCiudad("mapa",new Vector2(r.x+22,r.center.y),27,gold);
        Text(new Rect(r.x+37,r.y+3,65,24),"CALI",15,gold);
        Text(new Rect(r.x+37,r.y+24,65,22),DuelosCali+" / 5",12,paper);
    }
    void PrepararLiga(){
        liga=LigaSiloe.Cargar();
        ligaSapo=LigaSapo.Cargar();
        ValidarFichasParques();
        liga.invitadosSapo=ligaSapo.Invitados();
        juegoCali=DatosLocales.GetInt(ClaveJuego,0);
        if(juegoCali<0 || juegoCali>2)juegoCali=0;
        zona=UltimaCali;
        metal=court.discs[0].GetComponent<Renderer>().material;
        metal.SetColor("_Team",LigaSiloe.Tinte(liga.acabado));
    }
    void SalirLiga(){
        if(EnCopaSapo)SalirCopaSapo();
        if(enLiga)Rival=rivalLibre;
        enLiga=false;
    }
    void AbrirLiga(){
        SalirLiga();
        mode=Mode.Liga;
        court.cam.cullingMask=0;
        sonido.Reiniciar(true);
        Application.targetFrameRate=20;
        if(mapaSapo)PrepararCopaSapo();
    }
    void AccionLiga(Vector2 p,bool down){
        if(Input.GetKeyDown(KeyCode.Escape) || (down && (Volver.Contains(p)||BackButton.Contains(p)))){
            AbrirCiudad();return;
        }
        if(!down)return;
        if(mapaSapo || mapaDomino){
            if(PlayButton.Contains(p))JugarTorneo();
            return;
        }
        if(Copas.Contains(p)){AbrirVitrina();return;}
        if(PlayButton.Contains(p))JugarTorneo();
        else if(Acabado.Contains(p)){
            if(liga.Acabados==1)return;
            liga.acabado=(liga.acabado+1)%liga.Acabados;
            liga.Guardar();
            metal.SetColor("_Team",LigaSiloe.Tinte(liga.acabado));
        }
    }
    void JugarTorneo(){
        if(mapaDomino){JugarMesaDeCali();return;}
        if(mapaSapo){
            PrepararCopaSapo();
            JugarSapo();
            return;
        }
        if(!liga.Abierta(zona)){AbrirCiudad();return;}
        liga.ultimaZona=zona;
        liga.Guardar();
        rivalLibre=Rival;
        enLiga=true;
        paso=Ruta.victorias;
        Rival=Oponente(paso);
        Play();
    }
    void PantallaLiga(){
        if(mapaDomino){RutaDeDomino();return;}
        if(mapaSapo){RutaDeSapo();return;}
        Dibujo(Arte("fondo"),new Rect(0,0,400,H));
        Banderas(-27);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Dibujo(Arte("corona"),Cuadro(new Vector2(200,.081f*H),48*Escala));
        Title(Mirador?"COPA SAN ANTONIO":Alameda?"COPA ALAMEDA":"EL REY DE SILOÉ",.145f*H,Mirador?28:34,gold);
        int actual=Ruta.victorias;
        int rival=Oponente(actual);
        var datos=Centrar(.226f*H,346,Mathf.Min(74,.092f*H));
        Card(datos,ink,19);
        var cara=new Vector2(66,datos.center.y);
        Dibujo(caras[jugador],Cuadro(cara,50),13);
        Text(new Rect(96,cara.y-28,184,26),Nombres[jugador],jugador==10?13:16,paper);
        Text(new Rect(98,cara.y-5,180,21),"NIVEL "+liga.Nivel+"   "+liga.experiencia%100+"/100 XP",12,gold);
        Fill(new Rect(103,cara.y+18,170,6),new Color(.38f,.28f,.38f),3);
        Fill(new Rect(103,cara.y+18,1+(liga.experiencia%100)*1.69f,6),jade,3);
        Fill(Copas,jade,13);
        Text(new Rect(280,cara.y-22,87,24),CopasZona+(CopasZona==1?" COPA":" COPAS"),13,gold);
        Text(new Rect(280,cara.y+1,87,22),"VER COPAS",11,paper);
        Title((Ruta.rondas>0 || Ruta.FaltaRival?"RONDA "+(Ruta.rondas+1)+"   •   ":"")+"DUELO "+(actual+1)+" DE 5",.313f*H,16,paper);
        Fill(Centrar(.385f*H,296,5),gold,2);
        for(int i=0;i<5;i++){
            int id=Oponente(i);
            Vector2 c=new Vector2(56+i*72,.385f*H);
            float r=i==actual?33:26;
            Dot(c,r+3,ink);Dot(c,r,i==actual?gold:i<actual?jade:paper);
            Dibujo(caras[id],Cuadro(c,2*r-6),r);
            if(i<actual){
                Vector2 marca=c+new Vector2(14,16);
                Dot(marca,13,gold);Dibujo(Arte("listo"),Cuadro(marca,19));
            }
        }
        var ficha=Centrar(.548f*H,352,.185f*H);
        Card(ficha,new Color32(57,25,62,255),22);
        Text(Centrar(.485f*H,344,32),Nombres[rival],rival==10?19:22,gold);
        var serie=liga.Historial(jugador,rival,zona);
        Text(Centrar(.527f*H,344,26),Ruta.FaltaRival?Ruta.Avance:serie.Jugado?serie.Cuenta:Rivales.Perfil(rival),Alameda?13:14,paper);
        Text(Centrar(.572f*H,345,32),Rivales.Pista[rival].ToUpperInvariant(),13,paper);
        for(int i=0;i<5;i++)Fill(new Rect(124+31*i,.607f*H,26,8),i<=actual?gold:ink,4);
        string nota=Mirador?(CopasZona==0?"PREMIO DE COPA • CINCO ESTRELLAS":"ESTRELLAS DEL MIRADOR DESBLOQUEADAS"):Alameda?(CopasZona==0?"PREMIO DE COPA • CANASTAS DE FRUTA":"CANASTAS DE FRUTA DESBLOQUEADAS"):liga.Acabados==1?(100-liga.experiencia)+" XP MÁS PARA EL TEJO PACÍFICO":liga.Acabados==2?(200-liga.experiencia)+" XP MÁS PARA EL TEJO GUAYABA":
            liga.Acabados==3?"GANA LA COPA PARA EL TEJO ORO":"ALAMEDA ABIERTA   •   FAROLES EN MI PATIO";
        Text(Centrar(.672f*H,375,28),nota,Alameda?12:13,gold);
        Card(Acabado,ink,16);
        GUI.DrawTexture(new Rect(45,Acabado.center.y-18,42,36),Arte("disco"),ScaleMode.ScaleToFit,true,0,LigaSiloe.Tinte(liga.acabado),0,0);
        Text(Acabado,"TEJO "+LigaSiloe.Esmaltes[liga.acabado],16,paper);
        if(liga.Acabados>1)Dibujo(Arte("cambio"),Cuadro(new Vector2(331,Acabado.center.y),26));
        Rotulo("boton",PlayButton.center.y+2,362);
        string accion=Ruta.FaltaRival?"SEGUIR • TURNO RIVAL":Ruta.rondas>0?"SEGUIR  "+Ruta.propio+" - "+Ruta.contrario:actual==4?"JUGAR LA FINAL":"JUGAR DUELO "+(actual+1);
        Text(PlayButton,accion,21,ink);
        Text(BackButton,"VOLVER A CALI",15,paper);
    }
    void AbrirVitrina(){
        SalirLiga();
        mode=Mode.Vitrina;
        court.cam.cullingMask=0;
        sonido.Reiniciar(true);
        Application.targetFrameRate=20;
    }
    void PintarVitrina(){
        Dibujo(Arte("fondo"),new Rect(0,0,400,H));
        Banderas(-25);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Title("MIS COPAS",.148f*H,36,gold);
        float y=.316f*H;
        // Copa de la cancha con asas, pie y el disco de oro.
        float k=.84f*Escala;
        for(int i=-1;i<=1;i+=2){
            var centro=new Vector2(200+i*68*k,y-23*k);
            Dot(centro,40*k,ink);Dot(centro,36*k,gold);Dot(centro,23*k,new Color32(65,29,65,255));
        }
        Fill(Centrar(y+57*k,44*k,60*k),ink,6);
        Fill(Centrar(y+57*k,34*k,56*k),gold,7);
        Dot(new Vector2(200,y-18*k),74*k,ink);
        Dot(new Vector2(200,y-18*k),69*k,new Color32(226,117,24,255));
        Dot(new Vector2(200,y-24*k),64*k,gold);
        Fill(Centrar(y-72*k,166*k,23*k),ink,10);
        Fill(Centrar(y-73*k,158*k,14*k),paper,9);
        GUI.DrawTexture(Centrar(y-7*k+Mathf.Sin(Time.time*3)*3,86*k,78*k),Arte("disco"),ScaleMode.ScaleToFit,true,0,LigaSiloe.Tinte(3),0,0);
        var placa=Centrar(y+85*k,196*k,42*k);
        Card(placa,ink,12);
        Text(placa,CopasZona+(CopasZona==1?" COPA":" COPAS"),20,gold);
        Title("CAMPEONES DE "+barrios[zona],.47f*H,17,paper);
        for(int i=0;i<Nombres.Length;i++){
            float r=Mathf.Min(22,H*.028f);
            var c=new Vector2(Columna(i),H*(i<6?.53f:i<11?.598f:.666f));
            bool tiene=liga.Campeon(i,zona);
            Dot(c,r+2,ink);Dot(c,r,tiene?gold:paper);
            Dibujo(caras[i],Cuadro(c,r*2-5),r);
            if(tiene)Dibujo(Arte("corona"),Cuadro(c+Vector2.down*(r*.93f),23));
            else Fill(Cuadro(c,r*2-5),new Color(.08f,.04f,.1f,.65f),r);
        }
        Text(Centrar(.748f*H,368,54),Mirador?(CopasZona==0?"GANA LOS CINCO DUELOS\nPARA ILUMINAR MI PATIO":"¡CINCO ESTRELLAS!\nEQUÍPALAS EN LUCES"):Alameda?(CopasZona==0?"GANA LOS CINCO DUELOS\nPARA DECORAR CON FRUTAS":"¡CANASTAS DE FRUTA!\nSAN ANTONIO YA ESTÁ ABIERTO"):
            CopasZona==0?"GANA LOS CINCO DUELOS\nPARA GANAR ORO Y FAROLES":liga.campeones==(1<<LigaSiloe.Total)-1?"¡TODO EL BARRIO ES CAMPEÓN!":"¡TEJO DE ORO Y FAROLES!\nALAMEDA YA ESTÁ ABIERTA",14,gold);
        Rotulo("boton",PlayButton.center.y+2,362);
        Text(PlayButton,CopasZona>0?"DECORAR MI PATIO":"VOLVER AL TORNEO",19,ink);
    }
    void Tarima(bool cierre){
        mode=cierre?Mode.Festejo:Mode.Presentacion;
        elapsed=0;
        var cam=court.cam;
        cam.orthographic=true;
        cam.orthographicSize=H*.005f;
        cam.transform.SetPositionAndRotation(new Vector3(0,0,-10),Quaternion.identity);
        cam.cullingMask=1<<Grada.Capa;
        fondoPatio.layer=Grada.Capa;
        fondoPatio.transform.localScale=new Vector3(2,cam.orthographicSize,1);
        fondoPatio.SetActive(true);
        court.grada.Presentar(jugador,Rival,cierre?points[0].CompareTo(points[1]):2);
        court.grada.AnimarPareja(0,0,H);
        if(!cierre)cruce=enLiga?liga.Historial(jugador,Rival,zona):default;
        sonido.Entrada(cierre,Ganador,Ganador==jugador);
    }
    void SalirTarima(){
        bool cierre=mode==Mode.Festejo;
        fondoPatio.SetActive(false);
        fondoPatio.layer=0;
        court.cam.cullingMask=-1;
        court.Diorama(false);
        LlenarGrada();
        elapsed=0;
        if(cierre){
            mode=Mode.Finished;
            court.grada.Final(points[0].CompareTo(points[1]));
        }else NewRound();
    }
    void PintarDuelo(){
        bool cierre=mode==Mode.Festejo;
        Banderas(-20);
        Title(Dos?"DUELO LOCAL":cierre?(premio.copa?(Mirador?"¡COPA SAN ANTONIO!":Alameda?"¡COPA ALAMEDA!":"¡REY DE SILOÉ!"):"FIN DEL DUELO"):
              enLiga?(paso==4?"LA FINAL":"DUELO "+(paso+1)+" DE 5"):EnGira?"PASAPORTE":"DUELO LIBRE",.12f*H,cierre && premio.copa && Mirador?25:29,gold);
        string sede=enLiga?(Mirador?"COPA SAN ANTONIO":Alameda?Rival>=8?"COPA ALAMEDA  •  "+Rivales.Origen[Rival-6]:"COPA ALAMEDA":"EL REY DE SILOÉ"):EnGira?Pasaporte.Nombres[escalaViaje]:barrios[canchaLibre];
        Title(cierre?points[0]+"   -   "+points[1]:sede,.177f*H,cierre?28:enLiga && Alameda?14:17,paper);
        if(!cierre){
            Dot(new Vector2(200,.424f*H),27,ink);
            Dot(new Vector2(200,.424f*H),23,red);
            Title("VS",.424f*H,20,paper);
        }else if(Ganador>=0){
            float x=Ganador==jugador?101:298;
            float t=Mathf.Clamp01((elapsed-.32f)/.46f);
            float rebote=Mathf.Sin(t*Mathf.PI);
            float y=.256f*H-11*rebote;
            if(t>0){
                Dibujo(Arte("corona"),Cuadro(new Vector2(x,y),t*42+rebote*12));
                for(int k=0;k<7;k++){
                    float a=k*Mathf.PI/6;
                    var p=new Vector2(x+Mathf.Cos(a)*(24+39*t),y-Mathf.Sin(a)*33*t);
                    Dot(p,rebote*4,k%2==0?paper:gold);
                }
            }
            Dibujo(medallas[Ganador],Cuadro(new Vector2(200,.424f*H),t*59+rebote*8));
            Title(Rivales.Estilo[Ganador],H*.574f,16,gold);
        }
        for(int i=0;i<2;i++){
            int id=i==0?jugador:Rival;
            var r=new Rect(14+197*i,.627f*H,175,44);
            Card(r,i==0?gold:red,11);
            Text(r,NombreTejo(id),id==10?13:id>=4?16:18,i==0?ink:paper);
        }
        if(Dos){
            Title(cierre?(Ganador<0?"EMPATE":"GANÓ J"+(Ganador==jugador?1:2)):"DOS PERSONAS",.752f*H,21,gold);
            Title(cierre?points[0]+" A "+points[1]:"5 RONDAS • MISMO CELULAR",.804f*H,15,paper);
            Button(Omitir,cierre?"VER RESULTADO":"A LA CANCHA",gold,17);
            return;
        }
        Title(cierre?(premio.copa?"¡LA COPA ES TUYA!":points[0]==points[1]?"EMPATE":points[0]>points[1]?(cruce.racha<0?"¡TE DESQUITASTE!":"¡GANASTE!"):cruce.racha>0?"¡SE DESQUITÓ!":"GANÓ "+NombreTejo(Rival)):
              cruce.Jugado?cruce.Desafio:Rivales.Rasgo[Rival],.752f*H,Rival==10?17:20,gold);
        Text(Centrar(.804f*H,394,36),cierre?"+"+premio.xp+" XP   •   "+Recibo:
             cruce.Jugado?cruce.Cuenta:Rivales.Pista[Rival].ToUpperInvariant(),14,paper);
        Button(Omitir,cierre?"VER RESULTADO":"A LA CANCHA",gold,17);
    }
    static void Pulso(){
#if UNITY_ANDROID && !UNITY_EDITOR
        // Respetar la preferencia háptica del sistema. Android decide si puede emitir el toque.
        using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity")){
            if(activity==null)return;
            activity.Call("runOnUiThread",new AndroidJavaRunnable(()=>{
                using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var actual=unity.GetStatic<AndroidJavaObject>("currentActivity")){
                    if(actual==null)return;
                    using(var ventana=actual.Call<AndroidJavaObject>("getWindow"))
                    using(var vista=ventana.Call<AndroidJavaObject>("getDecorView"))
                        vista.Call<bool>("performHapticFeedback",1);
                }
            }));
        }
#endif
    }
    void GuardarRonda(){
        if(!enLiga)return;
        // Cerrar el duelo al asentarse el último tejo, antes de la repetición y la tarima.
        if(round==Rounds)LiquidarDuelo();
        else{
            Ruta.Registrar(points[0],points[1],resumen.Ultima);
            liga.Guardar();
        }
    }
    void Terminar(){
        if(Dos){
            serieLocal.Anotar(points[0],points[1]);
            premio=default;
            sonido.musica.Final(points[0],points[1]);
            Tarima(true);return;
        }
        if(!enLiga)LiquidarDuelo();
        sonido.musica.Final(points[0],points[1]);
        Tarima(true);
    }
    void LiquidarDuelo(){
        premio=liga.Finalizar(jugador,enLiga,points[0],points[1],enLiga?zona:0);
        if(EnSalento)selloNuevo=Local.RegistrarSalento(points[0],points[1]);
        else if(EnGira)selloNuevo=Libreta.Registrar(escalaViaje,points[0],points[1]);
        Pagar(0,points[0].CompareTo(points[1]),premio.copa);
        if(enLiga && premio.copa)liga.ultimaZona=Mathf.Min(zona+1,2);
        liga.Guardar();
        Debug.Log($"Siloe cierre torneo={enLiga} zona={zona} paso={paso} XP={liga.experiencia} copas={CopasZona}");
    }
}
