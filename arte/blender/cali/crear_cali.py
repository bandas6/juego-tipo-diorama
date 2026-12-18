"""Blender 5.3. Cali en miniatura. X este, Y fondo, Z altura. Vista ortográfica 400 x 580."""
import bpy, bmesh, math, random, struct, sys
from pathlib import Path
from mathutils import Vector
from math import sin,cos,pi,atan2
BASE=Path(__file__).resolve().parent
DEST=BASE.parents[2]/'prototipo/SiloeUnity/Assets/Resources/Cali.bytes'
BLEND=BASE/'Cali.blend'

def exportar():
    # Dejar al artista mover y editar los objetos sin regenerar la escena.
    vertices={}
    indices=[]
    for ob in sorted(bpy.context.scene.objects,key=lambda o:o.name):
        if ob.type!='MESH' or ob.hide_render:continue
        m=ob.data
        t=ob.matrix_world
        cols=m.color_attributes['Tinta']
        for tri in m.loop_triangles:
            for loop in tri.loops:
                v=t@m.vertices[m.loops[loop].vertex_index].co
                c=cols.data[loop].color_srgb
                p=struct.pack('<fff4B',v.x,v.z,v.y,*(round(max(0,min(1,q))*255) for q in c[:3]),ob.get('efecto',0))
                indices.append(vertices.setdefault(p,len(vertices)))
    with DEST.open('wb') as f:
        f.write(struct.pack('<4sII',b'CAL1',len(vertices),len(indices)))
        f.writelines(vertices.keys())
        f.write(struct.pack('<%dI'%len(indices),*indices))
    print('Cali:',len(vertices),'vértices,',len(indices)//3,'triángulos')

if '--exportar' in sys.argv:
    exportar()
    sys.exit(0)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
bpy.context.preferences.filepaths.save_version=0
sc.view_settings.view_transform='Standard'
sc.render.resolution_x=800
sc.render.resolution_y=1160
sc.render.resolution_percentage=100
sc.render.engine='CYCLES'
sc.cycles.samples=2
sc.render.use_persistent_data=False
mat=bpy.data.materials.new('Tinta de barrio')
mat.use_nodes=True
ar=mat.node_tree
ar.nodes.clear()
vco=ar.nodes.new('ShaderNodeVertexColor')
vco.layer_name='Tinta'
luz=ar.nodes.new('ShaderNodeEmission')
out=ar.nodes.new('ShaderNodeOutputMaterial')
ar.links.new(vco.outputs[0],luz.inputs[0])
ar.links.new(luz.outputs[0],out.inputs[0])
vco.location=(-420,0)
luz.location=(-185,0)
rng=random.Random(1712)
V=Vector
T=2*pi
def rgb(c):
    if type(c)!=str:return c
    return tuple(int(c[i:i+2],16) for i in (0,2,4))
def mul(c,f):
    return tuple(min(255,max(0,round(q*f))) for q in rgb(c))
def mezcla(a,b,f):
    return tuple(round(q*(1-f)+r*f) for q,r in zip(rgb(a),rgb(b)))

class Grupo:
    def __init__(self):self.v,self.f,self.c=[],[],[]
    def cara(self,pts,color):
        i=len(self.v)
        self.v.extend(pts)
        self.f.append(list(range(i,len(self.v))))
        self.c.extend([rgb(color)]*len(pts) if type(color)!=list else color)
    def terminar(self,nombre,efecto):
        m=bpy.data.meshes.new(nombre)
        m.from_pydata(self.v,[],self.f)
        m.update()
        att=m.color_attributes.new(name='Tinta',type='BYTE_COLOR',domain='CORNER')
        att.data.foreach_set('color_srgb',[p for c in self.c for p in (*[x/255 for x in rgb(c)],1)])
        # Soldar las esquinas sin perder el color por cara.
        bm=bmesh.new()
        bm.from_mesh(m)
        bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.0001)
        bm.to_mesh(m);bm.free()
        m.materials.append(mat)
        ob=bpy.data.objects.new(nombre,m)
        col.objects.link(ob)
        ob['efecto']=efecto
        centro=sum((v.co for v in m.vertices),V())/len(m.vertices)
        for v in m.vertices:v.co-=centro
        ob.location=centro
        m.update()

