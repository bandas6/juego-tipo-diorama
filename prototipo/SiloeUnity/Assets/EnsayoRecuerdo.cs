#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoRecuerdo(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Recuerdo de viaje · "+caso);}
        bool vista=mode==Mode.Viaje;
        var cam=court.cam;
        var rect=cam.rect;
        var mascara=cam.cullingMask;
        float proporcion=cam.aspect;
        int clave=IdRecuerdo;
        var escena=mode;
        int otro=Rival;
        var datos=JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo);
        void Abrir(){
            if(vista)AccionViaje((escalaViaje==1?InsigniaViaje:FichaDelViaje).center,true);
            else if(viajeMesa)AccionDomino(PremioDelViaje.center,true);
            else if(viajeTejo)AccionResultadoViaje(PremioDelViaje.center,true);
            else AccionSapo(PremioDelViaje.center,true,true,false);
            Ver(viendoRecuerdo && cam.orthographic && cam.cullingMask==1<<CapaRecuerdo,"abrir");
            Ver(recuerdoGrande.sharedMesh==piezas.Recuerdo(clave) && recuerdoGrande.sharedMesh.vertexCount>0,"malla de la vitrina");
        }
        Abrir();
        yield return Captura((vista?"Premio3D":"Sello3D")+clave);
        var rot=recuerdoGrande.transform.localRotation;
        var dedo=new Vector2(102,H*.3f);
        AccionRecuerdo(dedo,true,true,false);
        AccionRecuerdo(dedo+Vector2.right*81,false,true,false);
        AccionRecuerdo(dedo+Vector2.right*81,false,false,true);
        Ver(!girandoRecuerdo && Quaternion.Angle(rot,recuerdoGrande.transform.localRotation)>100,"rotación");
        if(vista)yield return Captura("GiroPremio"+clave);
        if(vista && clave==0)yield return Captura("CabinaGirando");
        AccionRecuerdo(vista?Volver.center:SalidaViaje.center,true,true,false);
        Ver(!viendoRecuerdo && !recuerdoGrande.gameObject.activeSelf && cam.cullingMask==mascara &&
            Mathf.Abs(proporcion-cam.aspect)<.001f && rect==cam.rect,"restituir cámara");
        Ver(escena==mode && clave==IdRecuerdo && otro==Rival && datos==JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo),"conservar resultado");
        Debug.Log("Recuerdo 3D OK · "+Miniaturas[clave]+(vista?" · antes":" · premio"));
    }
}
#endif
