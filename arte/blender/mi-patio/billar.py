"""Salón de Mi Patio. Mesa de carambola sin troneras y taco. Blender 5.3."""
import bpy, sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
nogal='542035'; cedro='97332e'; tinta='1b1632'; oro='f9b030'; luz='ffdf70'
marfil='fff6dd'; grana='ff3044'; pano='0c9987'; ocre='ffbe0b'
def caja(p,w,d,h,c):
    p=V(p)
    a,b,f=X*w/2,Y*d/2,Z*h/2
    for u,v,t,k in [(a,b,f,1),(a,-b,-f,.56),(a,f,-b,.94),(a,-f,b,.78),(b,f,a,.81),(b,-f,-a,.69)]:
        cara([p+t+u+v,p+t-u+v,p+t-u-v,p+t+u-v],c,k)

# Ancho y largo útiles de 1,42 y 2,84 metros. Fieltro a 80 cm del piso.
for s in [-1,1]:
    for t in [-1,1]:
        p=V((1.22*s,.57*t,0))
        for z,h,a,b,c in [(0,.054,.123,.123,tinta),(.05,.095,.111,.106,oro),(.142,.30,.097,.128,cedro),(.44,.082,.14,.15,nogal),(.51,.097,.155,.168,oro)]:
            tubo(p+z*Z,p+(z+h)*Z,a,b,c,8)
# Perfil continuo con esquinas redondeadas. El exterior mide 3,16 x 1,74 m.
def contorno(d,z,r):
    pts=[]
    for n,(s,t) in enumerate([(1,1),(-1,1),(-1,-1),(1,-1)]):
        for j in range(7):
            a=(n+j/6)*pi/2
            pts.append(V((s*(1.42+d-r)+r*cos(a),t*(.71+d-r)+r*sin(a),z)))
    return pts

def moldura(perfil):
    previo=None
    for d,z,r,c in perfil:
        actual=contorno(d,z,r)
        if previo:
            for i,p in enumerate(previo):
                cara([previo[i-1],p,actual[i],actual[i-1]],c)
        previo=actual

# Faldón, dos filetes de latón y pasamanos de caoba.
moldura([(.052,.54,.085,None),(.094,.59,.116,'341832'),(.099,.604,.118,'ac5d2b'),
         (.105,.61,.12,'ffd982'),(.113,.624,.12,'371421'),(.126,.746,.123,'7b3028'),
         (.14,.756,.125,'cb7844'),(.146,.768,.126,'3b1c2a'),(.154,.776,.125,'ffd78a'),
         (.16,.79,.125,'4d2631'),(.16,.832,.125,'291c2b'),(.156,.845,.121,'bd6a31'),
         (.15,.851,.115,'ffe19b'),(.142,.854,.107,'643426'),(.073,.854,.038,'883823'),
         (.067,.854,.032,'ecb863'),(.060,.85,.025,'351d29'),(.053,.845,.018,'221a29'),
         (.05,.79,.015,'2c192a')])
caja((0,0,.795),2.85,1.43,.01,pano)

def estrella(p,a,b,r,c):
    pts=[]
    for j in range(16):
        ang=j*pi/8
        radio=r*(1 if j%4==0 else .72 if j%2==0 else .36)
        pts.append(p+radio*(a*cos(ang)+b*sin(ang)))
    cara(pts,c)

