// Bocetos vectoriales de dos rivales propuestos. Un iris por ojo.
function ojo(x,y,r){
 return grupo(x,y,r,forma('M-12 0C-10 -17 9 -17 11 -3Q14 13 1 13Q-12 13 -12 0Z','#fff9e9',2.7)+
 bola(-3,2,6,'#a9491f',2)+bola(-4,2,4.3,tinta)+bola(-6,0,1.8,'#fff',0))
}
function retrato(id){
 const sombra='#753047',piel=id===1?'#bd582e':'#ff9459',luz=id===1?'#e57b38':'#ffbd73';
 const cara=forma('M44 52Q34 91 58 111L57 130 92 134L91 110Q128 98 117 56Q115 32 77 31Q52 30 44 52Z',piel,3.8)+
 forma('M48 56Q42 88 65 102Q96 116 111 70Q110 37 78 39Q61 41 48 56Z',luz,0)+
 forma('M102 76C119 50 133 84 105 91',piel,3)+trazo('M110 78q7 -7 5 2',sombra,2.7);
 const sonrisa=forma('M56 85Q76 96 98 78Q99 107 75 104Q63 104 56 85Z',tinta,2.5)+
 forma('M60 87Q80 95 95 81L92 88Q76 97 63 92Z',crema,.5)+forma('M73 102Q79 94 89 98Q82 104 73 102Z','#ef5158',.6);
 const nariz=forma('M64 72C57 76 48 82 58 85Q66 89 76 80',piel,2.6)+trazo('M57 81l4 -2',luz,2.2);
 let s;
 if(id==1){
 s=forma('M11 151Q17 114 61 113L90 113Q131 116 141 151Z','#009c89',4)+cara+
 forma('M44 113L57 112Q73 132 93 111L112 119L95 130L102 153H45V131L30 121Z','#028e8b',3)+
 forma('M36 116L44 113L55 136H93L103 114L111 117L102 153H47Z','#ffbb23',2.6)+
 trazo('M56 130L46 118M101 120L94 132','#fff3a4',2.5)+
 forma('M40 64Q24 60 33 43C23 23 60 12 80 21Q96 9 116 34Q131 43 118 65L107 73L97 53Q81 62 67 46Z',tinta,4)+
 forma('M32 47C18 22 46 9 78 8Q111 4 120 37L119 49Q78 36 32 47Z','#058e89',3.7)+
 forma('M45 40Q43 17 69 12Q86 12 91 38Z','#ffe490',2.3)+bola(66,27,7,'#ef6341',1.8)+trazo('M66 21l6 -5','#197154',3)+
 forma('M94 42C66 27 7 41 7 52Q16 65 57 52L99 48Z','#e94b2e',3.3)+trazo('M12 51Q27 43 57 43','#ff9761',3)+
 ojo(51,65,.82)+ojo(81,64,.95)+trazo('M42 55Q50 50 57 56M70 51Q83 43 92 54',tinta,4.2)+
 sonrisa+forma('M66 80Q79 69 92 79L100 76Q96 96 72 86L66 83Q53 94 41 82L48 83Q53 75 66 80Z',tinta,2)+nariz;
 }else{
 s=vec(12,i=>bola(82+49*Math.cos(i*.524),69+49*Math.sin(i*.524),19+i%3*3,'#391b42',3))+
 forma('M10 151Q16 120 61 112L90 114Q133 114 140 151Z','#d93267',4)+cara+
 forma('M25 59Q17 5 74 11Q136 0 134 59L106 75L95 36Q75 50 68 36Q53 50 25 59Z','#3c1838',3)+
 forma('M23 48Q33 -3 99 10L116 4L111 15Q147 27 123 52C99 34 66 26 23 48Z','#ff4267',3.4)+
 trazo('M38 27Q53 15 78 16','#ffac82',4)+
 forma('M37 43Q79 24 121 50L119 62Q80 36 37 54Z','#138484',2.3)+
 ojo(50,66,.9)+ojo(79,63,1)+trazo('M38 62l-6 -4M40 59l-3 -6M90 58l6 -7M90 62l8 -3',tinta,2.6)+trazo('M42 52Q49 48 57 51M68 49Q81 39 88 46',tinta,3.5)+
 sonrisa+nariz+bola(114,92,9,oro,2.5)+bola(114,92,4.5,'#461e40',1.5)+
 forma('M47 115Q73 137 99 112L112 119Q90 149 40 124Z','#0e9086',3)+trazo('M56 123l8 4M79 129l11 -3',oro,3)+
 vec(4,i=>bola(38+i*23,136+i%2*8,3+i%2*2,['#ffdf4b','#169b92',crema,'#702766'][i]));
 }
 return svg(150,150,s);
}
function cartel(z){
 const r=azar(625+z);
 let s=cielo(151,'b'+z,[0,1,2][z])+caja(0,148,390,53,'#231632');
 if(z===0){
  s+=vec(15,i=>casa(15+i%6*43,114+Math.floor(i/6)*23,.95,i,Math.round(1+2*r())))+palma(34,161,1.63)+feria(126,39,1.55);
 }else if(z===1){
  s+=palma(195,132,1.64)+mercado(276,143,1.42)+arbol(349,152,1.36)+feria(75,40,1.18)
 }else{
  s+=arbol(184,137,1.5,true)+iglesia(266,144,1.44)+palma(363,140,1.8)+arbol(204,154,.84,true)
 }
 return svg(390,195,s)
}
function premio(z){
 return svg(116,94,z===0?grupo(8,7,1,trazo('M4 72V5M94 72V5','#a8593c',6)+feria(3,6,.52)+feria(3,25,.52)+arbol(15,77,.8)+arbol(82,79,.74)):z===1?mercado(58,78,.89):arbol(57,85,1.98,true)+arbol(31,85,.92,true));
}
