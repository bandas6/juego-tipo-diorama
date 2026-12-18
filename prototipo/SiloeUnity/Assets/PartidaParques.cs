using UnityEngine;

// La placa sobre el mueble de dominó y la vista cenital usan la misma malla.
// Las fichas se dibujan en la proyección de los centros usados en parques.py.
public sealed partial class Tejo {
    GameObject placaParques,peonesParques;
    Parques parques;
    int dadoActivo,animado,origenPaso,destinoPaso;
    float pausaParques,tiempoPaso;
    string avisoParques;
    bool leyendoDados,cierreParques,leccionParques,dadoTocado;
    float TamParques=>Mathf.Min(H-314,370);
    float Celda=>TamParques*1.26f/(13*1.36f);
    float MedioParques=>(H-109)*.5f;
    Rect LanzarDados=>Centrar(H-85,323,64);
    Rect DadoParques(int d)=>new Rect(82+d*126,H-175,110,64);
    Rect FichaParques(int f)=>new Rect(15+190*f,H-97,180,66);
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
        peonesParques.SetActive(true);
    }
    void SobreParques(){
        var cam=court.cam;
        float metros=1.36f/TamParques;
        cam.orthographic=true;cam.orthographicSize=AltoPantalla*.5f*metros;
        cam.cullingMask=1<<25;
        cam.transform.SetPositionAndRotation(EstacionesPatio.Tablero+Vector3.up*4+Vector3.forward*((MedioParques+margenUI.y-AltoPantalla/2)*metros),Quaternion.Euler(90,0,0));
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
        return new Vector2(200,MedioParques)+(CasillaParques(j,ficha,avance)-new Vector2(6,6))*Celda;
    }
    void ReglasParques(){
        Button(EntrenarBillar,"ENSAYAR UN TURNO",jade,15);
        var r=Centrar(Mathf.Max(110,H*.171f),346,48);
        Card(r,ink,15);Text(r,"DOS FICHAS • LLEGA CON NÚMERO EXACTO",13,gold);
        Card(Centrar(H*.697f,374,88),ink,15);
        Title("SACA PARES PARA LIBERAR Y REPETIR",H*.697f-24,14,gold);
        Title("Elige un dado y luego una ficha. Usa los dos.",H*.697f,12,paper);
        Title("Captura al caer encima. La estrella protege.",H*.697f+23,12,paper);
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
        parques=new Parques(semilla);
        peonesParques.SetActive(false);
        SobreParques();
        sonido.Reiniciar(false);
        Application.targetFrameRate=30;
        turn=0;entregar=Dos;
        leyendoDados=cierreParques=false;
        animado=-1;pausaParques=0;dadoActivo=0;
        avisoParques=leccionParques?"1 • TIRA PARA SACAR PARES":"PARES PARA LIBERAR LA OTRA FICHA";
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
        balance[turn].capturas+=parques.Capturas;
        ReaccionPeon();
        origenPaso=desde;destinoPaso=parques.Avance(turn,i);
        animado=i;tiempoPaso=.078f*(destinoPaso-origenPaso);
        pausaParques=tiempoPaso+.16f;
        avisoParques=parques.Corono?"¡FICHA EN LA META!":parques.Capturas>0?"¡CAPTURA! DE VUELTA A CASA":
            Parques.Seguro(Parques.Casilla(turn,destinoPaso))?"¡EN SEGURO!":parques.Estado==Parques.Fase.Mover?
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
            if(Dos)serieLocal.Anotar(parques.EnMeta(0),parques.EnMeta(1));
            else Pagar(4,parques.Ganador==0?1:-1,false);
            sonido.CelebrarDomino(parques.Ganador==0?jugador:Rival);
            sonido.musica.Final(parques.EnMeta(0),parques.EnMeta(1));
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
            if(parques.Pares && !leccionParques)Expresar(turn==0?jugador:Rival,Animo.Susto);
            bool libre=parques.Estado==Parques.Fase.Mover;
            avisoParques=parques.Salieron?"¡PARES! FICHA EN LA SALIDA":libre?(parques.Pares?"¡PARES! TURNO EXTRA":Humano?"ELIGE DADO Y FICHA":"EL RIVAL ELIGE FICHA"):
                parques.Intentos>0?"BUSCA PARES • QUEDAN "+(3-parques.Intentos):"SIN MOVIMIENTOS";
            pausaParques=libre?.46f:.85f;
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
            else{int d=retoIndividual?parques.Elegir(out int i):parques.Decidir(out i,Rival);MoverPeon(d,i);}
            return;
        }
        if(!down)return;
        if(parques.Estado==Parques.Fase.Tirar){
            if(LanzarDados.Contains(p))EmpezarDados();
            return;
        }
        for(int i=0;i<2;i++){
            if(DadoParques(i).Contains(p) && parques.Disponible(i)){
                dadoActivo=i;dadoTocado=true;
                avisoParques=leccionParques?parques.Usados==0?"3 • MUEVE LA FICHA 2":"4 • VUELVE A MOVER LA FICHA 2":"TOCA TU FICHA O SU DESTINO";return;
            }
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
        r=Celda*.444f;
        int cuenta=0,n=0;
        for(int u=0;u<2;u++)for(int f=0;f<2;f++){
            if(SitioParques(u,f,parques.Avance(u,f))!=p)continue;
            if(u*2+f<j*2+i)n++;
            cuenta++;
        }
        if(cuenta>1){
            r=Celda*(cuenta==2?.329f:.283f);
            p+=new Vector2(n%2==0?-1:1,cuenta==2?0:n<2?-1:1)*(r*.95f);
        }
        return p;
    }
    Vector2 MetaPeon(int i)=>SitioParques(turn,i,parques.Avance(turn,i)+parques.Dado(dadoActivo));
    // El toque usa las mismas posiciones desplazadas que las fichas dibujadas.
    // Una ficha propia tiene preferencia si tapa un destino. Los botones de
    // abajo siempre permiten elegir por número.
    void TocarPeon(Vector2 p){
        int elegido=-1;
        float mejor=19*19;
        for(int i=0;i<2;i++){
            float d=(p-CentroPeon(turn,i,out _)).sqrMagnitude;
            if(d>=mejor)continue;
            elegido=i;mejor=d;
        }
        if(elegido>=0){
            if(leccionParques && elegido!=1){avisoParques="PRUEBA CON LA FICHA 2";return;}
            if(!parques.Legal(dadoActivo,elegido)){avisoParques=LeyendaPeon(elegido);return;}
            MoverPeon(dadoActivo,elegido);return;
        }
        for(int i=leccionParques?1:0;i<2;i++){
            if(!parques.Legal(dadoActivo,i))continue;
            float d=(p-MetaPeon(i)).sqrMagnitude;
            if(elegido>=0 && MetaPeon(elegido)==MetaPeon(i)){
                avisoParques="ELIGE LA FICHA 1 O LA 2";return;
            }
            if(d>=mejor)continue;
            elegido=i;mejor=d;
        }
        if(elegido>=0)MoverPeon(dadoActivo,elegido);
    }
    void MarcadorParques(){
        for(int j=0;j<2;j++){
            var r=new Rect(75+j*157,16,147,55);
            Card(r,turn==j?(j==0?gold:red):uva,15);
            RetratoMesa(j==0?jugador:Rival,Cuadro(new Vector2(r.x+26,r.center.y),44),cierreParques && parques.Ganador==j);
            var c=turn==0 && j==0?ink:paper;
            Text(new Rect(r.x+48,r.y+2,93,26),(Dos?"J"+(j+1):j==0?"TÚ":"CPU")+"  •  "+parques.EnMeta(j)+"/2",Dos?15:14,c);
            Text(new Rect(r.x+48,r.y+27,93,24),j==0?"AMARILLO":"ROJO",11,c);
        }
    }
    string LeyendaPeon(int i){
        int actual=parques.Avance(turn,i);
        if(actual<0)return "EN CASA";
        if(actual==Parques.Meta)return "EN META";
        if(!parques.Legal(dadoActivo,i))return "FALTAN "+(Parques.Meta-actual);
        int paso=parques.Dado(dadoActivo);
        if(actual+paso==Parques.Meta)return "¡LLEGAS A META!";
        if(parques.CapturaPosible(dadoActivo,i))return "CAPTURA  +"+paso;
        if(Parques.Seguro(Parques.Casilla(turn,actual+paso)))return "SEGURO  +"+paso;
        return "AVANZA "+paso;
    }
    void Peones(){
        if(pausaParques<=0 && Humano){
            for(int i=0;i<2;i++){
                if(!parques.Legal(dadoActivo,i) || leccionParques && (!dadoTocado || i!=1))continue;
                var destino=MetaPeon(i);
                // Los pasos intermedios permiten seguir los giros del tablero.
                for(int k=1;k<parques.Dado(dadoActivo);k++){
                    var paso=SitioParques(turn,i,parques.Avance(turn,i)+k);
                    Dot(paso,3.6f,ink);Dot(paso,2.24f,turn==0?gold:paper);
                }
                for(int k=0;k<10;k++){
                    float a=k*Mathf.PI/5+Time.time;
                    var p=destino+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*Celda*.414f;
                    Dot(p,2,ink);
                    Dot(p,1.3f,jade);
                }
            }
        }
        for(int j=0;j<2;j++)for(int i=0;i<2;i++){
            Vector2 p=CentroPeon(j,i,out float r);
            if(animado==i && j==turn && !leyendoDados){
                float t=Mathf.Clamp01((tiempoPaso+.16f-pausaParques)/tiempoPaso)*(destinoPaso-origenPaso);
                if(t<destinoPaso-origenPaso){
                    int salto=Mathf.FloorToInt(t);
                    p=Vector2.Lerp(SitioParques(j,i,origenPaso+salto),SitioParques(j,i,origenPaso+salto+1),t-salto);
                    p.y-=Mathf.Sin((t-salto)*Mathf.PI)*7;
                }
            }
            bool legal=pausaParques<=0 && Humano && j==turn && parques.Legal(dadoActivo,i) && (!leccionParques || dadoTocado && i==1);
            if(legal)Dot(p,r+3,jade);
            Dot(p+Vector2.up*1.7f,r+1.4f,ink);
            Dot(p,r+1,ink);Dot(p,r-1,j==0?gold:red);
            Text(new Rect(p.x-r,p.y-r,r*2,r*2),(i+1).ToString(),Mathf.RoundToInt(r*1.32f),j==0?ink:paper);
        }
    }
    void DadoVista(int d,int valor,bool activo,bool usado){
        var r=DadoParques(d);
        Card(r,activo?gold:uva,12);
        var c=r.center;
        float s=50;
        Fill(Cuadro(c,s),usado?apagada:paper,9);
        if(valor%2==1)Dot(c,3.5f,ink);
        if(valor<2)return;
        for(int signo=-1;signo<=1;signo+=2){
            float a=14*signo;
            Dot(c+new Vector2(a,a),3.5f,ink);
            if(valor>=4)Dot(c+new Vector2(a,-a),3.5f,ink);
            if(valor==6)Dot(c+new Vector2(a,0),3.5f,ink);
        }
    }
    void PintarParques(){
        if(retoIndividual && cierreParques){MarcadorParques();Peones();ResultadoReto();return;}
        if(leccionParques)TituloEnsayo("PARQUÉS",cierreParques?"3 + 3 • SEIS PASOS AL SEGURO":
            parques.Usados==0?"CON PARES SALES DE CASA Y REPITES":"TRES PASOS MÁS HASTA LA ESTRELLA");
        else{
            Card(PausaMesa,ink);
            if(cierreParques){Fill(PausaMesa,paper,9);Dibujo(Arte("volver"),Cuadro(PausaMesa.center,28));}
            else for(int i=0;i<2;i++)Fill(new Rect(30+i*12,30,6,22),paper,1);
            MarcadorParques();
        }
        float tope=MedioParques-TamParques*.5f;
        if(tope>124){
            Title(retoIndividual?"RETO   •   VENTAJA "+Puntaje(parques.Ventaja):"PARQUÉS   •   TIRADA "+Mathf.Max(1,parques.Tiradas),.5f*(tope+74),16,gold);
            if(!cierreParques && parques.Estado==Parques.Fase.Mover && Humano && pausaParques<=0 && (!leccionParques || dadoTocado))
                Title("TOCA TU FICHA O EL DESTINO MARCADO",MedioParques+TamParques*.5f+26,12,paper);
        }
        Peones();
        if(cierreParques){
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
        bool mover=parques.Estado==Parques.Fase.Mover;
        Title(avisoParques,H-192,14,gold);
        if(leyendoDados || mover || pausaParques>0){
            for(int i=0;i<2;i++)DadoVista(i,leyendoDados?1+(i*3+(int)(Time.time*18))%6:parques.Dado(i),
                mover && !leyendoDados && (!leccionParques || dadoTocado) && dadoActivo==i,!leyendoDados && (parques.Usados&(1<<i))!=0);
            if(mover && Humano && animado<0 && !leyendoDados){
                for(int i=0;i<2;i++){
                    var r=FichaParques(i);
                    bool legal=parques.Legal(dadoActivo,i) && (!leccionParques || dadoTocado && i==1);
                    Card(r,legal?jade:uva,13);
                    Text(new Rect(r.x,r.y+4,r.width,29),"FICHA "+(i+1),16,paper);
                    Text(new Rect(r.x,r.y+31,r.width,29),leccionParques && !legal?dadoTocado?"EN ESPERA":"ELIGE DADO":LeyendaPeon(i),13,legal?gold:paper);
                }
            }else{
                Title(Humano?(Dos?"JUEGA J"+(turn+1):"TU TURNO"):Nombres[Rival]+" JUEGA",H-61,16,paper);
                if(!Humano && !retoIndividual)Title(TalentoMesa.Pista(Rival,4)+" • "+TalentoMesa.Nombre(TalentoMesa.Nivel(Rival)),H-26,13,gold);
            }
        }else{
            Title(Humano?(Dos?TurnoLocal:"TU TURNO"):"TURNO DE "+Nombres[Rival],H-143,17,paper);
            Button(LanzarDados,Humano?"TIRAR DADOS":"PENSANDO...",Humano?gold:uva,20);
            Title(retoIndividual?(aceptado?"META "+Puntaje(visita.marca)+" • ":"RETO • ")+"VENTAJA "+Puntaje(parques.Ventaja):"LAS ESTRELLAS SON SEGUROS",H-25,12,paper);
        }
    }
}
