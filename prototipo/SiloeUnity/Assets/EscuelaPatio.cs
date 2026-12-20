using UnityEngine;

// El recorrido de práctica es local. Saltarse una lección y resolverla
// son acciones distintas. La marca recuerda únicamente los ejercicios resueltos.
public sealed partial class Tejo {
    const string ClaveResueltas="siloe.practicas.resueltas";
    bool escuela;
    int resueltas;
    static readonly string[] tareas={
        "Ajusta la fuerza al 68 %","Jala hasta el 65 %","Une el cinco con el cinco",
        "Logra una carambola","Llega al seguro con la ficha 2"
    };
    Rect EntradaEscuela=>new Rect(257,Ficha.y,128,Ficha.height);
    bool Resuelta(int i)=>(resueltas&(1<<i))!=0;
    int CuantasResueltas{
        get{
            int n=0;
            for(int i=0;i<5;i++)if(Resuelta(i))n++;
            return n;
        }
    }
    int ProximaClase{
        get{
            for(int i=0;i<5;i++)if(!Resuelta(i))return i;
            return -1;
        }
    }
    void LeerEscuela()=>resueltas=DatosLocales.GetInt(ClaveResueltas)&31;
    void ResolverClase(int i){
        if(Resuelta(i))return;
        resueltas|=1<<i;
        DatosLocales.SetInt(ClaveResueltas,resueltas);
        DatosLocales.Save();
    }
    string VolverDeClase=>escuela?"VOLVER A PRÁCTICAS":"VOLVER A AJUSTES";
    void ResumenEscuela(){
        Rect r=EntradaEscuela;
        Card(r,uva,16);
        Text(new Rect(r.x,r.center.y-22,r.width,24),"PRACTICAR",14,paper);
        Text(new Rect(r.x,r.center.y,r.width,22),CuantasResueltas+" / 5",14,gold);
    }
    void AbrirEscuela(){
        escuela=paused=ajustes=true;
        sonido.Pausar(true);
    }
    void SalirEscuela(){
        escuela=ajustes=false;
        ContinuarPartida();
    }
    Rect FilaPractica(int i){
        float h=(H-235)/5;
        return Centrar(136+(i+.5f)*h,358,h-12);
    }
    void IniciarPractica(int i){
        if(i<3)Ensenar(i,true);
        else PracticarMesa(i,true);
    }
    void TocarEscuela(Vector2 p,bool down){
        if(Input.GetKeyDown(KeyCode.Escape) || down && Volver.Contains(p)){SalirEscuela();return;}
        if(!down)return;
        if(FinPractica.Contains(p)){
            int paso=ProximaClase;
            if(paso<0)SalirEscuela();else IniciarPractica(paso);
            return;
        }
        for(int i=0;i<5;i++)if(FilaPractica(i).Contains(p)){
            IniciarPractica(i);
            return;
        }
    }
    void InsigniaJuego(int i,Vector2 c){
        Dot(c,28,uva);
        if(i==0)IconoCiudad("disco",c,39,gold);
        if(i==1){
            Dot(c,19,gold);Dot(c,12,ink);Dot(c,9,uva);
        }
        if(i==2)DibujarFicha(new Domino.Ficha(3,5),c,22,false,paper);
        if(i==3){
            Dot(c+new Vector2(0,-10),10,paper);
            Dot(c+new Vector2(11,9),10,red);
            Dot(c+new Vector2(-11,9),10,gold);
        }
        if(i==4){
            Fill(Cuadro(c,35),paper,6);
            for(int k=-1;k<=1;k++)Dot(c+new Vector2(k*10,k*10),3.5f,ink);
        }
    }
    void PanelEscuela(){
        Dibujo(Arte("fondo"),new Rect(0,0,400,H));
        Banderas(-35);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Text(new Rect(80,21,300,54),"PRÁCTICAS • "+CuantasResueltas+" / 5",23,gold,true);
        int paso=ProximaClase;
        Title(paso<0?"¡LAS CINCO LISTAS!":"ELIGE UN JUEGO",98,17,paper);
        Title(paso<0?"TOCA CUALQUIERA PARA REPETIR":"SIN GASTAR TURNOS NI MONEDAS",122,12,gold);
        for(int i=0;i<5;i++){
            var r=FilaPractica(i);
            float y=r.center.y;
            Card(r,ink,15);
            InsigniaJuego(i,new Vector2(58,y));
            Text(new Rect(87,y-29,239,31),Negocio.Juegos[i],18,gold);
            Text(new Rect(87,y,239,29),tareas[i],12,paper);
            var c=new Vector2(343,y);
            bool lista=Resuelta(i);
            Dot(c,19,lista?gold:paper);
            if(lista)IconoCiudad("listo",c,22,ink);else Punta(c,true);
        }
        Button(FinPractica,paso<0?"VOLVER AL PATIO":"PRACTICAR "+Negocio.Juegos[paso],gold,18);
    }
}
