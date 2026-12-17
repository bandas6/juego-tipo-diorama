import json, os
OUT = 'canvas/project'
T = {
 'A': dict(name='Greda', bg='#FBF5EF', panel='#FFFFFF', panel2='#F6E7DA', ink='#1E1A17', muted='#6B5E55', brand='#8F4322', cta='#B4441C', ctaText='#FFFFFF', accent='#2E7D4F', accentSoft='#DDEFE3', accentText='#1F5A37', clay='#C8693A', clayDark='#8F4322', wall='#EBD7C2', sky='#F6E9DA', floor='#D9C2A7', floor2='#CDB394', wood='#6B4A32', land='#F1E6D8', street='#FFFFFF', park='#D3E6CC', river='#BCD5E6', line='#E3D3C2', deco='#2E7D4F', deco2='#B4441C', burst='#F5B730', navbg='#FFFFFF', shadow='0 6px 20px rgba(60,30,10,.12)'),
 'B': dict(name='Noche de barrio', bg='#120E0B', panel='#1C1612', panel2='#261E18', ink='#F4ECE3', muted='#A8998B', brand='#F2A33A', cta='#F2A33A', ctaText='#1A1410', accent='#6FCF97', accentSoft='#1E3326', accentText='#9BE3B6', clay='#8A4A2A', clayDark='#5E3018', wall='#2A211A', sky='#0D0A08', floor='#3A2E24', floor2='#30261E', wood='#4A3324', land='#1A1511', street='#2E261F', park='#1E2B21', river='#1B2A33', line='#3A2F26', deco='#F2A33A', deco2='#F2A33A', burst='#FFD27A', navbg='#1C1612', shadow='0 6px 24px rgba(0,0,0,.5)'),
}
HEAD = '''<!doctype html>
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
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Baloo+2:wght@700;800&amp;family=Nunito:wght@400;600;700;800&amp;display=swap">
<style>
body{margin:0}
a{color:inherit;text-decoration:none}a:hover{opacity:.92}
</style>
</helmet>
<div style="width: 390px; height: 844px; position: relative; overflow: hidden; background: %bg%; color: %ink%; font-family: Nunito, system-ui, sans-serif; font-size: 16px">
'''
FOOT = '''</div>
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
ICON = {
 'jugar': '<circle cx="12" cy="12" r="8"/><circle cx="12" cy="12" r="3"/>',
 'mapa': '<path d="M12 21s-6-5.5-6-10a6 6 0 0 1 12 0c0 4.5-6 10-6 10z"/><circle cx="12" cy="11" r="2.2"/>',
 'cancha': '<rect x="4" y="4" width="16" height="16" rx="2"/><path d="M4 10h16M10 4v16"/>',
 'retos': '<path d="M5 21V4M5 4h11l-2 4 2 4H5"/>',
 'buscar': '<circle cx="11" cy="11" r="6"/><path d="M20 20l-4.5-4.5"/>',
 'repetir': '<path d="M4 12a8 8 0 1 0 2.5-5.8M4 4v5h5"/>',
 'deshacer': '<path d="M9 7L4 12l5 5M4 12h10a6 6 0 0 1 0 12"/>',
 'girar': '<path d="M20 12a8 8 0 1 1-2.5-5.8M20 4v5h-5"/>',
 'quitar': '<path d="M5 7h14M10 7V4h4v3M7 7l1 13h8l1-13"/>',
 'whatsapp': '<path d="M4 20l1.5-4A8 8 0 1 1 9 19z"/>',
 'flecha': '<path d="M9 6l6 6-6 6"/>',
}
def ic(n, size=22, color='currentColor', w=2):
    return f'<svg aria-hidden="true" width="{size}" height="{size}" viewBox="0 0 24 24" fill="none" stroke="{color}" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round">{ICON[n]}</svg>'

def nav(t, P, active):
    items = [('jugar','Jugar','Main' if P=='A' else 'B-Inicio'),('mapa','Mapa',f'{P}-Mapa'),('cancha','Mi cancha',f'{P}-Editor'),('retos','Retos',None)]
    out = f'<nav aria-label="Principal" style="position: absolute; left: 16px; right: 16px; bottom: 20px; height: 68px; border-radius: 34px; background: {t["navbg"]}; box-shadow: {t["shadow"]}; display: flex; align-items: center; justify-content: space-around; padding: 0 8px">'
    for key,label,href in items:
        on = key==active
        col = t['cta'] if (on and P=='A') else (t['brand'] if on else t['muted'])
        bg = t['panel2'] if on else 'transparent'
        tag_open = f'<a href="{href}.dc.html"' if href else '<a href="#"'
        out += f'{tag_open} style="display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 2px; min-width: 72px; height: 54px; border-radius: 27px; background: {bg}; color: {col}; font-size: 12px; font-weight: 800">{ic(key,22,col)}<span>{label}</span></a>'
    return out + '</nav>'

def cancha_svg(t, P, w=358, h=200, big=False):
    # vista hacia la caja de arcilla, low-poly
    bulbs = ''
    if P=='B':
        bulbs = '<path d="M0 26 Q90 52 179 30 Q268 52 358 26" stroke="#5A4A3A" stroke-width="1.5" fill="none"/>' + ''.join(f'<circle cx="{x}" cy="{y}" r="5" fill="#FFD27A"/><circle cx="{x}" cy="{y}" r="11" fill="#FFD27A" opacity=".18"/>' for x,y in [(30,33),(90,45),(150,36),(210,36),(270,45),(330,33)])
    else:
        bulbs = '<path d="M0 22 Q90 44 179 26 Q268 44 358 22" stroke="#6B4A32" stroke-width="1.5" fill="none"/>' + ''.join(f'<path d="M{x-7} {y} L{x+7} {y} L{x} {y+14} Z" fill="{c}"/>' for (x,y),c in zip([(30,28),(70,36),(110,38),(150,32),(208,32),(248,38),(288,36),(328,28)], [t['deco'],t['deco2'],'#F5B730',t['deco'],t['deco2'],'#F5B730',t['deco'],t['deco2']]))
    return f'''<svg aria-hidden="true" width="{w}" height="{h}" viewBox="0 0 358 200" preserveAspectRatio="xMidYMid slice" style="display: block">
