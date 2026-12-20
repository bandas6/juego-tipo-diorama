// Crea un HTML portátil con las fuentes locales, el arte y la partida real del 2201117TL.
const fs=require('node:fs'),path=require('node:path');
const leer=f=>fs.readFileSync(path.resolve(__dirname,f),'utf8');
const datos=(p,t)=>'data:'+t+';base64,'+fs.readFileSync(path.resolve(__dirname,p)).toString('base64');
const html=leer('index.html').replace('<link rel="stylesheet" href="estilo.css">',()=>'<style>'+leer('estilo.css').replace(/url\(([^)]+)\)/g,(_,f)=>'url('+datos(f,'font/woff2')+')')+'</style>');
const v='../../../prototipo/SiloeUnity/',a='../siloe-interfaz/arte/';
const arte={};
for(let i=0;i<6;i++)arte['medalla'+i]=datos(v+'Assets/Resources/Verbena/medalla'+i+'.png','image/png');
for(let n of ['grada-2','patio','patio-giro','patio-lado'])arte[n]=datos(a+n+'.png','image/png');
const video=datos(v+'capturas/verbena-viva/El-Flaco-y-Marleny.mp4','video/mp4');
const pagina=html.replace(/<script src="(.*?)"><\/script>/g,(_,f)=>{
 let js=leer(f);
 if(f==='vistas.js')js='const arte='+JSON.stringify(arte)+';\n'+js
 .replace('${juego}medalla${i}.png','${arte["medalla"+i]}')
 .replace('${recursos}${n}.png','${arte[n]}')
 .replace(v+'capturas/verbena-viva/El-Flaco-y-Marleny.mp4',video);
 return '<script>'+js+'</script>';
});
fs.writeFileSync(path.resolve(__dirname,'Cali.html'),pagina);
