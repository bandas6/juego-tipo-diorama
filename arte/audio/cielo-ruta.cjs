// Tres ambientes originales en bucle. node arte/audio/cielo-ruta.cjs
const path=require('node:path'), {execFileSync}=require('node:child_process')
const rate=24000,n=rate*18, tau=2*Math.PI
let seed=18273
const azar=()=> (seed=(Math.imul(seed,1664525)+1013904223)>>>0)/4294967296
for(const [id,nombre] of ['Manana','Ocaso','Grillos'].entries()){
  const s=new Float64Array(n)
  let viento=0,hojas=0,grave=0
  for(let k=0;k<n;k++){
    const x=azar()-.5
    viento+=.06*(x-viento); hojas+=.22*(x-hojas);grave+=.012*(viento-grave)
    s[k]=(.26+.1*Math.sin(4*tau*k/n)+.05*Math.cos(9*tau*k/n))*
        (viento-grave+.21*(hojas-viento))*(id==2?.6:1)
  }
  function trino(t,d,f,fin,a,curva=0){
    let p=0
    for(let i=0;i<d*rate;i++){
      const u=i/(d*rate),env=Math.sin(u*Math.PI)**1.7
      p+=tau*(f+(fin-f)*u+curva*Math.sin(u*Math.PI))/rate
      s[(Math.floor(t*rate)+i)%n]+=a*env*(Math.sin(p)+.11*Math.sin(2*p))
    }
  }
  if(id===0){
    for(let t of [.3,3.7,8.1,12.3,14.7]){
      const f=1500+azar()*850
      trino(t,.22,f,f*1.35,.089,235)
      trino(t+.235,.14,f*1.32,f,.073,180)
      if(azar()>.35)trino(t+.45,.19,f*1.21,f*.85,.048,220)
    }
  }else if(id===1){
    for(let t of [1.2,7.4,14.3]){
      trino(t,.32,765,650,.087,92);trino(t+.38,.51,631,538,.057,104)
    }
    for(let i=0;i<8;i++)for(let k=0;k<3;k++)trino(i*2.2+.07*k,.06,3250,3320,.018)
  }else{
    for(let i=0;i<26;i++){
      let t=i*.684+.1*azar(),f=3380+azar()*210
      for(let j=0;j<4;j++)trino(t+.048*j,.036,f,f+82,.026+azar()*.024)
    }
    for(let i=0;i<8;i++)trino(.9+i*2.19,.19,1850,2070,.029,40)
  }
  const buf=Buffer.alloc(n*2)
  for(let i=0;i<n;i++){
    const v=s[i]*Math.min(1,i/480,(n-1-i)/480)*2.15
    if(Math.abs(v)>.99)throw Error('Saturación')
    buf.writeInt16LE(Math.round(v*32767),i*2)
  }
  const dest=path.resolve(__dirname,'../../prototipo/SiloeUnity/Assets/Resources/Ambientes',nombre+'.ogg')
  execFileSync('ffmpeg',['-v','error','-y','-f','s16le','-ar',String(rate),'-ac','1','-i','pipe:0','-c:a','libvorbis','-q:a','5',dest],{input:buf})
}
