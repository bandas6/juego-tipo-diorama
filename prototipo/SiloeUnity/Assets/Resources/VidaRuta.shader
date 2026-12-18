Shader "Tejo/VidaRuta" {
 SubShader {
  Tags { "RenderType"="Opaque" "DisableBatching"="True" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float _RelojRuta;
   float4 _LuzRuta;
   struct salida { float4 pos:SV_POSITION; half3 c:COLOR; };
   salida vert(float4 p:POSITION,float4 c:COLOR){
     salida o;
     int id=int(c.a*255+.5);
     float t=_RelojRuta;
     if(id==11 || id==12 || id==17 || id==18){
       // Brazos y piernas contralaterales giran alrededor del hombro o la cadera.
       float pivote=id>16?18:10;
       float lado=(id==11 || id==17)?1:-1;
       float a=lado*.41*sin(6.6*t)*cos(t*.8);
       float2 v=p.yz-float2(pivote,0);
       p.yz=float2(v.x*cos(a)-v.y*sin(a)+pivote,v.x*sin(a)+v.y*cos(a));
     }
     if(id>=13 && id<=15){
       float vida=frac(.48*t+(id-13)/3.0);
       p.xyz=(p.xyz-float3(-6,21,-4))*sin(vida*3.14159)
         +float3(-6+3*sin(vida*6.28),21+12*vida,-4);
     }
     if(id==16){
       float a=.74+.69*sin(t*17);
       p.y+=abs(p.x)*sin(a);
       p.x*=cos(a);
     }
     o.pos=UnityObjectToClipPos(p);
     o.c=c.rgb*(1-_LuzRuta.x*float3(0,.16,.24)-_LuzRuta.y*float3(.35,.26,.06));
     return o;
   }
   half4 frag(salida i):SV_Target{return half4(i.c,1);}
   ENDCG
  }
 }
}