grupos={}
def fin():
    for (nombre,efecto),g in grupos.items():g.terminar(nombre,efecto)
    grupos.clear()
def zona(n):
    global col
    fin()
    col=bpy.data.collections.new(n);sc.collection.children.link(col)
def pieza(n):
    global nombre
    nombre=n
def cara(pts,c,e=0):
    k=(nombre,e)
    if k not in grupos:grupos[k]=Grupo()
    grupos[k].cara(pts,c)
def local(x,y,z=0,a=0):
    # Los centros se especifican en el encuadre conceptual. Las piezas tienen volumen real.
    global O,U,W
    O=V((x,(580-y-.8*z)/.6,z))
    U=V((cos(a),sin(a),0));W=V((-sin(a),cos(a),0))
Z=V((0,0,1))
def p(x,y,z):return O+x*U+y*W+z*Z
def cubo(x,y,z,w,d,h,c,e=0):
    l,b=x-w/2,y-d/2
    A,B,C,D=p(l,b,z),p(l+w,b,z),p(l+w,b+d,z),p(l,b+d,z)
    t=h*Z
    for a,b,v in [(A,B,.93),(B,C,.62),(C,D,.72),(D,A,.74)]:
        cara([a,b,b+t,a+t],mul(c,v if not e else 1),e)
    cara([A+t,B+t,C+t,D+t],mul(c,1.14 if not e else 1),e)
    cara([D,C,B,A],mul(c,.56),e)
def aro(x,y,z,rx,ry,c,n=16,e=0):
    cara([p(x+rx*cos(T*i/n),y+ry*sin(T*i/n),z) for i in range(n)],c,e)
def tubo(a,b,r,c,n=6,e=0):
    a,b=V(a),V(b)
    u=(b-a).normalized().orthogonal().normalized()
    w=(b-a).normalized().cross(u)
    cir=[r*(u*cos(T*i/n)+w*sin(T*i/n)) for i in range(n)]
    for i,v in enumerate(cir):
        j=cir[i-1]
        cara([a+j,a+v,b+v,b+j],mul(c,.9+.18*v.z/r),e)
    cara([b+q for q in cir],c,e)
    cara([a+q for q in cir[::-1]],c,e)

bm=bmesh.new()
bmesh.ops.create_icosphere(bm,subdivisions=1,radius=1)
geo=[[v.co.copy() for v in f.verts] for f in bm.faces]
bm.free()
def bola(x,y,z,r,c,e=0):
    if type(r) in (int,float):r=(r,r,r)
    for t in geo:
        m=sum(t,V()).normalized()
        cara([p(x+v.x*r[0],y+v.y*r[1],z+v.z*r[2]) for v in t],
             mul(c,1 if e else .85+.31*m.z-.16*m.x-.1*m.y),e)
def fondo(x,y,f=0):
    return V((x,1070-.6*(y-170)-.8*f,-290-.8*(y-170)+.6*f))
def disco(x,y,r,c,z):
    cara([fondo(x+r*cos(T*i/36),y+r*sin(T*i/36),z) for i in range(36)],c)

zona('01 · Las tres cruces')
pieza('Cielo de Cali')
for y1,y2,c1,c2 in [(-8,76,'191442','46317e'),(76,196,'46317e','fa8864')]:
    cara([fondo(-20,y1),fondo(-20,y2),fondo(420,y2),fondo(420,y1)],[c1,c2,c2,c1])
for i in range(86):
    x,y=rng.uniform(0,400),rng.uniform(0,135)
    r=rng.uniform(.32,1.12)
    cara([fondo(x+u*r,y+v*r,1) for u,v in ((0,-1.5),(1,0),(0,1.5),(-1,0))],'ffdfa0',1)
