"""Molino de manivela y matera esmaltada para Mi Patio. Blender 5.3."""
from pathlib import Path
import sys
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
oro='ffb527';sol='ffe365';mora='83296c';cafe='6c2b21';jade='087666'
crema='fff1b2';mar='13d7c0';azul='2e375f';rojo='f93e35'

def torno(z,h,r,s,c,n=28):
    tubo(Z*z,Z*(z+h),r,s,c,n)

def cubo(x,y,z,w,d,h,c):
    p=V((x,y,z))
    a,b,f=X*w/2,Y*d/2,Z*h/2
    for u,v,t,k in [(a,b,f,1.09),(a,-b,-f,.56),(a,f,-b,.98),(a,-f,b,.76),(b,f,a,.88),(b,-f,-a,.71)]:
        cara([p+t+u+v,p+t-u+v,p+t-u-v,p+t+u-v],c,k)

def cuenta(p,u,v,w,color,n=10):
    antes=None
    for j in range(6):
        a=pi*(j/5-.5)
        fila=[p+w*sin(a)+(u*cos(i*tau/n)+v*sin(i*tau/n))*cos(a) for i in range(n)]
        if antes:
            for i in range(n):
                cara([antes[i-1],antes[i],fila[i],fila[i-1]],color,.53+.115*j+.11*cos(i*tau/n))
        antes=fila

def pedestal():
    torno(0,.032,.249,.249,negro)
    torno(.032,.024,.249,.231,oro)
    torno(.056,.012,.23,.23,azul)

pedestal()
cubo(0,0,.083,.35,.30,.042,cafe)
cubo(0,0,.177,.30,.25,.164,jade)
for s in (-1,1):
    for lado in (-1,1):
        cubo(s*.14,lado*.12,.178,.026,.021,.169,oro)
    cubo(0,s*.129,.17,.246,.018,.115,negro)
    cubo(0,s*.143,.17,.229,.02,.097,'d26624')
    cubo(0,s*.155,.17,.207,.014,.078,'993e25')
    tubo(V((0,s*.152,.17)),V((0,s*.187,.17)),.014,.026,sol,14)
    cubo(s*.152,0,.177,.01,.18,.114,'124944')
    for k in (-1,1):
        p=V((s*.162,k*.028,.18+k*.011))
        cuenta(p,X*.012,Y*.026,Z*.042,'ae4b20')
        tubo(p-Z*.03+X*s*.013,p+Z*.03+X*s*.013,.004,.004,crema,5)
for z,d,c in [(.26,.34,cafe),(.279,.37,oro),(.296,.34,cafe)]:
    cubo(0,0,z,d,d*.88,.019,c)
for t in [(.30,.03,.085,.078,negro),(.329,.085,.078,.146,'c26121'),
          (.413,.02,.159,.155,sol),(.433,.013,.148,.132,cafe),
          (.446,.038,.025,.022,oro)]:torno(*t)
for i in range(12):
    a=i*tau/12
    u=X*cos(a)+Y*sin(a);v=Z.cross(u)
    cuenta(u*.103+Z*.448,u*.025,v*.021,Z*.014,cafe if i%2 else '9b4223',7)
tubo(Z*.484,X*.204+Z*.506,.014,.014,oro)
tubo(X*.204+Z*.50,X*.204+Z*.559,.012,.012,crema)
cuenta(X*.204+Z*.572,X*.034,Y*.034,Z*.045,'de3722')
pieza('MolinoMauro')

pedestal()
for t in [(.068,.032,.133,.14,mora),(.10,.127,.14,.194,mar),
          (.227,.065,.194,.184,jade),(.292,.02,.18,.18,mora),
          (.312,.034,.212,.212,oro),(.346,.009,.202,.194,crema),
          (.355,.004,.181,.181,cafe)]:torno(*t)
# Rosetas de cinco pétalos aplicadas sobre el esmalte.
for i in range(8):
    a=i*tau/8
    u=X*sin(a)-Y*cos(a);v=Z.cross(u)
    p=u*.187+Z*.216
    for j in range(5):
        b=tau*j/5
        q=p+v*(.035*sin(b))+Z*(.035*cos(b))
        cuenta(q,u*.016,v*.024,Z*.024,crema if i%2 else 'eb3871',7)
    cuenta(p+u*.016,u*.016,v*.021,Z*.021,sol,8)
for i in range(14):
    a=i*2.4
    u=X*cos(a)+Y*sin(a)
    hoja(Z*.35,Z*(.42+.042*(i%3))+u*(.23-.027*(i%3)),Z.cross(u)*.058,Z*.09,
         ['53ae32','96d538','009871'][i%3])
for i in range(3):
    p=X*((i-1)*.113)+Y*(.05 if i==1 else -.022)+Z*(.579 if i==1 else .513)
    tubo(Z*.35,p,.009,.009,jade)
    for j in range(6):
        a=tau*j/6
        cuenta(p+(X*cos(a)+Z*sin(a))*.042,X*.033,Y*.021,Z*.032,rojo if i==1 else 'ff507e',8)
    cuenta(p-Y*.019,X*.031,Y*.021,Z*.031,sol)
pieza('MateraVera')
exportar('MolinoMauro','MateraVera')
for i,n in enumerate(('MolinoMauro','MateraVera')):
    bpy.data.objects[n].location.x=(i-.5)*.75
for a in bpy.context.screen.areas:
    if a.type=='VIEW_3D':
        v=a.spaces.active
        v.shading.light='FLAT';v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,0,.31)
        v.region_3d.view_distance=1.5
        v.region_3d.view_rotation=V((0,1,-.23)).to_track_quat('-Z','Y')
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Recuerdos-Norte.blend'),compress=True)
