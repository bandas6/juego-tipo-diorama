#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using UnityEngine;
using System.Collections;

public sealed partial class Tejo {
    // Misma alineación y misma potencia. Avanzar con pasos de un fotograma
    // para que guardar un PNG no cambie el momento de la caída.
    IEnumerator EnsayarEfecto(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Control de efecto · "+caso);}
        void Tocar(Vector2 p){AccionBillar(p,true,true,false);AccionBillar(p,false,false,true);}
        AccionPatio(AccesoJuego(3).center,true,true,false);
        while(EnMovimiento)yield return null;
        AccionPatio(OpcionBillar(2).center,true,true,false);
        AccionPatio(OpcionSalon(0).center,true,true,false);
        AccionPatio(ElegirDos.center,true,true,false);
        AccionPatio(PlayButton.center,true,true,false);
        bool video=H>800;
        for(int modo=0;modo<3;modo++){
            if(modo>0)JugarBillar();
            TocarRelevo();
            desdeArriba=true;
            barraDerecha=false;
            Ver(efectoTaco==Vector2.zero && !BotonEfecto.Overlaps(BarraBillar),"reinicio");
            pool.p[0]=Vector2.left*.42f;
            pool.p[1]=Vector2.right*.12f;
            for(int i=2;i<=15;i++)pool.fuera[i]=true;
            dirBillar=Vector2.right;
            ActualizarVistaBillar();ColocarBillar(RetiroTaco);
            Tocar(BotonEfecto.center);
            Ver(eligiendoEfecto,"abrir selector");
            Tocar(BolaEfecto+Vector2.left*70);
            Tocar(CentrarEfecto.center);
            Ver(borradorEfecto==Vector2.zero,"centrar");
            var p=BolaEfecto+Vector2.up*(1-modo)*RadioEfecto;
            AccionBillar(BolaEfecto,true,true,false);
            AccionBillar(p,false,true,false);
            AccionBillar(p,false,false,true);
            if(modo==0)yield return Captura("ControlEfecto");
            Tocar(UsarEfecto.center);
            Ver(!eligiendoEfecto && efectoTaco==Vector2.up*(modo-1) && dirBillar==Vector2.right,"seleccionar sin girar");
            Tocar(CambiarVista.center);
            Ver(VistaTaco && Mathf.Abs(efectoTaco.y-(modo-1))<.0001f,"conservar al girar");
            if(modo==2)yield return Captura("EfectoPerspectiva");
            Tocar(CambiarVista.center);
            var inicio=CabezaTaco;
            AccionBillar(inicio,true,true,false);
            var fin=inicio+Vector2.up*AlturaTaco*.36f;
            AccionBillar(fin,false,true,false);
            enabled=false;
            yield return Captura("Giro"+modo);
            AccionBillar(fin,false,false,true);
            Ver(faseBillar==FaseBillar.Impulsar,"golpe con efecto");
            for(int paso=0;paso<42;paso++){
                if(video)yield return Captura("Efecto"+modo+"_"+paso.ToString("D2")+"_");
                if(faseBillar!=FaseBillar.Resultado)ResolverBillar(1f/30);
            }
            enabled=true;
            for(int k=0;k<200 && faseBillar!=FaseBillar.Resultado;k++)ResolverBillar(.05f);
            Ver(pool.Metidas==1 && !pool.Rodando && !pool.caidas[1].Activa,"reposo");
            yield return Captura("DespuesGiro"+modo);
            CerrarTiroBillar();
            Ver(efectoTaco==Vector2.zero && !entregar,"sin heredar giro");
        }
        Patio();
        Debug.Log("Control de giro OK · selector, centrar, cámara, saque, caída y repetición");
    }
}
#endif