for s in [-1,1]:
    for borde in [0,1]:
        a,b=(X,Y) if borde==0 else (Y,X)
        ancho,mitad=(.71,1.42) if borde==0 else (1.42,.71)
        # El vértice de contacto de cada banda coincide con la física.
        perfil=[(.003,.795,None),(0,.831,'044343'),(.006,.837,'73e4c7'),
                (.048,.847,'0b887b'),(.055,.846,'085951'),(.06,.842,'092f32')]
        for (d,z,_),(e,h,c) in zip(perfil,perfil[1:]):
            u=b*s*(ancho+d)+Z*z
            v=b*s*(ancho+e)+Z*h
            cara([u-a*(mitad+d),u+a*(mitad+d),v+a*(mitad+e),v-a*(mitad+e)],c)
        for j in range(-3 if borde==0 else -1,4 if borde==0 else 2):
            p=s*b*(ancho+.107)+a*j*.355+Z*.855
            cara([p+.029*a,p+.03*b,p-.029*a,p-.03*b],'361624')
            p+=Z*.001
            cara([p+.019*a,p+.024*b,p-.019*a,p-.024*b],marfil if j else luz)
            if not j:
                for t in [-1,1]:
                    q=p+t*a*.056
                    cara([q+b*.014,q+t*a*.046,q-b*.014],'e8a34f')
    for t in [-1,1]:
        # Escuadras de ébano con estrella y hojas talladas en las dos alas.
        u,v=s*X,t*Y
        p=u*1.42+v*.71
        def placa(p,radio,tono):
            arco=[p+(.035+radio*cos(i*pi/16))*u+(.035+radio*sin(i*pi/16))*v for i in range(9)]
            cara([p+.061*(u+v),p+.061*u-.143*v,p+(.035+radio)*u-.192*v,
                  *arco,p+(.035+radio)*v-.192*u,p+.061*v-.143*u],tono)
        for h,r,c in [(.855,.114,'ecb45c'),(.856,.104,'281829')]:
            placa(p+Z*h,r,c)
        centro=p+.087*(u+v)+Z*.857
        estrella(centro,u,v,.049,'ffcd63')
        for a,b in [(u,v),(v,u)]:
            for i in range(3):
                q=p+(.105-i*.005)*a+(.018-i*.057)*b+Z*.857
                cara([q+.027*b,q+.017*a,q-.041*b-.009*a,q-.013*a],'f5bb61')
            q=p+.105*a-.17*b+Z*.857
            cara([q+.016*b,q+.014*a,q-.016*b,q-.014*a],marfil)
        for i in range(3):
            q=u*(.45+i*.137)+v*.833+Z*.692
            cara([q+.046*X,q+.039*Z,q-.046*X,q-.039*Z],luz)

# Los tres paños comparten el mismo perfil y los puntos de salida.
for a in [-.71,0,.71]:
    tubo(X*a+Z*.8006,X*a+Z*.8009,.007,.007,'82ddbf',8)
estructura=vtx[:],caras[:],tintas[:]
def sello(x,y):
    return X*y-Y*x+Z*.80045
def trazo(pts,ancho=.012):
    for a,b in zip(pts,pts[1:]):
        p,q=sello(*a),sello(*b)
        n=(q-p).normalized().cross(Z)*ancho*.5
        cara([p-n,p+n,q+n,q-n],'087966')

# Una naranja cortada para la plaza y la espadaña del mirador.
for id,nombre in enumerate(['BillarAlameda','BillarMirador']):
    if id==0:
        for radio in [.231,.26]:
            trazo([(radio*cos(tau*i/48),radio*sin(tau*i/48)-.041) for i in range(49)],.013)
        for j in range(8):
            a=tau*j/8
            trazo([(r*cos(a),r*sin(a)-.041) for r in [.046,.23]],.015)
        for lado in [-1,1]:
            cara([sello(0,.22),sello(.09*lado,.31),sello(.215*lado,.322),sello(.125*lado,.234)],'087966')
    else:
        trazo([(-.225,-.174),(-.225,.025),(-.099,.111),(-.099,.206),(0,.268),
               (.099,.206),(.099,.111),(.225,.025),(.225,-.174)],.023)
        trazo([(-.267,-.177),(.267,-.177)],.024)
        for x in [-.133,.133,0]:
            y=.112 if x==0 else -.174
            r=.036 if x==0 else .048
            borde=[(x-r,y)]+[(x-r*cos(pi*i/12),y+2*r+r*sin(pi*i/12)) for i in range(13)]+[(x+r,y)]
            trazo(borde,.015)
        trazo([(0,.264),(0,.348)],.015)
        trazo([(-.036,.311),(.036,.311)],.015)
        for s in [-1,1]:
            trazo([(s*.26,-.233),(s*.094,-.233),(0,-.28)],.012)
            estrella(sello(s*.23,.164),X,Y,.046,'087966')
    for i,p in enumerate(vtx):
        color=None
        if abs(p.z-.80)<.00001:color=['147bbd','754998'][id]
        if abs(p.z-.80045)<.00001:color=['145084','4a2a64'][id]
        if color:tintas[4*i:4*i+3]=[int(color[j:j+2],16)/255 for j in (0,2,4)]
    pieza(nombre)
    exportar(nombre)
    bpy.data.objects[nombre].location.y=(id+1)*2.2
    vtx.extend(estructura[0])
    caras.extend(estructura[1])
    tintas.extend(estructura[2])

