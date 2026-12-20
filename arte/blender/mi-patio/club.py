"""Mi Patio. Vitrina, trofeos, banderolas y mesa de dominó para el juego."""
import bpy, sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
muebles=[]
miel='ef9736'; luz='ffdf73'; nogal='783431'; marfil='fff1bf'
pino='b55831'; noche='251734'; jade='098982'; fresa='ee3758'
def caja(x,y,z,w,d,h,c):
    p=V((x,y,z))
    a,b,f=X*w/2,Y*d/2,Z*h/2
    for u,v,t,k in [(a,b,f,1.08),(a,-b,-f,.56),(a,f,-b,.94),(a,-f,b,.78),(b,f,a,.81),(b,-f,-a,.69)]:
        cara([p+t+u+v,p+t-u+v,p+t-u-v,p+t+u-v],c,k)
def disco(x,y,z,r,h,c,n=12):
    p=V((x,y,z))
    tubo(p,p+Z*h,r,r,c,n)
def frente(p,r,c,brilla=False):
    tubo(p,p-Y*.012,r,r,c,14,brilla)
def estrella(p,r,c):
    a=[p+(X*sin(tau*i/10)+Z*cos(tau*i/10))*r*(.49 if i%2 else 1) for i in range(10)]
    for j in range(10):cara([a[j-1],a[j],p-Y*.025],c,1 if j%2 else .82,True)
def guardar(n):
    pieza(n)
    muebles.append(n)

# Mesa. Patas ligeramente abiertas, filete de madera, paño, dos sillas y refrescos.
for s in [-1,1]:
    for t in [-1,1]:
        tubo(V((s*.61,t*.61,0)),V((s*.51,t*.51,.76)),.053,.069,nogal,7)
        tubo(V((s*.61,t*.61,0)),V((s*.60,t*.60,.085)),.059,.06,miel,7)
    for i in [-1,1]:
        for j in [-1,1]:
            tubo(V((s*1.11+i*.26,.27*j,0)),V((s*1.11+i*.20,.21*j,.49)),.035,.044,noche,6)
        tubo(V((s*1.29,i*.233,.44)),V((s*1.41,i*.233,1.074)),.045,.051,miel,7)
    caja(s*1.11,0,.48,.523,.61,.096,nogal)
    caja(s*1.11,0,.54,.544,.618,.069,fresa if s<0 else 'ffc329')
    for i in range(3):caja(s*(1.344+i*.026),0,.772+i*.125,.083,.581,.099,marfil)
    caja(s*1.405,0,1.081,.104,.64,.055,pino)
for z,w,h,c in [(.712,1.315,.122,noche),(.778,1.535,.065,miel),(.825,1.569,.06,nogal),(.87,1.581,.048,pino),(.895,1.48,.012,luz),(.903,1.45,.02,'085e58'),(.914,1.372,.004,'087369')]:
    caja(0,0,z,w,w,h,c)
for s in [-1,1]:
    for i in range(-5,6):
        disco(.123*i,.754*s,.895,.016,.009,luz,6)
        disco(.753*s,.123*i,.895,.016,.009,luz,6)
    for t in [-1,1]:
        disco(.739*s,.739*t,.895,.036,.013,miel)
        disco(.739*s,.739*t,.908,.022,.005,marfil)
guardar('MesaDomino')

# Recorte independiente para recoger las fichas de muestra al comenzar.
def ficha(x,y,a,b,vertical=False):
    u,v=(Y,-X) if vertical else (X,Y)
    def tablita(z,w,d,h,c):caja(x,y,z,d if vertical else w,w if vertical else d,h,c)
    tablita(.932,.263,.129,.034,noche)
    tablita(.956,.256,.124,.031,marfil)
    tablita(.973,.008,.11,.005,nogal)
    for s,n in [(-1,a),(1,b)]:
        for i,j in [(0,0)]*(n%2)+[(-1,-1),(1,1)]*(n>=2)+[(-1,1),(1,-1)]*(n>=4)+[(-1,0),(1,0)]*(n==6):
            p=V((x,y,0))+u*(s*.063+i*.036)+v*j*.036
            disco(p.x,p.y,.973,.012,.005,noche,8)
ficha(-.414,.05,6,4)
ficha(-.144,.05,4,2)
ficha(.061,.05,2,2,True)
ficha(.265,.05,2,5)
ficha(.47,-.02,5,1,True)
for j in range(5):
    caja(-.325+j*.16,-.493,1.041,.137,.067,.243,noche)
    caja(-.325+j*.16,-.494,1.05,.117,.072,.215,marfil)
for s in [-1,1]:
    x=s*.564
    disco(x,.505,.918,.106,.021,nogal)
    tubo(V((x,.505,.94)),V((x,.505,1.105)),.058,.081,'11bee0' if s<0 else fresa)
    disco(x,.505,1.106,.085,.024,marfil)
    disco(x,.505,1.131,.071,.003,'542233')
guardar('FichasDomino')

