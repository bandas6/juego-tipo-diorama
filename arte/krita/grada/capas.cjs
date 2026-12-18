// Construir originales por capas para Krita. El PNG base se conserva sin cambios.
const fs=require('node:fs'),path=require('node:path'),Zip=require('jszip');
const work=path.join(__dirname,'../../../prototipo/SiloeUnity/Logs/gestos');
const original=path.join(__dirname,'../../../prototipo/SiloeUnity/Assets/Resources/grada.png');
fs.mkdirSync(work,{recursive:true});
const save=(n,b)=>fs.writeFileSync(path.join(work,n),b);
async function preparar(){
 const sharp=require('sharp');
 const layers=require('./tinta.cjs');
 const doc=new Zip();
 doc.file('mimetype','image/openraster',{compression:'STORE'});
 let xml='<?xml version="1.0" encoding="UTF-8"?><image w="1536" h="1024" name="Siloé" version="0.0.3"><stack>';
 for(const [nombre,tinta] of [...layers,['Base',null]]){
    const src='data/'+nombre+'.png';
    let data=fs.readFileSync(original);
    if(tinta){
        const svg='<svg width="1536" height="1024" viewBox="0 0 1536 1024" xmlns="http://www.w3.org/2000/svg"><g stroke-linejoin="round" stroke-linecap="round">'+tinta+'</g></svg>';
        data=await sharp(Buffer.from(svg)).png().toBuffer();
    }
    doc.file(src,data);
    const op=nombre==='Recorte'?'dst-out':'src-over';
    const visible=/^(Asombro|Lamento)/.test(nombre)?'hidden':'visible';
    xml+='<layer name="'+nombre+'" src="'+src+'" x="0" y="0" opacity="1" visibility="'+visible+'" composite-op="svg:'+op+'"/>';
 }
 doc.file('stack.xml',xml+'</stack></image>');
 save('Grada.ora',await doc.generateAsync({type:'nodebuffer'}));
}
async function main(){
 if(!process.argv[2])return preparar();
 const maestro=process.argv[2]==='--exportar'?path.join(__dirname,'Reacciones.kra'):path.join(work,'Grada.kra');
 const z=await Zip.loadAsync(fs.readFileSync(maestro));
 const xml=await z.file('maindoc.xml').async('string');
 for(const pose of ['Fiesta','Asombro','Lamento']){
    let visibles=0;
    const estado=xml.replace(/<layer [^>]+>/g,line=>{
      const id=line.match(/name="(Fiesta|Asombro|Lamento) /);
      if(id && id[1]===pose)visibles++;
      if(/name="(Base|Costuras|Recorte)"/.test(line))return line.replace(/visible="[01]"/,'visible="1"');
      return id?line.replace(/visible="[01]"/,'visible="'+Number(id[1]===pose)+'"'):line;
    });
    if(visibles!==2)throw new Error('Revisa los nombres de las dos capas de '+pose);
    z.file('maindoc.xml',estado);
    save(pose+'.kra',await z.generateAsync({type:'nodebuffer'}));
 }
}
main().catch(e=>{console.error(e);process.exitCode=1});
