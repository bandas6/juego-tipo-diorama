// Una llamada de percusión para la preparación de cada rival. 120 BPM, un compás por gesto.
import {pieza} from './estudio.mjs';
import {execFileSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';
import path from 'node:path';
const dir=path.dirname(fileURLToPath(import.meta.url));
const unity=path.resolve(dir,'../../../../prototipo/SiloeUnity');
const mirador=process.argv[2]==='G-Mirador';
const nombre=mirador?'G-Mirador':'D-Rivales';
const sec=pieza(nombre,120,Array.from({length:10},()=>[0,110,64,16,'Patio']));
// GM en el canal 10. Efra con congas, Caleña con clave y campana, Flaco con
// repique de bongó, Mono con timbales, Gilberto con bloques y Marleny con güiro.
const series=mirador?[
 [[76,0,78],[77,1.2,84],[76,2.2,97],[75,3.6,110]],
 [[63,0,98],[64,1.6,73],[56,3,80],[63,4.4,102]],
 [[73,0,83],[75,2,93],[74,3.8,91],[75,6,94]],
 [[64,0,101],[62,2.6,73],[64,4,96],[65,5.2,82]],
 [[60,0,91],[61,1,93],[60,2.1,102],[66,3,90],[56,4,102]]
]:[
 [[64,0,100],[62,3.8,74],[63,5.7,91]],
 [[75,0,94],[56,1.5,67],[75,3,107],[63,4,86],[75,5.5,102]],
 [[61,0,88],[60,.8,72],[61,1.6,86],[60,2.3,109]],
 [[66,0,109],[65,2.4,78],[65,3,96],[66,4,103]],
 [[77,0,93],[76,2,82],[77,4,103]],
 [[73,0,85],[73,1.4,92],[74,2.7,89],[64,4.2,92]]
];
series.forEach((notas,i)=>notas.forEach(n=>sec.bloque(i).golpe(...n)));
await sec.exportar();
series.forEach((_,i)=>{
 const dur=mirador?[.72,.86,1.04,.94,.79][i]:[1,.95,.54,.77,.8,.88][i];
 execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar','44100','-ac','2','-i',
  path.join(unity,'Logs/musica/'+nombre+'.raw'),'-af','atrim=start='+i*2+':duration='+dur+',asetpts=PTS-STARTPTS,loudnorm=I=-20:TP=-3:LRA=8,afade=t=out:st='+(dur-.13)+':d=0.12',
  '-ar','32000','-ac','1','-c:a','libvorbis','-q:a','5',path.join(unity,'Assets/Resources/Audio/Turno'+(mirador?i+11:i)+'.ogg')]);
});