<rect width="358" height="200" fill="{t['sky']}"/>
<rect y="40" width="358" height="90" fill="{t['wall']}"/>
{bulbs}
<polygon points="40,200 318,200 236,120 122,120" fill="{t['floor']}"/>
<polygon points="90,200 268,200 214,120 144,120" fill="{t['floor2']}"/>
<polygon points="118,70 240,70 254,128 104,128" fill="{t['wood']}"/>
<polygon points="124,76 234,76 246,124 112,124" fill="{t['clay']}"/>
<polygon points="124,76 234,76 236,86 122,86" fill="{t['clayDark']}" opacity=".5"/>
<ellipse cx="179" cy="102" rx="18" ry="6" fill="none" stroke="#C9C2B8" stroke-width="3"/>
<polygon points="160,99 166,99 163,92" fill="#FFFFFF"/><polygon points="193,99 199,99 196,92" fill="#FFFFFF"/><polygon points="176,94 182,94 179,87" fill="#FFFFFF"/>
</svg>'''

def write(fname, title, P, body):
    t = T[P]
    s = HEAD.replace('%TITLE%', title)
    for k,v in t.items(): s = s.replace('%'+k+'%', v)
    open(os.path.join(OUT, fname), 'w').write(s + body + FOOT)

def inicio(P):
    t = T[P]
    other = 'B-Inicio' if P=='A' else 'Main'
    mecha = f'{P}-Mecha'
    btn_shadow = '0 8px 20px rgba(180,68,28,.35)' if P=='A' else '0 8px 24px rgba(242,163,58,.3)'
    b = f'''<header style="padding: 56px 20px 0; display: flex; align-items: center; justify-content: space-between">
