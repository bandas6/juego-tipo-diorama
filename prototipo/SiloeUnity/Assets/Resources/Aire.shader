Shader "Tejo/Aire" {
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Pass {
   ZWrite Off
   Cull Off
   Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float4 _PatioSiloe;
   struct entrada { float4 pos:POSITION; float2 esquina:TEXCOORD0; float2 dato:TEXCOORD1; };
   struct salida { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 col:COLOR; };
   salida vert(entrada v){
     salida o;
     float3 p=v.pos.xyz;
     float2 q=v.esquina;
     float t=_PatioSiloe.x, edad=_PatioSiloe.y, intensidad=_PatioSiloe.z;
     float k=v.dato.y, f=k*2.39996;
     float2 offset;
     o.uv=q;
     if(v.dato.x<.5){
       // El resplandor cruza la guirnalda desde el lado de quien anotó.
       float onda=saturate(1.-abs(edad-.62+p.x*_PatioSiloe.w*.17)*3.6)*intensidad;
       float brillo=.88+.12*sin(t*2.5+f);
       offset=q*(.216*brillo+.13*onda);
       o.col=half4(1,.64+onda*.22,.19,.40*brillo+.37*onda);
     }else if(v.dato.x<1.5){
       p+=float3(.14*sin(2.7*t+f),.11*cos(t*3.9+f)-.08,.07*cos(t*4.1+f));
       offset=q*float2(.012+.008*sin(t*38+f),.010);
       o.col=half4(1,.95,.68,.84);
     }else{
       // Papel lanzado desde los dos costados, en metros. Mantener libre el centro.
       float s=edad-.24-.17*frac(k*.318);
       if(s<0 || s>1.46 || intensidad<.70){
         o.pos=float4(2,2,2,1);o.col=0;return o;
       }
       float lado=p.x;
       p.x+=lado*(sin(f)*.42*s+.073*sin(9*s+f));
       p.y+=(3.6+1.46*frac(k*.733))*s-4.905*s*s;
       p.z+=.54*cos(f)*s;
       float a=f+(6.+5.*frac(k*.54))*s;
       float2 u=float2(cos(a),sin(a));
       offset=.046*q.x*u+.019*cos(12*s+f)*q.y*float2(-u.y,u.x);
       half3 color=frac(k*.25)<.24?half3(1,.22,.16):frac(k*.25)<.49?half3(.1,.88,.77):
                    frac(k*.25)<.74?half3(1,.85,.09):half3(1,.97,.71);
       o.col=half4(color,saturate((1.35-s)*5.));
       o.uv=0;
     }
     float4 vista=float4(UnityObjectToViewPos(p),1);
     vista.xy+=offset;
     o.pos=mul(UNITY_MATRIX_P,vista);
     return o;
   }
   half4 frag(salida i):SV_Target{
     half r=saturate(1.-dot(i.uv,i.uv));
     return half4(i.col.rgb,i.col.a*r*r*r);
   }
   ENDCG
  }
 }
}
