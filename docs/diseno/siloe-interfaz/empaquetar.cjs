// Crea una copia portátil del comparador sin referencias externas.
const fs=require("node:fs"),path=require("node:path");
const leer=n=>fs.readFileSync(path.join(__dirname,n),"utf8");
const fuente=f=>"data:font/woff2;base64,"+fs.readFileSync(path.join(__dirname,f)).toString("base64");
const css=leer("estilos.css").replace(/url\((arte\/[^)]+)\)/g,(_,ruta)=>"url("+fuente(ruta)+")");
const archivos=fs.readdirSync(path.join(__dirname,"arte"));
const medios=Object.fromEntries(archivos.filter(n=>/\.(png|ogg)$/.test(n)).map(n=>[n,"data:"+(n.endsWith(".png")?"image/png":"audio/ogg")+";base64,"+fs.readFileSync(path.join(__dirname,"arte",n)).toString("base64")]));
const licencias=archivos.filter(n=>n.endsWith('.txt')).map(n=>leer('arte/'+n)).join('\n');
const script=leer("interfaz.js").replace("const asset=f=>'arte/'+f;",()=> "const medios="+JSON.stringify(medios)+";const asset=f=>{if(medios[f].startsWith('data:')){const [tipo,b64]=medios[f].split(','); const bytes=Uint8Array.from(atob(b64),v=>v.charCodeAt(0));medios[f]=URL.createObjectURL(new Blob([bytes],{type:tipo.slice(5,-7)}))}return medios[f]};");
const html=leer("index.html").replace('<link rel="stylesheet" href="estilos.css">',()=>'<style>'+css+'</style>').replace('<script src="interfaz.js"></script>',()=>'<script>'+script+'</script><template id="licencias">'+licencias.replaceAll('&','&amp;').replaceAll('<','&lt;')+'</template>');
fs.writeFileSync(path.join(__dirname,"Tejo-Siloe.html"),html);
