import json, os
OUT='canvas/project'
K='#141414'; CREAM='#FFF4DC'; PAPER='#F7E3B5'; RED='#D21F1B'; YEL='#FFC72C'; BLUE='#1C4FA0'; GRN='#17804A'; MUTED='#5A4636'; WHITE='#FFFFFF'
HEAD='''<!doctype html>
<html lang="es">
<head>
<meta charset="utf-8">
<title>%TITLE%</title>
<script src="./support.js"></script>
</head>
<body>
<x-dc>
<helmet>
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Bungee&amp;family=Nunito:wght@600;700;800;900&amp;display=swap">
<style>
body{margin:0}
a{color:inherit;text-decoration:none}a:hover{opacity:.95}
</style>
</helmet>
<div style="width: 390px; height: 844px; position: relative; overflow: hidden; background: #FFF4DC; color: #141414; font-family: Nunito, system-ui, sans-serif; font-size: 16px">
'''
FOOT='''</div>
</x-dc>
<script type="text/x-dc" data-dc-script data-props='{"$preview":{"width":390,"height":844}}'>
class Component extends DCLogic {
renderVals() {
return {};
}
}
</script>
</body>
</html>
'''
BUNGEE="font-family: Bungee, Impact, sans-serif; font-weight: 400"
BOX=f"border: 3px solid {K}; box-shadow: 4px 4px 0 {K}"
ICON = {
 'jugar': '<circle cx="12" cy="12" r="8"/><circle cx="12" cy="12" r="3"/>',
 'mapa': '<path d="M12 21s-6-5.5-6-10a6 6 0 0 1 12 0c0 4.5-6 10-6 10z"/><circle cx="12" cy="11" r="2.2"/>',
 'cancha': '<rect x="4" y="4" width="16" height="16" rx="2"/><path d="M4 10h16M10 4v16"/>',
 'retos': '<path d="M5 21V4M5 4h11l-2 4 2 4H5"/>',
 'buscar': '<circle cx="11" cy="11" r="6"/><path d="M20 20l-4.5-4.5"/>',
 'repetir': '<path d="M4 12a8 8 0 1 0 2.5-5.8M4 4v5h5"/>',
 'deshacer': '<path d="M9 7L4 12l5 5M4 12h10"/>',
 'girar': '<path d="M20 12a8 8 0 1 1-2.5-5.8M20 4v5h-5"/>',
 'quitar': '<path d="M5 7h14M10 7V4h4v3M7 7l1 13h8l1-13"/>',
 'flecha': '<path d="M9 6l6 6-6 6"/>',
}
def ic(n,size=22,color='currentColor',w=2.5):
    return f'<svg aria-hidden="true" width="{size}" height="{size}" viewBox="0 0 24 24" fill="none" stroke="{color}" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round">{ICON[n]}</svg>'
def trim(y, h=16):
    # cenefa de triángulos de chiva
    cols=[RED,YEL,BLUE,GRN]
    tri=''.join(f'<path d="M{x} 0 L{x+20} 0 L{x+10} {h} Z" fill="{cols[i%4]}" stroke="{K}" stroke-width="2" stroke-linejoin="round"/>' for i,x in enumerate(range(-4,394,20)))
    return f'<svg aria-hidden="true" width="390" height="{h+3}" viewBox="0 0 390 {h+3}" style="position: absolute; left: 0; top: {y}px; display: block"><rect width="390" height="3" fill="{K}"/><g transform="translate(0 2)">{tri}</g></svg>'
