using UnityEngine;

public sealed partial class Tejo {
    // Cada pueblo entrega un objeto. En las capitales cuenta una pieza por juego.
    int GanadosEn(int id){
        if(id==Pasaporte.Cucunuba)return Local.victoriasFinca>0?1:0;
        if(id==Pasaporte.Salento)return Local.victoriasSalento>0?1:0;
        if(id==Pasaporte.Altagracia)return Local.victoriasMauro>0?1:0;
        if(id==Pasaporte.Caldas)return Local.victoriasVera>0?1:0;
        return (liga.pasaporteTejo.triunfos[id]>0?1:0)+(liga.pasaporte.triunfos[id]>0?1:0)
            +(liga.pasaporteDomino.triunfos[id]>0?1:0);
    }
    bool FaltaEn(int id)=>GanadosEn(id)<(id<Pasaporte.Total?3:1);
    Rect CartelPremio=>new Rect(EnVera?262:14,AlturaViaje*.795f-23,124,46);
    void RegaloMapa(Vector2 c,bool falta,float k){
        Dot(c,14*k,ink);
        if(!falta){
            Dot(c,11*k,jade);
            Segmento(c+new Vector2(-6,0)*k,c+new Vector2(-1,5)*k,3*k,paper);
            Segmento(c+new Vector2(-1,5)*k,c+new Vector2(7,-5)*k,3*k,paper);
            return;
        }
        for(int i=-1;i<=1;i+=2){
            var a=c+new Vector2(i*3.6f,-6)*k;
            Dot(a,4*k,gold);Dot(a,1.7f*k,ink);
        }
        Fill(new Rect(c.x-8*k,c.y-k,16*k,10*k),gold,1.5f*k);
        Fill(new Rect(c.x-9*k,c.y-4*k,18*k,4*k),paper,1*k);
        Fill(new Rect(c.x-1.5f*k,c.y-4*k,3*k,13*k),new Color32(221,50,60,255));
    }
    void MarcarPremio(){
        if(!CalleRuta || !FaltaEn(escalaViaje))return;
        var r=CartelPremio;
        Card(r,gold,16);
        float rebote=CamaraEstable?0:Mathf.Pow(Mathf.Max(0,Mathf.Cos(relojBarrio*2.4f)),8);
        RegaloMapa(new Vector2(r.x+21,r.center.y-3*rebote),true,1.02f);
        string premio=EnSalento?"LETRERO":EnMauro?"MOLINO":EnVera?"MATERA":EnFinca?"OVEJITA":"SELLOS "+GanadosEn(escalaViaje)+"/3";
        Text(new Rect(r.x+36,r.y,84,r.height),premio,13,ink);
    }
    bool TocarPremio(Vector2 p){
        if(!CalleRuta || !FaltaEn(escalaViaje) || !CartelPremio.Contains(inicioRuta))return false;
        if(!CartelPremio.Contains(p))return true;
        if(EnMauro || EnVera || EnFinca)VerNorte(EnFinca?2:EnMauro?0:1);
        else if(EnSalento)EntrarZaguan();
        else{
            // Conservar el juego elegido si aún tiene un sello pendiente.
            if(Libreta.triunfos[escalaViaje]>0)juegoGira=liga.pasaporteTejo.triunfos[escalaViaje]==0?0:liga.pasaporte.triunfos[escalaViaje]==0?1:2;
            CambiarEscala(escalaViaje);
            VerRecuerdo();
        }
        return true;
    }
    void InsigniaDestino(Rect r,int id){
        bool falta=FaltaEn(id);
        RegaloMapa(new Vector2(320,r.center.y),falta,1);
        if(id<Pasaporte.Total)
            Text(new Rect(255,r.y,48,r.height),GanadosEn(id)+"/3",14,falta?gold:paper);
    }
}
