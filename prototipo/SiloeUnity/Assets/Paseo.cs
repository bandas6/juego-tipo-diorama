using UnityEngine;
using Lugar=EstacionesPatio.Lugar;

public sealed partial class Tejo {
    Lugar lugar;
    int canchaLibre;
    Rect OpcionCancha(int i)=>new Rect(14+i*126,Mathf.Max(94,H*.139f),118,47);
    float acercamiento,giroDetalle,origenGiro,hastaAviso;
    bool regresando,tocandoSolar,arrastre;
    bool EnDetalle=>lugar!=Lugar.Patio;
    bool EnMovimiento=>regresando || (EnDetalle && acercamiento<1);
    Rect AccesoJuego(bool tejo)=>new Rect(tejo?17:205,H*.708f-31,178,62);
    void ReiniciarPaseo(){
        Shader.SetGlobalFloat("_CarrilSapo",0);
        lugar=Lugar.Patio;
        acercamiento=giroDetalle=hastaAviso=0;
        tocandoSolar=regresando=arrastre=false;
    }
    void VistaPatio(){
        var cam=court.cam;
        EstacionesPatio.Encuadrar(cam,lugar,acercamiento,orbit,giroDetalle,mode==Mode.Decorar);
        piezas.solar.SetActive(true);
        fondoPatio.layer=EstacionesPatio.Capa;
        fondoPatio.SetActive(true);
        float h=cam.orthographicSize;
        fondoPatio.transform.localScale=new Vector3(h*cam.aspect,h,1);
        court.grada.EnPatio(cam.transform.rotation,Mathf.SmoothStep(0,1,acercamiento),lugar==Lugar.Sapo,EnCopaSapo);
    }
    void OcultarSolar(){
        piezas.solar.SetActive(false);
        fondoPatio.SetActive(false);
        fondoPatio.layer=0;
        court.cam.cullingMask=-1;
    }
    void Visitar(Lugar destino){
        tocandoSolar=false;
        if(destino==Lugar.Ampliacion){
            hastaAviso=Time.time+2.1f;
            return;
        }
        if(destino==Lugar.Patio && !EnDetalle)return;
        regresando=destino==Lugar.Patio;
        if(!regresando)lugar=destino;
        Application.targetFrameRate=30;
    }
    void AccionPatio(Vector2 p,bool down,bool held,bool up){
        if(Input.GetKeyDown(KeyCode.Escape) || (down && (EnDetalle?Volver:EntradaTorneo).Contains(p))){
            if(EnDetalle)Visitar(Lugar.Patio);else AbrirCiudad();
            return;
        }
        if(EnMovimiento){
            acercamiento=Mathf.MoveTowards(acercamiento,regresando?0:1,Time.unscaledDeltaTime/(regresando?.55f:.76f));
            if(regresando && acercamiento==0){
                ReiniciarPaseo();
                Application.targetFrameRate=20;
            }
            VistaPatio();
            if(!EnMovimiento)Debug.Log("Siloe Mi Patio · "+lugar);
            return;
        }
        if(Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
            tocandoSolar=false;
            return;
        }
        if(down){
            tocandoSolar=false;
            if(BotonRocola.Contains(p)){
                paused=true;
                sonido.Pausar(true);
                return;
            }
            if(!EnDetalle){
                if(DecorarPatio.Contains(p)){AbrirTaller(false);return;}
                if(Ficha.Contains(p)){
                    fichaVista=jugador;
                    seleccionCiudad=false;
                    mode=Mode.Seleccion;
                    court.cam.cullingMask=0;
                    cambio=Time.time;
                    return;
                }
                if(AccesoJuego(true).Contains(p)){Visitar(Lugar.Tejo);return;}
                if(AccesoJuego(false).Contains(p)){Visitar(Lugar.Sapo);return;}
            }else{
                if(lugar==Lugar.Sapo && ElegirOpcionSapo(p))return;
                if(lugar==Lugar.Tejo){
                    for(int i=0;i<3;i++){
                        if(!OpcionCancha(i).Contains(p))continue;
                        canchaLibre=i;
                        return;
                    }
                }
                if(PlayButton.Contains(p)){
                    if(lugar==Lugar.Sapo)JugarSapo();else Play();
                    return;
                }
                if(CambiarRival.Contains(p)){SiguienteRival();VistaPatio();return;}
            }
            origenGiro=EnDetalle?giroDetalle:orbit;
            tocandoSolar=true;
            arrastre=false;
        }
        if(!tocandoSolar)return;
        if(!held && !up){tocandoSolar=false;return;}
        if((p-press).sqrMagnitude>64)arrastre=true;
        if(arrastre){
            float angulo=Mathf.Clamp(origenGiro+(p.x-press.x)*.17f,-22,22);
            if(EnDetalle)giroDetalle=angulo;else orbit=angulo;
            VistaPatio();
        }
        if(!up)return;
        tocandoSolar=false;
        if(arrastre || EnDetalle)return;
        var rayo=court.cam.ViewportPointToRay(new Vector3(p.x/400,1-p.y/H,0));
        Visitar(EstacionesPatio.Tocar(rayo));
    }
    void OpcionJuego(bool tejo){
        var r=AccesoJuego(tejo);
        Card(r,tejo?gold:jade,14);
        Color c=tejo?ink:paper;
        Text(new Rect(r.x,r.y+3,r.width-23,33),tejo?"TEJO":"SAPO",22,c);
        Text(new Rect(r.x,r.y+33,r.width-23,24),"DUELO LIBRE",12,c);
        Punta(new Vector2(r.xMax-22,r.center.y),true);
    }
    void Inicio(){
        if(!EnDetalle){
            Banderas(-26);
            InsigniaTorneo();
            IconoRocola();
            Title("MI PATIO",H*.12f,34,gold);
            Title(Time.time<hastaAviso?"ESPACIO PARA AMPLIAR":"TOCA UN JUEGO",H*.174f,15,paper);
            OpcionJuego(true);
            OpcionJuego(false);
            EntradaTaller();
            PerfilPatio();
            return;
        }
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        if(EnMovimiento)return;
        IconoRocola();
        bool tejo=lugar==Lugar.Tejo;
        Card(Centrar(52,184,60),ink,16);
        Text(Centrar(40,177,28),tejo?"TEJO":"SAPO",22,gold);
        Text(Centrar(67,177,19),"DUELO LIBRE",12,paper);
        if(tejo){
            for(int i=0;i<3;i++)Button(OpcionCancha(i),barrios[i],canchaLibre==i?gold:ink,i==2?12:15);
            Title("JUGARÁS EN "+barrios[canchaLibre],H*.733f,16,paper);
        }
        else OpcionesSapo();
        Rotulo("jugar",PlayButton.center.y+2,350);
        RivalPatio();
    }
}
