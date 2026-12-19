using UnityEngine;

public sealed partial class Tejo {
    readonly Color ink=new Color32(32,19,37,255),paper=new Color32(255,242,200,255),
                   gold=new Color32(255,202,46,255),red=new Color32(207,43,43,255);
    GUIStyle type;
    // Tras la rocola dejar sitio para las dos filas de acciones en 3:2.
    Rect PlayButton=>paused?new Rect(68,Mathf.Max(PanelY+458,H-164),264,H<630?54:64):
        mode==Mode.Seleccion?new Rect(23,H*.898f-36,354,74):
        new Rect(35,Mathf.Min(H*.845f-38,H*.95f-109),330,76);
    Rect BackButton=>paused?new Rect(94,Mathf.Max(PlayButton.yMax+10,H-85),212,48):new Rect(50,H*.95f-26,300,52);
    Rect PauseButton=>new Rect(14,H-68,50,48);
    Rect HelpButton=>new Rect(265,H-68,121,48);
    void LoadUI(){
        CargarVerbena();
        type=new GUIStyle{font=Resources.Load<Font>("Bungee"),alignment=TextAnchor.MiddleCenter};
    }
    void Fill(Rect r,Color c,float radius=0){
        // Los velos y las bandas de fondo sí se extienden bajo el recorte.
        if(radius==0 && r.x==0 && r.width>=AnchoVista-.01f && margenUI!=Vector2.zero){
            r.xMin-=margenUI.x;
            r.xMax+=margenUI.x;
            if(r.y==0)r.yMin-=margenUI.y;
        }
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
    }
    // IMGUI recorta primitivas con origen local negativo incluso antes del giro.
    // Un ancla positiva permite dibujar el retrato y los destellos completos.
    static void GirarUI(Matrix4x4 baseUI,Vector2 centro,float grados,Vector2 ancla){
        GUI.matrix=baseUI*Matrix4x4.TRS(centro,Quaternion.Euler(0,0,grados),Vector3.one)*Matrix4x4.Translate(-ancla);
    }
    void Segmento(Vector2 a,Vector2 b,float grosor,Color color,bool flecha=false){
        var d=b-a;
        var m=GUI.matrix;
        var tinte=GUI.color;
        var giro=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
        var baseLinea=m*Matrix4x4.TRS(a,giro,Vector3.one);
        var largo=d.magnitude;
        // IMGUI puede recortar una textura con origen negativo antes de girarla.
        // Cada tramo se dibuja dentro del rectángulo local visible.
        var ancla=new Vector3(18,18,0);
        GUI.color=color;
        for(float x=0;x<largo;x+=240){
            GUI.matrix=baseLinea*Matrix4x4.Translate(Vector3.right*x-ancla);
            GUI.DrawTexture(new Rect(18,18-.5f*grosor,Mathf.Min(largo-x,240),grosor),Texture2D.whiteTexture);
        }
        if(flecha && largo>40){
            var mitad=Vector2.right*largo*.47f;
            for(int lado=-1;lado<=1;lado+=2){
                GUI.matrix=baseLinea*Matrix4x4.TRS(mitad,Quaternion.Euler(0,0,32*lado),Vector3.one)*Matrix4x4.Translate(-ancla);
                GUI.DrawTexture(new Rect(9,16.7f,10,2.6f),Texture2D.whiteTexture);
            }
        }
        GUI.color=tinte;
        GUI.matrix=m;
    }
    void Card(Rect r,Color fill,float radius=9){
        Fill(new Rect(r.x-3,r.y-3,r.width+6,r.height+10),ink,radius+3);
        Fill(r,fill,radius);
    }
    void Text(Rect r,string msg,int size,Color c,bool outline=false){
        type.fontSize=size;
#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
        if(vistaAuditada!=null && !string.IsNullOrEmpty(msg)){
            textoLegible.text=msg;
            float ancho=type.CalcSize(textoLegible).x;
            if(ancho>r.width+1)Debug.Log("Ancho UI · "+vistaAuditada+" · "+msg+" · "+ancho+" / "+r.width);
        }
#endif
        if(outline && AltoContraste && !string.IsNullOrEmpty(msg)){
            PlacaTexto(r,msg,size);
            if(c==ink || c==uva)c=paper;
        }else if(outline){
            type.normal.textColor=ink;
            for(int i=0;i<8;i++){
                var a=r;
                a.position+=new Vector2(Mathf.Sin(i*.7854f)*2,1+Mathf.Cos(i*.7854f)*3);
                GUI.Label(a,msg,type);
            }
        }
        type.normal.textColor=c;
        GUI.Label(r,msg,type);
    }
    void Title(string msg,float y,int size,Color color){
        Text(new Rect(0,y-size,400,size*2),msg,size,color,true);
    }
    void Button(Rect r,string msg,Color color,int size=20){
        Card(r,color);
        Text(r,msg,size,color==gold?ink:paper);
    }
    Vector2 Project(Vector3 pos){
        Vector3 v=court.cam.WorldToViewportPoint(pos);
        return DesdeViewport(v);
    }
    void Dot(Vector2 center,float r,Color c){
        Fill(new Rect(center.x-r,center.y-r,r*2,r*2),c,r);
    }
    float cicloRumbo;
    public static float RitmoRumbo(float fuerza)=>Mathf.Lerp(.8f,1.85f,fuerza);
    void AnimarRumbo(float dt)=>cicloRumbo=Mathf.Repeat(cicloRumbo+dt*RitmoRumbo(power),1);
    void MarcaRumbo(Vector2 centro,float giro,float ancho,float grosor,Color color){
        var m=GUI.matrix;
        GirarUI(m,centro,giro,new Vector2(32,12));
        Fill(new Rect(32-ancho*.5f,12-grosor*.5f,ancho,grosor),color,grosor*.5f);
        GUI.matrix=m;
    }
    void FlechasRumbo(Vector2 origen,float pendiente,float distancia,float escala){
        float giro=Mathf.Atan(pendiente)*Mathf.Rad2Deg;
        for(int i=0;i<3;i++){
            float luz=.5f+.5f*Mathf.Cos(2*Mathf.PI*(cicloRumbo-i*.24f));
            float y=distancia+i*25*escala;
            var centro=origen+new Vector2(pendiente*y,-y);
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
    void Guide(){
        if(!assist && power>=.12f){
            // El tejo se desplaza con la mano. Dejar un margen sobre el disco
            // y comprimir las tres flechas en pantallas cortas.
            var disco=Project(start);
            float escala=Mathf.Clamp(H/1380f,.46f,.66f);
            FlechasRumbo(disco,Tiro.Pendiente(SalidaFisica,target),35+17*escala,escala);
        }
        if(assist && power>=.12f){
            // La línea muestra la dirección que prepara el dedo. La aguja indica la corrección.
            var vuelo=Tiro.Vuelo.Crear(SalidaFisica,Tiro.Apuntar(lateral,power));
            int puntos=punteria.Guiado?11:7;
            for(int i=1;i<=puntos;i++){
                float segundos=i/12f*vuelo.duracion;
                var v=Project(DesdeLaMano(vuelo.En(segundos),vuelo,segundos));
                Dot(v,3,ink);Dot(v,2,paper);
            }
            if(punteria.Guiado){
                var mark=Project(vuelo.En(vuelo.duracion));
                Dot(mark,8,ink);Dot(mark,6,Tiro.Extremo(target)<=Tiro.Limite?gold:red);Dot(mark,3,ink);Dot(mark,1,paper);
            }
        }
        Medidor(Mathf.Max(151,H*.205f),Mathf.Abs(target.y)>.5f);
    }
    void Medidor(float y,bool exceso){
        bool cancelar=power<.12f;
        Card(new Rect(49,y-9,302,punteria.Guiado?51:78),ink,14);
        Fill(new Rect(65,y+2,270,9),new Color32(103,72,92,255),4);
        Fill(new Rect(65,y+2,power*270,9),exceso?red:gold,4);
        if(mode==Mode.Sapo && guiaSapo){
            Fill(new Rect(65+270*.65f-2,y-3,4,19),paper,1);
            Fill(new Rect(65+270*Argolla.FuerzaPared-2,y-3,4,19),jade,1);
            if(tipoMesa==MesaSapo.Doble)Fill(new Rect(65+270*Argolla.FuerzaAlta-2,y-3,4,19),paper,1);
        }
        string fuerza="FUERZA "+Mathf.RoundToInt(power*100)+"%";
        if(punteria.Guiado){
            Fill(new Rect(65+270*.68f-2,y-4,4,21),paper,1);
            Text(Centrar(y+28,300,24),cancelar?"SUELTA PARA CANCELAR":fuerza,15,paper);
            return;
        }
        bool centrado=AgujaMedidor(y,punteria,desvio);
        Text(Centrar(y+56,300,24),cancelar?"SUELTA PARA CANCELAR":fuerza+"   •   SUELTA AL CENTRO",13,centrado && !cancelar?gold:paper);
    }
    bool AgujaMedidor(float y,Punteria ritmo,float pulso){
        float ancho=125*Punteria.Centro/ritmo.amplitud;
        bool centrado=Mathf.Abs(pulso)<=Punteria.Centro;
        Fill(Centrar(y+33,256,6),red,3);
        Fill(Centrar(y+33,2*ancho,16),jade,5);
        Fill(Centrar(y+33,3,21),paper,1);
        var aguja=new Vector2(200+125*pulso/ritmo.amplitud,y+33);
        Dot(aguja,10,ink);Dot(aguja,8,centrado?gold:paper);Dot(aguja,3,ink);
        return centrado;
    }
    void Retrato(int equipo){
        float pop=0;
        if(mode==Mode.Impact && equipo==anotador)
            pop=Mathf.Sin(Mathf.Clamp01(elapsed/.43f)*Mathf.PI);
        float r=24+5*pop;
        var centro=new Vector2(equipo==0?57:343,61);
        var marco=Cuadro(centro,r*2+6);
        Fill(marco,ink,9);
        Dibujo(caras[equipo==0?jugador:Rival],Cuadro(centro,r*2),6);
    }
    void Acentos(){
        float t=Mathf.Clamp01((elapsed-.10f)/.67f);
        if(t<=0 || t>=1)return;
        var matrix=GUI.matrix;
        for(int i=0;i<4;i++){
            var gesto=court.grada.Accion(i);
            if(gesto!=Grada.Gesto.Festejar && gesto!=Grada.Gesto.Asombro)continue;
            Vector2 p=Project(court.grada.Frente(i));
            if(p.x<22 || p.x>378 || p.y<155)continue;
            float h=Mathf.Sin(t*Mathf.PI)*12;
            for(int j=-1;j<=1;j++){
                // El pivote está en unidades de la interfaz antes de aplicar la escala del teléfono.
                GirarUI(matrix,p,j*31,new Vector2(12,36));
                var y=36-7-6*t;
                Fill(new Rect(9,y-h-1,6,h+3),ink,2);
                Fill(new Rect(10.4f,y-h,3.2f,h),gesto==Grada.Gesto.Festejar?gold:paper,1.5f);
                GUI.matrix=matrix;
            }
        }
    }
    void PresentarTiro(){
        // La banda entra desde el lado del rival y queda por encima de la caja al acercarse la cámara.
        float t=Mathf.Clamp01(elapsed/Rivales.Ritmo[Rival]);
        float x=200+255*(1-Mathf.SmoothStep(0,1,t*6));
        float y=Mathf.Max(168,H*.232f);
        var previo=GUI.matrix;
        GirarUI(previo,new Vector2(x,y),-3,new Vector2(150,60));
        Card(new Rect(49,36,219,48),red,8);
        Text(new Rect(91,36,176,23),NombreTejo(Rival),Rival==10?12:14,paper);
        Text(new Rect(91,57,176,23),Rivales.Intencion[(int)decision.plan],15,gold);
        float latido=79+Mathf.Sin(t*Mathf.PI)*6;
        Dibujo(medallas[Rival],Cuadro(new Vector2(60,59),latido));
        GUI.matrix=previo;
    }
    void Board(){
        if(retoIndividual){MarcadorReto();return;}
        Card(new Rect(20,30,360,63),ink,13);
        Fill(new Rect(21,31,178,60),gold,10);
        Fill(new Rect(201,31,178,60),new Color32(191,36,35,255),10);
        Retrato(0);Retrato(1);
        Text(new Rect(85,31,50,60),Dos?"J1":"TÚ",16,ink);
        Text(new Rect(135,31,62,60),points[0].ToString(),points[0]>=1000?17:points[0]>=100?22:31,ink);
        Text(new Rect(201,31,60,60),points[1].ToString(),points[1]>=1000?17:points[1]>=100?22:31,paper);
        Text(new Rect(259,31,54,60),Dos?"J2":Rival==10?"JAVIER":NombreTejo(Rival).Replace(" ","\n"),Dos?16:Rival>=4?10:12,paper);
        if(mode==Mode.Sapo){ContadorSapo();return;}
        var contador=Centrar(106,EnGira?290:enLiga?246:130,29);
        Fill(contador,ink,8);
        Text(contador,(EnGira?Pasaporte.Nombres[escalaViaje]+"   •   ":enLiga?"DUELO "+(paso+1)+"   •   ":"")+"RONDA  "+round+" / "+Rounds,13,paper);
    }
    void Sparks(float t,Tiro tiro){
        var origin=Project(tiro.punto);
        if(burst<0){
            bool barro=tiro.golpe==Tiro.Golpe.Greda;
            Color color=barro?new Color32(158,70,36,255):tiro.golpe==Tiro.Golpe.Madera?gold:paper;
            for(int j=0;j<10;j++){
                float a=j*2.4f;
                var dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                var pos=origin+dir*(8+t*(20+j*3))+Vector2.up*(t*t*65-t*52);
                Dot(pos,(1-t)*(2+j%3),color);
            }
            return;
        }
        if(t<.18f)Dot(origin,36f*(1-t/.18f),paper);
        for(int k=0;k<22;k++){
            float a=k*2.4f;
            Vector2 pos=origin+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(16+t*(52+k%6*14));
            pos.y+=t*t*85-t*48;
            Dot(pos,(1-t)*(3+k%5),k%3==0?red:k%3==1?gold:paper);
        }
    }
    void OnGUI(){
        if(Event.current.type!=EventType.Repaint || court==null)return;
        GUI.matrix=Matrix4x4.Scale(new Vector3(Unit,Unit,1))*Matrix4x4.Translate(margenUI);
        if(EnGiroPantalla){Fill(new Rect(0,0,AnchoVista,H),ink);return;}
        if(BillarAncho){PintarBillarAncho();return;}
        if(PanelVertical){
            if(mode!=Mode.Parques || paused || entregar)Fill(new Rect(0,0,AnchoVista,400),ink);
            GUI.matrix*=Matrix4x4.Translate(OrigenPanelVertical)*Matrix4x4.Scale(new Vector3(EscalaPanelVertical,EscalaPanelVertical,1));
        }
        if(bienvenida>0){Portada();return;}
        PintarVista();
        if(revelar>0)Fundir(revelar/DuracionLlegada);
    }
    void Fundir(float alpha){
        if(alpha>0)Fill(new Rect(0,0,400,H),new Color(ink.r,ink.g,ink.b,alpha));
    }
    void PintarVista(){
        if(viendoRecuerdo){FichaRecuerdo();return;}
        if(viendoArgollas){PintarArgollas();return;}
        if(leccion>=0){PintarPractica();return;}
        if(ajustes){Preferencias();return;}
        if(entregar){if(paused)PanelSonido();else AvisarCambio();return;}
        if(mode==Mode.Retos){PintarRetos();return;}
        if(mode==Mode.NegocioPatio){PintarNegocio();return;}
        if(mode==Mode.Ciudad){PintarCiudad();return;}
        if(mode==Mode.Viaje){PintarViaje();return;}
        if(mode==Mode.Parques){if(paused)PanelSonido();else PintarParques();return;}
        if(mode==Mode.Billar){if(paused)PanelSonido();else PintarBillar();return;}
        if(mode==Mode.Domino){if(paused)PanelSonido();else PintarDomino();return;}
        if(mode==Mode.Decorar){PintarTaller();return;}
        if(mode==Mode.Vitrina){PintarVitrina();return;}
        if(mode==Mode.Liga){PantallaLiga();return;}
        if(mode==Mode.Presentacion || mode==Mode.Festejo){PintarDuelo();return;}
        if(mode==Mode.Seleccion){Seleccion();return;}
        if(mode==Mode.Patio){
            if(paused)PanelSonido();
            else Inicio();
            return;
        }
        if(mode==Mode.Sapo){
            if(paused)PanelSonido();else PintarSapo();
            return;
        }
        if(mode==Mode.Finished){if(retoIndividual){Board();ResultadoReto();}else if(EnGira){Board();ResultadoViaje();}else if(Dos){Board();ResultadoDos();}else Resultado();return;}
        Board();
        if(paused){PanelSonido();return;}
        if(mode==Mode.Ready){
            Title(Dos?TurnoLocal:Decisiva?"¡ÚLTIMA RONDA!":"TU TURNO",Mathf.Max(151,H*.30f),23,gold);
            Dibujo(Arte("flecha"),new Rect(61,H*.79f-14,28,28));
            bool debut=enLiga && !Alameda && paso==0 && round==3 && (liga.negocio.jugados&1)==0;
            Text(new Rect(82,H*.79f-20,268,40),punteria.Guiado?"JALA AL 68 % Y SUELTA":debut?"SUELTA LA AGUJA AL CENTRO":"JALA HACIA ABAJO Y SUELTA",16,paper,true);
            if(debut)Title("AHORA LA MIRA SE MUEVE",H*.845f,14,gold);
        }else if(mode==Mode.RivalAim){
            PresentarTiro();
        }else if(mode==Mode.Aim) Guide();
        else{
            string titulo=Dos?TurnoLocal:turn==0?"TU TIRO":NombreTejo(Rival);
            if(!Humano && mode==Mode.Flying && tiro.golpe==Tiro.Golpe.Ninguno)titulo=Rivales.Estilo[Rival];
            if(!Dos && mode==Mode.Impact && vuelco)titulo=anotador==0?"¡TE PUSISTE ARRIBA!":"¡LE DIO LA VUELTA!";
            if(Repitiendo)PintarCopia();else Title(titulo,H*.25f,16,paper);
            Tiro vista=copiaTiro??tiro;
            if(vista.golpe!=Tiro.Golpe.Ninguno && !vista.actual.fuera){
                float age=vista.DesdeGolpe+(Repitiendo?Mathf.Max(0,relojCopia-2.1f):mode==Mode.Impact?elapsed:0);
                if(age<.56f)Sparks(age/.56f,vista);
                if(mode==Mode.Flying && tiro.golpe==Tiro.Golpe.Tejo)Title("¡CHOQUE!",H*.704f,24,paper);
            }
            if(mode==Mode.Impact){
                if(!Repitiendo || vista.Listo){
                    if(!Repitiendo)Acentos();
                    if(ganadorMano>=0)MedirMano();
                    else{
                        Title(result,H*.73f,27,gold);
                        if(pistaImpacto!=null)Title(pistaImpacto,H*.73f+33,14,paper);
                    }
                }
                Button(VerJugada,Repitiendo?(PausaDeTiro?"VOLVER":"SEGUIR"):"VER JUGADA",ink,14);
            }
        }
        ControlesTiro();
    }
    void ControlesTiro(){
        Card(PauseButton,ink);
        for(int j=0;j<2;j++)Fill(new Rect(30+j*12,H-54,6,20),paper,1);
        if(EsperarTejo || (mode==Mode.Sapo && EsperarSapo)){
            Button(HelpButton,"SEGUIR",gold,15);
            return;
        }
        bool ayuda=mode==Mode.Sapo?guiaSapo:assist;
        Button(HelpButton,ayuda?"GUÍA   SÍ":"GUÍA   NO",ayuda?gold:ink,14);
    }
}
