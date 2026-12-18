Shader "Tejo/RutaD" {
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float4 _ColorToldo;
   float _TiempoBarrio;
   struct salida { float4 pos:SV_POSITION; half3 c:COLOR; };
   salida vert(float4 p:POSITION, float4 c:COLOR){
     salida o;
     float t=_TiempoBarrio;
     int id=int(c.a*255+.5);
     if(id==1)c.rgb*=.93+.12*sin(p.x*.032+p.z*.11+t*2.2);
     if(id==4 && _ColorToldo.a>.5)c.rgb=_ColorToldo.rgb*c.r;
     if(id==6){
       p.x+=92*sin(.28*t);
       p.y+=3*sin(t+p.z*.18);
     }
     if(id==7)p.x+=25*sin(.25*t+p.z*.04);
     if(id==8)c.rgb*=.96+.10*sin(p.y*.53+t*6);
     if(id==9)c.rgb*=.93+.17*sin(p.z*.33+t*2);
     if(id==10){
       float viaje=32*sin(.36*t);
       p.x+=viaje;
       p.y+=.2*viaje;
     }
     o.pos=UnityObjectToClipPos(p);
     o.c=c.rgb;
     return o;
   }
   half4 frag(salida i):SV_Target{return half4(i.c,1);}
   ENDCG
  }
 }
}
