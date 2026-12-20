"""Guirnalda de San Antonio con cinco estrellas de latón y cuatro rombos de vidrio."""
from pathlib import Path
import sys, bpy
sys.path.insert(0,str(Path(__file__).resolve().parent))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
def cable(t):
    return V((-1.81+3.95*t,-1.72+1.12*t,3.04+.13*t-1.07*t*(1-t)))
for j in range(28):
    tubo(cable(j/28),cable((j+1)/28),.011,.011,negro,5)
for t in (0,1):
    p=cable(t)
    tubo(p-.68*Z,p,.024,.024,'834032')
    tubo(p-.04*Z,p+.05*Z,.039,.031,'ffd337')
for j in range(9):
    p=cable(.176+.564*j/8)
    largo=.075+.042*(j%3)
    tubo(p,p-largo*Z,.009,.009,'45203f',5)
    p-=largo*Z
    tubo(p,p-.045*Z,.031,.038,'ee8138',8)
    if j%2:
        c='ff4586' if j%4==1 else '22e9ed'
        tubo(p-.04*Z,p-.132*Z,.02,.076,c,6,True)
        tubo(p-.132*Z,p-.244*Z,.076,.005,c,6,True)
        continue
    r=.153 if j==4 else .119
    p-=Z*(.026+r)
    def borde(i):
        a=i*tau/10
        return (X*sin(a)+Z*cos(a))*r*(.48 if i%2 else 1)
    for i in range(10):
        a,b=borde(i),borde(i+1)
        cara([p+a,p+b,p+b-Y*.032,p+a-Y*.032],'aa3820')
        cara([p+a,p+b,p],'ffac20',1,True)
        cara([p+a-Y*.032,p+b-Y*.032,p+b*.79-Y*.038,p+a*.79-Y*.038],'ff9021')
        cara([p+a*.79-Y*.038,p+b*.79-Y*.038,p-Y*.089],'fff6af' if i%2 else 'ffcb20',1,True)
    tubo(p-Y*.088,p-Y*.099,.026,.021,'fffad7',8,True)
pieza('Estrellas')
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        v=area.spaces.active
        v.shading.light='FLAT'
        v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,-1,2.75)
        v.region_3d.view_distance=3
bpy.ops.wm.save_as_mainfile(filepath=str(BASE/'Estrellas.blend'),compress=True)
exportar('Estrellas')
