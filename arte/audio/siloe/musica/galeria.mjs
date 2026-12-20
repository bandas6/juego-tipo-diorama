// Son de galería. 16 compases en re menor, 108 BPM, llamada y respuesta.
import {pieza} from './estudio.mjs';
import {execFileSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';
import path from 'node:path';
const unity=fileURLToPath(new URL('../../../../prototipo/SiloeUnity/',import.meta.url));
const s=pieza('E-Son-de-galeria',108,[
 [32,108,62,11,'Bajo'],[24,87,36,27,'Guitarra'],[12,96,77,25,'Marimba'],
 [21,86,57,29,'Acordeón'],[73,80,77,30,'Flauta'],[0,82,89,21,'Piano'],
 ...Array.from({length:4},()=>[0,96,64,14,'Plaza'])
]);
const armonia=[[38,[57,62,65,69]],[43,[58,62,65,67]],[36,[58,60,64,67]],[41,[57,60,64,65]],
 [34,[57,58,62,65]],[43,[55,58,62,65]],[33,[55,61,64,67]],[38,[57,60,62,65]]];
const canto=[
 [[0,74,2],[3,77],[5,76],[6,74,3],[11,69],[14,72]],
 [[0,70,2.5],[4,67],[6,70],[8,74,2.5],[12,72],[14,70]],
 [[0,67,3],[4,64],[6,67],[7,70],[10,72,3],[14,76]],
 [[0,77,2],[3,81,1],[5,79],[6,77,3],[11,72],[13,69]],
 [[0,70,2],[3,74],[4,77,2],[7,74,1],[9,72],[11,70,2]],
 [[0,67,3],[4,70],[6,74,2],[9,70],[11,67,3]],
 [[0,69,1],[2,73,2],[5,76],[6,79,2],[10,76],[12,73],[14,69]],
 [[0,74,4],[6,69,1],[8,74,2],[11,65],[13,67],[14,69]]];
for(let i=0;i<16;i++){
 const b=i%8,{linea,acorde,tocar,golpe}=s.bloque(i);
 const [raiz,notas]=armonia[b];
 linea(0,[[0,raiz,3,94],[6,raiz+7,2,82],[9,raiz+12,1.5,74],[12,raiz+7,2.7,88],[15,armonia[(b+1)%8][0]-1,.7,63]]);
 for(const t of [2,6,10,14])acorde(1,t,notas,.93,t===6?87:75,.053);
 for(const [t,n] of [[0,1],[3,2],[5,3],[7,2],[10,1],[12,0],[15,2]])tocar(2,t,notas[n],1.28,72);
 if(i>=8)for(const t of [0,3,7,12])acorde(5,t,notas.slice(1),.87,69);
 linea((i>>1)%2===0?3:4,canto[b],.97);
 if(i>=8)linea((i>>1)%2===0?4:3,canto[b].filter(([t])=>t<7),.72,-12);
 for(let t=0;t<16;t+=2)golpe(70,t,t%4?69:43);
 for(const t of [0,8])golpe(36,t,76);
 for(const t of [2,10])golpe(73,t,65);
 for(const t of (i%2?[4,8]:[0,6,12]))golpe(75,t,62);
 for(const t of [3,7,11,14])golpe(t===7?63:64,t,t===7?86:64);
 if(b===3||b===7)for(let j=0;j<4;j++)golpe(60+j%2,12+j,63+j*7);
}
// Cinco firmas de percusión separadas del bucle.
for(const [j,notas] of [[[60,0,99],[63,1.2,92],[60,2.6,75],[62,3.6,106]],[[56,0,84],[64,2.7,92],[65,5,88],[66,6.1,98]],
 [[73,0,94],[75,1.5,84],[73,3,94],[75,4.5,98]],[[64,0,98],[63,2.6,84],[64,4.5,82],[60,5.8,94]],[[76,0,89],[77,1.5,85],[76,3,94],[56,4,80]]].entries())
 for(const nota of notas)s.bloque(17+j).golpe(...nota);
await s.exportar();
function guardar(id,compas,dur,canales,vol){
 const inicio=compas*240/108;
 const filtro='atrim=start='+inicio+':duration='+dur+',asetpts=PTS-STARTPTS,highpass=f=37,volume='+vol+',afade=t=in:d=0.007,afade=t=out:st='+(dur-.022)+':d=0.021';
 execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar','44100','-ac','2','-i',path.join(unity,'Logs/musica/E-Son-de-galeria.raw'),'-af',filtro,'-ar',canales===1?'32000':'44100','-ac',String(canales),'-c:a','libvorbis','-q:a','6',path.join(unity,'Assets/Resources',id+'.ogg')]);
}
guardar('Musica/Galeria',0,16*240/108,2,2.33);
guardar('Audio/Turno6',17,.71,1,3.65);
guardar('Audio/Turno7',18,1.07,1,3.65);
// Muestra solo el tema, sin las cinco llamadas del banco de efectos.
execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar','44100','-ac','2','-i',path.join(unity,'Logs/musica/E-Son-de-galeria.raw'),'-t','35.55556','-af','volume=2.33,afade=t=out:st=35.30:d=0.25','-b:a','192k',fileURLToPath(new URL('E-Son-de-galeria.mp3',import.meta.url))]);
guardar('Audio/Turno8',19,.89,1,4.44);
guardar('Audio/Turno9',20,1,1,3.55);
guardar('Audio/Turno10',21,.79,1,6.11);
