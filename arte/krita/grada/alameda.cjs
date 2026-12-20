// Empaquetar las cinco fichas para el marcador, la ruta y la tarima.
const {chromium}=require('playwright'),path=require('node:path'),fs=require('node:fs');
const imagen=nombre=>'data:image/png;base64,'+fs.readFileSync(path.join(__dirname,nombre+'.png')).toString('base64');
const destino=path.resolve(__dirname,'../../../prototipo/SiloeUnity/Assets/Resources/Verbena');
(async()=>{
 const b=await chromium.launch({channel:'chrome',headless:true});
 try{
  const p=await b.newPage();
  const mirador=process.argv.includes('--mirador');
  const norte=process.argv.includes('--norte');
  const salento=process.argv.includes('--salento');
  const originales=norte?[imagen('Norte')]:salento?[imagen('Salento')]:mirador?[imagen("Mirador"),imagen("Finalistas")]:[imagen("Alameda"),imagen("Invitados")];
  for(const id of (norte?[18,19]:salento?[16,17]:mirador?[11,12,13,14,15]:[6,7,8,9,10]))for(const tipo of ['cuerpo','cara','medalla']){
   const datos=await p.evaluate(async({png,id,tipo,mirador})=>{
    const atlas=new Image();atlas.src=png;await atlas.decode();
    const lienzo=document.createElement('canvas'),g=lienzo.getContext('2d');
    const [x,y,ancho,diametro]=id>=18?[[351,192,378,460],[897,224,376,448]][id-18]:id>=16?[[365,211,403,496],[907,205,396,480]][id-16]:id>=11?
     [[219,194,303,391],[711,175,311,395],[1203,203,331,407],[285,205,392,480],[863,241,374,489]][id-11]:[[263,264,371,496],[919,242,371,496],[291,195,315,407],[769,191,314,407],[1265,241,313,421]][id-6];
    if(tipo==='cuerpo'){
     lienzo.width=384;lienzo.height=768;
     const lado=id>=14 || id<8?627:512;
     const inicio=id>=18?lado*(id-18):id>=16?lado*(id-16):mirador?[0,480,990,0,627][id-11]:lado*(id<8?id-6:id-8);
     g.drawImage(atlas,inicio,0,lado,lado*2,0,0,384,768);
     if(mirador || id>=16){
      const a=g.getImageData(0,0,384,768).data;
      for(let y=0;y<768;y++)for(const x of [0,383])
       if(a[(384*y+x)*4+3]>128)throw Error('Revisar borde del cuerpo '+id);
     }
    }else{
     const m=tipo==='medalla';
     lienzo.width=lienzo.height=m?384:192;
     g.scale(lienzo.width/384,lienzo.width/384);
     if(m){
      for(const [r,c] of [[192,'#231127'],[183,'#ffcf20'],[175,'#21112a'],[169,'#fff1ad']]){
       g.fillStyle=c;g.beginPath();g.arc(192,192,r,0,Math.PI*2);g.fill();
      }
      g.beginPath();g.arc(192,192,166,0,Math.PI*2);g.clip();
     }
     g.fillStyle=['#ff5170','#ffbc01','#1bd5c0','#ffaf25','#fc5b58','#20d3ca','#ffc124','#ff9144','#ffd248','#27ddd0','#12c1b5','#ffbb2c','#20ccac','#ff9155'][id-6];g.fillRect(0,0,384,384);
     g.fillStyle='#63132750';
     for(let j=0;j<40;j++)for(let k=0;k<40;k++){
      g.beginPath();g.arc(10*k+5*(j%2),10*j,2.6,0,Math.PI*2);g.fill();
     }
     const w=m?diametro:ancho;
     g.drawImage(atlas,x-w/2,y-w/2,w,w,0,0,384,384);
    }
    return lienzo.toDataURL().split(',')[1];
   },{id,tipo,mirador,png:originales[norte||salento?0:mirador?(id<14?0:1):id<8?0:1]});
   fs.writeFileSync(path.join(destino,tipo+id+'.png'),Buffer.from(datos,'base64'));
  }
 }finally{await b.close();}
})();
