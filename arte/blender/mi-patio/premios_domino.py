"""Los premios de dominó se cargan solo en la vitrina de Mi Patio."""
from pathlib import Path
import bpy, sys
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
oro='ffbd24';luz='ffe990';marfil='fff8cb';tinta='2a1836';madera='994020'
piezas=[]
def caja(x,y,z,w,d,h,c):
    p=V((x,y,z))
    a,b,f=X*w/2,Y*d/2,Z*h/2
    for u,v,t,k in [(a,b,f,1.09),(a,-b,-f,.56),(a,f,-b,.98),(a,-f,b,.78),(b,f,a,.84),(b,-f,-a,.69)]:
        cara([p+t+u+v,p+t-u+v,p+t-u-v,p+t+u-v],c,k)
def punto(x,z,r,c,y=-.12,n=10):
    t=V((x,y,z))
    tubo(t,t-Y*.009,r,r,c,n)
def ficha(x,y,z,w,h,c):
    caja(x,y,z,w,.051,h,c)
    caja(x,y-.028,z,w*.9,.016,h*.033,tinta)
    for lado in [-1,1]:
        for fila in [-1,0,1]:
            for mitad in [-1,1]:
                punto(x+mitad*w*.228,z+lado*h*.245+fila*h*.141,w*.082,tinta,y-.034,8)
def guardar(n):
    piezas.append(n)
    pieza(n)
for i,c in enumerate(('792336','194e7c','502a72')):
    # Un doble seis remata cada copa. Las asas quedan fuera de la ficha.
    for z,w,d,h,color in [(.032,.504,.28,.064,tinta),(.073,.493,.279,.026,oro),(.107,.377,.214,.042,c)]:
        caja(0,0,z,w,d,h,color)
    caja(0,-.15,.032,.246,.015,.031,luz)
    tubo(Z*.127,Z*.218,.092,.075,oro,12)
    tubo(Z*.193,Z*.343,.087,.235,oro,16)
    tubo(Z*.343,Z*.375,.239,.238,luz,16)
    for lado in [-1,1]:
        def asa(k):
            a=k*pi/9
            return V((lado*(.173+.141*sin(a)),0,.276+.095*cos(a)))
        for j in range(9):tubo(asa(j),asa(j+1),.022,.022,oro,7)
        punto(lado*.223,.374,.029,luz,-.03)
    caja(0,-.145,.4,.212,.066,.36,c)
    ficha(0,-.19,.402,.173,.317,marfil)
    guardar('CopaMesa'+str(i))
    # Muestra del paño con filete de nogal, tachuelas y ficha de marfil.
    caja(0,0,.298,.595,.118,.388,madera)
    caja(0,-.065,.298,.562,.048,.359,oro)
    caja(0,-.095,.298,.534,.038,.331,c)
    for lado in [-1,1]:
        for x in [-1,0,1]:punto(x*.241,.298+lado*.14,.011,marfil)
    ficha(0,-.143,.298,.126,.233,marfil)
    for s in [-1,1]:
        punto(s*.164,.295,.045,oro)
        punto(s*.164,.295,.021,c,-.132)
        caja(s*.161,0,.082,.076,.088,.087,madera)
    caja(0,0,.03,.506,.211,.055,oro)
    guardar('MuestraPano'+str(i))
exportar(*piezas)
for i,n in enumerate(piezas):bpy.data.objects[n].location=((i//2-1)*.938,0,.713 if i%2==0 else 0)
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        v=area.spaces.active
        v.shading.light='FLAT'
        v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,0,.67)
        v.region_3d.view_distance=2.75
bpy.ops.wm.save_as_mainfile(filepath=str(base/'PremiosDomino.blend'),compress=True)
