#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using UnityEngine;
using System.Collections;

public sealed partial class Tejo {
    // Comparación de cámaras sobre la misma jugada. Solo para -soloBillar.
    Transform mesaPerspectiva;
    Vector3 MundoBillar(Vector2 p)=>mesaPerspectiva.TransformPoint(new Vector3(p.y,.8f+TresBandas.Radio,-p.x));
    void GuiaPerspectiva(){
        var desde=Project(MundoBillar(carambola.p[turn]));
        var centro=MundoBillar(previa.Trazo[1].centro);
        var hasta=Project(centro);
        float RadioEn(Vector3 punto)=>Vector2.Distance(Project(punto),Project(punto+court.cam.transform.right*TresBandas.Radio));
        float radio=RadioEn(centro);
        var rumbo=(hasta-desde).normalized;
        var inicio=desde+rumbo*(RadioEn(MundoBillar(carambola.p[turn]))+4);
        Segmento(inicio,hasta-rumbo*radio,1.4f,new Color(1,1,1,.73f));
        Dot(hasta,radio+1,paper);
        Dot(hasta,radio-.8f,new Color32(18,92,132,255));
        FlechaTaco(hasta,Project(MundoBillar(salidaTiradora)),gold);
        int bola=previa.Trazo[1].bola;
        if(bola>=0)FlechaTaco(Project(MundoBillar(carambola.p[bola])),Project(MundoBillar(salidaObjetivo)),red);
    }
    IEnumerator CompararCamarasBillar(){
        var cam=court.cam;
        var campo=cam.fieldOfView;
        var cerca=cam.nearClipPlane;
        var mesa=piezas.solar.transform.Find("Tres bandas");
        var piso=mesa.Find("Piso del salón").gameObject;
        var giro=mesa.localRotation;
        yield return Captura("BillarPlano");
        try{
            mesaPerspectiva=mesa;
            cam.orthographic=false;
            cam.nearClipPlane=.035f;
            void Mirar(float atras,float altura,float grados,float fov){
                var eje=mesa.TransformDirection(new Vector3(dirBillar.y,0,-dirBillar.x));
                var origen=MundoBillar(carambola.p[turn])-eje*atras+Vector3.up*altura;
                cam.fieldOfView=fov;
                cam.transform.SetPositionAndRotation(origen,Quaternion.LookRotation(eje-Vector3.up*Mathf.Tan(grados*Mathf.Deg2Rad)));
                var proyectada=Project(MundoBillar(carambola.p[turn]));
                if(Mathf.Abs(proyectada.x-200)>1 || !ZonaBillar.Contains(proyectada))
                    throw new System.Exception("Fuera de cuadro en la vista del taco");
            }
            piso.SetActive(false);
            cam.cullingMask|=1<<EstacionesPatio.Capa;
            mesa.localRotation=Quaternion.Euler(0,180,0);
            Mirar(.96f,.64f,34,63);
            yield return Captura("BillarDesdePatio");
            Mirar(.99f,.43f,24,50);
            yield return Captura("BillarRasante");
            Mirar(1.17f,1.28f,46,68);
            yield return Captura("BillarEnPatio");
        }finally{
            mesa.localRotation=giro;
            mesaPerspectiva=null;
            cam.nearClipPlane=cerca;
            cam.fieldOfView=campo;
            salon.Encuadrar(cam,H,LongitudBillar,CentroBillar);
        }
        Debug.Log("Perspectiva OK · retorno a la mesa cenital");
    }
}
#endif
