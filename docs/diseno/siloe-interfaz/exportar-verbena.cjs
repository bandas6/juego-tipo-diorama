// Desde la raíz, con Playwright y Chrome disponibles. Solo exporta piezas de la interfaz.
// La cámara, el escenario, las animaciones y los datos de la partida pertenecen a Unity.
const {chromium}=require('playwright');
const {pathToFileURL}=require('node:url');
const path=require('node:path'),fs=require('node:fs');
const out=path.resolve(__dirname,'../../../prototipo/SiloeUnity/Assets/Resources/Verbena');
async function exportar(){
 const browser=await chromium.launch({headless:true,channel:'chrome'});
 try{
  fs.mkdirSync(out,{recursive:true});
  const page=await browser.newPage({viewport:{width:390,height:844},deviceScaleFactor:2});
  await page.goto(pathToFileURL(path.join(__dirname,'index.html')).href);
  await page.evaluate(()=>{document.body.className='';document.body.innerHTML='<div id="pieza"></div>';});
  await page.addStyleTag({content:`
   body,html,#pieza.phone {background:transparent;overflow:hidden;border-radius:0;box-shadow:none}
   #pieza.phone{inset:0;transform:none;height:844px;width:390px}
   #pieza>.face{width:96px;left:0;top:0}
   #pieza .ribbon{width:100%}
   #pieza>.icono{display:grid;place-items:center;width:64px;height:64px;color:#ffca2e}
  `});
  async function pieza(nombre,tipo,x,y,width,height,i=0){
   await page.evaluate(async({tipo,i})=>{
    const el=document.querySelector('#pieza');
    el.className='phone A v1';
    const piezas={
     fondo:'<div class="deco"><div class="sparks">'+sparks+'</div></div>',
     banderas:flags(), aviso:sign(), patio:'<div class="lugar">'+ribbon('EL PATIO DE SILOÉ')+'</div>',
     titulo:'<h2>Elige tu personaje</h2>',
     medalla:'<div class="medal">'+face(i%6)+'</div>', cara:face(i%6), cinta:ribbon(i<6?names[i]:['NINA','LUCHO','EL COSTE','EL TUREÑO','JAVIER EL PAISA','MELI','TOTO','DOÑA LUZ','BETO','VICKY'][i-6]),
     jugar:btn('2','¡A jugar!'), revancha:btn('2','Revancha','repeat'), boton:action('2','cta',''),
     victoria:'<div class="win">¡Ganaste!</div>', derrota:'<div class="win">¡Perdiste!</div>', empate:'<div class="win">¡Empate!</div>',
     corona:'<div class="icono">'+ico('crown',62)+'</div>', cambio:'<div class="icono">'+ico('swap',54)+'</div>',
     flecha:'<div class="icono">'+ico('down',56)+'</div>',volver:'<div class="icono" style="color:#201428">'+ico('back',50)+'</div>',
     listo:'<div class="icono" style="color:#201428">'+ico('check',52)+'</div>'
    };
    if(['aviso','banderas','patio','jugar','revancha'].includes(tipo))el.className='phone A v0';
    el.innerHTML=piezas[tipo];
    await Promise.all(Array.from(document.images,n=>n.decode()));
    await document.fonts.ready;
   },{tipo,i});
   await page.screenshot({path:path.join(out,nombre+'.png'),omitBackground:true,clip:{x,y,width,height}});
  }
  if(process.argv.includes('--mirador')){
   for(let i=11;i<16;i++)await pieza('cinta'+i,'cinta',0,430,390,106,i);
   return;
  }
  for(let i=6;i<11;i++)await pieza('cinta'+i,'cinta',0,430,390,106,i);
  if(process.argv.includes('--alameda'))return;
  for(const [key,rect] of Object.entries({
   fondo:[0,0,390,844],banderas:[0,0,390,100],aviso:[12,52,366,228],patio:[0,506,390,94],titulo:[0,87,390,90],
   jugar:[24,665,342,100],revancha:[24,665,342,100],boton:[14,686,362,100],
   victoria:[0,67,390,130],derrota:[0,67,390,130],empate:[0,67,390,130],
   corona:[0,0,64,64],cambio:[0,0,64,64],flecha:[0,0,64,64],volver:[0,0,64,64],listo:[0,0,64,64]
  }))await pieza(key,key,...rect);
  for(let i=0;i<6;i++){
   await pieza('medalla'+i,'medalla',47,185,296,296,i);
   await pieza('cara'+i,'cara',0,0,96,96,i);
   await pieza('cinta'+i,'cinta',0,430,390,106,i);
  }
 }finally{await browser.close()}
}
exportar().catch(e=>{console.error(e);process.exitCode=1});
