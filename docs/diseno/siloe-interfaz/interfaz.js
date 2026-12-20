const $=s=>document.querySelector(s);
const names=['Don Efra','La Caleña','El Flaco','El Mono','Don Gilberto','Doña Marleny'];
const themes=['Verbena','Cara a cara','Club Siloé'];
const views=['Inicio','Personajes','Partida','Resultados'];
const letters='ABC';
const icons={
 play:'<path fill="currentColor" stroke="none" d="M5 3Q5 1 7 2L22 11Q23 12 22 13L7 22Q5 23 5 21Z"/>',
 left:'<path d="M15 5l-7 7 7 7"/>',right:'<path d="M9 5l7 7-7 7"/>',
 back:'<path d="M10 5l-7 7 7 7M4 12h17"/>',
 music:'<path d="M8 17V5l12-2v12M8 9l12-2"/><g fill="currentColor"><ellipse cx="5" cy="18" rx="3" ry="2.5"/><ellipse cx="17" cy="16" rx="3" ry="2.5"/></g>',
 pause:'<path d="M8 5v14m8-14v14" stroke-width="5"/>',
 aim:'<circle cx="12" cy="12" r="8"/><path d="M2 12h4m12 0h4M12 2v4m0 12v4"/><circle cx="12" cy="12" r="1" fill="currentColor"/>',
 repeat:'<path d="M3 11a9 9 0 1 1 2.2 7M3 4v7h7"/>',
 check:'<path d="M4 12l5 5L20 6"/>',
 edit:'<path d="M4 16L17 3l4 4L8 20l-5 1zM14 6l4 4"/>',
 home:'<path d="M2 11l10-8 10 8M5 9v11h5v-6h4v6h5V9"/>',
 person:'<circle cx="12" cy="7" r="4"/><path d="M3 21a9 7 0 0 1 18 0z"/>',
 star:'<path fill="currentColor" stroke="none" d="M12 0l3.3 8 8.7 1-6.6 5.8L19.6 24 12 19l-7.6 5 2.2-9.2L0 9l8.7-1z"/>',
 crown:'<path fill="currentColor" d="M4 16L2 6l6 4 4-8 4 8 6-4-2 10zM5 20h14"/>',
 down:'<path d="M5 6l7 7 7-7M5 13l7 7 7-7"/>',
 close:'<path d="M5 5l14 14M19 5L5 19"/>',
 swap:'<path d="M3 7h16l-4-4m6 14H5l4 4"/>',
 volume:'<path d="M2 9h4l6-5v16l-6-5H2zM16 9a4 4 0 010 6M19 6a8 8 0 010 12"/>',
 mute:'<path d="M2 9h4l6-5v16l-6-5H2zM16 9l6 6m0-6l-6 6"/>'
};
const ico=(n,s=22)=>'<svg width="'+s+'" height="'+s+'" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.7" stroke-linejoin="round" stroke-linecap="round" aria-hidden="true">'+icons[n]+'</svg>';
const star=ico('star',15);
const asset=f=>'arte/'+f;
const img=(f,cl='')=>'<img draggable="false" alt="" class="'+cl+'" src="'+asset(f+'.png')+'">';
const action=(a,c,txt,label='')=>'<button data-go="'+a+'" class="'+c+'" '+(label?'aria-label="'+label+'"':'')+'>'+txt+'</button>';
const btn=(a,n,ic='play')=>action(a,'cta',ico(ic,24)+'<span>'+n+'</span>');
const badge=(a,ic,txt)=>action(a,'icon-btn '+a,ico(ic),txt);
const face=i=>'<span class="face f'+i+'">'+img(i<2?'rivales':'retratos')+'</span>';
const sparks=Array.from({length:44},(_,i)=>'<i style="left:'+((i*37+4)%98)+'%;top:'+((i*i*29+7*i+3)%94)+'%;font-size:'+(i%4===0?19:9)+'px">✦</i>').join('');
const flags=()=>'<svg class="flags" viewBox="0 0 390 98" aria-hidden="true"><path d="M-8 -9 Q195 110 398 -9" fill="none" stroke="#1c1324" stroke-width="5"/>'+Array.from({length:19},(_,i)=>{
 const u=(i+.5)/19,x=u*406-8,y=238*u*(1-u)-9;
 return '<g transform="translate('+x+' '+y+') rotate('+((.5-u)*59)+')">'+(i%2?'<path d="M-14 1h28L1 34z" fill="'+['#ffca24','#f4462f','#0fbaa1','#fe9841','#de3757'][i%5]+'" stroke="#200e22" stroke-width="2"/>':'<path d="M0 0v12" stroke="#231120" stroke-width="4"/><circle cy="16" r="6" fill="#fff1a1" style="filter:drop-shadow(0 0 7px #ffbd42)"/>')+'</g>';
}).join('')+'</svg>';
const ribbon=t=>'<div class="ribbon"><div>'+star+t+star+'</div></div>';
const score=[[6,0,9,6,9],[0,3,0,3,3]];
const pts=()=>'<div class="points"><b>30</b><span>–</span><b>9</b></div>';
const data=['Salsa de esquina','Verbena de barrio','Salsa caricaturesca'];
const themeNames=['Esquina','Verbena','Caricatura'];
let screen=0,theme=0,player=0,guide=true,modal='',turn=0,dual=innerWidth>=900;
let track=0,audio,drag=null,review=false;
const rival=()=>player===1?0:1;
const sign=()=>'<div class="sign"><div class="bulbs"></div><small>★ &nbsp; CALI · COLOMBIA &nbsp; ★</small><strong>TEJO</strong><b>SILOÉ</b></div>';
const club=()=>'<div class="club"><div class="clubtop">CLUB DE TEJO</div><b>Siloé</b><svg width="234" height="38" viewBox="0 0 234 38"><path d="M5 33Q68 2 228 7Q111 11 5 33" fill="#f0b762"/></svg><small>★ &nbsp; CALI &nbsp; ★</small></div>';
const scene=(t=0)=>'<div class="deco"><div class="sparks">'+(t===0?sparks:'')+'</div></div>'+(t===0?flags():'');
const heroName=(i,extra='')=>'<div class="heroName '+extra+'">'+names[i]+'</div>';
const duel=()=>'<div class="duel"><div class="half l">'+face(player)+'</div><div class="half r">'+face(rival())+'</div><span class="cut"></span><b class="versus">VS</b><div class="tag first">'+names[player]+'</div><div class="tag second">'+names[rival()]+'</div></div>';
const picker=()=>action('1','who',face(player)+'<span><small>TU PERSONAJE</small><b>'+names[player]+'</b></span>'+ico('swap',23),'Cambiar personaje, '+names[player]);
function inicio(t){
 const music=badge('music','music','Abrir rocola');
 const patio=action('giro','diorama',img(['patio','patio-giro','patio-lado'][(turn+(t===2?1:0))%3]),'Girar la cancha');
 if(t===0)return scene()+music+sign()+patio+'<div class="lugar">'+ribbon('EL PATIO DE SILOÉ')+'</div>'+picker()+btn('2','¡A jugar!')+'<div class="caption">5 RONDAS &nbsp; • &nbsp; CONTRA '+names[rival()]+'</div>';
 if(t===1)return scene(t)+music+'<div class="btitle"><small>★ CALI / COLOMBIA</small><b>TEJO<span>SILOÉ</span></b></div>'+duel()+'<div class="bfooter"><div class="tiny">DUELO LOCAL <i></i> 5 RONDAS</div>'+btn('2','¡Al ruedo!')+action('1','link',ico('swap')+'Cambiar personaje')+'</div>';
 return scene(t)+music+club()+patio+'<div class="table"><div class="engrave">PARTIDA EN SILOÉ</div><div class="pair">'+face(player)+'<b>'+names[player]+'</b><i>vs.</i><b>'+names[rival()]+'</b>'+face(rival())+'</div></div>'+btn('2','Jugar 5 rondas')+action('1','link',ico('person',20)+'Elegir personaje');
}
const change=(d)=>badge(d>0?'next':'prev',d>0?'right':'left',d>0?'Personaje siguiente':'Personaje anterior');
const item=(i,large=false)=>action('p'+i,'piece '+(large?'large ':'')+(i===player?'on':''),face(i)+(large?'<b>'+names[i]+'</b>':'')+(i===player?'<i>'+ico('check',15)+'</i>':''),names[i]+(i===player?', seleccionado':''));
function seleccion(t){
 const head=badge('0','back','Volver al inicio')+'<h2>Elige tu personaje</h2>';
 const roster='<div class="roster">'+names.map((n,i)=>item(i,t===1)).join('')+'</div>';
 if(t===0)return scene()+head+'<div class="medal">'+face(player)+'</div>'+change(-1)+change(1)+ribbon(names[player])+roster+btn('2','Jugar con '+names[player],'check');
 if(t===1)return scene(t)+head+'<div class="bselect">¿QUIÉN<br>SE LE <em>MIDE?</em></div>'+roster+btn('2','Jugar con '+names[player],'play');
 const cards=[-1,1,0].map(d=>{const i=(player+6+d)%6;return '<div class="member card'+d+'"><small>TEJO SILOÉ &nbsp; / &nbsp; '+('0'+(i+1))+'</small>'+face(i)+heroName(i)+'<div>'+star+star+star+'</div></div>'}).join('');
 return scene(2)+head+'<div class="clubpick">La nómina</div>'+cards+change(-1)+change(1)+'<div class="pips">'+names.map((_,i)=>'<i class="'+(i===player?'yes':'')+'"></i>').join('')+'</div>'+btn('2','Jugar con '+names[player],'check');
}
function play(t){
 const board='<div class="hud"><div>'+face(player)+'<b>Tú</b><strong>21</strong></div><div>'+face(rival())+'<b>'+names[rival()]+'</b><strong>6</strong></div><small>'+(t===0?'RONDA ':'')+'5 / 5</small></div>';
 const assist=action('guide','guide',ico('aim',20)+'GUÍA '+(guide?'SÍ':'NO'));
 return img('cancha','court')+board+'<div class="throwZone" data-drag="1"><div class="cue">Tu turno</div><div class="power"><span></span><b>FUERZA</b></div><div class="trajectory"></div>'+img('tejo','disc')+'<div class="instruction">'+ico('down',22)+'Arrastra hacia abajo</div></div>'+badge('pause','pause','Pausar')+assist;
}
function resultado(t){
 const rematch=btn('2','Revancha','repeat')+action('0','link',ico('home',19)+'Volver al patio');
 const stats='<div class="stats"><div><b>2</b> Moñonas</div><div><b>2</b> Embocinadas</div><div><b>1</b> Fuera</div></div>';
 if(t===0)return scene()+img('fiesta','court cloud')+'<div class="celebrate">'+sparks+'</div><div class="win">¡GANASTE!</div><div class="medal">'+face(player)+ico('crown',63)+'</div>'+ribbon(names[player])+pts()+stats+rematch;
 if(t===1)return scene(1)+'<div class="winner">'+face(player)+'</div><div class="bwin"><small>FIN DEL DUELO</small><b>¡GANASTE!</b></div><div class="scoreband">'+face(player)+pts()+face(rival())+'</div>'+stats+rematch;
 return scene(2)+'<div class="stamp">'+ico('crown',31)+'</div><div class="victory">¡Ganaste!</div><div class="paper"><header>CLUB DE TEJO &nbsp; ★ &nbsp; SILOÉ</header><div class="pair">'+face(player)+pts()+face(rival())+'</div><div class="matchNames"><b>'+names[player]+'</b><b>'+names[rival()]+'</b></div><div class="rounds"><b>Ronda</b>'+[1,2,3,4,5].map(n=>'<b>'+n+'</b>').join('')+score.map((p,i)=>'<b>'+(i?'Rival':'Tú')+'</b>'+p.map(n=>'<span>'+n+'</span>').join('')).join('')+'</div><div class="signature">Dos moñonas de lujo</div></div>'+rematch;
}
function sheet(){
 const pausa=modal==='pause';
 return '<div class="veil"><section class="sheet">'+badge('close','close','Cerrar')+'<h3>'+(pausa?'Pausa':'La rocola')+'</h3><p>'+(pausa?'Última ronda · 21 a 6':'Música de Siloé')+'</p>'+data.map((s,i)=>action('song'+i,'song '+(i===track?'on':''),ico(i===track&&audio&&!audio.paused?'pause':'play',15)+s)).join('')+action('close','link',pausa?'Continuar':'Listo')+(pausa?action('0','link','Volver al patio'):'')+'</section></div>';
}
function display(t,s){
 return '<div class="wrap" data-theme="'+t+'"><div class="phone '+letters[t]+' v'+s+' player'+player+'">'+[inicio,seleccion,play,resultado][s](t)+(modal&&t===theme?sheet():'')+'</div></div>';
}
function layout(){
 if(innerWidth<=680&&dual){dual=false;paint();return}
 const compact=innerWidth<=680&&innerHeight<=778&&innerHeight/innerWidth<2.14;
 document.body.classList.toggle('small',compact);
 document.querySelectorAll('main .wrap').forEach(w=>{
   const rect=w.getBoundingClientRect();
   w.firstElementChild.style.transform='translate(-50%,-50%) scale('+Math.min(rect.width/390,rect.height/(compact?660:844))+')';
 });
}
function paint(){
 document.body.classList.toggle('dual',dual);
 $('.apps').innerHTML=themes.map((s,i)=>action('t'+i,i===theme&&!dual?'active':'',letters[i]+'<span> · '+s+'</span>',s)).join('');
 $('nav').innerHTML=views.map((s,i)=>action(i,screen===i?'active':'',s)).join('');
 $('#switcher').innerHTML=views.map((s,i)=>'<option value="'+i+'" '+(screen===i?'selected':'')+'>'+s+'</option>').join('');
 $('.compare').classList.toggle('active',dual);
 $('main').innerHTML=(dual?[0,1,2]:[theme]).map(i=>'<article><button data-go="t'+i+'">'+letters[i]+' · '+themes[i]+'</button>'+display(i,screen)+'</article>').join('');
 $('#tips').textContent=['Prueba el cambio de personaje o entra a la última ronda.','Toca un retrato o usa las flechas.','Tiro de muestra. Arrastra el tejo hacia abajo para ver el cierre.','Marcador de una partida real de cinco rondas.'][screen];
 layout();
}
function go(a,origin){
 if(review)return;
 drag=null;
 const source=origin.closest('.wrap');
 if(source)theme=+source.dataset.theme;
 if(a==='music'||a==='pause'){modal=a;track=audio?track:(screen===0?0:1);}
 else if(a==='close')modal='';
 else if(a.startsWith('song')){
  const i=+a.slice(4),playing=audio&&!audio.paused&&track===i;
  if(audio)audio.pause();
  track=i;
  if(!playing){audio=new Audio(asset(themeNames[i]+'.ogg'));audio.loop=true;audio.volume=.5;audio.play().catch(()=>{});}
 }else if(a==='next'||a==='prev')player=(player+(a==='next'?1:5))%6;
 else if(/^p\d/.test(a))player=+a[1];
 else if(/^t\d/.test(a)){theme=+a[1];dual=false;modal='';}
 else if(a==='giro')turn=(turn+1)%3;
 else if(a==='guide')guide=!guide;
 else if(a==='compare'){dual=!dual;modal='';}
 else if(/^\d$/.test(a)){screen=+a;modal='';}
 paint();
}
document.addEventListener('click',e=>{
 const a=e.target.closest('[data-go]');
 if(a)go(a.dataset.go,a);
});
document.addEventListener('pointerdown',e=>{
 const z=e.target.closest('[data-drag]');
 if(!z||review||drag)return;
 z.setPointerCapture(e.pointerId);
 drag={z,y:e.clientY,x:e.clientX,amount:0};
 z.querySelector('.trajectory').hidden=!guide;
 z.parentElement.classList.add('aiming');
});
document.addEventListener('pointermove',e=>{
 if(!drag)return;
 const h=drag.z.parentElement.getBoundingClientRect().height;
 const d=drag.amount=Math.max(0,Math.min(1,(e.clientY-drag.y)/(.24*h)));
 drag.z.style.setProperty('--f',d);
 drag.z.style.setProperty('--x',Math.max(-45,Math.min(45,(e.clientX-drag.x)*844/h))+'px');
 drag.z.querySelector('.power b').textContent=Math.round(d*100)+' %';
 drag.z.querySelector('.trajectory').hidden=!guide;
 drag.z.style.setProperty('--inclinacion',Math.max(-20,Math.min(20,(drag.x-e.clientX)*260/h))+'deg');
});
function release(e){
 if(!drag)return;
 const {z,amount}=drag;drag=null;
 if(e.type==='pointerup'&&amount>=.12){
   review=true;
   document.querySelectorAll('.phone').forEach(x=>{x.classList.remove('aiming');x.classList.add('finish');x.querySelector('.court').src=asset('fiesta.png');x.querySelector('.cue').textContent='¡MOÑONA!  +9';x.querySelector('.hud strong').textContent=30;});
   setTimeout(()=>{if(screen===2&&!modal){screen=3;paint()}review=false;},1150);
 }else paint();
}
window.addEventListener('pointerup',release);
window.addEventListener('pointercancel',release);
window.addEventListener('resize',layout);
$('.compare').dataset.go='compare';
$('#switcher').onchange=e=>go(e.target.value,e.target);
document.addEventListener('keydown',e=>{
 if(review)return;
 if(e.key==='Escape'){modal='';paint()}
 if(e.key==='Enter'&&screen===2&&!modal&&e.target===document.body)go('3',e.target);
});
document.addEventListener('visibilitychange',()=>{if(document.hidden&&audio)audio.pause()});
paint();
