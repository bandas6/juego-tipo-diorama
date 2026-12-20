// Luna del mirador. Aire de pasillo en 3/4, 32 compases, sol mayor.
import {pieza} from './estudio.mjs';
import fs from 'node:fs';
import {execFileSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';
const nombre='F-Luna-del-mirador';
const s=pieza(nombre,144,[
 [32,102,63,19,'Contrabajo'],[24,99,38,33,'Guitarra de nylon'],[25,73,89,31,'Cuerdas de acero'],
 [73,78,70,44,'Flauta'],[24,114,57,37,'Punteo'],[0,71,79,41,'Piano'],
 ...Array.from({length:4},()=>[0,93,64,17,'Percusión'])
],3);
const armonia={
 G:[43,59,62,67],B:[35,59,62,66],E:[40,59,64,67],A:[45,57,60,64],D:[38,57,60,66],
 C:[36,55,60,64],F:[42,58,64,66],H:[35,57,63,66],J:[40,56,62,64],L:[45,55,61,64]
};
const vuelta='GBEACDGGEBCH ELDDEH EJCGA DCBA DGLGD'.replaceAll(' ','');
const canto=[
 [71,74,79,78,76,74],[74,71,69,66],[67,71,76,79,78],[76,72,69],
 [67,72,76,74,72],[69,72,78,76,74],[71,74,79],[78,74,71,69,67],
 [76,79,83,81,79],[78,74,71],[72,76,79,76,74],[75,71,69,66],
 [67,71,76,78,79],[81,76,73],[72,69,66,69,72],[74,69,66],
 [67,71,76,74,71],[75,78,81,78],[79,76,71,67],[68,71,74,76,80],
 [81,79,76,72],[71,74,79,78,74],[76,72,69,67,64],[66,69,74,76,78],
 [79,76,72,67],[66,71,74,78,76],[72,76,81,79,76],[78,74,72,69],
 [71,74,79,83,81],[79,76,73],[74,71,67],[69,72,74,78,74]
];
const patrones={3:[0,5.75,8],4:[0,3,6,8],5:[0,2,4,7,8],6:[0,2,4,6,8,10]};
if(vuelta.length!==canto.length)throw Error(vuelta);
for(let i=0;i<32;i++){
 const {tocar,acorde,golpe}=s.bloque(i);
 const [raiz,...notas]=armonia[vuelta[i]];
 const frase=canto[i],p=patrones[frase.length],flauta=i%8>=4;
 tocar(0,0,raiz,3.75,89);
 tocar(0,7.9,raiz>41?raiz-5:raiz+7,2.36,68);
 if(i%4===3)tocar(0,10,armonia[vuelta[(i+1)%32]][0]-1,1.1,58);
 tocar(1,0,raiz+12,3,76);
 acorde(1,3.92,notas,1.82,81,.086);
 acorde(1,8.04,[...notas].reverse(),1.62,76,.06);
 for(const t of [2,6,10])tocar(2,t,notas[2-(t-2)/4],1.46,68);
 if(i>=8 && i<28){
   tocar(5,0,notas[0]-12,4,56);
   acorde(5,5.92,notas,2.68,55);
 }
 for(let k=0;k<p.length;k++){
   const d=(p[k+1]??11.86)-p[k];
   tocar(flauta?3:4,p[k],frase[k]-(flauta?0:12),d*(flauta?.87:1.14),[91,77,82,79,88,74][k]);
   if(flauta && k===0)tocar(4,0,frase[0]-12,3,80);
 }
 for(let t=0;t<12;t+=2)golpe(70,t,t%4?39:52);
 if(i%8!==7){golpe(64,0,56);golpe(76,4,46);golpe(63,8,58);}
 else for(const t of [4,7,8,10])golpe(t===7?62:64,t,60);
}
await s.exportar();
// Mezclar la cola al inicio del bucle para conservar la resonancia al repetir.
const unity=rel=>fileURLToPath(new URL('../../../../prototipo/SiloeUnity/'+rel,import.meta.url));
const raw=fs.readFileSync(unity('Logs/musica/'+nombre+'.raw'));
const a=new Float32Array(raw.buffer,raw.byteOffset,raw.length/4);
const len=40*44100*2;
for(let i=len;i<a.length;i++)a[i-len]+=a[i]*Math.min(1,(a.length-i)/8820);
let pico=0;
for(let i=0;i<len;i++)pico=Math.max(pico,Math.abs(a[i]));
execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar','44100','-ac','2','-i','pipe:0','-af',
 'highpass=f=38,volume='+(.68/pico)+',acompressor=threshold=.22:ratio=1.65:attack=14:release=130:makeup=1.18',
 '-c:a','libvorbis','-q:a','6',unity('Assets/Resources/Musica/Mirador.ogg')],{input:raw.subarray(0,4*len)});
