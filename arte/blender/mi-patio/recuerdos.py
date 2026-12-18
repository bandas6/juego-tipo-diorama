"""Seis recuerdos del pasaporte en la escala de la vitrina de Mi Patio."""
from pathlib import Path
import bpy, sys
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
oro='ffbd24';sol='ffe361';fresa='ee2953';teja='b73e22'
mar='12c8ca';crema='fff6cf';azul='154091';noche='271741';hoja='1eb265'
piezas=[]
def caja(x,y,z,w,d,h,c):
    p=V((x,y,z))
    a,b,f=X*w/2,Y*d/2,Z*h/2
    for u,v,t,k in [(a,b,f,1.09),(a,-b,-f,.56),(a,f,-b,.98),(a,-f,b,.78),(b,f,a,.84),(b,-f,-a,.69)]:
        cara([p+t+u+v,p+t-u+v,p+t-u-v,p+t+u-v],c,k)
def rayo(x,z,u,v,c,r=.012,y=-.1):
    tubo(V((x,y,z)),V((u,y,v)),r,r,c,7)
def boton(x,z,r,c,y=-.12,n=16):
    t=V((x,y,z))
    tubo(t,t-Y*.009,r,r,c,n)
def guardar(nombre):
    caja(0,0,.024,.50,.27,.048,noche)
    caja(0,0,.06,.55,.31,.03,oro)
    caja(0,-.144,.029,.244,.02,.033,sol)
    pieza(nombre)
    piezas.append(nombre)

# Medellín, cabina roja sobre un soporte fino.
rayo(0,.08,0,.34,oro,.029,0)
caja(0,0,.273,.43,.237,.31,fresa)
caja(0,0,.144,.34,.202,.063,teja)
caja(0,0,.442,.473,.267,.043,sol)
for x in [-.105,.105]:
    caja(x,-.123,.317,.177,.028,.156,noche)
    caja(x,-.142,.334,.131,.023,.095,mar)
    rayo(x-.045,.323,x-.007,.36,crema,.009,-.163)
    boton(x,.183,.024,sol)
caja(0,-.122,.238,.42,.021,.032,crema)
# La ficha de viaje permite dar la vuelta a la cabina.
for s in (-1,1):
    caja(.105*s,.123,.317,.177,.028,.156,noche)
    caja(.105*s,.142,.334,.131,.023,.095,mar)
    rayo(.105*s-.045,.323,.105*s-.007,.36,crema,.009,.163)
    boton(.105*s,.183,.024,sol,.134)
    caja(.216*s,0,.317,.014,.185,.157,noche)
    caja(.226*s,0,.334,.012,.148,.095,mar)
    caja(.217*s,0,.238,.012,.245,.032,crema)
caja(0,.122,.238,.42,.021,.032,crema)
rayo(-.306,.479,.306,.565,noche,.014,0)
rayo(0,.447,0,.51,oro,.019,0)
boton(0,.521,.043,oro,-.03)
guardar('Cabina')

# Bogotá, línea de cerros con santuario.
for s in [-1,1]:
    x=.14*s
    p=V((x,0,.074))
    tubo(p,p+Z*(.193 if s==1 else .266),.14,.025,hoja,7)
caja(.034,0,.231,.272,.196,.209,crema)
caja(.031,0,.34,.33,.226,.048,teja)
for s in [-1,1]:
    x=.146*s
    caja(x,0,.263,.117,.17,.281,crema)
    caja(x,-.086,.342,.052,.02,.089,noche)
    p=V((x,0,.396))
    tubo(p,p+Z*.124,.11,.005,teja,4)
caja(.012,-.099,.188,.103,.034,.164,azul)
boton(.012,.269,.052,azul)
for s in (-1,1):
    caja(.146*s,.086,.342,.052,.02,.089,noche)
    caja(.203*s,0,.333,.018,.059,.074,noche)
    caja(.062*s,.101,.214,.032,.014,.073,azul)
boton(.012,.293,.041,azul,.113)
boton(.012,.293,.025,sol,.124)
rayo(.01,.364,.01,.539,oro,.016,0)
rayo(-.046,.48,.067,.48,oro,.016,0)
guardar('Santuario')

