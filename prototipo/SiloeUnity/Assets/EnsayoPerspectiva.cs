#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using UnityEngine;
using System.Collections;

public sealed partial class Tejo {
    void SoltarEnsayo(float fuerza){
        var p=CabezaTaco;
        var fin=p+Vector2.up*(AlturaTaco*fuerza);
        AccionBillar(p,true,true,false);
        AccionBillar(fin,false,true,false);
        AccionBillar(fin,false,false,true);
    }
    IEnumerator CompararCamarasBillar(){
        void Tocar(Rect r){AccionBillar(r.center,true,true,false);AccionBillar(r.center,false,false,true);}
        void Ver(bool valor,string nombre){if(!valor)throw new System.Exception("Cámara · "+nombre);}
        var inicial=dirBillar;
        var cam=court.cam;
        if(Screen.height>900){
            recortePrueba=new Rect(0,0,Screen.width,Screen.height-42);
            eligiendoEfecto=true;
            borradorEfecto=new Vector2(.2f,-.6f);
            RevisarFormato();
            Ver(margenUI.y>0 && eligiendoEfecto && borradorEfecto==new Vector2(.2f,-.6f) && dirBillar==inicial,"reencuadrar sin perder el efecto ni el rumbo");
            CerrarEfecto();
        }
        if(!VistaTaco)Tocar(CambiarVista);
        var tinte=salon.FondoPaño;
        for(int b=0;b<3;b++){
            AbrirSalon(b);
            if(b>0)Ver(tinte!=salon.FondoPaño,"Paño del barrio");
            tinte=salon.FondoPaño;
            yield return Captura("SalonBarrio"+b);
        }
        AbrirSalon(barrioBillar);
        for(int i=0;i<8;i++){
            dirBillar=GirarBillar(inicial,45*i);
            ActualizarVistaBillar();
            var p=Project(salon.Mundo(carambola.p[turn]));
            Ver(Mathf.Abs(p.x-200)<1 && ZonaBillar.Contains(p),"Bola fuera de cuadro");
            if(i==2 || i==6)yield return Captura("GiroSalon"+i);
        }
        dirBillar=inicial;
        ActualizarVistaBillar();
        var G=ZonaBillar.center;
        AccionBillar(G,true,true,false);
        AccionBillar(G+Vector2.right*80,false,false,true);
        Ver(Vector2.Angle(dirBillar,inicial)>28,"Girar con el dedo");
        var objetivo=Project(salon.Mundo(carambola.p[turn]+dirBillar.normalized*.65f));
        var anterior=dirBillar;
        ApuntarEnSala(objetivo);
        Ver((anterior-dirBillar).magnitude<.0001f,"Proyección inversa");
        dirBillar=inicial;
        ActualizarVistaBillar();
        Tocar(CambiarMano);
        Ver(barraDerecha && VistaTaco && !cam.orthographic,"Cambio de mano");
        var mango=CabezaTaco;
        AccionBillar(mango,true,true,false);
        AccionBillar(mango+Vector2.up*AlturaTaco*.77f,false,true,false);
        Ver(Cargado && Mathf.Abs(fuerzaBillar-.77f)<.001f,"Carga con la derecha");
        AccionBillar(mango,false,false,true);
        yield return Captura("TacoDerecha");
        Tocar(CambiarVista);
        Ver(cam.orthographic && dirBillar==inicial,"Vista superior sin girar el taco");
        for(int i=0;i<2;i++){
            Ver(Mathf.Abs(BarraBillar.center.x-CentroXBillar)-BarraBillar.width/2>EscalaBillar*.87f,"Hueco de la barra");
            var p=Project(salon.Mundo(carambola.p[turn]));
            Ver((p-PosBillar(carambola.p[turn])).magnitude<.5f,"Cámara cenital alineada");
            yield return Captura("TacoCenital"+i);
            if(i==0)Tocar(CambiarMano);
        }
        recortePrueba=null;
        RevisarFormato();
        Debug.Log("Perspectiva OK · tres barrios, órbita, puntería, mano y retorno cenital");
    }
}
#endif