<div>
<div style="font-size: 14px; font-weight: 700; color: {t['muted']}">Cali · Siloé</div>
<h1 style="margin: 0; font-family: 'Baloo 2', sans-serif; font-size: 32px; line-height: 1.1; font-weight: 800; color: {t['brand'] if P=='B' else t['ink']}">Juegos de casa</h1>
</div>
<div aria-label="Tu perfil" role="img" style="width: 44px; height: 44px; border-radius: 22px; background: {t['panel2']}; display: flex; align-items: center; justify-content: center; font-weight: 800; color: {t['brand']}">H</div>
</header>
<section style="margin: 20px 20px 0; border-radius: 24px; overflow: hidden; background: {t['panel']}; box-shadow: {t['shadow']}">
{cancha_svg(t, P)}
<div style="padding: 14px 16px 16px; display: flex; align-items: center; justify-content: space-between; gap: 12px">
<div>
<div style="font-size: 13px; font-weight: 800; letter-spacing: .04em; color: {t['accentText']}; background: {t['accentSoft']}; display: inline-block; padding: 3px 10px; border-radius: 999px">TEJO</div>
<div style="font-size: 18px; font-weight: 800; margin-top: 6px">Cancha El Bocín</div>
<div style="font-size: 14px; color: {t['muted']}">Tu cancha · decorada por ti</div>
</div>
<div style="text-align: right">
<div style="font-family: 'Baloo 2', sans-serif; font-size: 28px; font-weight: 800; line-height: 1; color: {t['brand']}">27</div>
<div style="font-size: 12px; color: {t['muted']}">récord</div>
</div>
</div>
</section>
<section style="margin: 28px 20px 0">
<h2 style="margin: 0 0 10px; font-size: 17px; font-weight: 800">Te retaron</h2>
<a href="{mecha}.dc.html" style="display: flex; align-items: center; gap: 12px; padding: 14px 16px; border-radius: 20px; background: {t['panel']}; box-shadow: {t['shadow']}">
<div style="width: 44px; height: 44px; border-radius: 22px; background: {t['accentSoft']}; color: {t['accentText']}; display: flex; align-items: center; justify-content: center; font-weight: 800; flex-shrink: 0">A</div>
<div style="flex: 1; min-width: 0">
<div style="font-weight: 800">Andrea te reta</div>
<div style="font-size: 14px; color: {t['muted']}">Club La Moñona, Alameda · hace 2 h</div>
</div>
<span style="color: {t['muted']}">{ic('flecha',22)}</span>
</a>
</section>
<a href="{mecha}.dc.html" style="position: absolute; left: 20px; right: 20px; bottom: 108px; height: 60px; border-radius: 30px; background: {t['cta']}; color: {t['ctaText']}; display: flex; align-items: center; justify-content: center; gap: 10px; font-size: 18px; font-weight: 800; box-shadow: {btn_shadow}">{ic('jugar',24,t['ctaText'],2.4)}Partida rápida</a>
{nav(t, P, 'jugar')}
'''
    write('Main.dc.html' if P=='A' else 'B-Inicio.dc.html', f'{t["name"]}: inicio', P, b)

def mecha(P):
    t = T[P]
    home = 'Main' if P=='A' else 'B-Inicio'
    bulbs = ''
    if P=='B':
        bulbs = '<path d="M0 70 Q98 120 195 80 Q292 120 390 70" stroke="#5A4A3A" stroke-width="2" fill="none"/>' + ''.join(f'<circle cx="{x}" cy="{y}" r="7" fill="#FFD27A"/><circle cx="{x}" cy="{y}" r="18" fill="#FFD27A" opacity=".15"/>' for x,y in [(30,80),(95,98),(160,88),(230,88),(295,98),(360,80)])
    else:
        bulbs = '<path d="M0 64 Q98 110 195 74 Q292 110 390 64" stroke="#6B4A32" stroke-width="2" fill="none"/>' + ''.join(f'<path d="M{x-10} {y} L{x+10} {y} L{x} {y+20} Z" fill="{c}"/>' for (x,y),c in zip([(30,72),(80,88),(130,92),(180,82),(230,82),(280,92),(330,88),(370,74)],[t['deco'],t['deco2'],'#F5B730',t['deco'],t['deco2'],'#F5B730',t['deco'],t['deco2']]))
    b = f'''<svg aria-hidden="true" width="390" height="844" viewBox="0 0 390 844" style="position: absolute; inset: 0">