# Cartagena, reloj sobre arco.
caja(0,0,.18,.48,.19,.211,oro)
caja(0,0,.285,.5,.212,.036,crema)
for x in [-.155,0,.155]:
    caja(x,-.096,.129,.103,.023,.118,noche)
    boton(x,.184,.052,noche)
    caja(x,.096,.129,.103,.023,.118,noche)
    boton(x,.184,.052,noche,.116)
caja(0,0,.365,.192,.163,.163,oro)
caja(0,0,.453,.226,.184,.026,crema)
tubo(Z*.471,Z*.595,.152,.008,azul,4)
boton(0,.366,.078,noche)
boton(0,.366,.062,crema,-.139)
rayo(0,.366,0,.416,noche,.008,-.156)
rayo(0,.366,.036,.346,noche,.009,-.156)
boton(0,.366,.078,noche,.099)
boton(0,.366,.062,crema,.112)
rayo(0,.366,0,.416,noche,.008,.12)
rayo(0,.366,-.036,.346,noche,.009,.12)
for s in (-1,1):
    caja(.098*s,0,.368,.017,.065,.079,noche)
    caja(.241*s,0,.174,.013,.116,.132,teja)
guardar('Reloj')

# Silleta con tres coronas de flores.
boton(0,.312,.253,hoja,-.045,30)
for radio,n,color in [(.207,15,fresa),(.133,10,sol),(.069,6,crema)]:
    for i in range(n):
        a=tau*i/n
        x=radio*sin(a);z=.312+radio*cos(a)
        boton(x,z,.042,color,-.07,8)
        boton(x,z,.018,sol if color==fresa else fresa,-.086,7)
boton(0,.312,.047,fresa)
# Bastidor de madera y las dos correas de la silleta.
for i in range(-3,4):
    z=.312+i*.061
    caja(0,-.034,z,2*(.238**2-(i*.061)**2)**.5,.024,.049,'cc712e')
for s in (-1,1):
    x=.095*s
    caja(x,-.009,.294,.039,.028,.445,oro)
    def cinta(i):
        a=pi*i/10
        return V((x,.001+.102*sin(a),.313+.14*cos(a)))
    for i in range(10):
        tubo(cinta(i),cinta(i+1),.017,.017,teja,7)
guardar('Silleta')

# Bicicleta de paseo.
for x in [-.189,.189]:
    for j in range(16):
        a=tau*j/16;b=tau*(j+1)/16
        rayo(x+.133*sin(a),.22+.133*cos(a),x+.133*sin(b),.22+.133*cos(b),crema,.014)
        if j%4==0:rayo(x,.22,x+.13*sin(a),.22+.13*cos(a),oro,.006)
    boton(x,.22,.026,oro)
for x,z,u,v in [(-.189,.22,-.063,.382),(-.189,.22,-.02,.22),(-.02,.22,-.079,.432),(-.063,.382,.127,.392),(-.02,.22,.127,.392),(.189,.22,.102,.459)]:
    rayo(x,z,u,v,mar,.019,-.129)
rayo(.103,.455,.178,.472,oro,.019)
caja(-.085,-.13,.442,.122,.067,.051,fresa)
boton(-.02,.22,.043,sol,-.142)
tubo(V((.152,-.182,.466)),V((.152,.017,.466)),.012,.012,oro,7)
for s in (-1,1):
    y=-.101+s*.049
    rayo(-.02,.22,-.02,.22+.05*s,noche,.009,y)
    caja(-.02,y,.22+.05*s,.066,.028,.017,oro)
guardar('Bicicleta')

# Velero de la bahía.
for z,c,w in [(.098,mar,.54),(.146,fresa,.42),(.185,crema,.52)]:
    caja(0,0,z,w,.177,.045,c)
rayo(0,.19,0,.55,oro,.014,0)
for s in [1,-1]:
    cara([(s*.024,-.042,.228),(s*.26,-.03,.228),(s*.024,-.042,.52 if s==1 else .42)],sol if s==1 else crema,1,True)
cara([(0,-.03,.52),(0,-.03,.605),(-.169,-.03,.556)],fresa,1,True)
guardar('Velero')
exportar(*piezas)
for i,nombre in enumerate(piezas):
    bpy.data.objects[nombre].location=((i%3-1)*.938,0,0 if i>=3 else .713)
for a in bpy.context.screen.areas:
    if a.type=='VIEW_3D':
        v=a.spaces.active
        v.shading.light='FLAT'
        v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,0,.65)
        v.region_3d.view_distance=2.8
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Recuerdos.blend'),compress=True)
