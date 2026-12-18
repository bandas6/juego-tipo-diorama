// Fichas de animación en coordenadas de la lámina original (1536 x 1024).
const ink='#160e17',skin='#ffa458',warm='#ff9245',shadow='#d86032',paper='#fff4d7';
const path=(d,c=skin,w=5,s=ink)=>'<path d="'+d+'" fill="'+c+'" stroke="'+s+'" stroke-width="'+w+'"/>';
const line=(d,w=3,s=ink)=>path(d,'none',w,s);
const flat=(d,c)=>path(d,c,0,'none');
const group=(t,b)=>'<g transform="'+t+'">'+b+'</g>';
// Retirar desde el puño de la manga, sin tocar la cara, el calzado o el otro brazo.
const corte=flat('M254 163L277 165L291 203L261 216L258 246L211 245L200 201L208 157Z M66 380L106 381Q124 383 141 403L129 429L136 464L151 468L140 493L169 542L152 578L69 579Z M375 524L410 533Q447 541 467 570L480 625L506 664L518 682L495 715L435 729L375 662Z M778 405L826 398L853 453L831 491L848 521L828 548L776 534Z M1121 438L1189 419Q1223 432 1228 489L1219 503L1251 538L1243 589L1196 600L1121 529Z','#ffffff');
// Costuras y tela que asoman al sacar la mano del bolsillo.
const remiendos=flat('M150 418Q144 424 150 448L154 472L147 486L147 513L167 515L185 494L176 450Z','#ffda04')
 +line('M140 415Q140 437 151 464Q135 476 147 489L142 500L148 519M151 465L165 455M147 489L154 483',5)
 +flat('M144 518L171 515L172 556L133 588L128 539Z','#22366d')
 +line('M150 519Q130 521 126 544L129 585M130 580Q162 566 174 534',5)
 +line('M135 537L144 566',2)
 +flat('M448 560L477 571L513 640L529 666L438 663L444 612Z','#fa5900')
 +flat('M442 636L508 621L512 629L443 643Z',paper)
 +path('M444 651L527 662L522 686L436 678Z','#754129',5)
 +flat('M438 673L463 668L515 681L526 698L495 723L446 734L435 710Z','#357cca')
 +line('M452 589Q435 626 443 650Q423 693 438 729M441 716Q487 718 510 683',5)
 +line('M448 652L525 664',5)
 +flat('M827 390L852 397L856 455L830 495L845 521L821 511L812 472L809 422Z','#9bbafa')
 +line('M833 370L811 420M810 473Q807 512 842 524',6)
 +flat('M1179 610L1191 582L1206 562L1228 548L1253 549L1280 573L1231 612L1180 636Z','#00aaa3')
 +line('M1181 609Q1190 568 1228 549Q1239 547 1266 558',6)
 +line('M1245 558L1218 597',3)
 +flat('M1186 424Q1203 414 1224 447L1231 480L1219 493L1206 457Z','#ffda04')
 +line('M1178 429Q1194 416 1217 448',5);
