// Uso local: node docs/ux/portatil.cjs. Genera un HTML para llevar al móvil sin servidor.
const fs = require('node:fs')
const path = require('node:path')
const game = path.resolve(__dirname, '../../prototipo/SiloeUnity')
const assets = path.join(game, 'Assets/Resources')
const inline = (file, type) => 'data:' + type + ';base64,' + fs.readFileSync(file).toString('base64')
const icons = Object.fromEntries(['cali','copa','llave','casa','mapa','pincel','banderas',
  ...[0,1,2,3,6,7].map(i => 'medalla' + i)].map(key =>
  [key,inline(path.join(assets,'Verbena',key+'.png'),'image/png')]))
const html = fs.readFileSync(path.join(__dirname,'ruta.html'),'utf8')
  .replace('cali-maqueta.webp', inline(path.join(__dirname,'cali-maqueta.webp'),'image/webp'))
  .replace('../../prototipo/SiloeUnity/Assets/Resources/Bungee.ttf',inline(path.join(assets,'Bungee.ttf'),'font/ttf'))
  .replace(/^const art=.*$/m,'const icons='+JSON.stringify(icons)+'\nconst art=id=>icons[id]')
if (html.includes('../../prototipo/')) throw new Error('Quedaron referencias externas')
const out = path.join(game,'Logs','De-patio-en-patio.html')
fs.mkdirSync(path.dirname(out),{recursive:true})
fs.writeFileSync(out,html)
console.log(out)