def nav(active):
    items=[('jugar','Jugar','C-Inicio'),('mapa','Mapa','C-Mapa'),('cancha','Mi cancha','C-Editor'),('retos','Retos',None)]
    out=f'<nav aria-label="Principal" style="position: absolute; left: 14px; right: 14px; bottom: 18px; height: 70px; border-radius: 16px; background: {WHITE}; {BOX}; display: flex; align-items: center; justify-content: space-around; padding: 0 6px; box-sizing: border-box">'
    for key,label,href in items:
        on=key==active
        bg=YEL if on else 'transparent'
        bd=f'border: 2.5px solid {K}' if on else 'border: 2.5px solid transparent'
        h=f'{href}.dc.html' if href else '#'
        out+=f'<a href="{h}" style="display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 1px; min-width: 74px; height: 54px; border-radius: 12px; background: {bg}; {bd}; box-sizing: border-box; color: {K}; font-size: 12px; font-weight: 900">{ic(key,22,K)}<span>{label}</span></a>'
    return out+'</nav>'
def cancha_svg(w=330,h=170):
    flags=''.join(f'<path d="M{x-8} {y} L{x+8} {y} L{x} {y+15} Z" fill="{c}" stroke="{K}" stroke-width="2" stroke-linejoin="round"/>' for (x,y),c in zip([(24,24),(64,32),(104,35),(144,30),(186,30),(226,35),(266,32),(306,24)],[RED,YEL,BLUE,GRN]*2))
    return f'''<svg aria-hidden="true" width="{w}" height="{h}" viewBox="0 0 330 170" style="display: block">
<rect width="330" height="170" fill="{PAPER}"/>
<rect y="34" width="330" height="76" fill="#F2C98E"/>
<path d="M0 20 Q82 40 165 24 Q248 40 330 20" stroke="{K}" stroke-width="2" fill="none"/>{flags}
<polygon points="30,170 300,170 220,104 110,104" fill="#E5B47A" stroke="{K}" stroke-width="3" stroke-linejoin="round"/>
<polygon points="104,56 226,56 240,108 90,108" fill="#7A4A2A" stroke="{K}" stroke-width="3" stroke-linejoin="round"/>
<polygon points="112,63 218,63 230,103 100,103" fill="#C8572A" stroke="{K}" stroke-width="2" stroke-linejoin="round"/>
<ellipse cx="165" cy="85" rx="18" ry="6" fill="none" stroke="{K}" stroke-width="3"/>
<polygon points="146,82 153,82 149.5,74" fill="{WHITE}" stroke="{K}" stroke-width="1.5"/><polygon points="178,82 185,82 181.5,74" fill="{WHITE}" stroke="{K}" stroke-width="1.5"/>
</svg>'''
def write(fname,title,body):
    open(os.path.join(OUT,fname),'w').write(HEAD.replace('%TITLE%',title)+body+FOOT)