// Las manos se dibujan alrededor de la muñeca, con el pulgar separado.
function mano(x,y,escala,giro,tipo,color){
 let m='';
 if(tipo==='puño'){
    m=path('M-16 8Q-15 2-22-7Q-36-20-29-36Q-36-51-24-57Q-17-62-11-57Q-4-68 6-59Q18-64 22-52Q35-50 30-35Q41-21 25-10L15 6',color,4.8)
      +flat('M-27-36Q-21-16 6-16L20-10L13 5L-15 7L-21-8Z',shadow)
      +path('M26-38Q16-48-1-38Q-8-29 1-26L12-26Q0-20 0-12Q12-25 27-19',color,4)
      +line('M-12-56L-10-41Q-18-34-27-39M6-57L7-47M-10-41Q-6-38-2-40M21-51L19-45',3.1)
      +line('M-25-50Q-24-53-20-53M-3-55L0-55',3,'#ffd19b');
 }else if(tipo==='bien'){
    m=path('M-19 5L-23-12Q-36-28-19-49Q-9-60-11-76Q-10-87 0-83Q15-78 6-53L25-55Q37-53 32-42Q42-35 34-26Q39-16 29-12Q30-3 17-2L13 8',color,5)
      +line('M32-42L10-40Q0-39 4-48L6-53M34-26L10-26Q-1-30 9-39M29-12L8-13Q-1-20 8-26M6-40Q-8-38-7-23',3.8)
      +line('M-4-77Q2-77 1-70',3,'#ffdbac');
 }else{
    m=path('M-16 8Q-16-6-23-14L-39-36Q-45-49-34-49Q-29-48-20-37L-28-65Q-32-79-20-78Q-14-78-8-52L-12-85Q-12-96-2-94Q5-93 6-55L8-82Q9-94 19-89Q24-86 19-48L27-68Q32-79 39-71Q43-68 31-36Q30-17 15-5L15 8',color,4.5)
      +flat('M-20-26Q0-8 22-25L13-5V6H-14Z',shadow)
      +line('M-20-37Q-1-33 3-19M-6-40Q5-44 17-38',3);
 }
 return group('translate('+x+' '+y+') rotate('+giro+') scale('+escala+')',m);
}
function brazo(d,tono){return path(d,tono,6)}
function flaco(f){
 const a=f===0
 ?brazo('M106 382L72 418L65 306L40 306L39 445Q41 470 62 463L138 403Q123 384 106 382Z',warm)
   +flat('M43 331L52 339L55 443L47 453Z',shadow)+line('M73 418L67 433M110 391L124 401',3)
   +mano(52,309,.80,6,'puño',warm)
 :f===1
 ?brazo('M106 381L78 439Q77 453 91 460Q108 465 115 451L193 289L169 275L116 384Z',warm)
   +mano(178,281,.84,19,'palma',warm)
 :brazo('M107 381L77 452Q72 472 95 474L202 404L190 381L119 414L137 401Z',warm)
   +mano(197,398,.87,39,'puño',warm);
 return a+line('M106 381Q126 386 138 402',5);
}
function mono(f){
 const a=f===0
 ?brazo('M407 533Q366 582 391 615Q418 651 459 625L556 534L526 493L450 549Q428 532 408 533Z',skin)
   +flat('M392 581Q401 624 440 614L547 526L447 627Q383 647 392 581', '#ee7940')
   +mano(537,516,1.13,16,'puño',skin)
 :f===1
 ?brazo('M408 533Q373 571 398 612Q421 640 455 605L499 457L451 446L419 538Z',skin)
   +mano(476,456,1.02,17,'palma',skin)
 :brazo('M405 533Q364 587 404 621Q422 639 455 617L570 549L549 507L454 555Z',skin)
   +mano(554,527,.99,58,'palma',skin);
 return a+line('M426 585L427 585M411 578L411 578M414 593L414 593',6,'#d44d2e');
}
function gilberto(f){
 const a=f===0
 ?brazo('M821 393L790 462Q790 508 847 506L935 443L903 399L851 426L846 402', '#9bbafa')
    +flat('M798 462Q811 504 850 489L910 443L842 501Q794 503 798 462','#5571bb')
    +mano(921,414,.97,14,'bien',skin)
    +path('M888 410L912 394L942 433L919 451Z','#bdd8ff',5)
 :f===1
 ?brazo('M811 402L795 451Q793 486 829 477L857 306L818 300L805 406Z','#9bbafa')
    +mano(839,306,.94,-1,'palma',skin)
    +path('M814 296L863 299L856 333L810 327Z','#bdd8ff')
 :brazo('M813 408L790 455Q789 486 832 488L887 350L849 330L829 382Z','#9bbafa')
    +mano(866,340,.86,13,'puño',skin)
    +path('M844 325L892 343L877 369L834 353Z','#bdd8ff');
 return a;
}
function marleny(f){
 const a=f===0
 ?brazo('M1187 427L1169 451L1167 360L1139 361Q1118 458 1139 496Q1178 531 1229 489Q1222 434 1187 427Z',warm)
    +flat('M1139 382Q1123 502 1164 499L1150 460L1147 385Z',shadow)
    +mano(1155,363,.93,-5,'puño',warm)
    +line('M1169 451L1172 467',4)
 :f===1
 ?brazo('M1189 426Q1126 459 1148 504Q1176 538 1220 503L1317 463L1303 422L1194 450Z',warm)
    +mano(1301,444,1.03,48,'palma',warm)
 :brazo('M1188 425Q1120 480 1167 516Q1198 532 1220 498L1269 416L1235 380L1197 427Z',warm)
    +mano(1250,401,1.05,24,'puño',warm);
 return a;
}
function brazos(i){return flaco(i)+mono(i)+gilberto(i)+marleny(i)}

