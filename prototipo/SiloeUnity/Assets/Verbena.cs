using UnityEngine;
using System.Collections.Generic;

public sealed partial class Tejo {
    const string Preferencia="siloe.jugador";
    public static readonly string[] Nombres={"DON EFRA","LA CALEÑA","EL FLACO","EL MONO","DON GILBERTO","DOÑA MARLENY","NINA","LUCHO","EL COSTE","EL TUREÑO","JAVIER EL PAISA","MELI","TOTO","DOÑA LUZ","BETO","VICKY"};
    int jugador,fichaVista;
    const string ClaveRival="siloe.rival";
    int Rival;
    Rect CambiarRival=>Centrar(H*.948f,346,50);
    void SiguienteRival(){
        do{Rival=Vecino(Rival,1);}while(Rival==jugador || !liga.Disponible(Rival));
        DatosLocales.SetInt(ClaveRival,Rival);
        DatosLocales.Save();
        LlenarGrada();
    }
    float cambio;
    GameObject fondoPatio;
    readonly Dictionary<string,Texture2D> arte=new Dictionary<string,Texture2D>();
    static string NombreTejo(int id)=>id==Grada.Ines?"INÉS":id==Grada.Mauro?"MAURO":id==Grada.Vera?"VERA":Nombres[id];
    readonly Texture2D[] caras=new Texture2D[Grada.Vera+1],medallas=new Texture2D[Grada.Vera+1],cintas=new Texture2D[Nombres.Length];
    Texture2D Arte(string id)=>arte[id];
    float Escala=>Mathf.Min(1,H/850);
    Rect Ficha{
        get{
            var r=Centrar(H*.923f,232,Mathf.Clamp(H*.078f,50,66));
            r.x=14;
            return r;
        }
    }
    Rect Volver=>new Rect(18,22,54,54);
    Rect FlechaActor(int paso)=>Cuadro(new Vector2(200+paso*154,H*.338f),56);
    static int IdEn(int pos)=>pos<6?pos:LigaSiloe.Invitado(pos-6);
    static int Vecino(int id,int paso){
        int pos=id<6?id:6+LigaSiloe.Etapa(id);
        return IdEn((pos+paso+LigaSiloe.Total)%LigaSiloe.Total);
    }
    int DestinoFicha=>fichaVista>=11?(liga.Abierta(2)?2:liga.Abierta(1)?1:0):(mapaSapo?ligaSapo.Abierta(1):liga.Abierta(1))?1:0;
    static float Columna(int i)=>i<6?45+i*62:76+62*(LigaSiloe.Etapa(i)%5);
    Rect Miniatura(int i){
        float lado=Mathf.Clamp(H*.075f,44,59);
        return Cuadro(new Vector2(Columna(i),H*(i<6?.588f:i<11?.673f:.758f)),lado);
    }
    static Rect Cuadro(Vector2 c,float lado)=>new Rect(c.x-lado*.5f,c.y-lado*.5f,lado,lado);
    static Rect Centrar(float y,float w,float h)=>new Rect(200-w*.5f,y-h*.5f,w,h);
    static void Dibujo(Texture2D t,Rect r,float radio=0){
        GUI.DrawTexture(r,t,ScaleMode.StretchToFill,true,0,Color.white,0,radio);
    }
    void Rotulo(string id,float y,float ancho){
        Texture2D t=Arte(id);
        Dibujo(t,Centrar(y,ancho,ancho*t.height/t.width));
    }
    void CargarVerbena(){
        jugador=DatosLocales.GetInt(Preferencia,0);
        if(!liga.Disponible(jugador))jugador=0;
        Rival=DatosLocales.GetInt(ClaveRival,1);
        if(!liga.Disponible(Rival))Rival=1;
        if(Rival==jugador)Rival=jugador==1?0:1;
        foreach(var t in Resources.LoadAll<Texture2D>("Verbena"))arte.Add(t.name,t);
        for(int i=0;i<caras.Length;i++){
            caras[i]=Arte("cara"+i);
            medallas[i]=Arte("medalla"+i);
            if(i<cintas.Length)cintas[i]=Arte("cinta"+i);
        }
        // Fondo detrás de las mallas. El patio conserva su cámara y su giro real.
        fondoPatio=new GameObject("Noche de verbena");
        fondoPatio.transform.SetParent(court.cam.transform,false);
        fondoPatio.transform.localPosition=Vector3.forward*35;
        var m=new Mesh{name="Telón"};
        m.vertices=new[]{new Vector3(-1,-1),new Vector3(1,-1),new Vector3(1,1),new Vector3(-1,1)};
        m.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};
        m.triangles=new[]{0,1,2,0,2,3};
        fondoPatio.AddComponent<MeshFilter>().sharedMesh=m;
        var mat=new Material(Resources.Load<Shader>("Siloe"));
        mat.SetFloat("_Mode",1);
        mat.mainTexture=Arte("fondo");
        fondoPatio.AddComponent<MeshRenderer>().sharedMaterial=mat;
    }
    void Banderas(float y){
        Dibujo(Arte("banderas"),new Rect(0,y,400,102));
    }
    void PerfilPatio(){
        Rect r=Ficha;
        Fill(r,new Color(.98f,.83f,.65f,.4f),35);
        r.xMin+=2;r.xMax-=2;r.yMin+=2;r.yMax-=2;
        Fill(r,new Color32(28,15,43,255),33);
        var cara=new Vector2(r.x+28,r.center.y);
        float lado=Mathf.Min(52,r.height-6);
        Fill(Cuadro(cara,lado),gold,28);
        Dibujo(caras[jugador],Cuadro(cara,lado-4),26);
        Text(new Rect(69,r.center.y-24,142,24),"TU PERSONAJE",12,gold);
        Text(new Rect(67,r.center.y-4,146,28),Nombres[jugador],jugador==10?12:jugador>=4?14:17,paper);
        Dibujo(Arte("cambio"),Cuadro(new Vector2(226,r.center.y),23));
    }
    void RivalPatio(){
        var cap=CambiarRival;
        Fill(cap,new Color(.06f,.025f,.11f,.68f),23);
        Text(new Rect(cap.x+3,cap.y,cap.width-42,cap.height),(lugar==EstacionesPatio.Lugar.Sapo?"6 ARGOLLAS":lugar==EstacionesPatio.Lugar.Domino?"7 FICHAS":Rounds+" RONDAS")+"  •  VS. "+Nombres[Rival],Rival==10?12:14,paper);
        Dibujo(Arte("cambio"),Cuadro(new Vector2(cap.xMax-28,cap.center.y),23));
    }
    void Elegir(Vector2 p){
        int nuevo=fichaVista;
        if(FlechaActor(-1).Contains(p))nuevo=Vecino(fichaVista,-1);
        else if(FlechaActor(1).Contains(p))nuevo=Vecino(fichaVista,1);
        else for(int i=0;i<Nombres.Length;i++)if(Miniatura(i).Contains(p))nuevo=i;
        if(nuevo==fichaVista)return;
        fichaVista=nuevo;
        cambio=Time.time;
        CambiarProtagonista(nuevo);
    }
    void CambiarProtagonista(int nuevo){
        if(!liga.Disponible(nuevo) || nuevo==jugador)return;
        int anterior=jugador;
        jugador=nuevo;
        if(jugador==Rival){
            Rival=anterior;
            DatosLocales.SetInt(ClaveRival,Rival);
        }
        DatosLocales.SetInt(Preferencia,jugador);
        DatosLocales.Save();
    }
    void CerrarSeleccion(){
        if(seleccionCiudad){AbrirCiudad();return;}
        mode=Mode.Patio;
        LlenarGrada();
        VistaPatio();
    }
    void Medalla(int actor,float y,float lado,float edad){
        float rebote=Mathf.Sin(Mathf.Clamp01(edad/.32f)*Mathf.PI);
        Dibujo(medallas[actor],Cuadro(new Vector2(200,y),lado*(1+.04f*rebote)));
        float ancho=Mathf.Min(400,lado*1.55f);
        Dibujo(cintas[actor],Centrar(y+lado*.48f,ancho,ancho*106/390));
    }
    void Seleccion(){
        Dibujo(Arte("fondo"),new Rect(0,0,400,H));
        Banderas(-22);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Rotulo("titulo",H*.135f,350*Escala);
        Medalla(fichaVista,H*.316f,224*Escala,Time.time-cambio);
        bool libre=liga.Disponible(fichaVista);
        string pista=libre?"PERSONAJES  •  "+(6+liga.Ganados)+" / "+Nombres.Length:
            "VENCE A "+Nombres[fichaVista]+(fichaVista>=11?" EN SAN ANTONIO":" EN ALAMEDA");
        var aviso=Centrar(H*.514f,libre?218:368,30);
        Fill(aviso,ink,15);
        Text(aviso,pista,libre?14:13,gold);
        for(int paso=-1;paso<=1;paso+=2){
            Rect r=FlechaActor(paso);
            Card(r,gold,28);
            Punta(r.center,paso>0);
        }
        for(int i=0;i<Nombres.Length;i++){
            Rect r=Miniatura(i);
            bool abierto=liga.Disponible(i);
            if(i==fichaVista)Fill(r,gold,12);
            float lado=r.width-10;
            Fill(Cuadro(r.center,lado+5),ink,10);
            Dibujo(caras[i],Cuadro(r.center,lado),8);
            if(!abierto)Fill(Cuadro(r.center,lado),new Color(.1f,.04f,.17f,.54f),8);
            if(!abierto || i==jugador){
                var c=r.center+new Vector2(lado*.36f,lado*.36f);
                Dot(c,12,ink);
                if(abierto){
                    Dot(c,10,gold);
                    Dibujo(Arte("listo"),Cuadro(c,17));
                }else IconoCiudad("llave",c,16,gold);
            }
        }
        Rotulo("boton",PlayButton.center.y+2,370);
        Text(PlayButton,!libre?"IR A "+barrios[DestinoFicha]:
            "ELEGIR A "+Nombres[jugador],jugador==10?15:jugador>=4?17:20,ink);
    }
    readonly ResumenSiloe resumen=new ResumenSiloe();
    void Resultado(){
        int estado=points[0].CompareTo(points[1]);
        Fill(new Rect(0,0,400,H),new Color(.12f,.05f,.19f,.72f));
        Banderas(-20);
        if(estado>0){
            for(int i=0;i<23;i++){
                float fase=(elapsed*.19f+i*.138f)%1;
                float x=15+(i*137)%370+8*Mathf.Sin(i+elapsed*3);
                Dot(new Vector2(x,H*fase),2+i%3,i%2==0?gold:paper);
            }
        }
        float entrada=Mathf.Sin(Mathf.Clamp01(elapsed/.42f)*Mathf.PI);
        Rotulo(estado>0?"victoria":estado<0?"derrota":"empate",H*.145f-6*entrada,390*Escala);
        float lado=235*Escala;
        float y=H*.37f;
        if(!premio.copa || !PresentarPremio(y)){
            Medalla(estado<0?Rival:jugador,y,lado,elapsed);
            if(estado!=0)Rotulo("corona",y-lado*.52f-8*entrada,69*Escala);
        }
        float linea=H*.600f;
        int size=Mathf.RoundToInt(60*Escala);
        Text(new Rect(64,linea-44,112,88),points[0].ToString(),size,paper,true);
        Text(new Rect(177,linea-32,46,64),"-",32,gold);
        Text(new Rect(224,linea-44,112,88),points[1].ToString(),size,paper,true);
        float pie=linea+size*.43f;
        Text(new Rect(42,pie,156,21),"TÚ",13,gold,true);
        Text(new Rect(202,pie,156,21),Nombres[Rival],Rival==10?11:13,paper,true);
        var panel=Centrar(H*.734f,360,Mathf.Max(61,78*Escala));
        Fill(panel,new Color(.09f,.045f,.135f,.94f),18);
        int columnas=resumen.Columnas;
        float ancho=360f/columnas;
        for(int i=0;i<columnas;i++){
            float x=20+i*ancho;
            if(i!=0)Fill(new Rect(x,panel.y+10,2,panel.height-20),new Color(1,.84f,.5f,.35f));
            Text(new Rect(x,panel.center.y-27,ancho,32),resumen.Cantidad(i).ToString(),22,gold);
            Text(new Rect(x,panel.center.y+3,ancho,26),resumen.Etiqueta(i),columnas==3?12:11,paper);
        }
        var banda=Centrar(H*.043f,premio.nuevoJugador?365:premio.desbloqueo?342:premio.subio?313:225,33);
        Fill(banda,ink,16);
        Text(banda,premio.nuevoJugador?"¡YA PUEDES JUGAR CON "+Nombres[Rival]+"!":premio.copa?(Mirador?"¡COPA SAN ANTONIO!   +":Alameda?"¡COPA ALAMEDA!   +":"¡REY DE SILOÉ!   +")+premio.xp+" XP":
            "+"+premio.xp+" XP   •   NIVEL "+liga.Nivel+(premio.desbloqueo?"   •   NUEVO TEJO":premio.subio?"   •   ¡SUBISTE!":""),premio.nuevoJugador?13:14,gold);
        if(!enLiga)Rotulo("revancha",PlayButton.center.y+2,350);
        else{
            Rotulo("boton",PlayButton.center.y+2,362);
            Text(PlayButton,premio.copa?"VER MI COPA":estado>0?"SIGUIENTE DUELO":"REINTENTAR",21,ink);
        }
        Text(BackButton,enLiga?"VOLVER A CALI":"VOLVER AL PATIO",16,paper,true);
    }
}

