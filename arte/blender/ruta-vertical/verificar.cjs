// Ensayo del comparador con ratón, pantalla táctil y reproducción en Chrome.
const {chromium}=require('playwright'),path=require('node:path'),assert=require('node:assert/strict')
const {pathToFileURL}=require('node:url')
const logs=path.resolve(__dirname,'../../../prototipo/SiloeUnity/Logs/RutaVertical')
;(async()=>{
 const browser=await chromium.launch({channel:'chrome',headless:true})
 try{
  for(const [width,height,unico] of [[1440,900,false],[360,800,true],[320,568,false],[390,844,false]]){
   const p=await browser.newPage({viewport:{width,height},hasTouch:width<600})
   const errors=[]
   p.on('pageerror',e=>errors.push(e.message))
   await p.goto(pathToFileURL(unico?path.join(logs,'Cali-Salento.html'):path.join(__dirname,'Comparar.html')).href)
   await p.waitForFunction(()=>[...document.querySelectorAll('video')].every(v=>v.readyState>=2),null,{timeout:15000})
   await p.evaluate(()=>document.fonts.ready)
   assert.deepEqual(errors,[])
   const layout=await p.evaluate(()=>[document.documentElement.scrollWidth,document.documentElement.scrollHeight,[...document.images].filter(i=>i.naturalWidth>0).length])
   console.log(width,height,layout)
   await p.screenshot({path:path.join(logs,'Prueba'+width+'.png')})
   assert.equal(layout[2],4)
   assert(layout[0]<=width && layout[1]<=height+1)
   await p.click('#go')
   await p.waitForFunction(()=>Number(document.querySelector('input').value)>6)
   await p.click('#go')
   const r=await p.locator('main').boundingBox()
   if(width>600){
    await p.mouse.move(width/2,r.y+r.height*.2)
    await p.mouse.down()
    await p.mouse.move(width/2,r.y+r.height*.64,{steps:7})
    await p.mouse.up()
   }else{
    const c=await p.context().newCDPSession(p)
    await c.send('Input.dispatchTouchEvent',{type:'touchStart',touchPoints:[{x:width*.5,y:r.y+r.height*.2}]})
    await c.send('Input.dispatchTouchEvent',{type:'touchMove',touchPoints:[{x:width*.5,y:r.y+r.height*.64}]})
    await c.send('Input.dispatchTouchEvent',{type:'touchEnd',touchPoints:[]})
    await p.locator('nav button').last().click()
   }
   await p.waitForFunction(()=>[...document.querySelectorAll('video')].every(v=>v.currentTime>4 && !v.seeking),null,{timeout:5000})
   await p.screenshot({path:path.join(logs,'Mover'+width+'.png')})
   await p.click('#end')
   await p.waitForFunction(()=>[...document.querySelectorAll('video')].every(v=>v.currentTime===8 && !v.seeking))
   await p.click('#start')
   await p.click('#full')
   assert.equal(await p.locator('body').getAttribute('class'),'overview')
   assert.deepEqual(errors,[])
   await p.close()
  }
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
