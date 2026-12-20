Shader "Tejo/Siloe" {
 Properties {
  _MainTex("Atlas",2D)="white"{}
  _Mode("Tipo",Float)=0
  _Team("Equipo",Color)=(1,1,1,1)
  _Cara("Mirada",Vector)=(0,0,0,1)
 }
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_local_fragment _ VECINO_RUTA
   #pragma target 3.0
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float _Mode;
   half4 _Team;
   float4 _Cara;
   float4 _OjoA,_OjoB,_Piel;
   float4 _PatioSiloe;
   float4 _ColorToldo;
   struct vin { float4 pos:POSITION; float3 normal:NORMAL; float4 col:COLOR; float2 uv:TEXCOORD0; };
   struct vary { float4 pos:SV_POSITION; float4 col:COLOR; float2 uv:TEXCOORD0; float3 p:TEXCOORD1; half3 n:TEXCOORD2; };
   vary vert(vin v){
    vary o;
    if(_Mode<.5 && v.uv.x>.5){
     float fase=_PatioSiloe.x*2.4+v.pos.x*1.7+v.pos.z*1.3;
     float brisa=sin(fase)+.34*sin(2.4*fase);
     if(v.uv.x<1.5){
      // Solo se mueven las puntas libres, permanecen cosidas al cable.
      v.pos.x+=.048*brisa;
      v.pos.z+=.077*brisa;
      v.pos.y+=.023*brisa*brisa;
     }else if(v.uv.x>3.5){
      if(_ColorToldo.a>.5)v.col.rgb=_ColorToldo.rgb;
     }else if(v.uv.x>2.5){
      v.pos.x+=.021*brisa;
      v.pos.y+=.01*sin(fase*.82);
     }
    }
    o.pos=UnityObjectToClipPos(v.pos);
    o.n=UnityObjectToWorldNormal(v.normal);
    o.p=mul(unity_ObjectToWorld,v.pos).xyz;
    o.col=v.col; o.uv=v.uv;
    return o;
   }
   sampler2D _GranoSiloe;
   float4 _Discos;
   float noise(float2 p){
    return tex2D(_GranoSiloe,p/128.).r;
   }
   // Solo las figuras del mapa se ven a esta escala. Muestrear dentro del píxel
   // para conservar los trazos finos al mover la cámara, sin alterar el atlas.
   half4 figura(float2 uv){
     #if defined(VECINO_RUTA)
     float2 x=ddx(uv),y=ddy(uv);
     float2 a=.33*x+.16*y,b=.16*x-.33*y;
     half4 c=.25*(tex2D(_MainTex,uv+a)+tex2D(_MainTex,uv-a)+tex2D(_MainTex,uv+b)+tex2D(_MainTex,uv-b));
     float borde=clamp(_ScreenParams.x/450.,1.,3.);
     x*=borde;y*=borde;
     half vecino=max(max(tex2D(_MainTex,uv+x).a,tex2D(_MainTex,uv-x).a),
                      max(tex2D(_MainTex,uv+y).a,tex2D(_MainTex,uv-y).a));
     return c.a<.45 && vecino>.55 ? half4(1.,.85,.55,1.) : c;
     #else
     return tex2D(_MainTex,uv);
     #endif
   }
   half4 frag(vary i):SV_Target {
    if(_Mode>3.5){
     half4 tex=figura(i.uv);
     clip(tex.a-.45);
     // Esta lámina ya tiene pupilas. Solo cerrar el párpado, sin dibujar otro ojo.
     if(_Cara.z>.5){
        if(_Mode>4.5){
            float2 xy=float2(i.uv.x,1.-i.uv.y)*float2(384.,768.);
            float2 a=(xy-_OjoA.xy)/_OjoA.zw;
            float2 b=(xy-_OjoB.xy)/_OjoB.zw;
            float2 d=dot(a,a)<dot(b,b)?a:b;
            if(dot(d,d)<1.){
                float linea=abs(d.y-(_Cara.z>1.5?.48:-.41)*(d.x*d.x-.32));
                tex.rgb=lerp(half3(.06,.03,.07),_Piel.rgb,smoothstep(.09,.24,linea));
            }
            return half4(tex.rgb,1);
        }
        float2 p=float2(i.uv.x,1.-i.uv.y)*1254.;
        bool don=p.x<620.;
        float4 oval=don?(p.x<410.?float4(369,225,32,21):float4(438,198,20,16)):
                         (p.x<975.?float4(937,237,25,16):float4(1003,252,16,16));
        float2 d=(p-oval.xy)/oval.zw;
        d.y+=(don?.16:-.24)*d.x;
        if(dot(d,d)<1.1){
            half3 skin=don?half3(.99,.61,.27):half3(.78,.34,.12);
            float curve=abs(d.y-(_Cara.z>1.5?.55:-.42)*(d.x*d.x-.4));
            return half4(lerp(half3(.06,.03,.07),skin,smoothstep(.09,.23,curve)),1);
        }
     }
     return half4(tex.rgb,1);
    }
    if(_Mode>0.5 && _Mode<2.5) {
     half4 tex=figura(i.uv);
     if(_Mode<1.5) return half4(tex.rgb,1);
     clip(tex.a-.45);
     float2 q=float2(i.uv.x,1.-i.uv.y)*float2(1536,1024);
     // Segunda tinta bajo el trazo y luz en los bordes. Se mueve con la lámina,
     // incluso en las poses de celebración. Conservar el blanco de los ojos.
     float2 paso=float2(1./1536.,1./1024.);
     half4 arriba=tex2D(_MainTex,i.uv+float2(-10.,13.)*paso);
     half4 abajo=tex2D(_MainTex,i.uv+float2(12.,-17.)*paso);
     half tono=max(max(tex.r,tex.g),tex.b);
     half pintura=smoothstep(.14,.42,tono)*(1.-smoothstep(.73,.93,min(min(tex.r,tex.g),tex.b)));
     half sombra=1.-smoothstep(.14,.36,abajo.a*max(abajo.r,max(abajo.g,abajo.b)));
     half brillo=1.-smoothstep(.14,.36,arriba.a*max(arriba.r,max(arriba.g,arriba.b)));
     tex.rgb*=1.-pintura*sombra*half3(.14,.28,.24);
     tex.rgb+=pintura*brillo*(1.-sombra)*half3(.12,.095,.055);
     // Expresar la apertura en relación con el rostro, sin encoger las monturas.
     float3 izq,der;
     if(q.x<350){izq=float3(211,112,16);der=float3(243,104,12);}
     else if(q.x<745){izq=float3(545,349,18);der=float3(585,329,13);}
     else if(q.x<1100){izq=float3(836,163,18);der=float3(892,176,19);}
     else{izq=float3(1317,292,23);der=float3(1391,274,18);}
     float3 centro=q.x<.5*(izq.x+der.x)?izq:der;
     float2 local=(q-centro.xy)/centro.z;
     bool blanco=tex.b>.45 && tex.g>.53 && tex.r>.56;
     half3 piel=half3(.99,.62,.33);
     half3 linea=half3(.07,.035,.07);
     if(_Cara.z>.5){
        if(dot(local,local)<2.4 && blanco){
            float curva=abs(local.y-(_Cara.z>1.5?.65:-.37)*(local.x*local.x-.4));
            return half4(lerp(linea,piel,smoothstep(.105,.22,curva)),1);
        }
        return half4(tex.rgb,1);
     }
     if(!blanco || dot(local,local)>2.4)return half4(tex.rgb,1);
     // La ilustración de Marleny se refleja en la malla derecha.
     float lado=(q.x<745 || q.x>=1100)?1.:-1.;
     float altura=_Cara.w<.95?.86:.50;
     local.y+=local.x*lado*.15;
     float borde=local.x*local.x+local.y*local.y/(altura*altura);
     half3 parpado=lerp(linea,piel,smoothstep(1.04,1.79,borde));
     // Un solo centro para iris, pupila y reflejo. La mirada se limita al párpado.
     float2 centroIris=centro.xy+float2(lado*.30,-.07)*centro.z;
     float2 d=(q-centroIris-_Cara.xy*.64)/(centro.z*.44*_Cara.w);
     float radio=dot(d,d);
     if(radio<1.3){
        half3 cafe=lerp(half3(.14,.045,.02),half3(.52,.25,.09),smoothstep(0.,.73,d.y));
        half3 tinta=half3(.046,.025,.045);
        cafe=lerp(tinta,cafe,smoothstep(.24,.41,radio)*(1.-smoothstep(.68,.95,radio)));
        float2 luz=d+float2(.32,.40);
        cafe=lerp(cafe,half3(1.,.99,.93),1.-smoothstep(.047,.153,dot(luz,luz)));
        tex.rgb=lerp(cafe,tex.rgb,smoothstep(.79,1.29,radio));
     }
     return half4(lerp(tex.rgb,parpado,smoothstep(.58,1.12,borde)),1);
    }
    int id=int(round(i.col.a*255.));
    float3 p=i.p;
    half3 n=normalize(i.n);
    half3 V=normalize(_WorldSpaceCameraPos-p);
    half3 color=i.col.rgb;
    half key=saturate(dot(n,half3(-.41,.79,-.45)));
    half fill=saturate(dot(n,half3(.72,.42,.51)));
    half3 light=half3(.49,.46,.56)+half3(.65,.56,.44)*key+half3(.18,.18,.22)*fill;
    light+=half3(.43,.24,.04)*saturate(1.-length(p-float3(-2,-0.0,-.7)-float3(0,1.2,0)));
    if(id==5) return half4(1,.94,.65,1);
    if(id==7) return half4(color,1);
    if(id==1 || id==2){
      float2 st=id==1?p.xy:p.xz;
      if(id==2 && abs(p.x)<.51)st=st.yx;
      float g=noise(st*float2(154.,4.)+noise(st*12.)*2.);
      color*=.69+.37*g;
    }
    if(id==3 || id==4){
      float2 st=id==3?float2(p.x,p.z*1.1547):p.xz;
      float g=noise(st*9.)*.5+noise(st*31.)*.31+noise(st*230.)*.19;
      color*=.81+.32*g;
      if(id==3){
        color*=.73+.27*smoothstep(0.,.094,.5-max(abs(st.x),abs(st.y)));
        float2 a=st-_Discos.xy,b=st-_Discos.zw;
        color*=.47+.53*smoothstep(.003,.008,min(dot(a,a),dot(b,b)));
      }
      if(id==4)color*=.68+.32*smoothstep(0.,.35,.9-abs(p.x));
    }
    if(id==6){
      half h=saturate(dot(n,normalize(V+float3(-.4,.8,-.4))));
      color=color*(.7+.43*abs(n.y))+pow(h,18.)*.47;
    }
    if(_Mode>2.5)color*=_Team.rgb;
    half edge=1-smoothstep(.04,.27,abs(dot(n,V)));
    return half4(lerp(color*light,half3(.08,.04,.1),edge*.62),1);
   }
   ENDCG
  }
 }
}
