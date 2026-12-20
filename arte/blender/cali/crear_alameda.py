"""Plaza de Alameda y canasta de campeón. Los anclajes coinciden con la cancha de Siloé."""
from pathlib import Path
import sys, bpy, random
sys.path.insert(0,str(Path(__file__).resolve().parent))
from malla import *

if '--exportar' in sys.argv:
    exportar('Alameda','Canasta')
    sys.exit(0)

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
azar=random.Random(816)
tinta='36203a'
jade='088780'
mar='125166'
lima='b9d53a'
fresa='f33a4e'
miel='ffbd25'
crema='fff3bc'
rosa='ff7655'
madera='bb552a'
def caja(p,d,c,giro=0):
    a,b,h=d
    u=X*cos(giro)+Y*sin(giro)
    v=Z.cross(u)
    vs=[V(p)+u*(a*x*.5)+v*(b*y*.5)+Z*(h*z*.5) for z in (-1,1) for x,y in [(-1,-1),(1,-1),(1,1),(-1,1)]]
    for ids,k in [((4,5,6,7),1.09),((0,1,5,4),1),((1,2,6,5),.71),((2,3,7,6),.59),((3,0,4,7),.9),((0,3,2,1),.48)]:
        cara([vs[i] for i in ids],c,k)

def fruta(p,r,c,alto=1):
    p=V(p)
    a=[p+(X*cos(i*tau/7)+Y*sin(i*tau/7))*r for i in range(7)]
    for i,v in enumerate(a):
        w=a[i-1]
        k=.94-.17*cos(i*tau/7)
        for lado,h in [(-1,.72),(1,1.03)]:
            v1=p+(v-p)*.7+Z*(lado*.71*r*alto)
            w1=p+(w-p)*.7+Z*(lado*.71*r*alto)
            cara([v,w,w1,v1],c,k*h)
            cara([v1,w1,p+Z*(lado*r*alto)],c,k*(h+.18))
    if alto==1 and r>.079:
        a=p+Z*(.94*r)
        hoja(a,a+V((.07,0,.044)),Y*.041,Z*.025,'33a744')

def canasta(x,y,z,tono,pina=False):
    caja((x,y,z+.13),(.43,.39,.255),tinta)
    for j in range(3):
        caja((x,y,z+.05+.085*j),(.44,.40,.071),[madera,'e17731','eb943e'][j])
    for s in [-1,1]:
        caja((x+s*.185,y-.203,z+.14),(.046,.03,.26),'ffb450')
        caja((x+s*.185,y-.222,z+.21),(.014,.01,.014),tinta)
    caja((x,y,z+.28),(.46,.415,.042),miel)
    caja((x,y-.208,z+.14),(.245,.01,.095),jade)
    for i in [-1,0,1]:fruta((x+.06*i,y-.215,z+.14),.028,crema)
    for i in range(3):
        for j in range(3):
            fruta((x+.138*(i-1),y+.125*(j-1),z+.309+azar.uniform(-.02,.02)),.089,tono)
    for i in [-1,1]:
        fruta((x+.09*i,y-.068,z+.399),.08,rosa if pina else tono)
    if pina:
        p=V((x,y+.04,z+.54))
        tubo(p-Z*.14,p+Z*.098,.106,.095,'ffa515',10)
        for i in range(6):
            d=V((cos(i*tau/6),sin(i*tau/6),0))
            for j in range(3):
                fruta(p+d*.093+Z*(.068*j-.09),.046,miel)
        for i in range(9):
            d=V((cos(i*tau/9),sin(i*tau/9),0))
            q=p+Z*.071
            hoja(q,q+Z*(.18+.03*(i%3))+d*(.075+.06*(i%2)),d.cross(Z)*.044,Z*.05,[lima,'159748','51bf55'][i%3])
canasta(0,0,0,'93cf24',True)
pieza('Canasta')

# Cielo de tarde, nubes y cerros en planos escalonados.
cara([(-16,13,-4),(16,13,-4),(16,13,14),(-16,13,14)],'ffffff')
tintas[:]=[v/255 for c in [(255,222,86,255),(255,222,86,255),(155,56,162,255),(155,56,162,255)] for v in c]
for j in range(2):
    for i in range(-7,8):
        x=i*1.5
        cara([(x-3,10-j,-2),(x+3,10-j,-2),(x,10-j,azar.uniform(4.7,5.9)-j*.6)],['a34163','772b58'][j])
# Copas recortadas de las palmas sobre las lomas.
for x,z in [(-4.3,6.5),(4.8,6.85),(3.3,5.5)]:
    p=V((x,8,z))
    tubo(p-Z*4+X*.34,p,.17,.075,'52204a')
    for i in range(10):
        d=V((cos(i*tau/10),sin(i*tau/10),0))
        q=p+d*1.85-Z*azar.uniform(.14,1.12)
        hoja(p,q,Y.cross(d+Z*.4)*.18+Z*.2,Z*.65,'55234a')
