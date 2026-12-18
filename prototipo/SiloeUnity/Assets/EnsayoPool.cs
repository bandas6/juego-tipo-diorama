#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using UnityEngine;
using System.Collections;
public sealed partial class Tejo {
    IEnumerator EnsayarVariantes(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Variantes · "+caso);}
        void Tocar(Rect r)=>AccionPatio(r.center,true,true,false);
        for(int i=1;i<=3;i++){
            Tocar(AccesoJuego(3));
            while(EnMovimiento)yield return null;
            Tocar(OpcionSalon(i-1));
            Tocar(OpcionBillar(i));
            Ver((int)variante==i,"selector");
            yield return Captura("Variante"+i);
            Tocar(ElegirDos);Tocar(PlayButton);
            TocarRelevo();
            Ver(Dos && modalidadActiva==variante,"abrir modalidad");
            desdeArriba=false;ActualizarVistaBillar();
            yield return Captura("VistaPool"+i);
            desdeArriba=true;ActualizarVistaBillar();
            yield return Captura("ArribaPool"+i);
            SoltarEnsayo(1);
            for(int t=0;t<340 && faseBillar!=FaseBillar.Resultado;t++)ResolverBillar(.05f);
            Ver(faseBillar==FaseBillar.Resultado,"reposo");
            yield return Captura("GolpePool"+i);
            if(i==1){Ver(carambola.Libre && pool==null,"carambola libre");Patio();continue;}
            Ver(pool.Primera==1 && pool.Tiros==1,"saque");
            CerrarTiroBillar();
            if(entregar)TocarRelevo();
            if(colocandoBlanca)MoverBlanca(ConfirmarBlanca.center,true,true);
            yield return Captura("JuegoPool"+i);
            pool.p[0]=Vector2.zero;
            for(int j=1;j<=pool.total;j++)pool.fuera[j]=true;
            int ultima=i==2?8:9;
            pool.fuera[ultima]=false;
            pool.p[ultima]=Vector2.right*.38f;
            dirBillar=Vector2.right;
            SoltarEnsayo(.44f);
            for(int t=0;t<340 && faseBillar!=FaseBillar.Resultado;t++)ResolverBillar(.05f);
            Ver(pool.Ganador>=0,"fin con la bola decisiva");
            CerrarTiroBillar();
            Ver(faseBillar==FaseBillar.Final && serieLocal.Total==1,"serie local");
            yield return Captura("FinPool"+i);
            AccionBillar(PlayButton.center,true,true,false);
            Ver(pool.Tiros==0 && entregar && pool.Ganador<0,"revancha");
            TocarRelevo();
            SoltarEnsayo(.09f);
            for(int t=0;t<340 && faseBillar!=FaseBillar.Resultado;t++)ResolverBillar(.05f);
            Ver(pool.Falta,"saque sin contacto");
            CerrarTiroBillar();TocarRelevo();
            var colocar=Vector2.right*.29f;
            AccionBillar(PosBillar(colocar),true,true,false);
            Ver(colocandoBlanca && Vector2.Distance(Tiradora,colocar)<.001f,"mover la blanca");
            yield return Captura("BlancaPool"+i);
            AccionBillar(ConfirmarBlanca.center,true,true,false);
            Ver(!colocandoBlanca,"confirmar blanca");
            Patio();
            Tocar(AccesoJuego(3));
            while(EnMovimiento)yield return null;
            Tocar(PlayButton);
            Ver(!Dos && pool!=null,"contra CPU");
            SoltarEnsayo(.09f);
            for(int t=0;t<340 && faseBillar!=FaseBillar.Resultado;t++)ResolverBillar(.05f);
            CerrarTiroBillar();
            Ver(!Humano && !colocandoBlanca && turn==1,"falta da paso a la CPU");
            esperaBillar=3;PensarBillar();
            for(int t=0;t<340 && faseBillar!=FaseBillar.Resultado;t++)ResolverBillar(.05f);
            Ver(pool.Tiros==2 && pool.Primera>0,"CPU con blanca en mano");
            Patio();
        }
        yield return EnsayarEfecto();
        variante=VarianteBillar.Bandas;
        Debug.Log("Variantes OK · libre, bola 8 y bola 9 con relevo y revancha");
    }
}
#endif
