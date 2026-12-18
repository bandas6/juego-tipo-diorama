#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    IEnumerator EnsayoReglas(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Reglas · "+caso);}
        void Tocar(Rect r)=>AccionPausa(r.center,true,false);
        int modalidad=modalidadMesa;
        int[] canalesAntes=new int[canales.Length];
        for(int i=0;i<canales.Length;i++)canalesAntes[i]=sonido.Nivel(i);
        bool silencio=sonido.Silencio;
        ciudad.Ocultar();
        for(int caso=0;caso<6;caso++){
            int juego=caso==5?2:caso;
            Patio();
            AccionPatio(AccesoJuego(juego).center,true,true,false);
            while(EnMovimiento)yield return null;
            if(caso==5)AccionPatio(ModalidadMesa(1).center,true,true,false);
            AccionPatio(PlayButton.center,true,true,false);
            if(mode==Mode.Presentacion)SalirTarima();
            Ver(PausaDeJuego && JuegoPausa==juego && !paused && leccion<0,"partida "+juego);
            // Interrumpir un dedo activo antes de probar los controles de pausa.
            // Repetir ambos eventos como al cambiar de aplicación en Android.
            if(caso==0){
                Ver(mode==Mode.Ready,"tejo antes del gesto");
                mode=Mode.Aim;power=.72f;lateral=15;
                OnApplicationFocus(false);
                Ver(mode==Mode.Ready && power==0 && lateral==0,"tejo cancelado sin soltar");
                OnApplicationPause(true);OnApplicationPause(false);OnApplicationFocus(true);
            }else if(caso==1){
                press=new Vector2(201,H*.58f);
                AccionSapo(press,true,true,false);
                var soltar=press+new Vector2(-23,H*.17f);
                AccionSapo(soltar,false,true,false);
                Ver(faseSapo==FaseSapo.Apunte && power>.5f,"apuntar sapo");
                OnApplicationFocus(false);OnApplicationFocus(true);
                AccionSapo(soltar,false,false,true);
                Ver(faseSapo==FaseSapo.Listo && tanda.Cantidad==0 && power==0,"soltar tras recuperar foco");
            }else if(caso==3){
                AccionBillar(AjustarBillar(1).center,true,true,false);
                var rumbo=dirBillar;
                Ver(ajusteBillar!=0,"ajustar ángulo");
                OnApplicationPause(true);OnApplicationFocus(false);
                OnApplicationFocus(true);OnApplicationPause(false);
                Ver(ajusteBillar==0 && !potenciaBillar && !indicando && rumbo==dirBillar,"mantener ángulo");
            }
            void Abrir(){
                if(juego==0)PausarTejo();
                else if(juego==1)AccionSapo(PauseButton.center,true,true,false);
                else if(juego==2)AccionDomino(PausaMesa.center,true);
                else if(juego==3)AccionBillar(PausaMesa.center,true,true,false);
                else AccionParques(PausaMesa.center,true);
                Ver(paused && !leyendoReglas,"pausa");
            }
            Abrir();
            if(caso==0)yield return Captura("BotonReglas");
            var antes=mode;
            var piezasAntes=domino;
            int ronda=round,turno=turn,t1=points[0],t2=points[1];
            string datos=JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo);
            Ver(!TodoAudio.Overlaps(BotonReglas) && !PlayButton.Overlaps(BotonReglas),"áreas independientes");
            Ver(PlayButton.yMin>=TodoAudio.yMax+8 && PlayButton.yMax+8<=BackButton.yMin &&
                BackButton.yMax<=H && PlayButton.height>=48 && BackButton.height>=48,"acciones separadas de la rocola");
            Tocar(BotonReglas);
            Ver(leyendoReglas && paused,"abrir");
            yield return Captura("GuiaPausa"+caso);
            Tocar(Volver);
            Ver(paused && !leyendoReglas,"flecha");
            Tocar(BotonReglas);
            AccionPausa(default,false,true);
            Ver(paused && !leyendoReglas,"atrás");
            Tocar(BotonReglas);Tocar(FinPractica);
            Ver(!paused && !leyendoReglas && mode==antes && round==ronda && turno==turn &&
                MismasFichas() && points[0]==t1 && points[1]==t2,"misma partida");
            bool MismasFichas()=>piezasAntes==domino && (juego!=2 || domino.Jugadores==(caso==5?4:2));
            Ver(datos==JsonUtility.ToJson(liga)+JsonUtility.ToJson(ligaSapo),"sin cambios de perfil");
            Ver(silencio==sonido.Silencio,"sin silenciar");
            for(int i=0;i<canales.Length;i++)Ver(sonido.Nivel(i)==canalesAntes[i],"volumen");
            Abrir();Tocar(BackButton);
            Ver(!paused && mode==Mode.Patio,"salir desde pausa");
        }
        modalidadMesa=modalidad;
        AbrirCiudad();
        while(entrar!=0)yield return null;
        Debug.Log("Foco OK · tejo, sapo, billar y volumen");
        Debug.Log("Reglas en pausa OK · cinco juegos, dominó individual y en pareja, flecha, atrás y continuar");
    }
}
#endif
