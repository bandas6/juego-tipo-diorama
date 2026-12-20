const zonas=[
 {nombre:'Siloé',sede:'El Patio',jefe:'Don Gilberto',estilo:'El calculador',regalo:'Luces de verbena',regla:'Busca ganar por cercanía. Si ya quemaste una mecha, cambia de plan y va por el bocín.',ambiente:'Noche en la loma, tienda y banderines. Se conserva el torneo actual de cinco duelos.'},
 {nombre:'Alameda',sede:'La plaza',jefe:'Lucho',estilo:'El de los jugos',regalo:'Puesto de frutas',regla:'Alterna las mechas de los costados. Cuando se queda atrás, cambia de lado y arriesga por el centro.',ambiente:'Una cancha cubierta junto a la plaza, con toldos de rayas, fruta y percusión de mercado.'},
 {nombre:'San Antonio',sede:'El mirador',jefe:'Vicky',estilo:'La muralista',regalo:'Árbol de flores',regla:'Apunta al borde interior de la mecha. Si el bocín ya está ocupado, elige el papel más despejado.',ambiente:'Un patio en la colina, con tejas, faroles, flores y un mural que toma color al ganar.'}
];
const opciones=['Cali en miniatura','Ruta de duelos','Mi cuadra'];
const descripcion=['Elige una zona. Las copas iluminan la ciudad y dan piezas para tu patio.','Toca un cartel. Cada zona tiene un escenario, un rival local y su propia copa.','Prueba los premios de la ruta. Tu patio cambia y desde ahí sales al próximo duelo.'];
const recursos='../siloe-interfaz/arte/',juego='../../../prototipo/SiloeUnity/Assets/Resources/Verbena/';
const iconos={
 casa:'M3 11L12 3l9 8M5 10v11h5v-7h4v7h5V10',
 copa:'M6 3h12v6c0 9-12 9-12 0ZM6 5H2q0 8 6 7M18 5h4q0 8-6 7M12 16v4m-5 1h10',
 llave:'M6 10V7a6 6 0 0 1 12 0v3M4 10h16v11H4Zm8 4v3',
 volver:'M19 12H4m7 -7 -7 7 7 7',
 mapa:'M2 5l7 -2 6 3 7 -2v15l-7 2 -6 -3 -7 2ZM9 3v15M15 6v15',
 izq:'M16 4l-8 8 8 8',der:'M8 4l8 8 -8 8',listo:'M3 12l6 6L21 6',
 sol:'M12 1v3m0 16v3M1 12h3m16 0h3M4 4l2 2m12 12 2 2M4 20l2 -2M18 6l2 -2M17 12a5 5 0 1 1-10 0 5 5 0 1 1 10 0',
 editar:'M4 16L17 3l4 4L8 20l-5 1Zm10 -10 4 4'
};
function ico(n){return `<svg viewBox="0 0 24 24" aria-hidden="true"><path d="${iconos[n]}" stroke="currentColor" fill="none" stroke-width="2.5" stroke-linejoin="round" stroke-linecap="round"/></svg>`}
const med=i=>`<img alt="" src="${juego}medalla${i}.png">`;
const cara=z=>z===0?med(4):`<span class="retrato r${z}">${retrato(z)}</span>`;
const imagen=n=>`<img alt="" src="${recursos}${n}.png">`;
const botones=(evento,contenido,clase='',nombre='')=>`<button type="button" class="${clase}" data-go="${evento}" ${nombre?'aria-label="'+nombre+'"':''}>${contenido}</button>`;
const liga=`<span class="ficha">${med(2)} El Flaco</span>`;
const etapa=(s,i)=>s.ganadas>i?'Copa ganada':s.ganadas===i?(i?'En juego · 0 / 3':'En juego · 1 / 5'):'Zona 0'+(i+1);
const insignia=(s,i)=>s.ganadas>i?'listo':s.ganadas===i?'copa':'llave';
const rivales=[[3,4,5,1,0],[5,3,'Lucho'],[1,0,'Vicky']];
const nombres=['Don Efra','La Caleña','El Flaco','El Mono','Don Gilberto','Doña Marleny'];
function fila(s,z){
 return '<div class="fila">'+rivales[z].map((i,k)=>{
   const nombre=typeof i==='number'?nombres[i]:i;
   return '<span class="'+(s.ganadas>z||(!z&&!k)?'hecho':'')+'" role="img" aria-label="'+nombre+'" title="'+nombre+'">'+(typeof i==='number'?med(i):cara(z))+'</span>';
 }).join('')+'</div>'
}
const nivel=['5 duelos · Iniciación','3 duelos · Intermedio','3 duelos · Avanzado'];
function cabecera(s,titulo){
 const mapa=s.pagina=='mapa';
 return `<div class="top">${mapa?liga:botones('volver',ico('volver'),'round','Volver')}<b>${titulo}</b>${botones(mapa?'patio':'mapa',ico(mapa?'casa':'mapa'),'round',mapa?'Mi patio':'Ver ciudad')}</div>`;
}
function plano(s){
 return `<div class="mapa">${ciudad()}<div class="logo">Cali<small>Duelo de barrios</small></div>
 ${[0,1,2].map(i=>botones('zona'+i,`${(s.ganadas>i?'<span class="halo"></span>':'')+(i===0?imagen('patio'):'')}<b>${ico(insignia(s,i))}${zonas[i].nombre}</b>`,'barrio b'+i+(s.z===i?' activa':''),'Explorar '+zonas[i].nombre)).join('')}
 ${botones('patio',club(s)+'<b>'+ico('casa')+'Mi patio</b>','barrio casa','Ver mi patio')}</div>
 ${cabecera(s,'')}${duelo(s)}`
}
function duelo(s){
 const z=s.z,u=zonas[z];
 return `<div class="duelo"><div class="adversario">${cara(z)}<div><small>${z||s.ganadas?etapa(s,z):'Siloé · Duelo 2 de 5'}</small><h3>${u.jefe}</h3><p>${z||s.ganadas?nivel[z]:'Ronda 3 · Empate 6 a 6'}</p></div></div>
 ${botones('detalle',s.ganadas>z?'Ver mi premio':z?'Conocer '+u.nombre:'Seguir el duelo','cta')}
 ${botones('patio',ico('casa')+' Mi patio','link')}${botones('ruta',ico('mapa')+' Ver ruta','link')}</div>`
}
function ruta(s){
 return `<div class="ruta">${cabecera(s,'La gira de Cali')}
 <div class="episodios">${zonas.map((u,i)=>botones('zona'+i,`${cartel(i)}<span class="personaje">${i===0?imagen('grada-2'):retrato(i)}</span><span class="texto"><small>${etapa(s,i)}</small><b>${u.nombre}</b><em>${u.jefe}</em></span><i>${ico(s.ganadas===i?'der':insignia(s,i))}</i>`,'episodio e'+i+(s.z===i?' activa':''))).join('')}</div>
 <div class="pie"><small>${s.z>s.ganadas?'Gana la copa de '+zonas[s.z-1].nombre:s.z||s.ganadas?nivel[s.z]:'Duelo 2 · Ronda 3 · 6 a 6'}</small>
 ${botones('detalle',s.z||s.ganadas?'Ver '+zonas[s.z].nombre:'Duelo con Gilberto','cta')}
 ${botones('patio',ico('casa')+'Mi patio','link')}</div></div>`
}
function patio(s){
 const nombre=['El parche','El rincón','La terraza'][s.nombre];
 return `<div class="patio"><div class="cielo">${svg(390,326,cielo(326,'club'+s.i,1))}</div>${cabecera(s,'Mi patio')}
 <div class="rotulo">${botones('nombre',nombre+ico('editar'),'nombre','Cambiar nombre del patio')}<small>Siloé · Cali</small></div>
 <div class="terreno">${imagen(['patio','patio-giro','patio-lado'][s.giro])}
 ${s.items.map((v,i)=>v?`<div class="objeto obj${i}">${i===0?svg(350,62,feria(2,4,1.9)):premio(i)}</div>`:'').join('')}</div>
 <div class="girar">${botones('izq',ico('izq'),'round','Girar a la izquierda')}<small>Vista ${s.giro+1} / 3</small>${botones('der',ico('der'),'round','Girar a la derecha')}</div>
 <div class="piezas"><h4>Recuerdos de la gira</h4><small>${s.frase||(s.ganadas===3?'¡Tres copas! Completaste la gira':s.ganadas?'Ganaste en '+zonas[s.ganadas-1].nombre+' · Sigue '+zonas[s.ganadas].nombre:'Toca para probar o quitar una pieza')}</small>
 <div class="taller">${zonas.map((u,i)=>botones('pieza'+i,premio(i)+'<b>'+u.nombre+'</b>'+(s.items[i]?'<i>'+ico('listo')+'</i>':''),'pieza'+(s.items[i]?' puesta':''),u.regalo+' de '+u.nombre+(s.items[i]?', quitar':', probar'))).join('')}</div>
 ${botones('mapa','Volver a la ciudad','cta')}
 ${botones('ruta',ico('copa')+' Torneo de barrios','link')}</div></div>`
}
function detalle(s){
 const z=s.z,u=zonas[z];
 return `<div class="detalle">${cabecera(s,'Zona 0'+(z+1))}
 <div class="portada">${cartel(z)+(z===0?'<div class="mini">'+imagen('patio-giro')+'</div>':'')}<h2>${u.nombre}</h2></div>
 <div class="contenido"><small>${u.sede} · ${nivel[z]}</small><p>${u.ambiente}</p>
 <div class="vs">${cara(z)}<div><small>${u.estilo}</small><h3>${u.jefe}</h3></div></div>
 <p>${u.regla}</p>${fila(s,z)}
 <div class="regalo">${premio(z)}<div><small>Premio de la copa</small><b>${u.regalo}</b></div></div></div>
 <div class="pie">${s.ganadas===z?botones('ganar','Simular victoria de zona','cta'):botones('probar','Probar en mi patio','cta')}
 ${botones(z?'ruta':'juego',ico(z>s.ganadas?'llave':'der')+(z>s.ganadas?'Requiere la copa de '+zonas[z-1].nombre:z?'Ver ruta':'Ver partida real de Siloé'),'link')}</div></div>`;
}
function partida(s){
 return `<div class="partida">${cabecera(s,'Juego real')}<video controls muted playsinline preload="none" src="../../../prototipo/SiloeUnity/capturas/verbena-viva/El-Flaco-y-Marleny.mp4"></video><p>Grabación de Android · Duelo libre de ejemplo contra Doña Marleny, sin audio.</p>${botones('volver','Regresar','link')}</div>`
}
const estados=opciones.map((_,i)=>({i,ganadas:0,pagina:['mapa','ruta','patio'][i],z:0,giro:0,nombre:0,items:[i===2,false,false],historial:[]}));
const vistas={mapa:plano,ruta,patio,detalle,juego:partida};
const app=document.querySelector('main');
app.innerHTML=opciones.map((nombre,i)=>`<article><h2><span>${'ABC'[i]}</span> ${nombre}</h2><div class="marco"><section class="phone" aria-label="${nombre}"></section></div><p>${descripcion[i]}</p></article>`).join('');
function actualizar(s,foco){
 const el=app.children[s.i].querySelector('section');
 el.innerHTML=vistas[s.pagina](s).replace(/(id="|url\(#)n([a-z0-9]+)/gi,(_,p,id)=>p+'n'+id+'v'+s.i);
 el.querySelectorAll('.pieza').forEach((e,i)=>e.setAttribute('aria-pressed',s.items[i]));
 if(foco && innerWidth<980)window.scrollTo(0,0);
 if(foco) (el.querySelector('[data-go="'+foco+'"]')||el.querySelector('.cta')||el.querySelector('button')).focus({preventScroll:true});
}
function cambio(s,a){
 s.frase='';
 function ir(p){if(p!==s.pagina){s.historial.push(s.pagina);s.pagina=p;}}
 if(a.startsWith('zona')){
  let z=+a.slice(-1);
  if(s.z===z||s.pagina==='ruta'){s.z=z;ir('detalle')}else s.z=z;
 }else if(a.startsWith('pieza')){
  const z=+a.slice(-1);s.items[z]=!s.items[z];s.frase=zonas[z].regalo+(s.items[z]?' · En prueba':' · Retirado');
 }else if(a==='ganar' && s.ganadas===s.z){
  s.items[s.z]=true;s.ganadas++;s.z=Math.min(s.ganadas,2);
  s.historial=['mapa'];s.pagina='patio';
 }else if(a==='probar'){s.items[s.z]=true;s.frase=zonas[s.z].regalo+' · En prueba';ir('patio')}
 else if(a==='volver'){s.pagina=s.historial.pop()||(s.i===2&&s.pagina==='mapa'?'patio':'mapa')}
 else if(a==='nombre')s.nombre=(s.nombre+1)%3;
 else if(a==='izq'||a==='der')s.giro=(s.giro+(a==='izq'?2:1))%3;
 else if(a==='mapa'){s.historial=[];s.pagina='mapa'}
 else ir(a);
 actualizar(s,a);
}
estados.forEach(s=>actualizar(s));
app.onclick=e=>{const b=e.target.closest('button');if(b)cambio(estados[[...app.children].indexOf(b.closest('article'))],b.dataset.go)};
const nav=document.querySelector('nav');
nav.innerHTML=['Ciudad','Ruta','Patio'].map((n,i)=>botones('tab'+i,'ABC'[i]+' · '+n)).join('');
function mostrar(i){
 [...app.children].forEach((a,k)=>{a.classList.toggle('visible',k===i);nav.children[k].setAttribute('aria-pressed',i===k)});
}
nav.onclick=e=>{if(e.target.dataset.go)mostrar(+e.target.dataset.go.slice(-1))};
mostrar(0);
function ajustar(){document.documentElement.style.setProperty('--escala',Math.min(1,innerWidth<980?(innerWidth-12)/390:(innerWidth-75)/1170))}
onresize=ajustar;ajustar();
