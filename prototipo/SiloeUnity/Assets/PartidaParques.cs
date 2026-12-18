using UnityEngine;

// La placa sobre el mueble de dominó y la vista cenital usan la misma malla.
// Las fichas se dibujan en la proyección de los centros usados en parques.py.
public sealed partial class Tejo {
    GameObject placaParques,peonesParques;
    Parques parques;
    int dadoActivo,animado,origenPaso,destinoPaso,regresandoACasa;
    float pausaParques,tiempoPaso;
    string avisoParques;
    bool leyendoDados,cierreParques,leccionParques,dadoTocado;
    bool ParquesAncho=>mode==Mode.Parques && VistaAncha && !PanelVertical;
    Rect cuadroParques;
    float TamParques=>ParquesAncho?Mathf.Min(380,AnchoVista-262):Mathf.Min(H-297,382);
    bool PartidaLarga=>mode==Mode.Parques && parques!=null && parques.Tradicional;
    float Celda=>TamParques*1.26f/((PartidaLarga?19:13)*1.36f);
    float MedioParques=>ParquesAncho?200:(H-132)*.5f;
    Rect AreaTablero=>Cuadro(new Vector2(ParquesAncho?(AnchoVista-ColumnaParques.width)*.5f:200,MedioParques),TamParques);
    Rect ColumnaParques{
        get{
            float ancho=Mathf.Clamp(AnchoVista-412,220,350);
            return ParquesAncho?new Rect(AnchoVista-ancho-12,0,ancho,400):new Rect(14,0,372,H);
        }
    }
    Rect LanzarDados=>ParquesAncho?new Rect(ColumnaParques.x,300,ColumnaParques.width,70):Centrar(H-66,356,68);
    Rect DadoParques(int d){
        float w=Mathf.Min(119,ColumnaParques.width*.5f-6);
        return new Rect(ColumnaParques.center.x+(d==0?-w-6:6),H-169,w,67);
    }
    Rect FichaParques(int f){
        var r=ColumnaParques;
        float paso=(r.width+6)/parques.Piezas;
        return new Rect(r.x+f*paso,H-88,paso-6,68);
    }
    static readonly Vector2[] vueltaParques={
        new Vector2(0,6),new Vector2(0,5),new Vector2(1,5),new Vector2(2,5),new Vector2(3,5),new Vector2(4,5),
        new Vector2(5,4),new Vector2(5,3),new Vector2(5,2),new Vector2(5,1),new Vector2(5,0)};
    void MostrarParques(bool visible){
        if(!visible){
            if(placaParques)placaParques.SetActive(false);
            return;
        }
        if(!placaParques){
            GameObject Montar(string pieza,Transform padre){
                var obj=new GameObject(pieza){layer=25};
                obj.transform.SetParent(padre,false);
                obj.AddComponent<MeshFilter>().sharedMesh=PiezasPatio.Pieza(pieza);
                var r=obj.AddComponent<MeshRenderer>();
                r.sharedMaterial=piezas.domino.GetComponent<MeshRenderer>().sharedMaterial;
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                return obj;
            }
            placaParques=Montar("TableroParques",piezas.domino.transform);
            peonesParques=Montar("PeonesParques",placaParques.transform);
        }
        court.cam.cullingMask|=1<<25;
        piezas.muestra.SetActive(false);
        placaParques.SetActive(true);
        VestirParques(EnDetalle && lugar==EstacionesPatio.Lugar.Parques && mesaTradicional);
    }
    void SobreParques(){
        var cam=court.cam;
        cuadroParques=AreaTablero;
        float metros=1.36f/TamParques;
        float alto=PanelVertical?600:AltoPantalla;
        float x=ParquesAncho?AnchoVista*.5f-cuadroParques.center.x:0;
        cam.orthographic=true;cam.orthographicSize=alto*.5f*metros;
        cam.cullingMask=1<<25;
        cam.transform.SetPositionAndRotation(EstacionesPatio.Tablero+Vector3.up*4+Vector3.right*(x*metros)+Vector3.forward*((MedioParques+margenUI.y-alto/2)*metros),Quaternion.Euler(90,0,0));
    }
    static Vector2 CasillaParques(int j,int ficha,int avance){
        Vector2 punto;
        if(avance<0)punto=new Vector2(1+ficha*2,2);
        else if(avance>=Parques.Vuelta)punto=new Vector2(avance-Parques.Vuelta+1,6);
        else{
            int indice=Parques.Casilla(0,avance);
            punto=vueltaParques[indice%11];
            for(int i=0;i<indice/11;i++)punto=new Vector2(12-punto.y,punto.x);
        }
        if(j==1)punto=new Vector2(12,12)-punto;
        return punto;
    }
    Vector2 SitioParques(int j,int ficha,int avance){
        var delta=PartidaLarga?CeldaFamilia(j,ficha,avance):CasillaParques(j,ficha,avance)-new Vector2(6,6);
        return AreaTablero.center+delta*Celda;
    }
    void JugarParques(bool practicar=false){
        leccionParques=practicar;
        dadoTocado=false;
        piezas.Ampliar(0,0);
        IniciarParques(UnityEngine.Random.Range(1,int.MaxValue));
    }
    void IniciarParques(int semilla){
        PrepararMarcador();
        SilencioMesa();
        mode=Mode.Parques;
        bool larga=mesaTradicional && !leccionParques && !retoIndividual;
        parques=new Parques(semilla,larga?plazasParques:2,larga);
        VestirParques(larga);
        ReunirParques();
        peonesParques.SetActive(false);
        sonido.Reiniciar(false);
        Application.targetFrameRate=30;
        turn=0;entregar=Dos;
        leyendoDados=cierreParques=false;
        CancelarGestoParques();SobreParques();
        animado=-1;pausaParques=0;dadoActivo=0;
        regresandoACasa=0;
        avisoParques=leccionParques?"1 • TIRA PARA SACAR PARES":larga?"SACA PARES PARA SALIR":"PARES PARA LIBERAR LA OTRA FICHA";
    }
    void EmpezarDados(){
        leyendoDados=true;
        pausaParques=.38f;
        avisoParques="¡QUE SALGAN PARES!";
        sonido.FichaDomino(false);
    }
    void ElegirDado(){
        dadoActivo=parques.Disponible(0)?0:1;
    }
    void MoverPeon(int d,int i){
        int desde=parques.Avance(turn,i);
        if(!parques.Mover(d,i))return;
        regresandoACasa=parques.Bajas;
        balance[turn].capturas+=parques.Capturas;
        ReaccionPeon();
        origenPaso=desde;destinoPaso=parques.Avance(turn,i);
        animado=i;tiempoPaso=(CamaraEstable?.02f:SegundosPeon(i))*(destinoPaso-origenPaso);
        pausaParques=tiempoPaso+.16f;
        avisoParques=parques.Corono?"¡FICHA EN LA META!":parques.Capturas>0?"¡CAPTURA! DE VUELTA A CASA":
            parques.EsSeguro(parques.Sitio(turn,destinoPaso))?"¡EN SEGURO!":parques.Estado==Parques.Fase.Mover?
            "AHORA USA EL OTRO DADO":parques.Pares?"¡PARES! REPITES TURNO":"TURNO COMPLETO";
        if(parques.Corono || parques.Capturas>0)pausaParques+=.36f;
        sonido.FichaDomino(true);
    }
    void ConfirmarParques(){
        animado=-1;
        if(leccionParques){
            cierreParques=parques.Usados==3;
            if(cierreParques)ResolverClase(4);
            avisoParques=cierreParques?"¡LLEGASTE AL SEGURO!":parques.Usados==0?"2 • ELIGE UN DADO":"4 • USA EL OTRO DADO EN LA FICHA 2";
            dadoTocado=parques.Usados!=0;
            ElegirDado();
            return;
        }
        if(parques.Estado==Parques.Fase.Terminado){
            cierreParques=true;
            if(retoIndividual){FinRetoIndividual();return;}
            if(Dos){if(!PartidaLarga)serieLocal.Anotar(parques.EnMeta(0),parques.EnMeta(1));}
            else Pagar(4,parques.Ganador==0?1:-1,false);
            sonido.CelebrarDomino(IdParques(parques.Ganador));
            sonido.musica.Final(parques.EnMeta(0),parques.EnMeta(Mathf.Max(1,parques.Ganador)));
            return;
        }
        if(turn!=parques.Turno){
            turn=parques.Turno;
            entregar=Dos;
            avisoParques="TIRA LOS DADOS";
        }
        ElegirDado();
    }
    void AnimarParques(float dt){
        if(pausaParques<=0)return;
        pausaParques=Mathf.Max(0,pausaParques-dt);
        if(pausaParques>0)return;
        if(leyendoDados){
            leyendoDados=false;
            if(leccionParques)parques.Lanzar(3,3);else parques.Tirar();
            if(parques.Pares)balance[turn].pares++;
            sonido.FichaDomino(true);
            ElegirDado();
            if(parques.Pares && !leccionParques)Expresar(IdParques(turn),Animo.Susto);
            bool libre=parques.Estado==Parques.Fase.Mover;
            avisoParques=parques.Salieron?"¡PARES! SALISTE DE CASA":libre?(parques.Pares?"¡PARES! TURNO EXTRA":Humano?"ELIGE DADO Y FICHA":"EL RIVAL ELIGE FICHA"):
                parques.Intentos>0?"BUSCA PARES • QUEDAN "+(3-parques.Intentos):"SIN MOVIMIENTOS";
            pausaParques=libre?(Humano?.14f:.46f):.85f;
            return;
        }
        ConfirmarParques();
    }
    void AccionParques(Vector2 p,bool down){
        if(retoIndividual && cierreParques){AccionFinReto(p,down);return;}
        if(leccionParques && (Input.GetKeyDown(KeyCode.Escape) || down && SalirEnsayo.Contains(p))){
            FinEnsayo();return;
        }
        if(Input.GetKeyDown(KeyCode.Escape) || down && PausaMesa.Contains(p)){
            if(cierreParques){Patio();return;}
            paused=true;sonido.Pausar(true);return;
        }
        if(cierreParques){
            if(down && (leccionParques?RepetirPracticaMesa:PlayButton).Contains(p))JugarParques(leccionParques);
            else if(down && (leccionParques?RegresarPracticaMesa:BackButton).Contains(p)){if(leccionParques)FinEnsayo();else Patio();}
            return;
        }
        if(pausaParques>0){AnimarParques(Mathf.Min(Time.deltaTime,.1f));return;}
        if(!Humano){
            if(parques.Estado==Parques.Fase.Tirar)EmpezarDados();
            else{int d=retoIndividual?parques.Elegir(out int i):parques.Decidir(out i,IdParques(turn));MoverPeon(d,i);}
            return;
        }
        if(!down)return;
        if(parques.Estado==Parques.Fase.Tirar){
            if(LanzarDados.Contains(p) || DadoParques(0).Contains(p) || DadoParques(1).Contains(p))EmpezarDados();
            return;
        }
        for(int i=0;i<2;i++){
            if(DadoParques(i).Contains(p) && parques.Disponible(i)){
                dadoActivo=i;dadoTocado=true;
                avisoParques=leccionParques?parques.Usados==0?"3 • MUEVE LA FICHA 2":"4 • VUELVE A MOVER LA FICHA 2":
                    "DADO "+parques.Dado(i)+"  •  ELIGE FICHA";return;
            }
        }
        for(int i=0;i<parques.Piezas;i++){
            if(FichaParques(i).Contains(p)){
                if(leccionParques && (!dadoTocado || i!=1)){
                    avisoParques=dadoTocado?"PRUEBA CON LA FICHA 2":"TOCA UNO DE LOS DADOS PRIMERO";return;
                }
                if(!parques.Legal(dadoActivo,i)){avisoParques=LeyendaPeon(i);return;}
                MoverPeon(dadoActivo,i);return;
            }
        }
        if(leccionParques && !dadoTocado)return;
        TocarPeon(p);
    }
    Vector2 CentroPeon(int j,int i,out float r){
        var p=SitioParques(j,i,parques.Avance(j,i));
        int avance=parques.Avance(j,i);
        r=Celda*(PartidaLarga && avance<0?1.14f:PartidaLarga?.59f:.54f);
        int cuenta=0,n=0;
        for(int u=0;u<parques.Jugadores;u++)for(int f=0;f<parques.Piezas;f++){
            if(SitioParques(u,f,parques.Avance(u,f))!=p)continue;
            if(u*parques.Piezas+f<j*parques.Piezas+i)n++;
            cuenta++;
        }
        if(cuenta>4){
            int columnas=Mathf.CeilToInt(Mathf.Sqrt(cuenta));
            r=Celda*.73f/columnas;
            p+=new Vector2(n%columnas-(columnas-1)*.5f,n/columnas-(columnas-1)*.5f)*r*1.88f;
        }else if(cuenta>1){
            r=Celda*(cuenta==2?.38f:.32f);
            p+=new Vector2(n%2==0?-1:1,cuenta==2?0:n<2?-1:1)*(r*1.06f);
        }
        return p;
    }
    Vector2 MetaPeon(int i)=>SitioParques(turn,i,parques.Avance(turn,i)+parques.Dado(dadoActivo));
    // El toque usa las mismas posiciones desplazadas que las fichas dibujadas.
    // Una ficha propia tiene preferencia si tapa un destino. Los botones de
    // abajo siempre permiten elegir por número.
    void TocarPeon(Vector2 p){
        int elegido=PeonCercano(p);
        float mejor=elegido>=0?(p-CentroPeon(turn,elegido,out _)).sqrMagnitude:22*22;
        if(elegido>=0){
            if(leccionParques && elegido!=1){avisoParques="PRUEBA CON LA FICHA 2";return;}
            if(!parques.Legal(dadoActivo,elegido)){avisoParques=LeyendaPeon(elegido);return;}
            MoverPeon(dadoActivo,elegido);return;
        }
        for(int i=leccionParques?1:0;i<parques.Piezas;i++){
            if(!parques.Legal(dadoActivo,i))continue;
            float d=(p-MetaPeon(i)).sqrMagnitude;
            if(d>=mejor)continue;
            elegido=i;mejor=d;
        }
        if(elegido<0)return;
        for(int k=0;k<parques.Piezas;k++)if(k!=elegido && PuedePeon(k) && MetaPeon(elegido)==MetaPeon(k)){
            avisoParques="ELIGE UNA FICHA ABAJO";return;
        }
        MoverPeon(dadoActivo,elegido);
    }
    bool JuntaPeon(int i){
        int fin=parques.Avance(turn,i)+parques.Dado(dadoActivo);
        for(int k=0;k<parques.Piezas;k++)if(k!=i && fin==parques.Avance(turn,k))return true;
        return false;
    }
    string LeyendaPeon(int i){
        int actual=parques.Avance(turn,i);
        if(actual<0)return "EN CASA";
        if(actual==parques.Llegada)return "EN META";
        if(!parques.Legal(dadoActivo,i))return "FALTAN "+(parques.Llegada-actual);
        int paso=parques.Dado(dadoActivo);
        if(actual+paso==parques.Llegada)return "¡LLEGAS A META!";
        if(parques.CapturaPosible(dadoActivo,i))return "CAPTURA  +"+paso;
        if(JuntaPeon(i))return "JUNTAR  +"+paso;
        if(parques.EsSeguro(parques.Sitio(turn,actual+paso)))return "SEGURO  +"+paso;
        return "AVANZA "+paso;
    }
    void PintarParques(){
        MarcoParques();
        if(retoIndividual && cierreParques){MarcadorParques();Peones();ResultadoReto();return;}
        CabeceraParques();
        Peones();
        if(cierreParques){
            if(PartidaLarga){ResultadoFamilia();return;}
            if(Dos){ResultadoDos();return;}
            if(leccionParques){
                int pasos=parques.Avance(0,1);
                for(int i=1;i<pasos;i++){
                    var p=SitioParques(0,1,i);
                    // Flechas cuadradas para distinguir el camino de los
                    // peones circulares. Un color por cada dado empleado.
                    var eje=(SitioParques(0,1,i+1)-p).normalized;
                    var ala=Vector2.Perpendicular(eje)*4;
                    Fill(Cuadro(p,16),ink,3);
                    Color tintaPaso=i<=parques.Dado(0)?gold:paper;
                    Segmento(p-eje*2+ala,p+eje*3,2.5f,tintaPaso);
                    Segmento(p-eje*2-ala,p+eje*3,2.5f,tintaPaso);
                }
                var final=CentroPeon(0,1,out float radio);
                for(int k=0;k<16;k++){
                    float a=k*Mathf.PI/8;
                    var p=final+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(radio+3);
                    Dot(p,1.9f,ink);Dot(p,1.3f,jade);
                }
                Card(Centrar(H-140,350,105),ink,16);
                Title("¡LLEGASTE AL SEGURO!",H-168,19,gold);
                Title("AHÍ NO PUEDEN CAPTURARTE",H-139,15,paper);
                Title("ENSAYO SIN PREMIOS",H-110,13,gold);
                Button(RepetirPracticaMesa,"REPETIR TURNO",gold,16);
                Button(RegresarPracticaMesa,RegresoEnsayo,uva,14);
                return;
            }
            ResultadoLibre();
            return;
        }
        ControlesParques();
    }
}