pieza('Luna')
for r,c,z in [(36,'82447f',2),(30,'cd6c79',3),(24,'ffcd60',4),(21,'ffed97',5)]:disco(317,95,r,c,z)
for x,y,r in [(326,88,4),(309,100,5),(323,107,2)]:disco(x,y,r,'ffda73',6)
pieza('Farallones')
for k,c in enumerate(['804075','523066','342552']):
    def yy(x):return 127+k*12+sin(x*.044+k)*11+cos(.088*x)*4-18*math.exp(-((x-62)/44)**2)
    for x in range(-10,420,5):
        cara([fondo(x,yy(x),10+k),fondo(x,240,10+k),fondo(x+5,240,10+k),fondo(x+5,yy(x+5),10+k)],c)
    for i in range(56):
        x=rng.uniform(0,399);y=yy(x)+rng.uniform(4,19)
        cara([fondo(x+u,y+v,10.2+k) for u,v in ((0,0),(2,0),(2,1.5),(0,1.5))],'ffc779',1)
for i in range(3):
    x=42+18*i
    y=113 if i==1 else 119
    tubo(fondo(x,129,15),fondo(x,y-17,15),1.7,'ffe7be')
    tubo(fondo(x-6,y-10,15),fondo(x+6,y-10,15),1.65,'fff2c4')

zona('02 · Río, calles y puentes')
local(0,580)
pieza('Valle')
cubo(200,265,-15,550,850,14,'292043')
pieza('Calles')
for i in range(12):
    for j in range(13):
        local(36*j-12*(i%2),177+i*38,0,-.34)
        cubo(0,0,-1,28,37,.55,'37284e')
def curva(a,b,c,d,n=50):
    a,b,c,d=map(V,(a,b,c,d))
    return [a*(1-t)**3+3*b*t*(1-t)**2+3*c*t*t*(1-t)+d*t**3 for t in (i/n for i in range(n+1))]
def cinta(linea,w,z,c,e=0):
    prev=None
    for i,q in enumerate(linea):
        d=(linea[min(len(linea)-1,i+1)]-linea[max(0,i-1)])
        n=V((-d.y,d.x)).normalized()*(w/2)
        a,b=[V((u.x,(580-u.y)/.6,z)) for u in (q+n,q-n)]
        if prev:cara([prev[0],prev[1],b,a],c,e)
        prev=a,b
rio=curva((299,158),(248,211),(470,199),(340,277))[:-1]+curva((340,277),(267,321),(-52,289),(34,380))[:-1]+curva((34,380),(102,451),(426,372),(328,612))
pieza('Río Cali')
for w,z,c in [(41,0,'181833'),(34,.2,'4982a6'),(29,.4,'166fa1'),(21,.6,'145485')]:cinta(rio,w,z,c)
for q in rio[::2]:
    local(q.x+rng.uniform(-8,8),q.y+rng.uniform(-4,4))
    cubo(0,0,.93,rng.uniform(2,8),.95,.05,'6ecad4',2)
for x,y,a in [(310,199,-.81),(190,310,.11),(313,430,.53)]:
    pieza('Puente')
    local(x,y,0,a)
    cubo(0,0,1,24,77,3,'6e3e56')
    for i in range(11):cubo(0,i*6.8-34,4,23,5.75,1,'c4704d')
    for l in (-10,10):
        cubo(l,0,8,1.7,75,1.5,'f2a960')
        for k in (-34,-11,11,34):
            cubo(l,k,3,2.4,2.4,7,'572643')
            bola(l,k,11,1.9,'ffdc75',1)
ruta=curva((124,471),(138,410),(261,440),(280,352))[:-1]+curva((280,352),(293,268),(103,328),(104,221))
pieza('Camino de copas')
cinta(ruta,19,5,'221837')
cinta(ruta,13,5.2,'946149')
resto=0
for a,b in zip(ruta,ruta[1:]):
    resto+=(b-a).length
    if resto>=12:
        resto-=12
        local(b.x,b.y)
        aro(0,0,5.55,3,5,'ffe179',10,3)

def arbol(x,y,z,r,flor=False):
    aro(x+2,y-2,z+.15,r*1.16,r*.8,'342343',10)
    cubo(x,y,z,r*.34,r*.34,r*2,'683246')
    pal=('cb316d','ff5490','ff8a99') if flor else ('146362','20935c','82c64a')
    for m,(a,b,k) in enumerate(((-.42,.14,1.7),(.47,-.15,2),(-.2,0,2.72))):
        bola(x+r*a,y+r*b,z+k*r,r*(.96-m*.09),pal[m])
    if flor:bola(x+.25*r,y-.67*r,z+2.74*r,.35*r,'ffb089')
