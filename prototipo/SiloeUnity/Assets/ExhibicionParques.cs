using UnityEngine;

// Exhibición del patio. Cada fila representa un turno corto. La segunda
// ficha sale al sacar pares. El ensayo contrasta la secuencia con Parques.
public sealed partial class Tejo {
    static class RondaPeones {
        public static readonly (int jugador,int a,int b,int primera,int segunda)[] tiradas={
            (0,3,2,0,0),(1,4,2,0,0),(0,3,3,0,1),(0,5,3,0,1),(1,4,4,0,1),(1,5,2,0,1)
        };
        const float Salto=.23f,Soltar=.47f,Descanso=.42f;
        // 40 pasos, dos salidas, doce dados y seis descansos.
        public const float Duracion=.83f+40*Salto+2*Soltar+12*.12f+6*Descanso+.64f+.67f+.36f;
        static Vector3 Centro(int i,int avance){
            Vector2 p=CasillaParques(i/2,i%2,avance);
            return new Vector3(p.x-6,0,6-p.y)*(1.26f/13);
        }
        static Vector3 Paso(int i,int avance,int cantidad,float t){
            var origen=Centro(i,avance);
            if(t<=0)return origen;
            if(t>=cantidad*Salto)return Centro(i,avance+cantidad);
            int paso=Mathf.Min(cantidad-1,(int)(t/Salto));
            float f=t/Salto-paso;
            var a=Centro(i,avance+paso);
            var b=Centro(i,avance+paso+1);
            return Vector3.Lerp(a,b,f)+Vector3.up*(.185f*f*(1-f));
        }
        public static Vector3 Desplazar(int i,float t){
            int avance=i%2==0?0:-1;
            Vector3 inicio=Centro(i,avance),p=inicio;
            t-=.83f;
            foreach(var tiro in tiradas){
                if(t<=0)break;
                if(tiro.a==tiro.b){
                    if(i/2==tiro.jugador && avance<0){
                        float f=Mathf.Clamp01(t/Soltar);
                        p=Vector3.Lerp(inicio,Centro(i,0),f)+Vector3.up*(.47f*f*(1-f));
                        avance=0;
                    }
                    t-=Soltar;
                }
                for(int d=0;d<2;d++){
                    int n=d==0?tiro.a:tiro.b;
                    if(t>0 && i==tiro.jugador*2+(d==0?tiro.primera:tiro.segunda)){
                        p=Paso(i,avance,n,t);
                        avance+=n;
                    }
                    t-=n*Salto+.12f;
                }
                t-=Descanso;
            }
            float recoger=Mathf.Clamp01((t-.64f)/.67f);
            return (p-inicio)*(1-recoger)+Vector3.up*(.55f*recoger*(1-recoger));
        }
    }
    float relojMesa;
    bool cadenaActiva=true;
    readonly Vector4[] desplazamientos=new Vector4[4];
    bool Exhibir=>mode==Mode.Patio && !CamaraEstable && Local.reputacion>=2;
    void AnimarMesa(float dt){
        if(paused)return;
        bool activo=Exhibir;
        if(cadenaActiva!=activo){
            cadenaActiva=activo;
            piezas.Cadena(activo);
        }
        if(!activo){
            if(relojMesa==0 && dt>0)return;
            relojMesa=0;
        }else relojMesa+=Mathf.Min(.1f,dt);
        if(dt>0 && !EnDetalle && activo && salon!=null && salon.Visible)salon.Exhibicion(dt);
        if(peonesParques && peonesParques.activeInHierarchy){
            float t=relojMesa%RondaPeones.Duracion;
            for(int i=0;i<4;i++)desplazamientos[i]=RondaPeones.Desplazar(i,t);
            piezas.MoverPeones(desplazamientos);
        }
    }
}
