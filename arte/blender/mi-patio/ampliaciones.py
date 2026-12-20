"""Módulos de crecimiento de D. En metros y en las coordenadas de PatioD."""
import bpy,sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
miel='fcb22a'; oro='ffda58'; rojo='f5374c'; marfil='fff1c6'; cedro='91412c'
turquesa='03a89f'; verde='205753'; madera='cb682e'; tinta='251832'; mora='743890'
def caja(x,y,z,w,d,h,c):
    p=V((x,y,z));a,b,f=X*w/2,Y*d/2,Z*h/2
    for u,v,t,k in [(a,b,f,1.08),(a,-b,-f,.56),(a,f,-b,.94),(a,-f,b,.78),(b,f,a,.81),(b,-f,-a,.69)]:
        cara([p+t+u+v,p+t-u+v,p+t-u-v,p+t+u-v],c,k)
def poste(x,y,z,h,r,c):tubo(V((x,y,z)),V((x,y,z+h)),r,r,c,9)
def foco(x,y,z,c=oro,r=.07):tubo(V((x,y,z)),V((x,y,z+.11)),r,r*.85,c,8,True)
def tablones(s,c):
    x=s*5.39
    for z,w,d,h,t in [(-.58,2.71,5.63,.69,tinta),(-.28,2.81,5.76,.11,miel),(-.143,2.76,5.69,.17,cedro)]:
        caja(x,0,z,w,d,h,t)
    for i in range(17):caja(x,(i-8)*.335,-.007,2.74,.32,.1,madera if i%2 else 'e8873c')
    for j in range(-3,4):
        poste(x+s*1.3,j*.88,.05,.82,.061,cedro)
        foco(x+s*1.3,j*.88,.87)
    for h in [.32,.71]:caja(x+s*1.3,0,h,.071,5.47,.085,c)
    for j in range(6):
        caja(x-1+j*.4,-2.888,-.225,.23,.03,.178,c if j%2 else marfil)
def butaco(x,y,c):
    poste(x,y,.045,.056,.285,tinta)
    poste(x,y,.10,.53,.08,miel)
    poste(x,y,.6,.13,.31,c)
    poste(x,y,.73,.032,.27,marfil)
def feston(a,b,n):
    previo=a
    for i in range(1,n+1):
        t=i/n
        p=a.lerp(b,t)-Z*.36*sin(pi*t)
        tubo(previo,p,.022,.022,tinta,5)
        tubo(p-Z*.134,p-Z*.031,.076,.046,oro if i%2 else marfil,7,True)
        previo=p

# El puesto de jugos, toldo de lona rayado y dos asientos altos.
x=-5.39
tablones(-1,turquesa)
for i in [-1,1]:
    poste(x+i*1.04,1.53,.03,2.84,.072,verde)
    butaco(x+i*.61,-.91,rojo)
    p=V((x+.85*i,-1.99,.04))
    tubo(p,p+.41*Z,.21,.31,rojo,9)
    for n in range(6):
        t=tau*n/6
        hoja(p+.33*Z,p+V((.36*cos(t),.36*sin(t),.73)),V((-.125*sin(t),.125*cos(t),0)),.14*Z,'71be34' if n%2 else '14914f')
caja(x,.72,.6,2.29,1.28,1.09,verde)
for i in range(8):
    caja(x+(i-3.5)*.28,.061,.623,.246,.06,.945,turquesa if i%2 else '16877b')
caja(x,.69,1.181,2.41,1.45,.145,miel)
for i in range(9):
    u=x+(i-4)*.284
    c=marfil if i%2 else rojo
    a=V((u-.142,-.24,2.29));b=a+X*.284;d=V((0,2.5,.54))
    cara([a,b,b+d,a+d],c)
    caja(u,-.234,2.17,.283,.04,.24,c)
    foco(u,-.26,1.976)
for i in range(4):
    u=x-.846+i*.548
    caja(u,.31,1.294,.515,.53,.135,cedro)
    for j in range(5):
        p=V((u+(.12 if j%2 else -.12),.29+(.116 if j%4>1 else -.116),1.35))
        if j==4:p=V((u,.29,1.52))
        tubo(p,p+Z*.126,.113,.084,['f04c46','fda717','90ca37','d93b6d'][i],8)
        tubo(p+Z*.116,p+Z*.17,.026,.016,verde,5)
    poste(u,.95,1.255,.37,.155,marfil)
    poste(u,.95,1.625,.053,.158,turquesa)
    poste(u,.95,1.678,.19,.027,rojo)
feston(V((-6.48,1.49,2.85)),V((-3.8,2.2,3.18)),9)
pieza('JugosPatio')

# La tarima de la verbena. Dos congas, dos bafles y luces de camerino.
x=5.39
tablones(1,mora)
caja(x,.61,.24,2.58,3.38,.38,tinta)
caja(x,.61,.468,2.62,3.42,.09,oro)
caja(x,.61,.535,2.57,3.38,.05,mora)
for i in [-1,1]:
    u=x+1.067*i
    poste(u,2.098,.55,2.73,.084,miel)
    caja(u,1.26,1.37,.632,.72,1.67,tinta)
    for h,r in [(1.061,.242),(1.819,.183)]:
        p=V((u,.89,h))
        for j,(k,c) in enumerate([(1,miel),(.84,mora),(.58,tinta),(.29,'c188c8')]):
            tubo(p-Y*.012*j,p-Y*.012*(j+1),r*k,r*k,c,12)
    p=V((x+.386*i,.055,.57));h=1.2+i*.127
    tubo(p,p+Z*h,.18,.331,rojo if i<0 else turquesa,12)
    tubo(p+Z*h,p+Z*(h+.075),.348,.348,marfil,12)
    for z in [.08,h-.062]:poste(p.x,p.y,p.z+z,.061,.18+.16*z/h,miel)
    butaco(x+i*.71,-1.918,mora)
caja(x,2.09,3.29,2.65,.198,.195,tinta)
for i in range(9):foco(x+(i-4)*.29,1.96,3.187,oro if i%2 else 'ff6a7e',.11)
for i in range(13):
    t=tau*i/13
    foco(x+.574*cos(t),1.903,2.416+.574*sin(t))
for i in range(10):
    def p(j):return V((x+.49*cos(pi*j/5)*(.49 if j%2 else 1),1.854,2.455+.49*sin(pi*j/5)*(.49 if j%2 else 1)))
    cara([p(i),p(i+1),V((x,1.792,2.455))],oro if i%2 else miel,1,True)
feston(V((6.46,2.097,3.29)),V((1.97,3.38,3.31)),12)
pieza('TarimaPatio')
exportar('JugosPatio','TarimaPatio')
for a in bpy.context.screen.areas:
    if a.type=='VIEW_3D':
        a.spaces.active.shading.light='FLAT'
        a.spaces.active.shading.color_type='VERTEX'
        a.spaces.active.region_3d.view_distance=14
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Ampliaciones.blend'),compress=True)