# 1. Inicio
b=f'''{trim(0,18)}
<header style="padding: 46px 20px 0; display: flex; align-items: flex-start; justify-content: space-between">
<div style="transform: rotate(-2deg); transform-origin: left center; background: {YEL}; {BOX}; border-radius: 10px; padding: 8px 14px 6px">
<div style="font-size: 12px; font-weight: 900; letter-spacing: .06em">CALI · SILOÉ</div>
<h1 style="margin: 0; {BUNGEE}; font-size: 28px; line-height: 1.05; color: {RED}; -webkit-text-stroke: 1px {K}">JUEGOS<br>DE CASA</h1>
</div>
<div aria-label="Tu perfil" role="img" style="width: 48px; height: 48px; border-radius: 24px; background: {BLUE}; {BOX}; box-sizing: border-box; display: flex; align-items: center; justify-content: center; color: {WHITE}; {BUNGEE}; font-size: 18px; margin-top: 8px">H</div>
</header>
<section style="margin: 22px 20px 0; background: {WHITE}; {BOX}; border-radius: 14px; overflow: hidden; position: relative">
{cancha_svg(344,170)}
<div style="position: absolute; right: 12px; top: 110px; transform: rotate(6deg); background: {RED}; color: {WHITE}; border: 3px solid {K}; border-radius: 10px; padding: 4px 10px; {BUNGEE}; font-size: 15px; box-shadow: 3px 3px 0 {K}">RÉCORD 27</div>
<div style="padding: 12px 14px 14px; border-top: 3px solid {K}">
<div style="{BUNGEE}; font-size: 20px; line-height: 1.1">CANCHA EL BOCÍN</div>
<div style="font-size: 14px; font-weight: 700; color: {MUTED}; margin-top: 2px">Tu cancha · decorada por ti</div>
</div>
</section>
<section style="margin: 26px 20px 0">
<h2 style="margin: 0 0 10px; {BUNGEE}; font-size: 16px; color: {BLUE}">¡TE RETARON!</h2>
<a href="C-Mecha.dc.html" style="display: flex; align-items: center; gap: 12px; padding: 12px 14px; border-radius: 14px; background: {WHITE}; {BOX}">
<div style="width: 44px; height: 44px; border-radius: 22px; background: {GRN}; border: 3px solid {K}; box-sizing: border-box; color: {WHITE}; display: flex; align-items: center; justify-content: center; {BUNGEE}; font-size: 16px; flex-shrink: 0">A</div>
<div style="flex: 1; min-width: 0"><div style="font-weight: 900">Andrea te reta</div><div style="font-size: 14px; font-weight: 700; color: {MUTED}">Club La Moñona · hace 2 h</div></div>
{ic('flecha',22,K)}
</a>
</section>
<a href="C-Mecha.dc.html" style="position: absolute; left: 20px; right: 24px; bottom: 112px; height: 64px; border-radius: 14px; background: {RED}; color: {WHITE}; border: 3px solid {K}; box-shadow: 5px 5px 0 {K}; display: flex; align-items: center; justify-content: center; gap: 10px; {BUNGEE}; font-size: 22px">¡A JUGAR!</a>
{nav('jugar')}
'''
write('C-Inicio.dc.html','Rótulo de barrio: inicio',b)

