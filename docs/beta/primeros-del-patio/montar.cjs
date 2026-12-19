const fs = require('node:fs'), path = require('node:path');
const {execFileSync} = require('node:child_process');
const {createCanvas,loadImage,GlobalFonts}=require('@napi-rs/canvas');
const root=path.resolve(__dirname,'../../..');
const unity=path.join(root,'prototipo/SiloeUnity');
const game=path.join(unity,'Assets/Resources');
const work=path.join(unity,'Logs/PrimerosPatio');
const out=path.join(__dirname,'publicar');
const music=path.join(root,'arte/audio/siloe/musica');
fs.mkdirSync(out,{recursive:true});
fs.mkdirSync(work,{recursive:true});
process.chdir(work);
if(!GlobalFonts.registerFromPath(path.join(game,'Bungee.ttf'),'Bungee')) throw Error('Falta Bungee');
const W=1080,H=1920,ink='#210f2b',cream='#fff2c9',oro='#ffcf28',vino='#750e35',rojo='#d72538',verde='#007e71';
const canvas=createCanvas(W,H), g=canvas.getContext('2d');
let mascot,brand,banners;
function png(n){fs.writeFileSync(n+'.png',canvas.toBuffer('image/png'))}
function clear(){g.resetTransform();g.clearRect(0,0,W,H);g.lineJoin='round';g.lineCap='round'}
function rect(x,y,w,h,r,fill,stroke=ink,width=0){
 g.beginPath();g.roundRect(x,y,w,h,r);g.fillStyle=fill;g.fill();
 if(width){g.strokeStyle=stroke;g.lineWidth=width;g.stroke()}
}
function burst(x,y,s,c,n=4){
 g.beginPath();
 for(let i=0;i<2*n;i++){
  const a=i*Math.PI/n,r=s*(i%2?.34:1);
  g.lineTo(x+r*Math.sin(a),y+r*Math.cos(a));
 }
 g.closePath();g.fillStyle=c;g.fill();
}
function field(color){
 const bg=g.createRadialGradient(525,840,10,540,900,1140);
 bg.addColorStop(0,color);bg.addColorStop(1,ink);g.fillStyle=bg;g.fillRect(0,0,W,H);
 g.save();g.translate(540,780);
 for(let i=0;i<28;i++){
  g.rotate(Math.PI/14);g.fillStyle='#ffbd4210';g.beginPath();g.moveTo(0,0);g.lineTo(1610,72);g.lineTo(1610,234);g.fill();
 }
 g.restore();
 for(let y=0;y<=H;y+=16)for(let x=(y%32)?0:8;x<=W;x+=16){
  g.fillStyle='#13091f38';g.beginPath();g.arc(x,y,Math.min(5,Math.abs(540-x)*.008+1.3),0,Math.PI*2);g.fill();
 }
 for(let i=0;i<92;i++){
  const x=(i*283+14)%1080,y=(i*139+117)%H;
  if(x>156&&x<924&&y>220&&y<1580)continue;
  g.save();g.translate(x,y);g.rotate(i*.67);
  const c=[oro,'#ff4c54','#29ddbe',cream,'#ff852a'][i%5];
  if(i%3===0)burst(0,0,9+i%12,c);else rect(-4,-12,9,15+i%19,3,c);
  g.restore();
 }
}
function letters(t,x,y,px,w,c,stroke=0,depth=0){
 g.font=px+'px Bungee';let z=g.measureText(t);
 const scale=Math.min(1,w/z.width);
 g.save();g.translate(x,y);g.scale(scale,1);g.textAlign='center';g.textBaseline='alphabetic';
 let ty=(z.actualBoundingBoxAscent-z.actualBoundingBoxDescent)/2;
 if(depth){g.lineWidth=stroke+3;g.strokeStyle=ink;g.strokeText(t,0,ty+depth);g.fillStyle=vino;g.fillText(t,0,ty+depth)}
 if(stroke){g.lineWidth=stroke;g.strokeStyle=ink;g.strokeText(t,0,ty)}
 g.fillStyle=c;g.fillText(t,0,ty);g.restore();
}
function flag(t,x,y,w,size,color=rojo,angle=-.04){
 g.save();g.translate(x,y);g.rotate(angle);
 const h=size*1.66;
 rect(-w/2,-h/2+8,w,h,19,ink,ink,9);
 rect(-w/2,-h/2,w,h,19,color,ink,9);
 rect(12-w/2,-h/2+11,w-24,h-22,10,'#00000000','#ffffff69',2);
 for(let sign of [-1,1])burst(sign*(w/2-31),0,11,oro);
 letters(t,0,0,size,w-97,cream);g.restore();
}
function face(x,y,r){
 g.save();g.translate(x,y);g.rotate(-.095);
 for(let [extra,c] of [[13,ink],[6,oro],[0,ink]]){g.fillStyle=c;g.beginPath();g.arc(0,0,r+extra,0,7);g.fill()}
 g.beginPath();g.arc(0,0,r-6,0,7);g.clip();g.drawImage(mascot,-r,-r,r*2,r*2);g.restore();
}
function bg(){
 clear();field('#962749');
 for(let x of [99,970]){
  rect(x,0,11,H,0,ink);rect(x+3,0,5,H,0,'#ffbd35');
 }
 png('bordes');
 clear();field('#0c857e');g.drawImage(banners,-35,0,1150,295);
 flag('MI PATIO',540,386,424,49,rojo);
 letters('BOLA 8',540,545,148,752,oro,18,13);
 rect(5,694,1070,528,24,oro,ink,12);
 face(530,1545,103);png('fondo-billar');
}
function finish(){
 clear();field('#ac2543');g.drawImage(banners,-48,-27,1176,302);
 g.drawImage(brand,205,201,650,434);
 flag('LOS PRIMEROS DEL PATIO',525,697,793,50,verde,-.035);
 letters('BUSCAMOS',525,839,97,770,cream,14,9);
 letters('25 JUGADORES',525,984,116,862,oro,16,12);
 letters('ANDROID EN COLOMBIA',525,1124,55,760,cream,8);
 letters('PRUEBA DE 14 DÍAS',525,1209,57,730,cream,8);
 for(let s of [-1,1])burst(525+s*372,1209,18,oro);
 rect(109,1322,811,180,45,ink,ink,14);
 rect(109,1304,811,180,45,oro,ink,12);
 rect(124,1318,781,152,32,'#00000000','#fffa9b',4);
 letters('ENVÍA «PATIO»',619,1363,65,530,ink);
 letters('POR MENSAJE PRIVADO',619,1437,43,527,ink);
 face(197,1390,101);
 png('cierre');
}
function caption(n,a,b,kind){
 clear();
 const width=kind==='big'?804:780;
 g.save();g.translate(505,180);g.rotate(-.047);
 if(a)flag(a,0,-66,Math.min(742,Math.max(342,129+a.length*33)),46,kind==='green'?verde:rojo,.012);
 if(kind==='catalog')flag(b,34,0,836,72,verde,.047);
 else letters(b,0,a?48:0,kind==='big'?111:92,width,oro,15,11);
 g.restore();
 const clip=g.getImageData(0,0,W,360);
 let c=createCanvas(W,360);c.getContext('2d').putImageData(clip,0,0);
 fs.writeFileSync(n+'.png',c.toBuffer('image/png'));
}
function cover(file,title,sub,frame){
 clear();field('#882040');
 g.drawImage(frame,0,-240,W,2400);
 const wash=g.createLinearGradient(0,0,0,H);
 for(const [position,col] of [[0,ink],[.22,'#270e32f9'],[.40,'#230c2800'],[.56,'#230c2800'],[.72,'#240c2bec'],[1,ink]])wash.addColorStop(position,col);
 g.fillStyle=wash;g.fillRect(0,0,W,H);
 g.drawImage(banners,-18,-18,1116,286);
 g.drawImage(brand,263,212,554,369);
 flag(sub,534,1180,Math.min(868,230+sub.length*39),54,verde);
 g.save();g.translate(540,1356);g.rotate(-.045);letters(title,0,0,145,955,oro,19,13);g.restore();
 letters('LOS PRIMEROS DEL PATIO',540,1540,48,836,cream,9);
 face(540,1730,100);
 fs.writeFileSync(path.join(out,file+'-portada.jpg'),canvas.toBuffer('image/jpeg',95));
}

