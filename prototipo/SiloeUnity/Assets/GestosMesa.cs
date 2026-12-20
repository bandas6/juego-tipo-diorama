using UnityEngine;

public sealed partial class Tejo {
    // Solo los retratos del marcador. Ni el tablero ni las zonas táctiles se mueven.
    enum Animo { Quieto, Aplauso, Susto, Pena }
    readonly Animo[] mesaAnimo=new Animo[LigaSiloe.Total];
    readonly float[] mesaInicio=new float[LigaSiloe.Total];
    void SilencioMesa()=>System.Array.Clear(mesaAnimo,0,mesaAnimo.Length);
    void Expresar(int id,Animo gesto){
        mesaInicio[id]=Time.time;
        mesaAnimo[id]=gesto;
    }
    void RetratoMesa(int id,Rect r,bool campeon=false){
        float t=(Time.time-mesaInicio[id])/(.66f+.36f*Rivales.Ritmo[id]);
        var gesto=mesaAnimo[id];
        if(gesto==Animo.Quieto || t>=1 || CamaraEstable){
            Dibujo(campeon?medallas[id]:caras[id],r,r.width*.5f);
            return;
        }
        float onda=Mathf.Sin(t*Mathf.PI);
        float acento=Mathf.Sin(t*4*Mathf.PI)*onda;
        var estilo=TalentoMesa.Tipo(id);
        bool celebra=gesto==Animo.Aplauso;
        float salto=estilo==TalentoMesa.Estilo.Carrera?Mathf.Abs(acento):onda;
        float lado=estilo==TalentoMesa.Estilo.Ataque?acento:estilo==TalentoMesa.Estilo.Calculo?0:onda*.42f;
        float inclinacion=Rivales.Muneca(id,t).z*.34f;
        float tam=r.width;
        var centro=r.center;
        if(celebra){
            centro.y-=salto*tam*.115f;
            centro.x+=lado*tam*.05f;
            tam*=1+.18f*onda;
        }else if(gesto==Animo.Pena){
            centro.y+=onda*tam*.072f;
            inclinacion-=onda*11;
            tam*=1-.12f*onda;
        }else{
            centro.x+=acento*tam*.064f;
            inclinacion+=acento*9;
            tam*=1+.08f*onda;
        }
        var anterior=GUI.matrix;
        var ancla=new Vector2(54,54);
        GirarUI(anterior,centro,inclinacion,ancla);
        Dibujo(celebra?medallas[id]:caras[id],Cuadro(ancla,tam),tam*.5f);
        if(gesto!=Animo.Pena){
            for(int k=-1;k<=1;k++){
                float giro=-42+26*k;
                GirarUI(anterior,centro,giro,ancla);
                float h=onda*tam*.14f;
                Fill(new Rect(52,54-.51f*tam-h,4,h+2),ink,2);
                Fill(new Rect(52.8f,55-.51f*tam-h,2.4f,h),celebra?gold:paper,1);
            }
        }
        GUI.matrix=anterior;
    }
    void ReaccionFicha(int actor,int indice,bool roba){
        // En la sala local se entrega el móvil sin dar pistas sobre las manos.
        if(EsSala)return;
        int id=sillas[actor];
        if(domino.Estado!=Domino.Fin.EnJuego){
            for(int i=0;i<domino.Jugadores;i++)
                Expresar(sillas[i],domino.Ganador<0?Animo.Susto:domino.Ganador==i%2?Animo.Aplauso:Animo.Pena);
        }else if(indice<0){
            if(!roba)Expresar(id,Animo.Pena);
        }else if(domino.Cantidad(actor)==1){
            Expresar(id,Animo.Aplauso);
            Expresar(sillas[(actor+1)%domino.Jugadores],Animo.Susto);
            sonido.SorpresaMesa(sillas[(actor+1)%domino.Jugadores],actor%2==0);
        }else{
            var f=domino.Mesa[ultimoIzq?0:domino.Mesa.Count-1];
            if(f.a==f.b)Expresar(id,Animo.Susto);
        }
    }
    void ReaccionPeon(){
        if(leccionParques)return;
        int id=IdParques(turn);
        if(parques.Corono || parques.Capturas>0){
            Expresar(id,Animo.Aplauso);
            if(parques.Capturas>0){
                int mascara=(1<<parques.Piezas)-1;
                for(int j=0;j<parques.Jugadores;j++)if((parques.Bajas&(mascara<<(j*parques.Piezas)))!=0){
                    Expresar(IdParques(j),Animo.Pena);
                    sonido.SorpresaMesa(IdParques(j),turn==0);
                }
            }
        }
    }
    void ReaccionBolas(){
        if(retoIndividual || leccionBillar)return;
        int id=turn==0?jugador:Rival;
        if(carambola.Punto){
            Expresar(id,Animo.Aplauso);
            Expresar(turn==0?Rival:jugador,Animo.Susto);
        }else if(carambola.Tocadas==2 || carambola.DistanciaFinal<.11f){
            Expresar(id,Animo.Pena);
        }
    }
}
