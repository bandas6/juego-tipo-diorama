using UnityEngine;

public sealed partial class Tejo {
    int barrioBillar;
    bool elevarBillar;
    float subidaBillar;
    Vector2 origenCamaraBillar;
    bool VistaTaco=>!desdeArriba && Humano && faseBillar==FaseBillar.Apuntar;
    Rect OpcionSalon(int i)=>new Rect(10+i*129,Mathf.Max(88,H*.157f-22),122,44);
    void ActualizarVistaBillar(){
        var cam=court.cam;
        if(!VistaTaco && !elevarBillar){
            salon.Encuadrar(cam,H,LongitudBillar,CentroBillar,CentroXBillar);
            return;
        }
        // Una sola órbita, anclada al punto de golpeo mientras las bolas ruedan.
        float t=VistaTaco || faseBillar==FaseBillar.Impulsar?0:Mathf.SmoothStep(0,1,subidaBillar);
        salon.Fondo(cam,t<.29f);
        cam.orthographic=false;
        float giro=Mathf.Atan2(dirBillar.x,dirBillar.y)*(1-t);
        var eje=new Vector3(Mathf.Cos(giro),0,-Mathf.Sin(giro));
        float angulo=Mathf.Lerp(18.5f,90,t)*Mathf.Deg2Rad;
        var frente=eje*Mathf.Cos(angulo)-Vector3.up*Mathf.Sin(angulo);
        var arriba=eje*Mathf.Sin(angulo)+Vector3.up*Mathf.Cos(angulo);
        float distancia=Mathf.Lerp(1.06f,10,t*t*t);
        float altoFinal=H*MuebleBillar.Largo/LongitudBillar;
        float altoInicial=1.32f;
        float alto=Mathf.Lerp(altoInicial,altoFinal,t);
        float vertical=Mathf.Lerp(.184f,(H*.5f-CentroBillar)/H,t);
        var punto=salon.Mundo(VistaTaco?carambola.p[turn]:origenCamaraBillar);
        var centro=Vector3.Lerp(punto,salon.Mundo(Vector2.zero),t)+arriba*(vertical*alto);
        cam.fieldOfView=2*Mathf.Atan(alto/(2*distancia))*Mathf.Rad2Deg;
        cam.transform.SetPositionAndRotation(centro-frente*distancia,Quaternion.LookRotation(frente,arriba));
    }
    void ApuntarEnSala(Vector2 p){
        var ray=court.cam.ViewportPointToRay(new Vector3(p.x/400,1-p.y/H,0));
        var centro=salon.Mundo(carambola.p[turn]);
        if(!new Plane(Vector3.up,centro).Raycast(ray,out float d))return;
        var delta=ray.GetPoint(d)-centro;
        if(delta.sqrMagnitude>.003f)dirBillar=new Vector2(-delta.z,delta.x).normalized;
    }
    void GuiaPerspectiva(){
        Vector2 Proyectar(Vector2 p)=>Project(salon.Mundo(p));
        float RadioEn(Vector2 p)=>Vector2.Distance(Proyectar(p),Project(salon.Mundo(p)+court.cam.transform.right*TresBandas.Radio));
        var origen=carambola.p[turn];
        var marca=previa.Trazo[1];
        var desde=Proyectar(origen);
        var hasta=Proyectar(marca.centro);
        float radio=RadioEn(marca.centro);
        var rumbo=(hasta-desde).normalized;
        float separacion=RadioEn(origen)+4;
        if((hasta-desde).magnitude>separacion+radio){
            Segmento(desde+rumbo*separacion,hasta-rumbo*radio,1.4f,new Color(1,1,1,.73f));
            Dot(hasta,radio+1,paper);
            Dot(hasta,radio-.8f,salon.FondoPaño);
        }
        if(marca.banda==0 && marca.bola<0)return;
        FlechaTaco(hasta,Proyectar(salidaTiradora),gold,radio);
        int bola=marca.bola;
        if(bola>=0)FlechaTaco(Proyectar(origenGuia[bola]),Proyectar(salidaObjetivo),
            bola==2?new Color32(255,111,107,255):bola==1?gold:paper,RadioEn(origenGuia[bola]));
    }
}