def palma(x,y,z,k):
    a=p(x,y,z);b=p(x+4*k,y,44*k+z)
    tubo(a,b,2.6*k,'9e5243')
    for i in range(9):
        u=V((cos(i*2.4),sin(i*2.4),0))
        l=Z.cross(u)*k*6
        h=(i%3)*5
        m=b+(u*13+Z*(9+h))*k
        f=b+(u*(31-h)+Z*(h-6))*k
        cara([b,m+l,f,m],'55b643')
        cara([b,m,f,m-l],'21874d')
    bola(x+4*k,y,43*k+z,4*k,'f3b643')
def casa(x,y,z,w,h,c,techo='994053',llena=False):
    d=w*.86
    aro(x+4,y-4,z+.06,w*.75,w*.6,'2c1b41' if not llena else '502448',8)
    cubo(x,y,z,w,d,h,c)
    cubo(x,y,z+h,w+3,d+3,2.6,techo)
    cubo(x+1,y+1,z+h+2.6,w-3,d-3,.65,mul(techo,.8))
    if rng.random()>.6:cubo(x+w*.23,y,z+h+3,w*.24,w*.24,4,'39324b')
    for i in range(max(1,int(h/13))):
        for j in (-1,1):
            f=y-d/2-.3
            luz=rng.choice(['ffae50','ffdc86','251934','231837'])
            cubo(x+w*.22*j,f,z+h-9-i*12,w*.21,.7,5.6,luz,1 if luz[0]=='f' else 0)
            if llena:cubo(x+w*.22*j,f,z+h-4-i*12,w*.29,2.6,1.4,'ffe490')
        cubo(x+w*.5+.15,y,z+h-9-i*12,.6,d*.31,5.1,'372242')
zona('03 · Cuadras')
for j in range(12):
    for i in range(13):
        x=i*36+(-13 if j%2 else -2)
        y=180+j*38+rng.uniform(-4,4)
        if min((q-V((x,y))).length for q in rio)<29 or min((q-V((x,y))).length for q in ruta)<22:continue
        if any(((x-X)/w)**2+((y-Y)/h)**2<1 for X,Y,w,h in [(100,219,106,54),(282,340,112,62),(101,470,110,95),(313,500,98,64)]):continue
        pieza('Cuadra %02d · %02d'%(j,i))
        local(x,y,0,rng.choice([-.35,-.55,.31]))
        cubo(0,0,0,30,35,2,'453554')
        if rng.random()<.16:arbol(0,0,2,9)
        else:
            casa(0,0,2,rng.uniform(19,27),rng.choice([14,16,25,30]),rng.choice(['754063','925061','3d5876','a46051','566888','67507a','567472']),'85374e')
            if rng.random()<.38:arbol(-13,-9,2,4)

def base(x,y,w,d,c,a):
    local(x,y,10,a)
    for dz,off,t,colr in [(-10,-2,6,'45213f'),(-4,0,3,'b9603a'),(-1,0,1,'ffc569'),(0,-2,1,c)]:
        cubo(0,0,dz,w+off,d+off,t,colr)
def tejas(x,y,z,w,d,h):
    for l in (-1,1):
        a=p(x,y-d/2,z+h);b=p(x+l*w/2,y-d/2,z)
        u=d*W
        cara([a,b,b+u,a+u],'cd4f37' if l<0 else 'e66935')
        for i in range(int(d/4)+1):
            v=i*4*W
            tubo(a+v,b+v,1.24,'ff9552' if l<0 else 'fd7b37',5)
        tubo(a,b,2,'9c353a')
        tubo(b,b+u,1.7,'882744')
    tubo(p(x,y-d/2,z+h),p(x,y+d/2,z+h),2,'ffab57')
def arco(x,y,z,r,h,c):
    pt=[p(x-r,y,z),p(x+r,y,z)]+[p(x+r*cos(i*pi/10),y,z+h+r*sin(i*pi/10)) for i in range(11)]
    cara(pt,c)