const cara=(d,c)=>flat(d,c);
function boca(x,y,sx,sy,a,tipo){
 let b;
 if(tipo===0)b=path('M-33-16Q-6-4 32-19Q28 21 1 24Q-17 25-33-16Z','#310e18',4)
   +flat('M-28-12Q-1-4 28-15L24-4Q-2 6-23-2Z',paper)
   +line('M-10-9L-9 1M8-10L9 0',1.6)
   +flat('M-11 15Q-1 5 15 15Q2 26-11 15Z','#ff6963')
   +line('M-37-12Q-36-18-29-20M28-22L35-17',3);
 if(tipo===1)b=path('M-18-6C-17-36 21-30 20-1C21 31-23 34-18-6Z','#311322',4)
   +flat('M-11 11Q0 2 12 12Q4 25-11 11Z','#ff8576')
   +flat('M-13-12Q-5-28 10-17L10-10L-11-7Z',paper)
   +line('M-9 29Q-1 32 6 28',2.7);
 if(tipo===2)b=path('M-29 10Q-4-23 27-3L31 10Q5-2-24 16Z',paper,4)
   +line('M-13 0L-10 9M6-8L7 5M21-5L22 5M-30 8L-33 16M-7 21Q-3 16 7 18',2.4);
 return group('translate('+x+' '+y+') rotate('+a+') scale('+sx+' '+sy+')',b);
}
function rostros(i){
 const flaco=flat('M192 150Q199 146 216 152Q251 168 272 164L266 194L251 233L244 253L210 245L198 186Z',skin)
   +path('M196 153Q201 216 222 235Q243 254 254 235L258 203Q273 201 275 165Q254 166 224 155',skin,3.6)
   +line('M194 158Q195 144 207 147',3.2)
   +(i===0?path('M199 152Q227 173 274 167L270 192L258 195Q248 239 225 223Q212 214 199 152Z','#2b0b14',4)
     +flat('M205 160Q239 174 271 171L268 190Q221 195 210 178Z',paper)
     +line('M223 167L222 184M239 173L239 191M258 171L258 191',2.5)
     +flat('M219 206Q227 196 245 216Q232 233 219 206Z','#ff7161')
   :i===1?boca(234,193,.85,1.18,10,1)
   :line('M212 199Q220 174 253 183M227 207Q234 201 243 207',5));
 const mono=i===1?path('M481 297Q442 321 463 336Q480 345 481 297Z','#81d5ff',3)
    +line('M470 317L466 324',3,'#fff')
   :cara('M555 376L591 369L622 365L637 384L623 417L601 432L565 418Z','#ffab72')
   +boca(596,397,1.06,1.05,-23,i);
 const don=i===0?line('M935 223Q942 217 947 219M933 229L941 228',2.8)
   :cara('M858 245L899 227L906 253L887 277L865 280Z',skin)
   +(i===1?boca(883,260,.60,.74,-16,1):line('M866 265Q879 249 896 256M876 269L885 265',3.6))
   +path('M834 230Q868 195 901 227L905 236L897 232Q894 243 882 239Q868 251 863 244Q851 255 850 245Q840 251 835 240','#ac9e98',3)
   +line('M854 232L852 239M875 226L882 238M870 232L871 241',2,'#67606a');
 const flor=cara('M1325 326L1362 313L1404 304L1407 332L1390 365L1344 368L1324 344Z',warm)
   +(i===0?path('M1326 323Q1364 339 1401 308Q1406 364 1364 361Q1344 359 1326 323Z','#3e131c',4)
    +flat('M1356 354Q1372 336 1387 351Q1372 366 1356 354Z','#fc7166')
    +path('M1350 328L1384 319L1392 337Q1373 345 1359 345Z',paper,3.5)+line('M1368 325L1375 342',2.5)
    :i===1?boca(1372,339,1.17,1.09,-13,1)
    :path('M1332 352Q1342 322 1396 322Q1391 318 1399 323Q1379 323 1372 343L1356 339Q1345 336 1332 352Z',paper,4)
    +line('M1358 338L1364 326',3));
 return flaco+mono+don+flor;
}
module.exports=['Fiesta','Asombro','Lamento'].flatMap((n,i)=>[[n+' brazos',brazos(i)],[n+' caras',rostros(i)]]).concat([['Costuras',remiendos],['Recorte',corte]]);
