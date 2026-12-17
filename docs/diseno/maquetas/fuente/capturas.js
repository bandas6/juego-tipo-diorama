const { chromium } = require('playwright');
const fs = require('fs'); const path = require('path');
(async () => {
  const dir = 'canvas/project';
  const files = fs.readdirSync(dir).filter(f => f.endsWith('.dc.html'));
  const b = await chromium.launch();
  const p = await b.newPage({ viewport: { width: 390, height: 844 }, deviceScaleFactor: 2 });
  for (const f of files) {
    let html = fs.readFileSync(path.join(dir, f), 'utf8').replace(/<script[\s\S]*?<\/script>/g, '');
    await p.setContent(html, { waitUntil: 'networkidle' }).catch(()=>{});
    await p.evaluate(() => document.fonts.ready);
    const el = await p.$('x-dc > div');
    await el.screenshot({ path: `shots/${f.replace('.dc.html','')}.png` });
    const fams = await p.evaluate(() => [...document.fonts].filter(x=>x.status==='loaded').map(x=>x.family));
    console.log(f, [...new Set(fams)].join(','));
  }
  await b.close();
})();
