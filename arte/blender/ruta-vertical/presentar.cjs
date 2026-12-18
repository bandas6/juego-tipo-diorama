// Preparar los recorridos con FFmpeg y hacer una copia HTML portátil para el teléfono.
const {execFileSync}=require('node:child_process')
const fs=require('node:fs'),path=require('node:path')
process.chdir(__dirname)
const tmp='../../../prototipo/SiloeUnity/Logs/RutaVertical/'
fs.mkdirSync(tmp,{recursive:true})
const labels=['Colombia en miniatura','La ruta de los juegos','Colombia viva','De patio en patio']
const letters=Array.from('ABCD')
const font='../../../prototipo/SiloeUnity/Assets/Resources/Bungee.ttf'
function ffmpeg(...args){
 execFileSync('ffmpeg',['-y','-v','error',...args],{stdio:'inherit'})
}
if(!process.argv.includes('--solo-html')){
 for(const l of letters){
  const src=tmp+l+'/Mapa-'
  if(!fs.existsSync(src+'0193.png'))throw new Error('Falta el final del recorrido '+l)
  ffmpeg('-framerate','24','-start_number','1','-i',src+'%04d.png','-frames:v','193','-c:v','libx264','-threads','6','-pix_fmt','yuv420p','-crf','22','-preset','medium','-g','14','-movflags','+faststart',l+'.mp4')
 }
 for(const video of [false,true]){
  const filters=letters.map((l,i)=>{
   return '['+i+':v]scale=460:950:flags=lanczos,pad=476:1032:8:72:color=0x24152e,'+
   'drawbox=x=10:y=12:w=46:h=46:color=0xffc22a:t=fill,'+
   'drawtext=fontfile='+font+':text='+l+':fontsize=26:x=33-tw/2:y=35-th/2:fontcolor=0x251331,'+
   'drawtext=fontfile='+font+':text='+labels[i]+':fontsize=23:x=74:y=35-th/2:fontcolor=0xfff4d8['+l+']'
  })
  filters.push('[A][B][C][D]hstack=inputs=4[out]')
  ffmpeg(...letters.flatMap(l=>['-i',l+(video?'.mp4':'.png')]),'-filter_complex',filters.join(';'),'-map','[out]',...(video?
    ['-c:v','libx264','-threads','6','-pix_fmt','yuv420p','-crf','21','-preset','fast','-movflags','+faststart','Recorrido.mp4']:
    ['-frames:v','1','Comparacion.png']))
 }
}
let h=fs.readFileSync('Comparar.html','utf8')
function uri(type,file){return 'data:'+type+';base64,'+fs.readFileSync(file).toString('base64')}
h=h.replace(font,uri('font/ttf',font))
for(const [ext,mime] of [['mp4','video/mp4'],['png','image/png']]){
 const list=JSON.stringify(letters.map(l=>uri(mime,l+'.'+ext)))
 h=h.replace("'+id+'."+ext,"'+"+list+"[i]+'")
}
fs.writeFileSync(path.join(tmp,'Cali-Salento.html'),h)
console.log('Comparador autónomo listo')
