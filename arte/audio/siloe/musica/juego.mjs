// Exporta las pistas a compás exacto antes de que entre el acorde final.
// Los remates se disparan una sola vez en la pantalla de resultado.
import fs from 'node:fs';
import path from 'node:path';
import {fileURLToPath} from 'node:url';
import {execFileSync} from 'node:child_process';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../../../prototipo/SiloeUnity');
const out=path.join(root,'Assets/Resources/Musica');
fs.mkdirSync(out,{recursive:true});
const sr=44100;
function cargar(nombre,bpm,compases,ganancia){
    const b=fs.readFileSync(path.join(root,'Logs/musica',nombre+'.raw'));
    const audio=new Float32Array(b.buffer,b.byteOffset,b.length/4);
    const tiempo=compas=>Math.round(compas*sr*240/bpm);
    return {audio,tiempo,ganancia,compases};
}
const salsa=cargar('A-Salsa-de-esquina',103,16,1.48);
const verbena=cargar('B-Verbena-de-barrio',96,16,1.61);
const caricatura=cargar('C-Salsa-caricaturesca',114,18,1.51);
function exportar(nombre,pista,desde=0,hasta=null,bucle=false){
    const {audio,tiempo,ganancia}=pista;
    const frames=(hasta===null?audio.length/2:tiempo(hasta))-tiempo(desde);
    const data=audio.slice(2*tiempo(desde),2*(tiempo(desde)+frames));
    const entrada=bucle?.007:.014,salida=bucle?.014:hasta===null?.34:.095;
    for(let i=0;i<frames;i++){
        const f=Math.min(1,i/(entrada*sr),(frames-i-1)/(salida*sr));
        for(let c=0;c<2;c++)data[i*2+c]*=f;
    }
    const filtro='volume='+(nombre==='Derrota'?2.61:ganancia)+',highpass=f=37,equalizer=f=230:t=q:w=1.3:g=-1.4,equalizer=f=8800:t=q:w=0.8:g=1.3,acompressor=threshold=0.19:ratio=1.9:attack=16:release=140:makeup=1.28'+(nombre==='Derrota'?',asetrate=34398,aresample=44100':'');
    execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar','44100','-ac','2','-i','pipe:0','-af',filtro,'-c:a','libvorbis','-q:a','6',path.join(out,nombre+'.ogg')],{input:Buffer.from(data.buffer)});
    console.log(nombre,frames/sr);
}
for(const [n,p] of [['Esquina',salsa],['Verbena',verbena],['Caricatura',caricatura]])exportar(n,p,0,p.compases,true);
exportar('Victoria',salsa,15);
exportar('Derrota',caricatura,1.49,1.896);
exportar('Empate',caricatura,18);