<rect width="390" height="844" fill="{t['sky']}"/>
<rect y="120" width="390" height="300" fill="{t['wall']}"/>
{bulbs}
<polygon points="-40,844 430,844 290,430 100,430" fill="{t['floor']}"/>
<polygon points="60,844 330,844 250,430 140,430" fill="{t['floor2']}"/>
<polygon points="96,250 294,250 318,440 72,440" fill="{t['wood']}"/>
<polygon points="106,262 284,262 304,430 86,430" fill="{t['clay']}"/>
<polygon points="106,262 284,262 288,290 102,290" fill="{t['clayDark']}" opacity=".5"/>
<ellipse cx="195" cy="352" rx="34" ry="12" fill="none" stroke="#C9C2B8" stroke-width="5"/>
<polygon points="228,346 240,346 234,332" fill="#FFFFFF"/><polygon points="186,336 198,336 192,322" fill="#FFFFFF"/>
<ellipse cx="160" cy="356" rx="16" ry="6" fill="#4A4A4A"/><ellipse cx="160" cy="354" rx="16" ry="6" fill="#7A7A7A"/>
<g transform="translate(152 336)">
<polygon points="0,-58 12,-18 52,-30 22,0 52,30 12,18 0,58 -12,18 -52,30 -22,0 -52,-30 -12,-18" fill="{t['burst']}"/>
<polygon points="0,-34 7,-10 30,-18 13,0 30,18 7,10 0,34 -7,10 -30,18 -13,0 -30,-18 -7,-10" fill="#FFFFFF"/>
</g>
<circle cx="120" cy="290" r="18" fill="#BFB6AA" opacity=".5"/><circle cx="96" cy="270" r="13" fill="#BFB6AA" opacity=".4"/><circle cx="182" cy="286" r="14" fill="#BFB6AA" opacity=".45"/>
</svg>
<div style="position: absolute; top: 52px; left: 16px; right: 16px; height: 64px; border-radius: 32px; background: {t['panel']}; box-shadow: {t['shadow']}; display: flex; align-items: center; justify-content: space-between; padding: 0 18px">
<div style="display: flex; align-items: center; gap: 10px">
<div style="width: 36px; height: 36px; border-radius: 18px; background: {t['cta']}; color: {t['ctaText']}; display: flex; align-items: center; justify-content: center; font-weight: 800">H</div>
<div><div style="font-size: 12px; font-weight: 700; color: {t['muted']}">Tú · lanzando</div><div style="font-family: 'Baloo 2', sans-serif; font-size: 22px; font-weight: 800; line-height: 1">12</div></div>
</div>
<div aria-label="Te quedan 2 tejos" role="img" style="display: flex; gap: 5px"><span style="width: 10px; height: 10px; border-radius: 5px; background: {t['ink']}"></span><span style="width: 10px; height: 10px; border-radius: 5px; background: {t['ink']}"></span><span style="width: 10px; height: 10px; border-radius: 5px; border: 2px solid {t['muted']}; box-sizing: border-box"></span><span style="width: 10px; height: 10px; border-radius: 5px; border: 2px solid {t['muted']}; box-sizing: border-box"></span></div>
<div style="display: flex; align-items: center; gap: 10px; text-align: right">
<div><div style="font-size: 12px; font-weight: 700; color: {t['muted']}">Andrea</div><div style="font-family: 'Baloo 2', sans-serif; font-size: 22px; font-weight: 800; line-height: 1">6</div></div>
<div style="width: 36px; height: 36px; border-radius: 18px; background: {t['accentSoft']}; color: {t['accentText']}; display: flex; align-items: center; justify-content: center; font-weight: 800">A</div>
</div>
</div>
<div role="status" style="position: absolute; left: 40px; right: 40px; top: 486px; padding: 18px 20px 20px; border-radius: 28px; background: {t['panel']}; box-shadow: {t['shadow']}; text-align: center">
<div style="font-family: 'Baloo 2', sans-serif; font-size: 56px; font-weight: 800; line-height: 1; color: {t['cta'] if P=='A' else t['brand']}">¡MECHA!</div>
<div style="margin-top: 6px; display: inline-flex; align-items: center; gap: 8px; padding: 6px 14px; border-radius: 999px; background: {t['accentSoft']}; color: {t['accentText']}; font-weight: 800; font-size: 18px">+3 puntos</div>
<div style="margin-top: 10px; font-size: 15px; color: {t['muted']}">Te faltó poquito para la moñona</div>
</div>
<div style="position: absolute; left: 20px; right: 20px; bottom: 34px; display: flex; gap: 12px">
<a href="#" style="height: 56px; padding: 0 18px; border-radius: 28px; background: {t['panel']}; color: {t['ink']}; display: flex; align-items: center; gap: 8px; font-weight: 800; box-shadow: {t['shadow']}">{ic('repetir',22)}Repetir</a>
<a href="{home}.dc.html" style="flex: 1; height: 56px; border-radius: 28px; background: {t['cta']}; color: {t['ctaText']}; display: flex; align-items: center; justify-content: center; font-size: 17px; font-weight: 800">Siguiente turno</a>
</div>
'''
    write(f'{P}-Mecha.dc.html', f'{t["name"]}: ¡mecha!', P, b)

def mapa(P):
    t = T[P]
    pins = [(80,210,False),(250,170,False),(300,330,False),(130,380,True),(60,470,False),(240,450,False)]
    pin_svg = ''
    for x,y,sel in pins:
        if sel:
            pin_svg += f'<g transform="translate({x} {y})"><circle r="30" fill="{t["cta"]}" opacity=".18"/><path d="M0 18 C-14 4 -18 -4 -18 -12 A18 18 0 0 1 18 -12 C18 -4 14 4 0 18Z" fill="{t["cta"]}"/><circle cy="-12" r="8" fill="none" stroke="{t["ctaText"]}" stroke-width="2.5"/><circle cy="-12" r="2.5" fill="{t["ctaText"]}"/></g>'
        else:
            pin_svg += f'<g transform="translate({x} {y})"><path d="M0 12 C-10 3 -13 -3 -13 -9 A13 13 0 0 1 13 -9 C13 -3 10 3 0 12Z" fill="{t["panel"]}" stroke="{t["brand"]}" stroke-width="2.5"/><circle cy="-9" r="5" fill="none" stroke="{t["brand"]}" stroke-width="2"/></g>'
    b = f'''<svg aria-hidden="true" width="390" height="844" viewBox="0 0 390 844" style="position: absolute; inset: 0">
