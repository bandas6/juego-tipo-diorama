"""Gira de dominó. Paños de mesa, insignias y recuerdos para la vitrina."""
from pathlib import Path
import bpy, sys
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
tinta='251732';miel='fda523';oro='ffdf52';marfil='fff2ce'
hoja='26992e';lima='c5ec37';mar='06c1c6';fresa='fb3069';azul='1c59ab'
piezas=[]
def caja(x,y,z,w,d,h,c):
    p=V((x,y,z))
    a,b,f=X*w/2,Y*d/2,Z*h/2
    for u,v,t,k in [(a,b,f,1.09),(a,-b,-f,.56),(a,f,-b,.98),(a,-f,b,.78),(b,f,a,.84),(b,-f,-a,.69)]:
        cara([p+t+u+v,p+t-u+v,p+t-u-v,p+t+u-v],c,k)
def guardar(n,peana=True):
    if peana:
        caja(0,0,.024,.50,.27,.048,tinta)
        caja(0,0,.06,.55,.31,.03,oro)
        caja(0,-.144,.029,.244,.02,.033,oro)
    pieza(n)
    piezas.append(n)
def boton(x,z,r,c,y=-.12,n=14):
    t=V((x,y,z))
    tubo(t,t-Y*.012,r,r,c,n)
# Medellín. Orquídea plegada con hojas y matera de barro.
tubo(Z*.075,Z*.208,.102,.155,'c84d35',10)
tubo(Z*.197,Z*.224,.166,.166,miel,10)
tubo(Z*.21,Z*.388,.019,.012,hoja,7)
for lado in [-1,1]:
    p=Z*.208
    q=V((lado*.312,.034,.303))
    cara([p,q,(lado*.14,-.023,.338)],lima)
    cara([p,q,(lado*.136,-.06,.224)],hoja)
for i in range(5):
    a=i*tau/5
    u=X*sin(a)+Z*cos(a)
    v=X*cos(a)-Z*sin(a)
    p=Z*.404-Y*.044
    q=p+u*(.185 if i==0 else .235)
    for s in [-1,1]:
        c='fc6ba0' if i%2 else 'bc42cf'
        m=q-u*.066+v*.109*s
        cara([p,m,q-Y*.021],c,1.12 if s==1 else .89)
        cara([p,m,p+u*.041+v*.067*s],fresa)
boton(0,.402,.084,marfil)
boton(0,.374,.064,fresa,-.14)
boton(0,.397,.033,oro,-.16)
guardar('Orquidea')
# Bogotá. Chocolate con espuma en una taza de loza azul.
tubo(Z*.073,Z*.104,.227,.284,azul,16)
tubo(Z*.104,Z*.128,.28,.28,marfil,16)
tubo(Z*.126,Z*.368,.146,.213,azul,16)
tubo(Z*.223,Z*.265,.176,.189,mar,16)
tubo(Z*.345,Z*.388,.217,.217,marfil,16)
tubo(Z*.386,Z*.395,.182,.18,'712923',16)
for i in range(9):
    def asa(j):
        return V((.173+.137*sin(pi*j/9),0,.257+.091*cos(pi*j/9)))
    tubo(asa(i),asa(i+1),.026,.026,marfil,7)
for s in [-1,1]:
    for i in range(8):
        def humo(k):
            return V((.071*s+.026*sin(k*.8+s),0,.409+k*.023))
        tubo(humo(i),humo(i+1),.016-.001*i,.015-.001*i,marfil,6)
for i in [-1,0,1]:boton(.093*i,.244,.024,oro,-.186)
guardar('Chocolate')
# Cartagena. Tambor con aros y cordaje de tensión.
tubo(Z*.075,Z*.507,.14,.218,'d05632',12)
for z,r,c in [(.081,.162,azul),(.154,.17,fresa),(.398,.211,mar),(.476,.234,miel),(.51,.232,marfil)]:
    tubo(Z*z,Z*(z+.037),r,r,c,12)
for i in range(12):
    def lazo(j):
        t=tau*j/12
        return V((sin(t),cos(t),0))*(.234 if j%2 else .179)+Z*(.476 if j%2 else .181)
    tubo(lazo(i),lazo(i+1),.012,.012,oro,6)
