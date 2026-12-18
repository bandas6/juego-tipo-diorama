Shader "Tejo/Barrio" {
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   float4 _ColorToldo, _PasoPatio;
   float _CarrilSapo, _MesaAlterna;
   struct entrada { float4 p:POSITION; float4 c:COLOR; };
   struct salida { float4 pos:SV_POSITION; half3 c:COLOR; };
   salida vert(entrada v) {
      salida o;
      float t=_Time.y;
      int id=int(round(v.c.a*255.));
      float3 p=v.p.xyz;
      half luz=1;
      if(id==11 && _MesaAlterna>.5)p=float3(0,0,0);
      if(id==10)p.y-=_CarrilSapo;
      if(id==1) luz=.93+.12*sin(p.x*.032+p.z*.11+t*2.2);
      if(id==2){
          p.x+=2.6*sin(t*1.25+p.z*.075);
          luz=.87+.30*sin(p.z*.2+t*2.2);
      }
      if(id==3) luz=.85+.35*pow(.5+.5*sin(p.z*.05-t*4.),3.);
      if(id==4 && _ColorToldo.a>.5) v.c.rgb=_ColorToldo.rgb*v.c.r;
      if(id==5) luz=1.03+.19*sin(t*4.1+p.x*3.1);
      if(id>=6 && id<=9)p.x+=_PasoPatio[id-6];
      o.pos=UnityObjectToClipPos(float4(p,1));
      o.c=v.c.rgb*luz;
      return o;
   }
   half4 frag(salida i):SV_Target{return half4(i.c,1);}
   ENDCG
  }
 }
}
