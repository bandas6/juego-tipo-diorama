using UnityEngine;

// El marcador se calcula una sola vez en Score. La repetición avanza una
// segunda simulación con el mismo vuelo, mechas y tejo previo, solo para dibujar.
public sealed partial class Tejo {
    Tiro copiaTiro;
    Quaternion giroPrevio,giroFinal;
    float relojCopia;
    bool Repitiendo=>copiaTiro!=null;
    Rect VerJugada=>new Rect(76,H-68,177,48);
    int ganadorMano;
    string medidaUno,medidaDos,razonMano,pistaImpacto;
    void LeerJugada(){
        ganadorMano=turn==1?tiro.Mano(firstPrize):-1;
        pistaImpacto=Humano && tiro.Premio==0?Punteria.Consejo(tiro,target):null;
        if(ganadorMano<0)return;
        medidaUno=DistanciaMano(tiro.anterior);
        medidaDos=DistanciaMano(tiro.actual);
        razonMano=tiro.anterior.fuera || tiro.actual.fuera?"EN LA CAJA":
            tiro.anterior.p.sqrMagnitude==tiro.actual.p.sqrMagnitude?"IGUALES • VA EL PRIMERO":
            medidaUno==medidaDos?"POR MENOS DE 1 MM":"MÁS CERCA DEL BOCÍN";
    }
    static string DistanciaMano(Tiro.Disco disco)=>disco.fuera?"FUERA":
        (disco.p.magnitude*100).ToString("F1",System.Globalization.CultureInfo.InvariantCulture).Replace('.',',')+" CM";
    void ReglaMano(Vector2 centro,Tiro.Disco disco,Color color,int n){
        if(disco.fuera)return;
        var p=centro+new Vector2(disco.p.x,-disco.p.y)*96;
        var delta=p-centro;
        var m=GUI.matrix;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,centro);
        Fill(new Rect(centro.x,centro.y-1.5f,delta.magnitude,3),color);
        GUI.matrix=m;
        Dot(p,7.6f,ink);
        Dot(p,6.4f,color);
        Text(new Rect(p.x-7,p.y-8,14,16),n==0?"1":"2",9,n==0?ink:paper);
    }
    void MedirMano(){
        float y=H*.733f;
        Card(Centrar(y,364,118),ink,16);
        var centro=new Vector2(200,y);
        Fill(Cuadro(centro,105),paper,9);
        Fill(Cuadro(centro,99),new Color32(124,53,40,255),7);
        Dot(centro,9,paper);Dot(centro,6,ink);
        ReglaMano(centro,tiro.anterior,gold,0);
        ReglaMano(centro,tiro.actual,red,1);
        Dot(centro,2.5f,paper);
        for(int n=0;n<2;n++){
            float x=n==0?83:317;
            bool gana=n==ganadorMano;
            var r=new Rect(x-54,y-43,108,31);
            Fill(r,n==0?gold:red,8);
            Text(r,Dos?(n==0?"1 • J1":"2 • J2"):(n==0?"1 • TÚ":"2 • RIVAL"),14,n==0?ink:paper);
            Text(new Rect(x-63,y-9,126,30),n==0?medidaUno:medidaDos,17,paper);
            if(gana)Text(new Rect(x-62,y+18,124,28),"MANO +1",16,gold);
        }
        Title(razonMano,y-82,18,paper);
    }
    void AccionJugada(){
        if(Repitiendo){CerrarCopia();return;}
        relojCopia=0;
        copiaTiro=tiro.Repetir();
        giroFinal=court.discs[0].rotation;
        if(turn==1)court.discs[0].rotation=giroPrevio;
        if(burst>=0)court.fuses[burst].SetActive(true);
        Disc.gameObject.SetActive(true);
        DibujarVuelo(copiaTiro);
    }
    const float FinCopia=3;
    void Reproducir(float dt){
        relojCopia+=Mathf.Min(dt,.1f);
        if(relojCopia>=FinCopia){CerrarCopia();return;}
        // Reservar el último tramo para leer la decisión. Se respeta el paso físico de 1/240 s.
        if(!copiaTiro.Listo)copiaTiro.Avanzar(Mathf.Min(dt,.1f)*tiro.tiempo/2.1f);
        if(copiaTiro.golpe!=Tiro.Golpe.Ninguno){
            if(burst>=0)court.fuses[burst].SetActive(false);
            if(copiaTiro.actual.fuera)Disc.gameObject.SetActive(false);
        }
        DibujarVuelo(copiaTiro);
    }
    void CerrarCopia(){
        copiaTiro=null;
        if(burst>=0)court.fuses[burst].SetActive(false);
        Disc.gameObject.SetActive(!tiro.actual.fuera);
        DibujarVuelo(tiro);
        court.discs[0].rotation=giroFinal;
        elapsed=1.23f;
    }
    void PintarCopia(){
        var cartel=Centrar(Mathf.Max(148,H*.235f),205,40);
        Card(cartel,ink);
        Text(cartel,"REPETICIÓN",17,gold);
        Fill(new Rect(cartel.x,cartel.yMax-4,cartel.width*relojCopia/FinCopia,4),gold,2);
    }
}
