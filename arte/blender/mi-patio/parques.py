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
colores=['ffc326',verde,'ed465d','2a73bb']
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
for z,w,c in [(.919,13.95,tinta),(.924,13.82,miel),(.927,13.45,nogal),(.93,13.2,tinta)]:
    placa(6,6,w,w,z,c)
for q,color in enumerate(colores):
    x,y=giro(2,2,q)
    placa(x,y,4.91,4.91,.932,color)
    placa(x,y,4.50,4.50,.933,tinta)
    placa(x,y,4.35,4.35,.934,color)
    if q%2==0:
        for i in [-1,1]:
            p=centro(x+i,y,.935)
            tubo(p,p+Z*.001,.072,.072,tinta,28)
            tubo(p+Z*.001,p+Z*.002,.058,.058,marfil,28)
    else:
        estrella(centro(x,y,.937),.164,marfil)
        estrella(centro(x,y,.938),.119,tinta)
    for i,(u,v) in enumerate([(0,6),(0,5),(1,5),(2,5),(3,5),(4,5),(5,4),(5,3),(5,2),(5,1),(5,0)]):
        a,b=giro(u,v,q)
        placa(a,b,.937,.937,.934,color if i==1 else marfil)
        if i in [1,7]:estrella(centro(a,b,.936),.033,tinta)
    for i in range(1,6):
        a,b=giro(i,6,q)
        placa(a,b,.925,.925,.934,color)
        p=centro(a,b,.936)
        u=V((cos(q*pi/2),-sin(q*pi/2),0))
        v=u.cross(Z)
        cara([p+.023*u,p-.012*u+.018*v,p-.012*u-.018*v],tinta)
    a,b=giro(5,5,q)
    placa(a,b,.912,.912,.934,color)
estrella(centro(6,6,.935),.043,marfil)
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