<rect width="390" height="844" fill="{t['land']}"/>
<polygon points="200,250 330,230 360,340 230,370" fill="{t['park']}"/>
<path d="M-10 560 C80 520 150 600 240 540 S360 520 400 560" stroke="{t['river']}" stroke-width="18" fill="none"/>
<g stroke="{t['street']}" stroke-linecap="round" fill="none">
<path d="M-10 140 L400 110" stroke-width="14"/><path d="M-10 300 L400 270" stroke-width="10"/><path d="M-10 430 L400 410" stroke-width="10"/>
<path d="M60 0 L110 844" stroke-width="12"/><path d="M190 0 L200 844" stroke-width="8"/><path d="M300 0 L280 844" stroke-width="10"/>
<path d="M-10 640 L400 700" stroke-width="8"/>
</g>
{pin_svg}
</svg>
<div style="position: absolute; top: 52px; left: 16px; right: 16px; display: flex; flex-direction: column; gap: 10px">
<label style="height: 52px; border-radius: 26px; background: {t['panel']}; box-shadow: {t['shadow']}; display: flex; align-items: center; gap: 10px; padding: 0 18px; color: {t['muted']}">{ic('buscar',20)}<input aria-label="Buscar lugar o barrio" placeholder="Buscar lugar o barrio" style="border: 0; outline: 0; background: transparent; font: inherit; font-size: 16px; color: {t['ink']}; flex: 1; min-width: 0"></label>
<div style="display: flex; gap: 8px">
<button style="height: 40px; padding: 0 16px; border-radius: 20px; border: 0; background: {t['cta']}; color: {t['ctaText']}; font: inherit; font-weight: 800; font-size: 14px">Tejo · 6</button>
<button style="height: 40px; padding: 0 16px; border-radius: 20px; border: 0; background: {t['panel']}; color: {t['ink']}; font: inherit; font-weight: 700; font-size: 14px; box-shadow: {t['shadow']}">Rana</button>
<button style="height: 40px; padding: 0 16px; border-radius: 20px; border: 0; background: {t['panel']}; color: {t['ink']}; font: inherit; font-weight: 700; font-size: 14px; box-shadow: {t['shadow']}">Bolos</button>
</div>
</div>
<section aria-label="Lugar seleccionado" style="position: absolute; left: 0; right: 0; bottom: 0; padding: 12px 20px 108px; border-radius: 28px 28px 0 0; background: {t['panel']}; box-shadow: 0 -8px 30px rgba(0,0,0,.18)">
<div style="width: 40px; height: 5px; border-radius: 3px; background: {t['line']}; margin: 0 auto 14px"></div>
<div style="display: flex; justify-content: space-between; align-items: flex-start; gap: 12px">
<div>
<div style="font-size: 20px; font-weight: 800">Club La Moñona</div>
<div style="font-size: 14px; color: {t['muted']}">Alameda, Cali · a 1,2 km</div>
</div>
<div style="font-size: 13px; font-weight: 800; color: {t['accentText']}; background: {t['accentSoft']}; padding: 4px 10px; border-radius: 999px; white-space: nowrap">TEJO · PÚBLICO</div>
</div>
<div style="display: flex; gap: 10px; margin-top: 14px">
<div style="flex: 1; padding: 10px 12px; border-radius: 16px; background: {t['panel2']}"><div style="font-size: 12px; color: {t['muted']}; font-weight: 700">Récord</div><div style="font-weight: 800">41 · Andrea</div></div>
<div style="flex: 1; padding: 10px 12px; border-radius: 16px; background: {t['panel2']}"><div style="font-size: 12px; color: {t['muted']}; font-weight: 700">Moñonas hoy</div><div style="font-weight: 800">3</div></div>
</div>
<div style="display: flex; gap: 10px; margin-top: 14px">
<a href="#" style="height: 56px; padding: 0 16px; border-radius: 28px; background: {t['panel2']}; color: {t['ink']}; display: flex; align-items: center; gap: 8px; font-weight: 800">{ic('retos',20)}Retar</a>
<a href="{P}-Mecha.dc.html" style="flex: 1; height: 56px; border-radius: 28px; background: {t['cta']}; color: {t['ctaText']}; display: flex; align-items: center; justify-content: center; font-size: 17px; font-weight: 800">Jugar aquí</a>
</div>
</section>
{nav(t, P, 'mapa')}
'''
    write(f'{P}-Mapa.dc.html', f'{t["name"]}: mapa de lugares', P, b)

def editor(P):
    t = T[P]
    grid = ''.join(f'<path d="M{x} 0 V420" stroke="{t["line"]}" stroke-width="1"/>' for x in range(0,351,30)) + ''.join(f'<path d="M0 {y} H350" stroke="{t["line"]}" stroke-width="1"/>' for y in range(0,421,30))
    flags = ''.join(f'<path d="M{x} 18 L{x+14} 18 L{x+7} 32 Z" fill="{c}"/>' for x,c in zip(range(64,290,22),[t['deco'],t['deco2'],'#F5B730']*4))
    pieces = [('Banderines','retos'),('Bombillos','jugar'),('Nevera','cancha'),('Banca','cancha'),('Tablero','cancha'),('Mata','mapa')]
    tray = ''
    for i,(name,icn) in enumerate(pieces):
        sel = name=='Banca'
        bg = t['cta'] if sel else t['panel2']
        col = t['ctaText'] if sel else t['ink']
        tray += f'<button aria-pressed="{"true" if sel else "false"}" style="flex-shrink: 0; width: 76px; height: 84px; border-radius: 20px; border: 0; background: {bg}; color: {col}; font: inherit; font-size: 13px; font-weight: 800; display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 6px">{ic(icn,26,col)}{name}</button>'
    b = f'''<header style="padding: 52px 16px 0; display: flex; align-items: center; gap: 10px">
