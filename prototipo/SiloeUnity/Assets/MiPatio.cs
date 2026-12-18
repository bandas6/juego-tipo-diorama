using UnityEngine;

public sealed partial class Tejo {
    PiezasPatio piezas;
    Decoracion decorado,borrador;
    int seccion,mesaTaller;
    bool verPatioTaller;
    bool desdeCopa,vistaTiro,girando;
    int ladosAntesDeProbar;
    readonly System.Collections.Generic.Stack<(Decoracion,int,int)> cambiosPatio=new System.Collections.Generic.Stack<(Decoracion,int,int)>();
    int moviendo=-1;
    Vector2 dedoTaller;
    Vector2 PuntoAdorno(int id)=>Project(Decoracion.Anclaje(id/3,id%3)+Vector3.up*.28f);
    int CercaDe(Vector2 p){
        int id=-1;
        float mejor=33*33;
        for(int i=0;i<6;i++){
            float d=(PuntoAdorno(i)-p).sqrMagnitude;
            if(d<mejor){id=i;mejor=d;}
        }
        return id;
    }
    void RecordarPatio(){
        cambiosPatio.Push((borrador,ladosAntesDeProbar,mesaTaller));
    }
    void MoverAdorno(int origen,int id){
        var nuevo=borrador;
        if(id<0 || !nuevo.Mover(origen,id/3,id%3))return;
        if(nuevo.flores==borrador.flores && nuevo.PosicionesGuardadas==borrador.PosicionesGuardadas)return;
        RecordarPatio();
        borrador=nuevo;
        ladosAntesDeProbar=nuevo.flores;
        piezas.Aplicar(borrador);
    }
    void MarcasTaller(){
        for(int i=0;i<6;i++){
            int lado=i/3;
            var p=PuntoAdorno(i);
            bool ocupado=(borrador.flores&(1<<lado))!=0;
            bool aqui=ocupado && borrador.Sitio(lado)==i%3;
            if(moviendo>=0 && moviendo!=lado && ocupado)continue;
            if(aqui){
                for(int k=-1;k<=1;k+=2){
                    Fill(new Rect(p.x+21*k-3,p.y-11,6,22),ink,3);
                    Fill(new Rect(p.x+21*k-1,p.y-9,2,18),gold,1);
                }
            }else{
                Dot(p,18,ink);Dot(p,15,moviendo>=0 && CercaDe(dedoTaller)==i?gold:paper);
                Fill(new Rect(p.x-8,p.y-2,16,4),ink,2);
                Fill(new Rect(p.x-2,p.y-8,4,16),ink,2);
            }
        }
        if(moviendo>=0){
            Dot(dedoTaller,24,ink);
            IconoCiudad(borrador.frutas?"frutas":"flores",dedoTaller,42,Color.white);
        }
    }
    float avisoPatio;
    static readonly string[] tipos={"toldo","flores","luces","frutas"};
    static readonly string[] secciones={"TOLDO","MOVER","LUCES","FRUTAS","MESA"};
    static readonly string[] tonos={"CORAL","TURQUESA","GUAYABA","MANGO"};
    static readonly string[] lugares={"NINGUNA","IZQ.","DER.","AMBAS"};
    static readonly Color uva=new Color32(65,37,77,255);
    bool PruebaFruta=>borrador.frutas && liga.copasPlaza==0;
    bool PruebaEstrella=>borrador.estrellas && liga.copasTerraza==0;
    int VarianteActual=>seccion==4?mesaTaller:seccion==0?borrador.toldo:seccion==1?borrador.flores:seccion==2?(borrador.estrellas?2:borrador.luces?1:0):borrador.frutas?1:0;
    int Variantes=>seccion==2 || seccion==4?3:seccion==3?2:4;
    bool SoloPrueba=>borrador.luces && liga.copas==0;
    Rect DecorarPatio=>new Rect(17,H*.822f-24,178,48);
    float AltoTaller=>Mathf.Clamp(H*.40f,254,342);
    float Tope=>H-AltoTaller;
    Rect Deshacer=>new Rect(287,25,101,48);
    Rect VerTiro=>Centrar(Tope-36,193,48);
    Rect GuardarPatio=>Centrar(H-AltoTaller*.153f,334,Mathf.Min(69,AltoTaller*.25f));
    Rect Pestana(int i)=>new Rect(10+77*i,Tope+14,72,AltoTaller*.245f);
    Rect Variante(int i){
        float paso=364f/Variantes;
        return new Rect(22+i*paso,Tope+AltoTaller*.347f,paso-8,AltoTaller*.218f);
    }
    void EntradaTaller(){
        var r=DecorarPatio;
        Card(r,jade,12);
        Fill(new Rect(r.x+7,r.y+2,r.width-14,2),new Color(.3f,1,.8f,.65f),1);
        IconoCiudad("pincel",new Vector2(r.x+26,r.center.y),32,Color.white);
        Text(new Rect(r.x+42,r.y,127,r.height),Time.time<avisoPatio?"¡GUARDADO!":"DECORAR",16,paper);
    }
    void AbrirTaller(bool premioCopa){
        desdeCopa=premioCopa;
        seccion=desdeCopa?(Alameda?3:2):0;
        vistaTiro=girando=verPatioTaller=false;
        mesaTaller=Local.mesa;
        borrador=decorado;
        cambiosPatio.Clear();
        moviendo=-1;ladosAntesDeProbar=decorado.flores;
        if(desdeCopa)RecordarPatio();
        if(desdeCopa && Alameda)ElegirFruta(true);
        else if(desdeCopa){
            borrador.estrellas=Mirador;
            borrador.luces=!Mirador;
        }
        mode=Mode.Decorar;
        piezas.Aplicar(borrador);
        VistaPatio();
    }
    void ElegirFruta(bool fruta){
        if(fruta && !borrador.frutas)ladosAntesDeProbar=borrador.flores;
        borrador.frutas=fruta;
        if(borrador.flores==0)borrador.flores=3;
    }
    void AccionTaller(Vector2 p,bool down,bool held,bool up){
        bool atras=Input.GetKeyDown(KeyCode.Escape);
        if(vistaTiro){
            if(down || atras){
                vistaTiro=false;
                VistaPatio();
            }
            return;
        }
        if(atras || (down && Volver.Contains(p))){
            Patio();
            if(desdeCopa)AbrirVitrina();
            return;
        }
        if(Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
            moviendo=-1;girando=false;return;
        }
        if(moviendo>=0){
            dedoTaller=p;
            if(up)MoverAdorno(moviendo,CercaDe(p));
            if(up || !held)moviendo=-1;
            return;
        }
        if(!down){
            if(held && girando){
                orbit=Mathf.Clamp(orbit+(p.x-press.x)*.17f,-22,22);
                VistaPatio();
                press=p;
            }
            return;
        }
        girando=false;
        if(Deshacer.Contains(p)){
            if(cambiosPatio.Count>0)(borrador,ladosAntesDeProbar,mesaTaller)=cambiosPatio.Pop();
            VistaPatio();
            piezas.Aplicar(borrador);
        }else if(VerTiro.Contains(p)){
            if(seccion==4){verPatioTaller=!verPatioTaller;VistaPatio();return;}
            vistaTiro=true;
            OcultarSolar();
            LlenarGrada();
            court.Diorama(false);
        }else if(GuardarPatio.Contains(p)){
            if(PruebaFruta)borrador.flores=ladosAntesDeProbar;
            if(PruebaEstrella){borrador.luces=decorado.luces;borrador.estrellas=false;}
            decorado=Decoracion.Leer(borrador.Codigo(liga.copas,liga.copasPlaza,liga.copasTerraza),liga.copas,liga.copasPlaza,liga.copasTerraza).ConPosiciones(borrador.PosicionesGuardadas);
            decorado.Guardar(liga.copas,liga.copasPlaza,liga.copasTerraza);
            if(Local.mesa!=mesaTaller){Local.mesa=mesaTaller;GuardarLocal();}
            avisoPatio=Time.time+1.7f;
            Patio();
        }else if(p.y<Tope){
            if(seccion==1){
                int id=CercaDe(p);
                if(id<0)return;
                int lado=id/3;
                if((borrador.flores&(1<<lado))!=0 && borrador.Sitio(lado)==id%3){
                    moviendo=lado;dedoTaller=p;
                }else MoverAdorno(-1,id);
            }else girando=true;
        }else{
            for(int i=0;i<secciones.Length;i++)if(Pestana(i).Contains(p)){seccion=i;verPatioTaller=false;VistaPatio();return;}
            for(int i=0;i<Variantes;i++){
                if(!Variante(i).Contains(p))continue;
                int actual=VarianteActual;
                if(i==actual)return;
                RecordarPatio();
                if(seccion==0)borrador.toldo=i;
                else if(seccion==1)borrador.flores=ladosAntesDeProbar=i;
                else if(seccion==2){borrador.luces=i==1;borrador.estrellas=i==2;}
                else if(seccion==4){mesaTaller=i;VistaPatio();}
                else ElegirFruta(i==1);
                piezas.Aplicar(borrador);
                return;
            }
        }
    }
    void PintarTaller(){
        if(vistaTiro){
            Card(Centrar(46,251,40),ink,18);
            Text(Centrar(46,251,40),(SoloPrueba || PruebaEstrella || PruebaFruta)?"PREMIO • VISTA PREVIA":"MI PATIO • VISTA PREVIA",15,gold);
            Card(Centrar(H-66,272,50),paper,18);
            Text(Centrar(H-66,272,50),"VOLVER AL TALLER",18,ink);
            return;
        }
        Banderas(-32);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Title("MI PATIO",56,30,gold);
        Card(Deshacer,cambiosPatio.Count>0?uva:ink,15);
        if(seccion==1)MarcasTaller();
        Text(Deshacer,"DESHACER",13,paper);
        Card(VerTiro,jade,22);
        Text(VerTiro,seccion==4?(verPatioTaller?"VER MESA":"VER PATIO"):"VER DESDE LA RAYA",14,paper);
        Fill(new Rect(0,Tope-3,400,AltoTaller+23),gold,26);
        Fill(new Rect(0,Tope,400,AltoTaller+20),ink,26);
        for(int i=0;i<secciones.Length;i++){
            var r=Pestana(i);
            bool activa=i==seccion;
            Fill(r,activa?gold:uva,14);
            if(i==4)DibujarFicha(new Domino.Ficha(3,5),r.center+Vector2.down*9,16,false,paper);
            else IconoCiudad(tipos[i],r.center+Vector2.down*9,r.height*.64f,Color.white);
            Text(new Rect(r.x,r.yMax-25,r.width,22),secciones[i],13,activa?ink:paper);
            if((i==2 && liga.copas==0) || (i==3 && liga.copasPlaza==0))IconoCiudad("llave",new Vector2(r.xMax-17,r.y+16),18,activa?ink:gold);
        }
        int elegido=VarianteActual;
        for(int i=0;i<Variantes;i++){
            bool activo=i==elegido;
            var r=Variante(i);
            Fill(r,activo?paper:uva,12);
            var color=activo?ink:paper;
            if(seccion==4){Text(r,Negocio.Juegos[i+2],15,color);continue;}
            if(seccion==3){
                Text(r,i==0?"GIRASOLES":liga.copasPlaza>0?"CANASTAS":"PROBAR FRUTAS",15,color);
                continue;
            }
            if(seccion==2){
                bool bloqueado=i==1?liga.copas==0:i==2 && liga.copasTerraza==0;
                Text(r,i==0?"APAGADAS":i==1?"FAROLES":"ESTRELLAS",14,color);
                if(bloqueado)IconoCiudad("llave",new Vector2(r.xMax-11,r.y+10),16,activo?ink:gold);
                continue;
            }
            var c=r.center+Vector2.down*9;
            if(seccion==0){
                Fill(new Rect(c.x-26,c.y-10,52,21),Decoracion.Colores[i],6);
            }else{
                Fill(new Rect(c.x-9,c.y-12,18,24),activo?jade:ink,4);
                for(int j=0;j<2;j++){
                    var lugar=c+Vector2.right*(j==0?-20:20);
                    if((i&(1<<j))!=0)IconoCiudad(borrador.frutas?"frutas":"flores",lugar,24,Color.white);
                    else Dot(lugar,3,activo?ink:paper);
                }
            }
            Text(new Rect(r.x,r.yMax-24,r.width,22),seccion==0?tonos[i]:lugares[i],12,color);
        }
        string pista=seccion==4?"Toca esta mesa en tu patio para jugar":seccion==1?"Toca un + o arrastra el adorno a otro lugar":
            PruebaEstrella?"Gana la copa de tejo de San Antonio":
            seccion==2 && borrador.estrellas?"Cinco estrellas del mirador":
            seccion==3 || PruebaFruta?(liga.copasPlaza==0?"Gana la copa de Alameda para usar frutas":"Elige la posición en Mover"):
            seccion==2 && liga.copas==0?"Gana la copa de Siloé para instalarlos":
            SoloPrueba?"Faroles en prueba · Gana la copa de Siloé":
            seccion==2?"Premio de la copa de Siloé":"Se verá en Cali y en tus duelos libres";
        Text(Centrar(Tope+.652f*AltoTaller,386,40),pista,13,gold);
        Rotulo("boton",GuardarPatio.center.y+2,Mathf.Min(350,AltoTaller*1.24f));
        Text(GuardarPatio,PruebaEstrella?(PruebaFruta?"GUARDAR SIN PREMIOS":"GUARDAR SIN ESTRELLAS"):PruebaFruta?(SoloPrueba?"GUARDAR SIN PREMIOS":"GUARDAR SIN FRUTAS"):SoloPrueba?"GUARDAR SIN FAROLES":"GUARDAR PATIO",19,ink);
    }
}
