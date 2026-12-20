// Exportar el rótulo de la maqueta y sus pictogramas. Requiere Playwright y Chrome.
const {chromium}=require("playwright");
const {pathToFileURL}=require('node:url'), path=require('node:path');
(async()=>{
 const br=await chromium.launch({channel:'chrome',headless:true});
 try{
   const p=await br.newPage({viewport:{width:390,height:844},deviceScaleFactor:3});
   await p.goto(pathToFileURL(path.join(__dirname,'index.html')).href);
   await p.evaluate(()=>{document.body.innerHTML='<div id="pieza"></div>';});
   await p.addStyleTag({content:'html,body{background:none}#pieza{position:absolute;left:0;top:0}.logo{left:15px;top:8px}#pieza>svg{width:42px;color:white;margin:3px}'});
   for(const id of ['cali','llave','casa','mapa','copa']){
     const logo=id==='cali';
     await p.evaluate(i=>{document.querySelector('#pieza').innerHTML=i==='cali'?'<div class="logo">Cali<small>Duelo de barrios</small></div>':ico(i)},id);
     await p.evaluate(()=>document.fonts.ready);
     await p.screenshot({path:path.join(__dirname,'../../../prototipo/SiloeUnity/Assets/Resources/Verbena/',id+'.png'),omitBackground:true,clip:{x:0,y:0,width:logo?210:48,height:logo?130:48}});
   }
 }finally{await br.close()}
})();
