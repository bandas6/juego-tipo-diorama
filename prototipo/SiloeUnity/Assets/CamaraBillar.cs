using UnityEngine;

public sealed partial class Tejo {
    int barrioBillar;
    float aperturaBillar;
    Vector2 origenCamaraBillar;
    bool VistaTaco=>!colocandoBlanca && !desdeArriba && Humano && faseBillar==FaseBillar.Apuntar;
    Rect OpcionSalon(int i)=>new Rect(10+i*129,Mathf.Max(88,H*.157f-22),122,44);
    void ActualizarVistaBillar(){
        var cam=court.cam;
        cam.nearClipPlane=.04f;
        if(desdeArriba || colocandoBlanca || mirandoBillar){
            salon.Encuadrar(cam,AltoPantalla,LongitudBillar,CentroBillar+margenUI.y,CentroXBillar,BillarAncho);
            return;
        }
        // Durante todo el tiro se conserva el azimut de salida, incluso al
        // apuntar hacia atrás. Solo cambian la distancia y la inclinación.
        salon.Fondo(cam,true);
        cam.orthographic=false;
        var eje=new Vector3(dirBillar.y,0,-dirBillar.x).normalized;
        var inicio=salon.Mundo(faseBillar==FaseBillar.Apuntar?Tiradora:origenCamaraBillar);
        float a=(BillarAncho?16.5f:18.5f)*Mathf.Deg2Rad;
        var frente=eje*Mathf.Cos(a)-Vector3.up*Mathf.Sin(a);
        var arriba=eje*Mathf.Sin(a)+Vector3.up*Mathf.Cos(a);
        float alto=BillarAncho?1.18f:1.32f;
        var posicion=inicio+arriba*((BillarAncho?.211f:.184f)*alto)-frente*1.06f;
        float fov=2*Mathf.Atan(alto/2.12f);
        float t=Mathf.SmoothStep(0,1,aperturaBillar);
        if(t>0){
            // Ajustar las cuatro esquinas al espacio entre marcador y controles.
            // El plano cercano deja fuera las lámparas y los muros del lado del taco.
            const float fondo=3.32f,altura=2.52f;
            float proyeccion=1.58f*Mathf.Abs(eje.x)+.87f*Mathf.Abs(eje.z);
            float cerca=Mathf.Atan2(altura,fondo-proyeccion),lejos=Mathf.Atan2(altura,fondo+proyeccion);
            float angulo=(cerca+lejos)*.5f;
            float ancho=0;
            for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2){
                float distancia=fondo+1.58f*x*eje.x+.87f*z*eje.z;
                float lateral=Mathf.Abs(1.58f*x*eje.z-.87f*z*eje.x);
                ancho=Mathf.Max(ancho,lateral/(distancia*Mathf.Cos(angulo)+altura*Mathf.Sin(angulo)));
            }
            float margen=BillarAncho?.70f:.59f;
            float aspectoSeguro=BillarAncho?AnchoVista/H:cam.aspect;
            float final=2*Mathf.Atan(Mathf.Max(ancho/(aspectoSeguro*.92f),Mathf.Tan((cerca-lejos)*.5f)/margen));
            fov=Mathf.Lerp(fov,final,t);
            a=Mathf.Lerp(a,angulo,t);
            frente=eje*Mathf.Cos(a)-Vector3.up*Mathf.Sin(a);
            arriba=eje*Mathf.Sin(a)+Vector3.up*Mathf.Cos(a);
            posicion=Vector3.Lerp(posicion,salon.Mundo(Vector2.zero)-eje*fondo+Vector3.up*altura,t);
            float profundidad=Vector3.Dot(salon.Mundo(Vector2.zero)-posicion,frente)-proyeccion*Mathf.Cos(a);
            cam.nearClipPlane=Mathf.Max(.04f,profundidad-.29f);
        }
        cam.fieldOfView=fov*Mathf.Rad2Deg;
        cam.transform.SetPositionAndRotation(posicion,Quaternion.LookRotation(frente,arriba));
    }
    void ApuntarEnSala(Vector2 p){
        var ray=court.cam.ViewportPointToRay(AlViewport(p));
        var centro=salon.Mundo(Tiradora);
        if(!new Plane(Vector3.up,centro).Raycast(ray,out float d))return;
        var delta=ray.GetPoint(d)-centro;
        if(delta.sqrMagnitude>.003f)dirBillar=new Vector2(-delta.z,delta.x).normalized;
    }
    void GuiaPerspectiva(){
        Vector2 Proyectar(Vector2 p)=>Project(salon.Mundo(p));
        float RadioEn(Vector2 p)=>Vector2.Distance(Proyectar(p),Project(salon.Mundo(p)+court.cam.transform.right*TresBandas.Radio));
        var origen=Tiradora;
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