# Sello de Siloé tejido en el centro. Trazos propios y dos laureles.
estrella(sello(0,.195),X,Y,.095,'087966')
for lado in [-1,1]:
    trazo([(lado*x,y) for x,y in [(0,.105),(.04,.128),(.094,.09),(.14,.107),(.229,.045)]],.017)
    trazo([(lado*.219,.01),(lado*.335,.01)],.009)
    trazo([(lado*.219,-.042),(lado*.30,-.042)],.009)
    trazo([(lado*.025,-.215),(lado*.125,-.19),(lado*.228,-.126)],.009)
    for i in range(5):
        q=sello(lado*(.07+i*.036),-.205+i*.018)
        cara([q,q+X*.048+Y*lado*.012,q+X*.077-Y*lado*.003,q+X*.035-Y*lado*.014],'087966')
        cara([q,q-X*.026-Y*lado*.032,q-X*.028-Y*lado*.065,q-X*.007-Y*lado*.039],'087966')
    for r in [.30,.32]:
        trazo([(lado*r*cos(.9+i*.123),r*sin(.9+i*.123)) for i in range(5)],.008)
letras=[[(4,6),(0,6),(0,3),(4,3),(4,0),(0,0)],[(2,0),(2,6)],[(0,6),(0,0),(4,0)],
        [(0,0),(0,6),(4,6),(4,0),(0,0)],[(4,6),(0,6),(0,0),(4,0)]]
for x,glifo in zip([-.196,-.14,-.054,.035,.132],letras):
    trazo([(x+.014*i,-.066+.014*j) for i,j in glifo],.019)
trazo([(.132,-.024),(.179,-.024)],.017)
trazo([(.147,.04),(.179,.057)],.013)
pieza('Billar')
nombres=['Billar']
def bola(nombre,c):
    # Semiesferas de color por vértice y pequeños puntos de rotación.
    def vert(i,j):
        t=i*pi/12
        return V((sin(t)*cos(j*tau/20),sin(t)*sin(j*tau/20),cos(t)))
    for i in range(12):
        for j in range(20):
            pla=[vert(i,j),vert(i,j+1),vert(i+1,j+1),vert(i+1,j)]
            if i==0:pla.pop(1)
            if i==11:pla.pop()
            n=sum(pla,V((0,0,0))).normalized()
            cara([p*.03075 for p in pla],c,.81+.26*n.z-.10*n.x+.066*n.y)
    for v in [X,Y,Z,-X,-Y,-Z]:
        u=v.orthogonal().normalized()
        w=v.cross(u)
        cara([v*.0309+(u*cos(i*tau/9)+w*sin(i*tau/9))*.0034 for i in range(9)],nogal if c!=grana else marfil)
    pieza(nombre);nombres.append(nombre)
for n,c in [('BolaMarfil',marfil),('BolaOro',ocre),('BolaRoja',grana)]:bola(n,c)
for z,r,c in [(.0001,.037,'0d5796'),(.0002,.030,'102f6e')]:
    cara([(r*cos(i*tau/24),r*sin(i*tau/24),z) for i in range(24)],c)
pieza('SombraBillar');nombres.append('SombraBillar')
for d,h,r,s,c in [(0,.012,.006,.006,'34ddfa'),(.012,.04,.006,.006,marfil),(.052,.896,.006,.013,'ffcd78'),(.948,.052,.013,.013,nogal),(1,.027,.014,.014,luz),(1.027,.35,.014,.016,'562651'),(1.377,.043,.016,.016,oro),(1.42,.017,.016,.016,tinta)]:
    tubo(-Y*d,-Y*(d+h),r,s,c,12)
pieza('Taco');nombres.append('Taco')
exportar(*nombres)
for n,pos in zip(nombres[1:],[(0,.2,.83075),(-.71,0,.83075),(.71,0,.83075),(0,.2,.801),(0,.14,.831)]):
    bpy.data.objects[n].location=pos
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        v=area.spaces.active
        v.shading.light='FLAT'
        v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,0,.55)
        v.region_3d.view_distance=3.25
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Billar.blend'),compress=True)