// Contar cada lanzamiento una sola vez. Si hay más de tres categorías, mostrar todas.
public sealed class ResumenSiloe {
    static readonly string[] nombres={"MOÑONAS","EMBOCINADAS","MECHAS","MANOS","FUERA","SIN PUNTOS"};
    readonly int[] datos=new int[6];
    public int Ultima {get;private set;}
    public bool Mecha=>datos[0]+datos[2]>0;
    public void Reiniciar()=>System.Array.Clear(datos,0,datos.Length);
    public void Restaurar(int categoria){datos[categoria]++;}
    public void Anotar(int premio,bool fuera){
        Ultima=premio==9?0:premio==6?1:premio==3?2:fuera?4:5;
        datos[Ultima]++;
    }
    public void Mano(){datos[5]--;datos[3]++;Ultima=3;}
    int Indice(int columna){
        for(int i=0;i<datos.Length;i++)if(datos[i]>0 && columna--==0)return i;
        for(int i=0;i<datos.Length;i++)if(datos[i]==0 && columna--==0)return i;
        return 0;
    }
    public int Columnas{
        get{
            int n=0;
            foreach(int valor in datos)if(valor>0)n++;
            return Mathf.Max(3,n);
        }
    }
    public int Cantidad(int columna)=>datos[Indice(columna)];
    public string Etiqueta(int columna){
        int i=Indice(columna);
        if(Columnas>3 && i==1)return "BOCÍN";
        if(Columnas>3 && i==5)return "CERO";
        return nombres[i];
    }
}