# 2. Mecha
flags=''.join(f'<path d="M{x-11} {y} L{x+11} {y} L{x} {y+22} Z" fill="{c}" stroke="{K}" stroke-width="2.5" stroke-linejoin="round"/>' for (x,y),c in zip([(30,150),(80,166),(130,170),(180,160),(230,160),(280,170),(330,166),(372,152)],[RED,YEL,BLUE,GRN]*2))
b=f'''<svg aria-hidden="true" width="390" height="844" viewBox="0 0 390 844" style="position: absolute; inset: 0">
<rect width="390" height="844" fill="{PAPER}"/>
<rect y="130" width="390" height="300" fill="#F2C98E"/>
<path d="M0 142 Q98 186 195 152 Q292 186 390 142" stroke="{K}" stroke-width="2.5" fill="none"/>{flags}
<polygon points="-40,844 430,844 292,430 98,430" fill="#E5B47A" stroke="{K}" stroke-width="3"/>
<polygon points="92,250 298,250 322,444 68,444" fill="#7A4A2A" stroke="{K}" stroke-width="4" stroke-linejoin="round"/>
<polygon points="104,262 286,262 306,432 84,432" fill="#C8572A" stroke="{K}" stroke-width="3" stroke-linejoin="round"/>
<ellipse cx="195" cy="356" rx="34" ry="12" fill="none" stroke="{K}" stroke-width="5"/>
<polygon points="228,350 240,350 234,336" fill="{WHITE}" stroke="{K}" stroke-width="2"/>
<ellipse cx="160" cy="360" rx="16" ry="6" fill="#555" stroke="{K}" stroke-width="2.5"/>
</svg>
<div style="position: absolute; top: 46px; left: 14px; right: 14px; height: 66px; border-radius: 14px; background: {WHITE}; {BOX}; box-sizing: border-box; display: flex; align-items: stretch; overflow: hidden">
<div style="flex: 1; background: {YEL}; border-right: 3px solid {K}; display: flex; align-items: center; justify-content: space-between; padding: 0 14px"><span style="font-weight: 900; font-size: 14px">TÚ</span><span style="{BUNGEE}; font-size: 28px">12</span></div>
<div aria-label="Te quedan 2 tejos" role="img" style="width: 62px; display: flex; flex-wrap: wrap; align-content: center; justify-content: center; gap: 5px; padding: 0 6px"><span style="width: 11px; height: 11px; border-radius: 6px; background: {K}"></span><span style="width: 11px; height: 11px; border-radius: 6px; background: {K}"></span><span style="width: 11px; height: 11px; border-radius: 6px; border: 2.5px solid {K}; box-sizing: border-box"></span><span style="width: 11px; height: 11px; border-radius: 6px; border: 2.5px solid {K}; box-sizing: border-box"></span></div>
<div style="flex: 1; border-left: 3px solid {K}; display: flex; align-items: center; justify-content: space-between; padding: 0 14px"><span style="{BUNGEE}; font-size: 28px">6</span><span style="font-weight: 900; font-size: 14px">ANDREA</span></div>
</div>
<svg aria-hidden="true" width="340" height="250" viewBox="0 0 340 250" style="position: absolute; left: 25px; top: 250px">
<polygon points="170,4 196,70 262,30 236,100 330,98 252,140 318,198 222,176 214,246 170,190 126,246 118,176 22,198 88,140 10,98 104,100 78,30 144,70" fill="{YEL}" stroke="{K}" stroke-width="4" stroke-linejoin="round"/>
<polygon points="170,40 186,88 232,64 214,112 278,112 224,138 268,178 204,164 198,212 170,172 142,212 136,164 72,178 116,138 62,112 126,112 108,64 154,88" fill="{RED}" stroke="{K}" stroke-width="3" stroke-linejoin="round"/>
</svg>
<div role="status" style="position: absolute; left: 0; right: 0; top: 336px; text-align: center">
<div style="{BUNGEE}; font-size: 54px; line-height: 1; color: {WHITE}; -webkit-text-stroke: 2.5px {K}; paint-order: stroke fill; text-shadow: 4px 4px 0 {K}; transform: rotate(-4deg)">¡MECHA!</div>
</div>
<div style="position: absolute; left: 238px; top: 468px; transform: rotate(8deg); background: {BLUE}; color: {WHITE}; border: 3px solid {K}; box-shadow: 4px 4px 0 {K}; border-radius: 12px; padding: 6px 14px; {BUNGEE}; font-size: 26px">+3</div>
<div style="position: absolute; left: 30px; right: 30px; top: 560px; background: {WHITE}; {BOX}; border-radius: 12px; padding: 12px 16px; text-align: center; font-weight: 800">¡Uy! Te faltó poquito pa' la moñona</div>
<div style="position: absolute; left: 20px; right: 24px; bottom: 34px; display: flex; gap: 14px">
<a href="#" style="height: 58px; padding: 0 16px; border-radius: 14px; background: {WHITE}; {BOX}; box-sizing: border-box; display: flex; align-items: center; gap: 8px; font-weight: 900">{ic('repetir',22,K)}Repetir</a>
<a href="C-Inicio.dc.html" style="flex: 1; height: 58px; border-radius: 14px; background: {RED}; color: {WHITE}; {BOX}; box-sizing: border-box; display: flex; align-items: center; justify-content: center; {BUNGEE}; font-size: 17px">SIGUIENTE</a>
</div>
'''
write('C-Mecha.dc.html','Rótulo de barrio: ¡mecha!',b)

# 3. Mapa
pins=[(70,215,'TEJO',False),(250,180,'RANA',False),(290,330,'TEJO',False),(130,392,'TEJO',True),(70,488,'BOLOS',False),(250,470,'TEJO',False)]
pin=''
for x,y,lab,sel in pins:
    w=len(lab)*11+18
    fill=RED if sel else WHITE; tc=WHITE if sel else K
    pin+=f'<g transform="translate({x} {y})"><path d="M-8 0 L0 12 L8 0" fill="{fill}" stroke="{K}" stroke-width="2.5" stroke-linejoin="round"/><rect x="{-w/2}" y="-28" width="{w}" height="28" rx="6" fill="{fill}" stroke="{K}" stroke-width="2.5"/><text x="0" y="-9" text-anchor="middle" font-family="Bungee, Impact, sans-serif" font-size="13" fill="{tc}">{lab}</text></g>'