zona('04 · San Antonio')
pieza('Atrio')
base(101,214,143,76,'c98854',.24)
for i in range(3):cubo(14,-46+i*4,0,57-i*6,5,1.2+i,'ffdeb0')
pieza('Capilla y espadaña')
cubo(9,6,1,54,56,33,'ffe3a4')
for y in (-22,34):cara([p(-18,y,34),p(9,y,53),p(36,y,34)],'ffeaaf')
tejas(9,6,34,61,63,20)
for x in (-15,33):cubo(x,-23,1,4,4,34,'ffa65d')
for x in (0,1):arco(9,-22.4-x*.6,1,11-x*3,12,'f8ad65' if not x else '51213b')
cubo(9,-23.7,1,1,1,19,'ca5936')
for i in range(3):cubo(9,-23,27+i*3,15-i*4,3,1.5,'c16b45')
cubo(-16,-16,35,14,9,17,'ffc576')
arco(-16,-21,38,4,5,'441637')
bola(-16,-22,42,2.2,'fff2a8')
cubo(-16,-16,52,16,11,2,'ee7a3b')
cubo(-16,-16,54,2,2,12,'ffde8d')
cubo(-16,-16,60,10,2,2,'ffde8d')
for i in (-10,9,25):cubo(-18.25,i,15,1,5,11,'814142')
pieza('Jardín de la colina')
arbol(-49,5,1,15,True);arbol(49,-3,1,13,True);arbol(-49,-23,1,7)
palma(55,24,1,.89)
def toldo(x,y,z,w,d,h,n,personal=False):
    for i in range(n):
        a=p(x-w/2+i*w/n,y-d,z);b=p(x-w/2+i*w/n,y,z+h)
        l=U*w/n
        c='fde6af' if i%2 else 'f2442e'
        e=4 if personal and not i%2 else 0
        cara([a,b,b+l,a+l],c,e)
        cara([a,a+l,a+l-5*Z,a-5*Z],mul(c,.83),e)
        tubo(a-4.7*Z,a+l-4.7*Z,1.1,mul(c,.85),e=e)
zona('05 · Alameda')
pieza('Plaza')
base(288,336,151,84,'bc6847',-.27)
cubo(0,16,1,93,30,31,'138478')
cubo(0,16,32,101,35,3,'ac4336')
for x in (-46,-18,17,46):cubo(x,-19,1,4,4,32,'ffbc71')
cubo(0,0,5,90,4,22,'56263b')
toldo(0,13,33,107,40,16,13)
cubo(0,9,44,50,5,14,'ffe1ab')
cubo(0,6,45,48,1,12,'04796f')
for i in (-11,0,11):bola(i,5,51,4,'ffc237')
pieza('Frutas')
for i in range(3):
    x=i*31-31
    cubo(x,-23,1,28,17,8,'73374a')
    for k in range(2):cubo(x,-32,2+k*4,29,2,3,'f18743')
    for a in range(4):
        for b in range(2):
            bola(x-10+a*6.5,-28+8*b,10+3*b,4,['ffb327','abda33','ff423b'][i])
    for a in (-5,3):bola(x+a,-24,16,4,['ffc42f','7bd93b','fa6948'][i])
pieza('Palmeras y materas')
palma(57,19,1,1.35);arbol(62,-22,1,8);arbol(-61,-11,1,11)

zona('05b · Calle del mercado')
for num,(x,y,a) in enumerate([(96,359,-.31),(228,407,.29),(199,248,-.14)]):
    pieza('Taxi %d'%num)
    local(x,y,2,a)
    for l in (-7,7):
        for j in (-5,5):bola(l,j,2,(2.7,1.6,2.5),'160f2d')
    cubo(0,0,3,21,10,4,'ffb51e')
    cubo(0,0,7,12,10,4,'39627c')
    cubo(0,0,11,13,11,1,'ffba20')
    cubo(0,-5,7,1,1,4,'ffe542')
    for l in (-3,3):bola(-11,l,5,1,'fff892',1)

zona('06 · Siloé')
pieza('Casitas de la loma')
local(92,432,1,-.25)
for i,c in enumerate(['f87d49','ec9f51','308983','c25a67']):
    casa(-60+i*35,9,0,32,[44,64,50,36][i],c,'c8493c',True)
