// Pictogramas originales de Mi Patio. Ejecutar con Node, Playwright y Chrome.
const {chromium}=require('playwright');
const path=require('node:path');
const destino=path.resolve(__dirname,'../../../prototipo/SiloeUnity/Assets/Resources/Verbena');
const r=(n,f)=>Array.from({length:n},(_,i)=>f(i)).join('');
const piezas={
  toldo:`<rect x="10" y="20" width="44" height="35" rx="3" fill="#ffad35"/>
    <path fill="#5c2845" d="M16 33h32v16H16z"/><path stroke="#fff2bc" d="M12 48h40"/>
    <path d="M4 25l8-16h40l8 16z" fill="#ff443e"/>
    ${r(5,i=>`<path fill="${i%2?'#fff0c4':'#ef3830'}" d="M${4+11.2*i} 25h11.2v4a5.6 5.6 0 0 1-11.2 0z" stroke-width="2"/>`)}
    <path fill="#fff0c4" stroke="none" d="M16 25l5-14h7l-1.5 14zm22 0l-2-14h7l5 14z"/> `,
  flores:`<path d="M33 45Q29 24 19 16M33 45l10-21" stroke="#0f664f" stroke-width="5"/>
    <path fill="#20c67a" d="M32 42Q15 47 9 29q18 0 23 13Q42 29 56 33q-8 14-24 9Z"/>
    ${[[20,18],[43,22]].map(([x,y])=>`<g transform="translate(${x} ${y})">${r(8,i=>`<ellipse rx="5" ry="9" cy="-7" fill="#ffca16" stroke-width="1.5" transform="rotate(${i*45})"/>`)}<circle r="7" fill="#973d23"/></g>`).join('')}
    <path fill="#00aa9e" d="M16 42h32l-5 17H21Z"/><rect x="13" y="39" width="38" height="9" rx="3" fill="#ef6241"/><path d="M22 52h20" stroke="#ffcb28"/> `,
  luces:`<path d="M2 7Q30 31 62 7" fill="none"/>
    ${['#ff4966','#00cfbf','#ffb817'].map((color,i)=>`<g transform="translate(${12+20*i} ${i===1?39:27})"><path d="M0 -17v6m0 21v10" stroke-width="5"/><ellipse rx="10" ry="14" fill="${color}"/><path d="M-7 -6Q0 -10 7 -6M-7 6Q0 2 7 6" stroke-width="2.4" stroke="#fff4c9" fill="none"/></g>`).join('')}`,
  frutas:`<path fill="#5ba127" d="M30 32Q10 29 9 15Q24 13 30 27Q29 8 49 6Q51 19 30 32Z"/>
    <circle cx="20" cy="32" r="12" fill="#fb4641"/><circle cx="41" cy="30" r="13" fill="#ffbe13"/>
    <path d="M5 34H59L52 57H12Z" fill="#d16634"/><path d="M11 42H53M13 50H51" stroke="#ffbd42"/>`,
  pincel:`<path fill="#ffb30e" d="M19 36Q51-1 58 6T28 46Z"/><path fill="#fff4cf" d="M14 38l11-12 13 13-12 11Z"/>
    <path fill="#fb5047" d="M4 57c9-8 2-20 15-20 12 0 16 21-15 20Z"/><path d="M14 48l2-5" stroke="#fff4cf"/>`
};
(async()=>{
  const b=await chromium.launch({channel:'chrome',headless:true});
  try{
    const p=await b.newPage({viewport:{width:64,height:64},deviceScaleFactor:3});
    for(const [nombre,svg] of Object.entries(piezas)){
      await p.setContent(`<body style="margin:0"><svg viewBox="0 0 64 64" stroke="#201325" stroke-width="3.5" stroke-linecap="round" stroke-linejoin="round">${svg}</svg></body>`);
      await p.screenshot({path:path.join(destino,nombre+'.png'),omitBackground:true});
    }
  }finally{await b.close();}
})();
