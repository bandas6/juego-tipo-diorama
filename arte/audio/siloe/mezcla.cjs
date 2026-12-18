// Banco de efectos de Tejo Siloé. Genera PCM mono de 24 kHz con Node, sin paquetes externos.
const fs=require('node:fs'), path=require('node:path');
const anterior=process.argv.includes('--version-b');
const out=path.join(__dirname,'../../../prototipo/SiloeUnity',anterior?'Logs/version-b':'Assets/Resources/Audio');
fs.mkdirSync(out,{recursive:true});
const sr=24000, tau=2*Math.PI, {sin,exp,abs,min,max,pow}=Math;
let seed=76341;
const rand=()=>((seed=Math.imul(1664525,seed)+1013904223>>>0)/4294967296);
const noise=()=>2*rand()-1, buffer=sec=>new Float32Array(Math.ceil(sec*sr));
function wave(a,name,dir=out){
    if(process.argv.includes('--mirador') && !/^(Meli|Toto|Luz|Beto|Vicky)/.test(name))return;
    const b=Buffer.alloc(44+a.length*2);
    b.write('RIFF'); b.writeUInt32LE(b.length-8,4); b.write('WAVEfmt ',8);
    b.writeUInt32LE(16,16); b.writeUInt16LE(1,20); b.writeUInt16LE(1,22);
    b.writeUInt32LE(sr,24); b.writeUInt32LE(sr*2,28); b.writeUInt16LE(2,32);
    b.writeUInt16LE(16,34); b.write('data',36); b.writeUInt32LE(b.length-44,40);
    for(let i=0;i<a.length;i++)b.writeInt16LE(Math.round(max(-1,min(1,a[i]))*32767),44+2*i);
    fs.writeFileSync(path.join(dir,name+'.wav'),b);
}
function add(dest,t0,duration,f){
    const i0=Math.round(t0*sr),n=min(dest.length-i0,Math.floor(duration*sr));
    for(let j=0;j<n;j++)dest[i0+j]+=f(j/sr,j/n,j);
}
function mix(dest,src,t,level=1){
    add(dest,t,src.length/sr,(_,u,j)=>level*src[j]);
}
function filter(freq){
    let value=0;
    const alpha=1-exp(-tau*freq/sr);
    return x=>value+=alpha*(x-value);
}
function band(low,high){
    const lp=filter(high),hp=filter(low);
    return x=>{const n=lp(x);return n-hp(n)};
}
function norm(a,peak=.86){
    let p=1e-6;
    for(const x of a)p=max(p,abs(x));
    return a.map(x=>x*peak/p);
}
function room(a,wet=.16){
    const dry=a.slice();
    for(const [ms,g,hz] of [[31,1,5100],[54,.74,3850],[88,.51,3000],[147,.31,2200],[203,.2,1600]]){
        let lp=filter(hz);
        add(a,ms/1000,a.length/sr,(t,u,j)=>lp(dry[j])*wet*g);
    }
    return a;
}
function finish(a,name,drive=1.5,peak=.86){
    const hi=filter(70);
    const x=norm(a).map((v,i)=>Math.tanh((v-hi(v))*drive)*min(1,i/8,(a.length-i)/450));
    wave(norm(x,peak),name);
}
function ring(a,t0,freq,decay,gain,drop=0){
    add(a,t0,decay*7,(t,u,j)=>sin(tau*(freq*t+drop*.016*(1-exp(-t/.016))))*gain*exp(-t/decay)*min(1,j/11));
}
function crack(a,t0,low,high,decay,gain){
    const cut=band(low,high);
    add(a,t0,decay*7,(t,u,j)=>cut(noise())*exp(-t/decay)*gain*min(1,j/6));
}
function steel(a,t,f,level,sustain){
    for(const [ratio,g,d] of [[1,.66,1],[1.56,.38,.85],[2.73,.29,.51],[3.22,.21,.42],[5.19,.12,.3]]){
        if(f*ratio<10000)ring(a,t,f*ratio,sustain*d,g*level);
    }
    crack(a,t,800,9700,.014,1.7*level);
    ring(a,t,296,.039,.5*level,211);
}
function earth(a,t,g){
    ring(a,t,121,.049,g*.88,185);
    crack(a,t,90,1400,.076,1.32*g);
    crack(a,t,1700,7800,.029,.62*g);
    for(let k=0;k<42;k++)crack(a,t+.19*rand()**2,450,1800+5500*rand(),.003+rand()*.009,g*rand()*.21);
}
function efectos(){
    let a=buffer(.66);
    earth(a,0,1);earth(a,.061,.21);finish(room(a),'Greda');
    a=buffer(.68);
    earth(a,0,.64);crack(a,.034,1200,6800,.098,.68);earth(a,.14,.27);finish(room(a),'Piso');
    a=buffer(.72);
    for(const [f,g] of [[192,.7],[365,.58],[614,.43],[1227,.24]])ring(a,0,f,.064,g,60);
    crack(a,0,120,8800,.023,1.54);ring(a,.067,206,.06,.25);earth(a,.155,.27);finish(room(a,.26),'Madera');
    for(const [nombre,f,d] of [['Bocin',610,.094],['Tejo',1160,.14],['Borde',820,.18]]){
        a=buffer(.88);steel(a,0,f,1,d);
        if(nombre==='Bocin'){
            steel(a,.052,774,.54,.064);ring(a,.088,167,.079,.65,48);earth(a,.101,.42);
        }else if(nombre==='Tejo'){
            steel(a,.017,886,.46,.087);earth(a,.126,.35);earth(a,.181,.23);
        }else earth(a,.19,.39);
        finish(room(a,.23),nombre,1.78);
    }
    a=buffer(.64);
    const aire=band(280,2350),grave=band(100,420);
    add(a,0,.53,(t,u)=>{let n=noise();return (aire(n)*.54+grave(n)*1.37+.038*sin(tau*(940*t-490*t*t)))*sin(Math.PI*pow(u,.59))**2*(1+.15*sin(tau*15*t))});
    finish(room(a,.12),'Vuelo',1.14);
    a=buffer(1.12);
    // Chasquido, cuerpo y reflexiones cortas del patio.
    crack(a,0,2000,11200,.009,3.1);crack(a,.003,180,7900,.062,2.2);
    ring(a,.005,101,.079,1.04,227);ring(a,.013,161,.091,.38,85);
    crack(a,.014,75,980,.14,2.7);crack(a,.045,360,2900,.145,.48);
    for(let j=0;j<21;j++)crack(a,.04+.36*rand(),340,4750,.019,rand()*.23);
    finish(room(a,.38),'Estallido',3.7);
    a=buffer(1.72);
    for(let k=0;k<5;k++){
        const f=780+rand()*490;
        let t=.04+rand()*.25,intervalo=.169+rand()*.154;
        for(let j=0;j<5 && t<1.37;j++){
            const g=(1-t*.45)*(.34+rand()*.44);
            crack(a,t,510,4800,.009,g);crack(a,t+.005,315,1250,.02,g*.78);
            ring(a,t,f,.009,g*.36);
            t+=intervalo+.034*noise();
        }
    }
    // Silbido corto que sube y cae por encima de las palmas.
    add(a,.145,.61,(t,u)=>.048*sin(tau*(1210*t+910*t*t-1090*t*t*t)+.33*sin(tau*12*t))*sin(Math.PI*u)**2);
    finish(room(a,.31),'Palmas',1.63);
    a=buffer(1.79);
    for(const [t,g,f] of [[0,.85,1950],[.12,.35,2440],[.59,.53,1730],[.648,.32,2000]]){
        ring(a,t,f,.105,g);ring(a,t,f*1.62,.066,g*.47);
        crack(a,t,1000,7900,.009,g);
    }
    earth(a,.88,.23);ring(a,.879,505,.051,.15);
    finish(room(a,.28),'Vasos',1.17);
    a=buffer(1.73);
    crack(a,0,1400,11000,.016,.62);ring(a,0,703,.042,.56,121);
    crack(a,.029,1900,8400,.22,.29);
    ring(a,.54,2270,.067,.37);ring(a,.62,1800,.052,.22);
    finish(room(a,.24),'Destape',1.27);
}
// Cada recorte tiene tiempo, tono y envolvente propios. La velocidad cambia
// dentro del sonido y respeta las irregularidades de la toma de campo.
function fuente(nombre){
    const b=fs.readFileSync(path.join(__dirname,'fuentes',nombre+'.wav'));
    if(b.toString('ascii',36,40)!=='data'||b.readUInt32LE(24)!==sr||b.readUInt16LE(22)!==1||b.readUInt16LE(34)!==16)
        throw Error('Se necesita PCM mono de 24 kHz y 16 bits: '+nombre);
    return Float32Array.from({length:(b.length-44)/2},(_,i)=>b.readInt16LE(44+i*2)/32768);
}
function recorte(dest,src,inicio,fin,t0,duracion,vol,curva=0,ataque=.015,salida=.038){
    if(min(inicio,fin,t0)<0 || max(inicio,fin)*sr>=src.length || (t0+duracion)*sr>dest.length || abs(curva)>=1)
        throw Error('Recorte fuera de rango');
    const a=buffer(duracion);
    const suave=filter(min(8700,8100*duracion/abs(fin-inicio)));
    add(a,0,duracion,(t,u)=>{
        const x=(inicio+(fin-inicio)*(u+curva*u*(1-u)))*sr;
        const i=Math.floor(x);
        const borde=min(1,t/ataque,(duracion-t)/salida);
        return suave(src[i]+(src[i+1]-src[i])*(x-i))*sin(borde*Math.PI/2)**2;
    });
    mix(dest,norm(a,vol),t0);
}
function personajesB(){
    const tr=fuente('Trino'), ch=fuente('Chillido'), gr=fuente('Grunido');
    const rr=fuente('Ronroneo'), ar=fuente('Arrullo');
    const sonidos={
        // El Flaco se arranca con un resoplido y acaba con un hipo.
        FlacoFiesta:[
            [gr,.025,.24,0,.145,.49,-.28],
            [tr,1.025,1.39,.082,.454,.89,-.26],
            [ch,4.08,4.36,.472,.238,.41,.36],
            [rr,.42,.93,.505,.257,.19,.19]
        ],
        FlacoSusto:[
            [rr,2.74,3.11,0,.115,.21,-.15],
            [ch,3.735,4.03,.035,.334,1,-.26],
            [ar,1,1.22,.13,.218,.41,-.28]
        ],
        FlacoPena:[
            [tr,1.575,1.735,0,.162,.58],
            [gr,.24,.015,.154,.348,.49,.24],
            [ch,4.05,3.755,.142,.438,.8,.28],
            [rr,2.81,3.47,.354,.35,.19,.31,.052,.11]
        ],
        // El Mono suelta una ráfaga corta, en tres tiempos distintos.
        MonoFiesta:[
            [tr,1.909,2.197,0,.233,.95,-.14],
            [tr,2.32,2.581,.207,.177,.76,.1],
            [ch,3.37,3.624,.344,.342,.55,.17],
            [tr,4.99,5.21,.45,.158,.56,.25]
        ],
        MonoSusto:[
            [tr,1.56,1.731,0,.122,.64],
            [ch,3.013,3.262,.091,.37,.64,-.05],
            [rr,1.73,2.14,.116,.24,.33]
        ],
        MonoPena:[
            [ch,4.012,3.736,0,.317,.64,.15],
            [tr,1.92,2.2,.226,.468,.88,.42],
            [rr,3.234,3.78,.374,.363,.22,.3,.04,.14]
        ],
        // A Don Gilberto se le corta la risa, con un fondo áspero.
        GilbertoFiesta:[
            [gr,.012,.181,0,.17,.58,-.25],
            [ar,3.249,3.54,0,.219,.62,-.31],
            [gr,.044,.221,.195,.229,.7,.23],
            [tr,3.11,3.38,.159,.478,.97,.24],
            [gr,.034,.214,.494,.187,.58,.38],
            [rr,2.81,3.6,.074,.67,.49,.35,.055,.11]
        ],
        GilbertoSusto:[
            [gr,.025,.294,0,.313,.65,-.24],
            [tr,2.792,3.02,.053,.424,.92,-.3],
            [rr,1.353,1.756,.384,.19,.21]
        ],
        GilbertoPena:[
            [gr,.186,.023,0,.26,.53,.25],
            [rr,2.684,3.65,.083,.681,.74,.29,.045,.16],
            [ch,4.371,4.076,.195,.495,.49,.27]
        ],
        // Marleny engancha el arrullo a dos pequeñas risas de aire.
        MarlenyFiesta:[
            [tr,4.827,4.964,0,.129,.66,-.16],
            [ar,3.734,4.739,.053,.641,.54,-.12,.041,.066],
            [tr,6.284,6.64,.144,.354,.91,-.13],
            [rr,3.17,3.9,.083,.47,.19,-.09,.027,.11],
            [tr,5.29,5.57,.502,.226,.54,.27]
        ],
        MarlenySusto:[
            [ch,4.436,4.721,0,.258,.69,-.19],
            [ar,1.37,1.988,.035,.391,.74,-.15],
            [tr,4.797,4.95,.335,.119,.41,.13]
        ],
        MarlenyPena:[
            [tr,2.315,2.58,0,.269,.65,.3],
            [ar,6.985,6.075,.121,.659,.51,.35,.06,.13],
            [rr,3.31,4.103,.287,.46,.25,.31,.073,.15]
        ]
    };
    for(const [nombre,tomas] of Object.entries(sonidos)){
        const a=buffer(1.08);
        for(const toma of tomas)recorte(a,...toma);
        finish(room(a,.11),nombre,1.32);
    }
}
// Ajustes por toma medidos con EBU R128 para que un suspiro no tape la mecha.
// [saturación suave, pico máximo] para las dos variantes de cada gesto.
const mezclaGrada={
    FlacoFiesta:[[1.95,.86],[2.48,.86]],
    FlacoSusto:[[1.52,.86],[1.3,.61]],
    FlacoPena:[[1.23,.59],[1.23,.76]],
    MonoFiesta:[[1.42,.86],[1.23,.86]],
    MonoSusto:[[1.23,.74],[1.34,.69]],
    MonoPena:[[1.23,.74],[1.23,.54]],
    GilbertoFiesta:[[2.42,.86],[2.66,.86]],
    GilbertoSusto:[[1.23,.77],[1.23,.69]],
    GilbertoPena:[[1.23,.69],[1.23,.66]],
    MarlenyFiesta:[[1.23,.72],[1.23,.84]],
    MarlenySusto:[[1.23,.47],[1.23,.52]],
    MarlenyPena:[[1.23,.40],[1.23,.48]]
};
function personajesPatio(){
    const gestos=require('./gestos.cjs');
    const tomas=new Map();
    for(const [nombre,variantes] of Object.entries(gestos)){
        variantes.forEach((capas,i)=>{
            const a=buffer(1.08);
            for(const [toma,desde,hasta,...parametros] of capas){
                if(!tomas.has(toma))tomas.set(toma,fuente('Humanas/'+toma));
                const audio=tomas.get(toma);
                recorte(a,audio,desde,hasta??(audio.length-2)/sr,...parametros);
            }
            const nivel=mezclaGrada[nombre]?.[i];
            if(nivel)finish(room(a,.097),nombre+(i?i+1:''),...nivel);
            else{
                // Igualar la energía de cada gesto nuevo, conservando margen en los picos.
                const audio=room(a,.097);
                const rms=Math.sqrt(audio.reduce((s,x)=>s+x*x,0)/audio.length);
                const objetivo=nombre.endsWith('Fiesta')?.101:nombre.endsWith('Pena')?.071:.076;
                finish(audio,nombre+(i?i+1:''),1.23,min(.85,objetivo/(rms*1.23)));
            }
        });
    }
}
function ambiente(){
    const patio=buffer(21);
    const brisa=band(148,520), fondo=band(240,2450);
    add(patio,0,21,(t,u)=>.07*brisa(noise())*(1+.34*sin(4*Math.PI*u))+.009*fondo(noise()));
    for(let k=0;k<10;k++){
        const base=1.2+k*1.89+rand()*.39;
        for(let j=0;j<3+k%3;j++){
            const f=3170+195*sin(k*2.2);
            add(patio,base+j*.085,.065,(t,u)=>.009*sin(tau*f*t)*sin(Math.PI*u)**2*(.7+.3*sin(238*t)));
        }
    }
    for(let k=0;k<2;k++){
        const f=89+rand()*18;
        add(patio,3+k*10,4.6,(t,u)=>sin(Math.PI*u)**2*(.029*sin(tau*(f*t+3.7*t*t))+.018*sin(tau*(2*f*t+7.4*t*t))));
    }
    for(let j=0;j<patio.length;j++)patio[j]*=min(1,j/(.09*sr),(patio.length-j)/(.09*sr));
    wave(norm(patio),'Patio');
}
efectos();
if(anterior)personajesB();else personajesPatio();
ambiente();
