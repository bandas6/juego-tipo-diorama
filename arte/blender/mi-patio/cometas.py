"""Cometas de las tres primeras vueltas. Coordenadas de PatioD, en metros."""
import bpy, sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
oro='ffd33e';azul='1578fa';rojo='fb294b';turquesa='1decdb';mora='a542eb'
tinta='25132e';marfil='fff6c6';naranja='ff862c'
centro=V((3.71,2.73,4.47))
# La varilla queda atada al extremo derecho del techo.
nudo=V((2.18,3.38,3.36))
arriba=V((0,.5,.866))
frente=V((0,-.866,.5))
def p(x,y,d=0):return centro+X*x+arriba*y+frente*d
def papel(puntos,c,d=0):
    cara([p(x,y,d) for x,y in puntos],c)
def borde(puntos,r=.026):
    for a,b in zip(puntos,puntos[1:]+puntos[:1]):
        tubo(p(*a),p(*b),r,r,tinta,4)
def redondo(x,y,d,r,c):
    a=p(x,y,d)
    tubo(a,a+frente*.019,r,r,c,12)
def cinta(x,y,tonos):
    anterior=p(x,y)
    for i in range(1,13):
        t=i/12
        u=x+.57*t+.14*sin(t*7)
        v=y-1.34*t
        actual=p(u,v)
        tubo(anterior,actual,.018,.018,marfil,4)
        if i%3==0:
            for lado in [-1,1]:
                papel([(u,v),(u+.168*lado,v+.108),(u+.174*lado,v-.094)],tonos[i//3%3],.029)
        anterior=actual
def brida():
    previo=nudo
    for j in range(1,10):
        t=j/9
        a=nudo.lerp(centro,t)-Z*.14*sin(t*pi)
        tubo(previo,a,.017,.017,marfil,4)
        previo=a
nombres=[]
def guardar(nombre):
    brida()
    pieza(nombre)
    nombres.append(nombre)

# Rombo de papel amarillo, con fajas azul y roja.
puntas=[(0,.96),(.93,.12),(0,-1.05),(-.93,.12)]
borde(puntas)
for s in [-1,1]:
    papel([(0,.96),(.93*s,.12),(0,.12)],oro if s>0 else 'ffac13')
    papel([(0,.12),(.93*s,.12),(.543*s,-.367),(0,-.367)],azul if s>0 else '3446cb')
    papel([(0,-.367),(.543*s,-.367),(0,-1.05)],rojo if s>0 else 'ce1640')
    tubo(p(0,.12,.01),p(.93*s,.12,.01),.013,.013,marfil,4)
tubo(p(0,.96,.01),p(0,-1.05,.01),.013,.013,marfil,4)
redondo(0,.12,.026,.11,tinta)
redondo(0,.12,.047,.075,marfil)
cinta(0,-1.05,[rojo,azul,oro])
guardar('CometaTricolor')

# Mariposa con un par de alas grandes y otro de alas pequeñas.
for s in [-1,1]:
    for escala,ala in [(1,[(0,.13),(.66,.83),(1.15,.77),(.99,.22),(.52,-.09),(0,-.12)]),
                       (.68,[(0,-.1),(.57,-.05),(.94,-.47),(.61,-.87),(.26,-.81),(0,-.37)])]:
        contorno=[(x*s,y) for x,y in ala]
        borde(contorno)
        centroala=(.48*s*escala,.32 if escala==1 else -.44)
        for j,(a,b) in enumerate(zip(contorno,contorno[1:]+contorno[:1])):
            papel([a,b,centroala],[azul,mora,turquesa,azul,mora,azul][j])
        u,v=(.77*s,.51) if escala==1 else (.57*s,-.5)
        redondo(u,v,.01,.157,tinta)
        redondo(u,v,.034,.102,oro)
        redondo(u,v,.056,.053,marfil)
    tubo(p(0,.34),p(s*.24,.69),.024,.018,tinta,5)
    redondo(s*.24,.69,.012,.06,oro)
tubo(p(0,-.56,.055),p(0,.32,.055),.057,.096,tinta,8)
cinta(0,-.56,[turquesa,mora,oro])
guardar('CometaMariposa')

# Guacamaya de frente con plumas plegadas, mejillas y un solo ojo por lado.
for s in [-1,1]:
    ala=[(.06*s,.08),(.47*s,.46),(1.29*s,.77),(1.03*s,.31),(1.11*s,.27),(.82*s,-.09),(.91*s,-.13),(.51*s,-.42),(.16*s,-.28)]
    borde(ala)
    for j in range(1,len(ala)-1):
        papel([ala[0],ala[j],ala[j+1]],[rojo,rojo,naranja,oro,oro,turquesa,azul,azul][j])
    papel([(0,-.23),(.31*s,-.44),(.2*s,-1.06),(0,-.75)],azul,.022)
    papel([(0,-.23),(.24*s,-.44),(.12*s,-.85),(0,-.62)],turquesa,.035)
redondo(0,-.15,.04,.365,tinta)
redondo(0,-.15,.061,.33,rojo)
redondo(0,.21,.085,.39,tinta)
redondo(0,.21,.109,.36,rojo)
for s in [-1,1]:
    redondo(.145*s,.18,.135,.171,marfil)
    redondo(.133*s,.185,.16,.079,tinta)
    redondo(.124*s,.213,.19,.024,marfil)
papel([(-.146,.074),(0,.156),(.146,.074),(0,-.198)],tinta,.214)
papel([(-.11,.066),(0,.125),(.11,.066),(0,-.076)],oro,.231)
cinta(.15,-.98,[oro,rojo,azul])
guardar('CometaGuacamaya')

# La brisa se calcula en el material de Unity. Una malla y una llamada por cometa.
exportar(*nombres,marcas={nombre:lambda v:40 for nombre in nombres})
for i,nombre in enumerate(nombres):
    bpy.data.objects[nombre].location.x=(i-1)*3.85
for a in bpy.context.screen.areas:
    if a.type=='VIEW_3D':
        a.spaces.active.shading.light='FLAT'
        a.spaces.active.shading.color_type='VERTEX'
        a.spaces.active.region_3d.view_location=centro
        a.spaces.active.region_3d.view_distance=8
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Cometas.blend'),compress=True)
