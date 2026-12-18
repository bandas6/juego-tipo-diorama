#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using UnityEngine;
using System.Collections;
public sealed partial class Tejo {
    Rect? recortePrueba;
    IEnumerator EnsayoHorizontal(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Horizontal · "+caso);}
        void Pulso(Vector2 p,bool down,bool held,bool up){
            if(!AccionPanelAncho(p,down,held,up))AccionBillar(p,down,held,up);
        }
        void Tocar(Vector2 p){Pulso(p,true,true,false);Pulso(p,false,false,true);}
        var derecha=DeviceOrientation.LandscapeRight;
        Ver(!CambiarLado(derecha,true,1) && !CambiarLado(derecha,false,2),"sin girar durante la carga");
        Ver(!CambiarLado(derecha,false,2.3f) && !CambiarLado(DeviceOrientation.FaceUp,false,2.4f),"inclinación breve");
        Ver(!CambiarLado(derecha,false,3) && CambiarLado(derecha,false,3.5f),"giro a la derecha");
        Ver(!CambiarLado(DeviceOrientation.LandscapeLeft,false,4) && CambiarLado(DeviceOrientation.LandscapeLeft,false,4.5f),"regreso a la izquierda");
        lugar=EstacionesPatio.Lugar.Billar;
        acercamiento=1;
        VistaPatio();
        var cam=court.cam;
        for(int i=0;i<4;i++){
            variante=(VarianteBillar)i;
            barrioBillar=i%3;
            mismoCelular=i==1;
            int corte=Screen.width>900?42:0;
            recortePrueba=new Rect(i%2==0?corte:0,0,Screen.width-corte,Screen.height);
            AjustarMargen(recortePrueba.Value);
            JugarBillar();
            Ver(BillarAncho && AnchoVista>=599,"formato");
            Ver(Mathf.Abs(margenUI.x*Unit-corte)<.1f && margenUI.y==0,"margen seguro");
            Ver(BarraBillar.xMin>=0 && BarraBillar.xMax<=AnchoVista && CambiarMano.xMax<=AnchoVista,"controles sin recorte");
            var marca=new Vector2(221,197);
            Ver(Vector2.Distance(marca,DesdeViewport(AlViewport(marca)))<.01f,"correspondencia entre dedo y pantalla");
            if(entregar){
                yield return Captura("PaseAncho");
                Tocar(RecibirCelular.center);
                Ver(!entregar,"relevo");
            }
            desdeArriba=true;
            barraDerecha=false;
            ActualizarVistaBillar();
            var punto=Tiradora+new Vector2(.27f,.73f);
            Ver((Project(salon.Mundo(punto))-PosBillar(punto)).magnitude<.3f,"proyección superior");
            var inicial=dirBillar;
            Tocar(PosBillar(punto));
            Ver(Vector2.Angle(dirBillar,punto-Tiradora)<.1f,"apuntar en el paño");
            dirBillar=inicial;
            yield return Captura("PanoAncho"+i);
            Tocar(CambiarVista.center);
            Ver(VistaTaco && !cam.orthographic,"vista 3D");
            var hacia=Project(salon.Mundo(Tiradora+dirBillar*.58f));
            Tocar(hacia);
            Ver(Vector2.Angle(dirBillar,inicial)<.1f,"puntería 3D");
            if(i==2){
                Tocar(PausaMesa.center);
                yield return Captura("PausaAncha");
                Tocar(OpcionPausaAncha(1).center);
                yield return Captura("ReglasAnchas");
                Tocar(OpcionFinAncha(1).center);
                Ver(!paused,"reanudar");
                Tocar(BotonEfecto.center);
                Tocar(BolaEfecto+Vector2.up*56);
                yield return Captura("EfectoAncho");
                Tocar(UsarEfecto.center);
                Ver(efectoTaco.y<-.65f,"retroceso");
            }
            if(i==1)Tocar(CambiarMano.center);
            if(i==3){dirBillar=Vector2.down;ActualizarVistaBillar();}
            yield return Captura("TacoAncho"+i);
            enabled=false;
            if(i==2 && Screen.width>900)yield return Captura("TiroCompleto000_");
            SoltarEnsayo(.94f);
            for(int k=0;k<480 && faseBillar!=FaseBillar.Resultado;k++){
                ResolverBillar(1f/30);
                Ver(!cam.orthographic,"sin salto a cenital");
                if(i==2 && Screen.width>900)yield return Captura("TiroCompleto"+(k+1).ToString("D3")+"_");
                if(k==11 || k==30)yield return Captura("RodarAncho"+i+"F"+k+"_");
            }
            enabled=true;
            Ver(faseBillar==FaseBillar.Resultado && !cam.orthographic,"resultado 3D");
            yield return Captura("FinTiroAncho"+i);
            if(i==0){
                Tocar(BotonRecorrido.center);
                Ver(mirandoBillar && cam.orthographic,"mapa manual");
                yield return Captura("MapaAncho");
                Tocar(BotonRecorrido.center);
                Ver(!mirandoBillar && !cam.orthographic,"volver al resultado 3D");
            }
            if(i==2){
                for(int k=0;k<12;k++){
                    dirBillar=GirarBillar(Vector2.up,k*30);
                    ActualizarVistaBillar();
                    for(int j=0;j<6;j++){
                        var b=Project(salon.Mundo(PoolBarrio.Boca(j)));
                        Ver(b.x>4 && b.x<AnchoVista-4 && b.y>48 && b.y<346,"tronera visible "+k+" "+b);
                    }
                    if(k==1 || k==3 || k==8)yield return Captura("RumboAncho"+k);
                }
            }
        }
        variante=VarianteBillar.Libre;
        JugarBillar();
        desdeArriba=true;ActualizarVistaBillar();
        SoltarEnsayo(.36f);
        for(int k=0;k<300 && faseBillar!=FaseBillar.Resultado;k++)ResolverBillar(.05f);
        Ver(cam.orthographic && faseBillar==FaseBillar.Resultado,"tiro superior");
        turn=1;round=5;CerrarTiroBillar();
        yield return Captura("FinalAncho");
        Tocar(OpcionFinAncha(1).center);
        Ver(faseBillar==FaseBillar.Apuntar && round==1,"revancha");
        JugarBillar(true);
        desdeArriba=false;ActualizarVistaBillar();
        Tocar(BlancoLeccion);
        SoltarEnsayo(.91f);
        for(int k=0;k<360 && faseBillar!=FaseBillar.Final;k++)ResolverBillar(.05f);
        Ver(!cam.orthographic && points[0]==1 && faseBillar==FaseBillar.Final,"práctica completa en perspectiva");
        Tocar(OpcionFinAncha(0).center);
        Ver(mode==Mode.Patio && !BillarAncho,"salir");
        recortePrueba=null;
        AjustarMargen(Screen.safeArea);
        Debug.Log("Pantalla completa OK · recorte, toque y giro estable");
        Debug.Log("Billar horizontal OK · cuatro modalidades, vistas, 12 rumbos, pausa, efecto y relevo");
    }
}
#endif