pieza('Cancha de tejo')
base(98,477,150,112,'c3674b',-.29)
for i in range(3):
    for j in range(5):cubo(-60+18*i,-41+j*21,1,17,20,.36,'ec8862')
cubo(16,1,1.4,47,106,1.2,'ed9a4c')
for i in (-1,1):cubo(16+i*24,1,1.4,2,108,2,'ffbf66')
cubo(16,-37,2.7,45,2,.7,'ffecb8')
cubo(16,39,2,37,4,23,'7f3f36')
cubo(16,30,2,33,23,8,'9a4435')
cubo(16,30,10,31,19,.4,'c36343')
aro(16,30,10.7,6,6,'ffbd7b');aro(16,30,11,4,4,'251432')
for a in (-1,1):
    for b in (-1,1):aro(16+a*7,30+b*6,11,2.7,2.7,'ff305a')
for i in (-17,50):
    cubo(i,-11,2,3,3,50,'8f4236')
    cubo(i,38,2,3,3,46,'8f4236')
for j in (-11,38):
    for i in range(13):
        def luz(t):return p(-17+67*t/13,j,(53 if j<0 else 49)-6*sin(t*pi/13))
        a,b=luz(i),luz(i+1)
        tubo(a,b,.6,'2b1835',4)
        if i%2: cara([a,b,(a+b)/2-Z*6],['ffb200','17c6ac','fe4031'][i%3])
        else: tubo(a,a-Z*3,1.4,'fff481',6,1)
pieza('Tienda del patio')
cubo(-41,19,1,43,38,32,'10857b')
cubo(-41,-.7,14,37,3,15,'452438')
cubo(-41,-4,12,44,10,4,'ed8c40')
tejas(-41,18,33,51,43,8)
toldo(-41,1,26,48,16,7,9)
cubo(-41,-7,39,36,2,10,'ffba27')
for i in range(4):cubo(-52+i*7,-8.2,41,4,1,5,'8e332b')
for x in (-53,-31):
    cubo(x,-18,1,3,3,9,'633445')
    aro(x,-18,10,6,6,'f73732')
pieza('Mango y gradería')
arbol(58,20,1,16);arbol(-65,-38,1,8)
for b in (-26,-10):
    cubo(60,b,2,15,11,5,'ffe6ae');cubo(66,b,5,3,12,11,'f4e7cc')

zona('07 · Mi patio')
pieza('Casa del jugador')
base(307,500,108,73,'3f996d',.28)
cubo(1,3,1,66,42,39,'16a091')
tejas(1,4,40,76,50,14)
cubo(13,-19,1,15,2,26,'54223a')
cubo(-14,-19,6,24,2,17,'421d3c')
cubo(-14,-21,8,21,2,12,'ffa847',1)
toldo(1,-17,26,71,14,8,11,True)
cubo(1,-24,41,38,3,18,'472245')
cubo(1,-26,42,36,2,16,'ffc92d')
cara([p(x,-27.3,z+3) for x,z in [(-9,52),(-4,47),(1,53),(6,47),(11,52),(9,43),(-7,43)]],'70203a')
palma(-42,6,1,.92);arbol(43,-6,1,10,True)
fin()
cam=bpy.data.cameras.new('Cali vertical')
cam.type='ORTHO';cam.ortho_scale=580;cam.clip_end=3400
camobj=bpy.data.objects.new(cam.name,cam)
sc.collection.objects.link(camobj)
camobj.location=(200,290/.6-1200,900)
camobj.rotation_euler=(atan2(.8,.6),0,0)
sc.camera=camobj
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        view=area.spaces.active
        view.clip_end=5000
        view.region_3d.view_perspective='CAMERA'
        view.shading.light='FLAT'
        view.shading.color_type='VERTEX'
        view.overlay.show_overlays=False
bpy.context.view_layer.update()
bpy.ops.wm.save_as_mainfile(filepath=str(BLEND),compress=True)
exportar()
if '--vista' in sys.argv:
    sc.render.filepath=str(DEST.parents[2]/'Logs/Cali.png')
    bpy.ops.render.render(write_still=True)
