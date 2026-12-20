"""Bebidas para la terraza de Mi Patio. Escala del diorama D."""
import bpy,sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
oro='ffb129'; tinta='351534'; crema='fff4d0'; verde='149668'; menta='b4dc35'
cereza='ff2050'; hielo='c1f8ff'; uva='7932a3'; azul='0eacae'
def poste(z,h,r,c,s=None,n=16):
    tubo(Z*z,Z*(z+h),r,r if s is None else s,c,n)
def esfera(p,r,c):
    def v(i,j):
        a=tau*i/10
        b=pi*(j/6-.5)
        return p+r*V((cos(a)*cos(b),sin(a)*cos(b),sin(b)))
    for j in range(6):
        for i in range(10):
            pts=[v(i,j),v(i+1,j),v(i+1,j+1),v(i,j+1)]
            if j==0:del pts[0]
            if j==5:del pts[2]
            cara(pts,c,.69+.074*j-.17*cos(tau*i/10))
def rodaja(p,r,c):
    tubo(p,p-Y*.04,r,r,c,18)
    tubo(p-Y*.04,p-Y*.046,r*.87,r*.87,crema,18)
    for i in range(9):
        def ala(d):
            a=tau*(i+d)/9
            return p-Y*.05+r*.73*(X*cos(a)+Z*sin(a))
        cara([p-Y*.05,ala(.06),ala(.94)],oro if i%2 else 'ffdd35')
def pitillo():
    a=V((.09,0,.54)); b=V((.194,.01,1.013)); d=b+V((.17,0,.084))
    for c,f in [(a,b),(b,d)]:
        for i in range(6):tubo(c.lerp(f,i/6),c.lerp(f,(i+1)/6),.024,.024,crema if i%2 else cereza,8)
def hojas():
    for i in [-1,1]:
        p=V((-.045,.04,.617))
        hoja(p,p+V((.20*i,.02,.34)),V((.083,.02,-.036*i)),V((0,-.05,0)),verde if i==1 else menta)
# El centro es la base de la bebida o de la mesa.
poste(0,.055,.318,tinta);poste(.055,.064,.29,oro,.144)
poste(.119,.576,.095,azul);poste(.695,.062,.17,oro,.395)
poste(.757,.04,.451,tinta);poste(.797,.055,.441,oro);poste(.852,.02,.391,'fff6da')
poste(.872,.012,.318,azul)
pieza('MesaJugos')
nombres=['Lulada','Champus','Cholado']
for j,nombre in enumerate(nombres):
    c=[menta,'ff7f1c',cereza][j]
    poste(0,.042,.18,tinta)
    poste(.042,.04,.185,hielo,.199)
    poste(.082,.525,.186,c,.257)
    if j==2:
        poste(.083,.18,.187,uva,.215)
        poste(.26,.079,.213,'ffab22',.224)
    poste(.374,.043,.232,crema,.238)
    poste(.435,.021,.238,crema,.241)
    poste(.607,.034,.274,hielo)
    poste(.641,.027,.249,c)
    for i in range(9):
        a=tau*i/9
        q=V((.169*sin(a),.169*cos(a),.678+.023*cos(3*a)))
        esfera(q,.061,[[hielo,verde,'ffee94'],[crema,'fff047','ffd883'],[oro,crema,cereza]][j][i%3])
    if j==2:
        poste(.668,.119,.224,crema,.129)
        esfera(V((0,-.034,.81)),.091,cereza)
        tubo(V((0,-.034,.86)),V((-.04,-.02,.98)),.012,.008,verde,6)
    else:hojas()
    rodaja(V((-.225,-.098,.688)),.152 if j!=1 else .124,verde if j==0 else 'ff7320')
    pitillo()
    pieza(nombre)
exportar('MesaJugos',*nombres)
for i,n in enumerate(nombres):bpy.data.objects[n].location=V(((i-1)*1.3,0,.884))
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        area.spaces.active.shading.light='FLAT'
        area.spaces.active.shading.color_type='VERTEX'
        area.spaces.active.region_3d.view_distance=4
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Refrescos.blend'),compress=True)