<button aria-label="Deshacer" style="width: 48px; height: 48px; border-radius: 24px; border: 0; background: {t['panel']}; color: {t['ink']}; box-shadow: {t['shadow']}; display: flex; align-items: center; justify-content: center">{ic('deshacer',22)}</button>
<div style="flex: 1">
<h1 style="margin: 0; font-size: 20px; font-weight: 800">Mi cancha</h1>
<div style="font-size: 13px; color: {t['muted']}">Cancha El Bocín · 9 piezas</div>
</div>
<a href="Main.dc.html" style="height: 48px; padding: 0 20px; border-radius: 24px; background: {t['cta']}; color: {t['ctaText']}; display: flex; align-items: center; font-weight: 800">Guardar</a>
</header>
<div role="group" aria-label="Vista" style="margin: 16px 20px 0; height: 44px; border-radius: 22px; background: {t['panel2']}; display: flex; padding: 4px; box-sizing: border-box">
<button aria-pressed="true" style="flex: 1; border: 0; border-radius: 18px; background: {t['panel']}; color: {t['ink']}; font: inherit; font-weight: 800; font-size: 14px">Desde arriba</button>
<button aria-pressed="false" style="flex: 1; border: 0; border-radius: 18px; background: transparent; color: {t['muted']}; font: inherit; font-weight: 700; font-size: 14px">Ver en 3D</button>
</div>
<div style="margin: 14px 20px 0; height: 420px; border-radius: 24px; overflow: hidden; background: {t['panel']}; position: relative; box-shadow: {t['shadow']}">
<svg aria-label="Plano de la cancha visto desde arriba" role="img" width="350" height="420" viewBox="0 0 350 420" style="display: block">
{grid}
<rect x="120" y="60" width="110" height="330" fill="{t['floor']}"/>
<rect x="132" y="66" width="86" height="54" fill="{t['wood']}"/><rect x="138" y="72" width="74" height="42" fill="{t['clay']}"/>
<ellipse cx="175" cy="93" rx="11" ry="11" fill="none" stroke="#C9C2B8" stroke-width="3"/>
<path d="M60 18 H290" stroke="{t['wood']}" stroke-width="2"/>{flags}
<rect x="30" y="60" width="60" height="60" rx="8" fill="{t['accentSoft']}" stroke="{t['accent']}" stroke-width="2"/>
<text x="60" y="95" text-anchor="middle" font-family="Nunito" font-size="12" font-weight="800" fill="{t['accentText']}">Nevera</text>
<rect x="270" y="150" width="30" height="90" rx="6" fill="{t['wood']}"/>
<circle cx="285" cy="330" r="18" fill="{t['park'] if P=='A' else '#2F5A3E'}"/><circle cx="55" cy="360" r="18" fill="{t['park'] if P=='A' else '#2F5A3E'}"/>
<rect x="36" y="180" width="30" height="90" rx="6" fill="{t['wood']}"/>
<rect x="28" y="172" width="46" height="106" rx="10" fill="none" stroke="{t['cta']}" stroke-width="2.5" stroke-dasharray="6 5"/>
</svg>
<div style="position: absolute; left: 84px; top: 186px; display: flex; flex-direction: column; gap: 8px">
<button style="height: 44px; padding: 0 14px; border-radius: 22px; border: 0; background: {t['ink']}; color: {t['bg']}; font: inherit; font-size: 14px; font-weight: 800; display: flex; align-items: center; gap: 6px">{ic('girar',18,t['bg'])}Girar 90°</button>
<button style="height: 44px; padding: 0 14px; border-radius: 22px; border: 0; background: {t['panel2']}; color: {t['ink']}; font: inherit; font-size: 14px; font-weight: 800; display: flex; align-items: center; gap: 6px">{ic('quitar',18)}Quitar</button>
</div>
</div>
<div style="margin: 14px 20px 0; font-size: 14px; color: {t['muted']}">Toca una pieza y luego un cuadro. La cancha no cambia de tamaño.</div>
<div style="position: absolute; left: 0; right: 0; bottom: 104px; padding: 0 20px; display: flex; gap: 10px; overflow: hidden">{tray}</div>
{nav(t, P, 'cancha')}
'''
    write(f'{P}-Editor.dc.html', f'{t["name"]}: editor de la cancha', P, b)

for P in 'AB':
    inicio(P); mecha(P); mapa(P); editor(P)

files = {'A':['Main.dc.html','A-Mecha.dc.html','A-Mapa.dc.html','A-Editor.dc.html'], 'B':['B-Inicio.dc.html','B-Mecha.dc.html','B-Mapa.dc.html','B-Editor.dc.html']}
titles = ['Inicio','¡Mecha!','Mapa de lugares','Editor: Mi cancha']
boards = {}; order=[]
for r,P in enumerate('AB'):
    y = r*1180
    for i,f in enumerate(files[P]):
        boards[f] = {'x': i*470, 'y': y, 'w': 390, 'h': 844, 'title': f'{P} · {titles[i]}', 'is_interactive': True}
        order.append(f)
canvas = {'v':3,'createdOnFiles':{'v':1,'at':'2026-12-17T19:30:00Z'},'title':'Juegos de casa: maquetas A Greda y B Noche de barrio','launch':{'view':'canvas'},'pages':[],'boards':boards,'order':order,
 'notes':{'tA':{'x':0,'y':-300,'text':'A · Greda: la arcilla de la cancha, de día','kind':'title1','maxW':1800},
          'tB':{'x':0,'y':880,'text':'B · Noche de barrio: bombillos y luz cálida','kind':'title1','maxW':1800}},
 'designSystems':[]}
json.dump(canvas, open(os.path.join(OUT,'canvas.json'),'w'), ensure_ascii=False, indent=1)
for f in os.listdir(OUT): print(f, os.path.getsize(os.path.join(OUT,f)))
