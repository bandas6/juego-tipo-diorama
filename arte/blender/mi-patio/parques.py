"""Tablero de parqués rápido para montar sobre la mesa de Club.blend."""
import bpy, sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
tinta='291735'; nogal='913b2e'; marfil='fff1c9'; miel='f89d28'; verde='00857b'
colores=['ffbf20','009b86','e93850','2074be']
paso=1.26/13
def centro(x,y,z):return V(((x-6)*paso,(6-y)*paso,z))
def placa(x,y,w,h,z,c):
    p=centro(x,y,z)
    a,b=X*w*paso*.5,Y*h*paso*.5
    cara([p-a-b,p+a-b,p+a+b,p-a+b],c)
def estrella(p,r,c):
    for i in range(10):
        def radio(k):
            return (X*sin(k*pi/5)+Y*cos(k*pi/5))*r*(.46 if k%2 else 1)
        cara([p,p+radio(i),p+radio(i+1)],c)
def giro(x,y,n):
    for _ in range(n):x,y=12-y,x
    return x,y
def bisel(x,y,lado,z,color,borde):
    # Esmalte sobre tabla, con el reflejo en los cantos superior e izquierdo.
    p=centro(x,y,z)
    signos=[(-1,-1),(1,-1),(1,1),(-1,1)]
    def aro(r,h):
        return [p+(X*a+Y*b)*paso*r+Z*h for a,b in signos]
    a=aro(lado/2,0)
    b=aro(lado/2-borde,.0014)
    for k,luz in enumerate([.65,.8,1.23,1.11]):
        j=(k+1)%4
        cara([a[k],a[j],b[j],b[k]],color,luz)
    cara(b,color)
def moneda(x,y,z,r,c,n=24):
    p=centro(x,y,z)
    cara([p+(X*cos(i*2*pi/n)+Y*sin(i*2*pi/n))*paso*r for i in range(n)],c)
def roseta(x,y,color):
    p=centro(x,y,.936)
    for i in range(16):
        t=i*pi/8
        u=X*sin(t)+Y*cos(t)
        v=Y*sin(t)-X*cos(t)
        cara([p,p+paso*(u*2.04-v*.13),p+paso*(u*2.04+v*.13)],color,1.26)
    for k,(r,c) in enumerate([(1.57,tinta),(1.47,miel),(1.36,marfil),(1.28,color)]):
        moneda(x,y,.937+k*.0006,r,c,40)
    estrella(centro(x,y,.94),paso*1.16,tinta)
    estrella(centro(x,y,.941),paso*.92,marfil)
    estrella(centro(x,y,.942),paso*.59,miel)
for z,w,c in [(.919,13.98,tinta),(.924,13.88,'ffdb72'),(.926,13.74,nogal),(.927,13.41,miel),(.93,13.28,tinta)]:
    placa(6,6,w,w,z,c)
for q,color in enumerate(colores):
    x,y=giro(2,2,q)
    bisel(x,y,4.92,.931,color,.15)
    placa(x,y,4.48,4.48,.933,tinta)
    placa(x,y,4.35,4.35,.934,color)
    for u in [-1,1]:
        for v in [-1,1]:
            moneda(x+1.88*u,y+1.88*v,.936,.116,tinta,10)
            moneda(x+1.88*u,y+1.88*v,.937,.075,marfil,10)
    if q%2==0:
        for u in [-1,1]:
            placa(x,y+1.47*u,2.5,.055,.935,tinta)
            estrella(centro(x,y+1.47*u,.936),paso*.55,color)
            estrella(centro(x,y+1.47*u,.937),paso*.39,tinta)
        for i in [-1,1]:
            for k,(r,c) in enumerate([(.91,marfil),(.81,tinta),(.68,nogal),(.59,marfil)]):
                moneda(x+i,y,.935+k*.00065,r,c)
    else:
        roseta(x,y,color)
    for i,(u,v) in enumerate([(0,6),(0,5),(1,5),(2,5),(3,5),(4,5),(5,4),(5,3),(5,2),(5,1),(5,0)]):
        a,b=giro(u,v,q)
        bisel(a,b,.953,.933,color if i==1 else 'fff3d6',.072)
        if i in [1,7]:
            estrella(centro(a,b,.936),.039,tinta)
            if i==7:estrella(centro(a,b,.937),.022,miel)
    for i in range(1,6):
        a,b=giro(i,6,q)
        bisel(a,b,.953,.933,color,.078)
        p=centro(a,b,.936)
        u=V((cos(q*pi/2),-sin(q*pi/2),0))
        v=u.cross(Z)
        cara([p+.023*u,p-.012*u+.018*v,p-.012*u-.018*v],tinta)
    a,b=giro(5,5,q)
    bisel(a,b,.95,.933,color,.07)
moneda(6,6,.936,.73,tinta)
moneda(6,6,.937,.62,miel)
estrella(centro(6,6,.938),.052,tinta)
estrella(centro(6,6,.939),.035,marfil)
pieza('TableroParques')
for q,color in [(0,colores[0]),(2,colores[2])]:
    for x,y in [giro(0,5,q),giro(3,2,q)]:
        p=centro(x,y,.938)
        for z,h,r,s,c in [(0,.012,.042,.041,tinta),(.012,.017,.039,.032,color),(.029,.042,.03,.017,color),(.071,.021,.018,.03,marfil),(.092,.021,.03,.019,color)]:
            tubo(p+z*Z,p+(z+h)*Z,r,s,c,12)
pieza('PeonesParques')
# Un solo dibujo para las dos parejas. Guardar la identidad de cada peón
# en el mismo canal que usan las fichas de dominó.
def peon(p):
    return 41 + (2 if p.x > 0 else 0) + (1 if abs(p.y) > 2.5*paso else 0)
marcas={'PeonesParques':peon}
if '--solo-peones' in sys.argv:
    exportar('PeonesParques',marcas=marcas)
else:
    exportar('TableroParques','PeonesParques',marcas=marcas)
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        view=area.spaces.active
        view.shading.light='FLAT'
        view.shading.color_type='VERTEX'
        view.region_3d.view_location=(0,0,.93)
        view.region_3d.view_distance=1.6
if '--solo-peones' not in sys.argv:
    bpy.ops.wm.save_as_mainfile(filepath=str(base/'Parques.blend'),compress=True)