for x,z in [(-4,7.2),(3.3,6.2),(.2,8.8)]:
    for i in range(4):
        p=V((x+i*.66,11,z))
        cara([p+X*(cos(tau*j/20)*1.05)+Z*(sin(tau*j/20)*(.65 if i==1 else .32)) for j in range(20)],'ffdfaa')

# Nave de la plaza, lucernario de abanico y rótulo en relieve.
caja((0,3.66,1.06),(9,1,2.12),'dd693d')
for i in range(-5,6):
    caja((i*.78,3.08,1),(.66,.12,1.86),mar)
    caja((i*.78,2.99,1),(.57,.1,1.72),'452743')
    for j in range(4):caja((i*.78,2.92,1.32+j*.12),(.52,.07,.047),jade)
caja((0,2.96,2.06),(8.8,.51,.21),miel)
caja((0,2.84,2.18),(8.95,.66,.083),tinta)
for k,(r,y,c) in enumerate([(1.96,2.79,tinta),(1.87,2.75,rosa),(1.73,2.7,miel),(1.63,2.66,mar)]):
    cara([(r*cos(pi*i/32),y,2.09+.74*r*sin(pi*i/32)) for i in range(33)],c)
for i in range(13):
    a=pi*i/12
    p=V((0,2.61,2.09))
    tubo(p,p+V((1.63*cos(a),0,1.2*sin(a))),.033,.033,'2caaa4',5)
for r,y,c in [(.62,2.55,miel),(.53,2.52,rosa)]:
    cara([(r*cos(pi*i/24),y,2.09+r*sin(pi*i/24)) for i in range(25)],c)
for i in range(1,16):
    a=pi*i/16
    fruta((1.82*cos(a),2.55,2.09+1.32*sin(a)),.047,crema)
for s in [-1,1]:
    for w,y,col in [(.22,2.83,tinta),(.15,2.72,jade)]:
        caja((s*1.73,y,1.1),(w,.1,2.2),col)
for w,h,y,col in [(3.1,.61,2.48,tinta),(3,.54,2.43,miel),(2.93,.46,2.38,'095764')]:
    caja((0,y,1.814),(w,.072,h),col)
for s in [-1,1]:
    fruta((1.29*s,2.31,1.81),.102,miel)
font=bpy.data.curves.new('Letrero','FONT')
font.font=bpy.data.fonts.load(str(RECURSOS/'Bungee.ttf'))
font.body="ALAMEDA";font.align_x='CENTER';font.align_y='CENTER'
font.resolution_u=3;font.space_character=1.16
obj=bpy.data.objects.new('Rótulo',font)
bpy.context.scene.collection.objects.link(obj)
bpy.context.view_layer.update()
escala=2.19/obj.dimensions.x
m=obj.to_mesh()
for t in m.loop_triangles:
    cara([(m.vertices[i].co.x*escala,2.31,1.816+m.vertices[i].co.y*escala) for i in t.vertices],crema)
obj.to_mesh_clear()
bpy.data.objects.remove(obj,do_unlink=True)

# Dos ventas de fruta, tejados de lona y racimos al borde del carril.
for s in [-1,1]:
    x=s*1.98
    caja((x,.38,.83),(1.54,.98,1.66),[jade,madera][int(s>0)])
    caja((x,-.13,1.25),(1.5,.15,1.3),tinta)
    for lado in [-1,1]:caja((x+lado*.74,-.55,1.05),(.077,.08,2.1),madera)
    for j in range(10):
        color=crema if j%2 else (fresa if s<0 else '00b7a6')
        u=x+.177*(j-4.5)
        cara([(u-.089,-.96,1.827),(u+.089,-.96,1.827),(u+.089,.39,2.29),(u-.089,.39,2.29)],color)
        cara([(u+.088*cos(i*pi/10),-.96,1.767-.087*sin(i*pi/10)) for i in range(11)]+[(u-.088,-.96,1.83),(u+.088,-.96,1.83)],color,.93)
    for j in range(3):
        caja((x,-.27,.42+j*.41),(1.53,.45,.076),'d58a44')
        for i in range(8):
            fruta((x+.187*(i-3.5),-.41,.53+.41*j),.105,[lima,miel,fresa,'98c83d'][(j+int(s))%4])
    for j in range(3):
        canasta(x+.47*(j-1),-.79,0,miel)
        canasta(x+.47*(j-1),-.79,.438,[lima,miel,fresa][j],j==1)
    for j in range(2):canasta(s*1.25,-2.04-.43*j,0,[miel,lima][j],j==0)
pieza('Alameda')
for a in bpy.context.screen.areas:
    if a.type=='VIEW_3D':
        v=a.spaces.active
        v.shading.light='FLAT';v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,0,1.52)
        v.region_3d.view_distance=6
bpy.ops.wm.save_as_mainfile(filepath=str(BASE/'Alameda.blend'),compress=True)
exportar('Alameda','Canasta')
