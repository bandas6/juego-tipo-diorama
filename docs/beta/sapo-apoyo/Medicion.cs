using System;
using System.Globalization;
using UnityEngine;

// Diagnóstico sin tocar la partida. Usa la simulación de la compilación de pruebas de Unity.
class Medicion {
 const double R=.092, r=Argolla.Radio, interior=.54*r;
 static double Inter(double d,double b){
   if(d+b<=R)return Math.PI*b*b;
   if(d>=R+b)return 0;
   double x=(d*d+b*b-R*R)/(2*d);
   return b*b*Math.Acos(x/b)+R*R*Math.Acos((d-x)/R)-d*Math.Sqrt(Math.Max(0,b*b-x*x));
 }
 static double SobreHueco(double d){
   return (Inter(d,r)-Inter(d,interior))/(Math.PI*(r*r-interior*interior));
 }
 static string Serie(MesaSapo mesa,int fps){
   var t=new TandaSapo();int tot=0,enTabla=0,medio=0,caeria=0,goles=0;
   double max=0;string caso="";
   for(int i=-42;i<=42;i++)for(int j=12;j<=100;j++){
     t.Recoger(mesa);
     var a=t.Lanzar(Argolla.Apuntar(i*3,j*.01f,0));
     for(int f=0;f<fps*4&&t.EnJuego;f++)t.Avanzar(1f/fps);
     if(!a.fin||t.EnJuego)throw new Exception("no resuelto");
     tot++;
     if(a.puntos>0){goles++;continue;}
     if(!a.EnMesa||Math.Abs(a.posicion.y-Argolla.Tabla-.018)>.001)continue;
     enTabla++;
     var pos=new Vector2(a.posicion.x,a.posicion.z);
     double d=5;int h=-1;
     for(int k=0;k<Argolla.NumeroHuecos(mesa);k++){
       float dk=Vector2.Distance(pos,Argolla.Hueco(k,mesa));
       if(dk<d){h=k;d=dk;}
     }
     double p=SobreHueco(d);
     if(p>=.5)medio++;
     if(d*d+r*r<R*R)caeria++;
     if(p>max){
        max=p;
        caso=String.Format("lateral={0} fuerza={1}% hueco={2} distancia={3:F6} metal={4:P2} x={5:F6} z={6:F6} rebotes={7}",i*3,j,h,d,p,pos.x,pos.y,a.rebotes);
     }
   }
   return String.Format("{0} tiros={1} anotados={2} quietos={3} mitad={4} inestables={5} | {6}",mesa,tot,goles,enTabla,medio,caeria,caso);
 }
 static void Main(){
   CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
   double lo=0,hi=R+r;
   for(int i=0;i<50;i++){double m=(lo+hi)/2;if(SobreHueco(m)>.5)lo=m;else hi=m;}
   double apoyo=Math.Sqrt(R*R-r*r);
   Console.WriteLine("Zona directa {0:F4}, mitad del metal {1:F5}, límite de apoyo plano {2:F5} ({3:P2})",R-r,lo,apoyo,SobreHueco(apoyo));
   foreach(MesaSapo m in Enum.GetValues(typeof(MesaSapo))){
     string base30=Serie(m,30);Console.WriteLine(base30);
     if(Serie(m,60)!=base30)throw new Exception("Diferencia con 60 FPS");
   }
 }
}
