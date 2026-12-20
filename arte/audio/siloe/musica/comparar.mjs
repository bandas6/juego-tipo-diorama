import {execFileSync,spawnSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';
const cwd=fileURLToPath(new URL('.',import.meta.url));
const canciones=['A-Salsa-de-esquina','B-Verbena-de-barrio','C-Salsa-caricaturesca'];
const compases=[103,96,114].map(bpm=>4*4*60/bpm);
const cortes=compases.map((dur,i)=>'['+i+':a]atrim=duration='+dur+',asetpts=PTS-STARTPTS,afade=t=out:st='+(dur-.29)+':d=0.28,apad=whole_dur=10,atrim=duration=10[m'+i+']');
execFileSync('ffmpeg',['-v','error','-y',...canciones.flatMap(s=>['-i',s+'.mp3']),
    '-filter_complex',cortes.join(';')+';[m0][m1][m2]concat=n=3:v=0:a=1[mezcla]','-map','[mezcla]',
    '-metadata','artist=Tejo Siloé','-metadata','title=La rocola de Siloé • A / B / C','-b:a','224k','Siloe-ABC.mp3'],{cwd});
for(const f of [...canciones,'Siloe-ABC']){
    const report=spawnSync('ffmpeg',['-hide_banner','-nostats','-i',f+'.mp3','-af','ebur128=peak=true:framelog=verbose','-f','null','-'],{cwd,stdio:['ignore','ignore','pipe']});
    if(report.status)throw Error(report.stderr.toString());
    console.log(f,report.stderr.toString().split('Summary:').at(-1).replace(/\s+/g,' '));
}
