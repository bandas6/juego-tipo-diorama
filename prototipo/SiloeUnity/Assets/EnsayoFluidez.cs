#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;

public sealed partial class Tejo {
    // Se ejecuta en tiempo real. Las pruebas aceleradas no sirven para medir el ritmo de los cuadros.
    IEnumerator EnsayoFluidez(){
        IEnumerator Esperar(Fluidez.Vista vista){
            float limite=Time.realtimeSinceStartup+8;
            while(ultimaMedida!=vista && Time.realtimeSinceStartup<limite)yield return null;
            if(ultimaMedida!=vista)throw new System.Exception("Sin ventana de fluidez en "+vista);
            ultimaMedida=Fluidez.Vista.Ninguna;
            fluidez.Cortar();
        }
        var perfil=JsonUtility.ToJson(liga);
        Patio();
        AbrirCiudad();
        while(entrar!=0)yield return null;
        fluidez.Cortar();
        ultimaMedida=Fluidez.Vista.Ninguna;
        yield return Esperar(Fluidez.Vista.Cali);
        ciudad.Ocultar();
        Patio();
        yield return Esperar(Fluidez.Vista.Patio);
        for(int i=0;i<5;i++){
            Patio();
            AccionPatio(AccesoJuego(i).center,true,true,false);
            while(EnMovimiento)yield return null;
            AccionPatio(PlayButton.center,true,true,false);
            if(mode==Mode.Presentacion)SalirTarima();
            revelar=0;
            yield return new WaitForSecondsRealtime(.81f);
            switch(i){
                case 0:
                    power=.68f;target=Tiro.Apuntar(0,power);PositionDisc();Fire();
                    yield return Esperar(Fluidez.Vista.Tejo);
                    break;
                case 1:
                    power=.65f;target=Argolla.ApuntarJugador(0,power,0,guiaSapo,tipoMesa);SoltarArgolla();
                    yield return Esperar(Fluidez.Vista.Sapo);
                    break;
                case 2:
                    AccionDomino(LugarFicha(0).center,true);
                    AccionDomino(CentroMesa.center,true);
                    yield return Esperar(Fluidez.Vista.Domino);
                    break;
                case 3:
                    AccionBillar(BotonBillar.center,true,true,false);
                    AccionBillar(BotonBillar.center,false,false,true);
                    yield return Esperar(Fluidez.Vista.Billar);
                    break;
                case 4:
                    AccionParques(LanzarDados.center,true);
                    yield return Esperar(Fluidez.Vista.Parques);
                    break;
            }
        }
        Patio();
        if(perfil!=JsonUtility.ToJson(liga))throw new System.Exception("La medición cambió el perfil");
        Debug.Log("Ritmo local OK · Cali, patio y cinco juegos en Windows");
    }
}
#endif
