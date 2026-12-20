// Tres temas instrumentales originales. Cada número de tiempo es una semicorchea.
// El último compás enlaza con el primero y se recorta a un número entero de muestras.
import {pieza} from './estudio.mjs';
import {execFileSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';
import path from 'node:path';
const unity=fileURLToPath(new URL('../../../../prototipo/SiloeUnity/',import.meta.url));
const voces=[
 [32,102,64,14,'Bajo acústico'],[24,96,34,31,'Guitarra de nylon'],[25,92,88,26,'Cuerdas de acero'],
 [71,85,62,34,'Clarinete'],[21,87,64,27,'Acordeón'],[73,82,68,39,'Flauta'],
 [12,92,92,28,'Marimba'],[40,62,37,39,'Violín'],[56,63,49,31,'Trompeta']];
const a=[ [43,[55,59,62,67]], [38,[54,57,60,62]], [40,[55,59,64,67]], [36,[55,60,64,67]],
          [45,[57,60,64,69]], [43,[55,59,62,67]], [38,[54,57,60,62]], [43,[55,59,62,67]] ];
const b=[ [38,[53,57,62,65]], [41,[53,57,60,65]], [43,[55,58,62,67]], [45,[55,57,61,64]],
          [38,[53,57,62,65]], [34,[53,58,62,65]], [45,[55,57,61,64]], [38,[53,57,62,65]] ];
const c=[ [36,[52,55,60,64]], [41,[53,57,60,65]], [43,[53,55,59,62]], [36,[52,55,60,64]],
          [45,[52,57,60,64]], [38,[53,57,62,65]], [43,[53,55,59,62]], [36,[52,55,60,64]] ];
// Medellín. Cuerdas y acordeón se contestan encima de seis pulsos de corchea.
function cable(s){
 const mel=[
   [[0,67,2],[3,71,1],[4,74,2],[6,76,2],[9,74,2]],
   [[0,72,3],[4,69,1],[6,66,2],[8,64,1],[10,66,1]],
   [[0,67,3],[4,71,1],[6,76,2],[9,79,2]],
   [[0,76,3],[3,74,2],[6,72,4]],
   [[0,69,1],[2,72,2],[5,76,1],[6,81,3],[10,79,1]],
   [[0,79,2],[2,74,2],[5,71,2],[8,67,2]],
   [[0,69,1],[2,72,1],[4,74,2],[6,69,2],[9,66,2]],
   [[0,67,5],[7,62,1],[9,64,1],[11,66,.76]] ];
 for(let i=0;i<24;i++){
   const k=i%8,[f,notas]=a[k],{linea,acorde,tocar,golpe}=s.bloque(i);
   linea(0,[[0,f,3.5,91],[6,f+7,2.4,80],[10,f+12,1.4,64]]);
   for(const t of [2,4,8,10])acorde(1,t,notas,.98,t===4?75:64,.046);
   for(const t of [0,3,6,9])tocar(2,t,notas[(t/3+i)%4],1.75,73);
   linea(i<8?4:i<16?2:4,mel[k],i<8?.92:1);
   if(i>=16)linea(2,mel[k].filter(([t])=>t>=6),.66,-12);
   for(let t=0;t<12;t+=2)golpe(70,t,t%6===0?55:35);
   golpe(64,0,51);golpe(63,6,67);
   if(k===3||k===7)for(const t of [8,9,10,11])golpe(60+t%2,t,52+t);
 }
}
// Bogotá. Tres tiempos de bajo y guitarra, respuesta en maderas y arco.
function farol(s){
 const mel=[
   [[0,69,3],[4,65,2],[6,64,1],[8,62,3]],
   [[0,60,2],[3,65,2],[6,69,2],[8,72,3]],
   [[0,74,5],[6,70,1],[8,67,2],[10,65,1]],
   [[0,64,4],[5,61,2],[8,57,3]],
   [[0,62,2],[2,65,1],[4,69,4],[9,74,2]],
   [[0,77,2],[2,74,1],[4,70,2],[7,69,1],[8,65,3]],
   [[0,64,3],[4,67,1],[6,69,2],[9,73,1]],
   [[0,74,5],[6,69,1],[8,65,2],[10,64,1]] ];
 for(let i=0;i<16;i++){
   const k=i%8,[f,notas]=b[k],{linea,acorde,tocar,golpe}=s.bloque(i);
   linea(0,[[0,f,4.5,83],[8,f+7,3,67]]);
   for(const t of [4,8])acorde(1,t,notas,1.53,t===4?79:69,.065);
   for(const [t,n] of [[0,0],[2,2],[4,1],[6,3],[8,1],[10,2]])tocar(2,t,notas[n],1.63,62);
   linea(i<8?3:5,mel[k],.90);
   if(i>=8)linea(7,mel[k].filter(([t])=>t<5),.69,-12);
   golpe(42,4,34);golpe(37,8,52);
   if(k%2)golpe(70,10,49);
 }
}
// Cartagena. Frase corta de flauta, repique de tambor y contratiempo.
function bahia(s){
 const mel=[
   [[0,72,1.4],[3,76,2],[6,79,2],[9,76],[11,74],[14,72]],
   [[1,69,2],[4,72],[6,77,2],[10,76],[12,72,3]],
   [[0,71,2],[2,74],[5,79,2],[9,77],[12,74,2],[15,71,.75]],
   [[0,72,4],[7,67],[10,64],[12,67,2]],
   [[1,69,2],[4,72],[6,76,3],[10,79,1],[12,81,2]],
   [[0,77,3],[4,74,2],[8,69],[10,67,1],[12,65,2]],
   [[0,67,1],[3,71],[6,74,3],[10,77,2],[14,74]],
   [[0,76,2],[4,72,4],[11,64],[13,67],[15,69,.75]] ];
 for(let i=0;i<16;i++){
   const k=i%8,[f,notas]=c[k],{linea,acorde,tocar,golpe}=s.bloque(i);
   linea(0,[[0,f,3.4,91],[5,f+7,2,79],[8,f+12,2.4,83],[12,f+7,3,88]]);
   for(const t of [2,6,10,14])acorde(1,t,notas,.83,72,.033);
   for(const [t,n] of [[0,0],[3,2],[6,3],[8,1],[11,3],[14,2]])tocar(6,t,notas[n],1.38,70);
   linea(k<4?5:4,mel[k],.98);
   if(i>7)linea(8,mel[k].filter(([t])=>t>8),.73,-12);
   for(let t=0;t<16;t+=2)golpe(70,t,t%4?75:45);
   for(const t of [0,8])golpe(36,t,74);
   for(const t of [3,6,10,14])golpe(t===6?63:64,t,t===6?84:72);
   golpe(75,4,61);golpe(75,12,56);
   if(k===7)for(let j=0;j<4;j++)golpe(60+j%2,12+j,64+5*j);
 }
}
for(const [nombre,id,bpm,pulsos,n,escribir] of [
 ['H-Flores-en-el-cable','Cable',120,3,24,cable],
 ['I-Farol-del-cerro','Farol',90,3,16,farol],
 ['J-Vela-en-la-bahia','Bahia',100,4,16,bahia]]){
 if(process.argv[2] && !nombre.startsWith(process.argv[2]))continue;
 const s=pieza(nombre,bpm,voces,pulsos);
 escribir(s);
 await s.exportar();
 const dur=n*pulsos*60/bpm;
 const filtro='atrim=duration='+dur+',asetpts=PTS-STARTPTS,highpass=f=38,volume='+(id==='Bahia'?3:3.65)+',acompressor=threshold=0.20:ratio=1.6:attack=16:release=140,alimiter=limit=0.74:level=0:latency=1,afade=t=in:d=0.008,afade=t=out:st='+(dur-.029)+':d=0.028';
 execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar','44100','-ac','2','-i',path.join(unity,'Logs/musica',nombre+'.raw'),'-af',filtro,'-c:a','libvorbis','-q:a','5',path.join(unity,'Assets/Resources/Musica',id+'.ogg')]);
}
