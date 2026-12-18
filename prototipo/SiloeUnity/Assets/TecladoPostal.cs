using UnityEngine;

// La corrección se prepara aparte hasta completar las cuatro cifras.
// Tocar atrás durante el cambio deja intacta la invitación completa.
public sealed partial class Tejo {
    int grupoPostal=-1;
    string reemplazoPostal="",leidoPostal;
    bool validaPostal;
    Invitacion vistaPreviaPostal;
    Rect GrupoNumero(int i,float y)=>new Rect(15+i*94,y-24,88,48);
    Rect GrupoEntrada(int i)=>GrupoNumero(i,H*.231f);
    bool EditandoGrupo=>grupoPostal>=0;
    void SeleccionarGrupo(int i=-1){
        grupoPostal=i;
        reemplazoPostal=notaPostal="";
    }
    void AbrirTeclado(){
        hoja=Hoja.Digitar;
        entradaPostal="";
        SeleccionarGrupo();
    }
    void PegarNumero(string texto){
        string copia=Invitacion.Digitos(texto);
        if(copia.Length!=16){
            notaPostal="PEGA UN CÓDIGO DE 16 DÍGITOS";
            return;
        }
        SeleccionarGrupo();
        entradaPostal=copia;
    }
    bool EditarNumero(Vector2 p){
        if(entradaPostal.Length==16){
            for(int i=0;i<4;i++)if(GrupoEntrada(i).Contains(p)){
                SeleccionarGrupo(grupoPostal==i?-1:i);
                return true;
            }
        }
        if(EditandoGrupo && BotonPostal.Contains(p)){
            SeleccionarGrupo();
            return true;
        }
        for(int i=0;i<12;i++){
            if(!TeclaPostal(i).Contains(p))continue;
            notaPostal="";
            if(i==9){
#if !PRUEBA_PATIO
                PegarNumero(GUIUtility.systemCopyBuffer);
#endif
            }else if(i==11){
                if(EditandoGrupo){
                    if(reemplazoPostal.Length==0)SeleccionarGrupo();
                    else reemplazoPostal=reemplazoPostal.Substring(0,reemplazoPostal.Length-1);
                }else if(entradaPostal.Length>0)entradaPostal=entradaPostal.Substring(0,entradaPostal.Length-1);
            }else if(EditandoGrupo){
                reemplazoPostal+=i==10?"0":(i+1).ToString();
                if(reemplazoPostal.Length==4){
                    int pos=grupoPostal*4;
                    entradaPostal=entradaPostal.Remove(pos,4).Insert(pos,reemplazoPostal);
                    SeleccionarGrupo();
                }
            }else if(entradaPostal.Length<16)entradaPostal+=i==10?"0":(i+1).ToString();
            return true;
        }
        return false;
    }
    void PintarTeclado(){
        bool completo=entradaPostal.Length==16;
        if(leidoPostal!=entradaPostal){
            leidoPostal=entradaPostal;
            validaPostal=Invitacion.Leer(leidoPostal,out vistaPreviaPostal);
        }
        Title(EditandoGrupo?"CAMBIA EL GRUPO "+(grupoPostal+1):completo?"TOCA UN GRUPO PARA CORREGIR":entradaPostal.Length+" DE 16 DÍGITOS",H*.155f,14,paper);
        string n=entradaPostal.PadRight(16,'-');
        for(int i=0;i<4;i++){
            var r=GrupoEntrada(i);
            bool editar=i==grupoPostal;
            bool activo=editar || (!completo && i==entradaPostal.Length/4);
            string cuatro=editar?reemplazoPostal.PadRight(4,'-'):n.Substring(i*4,4);
            Card(r,activo?gold:paper,10);
            Text(r,cuatro,20,ink);
            if(activo)Fill(new Rect(r.x+10,r.yMax+9,r.width-20,4),gold,2);
        }
        for(int i=0;i<12;i++)
            Button(TeclaPostal(i),i==9?"PEGAR":i==11?"BORRAR":i==10?"0":(i+1).ToString(),i==9 || i==11?jade:uva,i==9 || i==11?14:21);
        string aviso=notaPostal!=""?notaPostal:EditandoGrupo?"ESCRIBE LOS CUATRO DÍGITOS":
            validaPostal?Negocio.Juegos[vistaPreviaPostal.juego]+"   •   META "+Puntaje(vistaPreviaPostal.marca):
            completo?"REVISA EL CÓDIGO":"ESCRIBE O PEGA EL CÓDIGO";
        Title(aviso,H*.742f,14,gold);
        Button(BotonPostal,EditandoGrupo?"CANCELAR CAMBIO":"VISITAR PATIO",EditandoGrupo || !validaPostal?uva:gold,17);
    }
}
