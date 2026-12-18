using UnityEngine;

public sealed partial class Tejo {
    // Una pose de esmalte se dibuja dentro del aro. El número, la zona táctil y
    // la casilla siguen anclados al centro del peón, aun cuando gira el balón.
    static Vector3 GestoSerie(int serie,int id,float fase){
        float onda=Mathf.Sin(fase*2*Mathf.PI),salto=1-Mathf.Cos(fase*2*Mathf.PI);
        // Ángulo en grados, ancho y alto relativos. El vaivén dura un ciclo.
        switch((serie-1)*4+id){
            case 0:return new Vector3(11*onda,1+.04f*salto,1);           // aleteo
            case 1:return new Vector3(6*onda,1+.04f*salto,1-.05f*salto); // resorte
            case 2:return new Vector3(-10*onda,1,1-.03f*salto);          // brazada
            case 3:return new Vector3(17*onda,1,1+.03f*salto);           // balanceo
            case 4:return new Vector3(5*onda,1+.06f*salto,1-.04f*salto); // parlantes
            case 5:return new Vector3(13*onda,1-.15f*salto,1);           // trompo
            case 6:return new Vector3(-18*onda,1,1);                     // viento
            case 7:return new Vector3(360*Mathf.SmoothStep(0,1,fase),1,1);
            case 8:return new Vector3(-13*onda,1,1-.15f*salto);          // vuelta de arepa
            case 9:return new Vector3(7*onda,1,1);                       // sorbo
            case 10:return new Vector3(-13*onda,1-.04f*salto,1+.06f*salto);
            case 11:return new Vector3(10*onda,1+.05f*salto,1-.06f*salto);
            default:return new Vector3(0,1,1);
        }
    }
    void BailarFicha(int serie,int id,Vector2 cara,float lado,bool guino,float fase){
        var dibujo=Efigie(serie,id,guino);
        if(serie==0 || fase<0 || CamaraEstable){
            Dibujo(dibujo,Cuadro(cara,lado));
            return;
        }
        float f=Mathf.Repeat(fase,1);
        var pose=GestoSerie(serie,id,f);
        var m=GUI.matrix;
        var ancla=new Vector2(lado,lado);
        GirarUI(m,cara,pose.x,ancla);
        var tam=new Vector2(lado*pose.y,lado*pose.z);
        Dibujo(dibujo,new Rect(ancla-tam*.5f,tam));
        GUI.matrix=m;
        if(lado<26)return;
        // Los acentos se mantienen fuera de los ojos y de la insignia inferior.
        float onda=Mathf.Sin(f*2*Mathf.PI);
        var luz=new Color32(255,230,114,255);
        var agua=new Color32(124,250,244,255);
        Vector2 Punto(float x,float y)=>cara+new Vector2(x,y)*lado;
        switch((serie-1)*4+id){
            case 0:
            case 2:
                for(int d=-1;d<=1;d+=2){
                    bool ave=id==0;
                    var punta=Punto(d*(ave?.55f:.48f),.12f+onda*.15f);
                    Segmento(Punto(d*.35f,.14f),punta,lado*.09f,ave?gold:agua);
                    Dot(punta,lado*.047f,ave?red:jade);
                }
                break;
            case 1:
                Dot(Punto(-.41f,-.19f-f*.22f),lado*(1-f)*.067f,agua);
                Dot(Punto(.42f,-.32f+onda*.06f),lado*.038f,paper);
                break;
            case 3:
            case 11:
                Segmento(Punto(-.42f,-.09f),Punto(-.51f,-.21f+onda*.09f),lado*.046f,luz);
                Segmento(Punto(.42f,-.09f),Punto(.51f,-.21f-onda*.09f),lado*.046f,luz);
                break;
            case 4:
                var nota=Punto(.31f,-.26f-.19f*f);
                Dot(nota,lado*.07f,luz);
                Segmento(nota,nota+new Vector2(.02f,-.15f)*lado,lado*.04f,luz);
                Segmento(nota+new Vector2(.02f,-.15f)*lado,nota+new Vector2(.12f,-.12f)*lado,lado*.04f,luz);
                break;
            case 5:
            case 7:
                for(int d=-1;d<=1;d+=2){
                    float y=.15f*d*onda;
                    Segmento(Punto(.34f*d,y),Punto(.5f*d,y-.05f*d),lado*.047f,agua);
                }
                break;
            case 6:
                Segmento(Punto(-.48f,-.26f),Punto(-.29f+onda*.05f,-.26f),lado*.034f,paper);
                Segmento(Punto(.26f,-.38f),Punto(.43f+onda*.06f,-.38f),lado*.026f,agua);
                break;
            case 9:
                for(int k=0;k<3;k++){
                    float vapor=Mathf.Repeat(f+k/3f,1);
                    Dot(Punto(-.14f+.085f*k+.04f*Mathf.Sin(vapor*6),-.33f-.25f*vapor),lado*(1-vapor)*.05f,paper);
                }
                break;
            default:
                for(int k=0;k<3;k++){
                    float miga=Mathf.Repeat(f+k/3f,1);
                    Dot(Punto((k==1?-1:1)*(.31f+.17f*miga),.19f-.46f*miga),lado*(1-miga)*.065f,luz);
                }
                break;
        }
    }
    // Un gesto cada varios pasos para que se pueda seguir la cara a 30 FPS.
    float FaseDePaso=>ProgresoPeon*Mathf.Max(1,Mathf.RoundToInt(tiempoPaso/.72f));
    float FaseDeAlbum(int id){
        float t=Mathf.Repeat(Time.time-.65f*id,3.85f);
        return t<1.35f?t/1.35f:-1;
    }
}