# Vitrina vista de frente. En la tienda encaja bajo el toldo.
caja(0,.12,.79,2.98,.095,1.56,noche)
for j,c in enumerate(['c63a4d','008781','5d4196']):
    x=(j-1)*.938
    for k in range(2):
        z=.45+.716*k
        caja(x,.06,z,.87,.036,.661,'472337')
        for i in range(-3,4):caja(x+i*.118,.028,z,.11,.034,.635,'582a3e' if i%2 else '623046')
        caja(x,.003,z+.221,.76,.04,.13,c)
        for s in [-1,1]:
            caja(x+s*.352,-.024,z+.224,.021,.032,.127,luz)
            frente(V((x+s*.3,-.023,z+.22)),.022,luz,True)
        frente(V((x,-.032,z+.105)),.182,noche)
        estrella(V((x,-.049,z+.106)),.112,'995940')
        caja(x,-.139,z-.30,.613,.401,.047,noche)
        caja(x,-.353,z-.298,.43,.031,.043,miel)
for i in range(4):
    x=(i-1.5)*.938
    caja(x,-.15,.8,.08,.418,1.52,nogal)
    caja(x,-.36,.8,.062,.026,1.484,pino)
    caja(x,-.38,.8,.014,.019,1.466,miel)
for z in [.079,.795,1.512]:
    caja(0,-.126,z,2.972,.472,.092,pino)
    caja(0,-.372,z,2.99,.05,.062,nogal)
    caja(0,-.403,z+.022,3,.018,.026,miel)
caja(0,-.116,1.599,3.101,.558,.093,miel)
caja(0,-.118,1.662,3.179,.59,.052,nogal)
for i in range(-7,8):frente(V((i*.2,-.406,1.594)),.024,marfil,True)
guardar('VitrinaPatio')

def pedestal():
    for z,r,h,c in [(0,.214,.045,nogal),(.045,.188,.035,miel),(.08,.169,.056,noche),(.136,.174,.022,luz)]:
        disco(0,0,z,r,h,c)
    caja(0,-.164,.109,.161,.013,.046,luz)
pedestal()
for z,d,r,R,c in [(.158,.22,.108,.046,'e98911'),(.22,.281,.046,.085,luz),(.28,.356,.084,.171,'e98911'),(.356,.528,.17,.194,'ffc422'),(.528,.554,.21,.213,luz)]:
    tubo(Z*z,Z*d,r,R,c,18)
disco(0,0,.555,.18,.004,nogal)
for s in [-1,1]:
    for i in range(11):
        def asa(j):
            a=j*pi/11
            return V((s*(.148+.151*sin(a)),0,.409+.109*cos(a)))
        tubo(asa(i),asa(i+1),.026,.026,'ffb812',7)
frente(V((0,-.192,.441)),.082,fresa)
estrella(V((0,-.208,.441)),.066,marfil)
guardar('TrofeoTejo')
pedestal()
tubo(Z*.156,Z*.354,.114,.207,'db8013',16)
tubo(Z*.354,Z*.437,.219,.156,'ffbd22',16)
for s in [-1,1]:
    disco(.134*s,-.037,.407,.085,.081,luz)
    p=V((.137*s,-.113,.468))
    frente(p,.071,luz);frente(p-Y*.016,.046,noche);frente(p-Y*.032+Z*.014-X*.01,.014,marfil,True)
    tubo(V((.145*s,0,.25)),V((.239*s,-.129,.167)),.075,.051,'ffa122')
    for i in range(3):disco(s*(.229+i*.028),-.155,.156,.021,.026,luz,6)
frente(V((0,-.194,.32)),.107,luz)
frente(V((0,-.21,.32)),.083,noche)
caja(0,-.233,.287,.128,.016,.034,'f56034')
guardar('TrofeoSapo')

# Cada barrio aporta un gallardete con un color propio.
for j,c in enumerate([fresa,jade,'754ac4']):
    tubo(Z*.02,Z*.89,.026,.022,nogal,7)
    disco(0,0,.882,.044,.063,miel,8)
    caja(.233,0,.811,.56,.057,.046,luz)
    for w,y,h,t in [(.216,0,.168,miel),(.184,-.012,.207,c)]:
        cara([(.24-w,y,.79),(.24+w,y,.79),(.24+w,y,h+.156),(.24,y,h),(.24-w,y,h+.156)],t)
    estrella(V((.24,-.043,.524)),.136,marfil)
    guardar('Gallardete'+str(j))
# El canal de selección permite animar la cadena completa en un solo dibujo.
def marca_ficha(p):
    if p.z<.99 and -.20<p.y<.23:
        return 30+sum(p.x>t for t in (-.279,-.009,.129,.4))
    return 0
if '--solo-fichas' in sys.argv:
    exportar('FichasDomino',marcas={'FichasDomino':marca_ficha})
else:
    exportar(*muebles,marcas={'FichasDomino':marca_ficha})
for name,pos in zip(muebles,[(0,0,0),(0,0,0),(0,2,0),(0,1.81,.89),(0,1.81,.177),(-1,2,1.69),(-.25,2,1.69),(.5,2,1.69)]):
    bpy.data.objects[name].location=pos
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        v=area.spaces.active
        v.shading.light='FLAT'
        v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,.5,1.35)
        v.region_3d.view_distance=5
if '--solo-fichas' not in sys.argv:
    bpy.ops.wm.save_as_mainfile(filepath=str(base/'Club.blend'),compress=True)