b=f'''<svg aria-hidden="true" width="390" height="844" viewBox="0 0 390 844" style="position: absolute; inset: 0">
<rect width="390" height="844" fill="{PAPER}"/>
<polygon points="200,250 330,230 360,340 230,370" fill="#9FCB8A" stroke="{K}" stroke-width="2.5"/>
<path d="M-10 580 C80 540 150 620 240 560 S360 540 400 580" stroke="#7FB2DC" stroke-width="20" fill="none"/>
<g stroke="{K}" stroke-width="2" fill="none" opacity=".9">
<path d="M-10 140 L400 110"/><path d="M-10 300 L400 270"/><path d="M-10 430 L400 410"/><path d="M60 0 L110 844"/><path d="M190 0 L200 844"/><path d="M300 0 L280 844"/><path d="M-10 660 L400 720"/>
</g>
{pin}
</svg>
{trim(0,14)}
<div style="position: absolute; top: 40px; left: 14px; right: 18px; display: flex; flex-direction: column; gap: 10px">
<label style="height: 52px; border-radius: 14px; background: {WHITE}; {BOX}; box-sizing: border-box; display: flex; align-items: center; gap: 10px; padding: 0 16px">{ic('buscar',20,K)}<input aria-label="Buscar lugar o barrio" placeholder="Buscar lugar o barrio" style="border: 0; outline: 0; background: transparent; font: inherit; font-size: 16px; font-weight: 700; color: {K}; flex: 1; min-width: 0"></label>
<div style="display: flex; gap: 10px">
<button style="height: 40px; padding: 0 14px; border-radius: 10px; background: {YEL}; border: 3px solid {K}; box-shadow: 3px 3px 0 {K}; font: inherit; font-weight: 900; font-size: 14px; color: {K}">Tejo · 4</button>
<button style="height: 40px; padding: 0 14px; border-radius: 10px; background: {WHITE}; border: 3px solid {K}; font: inherit; font-weight: 800; font-size: 14px; color: {K}">Rana</button>
<button style="height: 40px; padding: 0 14px; border-radius: 10px; background: {WHITE}; border: 3px solid {K}; font: inherit; font-weight: 800; font-size: 14px; color: {K}">Bolos</button>
</div>
</div>
<section aria-label="Lugar seleccionado" style="position: absolute; left: 10px; right: 14px; bottom: 102px; padding: 14px 16px 16px; border-radius: 16px; background: {WHITE}; {BOX}">
<div style="position: absolute; top: -16px; right: 18px; transform: rotate(4deg); background: {GRN}; color: {WHITE}; border: 3px solid {K}; border-radius: 8px; padding: 2px 10px; {BUNGEE}; font-size: 13px">PÚBLICO</div>
<div style="{BUNGEE}; font-size: 22px; line-height: 1.1">CLUB LA MOÑONA</div>
<div style="font-size: 14px; font-weight: 700; color: {MUTED}; margin-top: 2px">Alameda, Cali · a 1,2 km</div>
<div style="display: flex; gap: 10px; margin-top: 12px">
<div style="flex: 1; padding: 8px 12px; border-radius: 10px; background: {PAPER}; border: 2.5px solid {K}"><div style="font-size: 12px; font-weight: 800; color: {MUTED}">Récord</div><div style="font-weight: 900">41 · Andrea</div></div>
<div style="flex: 1; padding: 8px 12px; border-radius: 10px; background: {PAPER}; border: 2.5px solid {K}"><div style="font-size: 12px; font-weight: 800; color: {MUTED}">Moñonas hoy</div><div style="font-weight: 900">3</div></div>
</div>
<div style="display: flex; gap: 12px; margin-top: 14px">
<a href="#" style="height: 54px; padding: 0 14px; border-radius: 12px; background: {WHITE}; border: 3px solid {K}; box-sizing: border-box; display: flex; align-items: center; gap: 6px; font-weight: 900">{ic('retos',20,K)}Retar</a>
<a href="C-Mecha.dc.html" style="flex: 1; height: 54px; border-radius: 12px; background: {RED}; color: {WHITE}; border: 3px solid {K}; box-shadow: 4px 4px 0 {K}; box-sizing: border-box; display: flex; align-items: center; justify-content: center; {BUNGEE}; font-size: 17px">JUGAR AQUÍ</a>
</div>
</section>
{nav('mapa')}
'''
write('C-Mapa.dc.html','Rótulo de barrio: mapa de lugares',b)

