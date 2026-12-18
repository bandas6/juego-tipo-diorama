// Ilustraciones originales de la maqueta. Coordenadas escénicas, sin geolocalización.
const tinta='#251431', crema='#fff2c8', oro='#ffca32';
const vec=(n,f)=>Array.from({length:n},(_,i)=>f(i)).join('');
const svg=(w,h,s)=>`<svg viewBox="0 0 ${w} ${h}" aria-hidden="true" xmlns="http://www.w3.org/2000/svg">${s}</svg>`;
const grupo=(x,y,k,s)=>`<g transform="translate(${x} ${y}) scale(${k})">${s}</g>`;
const trazo=(d,c,w=1)=>`<path d="${d}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round"/>`;
const forma=(d,c,w=1.5,b=tinta)=>`<path d="${d}" fill="${c}" stroke="${b}" stroke-width="${w}" stroke-linejoin="round"/>`;
const bola=(x,y,r,c,w=0)=>`<circle cx="${x}" cy="${y}" r="${r}" fill="${c}" stroke="${tinta}" stroke-width="${w}"/>`;
const caja=(x,y,w,h,c,r=0,b=0)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${r}" fill="${c}" stroke="${tinta}" stroke-width="${b}"/>`;
function azar(semilla){let x=semilla;return ()=>((x=Math.imul(x,1664525)+1013904223>>>0)/4294967296)}
function cielo(h,id,tono=0){
 const rand=azar(725);
 const pal=[['#1d1648','#5741a0','#fc7366'],['#381951','#b54286','#ffa359'],['#15245a','#205592','#2cd6bb']][tono];
 let s=`<defs><linearGradient id="n${id}" x2="0" y2="1"><stop stop-color="${pal[0]}"/><stop offset=".63" stop-color="${pal[1]}"/><stop offset="1" stop-color="${pal[2]}"/></linearGradient></defs>`+caja(0,0,390,h,'url(#n'+id+')');
 s+=vec(60,i=>bola(rand()*390,rand()*h*.76,rand()*1.2+.2,i%3?crema:oro));
 s+=grupo(316,h*.49,.89,bola(0,0,39,'#ffae4926')+bola(0,0,31,'#ffa64638')+bola(0,0,24,'#ffdd78')+bola(-3,-2,21,'#ffe995')+bola(-9,11,5,'#ffd279')+bola(12,-7,3,'#ffd279'));
 return s+grupo(0,h-108,1,forma('M-10 94 Q20 46 56 63 Q120 12 180 65 Q209 36 258 65 Q312 20 400 47 V128H-10Z','#57316e',0)+
 forma('M-10 59 Q40 27 103 48 T238 89 Q306 40 407 63V127H-8Z','#332450',0)+
 vec(3,i=>grupo(44+i*18,40,1,trazo('M0 1V-'+(i==1?28:19)+' M-6 -13H6','#fedeac',3)))+
 vec(104,i=>caja(rand()*390,71+rand()*34,1+rand()*4,1+rand()*2,i%4?'#ffc45e':'#ff8360')));
}
function palma(x,y,k){
 return grupo(x,y,k,forma('M-4 0 Q5 -18 0 -39 L4 -39 Q9 -16 3 0Z','#995238',1.8)+
 ['M1 -37Q-18 -48 -24 -27Q-10 -34 1 -34Z','M1 -36Q16 -50 25 -30L11 -36L12 -33Z','M2 -36Q-4 -58 -20 -50L-8 -43L-12 -43Z','M2 -37Q10 -58 23 -49Q8 -45 7 -36Z','M1 -36Q-18 -34 -12 -18Q-7 -29 4 -34Z','M2 -37Q21 -35 17 -18Q13 -24 2 -33Z'].map((d,i)=>forma(d,['#20866a','#1c9e70','#6aca61','#97df5b','#45ac55','#4bb749'][i])).join('')+bola(2,-36,3,oro,1))
}
function arbol(x,y,k,flor=false){
 return grupo(x,y,k,caja(-2,-19,5,20,'#9e4839',1,1.5)+bola(2,-18,12,flor?'#a12c67':'#095963',1.5)+bola(-6,-22,10,flor?'#dd397a':'#14856a',1.5)+bola(1,-29,9,flor?'#ff73ac':'#6ec762',1.5)+bola(9,-23,7,flor?'#ed488b':'#1da471',1.5)+bola(-4,-31,3,flor?'#ffc7c1':'#badf57'));
}
const fachadas=['#ee6647','#e89c55','#9371be','#57b49e','#e45777','#f2cd7a','#4b80ba'];
function casa(x,y,k,i,pisos=1){
 let h=14*pisos,t=fachadas[i%7];
 return grupo(x,y,k,forma(`M-17 -${h+7}l20 7 14 -7v${h}l-14 7 -20 -7Z`,t)+forma(`M3 0v-${h}l14 -7v${h}Z`,'#40235088',1)+
 vec(pisos,j=>grupo(0,-14*j,1,forma('M-13 -15l5 2v6l-5 -2ZM-5 -12l5 2v6l-5 -2Z',j%2?'#ffb253':'#ffed98',1.1)+forma('M7 -9l6 -3v6l-6 3Z',i%2?'#352545':'#ffb856',1)))+
 grupo(0,-h,1,forma('M-20 -7L-4 -15 20 -8 3 1Z',i%2?'#ed653f':'#bb4a52')+trazo('M-16 -7L3 -1 17 -8','#ff9760',1.6)));
}
function iglesia(x,y,k){
 return grupo(x,y,k,forma('M-60 -6L-40 -20H22L55 -10V-1L-58 1Z','#98454a')+
 forma('M-53 -35L-18 -50L37 -32V-6L-53 -7Z','#d5774e',2)+forma('M-60 -33L-28 -55L14 -55L35 -29L-2 -29Z','#ef6740',2)+
 vec(8,i=>trazo(`M${-27+i*5} -54l-21 21`,'#af3941',1.2))+
 forma('M-8 -5V-31L17 -51 42 -32V-5Z','#ffdeb0',2)+
 forma('M-9 -35V-52H-3V-66H5V-52H10V-39Z','#ffc77c',1.7)+
 forma('M-2 -53v-5q3 -6 6 0v5Z',tinta,0)+trazo('M1 -67v-9m-4 3h8',crema,2)+
 forma('M10 -5v-13q7 -14 14 0v13Z','#702f46',2)+bola(17,-33,4,oro,1.5)+trazo('M-11 -30L17 -52 45 -30','#9c3439',4)+trazo('M-9 -31L17 -52 44 -31','#ff9054',2)+trazo('M-4 -4H40M-8 0H45',crema,3));
}
function mercado(x,y,k){
 return grupo(x,y,k,caja(-56,-35,112,34,'#ee9956',2,2)+caja(-51,-30,102,27,'#45233d',2,2)+
 vec(4,i=>caja(-54+i*34,-32,4,30,'#ffbd72',0,1))+
 forma('M-62 -33L-50 -52H49L62 -33Z','#ff6147',2)+
 vec(6,i=>forma(`M${-47+i*17} -51h8l${-8+i*3} 18h-10Z`,crema,0))+
 vec(12,i=>forma(`M${-60+i*10} -33h10v4q-5 7 -10 0Z`,i%2?crema:'#f64d3c',1))+
 vec(3,i=>grupo(-35+i*35,0,1,vec(9,j=>bola(-9+j%3*8,-8-Math.floor(j/3)*5,4,['#ffb313','#99cd36','#ef4243'][(i+j%2)%3],.7))+caja(-13,-8,28,8,'#ba523c',1,1)))+
 caja(-30,-62,60,15,'#057867',3,2)+'<text x="0" y="-51" font-size="10" text-anchor="middle" fill="#fff2c8" font-family="Bungee">LA PLAZA</text>');
}
function feria(x,y,k){
 return grupo(x,y,k,trazo('M0 0Q86 36 180 -2',tinta,2)+vec(15,i=>{
 const u=(i+.5)/15,yy=72*u*(1-u)-2*u*u;
 return grupo(180*u,yy,1,i%2?forma('M-6 0H6L0 12Z',['#ffcd22','#16b9ad','#f9513c','#fdba29'][i%4]):bola(0,4,6,'#fff5ae32')+bola(0,4,2.9,'#fff29b',.8))
 }));
}
function ciudad(){
 const rand=azar(303),ruta='M107 462C139 395 248 435 251 336S71 329 109 203';
 let s=caja(0,0,390,580,'#221839')+cielo(191,'mapa')+forma('M-12 165Q105 120 208 175T420 151V590H-20Z','#29203f',0);
 // Lomas, manzanas, río y puentes.
 for(let j=0;j<10;j++)for(let i=0;i<10;i++){
 const x=44*i+(j%2?18:-4),y=179+j*43;
 s+=forma(`M${x-24} ${y}l23 -12 23 12 -23 11Z`,'#403259',1.5,'#241932');
 if(rand()<.78)s+=casa(x,y,.64+rand()*.45,Math.floor(rand()*7),rand()<.44?2:1);
 else s+=arbol(x,y,.77);
 }
 const rio='M300 143C235 188 454 211 333 274S-63 300 55 393S385 377 329 595';
 s+=caja(0,140,390,445,'#28164b71')+trazo(rio,'#191733',38)+trazo(rio,'#4370a3',30)+trazo(rio,'#1c5385',23)+
 `<path d="${rio}" stroke="#6ab9c4" fill="none" stroke-width="2" stroke-dasharray="13 23 4 18"/>`;
 for(const [x,y,a] of [[204,309,-9],[332,466,51],[313,191,-60]])s+=`<g transform="translate(${x} ${y}) rotate(${a})">${caja(-11,-25,22,50,'#bc6854',3,2)+vec(6,i=>trazo(`M-9 ${i*8-20}H8`,'#ffd091',2))}</g>`;
 s+=trazo(ruta,'#2d193b',21)+trazo(ruta,'#84605f',13)+`<path d="${ruta}" stroke="#ffda55" fill="none" stroke-width="5" stroke-linecap="round" stroke-dasharray="2 12"/>`;
 function base(x,y,k,c){
 return grupo(x,y,k,forma('M-90 -10L-13 -42 88 -16V5L12 36 -90 7Z','#8b4153',2.5)+forma('M-90 -10L-13 -42 88 -16 11 19Z',c,2.5)+trazo('M-85 -6L11 22 84 -11','#ffb34c',3));
 }
 s+=base(101,209,1,'#ad7358')+arbol(35,204,1.05,true)+iglesia(106,205,1.01)+arbol(161,212,.86,true)+arbol(49,218,.64)+
 base(278,328,1.06,'#bf6049')+palma(343,314,1.16)+mercado(274,324,1.04)+arbol(204,335,.77)+
 base(105,475,1.2,'#38835b')+casa(38,454,1.14,0,3)+casa(82,435,.94,5,2)+casa(115,433,1.05,3,3)+palma(158,454,1.2)+feria(10,404,.82)+
 base(307,512,.86,'#107f71')+arbol(365,513,.97,true);
 return svg(390,580,s);
}
function club(s){
 return svg(160,120,arbol(36,77,1.15)+palma(128,85,1.2)+
 caja(39,54,78,44,'#1baf9b',3,2.8)+caja(48,68,30,26,tinta,1)+caja(88,69,21,26,'#582439',1,2)+
 caja(52,72,21,10,'#ffcc45',1)+caja(42,81,39,6,'#f9b24d',1,2)+
 forma('M25 55L41 32H112L129 55Z','#ed5437',2.5)+
 vec(5,i=>forma('M'+(46+i*14)+' 33h7l'+(-13+i*6)+' 22h-10Z',crema,0))+
 caja(51,17,51,24,'#ffca2a',4,2.7)+forma('M67 23l5 4 4 -6 4 6 6 -4 -3 11H69Z','#792b40')+
 trazo('M31 98h93','#f1bd73',4)+
 (s.items[2]?arbol(124,107,1.1,true):'')+(s.items[1]?mercado(33,102,.44):'')+
 (s.items[0]?feria(26,56,.57):''))
}
