// Secuenciador de las maquetas de Siloé. Unidad de la partitura = semicorchea.
import fs from 'node:fs';
import path from 'node:path';
import {fileURLToPath,pathToFileURL} from 'node:url';
import {execFileSync,spawnSync} from 'node:child_process';
const raiz=path.dirname(fileURLToPath(import.meta.url));
const tmp=path.resolve(raiz,'../../../../prototipo/SiloeUnity/Logs/musica');
const {SpessaSynthProcessor,SoundBankLoader,SpessaLog}=await import(pathToFileURL(path.join(tmp,'node_modules/spessasynth_core/dist/index.js')));
SpessaLog.setLogLevel(false,false,false);
const banco=SoundBankLoader.fromArrayBuffer(fs.readFileSync(path.join(tmp,'GeneralUser-GS.sf2')).buffer);
const limitar=v=>Math.min(127,Math.max(1,Math.round(v)));
const vlq=x=>{let a=[x&127];while((x>>=7)>0)a.unshift(128|(x&127));return a;};
const bytes=(n,k)=>Array.from({length:k},(_,i)=>n>>>8*(k-1-i)&255);
const trozo=(id,d)=>Buffer.concat([Buffer.from(id),Buffer.from(bytes(d.length,4)),Buffer.from(d)]);
const sort=(a,b)=>a.t-b.t;
export function pieza(nombre,bpm,canales,pulsos=4){
    let seed=5417+bpm;
    const rnd=()=>((seed=(Math.imul(1664525,seed)+1013904223)>>>0)/4294967296-.5)*2;
    const ev=[];
    const datos=(u,c,...d)=>ev.push({t:Math.max(0,Math.round((u+.18)*120)),c,d});
    const cc=(c,n,v,u=-.18)=>datos(u,c,176+c,n,v);
    for(const [i,[p,v,pan,reverb]] of canales.entries()){
        datos(-.18,i,192+i,p);
        cc(i,7,v);cc(i,10,pan);cc(i,91,reverb);cc(i,93,0);
    }
    function toca(c,u,k,dur,vel){
        const t=u+rnd()*(c===9?.038:.052),d=dur*(1+rnd()*.045);
        datos(t,c,144+c,k,limitar(vel+rnd()*4));
        datos(t+d,c,128+c,k,45);
    }
    function curva(c,u,desde,hasta,d){
        for(let i=0;i<=15;i++){
            const v=Math.max(0,Math.min(16383,Math.round(8192+4096*(desde+(hasta-desde)*i/15))));
            datos(u+i*d/15,c,224+c,v&127,v>>7);
        }
        datos(u+d+.09,c,224+c,0,64);
    }
    function bloque(b){
        const tocar=(c,t,k,d=.72,v=86)=>toca(c,b*pulsos*4+t,k,d,v);
        const linea=(c,notas,vol=1,trans=0,offset=0)=>notas.forEach(([t,k,d=1.35,v=90])=>tocar(c,t+offset,k+trans,d,v*vol));
        const acorde=(c,t,notas,d,v,separacion=.026)=>notas.forEach((k,i)=>tocar(c,t+i*separacion,k,d,v-i*1.35));
        const golpe=(k,t,v)=>tocar(9,t,k,.56,v);
        const deslizar=(c,t,a,z,d)=>curva(c,t+b*pulsos*4,a,z,d);
        return {tocar,linea,acorde,golpe,deslizar};
    }
    async function exportar(){
        if(process.argv[2]&&!nombre.startsWith(process.argv[2]))return;
        ev.sort(sort);
        const meta=(k,s)=>[255,k,...vlq(Buffer.byteLength(s)),...Buffer.from(s)];
        const tempo=Math.round(60000000/bpm);
        const tracks=[trozo('MTrk',[0,...meta(3,nombre),0,255,81,3,...bytes(tempo,3),0,255,88,4,pulsos,2,24,8,0,255,47,0])];
        for(const [c,canal] of canales.entries()){
            const lista=ev.filter(e=>e.c===c);
            if(!lista.some(e=>e.d[0]===144+c))continue;
            let t=0;
            const track=[0,...meta(3,canal[4])];
            for(const x of lista){track.push(...vlq(x.t-t),...x.d);t=x.t;}
            tracks.push(trozo('MTrk',[...track,0,255,47,0]));
        }
        fs.writeFileSync(path.join(raiz,nombre+'.mid'),Buffer.concat([trozo('MThd',[0,1,...bytes(tracks.length,2),1,224]),...tracks]));
        const sr=44100,step=sr*60/bpm/480,n=Math.ceil(ev.at(-1).t*step+sr*1.36);
        const synth=new SpessaSynthProcessor(sr);
        await synth.ready;
        synth.soundBankManager.addSoundBank(banco,'Siloe');
        const l=new Float32Array(n),r=new Float32Array(n);
        let j=0;
        for(let i=0;i<n;i+=128){
            while(j<ev.length&&ev[j].t*step<=i+64)synth.processMessage(ev[j++].d);
            synth.process(l,r,i,Math.min(n-i,128));
        }
        const raw=new Float32Array(n*2);
        let pico=0;
        for(let i=0;i<n;i++){
            pico=Math.max(pico,Math.abs(l[i]),Math.abs(r[i]));
            raw[2*i]=l[i];raw[2*i+1]=r[i];
        }
        if(!(pico>0))throw Error('Señal inválida');
        const f=path.join(tmp,nombre);
        fs.writeFileSync(f+'.raw',raw);
        const entrada=['-hide_banner','-nostats','-y','-f','f32le','-ar','44100','-ac','2','-i',f+'.raw'];
        const pre='volume='+(0.87/pico)+',highpass=f=37,equalizer=f=230:t=q:w=1.3:g=-1.4,equalizer=f=8800:t=q:w=.8:g=1.3,acompressor=threshold=0.19:ratio=1.9:attack=16:release=140:makeup=1.3,afade=t=out:st='+(n/sr-.58)+':d=0.56';
        const filtro='loudnorm=I=-16:TP=-1.8:LRA=9';
        const res=spawnSync('ffmpeg',[...entrada,'-af',pre+','+filtro+':print_format=json','-f','null','-'],{stdio:['ignore','ignore','pipe']});
        if(res.status!==0)throw res.error||Error(res.stderr.toString());
        const nivel=JSON.parse(res.stderr.toString().split('[Parsed_loudnorm').at(-1).match(/\{[^}]+\}/)[0]);
        const ajuste=':linear=true:measured_I='+nivel.input_i+':measured_TP='+nivel.input_tp+':measured_LRA='+nivel.input_lra+':measured_thresh='+nivel.input_thresh+':offset='+nivel.target_offset;
        console.log(nombre,bpm,(n/sr).toFixed(1),nivel.input_i);
        execFileSync('ffmpeg',[...entrada,'-v','error','-af',pre+','+filtro+ajuste,'-ar','44100','-codec:a','libmp3lame','-b:a','224k','-metadata','artist=Tejo Siloé','-metadata','title='+nombre.slice(2).replaceAll('-',' '),path.join(raiz,nombre+'.mp3')]);
    }
    return {bloque,exportar};
}
