// Seis ambientes originales sin diálogo. Síntesis mono, sin muestras externas.
import {execFileSync} from 'node:child_process';
import fs from 'node:fs';
import {fileURLToPath} from 'node:url';
const archivo=s=>fileURLToPath(new URL(s,import.meta.url));
const dir=archivo('../../../prototipo/SiloeUnity/Assets/Resources/Ambientes/');
fs.mkdirSync(dir,{recursive:true});
const hz=24000,duracion=24,n=hz*duracion,tau=2*Math.PI;
const {sin,exp,abs}=Math;
let estado=15721;
const azar=()=>((estado=Math.imul(1664525,estado)+1013904223>>>0)/4294967296);
const ruido=()=>2*azar()-1;
let pista;
function evento(t,d,f){
 const k=Math.round(t*hz);
 for(let i=0;i<d*hz;i++)pista[(i+k)%n]+=f(i/hz,i/(d*hz));
}
function banda(low,high){
 let a=0,b=0;
 const alfa=1-exp(-tau*high/hz),beta=1-exp(-tau*low/hz);
 return ()=>{a+=alfa*(ruido()-a);b+=beta*(a-b);return a-b;};
}
function brisa(){
 const grave=banda(120,490),hojas=banda(840,4600),rumor=banda(350,1300);
 evento(0,24,t=>.074*grave()*(.78+.35*sin(1.21*t))+.004*hojas()*(1+.53*sin(.78*t))+.008*rumor());
 for(const t of [1,9,16.5]){
   const f=72+azar()*30;
   evento(t,6,(u,v)=>sin(Math.PI*v)**3*(.034*sin(tau*(f*u+1.32*u*u))+.016*sin(tau*(f*2*u+2.64*u*u))));
 }
}
function golpe(t,hz,energia,caida,timbre){
 for(const [r,a] of timbre){
   const f=hz*r;
   evento(t,caida*6,u=>energia*a*(1-exp(-u*570))*exp(-u*(.91+.17*r)/caida)*sin(tau*f*u));
 }
}
function ave(t,f){
 for(let i=0;i<3;i++){
   const base=f*(i===1?1.24:1);
   evento(t+i*.249,i===2?.33:.177,(u,v)=>.037*sin(Math.PI*v)**2*sin(tau*(base*u+420*u*u)+1.8*sin(u*29)));
 }
}
const madera=[[1,1],[1.78,.53],[2.68,.31],[3.71,.18]];
function loma(){
 for(const t of [.45,6.71,12.7,17.4,21])ave(t,1380+480*azar());
 for(const t of [3.5,13.8]){
   for(let i=0;i<5;i++){
     const u=t+.37*i;
     golpe(u,240+azar()*30,.057,.043,madera);
     const pie=banda(440,2000);
     evento(u,.18,(s,v)=>.21*pie()*exp(-s*32)*(1-exp(-s*140)));
   }
 }
 for(const t of [2.5,9.16,19.6]){
   golpe(t,1365,.081,.23,[[1,1],[2.67,.34],[3.8,.15]]);
   golpe(t+.212,1680,.075,.18,[[1,1],[2.74,.27]]);
 }
}
function mercado(){
 const puesto=banda(200,680),aire=banda(610,1070);
 evento(0,24,t=>.084*puesto()*(.72+.31*sin(3*t))+.026*aire()*(.74+.23*sin(2*t)));
 for(const t of [.8,8.13,15.12,20.1]){
   const bolsa=banda(2700,7900);
   evento(t,1.44,(u,v)=>bolsa()*.062*abs(sin(14*u))**4*sin(Math.PI*v));
   golpe(t+.07,157,.17,.056,madera);
   golpe(t+.162,193,.12,.055,madera);
   for(let i=0;i<5;i++)golpe(t+.17+.19*i+azar()*.11,273+azar()*96,.094,.046,madera);
 }
 for(const t of [2.41,10,18.36]){
   const ruedas=banda(90,330);
   evento(t,2,(u,v)=>.29*ruedas()*sin(Math.PI*v)**2*(.81+.19*sin(63*u)));
   for(let j=0;j<10;j++)golpe(t+j*.163+.026*azar(),570+80*azar(),.026,.024,madera);
 }
 for(const t of [4.3,13.2,22.5]){
   for(const d of [0,.147])golpe(t+d,948,.096,.29,[[1,1],[1.996,.43],[3.02,.23]]);
 }
}
function noche(){
 for(let i=0;i<32;i++){
   const t=azar()*24, f=2560+azar()*1030;
   for(let j=0;j<3+i%3;j++)evento(t+j*.072,.058,(u,v)=>.024*sin(Math.PI*v)**2*sin(tau*f*u)*(.68+.32*sin(412*u)));
 }
 for(const t of [2.1,5.31,17.6]){
   for(const eco of [0,.19,.355]){
      golpe(t+eco,392,.064*(eco===0?1:eco===.19?.22:.12),1.19,
        [[.5,.44],[1,1],[1.194,.49],[1.509,.42],[2.006,.76],[2.72,.22],[3.04,.13]]);
   }
 }
 const jardin=banda(1900,7400);
 for(const t of [.2,10,20])evento(t,3.5,(u,v)=>.014*jardin()*sin(Math.PI*v)**2*(.73+.27*sin(8*u)));
}
function flores(){
 for(const t of [.95,3.3,12.8,15.3,21.9])ave(t,1160+azar()*860);
 for(const t of [4.2,16.2]){
   const rodar=banda(88,430),aire=banda(460,1780);
   evento(t,6,(u,v)=>sin(Math.PI*v)**2*(.28*rodar()+.038*aire()+.019*sin(tau*(245*u-2.5*u*u))));
   for(let i=0;i<12;i++)
     golpe(t+i*.46,156+azar()*22,.064*sin(Math.PI*i/12),.072,madera);
 }
}
function cerros(){
 const lluvia=banda(1400,7100),canal=banda(410,2200);
 evento(0,24,t=>lluvia()*(.018+.006*sin(t*tau/12))+.019*canal());
 for(let i=0;i<460;i++){
   const f=580+azar()*1700;
   evento(azar()*24,.074,u=>.044*exp(-u*84)*(1-exp(-u*520))*sin(tau*f*(u+4*u*u)));
 }
 for(const t of [5,16.2]){
   const rueda=banda(340,1900);
   evento(t,3.7,(u,v)=>.086*rueda()*sin(Math.PI*v)**3);
   for(const dt of [0,.133])golpe(t+1.22+dt,1280,.064,.32,[[1,1],[2.52,.42],[3.91,.19]]);
 }
}
function muelle(){
 for(let i=0;i<6;i++){
   const ola=banda(95,690),espuma=banda(910,5700);
   evento(4*i,5.7,(u,v)=>.24*ola()*sin(Math.PI*v)**2+.055*espuma()*sin(Math.PI*v)**3*(.69+.19*sin(7*u)));
 }
 for(const t of [1,7.9,14.6,21.1]){
   golpe(t,134,.094,.12,madera);
   golpe(t+.35,180,.043,.17,madera);
   evento(t+.18,.56,(u,v)=>.025*sin(Math.PI*v)**2*sin(tau*(442*u+102*u*u)+1.8*sin(32*u)));
 }
}
const viaje=process.argv.includes('--gira');
const ambientes=viaje?{Flores:flores,Cerros:cerros,Muelle:muelle}:{Loma:loma,Plaza:mercado,Terraza:noche};
for(const [id,paisaje] of Object.entries(ambientes)){
 pista=new Float32Array(n);
 brisa();paisaje();
 let suma=0;
 for(let i=0;i<n;i++)suma+=pista[i]*pista[i];
 const ganancia=.088/Math.sqrt(suma/n);
 for(let i=0;i<n;i++)pista[i]=.91*Math.tanh(ganancia*pista[i])*Math.min(1,i/750,(n-i-1)/750);
 execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar',String(hz),'-ac','1','-i','pipe:0',
   '-c:a','libvorbis','-q:a','4',dir+id+'.ogg'],{input:Buffer.from(pista.buffer)});
}
// Muestra de los tres ambientes aislados, en el orden de la ruta.
const clips=Object.keys(ambientes);
execFileSync('ffmpeg',['-v','error','-y',...clips.flatMap(id=>['-i',dir+id+'.ogg']),'-filter_complex',
 clips.map((_,i)=>'['+i+':a]atrim=0:7,afade=in:d=0.1,afade=out:st=6.6:d=0.4[a'+i+']').join(';')+
 ';[a0][a1][a2]concat=n=3:v=0:a=1','-b:a','112k',archivo(viaje?'Viaje-Ambientes.mp3':'Ambientes.mp3')]);