guardar('Tambor')
# El paño y la insignia comparten un motivo de papel recortado.
paleta=[('075444','127062'),('282452','42366b'),('11506b','146987')]
def motivo(i,o,h,v,c):
    def figura(*verts):
        cara([o+x*h+z*v for x,z in verts],c)
    if i==0:
        for k in range(8):
            a=k*tau/8
            def f(r,u):return (r*sin(a)+u*cos(a),r*cos(a)-u*sin(a))
            figura(f(.24,0),f(.63,-.2),f(1,0),f(.63,.2))
        figura((-.18,0),(0,.18),(.18,0),(0,-.18))
    if i==1:
        figura((-.98,-.52),(-.35,.66),(.3,-.52))
        figura((.4,-.52),(.03,.12),(.4,.91),(.99,-.52))
        figura((-1,-.69),(1,-.69),(.82,-.82),(-.82,-.82))
    if i==2:
        for k in range(12):
            a=k*pi/12;b=(k+1)*pi/12
            figura((0,.02),(.57*cos(a),.02+.57*sin(a)),(.57*cos(b),.02+.57*sin(b)))
        for k in range(5):
            a=.17+k*.70
            figura((.65*cos(a-.16),.65*sin(a-.16)),(.99*cos(a),.99*sin(a)),(.65*cos(a+.16),.65*sin(a+.16)))
        for h0 in [-.22,-.52]:
            for j in range(4):
                x=j*.48-.96
                figura((x,h0-.14),(x+.24,h0),(x+.48,h0-.14),(x+.24,h0-.105))
for i,(fondo,acento) in enumerate(paleta):
    caja(0,0,.919,1.368,1.368,.004,fondo)
    motivo(i,Z*.923,.239*X,.239*Y,acento)
    for s in [-1,1]:
        for k in range(-3,4):
            cara([(k*.078-.028,s*.435,.923),(k*.078,s*.469,.923),(k*.078+.028,s*.435,.923),(k*.078,s*.401,.923)],acento)
    guardar('TapeteGira'+str(i),False)
    caja(0,0,.291,.472,.145,.414,tinta)
    caja(0,-.077,.291,.443,.039,.383,oro)
    caja(0,-.105,.291,.397,.024,.341,fondo)
    motivo(i,Z*.291-Y*.125,.161*X,.161*Z,marfil)
    guardar('InsigniaGira'+str(i))
# El mirador de tejo espera una cancha en el centro. Para la mesa se
# rellena ese hueco con baldosas y sombras de contacto bajo los muebles.
def baldosa(x,y,z,w,h,c):
    cara([(x-w,y-h,z),(x+w,y-h,z),(x+w,y+h,z),(x-w,y+h,z)],c)
baldosa(0,-.8,-.02,4.64,3.72,'623137')
for j in range(-9,6):
    for k in range(-9,10):
        c=['ac5743','b95b42','bb6147','b35842'][(j*k+3*k+j)%4]
        baldosa(.48*k,.478*j,-.012,.237,.235,c)
def sombra(x,y,z,w,d,c):
    def punto(k):
        a=k*tau/16
        return (x+w*cos(a),y+d*sin(a),z)
    for k in range(16):cara([(x,y,z),punto(k),punto(k+1)],c)
sombra(0,0,.012,1.47,.89,'73363b')
for s in [-1,1]:
    sombra(1.36*s,-.84,.016,.356,.18,'683036')
    sombra(.78*s,.97,.016,.34,.162,'683036')
    for t in [-1,1]:sombra(.61*s,.61*t,.015,.118,.098,'4d2736')
guardar('BaldosasGira',False)
exportar(*piezas)
for i,n in enumerate(piezas):
    if n=='BaldosasGira':
        bpy.data.objects[n].location=(0,0,-.17)
    elif n.startswith('Tapete'):
        bpy.data.objects[n].location=((int(n[-1])-1)*1.68,1.74,-.88)
    else:
        bpy.data.objects[n].location=((i-1)*.938,0,.713) if i<3 else ((int(n[-1])-1)*.938,0,0)
for a in bpy.context.screen.areas:
    if a.type=='VIEW_3D':
        v=a.spaces.active
        v.shading.light='FLAT'
        v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,.5,.65)
        v.region_3d.view_distance=5
bpy.ops.wm.save_as_mainfile(filepath=str(base/'GiraDomino.blend'),compress=True)