# 4. Editor
grid=''.join(f'<path d="M{x} 0 V400" stroke="#E2C99A" stroke-width="1"/>' for x in range(0,345,28))+''.join(f'<path d="M0 {y} H344" stroke="#E2C99A" stroke-width="1"/>' for y in range(0,401,28))
fl=''.join(f'<path d="M{x} 18 L{x+14} 18 L{x+7} 32 Z" fill="{c}" stroke="{K}" stroke-width="1.5"/>' for x,c in zip(range(64,290,22),[RED,YEL,BLUE,GRN]*3))
pieces=[('Banderines','retos',RED),('Bombillos','jugar',YEL),('Nevera','cancha',BLUE),('Banca','cancha',GRN),('Tablero','cancha',RED),('Mata','mapa',GRN)]
tray=''
for name,icn,col in pieces:
    sel=name=='Banca'
    tray+=f'<button aria-pressed="{"true" if sel else "false"}" style="flex-shrink: 0; width: 80px; height: 86px; border-radius: 12px; background: {YEL if sel else WHITE}; border: 3px solid {K}; {"box-shadow: 3px 3px 0 "+K+";" if sel else ""} font: inherit; font-size: 13px; font-weight: 900; color: {K}; display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 6px">{ic(icn,26,K)}{name}</button>'