// Los tiempos de origen se expresan en segundos. Cada corte conserva el ritmo del teléfono.
const films=[
 {id:'01-tiktok-tejo',music:'B-Verbena-de-barrio',title:'¡MECHA!',sub:'TEJO EN SILOÉ',cover:1.9,
  cuts:[['tejo',3.8,7.2],['revancha',1.1,2.8],['cierre',0,5]],
  text:[
   [0,1.78,1360,'¿TE ACORDÁS','DE ESTE SONIDO?','big'],
   [2.36,3.55,461,'','¡MECHA!','big'],
   [3.66,5.39,1320,'AHORA TIRA','LUCHO','green'],
   [5.97,7.13,455,'','¡EMPATE!','big'],
   [7.27,9.36,1375,'¿VOS DÓNDE','APUNTARÍAS?','green']
  ],
  fx:[[1.18,'Vuelo',.81],[1.88,'Estallido',.72],[1.93,'Palmas',.38],[2.12,'CalenaFiesta',.42],
      [4.84,'Vuelo',.8],[5.51,'Estallido',.71],[5.66,'LuchoFiesta',.49],
      [8.44,'Vuelo',.8],[9.3,'Estallido',.72],[9.36,'Palmas',.56],[9.55,'FlacoFiesta',.48]]},
 {id:'02-instagram-sapo',music:'C-Salsa-caricaturesca',title:'¿NI UNA?',sub:'SEIS ARGOLLAS',cover:1.78,
  cuts:[['sapo',3.83,3.1],['sapo',9.39,1.2],['sapo',13.36,1.2],['sapo',17.75,1.2],['ultima',1.88,1.3],['ultima',6.1,2.7],['ultima',9.66,2.18],['marcador',.22,2.32],['cierre',0,4.8]],
  text:[
   [0,1.77,1280,'SEIS ARGOLLAS','¿CUÁNTAS METO?','big'],
   [2.4,3.06,420,'','CERO…','big'],
   [3.25,5.18,1335,'','CASI, CASI'],
   [8.04,9.19,1345,'','LA ÚLTIMA','green'],
   [9.36,10.57,460,'','¡NI UNA!','big'],
   [10.8,12.75,1280,'Y LUCHO','A LA PRIMERA','green'],
   [13,15.06,455,'¿QUIÉN PIDE','REVANCHA?','big']
  ],
  fx:[[1.21,'Vuelo',.83],[2.04,'Borde',.67,1.68],[2.39,'Madera',.52,1.3],[3.24,'Vuelo',.59],
   [4.05,'Madera',.55,1.3],[4.5,'Vuelo',.62],[5.33,'Borde',.54,1.68],[5.64,'Vuelo',.6],
   [6.45,'Madera',.54,1.3],[6.96,'Vuelo',.68],[7.8,'Borde',.58,1.68],[8.47,'Vuelo',.63],
   [9.34,'Madera',.56,1.3],[9.64,'CalenaPena',.51],[10.96,'Vuelo',.75],[11.93,'Bocin',.82,1.47],[12.03,'Palmas',.55],[13.05,'LuchoFiesta',.42]]},
 {id:'03-facebook-colombia',music:'A-Salsa-de-esquina',title:'¿CUÁL JUGÁS?',sub:'7 JUEGOS DE BARRIO',cover:0.42,
  cuts:[['patio',1.47,2.65],['sapo',4.1,2.18],['tejo',4.27,2.51],['saque',1.34,4.08],['mapa',3.44,3.86],['juegos',3.76,2.62],['cierre',0,5.1]],
  text:[
   [0,2.32,1320,'EN TU BARRIO','¿QUÉ JUGABAN?','big'],
   [2.75,4.41,1340,'','¿SAPO?','big'],
   [4.94,6.86,1350,'','¿TEJO?','big'],
   [7.39,11.31,1340,'','¿O BILLAR?','big'],
   [11.56,14.95,1210,'DE CALI','A SALENTO','green'],
   [15.28,17.88,179,'','7 JUEGOS','catalog']
  ],
  fx:[[3.48,'Vuelo',.77],[4.34,'Borde',.51,1.68],[5.58,'Vuelo',.76],[6.25,'Estallido',.73],[6.38,'Palmas',.36],
      [8.74,'Madera',.9,1.56],[8.96,'Madera',.83,2.31],[9.02,'Madera',.55,2.23],[9.14,'Madera',.36,2.28],
      [9.38,'Madera',.4,1.58],[9.72,'Madera',.39,.86],[11.48,'Patio',.2]]}
];
function run(args){execFileSync('ffmpeg',['-v','error','-nostdin','-y',...args],{stdio:'inherit'})}
function render(f){
 const args=[],filters=[];let count=0;
 const input=(file,opts=[])=>{args.push(...opts,'-i',file);return count++};
 const seq=[];let time=0;
 for(let [src,start,duration] of f.cuts){
  let end=src==='cierre',wide=src==='saque',n=Math.round((time+duration)*30)-Math.round(time*30);
  let v=input(src+(end?'.png':'.mp4'),end?['-loop','1','-framerate','30']:['-ss',String(start),'-t',String(duration+.12)]);
  if(end){
   filters.push('['+v+':v]format=yuv420p,zoompan=z=1.032-0.032*min(1\\,on/12):x=iw/2-iw/zoom/2:y=ih/2-ih/zoom/2:d=1:s=1080x1920:fps=30,setsar=1[e'+v+']');
  }else{
   let back=input(wide?'fondo-billar.png':'bordes.png',['-loop','1','-framerate','30','-t',String(duration+.18)]);
   filters.push('['+v+':v]fps=30,'+(wide?'scale=1080:486':'scale=864:1920')+',setsar=1,format=yuv420p[game'+v+']');
   filters.push('['+back+':v][game'+v+']overlay=(W-w)/2:(H-h)/2:shortest=1,setsar=1[e'+v+']');
  }
  filters.push('[e'+v+']trim=end_frame='+n+',settb=1/30,setpts=N[cut'+v+']');
  seq.push('[cut'+v+']');time+=duration;
 }
 filters.push(seq.join('')+'concat=n='+seq.length+':v=1:a=0[montaje]');
 let last='montaje';
 for(const [i,[start,stop,y,tag,headline,kind]] of f.text.entries()){
  const id=f.id+'-'+i;
  caption(id,tag,headline,kind);
  const track=input(id+'.png');
  const move=kind==='catalog'?'0':'if(lt(t-'+start+',0.14),58*pow(1-(t-'+start+')/0.14,3),0)';
  filters.push('['+last+']['+track+':v]overlay=x=0:y=\''+(y-180)+'+'+move+'\':enable=\'gte(t,'+start+')*lt(t,'+stop+')\'[title'+i+']');
  last='title'+i;
 }
 filters.push('['+last+']format=yuv420p[v]');
 const soundtrack=input(path.join(music,f.music+'.mp3'));
 filters.push('['+soundtrack+':a]aresample=48000,atrim=duration='+time+',afade=t=in:d=0.07,afade=t=out:st='+(time-.77)+':d=0.72,volume=0.86[tune]');
 let mix='[tune]';
 for(let [i,[t,s,gain,pitch=1]] of f.fx.entries()){
  let a=input(path.join(game,'Audio',s+'.wav'));
  filters.push('['+a+':a]asetrate='+Math.round(24000*pitch)+',aresample=48000,aformat=channel_layouts=stereo,volume='+gain+',adelay='+Math.round(1000*t)+':all=1[fx'+i+']');
  mix+='[fx'+i+']';
 }
 filters.push(mix+'amix=inputs='+(f.fx.length+1)+':duration=first:normalize=0,aresample=192000,alimiter=limit=0.75:level=0:latency=1,aresample=48000[a]');
 const result=path.join(out,f.id+'.mp4');
 run([...args,'-filter_complex_threads','4','-filter_complex',filters.join(';'),'-map','[v]','-map','[a]','-t',String(time),'-c:v','libx264','-threads','6','-preset','veryfast','-crf','17','-maxrate','12M','-bufsize','18M','-r','30','-pix_fmt','yuv420p','-c:a','aac','-ar','48000','-b:a','192k','-movflags','+faststart',result]);
 console.log(f.id,time);
}
(async()=>{
 [mascot,brand,banners]=await Promise.all(['SapoPatio.png','RotuloPatio.png','Verbena/banderas.png'].map(n=>loadImage(path.join(game,n))));
 bg();finish();
 if(process.argv.includes('--arte'))return;
 for(let f of films){
  if(process.argv[2]&&!f.id.startsWith(process.argv[2]))continue;
  render(f);
  const frame=f.id+'-frame.png';
  run(['-ss',String(f.cover+f.cuts[0][1]),'-i',f.cuts[0][0]+'.mp4','-frames:v','1',frame]);
  cover(f.id,f.title,f.sub,await loadImage(frame));
 }
})().catch(e=>{console.error(e.message.slice(0,220));process.exitCode=1});
