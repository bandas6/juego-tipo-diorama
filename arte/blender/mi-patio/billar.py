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
marfil='fff6dd'; grana='ff3044'; azul='1375ba'; ocre='ffbe0b'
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
for z,w,d,h,c in [(.581,2.976,1.55,.083,tinta),(.625,3.05,1.62,.02,oro),(.687,3.085,1.67,.11,cedro),(.753,3.112,1.697,.031,nogal),(.769,3.124,1.708,.019,luz),(.783,3.148,1.722,.023,tinta),(.795,2.85,1.43,.01,azul)]:
    caja((0,0,z),w,d,h,c)
for s in [-1,1]:
    for borde in [0,1]:
        a,b=(X,Y) if borde==0 else (Y,X)
        ancho=.71 if borde==0 else 1.42
        half=1.42 if borde==0 else .71
        for dist,w,h,z,c in [(.078,.156,.058,.815,cedro),(.045,.09,.051,.815,'0e416d'),(.028,.057,.034,.829,'19a1c5'),(.060,.009,.01,.846,oro),(.148,.014,.013,.847,nogal)]:
            caja(s*b*(ancho+dist)+z*Z,2*half if not borde else w,w if not borde else 2*half,h,c)
        for j in range(-3 if borde==0 else -1,4 if borde==0 else 2):
            p=s*b*(ancho+.105)+a*j*.355+Z*.85
            cara([p+.017*a,p+.026*b,p-.017*a,p-.026*b],marfil if j else luz)
    for t in [-1,1]:
        p=X*1.495*s+Y*.787*t
        caja(p+.826*Z,.157,.157,.067,nogal)
        tubo(p+.854*Z,p+.865*Z,.052,.047,oro,16)
        tubo(p+.865*Z,p+.869*Z,.022,.022,tinta,12)
        for i in range(3):
            q=X*t*(.45+i*.137)+Y*s*.837+Z*.692
            cara([q+.046*X,q+.039*Z,q-.046*X,q-.039*Z],luz)
for a in [-.71,0,.71]:
    tubo(X*a+Z*.8001,X*a+Z*.8005,.007,.007,'67cfe9',8)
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