b=f'''{trim(0,14)}
<header style="padding: 40px 16px 0; display: flex; align-items: center; gap: 10px">
<button aria-label="Deshacer" style="width: 48px; height: 48px; border-radius: 12px; background: {WHITE}; border: 3px solid {K}; box-shadow: 3px 3px 0 {K}; display: flex; align-items: center; justify-content: center; color: {K}">{ic('deshacer',22,K)}</button>
<div style="flex: 1"><h1 style="margin: 0; {BUNGEE}; font-size: 20px; line-height: 1.1">MI CANCHA</h1><div style="font-size: 13px; font-weight: 700; color: {MUTED}">Cancha El Bocín · 9 piezas</div></div>
<a href="C-Inicio.dc.html" style="height: 48px; padding: 0 16px; border-radius: 12px; background: {RED}; color: {WHITE}; border: 3px solid {K}; box-shadow: 3px 3px 0 {K}; box-sizing: border-box; display: flex; align-items: center; {BUNGEE}; font-size: 15px">GUARDAR</a>
</header>
<div role="group" aria-label="Vista" style="margin: 16px 20px 0; height: 46px; border-radius: 12px; background: {WHITE}; border: 3px solid {K}; display: flex; overflow: hidden; box-sizing: border-box">
<button aria-pressed="true" style="flex: 1; border: 0; border-right: 3px solid {K}; background: {YEL}; font: inherit; font-weight: 900; font-size: 14px; color: {K}">Desde arriba</button>
<button aria-pressed="false" style="flex: 1; border: 0; background: transparent; font: inherit; font-weight: 800; font-size: 14px; color: {MUTED}">Ver en 3D</button>
</div>
<div style="margin: 14px 20px 0; height: 400px; border-radius: 14px; overflow: hidden; background: {PAPER}; {BOX}; box-sizing: border-box; position: relative">
<svg aria-label="Plano de la cancha visto desde arriba" role="img" width="344" height="400" viewBox="0 0 344 400" style="display: block">
{grid}
<rect x="118" y="56" width="108" height="320" fill="#E5B47A" stroke="{K}" stroke-width="2.5"/>
<rect x="130" y="62" width="84" height="52" fill="#7A4A2A" stroke="{K}" stroke-width="2.5"/><rect x="136" y="68" width="72" height="40" fill="#C8572A" stroke="{K}" stroke-width="2"/>
<circle cx="172" cy="88" r="10" fill="none" stroke="{K}" stroke-width="3"/>
<path d="M60 18 H290" stroke="{K}" stroke-width="2"/>{fl}
<rect x="28" y="56" width="58" height="58" rx="6" fill="{BLUE}" stroke="{K}" stroke-width="2.5"/>
<text x="57" y="90" text-anchor="middle" font-family="Nunito" font-size="12" font-weight="900" fill="{WHITE}">Nevera</text>
<rect x="268" y="146" width="30" height="88" rx="5" fill="{GRN}" stroke="{K}" stroke-width="2.5"/>
<circle cx="284" cy="320" r="17" fill="#5FAE5A" stroke="{K}" stroke-width="2.5"/><circle cx="54" cy="346" r="17" fill="#5FAE5A" stroke="{K}" stroke-width="2.5"/>
<rect x="36" y="176" width="30" height="88" rx="5" fill="{GRN}" stroke="{K}" stroke-width="2.5"/>
<rect x="27" y="167" width="48" height="106" rx="8" fill="none" stroke="{RED}" stroke-width="3" stroke-dasharray="7 5"/>
</svg>
<div style="position: absolute; left: 84px; top: 180px; display: flex; flex-direction: column; gap: 10px">
<button style="height: 44px; padding: 0 12px; border-radius: 10px; background: {K}; color: {WHITE}; border: 3px solid {K}; font: inherit; font-size: 14px; font-weight: 900; display: flex; align-items: center; gap: 6px">{ic('girar',18,WHITE)}Girar 90°</button>
<button style="height: 44px; padding: 0 12px; border-radius: 10px; background: {WHITE}; color: {K}; border: 3px solid {K}; font: inherit; font-size: 14px; font-weight: 900; display: flex; align-items: center; gap: 6px">{ic('quitar',18,K)}Quitar</button>
</div>
</div>
<div style="margin: 14px 20px 0; font-size: 14px; font-weight: 700; color: {MUTED}">Toca una pieza y luego un cuadro. La cancha no cambia de tamaño.</div>
<div style="position: absolute; left: 0; right: 0; bottom: 104px; padding: 0 20px 6px; display: flex; gap: 12px; overflow-x: auto">{tray}</div>
{nav('cancha')}
'''
write('C-Editor.dc.html','Rótulo de barrio: editor de la cancha',b)

# índice
c=json.load(open('canvas_live.json'))
titles=['Inicio','¡Mecha!','Mapa de lugares','Editor: Mi cancha']
for i,f in enumerate(['C-Inicio.dc.html','C-Mecha.dc.html','C-Mapa.dc.html','C-Editor.dc.html']):
    c['boards'][f]={'x':i*470,'y':2360,'w':390,'h':844,'title':f'C · {titles[i]}','is_interactive':True}
    c['order'].append(f)
c['notes']['tC']={'x':0,'y':2060,'text':'C · Rótulo de barrio: letrero pintado y colores de chiva','kind':'title1','maxW':1800}
json.dump(c,open(os.path.join(OUT,'canvas.json'),'w'),ensure_ascii=False,indent=1)
print('ok')
