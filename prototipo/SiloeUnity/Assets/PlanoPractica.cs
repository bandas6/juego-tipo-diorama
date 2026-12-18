using UnityEngine;

// Coordenadas de la greda en tejo y proyección XZ en sapo. El recorrido
// empieza al tocar una superficie y se detiene al anotar o quedar en reposo.
public sealed partial class Tejo {
    readonly Vector2[] rastroClase=new Vector2[128];
    int marcasClase;
    bool fueraClase;
    MesaSapo mesaClase;
    Vector2 FinDeTiro=>rastroClase[marcasClase-1];
    void GuardarMarca(Vector2 p,bool fin){
        if(marcasClase==0 || (p-FinDeTiro).sqrMagnitude>.000625f || fin){
            if(marcasClase<rastroClase.Length)rastroClase[marcasClase++]=p;
            else rastroClase[marcasClase-1]=p;
        }
    }
    void MedirEjemplo(Tiro muestra){
        for(int i=0;i<480 && !muestra.Listo;i++){
            muestra.Avanzar(1f/120);
            if(muestra.golpe!=Tiro.Golpe.Ninguno)GuardarMarca(muestra.actual.p,false);
        }
        GuardarMarca(muestra.actual.p,true);
        fueraClase=muestra.actual.fuera;
    }
    void MedirEjemplo(TandaSapo ejemplo,MesaSapo mesa){
        mesaClase=mesa;
        var aro=ejemplo[0];
        for(int i=0;i<480 && ejemplo.EnJuego;i++){
            ejemplo.Avanzar(1f/120);
            if(aro.puntos>0)continue;
            if(marcasClase>0 || aro.contacto!=Argolla.Contacto.Ninguno)
                GuardarMarca(new Vector2(aro.posicion.x,aro.posicion.z),false);
        }
        var final=aro.puntos>0?aro.impacto:aro.posicion;
        GuardarMarca(new Vector2(final.x,final.z),true);
        fueraClase=aro.puntos==0 && !aro.EnMesa;
    }
    void FlechaClase(Vector2 centro){
        var m=GUI.matrix;
        float angulo=Vector2.SignedAngle(Vector2.up,FinalGesto);
        var ancla=new Vector2(20,20);
        GUI.matrix=m*Matrix4x4.TRS(centro,Quaternion.Euler(0,0,angulo),Vector3.one)*Matrix4x4.Translate(-ancla);
        Dibujo(Arte("flecha"),Cuadro(ancla,27));
        GUI.matrix=m;
    }
    // El mismo bocín en la ayuda y en la práctica. El eje Y de la greda
    // apunta hacia arriba y el del lienzo hacia abajo.
    void PlanoBocin(Vector2 centro,float escala,int destacar=-1){
        Dot(centro,.105f*escala,paper);
        Dot(centro,.089f*escala,ink);
        for(int i=0;i<4;i++){
            var n=Tiro.Mecha(i).normalized;
            n.y=-n.y;
            var punta=centro+n*(Tiro.PuntaPapel*escala);
            var pie=punta+n*(Tiro.LargoPapel*escala);
            var ala=Vector2.Perpendicular(n)*(Tiro.SemibasePapel*escala);
            // Abanico de trazos sobre el área de contacto del papel.
            for(int j=-6;j<=6;j++)
                Segmento(punta,pie+ala*(j/6f),ala.magnitude*.19f,red);
            var color=i==destacar?jade:paper;
            float grosor=i==destacar?3.4f:1.3f;
            Segmento(punta,pie-ala,grosor,color);
            Segmento(punta,pie+ala,grosor,color);
            Segmento(pie-ala,pie+ala,grosor,color);
        }
    }
    void DibujoEnsayo(){
        bool tejo=leccion==0;
        float h=Mathf.Min(H*.246f,202);
        float y=H*.313f;
        var centro=new Vector2(128,y);
        Vector2 mitad=tejo?new Vector2(.56f,.56f):new Vector2(.76f,.625f);
        float escala=Mathf.Min(211/(mitad.x*2),h/(mitad.y*2));
        Vector2 radio=mitad*escala;
        Vector2 Plano(Vector2 p)=>centro+new Vector2(p.x,-p.y)*escala;
        Rect tablero=new Rect(centro-radio,radio*2);
        Card(tablero,new Color32(208,121,53,255),9);
        float borde=tejo?.06f*escala:6;
        Fill(new Rect(tablero.x+borde,tablero.y+borde,tablero.width-borde*2,tablero.height-borde*2),
            tejo?new Color32(138,72,52,255):new Color32(21,85,105,255),5);
        if(tejo){
            PlanoBocin(centro,escala,LateralClase?MechaClase:-1);
        }else{
            for(int i=0;i<Argolla.NumeroHuecos(mesaClase);i++){
                var p=Plano(Argolla.Hueco(i,mesaClase));
                Dot(p,escala*.078f,paper);Dot(p,escala*.065f,ink);
            }
            for(int lado=-1;lado<=1;lado+=2){
                var pared=Argolla.Pared(lado);
                var p=Plano(new Vector2(pared.x,pared.z));
                if(ladoObjetivo==lado)Fill(new Rect(p.x-15,p.y-9,30,18),jade,7);
                Fill(new Rect(p.x-12,p.y-6,24,12),gold,5);
                Fill(new Rect(p.x-10,p.y-4,20,8),ink,4);
            }
            for(int i=0;i<Argolla.NumeroFiguras(mesaClase);i++){
                var boca=Argolla.FiguraEn(mesaClase,i).boca;
                var p=Plano(new Vector2(boca.x,boca.z));
                Fill(new Rect(p.x-15,p.y-9,30,18),gold,9);
                Fill(new Rect(p.x-12,p.y-5,24,10),ink,5);
            }
        }
        // No unir puntos del plano que ya quedaron fuera de la superficie.
        var anterior=Plano(rastroClase[0]);
        for(int i=1;i<marcasClase;i++){
            var siguiente=Plano(rastroClase[i]);
            if(tablero.Contains(anterior) && tablero.Contains(siguiente) && (siguiente-anterior).sqrMagnitude>1)
                Segmento(anterior,siguiente,3,paper);
            anterior=siguiente;
        }
        var final=Plano(FinDeTiro);
        if(!tablero.Contains(final)){
            var dif=final-centro;
            final=centro+dif/Mathf.Max(Mathf.Abs(dif.x)/radio.x,Mathf.Abs(dif.y)/radio.y);
        }
        if(fueraClase){
            var dir=(final-centro).normalized;
            var punta=final+dir*19;
            var ala=Vector2.Perpendicular(dir)*7;
            Segmento(final-dir*21,punta,4,gold);
            Segmento(punta-dir*8+ala,punta,3,gold);
            Segmento(punta-dir*8-ala,punta,3,gold);
        }
        Dot(final,11,ink);Dot(final,9,gold);Dot(final,5,ink);
        if(tejo)Dot(final,3,paper);
        void Linea(float altura,string texto,int tam,Color tinte)=>Text(new Rect(238,y+h*altura-15,152,30),texto,tam,tinte);
        Linea(-.37f,ElegirBlanco?"DIAGRAMA":"TU FUERZA",13,paper);
        Linea(-.185f,Mathf.RoundToInt(ensayada*100)+" %",24,gold);
        Linea(.03f,"META "+Mathf.RoundToInt(MetaPractica*100)+" %",14,paper);
        Linea(.245f,fueraClase?"FUERA":"POSICIÓN",13,gold);
        int cm=Mathf.RoundToInt(Mathf.Abs(FinDeTiro.x)*100);
        Linea(.39f,cm<3?"EN LÍNEA":cm+" CM "+(FinDeTiro.x<0?"IZQ.":"DER."),13,paper);
        var c=GestoPractica.center;
        Dot(c,26,gold);Dot(c,20,ink);
        FlechaClase(c);
        Text(Centrar(H*.594f,380,25),"JALA DE NUEVO PARA REPETIR",13,paper);
        Card(Centrar(H*.682f,337,49),uva,16);
        Text(Centrar(H*.682f,330,42),resultadoClase,19,paper);
    }
}
