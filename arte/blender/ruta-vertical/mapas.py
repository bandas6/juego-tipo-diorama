"""Maquetas de exploración vertical. Blender 5.3, sin extensiones."""
import bpy, bmesh, sys, math, random, struct
from pathlib import Path
from math import sin,cos,pi,tau,sqrt,atan2,exp
from mathutils import Vector as V
base=Path(__file__).resolve().parent
dest=base.parents[2]/'prototipo/SiloeUnity/Assets/Resources'
sys.path.insert(0,str(base))
args=sys.argv[sys.argv.index('--')+1:]
letters=args[0] if args else 'ABCD'
draft='--prueba' in args
juego='--unity' in args
if juego and letters!='D':raise ValueError('Usar D --unity para el mapa jugable')
def rgb(c):
    return tuple(bytes.fromhex(c)) if isinstance(c,str) else c
def mul(c,t):
    return tuple(max(0,min(255,round(v*t))) for v in rgb(c))
def mix(a,b,t):
    t=min(1,max(0,t))
    return tuple(round(x+(y-x)*t) for x,y in zip(rgb(a),rgb(b)))
def curve(knots,n=12):
    ps=[V(k) for k in knots]
    pts=[]
    for j in range(len(ps)-1):
        a,b,c,d=ps[max(j-1,0)],ps[j],ps[j+1],ps[min(j+2,len(ps)-1)]
        for i in range(n):
            t=i/n
            pts.append(.5*(2*b+t*(c-a)+t*t*(2*a-5*b+4*c-d)+t**3*(3*b-3*c+d-a)))
    return pts+[ps[-1]]

bm=bmesh.new()
bmesh.ops.create_icosphere(bm,subdivisions=1,radius=1)
ico=[([v.co.copy() for v in f.verts],f.normal.copy()) for f in bm.faces]
bm.free()
def face(v,c):
    i=len(verts)
    verts.extend(v)
    faces.append(tuple(range(i,i+len(v))))
    colors.extend([rgb(c)]*len(v) if not isinstance(c,list) else [rgb(k) for k in c])
def flush():
    if not faces:return
    m=bpy.data.meshes.new(part)
    m.from_pydata(verts,[],faces)
    m.update()
    att=m.color_attributes.new(name='Tinta',type='BYTE_COLOR',domain='CORNER')
    att.data.foreach_set('color_srgb',[u/255 for c in colors for u in (*c,255)])
    m.materials.append(inkmat)
    obj=bpy.data.objects.new(part,m)
    col.objects.link(obj)
    verts.clear();faces.clear();colors.clear()
    return obj
def group(name):
    global col
    flush()
    col=bpy.data.collections.new(name)
    sc.collection.children.link(col)
def item(name):
    global part
    flush()
    part=name
def world(x,s,z=0):return V((x,s/g,z))
def px(x,s,d=0):return V((x,s/g-d*h,d*g))
def ellipse(p,w,r,c,n=18,phase=0):
    face([p+V((w*cos(tau*i/n+phase),r*sin(tau*i/n+phase),0)) for i in range(n)],c)
def block(p,w,d,a,c,turn=0):
    u=V((cos(turn),sin(turn),0))*w*.5
    v=V((-sin(turn),cos(turn),0))*d*.5
    b=[p-u-v,p+u-v,p+u+v,p-u+v]
    z=V((0,0,a))
    for i,k in enumerate((.9,.64,.75,.82)):
        j=(i+1)%4
        face([b[i],b[j],b[j]+z,b[i]+z],mul(c,k))
    face([a+z for a in b],mul(c,1.09))
def orb(p,r,c):
    if isinstance(r,(float,int)):r=(r,r,r)
    for vs,no in ico:
        face([p+V((a.x*r[0],a.y*r[1],a.z*r[2])) for a in vs],mul(c,.88+no.dot(sun)*.27))
def rod(a,b,w,c,n=6,w2=None):
    d=(b-a).normalized()
    u=d.orthogonal().normalized()
    v=d.cross(u)
    arrows=[u*cos(tau*i/n)+v*sin(tau*i/n) for i in range(n)]
    top=w if w2 is None else w2
    for i,z in enumerate(arrows):
        q=arrows[i-1]
        face([a+q*w,a+z*w,b+z*top,b+q*top],mul(c,.92+.17*z.dot(sun)))
    face([b+top*z for z in arrows],c)
def ribbon(line,w,z,c):
    prev=None
    for i,p in enumerate(line):
        u=(line[min(i+1,len(line)-1)]-line[max(i-1,0)]).normalized()
        a=V((-u.y,u.x,0))*(w(i) if callable(w) else w)
        l,r=p-a+Z*z,p+a+Z*z
        if prev:face([prev[0],l,r,prev[1]],c)
        prev=l,r
def planar(x,s,d,u,v):
    return px(x,s,d)+V((u,v*g,v*h))
def placard(x,s,d,w,a,c,r=8):
    p=[]
    for u,v,sign in [(1,1,0),(-1,1,1),(-1,-1,2),(1,-1,3)]:
        for j in range(6):
            t=(sign+j/5)*pi*.5
            p.append(planar(x,s,d,u*(w*.5-r)+r*cos(t),v*(a*.5-r)+r*sin(t)))
    face(p,c)
def disc(x,s,d,r,c,n=36):
    face([planar(x,s,d,r*cos(i*tau/n),r*sin(i*tau/n)) for i in range(n)],c)
def star(x,s,d,r,c):
    face([planar(x,s,d,(1 if i%2==0 else .51)*r*sin(i*pi/5),(1 if i%2==0 else .51)*r*cos(i*pi/5)) for i in range(10)],c)
def text(x,s,d,label,size,c):
    # Curvas editables, con el tipo de letra de la interfaz integrado en el archivo.
    cu=bpy.data.curves.new(label,'FONT')
    cu.font=font;cu.body=label;cu.align_x='CENTER';cu.align_y='CENTER'
    cu.resolution_u=3;cu.size=size*2.23
    obj=bpy.data.objects.new(label,cu);col.objects.link(obj)
    obj.location=px(x,s,d);obj.rotation_euler=(atan2(h,g),0,0)
    if c not in mats:
        m=bpy.data.materials.new(c);m.use_nodes=True
        nt=m.node_tree;nt.nodes.clear()
        e=nt.nodes.new('ShaderNodeEmission')
        color=[((v/255+.055)/1.055)**2.4 for v in rgb(c)]+[1]
        e.inputs[0].default_value=color;m.diffuse_color=color
        nt.links.new(e.outputs[0],nt.nodes.new('ShaderNodeOutputMaterial').inputs[0])
        mats[c]=m
    cu.materials.append(mats[c])
    obj['rgb']=c
def sign(x,s,label,sz=20,accent=None,tag=False):
    # Letras con la misma silueta en el mapa y al acercarse.
    d=346
    w=sum(.35 if i in 'IÍ ' else .68 if i in 'MJ' else .68 for i in label)*sz+25
    a=sz*1.62
    if tag:w+=21
    item('Rótulo · '+label)
    placard(x,s-3,d-8,w+5,a+6,ink,10)
    placard(x,s,d+1,w+4,a+4,ink,10)
    placard(x,s,d+2,w,a,accent or ink,8)
    if tag:star(x-w*.5+16,s,d+3,10,yellow)
    text(x+(10 if tag else 0),s+.7,d+4,label,sz,ink if accent==yellow else cream)
def import_cali():
    with bpy.data.libraries.load(str(base.parent/'cali/Cali.blend'),link=False) as (a,b):
        b.objects=[n for n in a.objects if n.startswith(('Atrio','Capilla','Jardín de la','Plaza','Palmeras','Frutas','Casitas','Cancha de','Tienda del','Mango y','Casa del'))]
    return b.objects
def cali(key,x,s,scale):
    cx,y,ids={'iglesia':(101,214,('Atrio','Capilla','Jardín de la')),
              'plaza':(288,336,('Plaza','Palmeras','Frutas')),
              'siloe':(98,477,('Casitas','Cancha de','Tienda del','Mango y')),
              'patio':(307,500,('Casa del',))}[key]
    offset=V((cx,(580-y-8)/.6,0))
    for ob in calim:
        if not ob.name.startswith(ids):continue
        item(ob.name)
        m=ob.data;att=m.color_attributes['Tinta']
        vs=[world(x,s,4)+(ob.location+v.co-offset)*scale for v in m.vertices]
        for f in m.polygons:
            c=att.data[f.loop_start].color_srgb
            face([vs[k] for k in f.vertices],tuple(round(v*255) for v in c[:3]))
        if juego:flush()['efecto']=ob.get('efecto',0)
def salento(x,s,scale):
    # Selección de caras de la geometría CAL1 horneada por Blender para el teléfono.
    item('Casas de la calle y balcón de Inés')
    data=(dest/'TejoViajeSalento.bytes').read_bytes()
    _,nv,ni=struct.unpack_from('<4sII',data)
    vp=list(struct.iter_unpack('<fff4B',data[12:12+16*nv]))
    pts=[world(x,s,3)+V((a,b+5.64,z))*scale for a,z,b,*c in vp]
    for tri in struct.iter_unpack('<III',data[12+16*nv:]):
        a,z,b,*c=vp[tri[0]]
        if not (-7.2<b<-4.8 and abs(a)<5.83 and z>.01):continue
        if any(vp[i][1]<-.05 or abs(vp[i][0])>6 or vp[i][2]>-4.5 for i in tri):continue
        face([pts[i] for i in tri],[tuple(vp[i][3:6]) for i in tri])
    for off,w,high in [(0,5.06,4.41),(-4.12,3.12,3.88),(4.12,3.12,3.88)]:
        p=world(x+off*scale,s,2)
        block(p+V((0,1.36*scale,0)),w*scale,2.4*scale,high*scale,'ffe5af')
        block(p+V((0,1.46*scale,high*scale)),(w+.26)*scale,2.7*scale,.24*scale,'db552e')
        for j in range(round(w/.22)):
            u=(.15+j*.22-w*.5)*scale
            rod(p+V((u,.42*scale,(high+.22)*scale)),p+V((u,2.88*scale,(high+.26)*scale)),.078*scale,'ff8345',5)
def sky():
    group('01 · La cordillera')
    item('Hora del viaje')
    colors={'A':('ffcd7c','62cbec','4269c6'),'B':('ffed95','63cfde','1679ba'),'C':('ff9854','eb5778','532d83'),'D':('ffb654','f78879','59348c')}[L]
    def row(s1,s2,c,d,z):
        face([px(-660,s1,z),px(660,s1,z),px(660,s2,z),px(-660,s2,z)],[c,c,d,d])
    row(630,1020,colors[0],colors[1],-420)
    row(1020,1420,colors[1],colors[2],-420)
    sx=112 if L!='C' else -107
    for j,(r,c) in enumerate([(62,mix(colors[1],colors[0],.58)),(52,'ffce74'),(44,'ffec93'),(40,'fff8c5')]):
        disc(sx,881,-360+j,r*(1.2 if L=='C' else .78),c,52)
    for k in range(17):
        x=R.uniform(-305,305);y=R.uniform(833,1003)
        r=R.uniform(12,49)
        for j in range(3):
            placard(x+j*8,y+4*j,-330,r*(1.4-.37*j),5,'ffe4ba' if L=='C' else 'fff0c5',2)
    for k,c in enumerate((['986497','754581','473770','302956'] if L=='C' else ['7792ae','467d92','245f71','114e53'])):
        item('Laderas '+str(k+1))
        z=-264+k*57
        prev=None
        for j in range(-19,20):
            x=j*20
            y=849-32*k+34*sin(.026*x+k*1.5)+20*sin(x*.049+k)+R.uniform(-13,14)
            y-=29*exp(-.00017*x*x)
            y+=max(abs(x)-140,0)*.19
            tip=px(x,y,z)
            foot=px(x+25*sin(x*.077),y-123,z+15)
            if prev:
                f=R.uniform(.9,1.12)
                face([prev[0],tip,foot],mul(c,f))
                face([prev[0],foot,prev[1]],mul(c,f*.89))
            prev=tip,foot
        if k>0:
            for i in range(54):
                x=R.uniform(-250,250)
                y=825-32*k+34*sin(.026*x+k*1.5)+20*sin(x*.049+k)-R.uniform(10,38)
                if abs(x)<102:continue
                placard(x,y,z+26,R.uniform(1,4),1.9,'ffd67b' if L=='C' else '99ac7c',.4)
def tree(x,y,r,z=0,flower=False,pine=False):
    base=world(x,y,z)
    ellipse(base+Z*.23,r*1.13,r*.85,shadow,10)
    rod(base,base+Z*r*1.51,r*.25,'633838',6,r*.14)
    c=R.choice(petals if flower else foliage)
    if pine:
        for j in range(3):rod(base+Z*r*(.59+.65*j),base+Z*r*(2.04+.77*j),r*(1-.17*j),mul(c,.88+j*.14),7,.03)
        return
    for u,v,w,t in [(-.52,0,1.51,.67),(.48,.11,1.38,.73),(0,.17,2,.86)]:
        orb(base+V((u,v,w))*r,r*t,mul(c,1+(w-1.65)*.38))
    if flower:
        for i in range(7):
            a=i*2.4
            orb(base+V((.81*cos(a),-.52,1.97+.53*sin(a)))*r,.19*r,R.choice(['ffd273','ff8089','ffc2ac']))
def palm(x,s,r,z=0):
    a=world(x,s,z);p=a+V((r*.105,0,r))
    ellipse(a+Z*.22,r*.13,r*.064,shadow)
    rod(a,p,.022*r,'d39456' if L!='C' else '94505a',7,.012*r)
    rod(a-V((1,0,0)),p-V((.45,0,0)),.006*r,'ffcc73',5)
    for j in range(11):
        ang=tau*j/11
        t=V((cos(ang),sin(ang),0))*r
        u=V((sin(ang),-cos(ang),0))*r*.052
        w=r*(.05+.14*sin(ang*4))
        m=p+t*.145+Z*w
        tip=p+t*.286+Z*(w-r*.131)
        color=foliage[j%len(foliage)]
        for sign in [-1,1]:
            q=m+sign*u-Z*.024*r
            face([p,m,q],mul(color,1.22 if sign==1 else .87))
            face([q,m,tip],mul(color,1.04 if sign==1 else .73))
def home(x,y,r,angle,city=False):
    p=world(x,y,1)
    u=V((cos(angle),sin(angle),0))
    v=V((-sin(angle),cos(angle),0))
    w=r*1.12;d=r*.86
    a=R.choice([.82,1,1.26,1.53] if city else [.68,.94])*r
    base=R.choice(buildings) if city else R.choice(['ffd784','ffedb4','ffad61','f4cd8b'])
    block(p-V((0,0,.9)),w+4,d+5,1,shadow,angle)
    block(p,w,d,a,base,angle)
    trim=R.choice(['047462','126598','d3383c','8f224c']) if not city else '4c2942'
    for i in range(2 if a>r else 1):
        for sign in [-1,0,1]:
            pos=p+u*w*sign*.303-v*(d*.5+.47)+Z*(a*(.14 if i==0 else .61))
            block(pos,r*.206,1,r*.32,trim,angle)
            if R.random()<(.86 if L=='C' else .36):block(pos+Z*.93-v*.4,r*.135,1,r*.205,'ffe889',angle)
    top=p+Z*a
    if city:
        block(top,w+2,d+2,1.5,R.choice(['c7563f','ffd37a','bb6550','ac4152']),angle)
        if R.random()<.51:block(top+Z*1.6+v*3,w*.4,d*.52,r*.16,'b75c44',angle)
    else:
        roof=R.choice(['cd442a','da6132','b53633'])
        for sign in [-1,1]:
            f=top+sign*v*(d*.5+2)
            ridge=top+Z*r*.28
            t=u*(w*.5+2)
            face([f-t,f+t,ridge+t,ridge-t],mul(roof,1.2 if sign<0 else .8))
            face([f-t,ridge-t,top-t],base);face([f+t,ridge+t,top+t],base)
            rod(f-t,f+t,1.1,wine,5)
        rod(ridge-t,ridge+t,1.4,'ff9550',6)
def coffee(x,s,Rw):
    for j in range(4):
        p=world(x+j*6,s+7*j,1)
        u=V((.89,-.44,0))*Rw
        rod(p-u,p+u,5,shadow,6)
        for i in range(9):
            pos=p+u*(.245*i-.98)
            orb(pos+Z*5,(Rw*.156,6,6),foliage[(i+j)%3])
            if i%2==0:
                for n in range(2):orb(pos+V((n*3,-5,8)),1.8,'fa3b22')
def layer(line,p):
    xs=[q.x for q in line if abs(q.y*g-p)<9]
    return sum(xs)/len(xs) if xs else 999
def dist(x,s,route):
    return min((x-a)**2+((s-b)/g)**2 for a,b in route)
def ground():
    global road,river,road2,water2
    group('02 · Tierra y agua')
    road=curve([world(x,s) for x,s in path],18)
    river=curve([world(x,s) for x,s in stream],24)
    road2=[(v.x,v.y*g) for v in road];water2=[(v.x,v.y*g) for v in river]
    item('Colinas en terrazas')
    # Los márgenes del corredor quedan despejados para las casas y el campero.
    prev=None
    for j in range(48):
        s=-173+20*j
        row=[]
        for k in range(-18,19):
            x=k*22+R.uniform(-8,8)
            y=s+R.uniform(-7,7)
            z=-(.84+R.random()*1.9)
            if L=='B':z-=12
            row.append(world(x,y,z))
            if prev and len(row)>1:
                i=len(row)-1
                t=(s-223)/244
                c=mix(low,field,t)
                m=.85+.063*sin(x*.029+s*.019)+.09*cos(x*.022-s*.033)
                if L=='B':m=1.03+.11*sin(s*.018)
                for f in [[prev[i-1],prev[i],row[i]],[row[i],row[i-1],prev[i-1]]]:
                    face(f,mul(c,m+R.uniform(-.052,.052)))
        prev=row
    if L!='B':
        item('Quebrada y reflejos')
        r=23 if L!='C' else 41
        for w,z,c in [(r+12,-.7,'293455'),(r+6,-.54,'168997'),(r,-.39,'38d7c7'),(r-2,-.26,'139ab7'),(r-6,-.12,'137aa9' if L!='C' else '42619e')]:
            ribbon(river,lambda i:w+4*sin(i*.16),z,c)
        for i in range(1,len(river)-2):
            p=river[i]
            t=(river[i+1]-p).normalized()
            v=V((-t.y,t.x,0))
            if i%2==0:
                u=p+v*R.uniform(-r+6,r-6)
                rod(u,u+t*R.uniform(4,17),R.uniform(.41,1.26),R.choice(['90fff3','46bfda','55b5cc']),4)
            if i%6==0:orb(p+v*R.choice([-r,r]),(6,8,4),'69648b')
    for i in range(149 if L!='B' else 60):
        x=R.choice([-1,1])*R.uniform(158 if L!='B' else 190,335)
        y=R.uniform(-68,727)
        if dist(x,y,road2)<61**2 or dist(x,y,water2)<58**2:continue
        r=R.uniform(22,55)
        item('Estribaciones') if i==0 else None
        orb(world(x,y,-9),(r,r*1.25,r*R.uniform(.76,1.88)),R.choice(foliage))
    item('Bosques')
    for i in range(395):
        x=R.uniform(-268,268);s=R.uniform(-55,721)
        if dist(x,s,road2)<(38 if L=='B' else 30)**2 or dist(x,s,water2)<(55 if L=='C' else 32)**2:continue
        if abs(x)<202 and (s<339 or s>625):continue
        if L!='B' and any((a-x)**2+(b-s)**2<55**2 for a,b in fields+[cottage]):continue
        if L=='B' and abs(x)<158:continue
        tree(x,s,R.uniform(7,19),0,R.random()<.128,R.random()<.12)
    item('Adoquines y cuadras')
    for j in range(4):
        for i in range(-7,8):
            x=i*36+17*(j%2);s=-36-j*32
            if dist(x,s,road2)>40**2 and dist(x,s,water2)>53**2:
                if L!='B':home(x,s,27,.19*sin(i*4.5),True)
                elif abs(x)>80:tree(x,s,16)
    R.seed(812+ord(L))
    if L!='B':
        for j in range(10):
            for i in range(14):
                x=i*39-248+(j%2)*15;s=j*32-16
                if dist(x,s,road2)<(49 if juego else 36)**2 or dist(x,s,water2)<(65 if L=='C' else 42)**2:continue
                if any(abs(x-a)<83 and -74<s-b<52 for a,b in sites):continue
                home(x,s,R.uniform(18,32),R.uniform(-.35,.27),True)
def hill(x,y,w,d,top):
    p=world(x,y,0)
    n=16
    prev=None
    for z,k,c in [(-16,.89,'382450'),(-7,.98,'854352'),(-3,1,'a8543b'),(1,1,'eba954'),(2,1,top)]:
        t=[p+V((cos(i*tau/n)*w*k,sin(i*tau/n)*d*k,z)) for i in range(n)]
        if prev:
            for i in range(n):face([prev[i-1],prev[i],t[i],t[i-1]],mul(c,.95+.16*cos(tau*i/n)))
        prev=t
    face(prev,top)
def camino():
    group('03 · Camino de la gira')
    item('Ruta continua')
    w={'A':13,'B':18,'C':15,'D':14}[L]
    if L=='B':
        for k,z,c in [(w+6,-2,ink),(w+4,0,'ce6228'),(w+2,1,'ffbe1c'),(w,1.4,'ffe283'),(w-3,1.75,'ffc44c')]:ribbon(road,k,z,c)
    else:
        for k,z,c in [(w+6,0,shadow),(w+4,.21,'f6c084'),(w+2,.36,'8c5351'),(w,.55,'534362' if L!='C' else '442e54')]:ribbon(road,k,z,c)
    last=0
    for i in range(1,len(road)-1):
        p=road[i]
        t=(p-road[i-1]).normalized()
        v=V((-t.y,t.x,0))
        last+=(p-road[i-1]).length
        if last>16:
            if L=='A' or L=='C':block(p+Z*.86,1.9,8,.12,'ffd876',atan2(-t.x,t.y))
            else:
                ellipse(p+Z*2.2,3.6,3.6,'fff3b9' if L=='B' else yellow,12)
            last=0
        bridge=dist(p.x,p.y*g,water2)<(62 if L=='C' else 44)**2 and L!='B'
        if bridge and not juego:
            for sign in [-1,1]:
                a=p+v*sign*(w+2)
                rod(a+Z*6,a+Z*6+t*11,1.15,'f46a32',5)
                rod(a,a+Z*6,1.5,cream,5)
    item('Cultivos de café')
    if L!='B':
        for x,y in fields:coffee(x,y,30)
    else:
        for x,y in fields:
            hill(x,y,62,45,'92c342')
            coffee(x-12,y-12,32)
    item('Campero')
    # Vehículo local, las coordenadas de la ruta definen tanto el giro como el avance.
    p=V((0,0,0))
    block(p+Z*4,18,32,8,'ff3c26')
    block(p+Z*10,17,21,9,oil)
    block(p+Z*19,20,23,3,yellow)
    block(p+Z*22,12,16,2,teja)
    for v in [-6,0,6]:block(p+V((0,v,24)),14,3,2,'ffc47a')
    for sign in [-1,1]:
        block(p+V((sign*8.4,0,11)),1.2,2,8,'ff6633')
        for j in [-10,10]:
            a=p+V((sign*7,j,4))
            rod(a,a+V((sign*4,0,0)),4,ink,10)
            rod(a+V((sign*4,0,0)),a+V((sign*4.6,0,0)),2,cream,8)
        block(p+V((sign*6,-16,7)),4,1,2,'ffea89')
    car=flush()
    if L=='B':car.hide_render=True;car.hide_viewport=True
    if L=='D':car.scale=(1.13,1.13,1.13)
    car.rotation_mode='XYZ'
    last=0
    for j in range(0,193,2):
        t0=(.19+j/192*.623)*(len(road)-1)
        i=int(t0)
        t=road[i+1]-road[i-1]
        a=atan2(-t.x,t.y)
        while a-last>pi:a-=tau
        while a-last<-pi:a+=tau
        last=a
        car.location=road[i].lerp(road[i+1],t0-i)+Z*(2.4 if L=='B' else 1.2)
        car.rotation_euler.z=a
        for prop in ['location','rotation_euler']:car.keyframe_insert(data_path=prop,frame=j+1)
def rapids(x,s,width,height):
    item('Salto de la quebrada')
    p=world(x,s,0)
    for side in [-1,1]:
        for k in range(4):
            t=p+V((side*(width*.63+R.uniform(-5,7)),k*9,0))
            r=R.uniform(12,20)
            rod(t-Z*2,t+Z*(height-7*k),r,'614469',7,r*.84)
            orb(t+Z*(height-6*k),(r*1.21,r*1.14,11),foliage[k%3])
        tree(x+side*width*.76,s+6,10,height-1)
    for i in range(12):
        u=p+V(((i-6)*width/12,0,0))
        z=height+R.uniform(-1.2,1.2)
        q=u+V((0,-7,z-4));d=u+V((0,-18,.5))
        step=V((1+width/12,0,0))
        c=R.choice(['32cddb','14b6cc','77e8ec','c0fff8','319bcf'])
        face([q,q+step,d+step,d],[c,c,'bfffff','70efe8'])
        face([q,q+step,u+step+Z*z,u+Z*z],'e7fff7')
        face([u+Z*z,u+step+Z*z,u+step+Z*z+V((0,25,0)),u+Z*z+V((0,25,0))],'279dc0')
        orb(d,(7,7,4),R.choice(['d9ffff','5fcfe9','d5ffff']))
    for j in range(14):
        u=p+V((R.uniform(-width*.64,width*.64),R.uniform(-42,-21),2))
        rod(u,u+V((R.uniform(2,11),0,0)),.84,'8debf3',5)
def details():
    group('03b · Rincones del camino')
    if L=='B':
        item('Reflejos del archipiélago')
        for i in range(275):
            x,y=R.uniform(-280,280),R.uniform(-50,707)
            p=world(x,y,-10)
            rod(p,p+V((R.uniform(3,16),0,0)),R.uniform(.4,1.15),R.choice(['7dd7d5','6bc4dd','6591e5']),4)
        for x,y,r in [(-135,593,45),(-43,519,29),(146,350,53),(-74,218,28),(49,49,20),(162,432,23),(-119,151,16),(87,622,18)]:
            hill(x,y,r,r*.86,'76b248')
            for j in range(3):tree(x+(j-1)*r*.43,y+R.uniform(-6,5),r*.31,2,j==2)
            if r>32:palm(x-15,y,r*1.2)
        rapids(138,333,48,36)
    elif L=='C' or juego:
        if juego:rapids(162,473,41,53)
        else:rapids(102,528,68,69)
        item('Puente rojo')
        run=[p for p in road if 196<p.y*g<308] if juego else [p for p in road if 367<p.y*g<440]
        paso=3 if juego else 4
        previos={}
        for i,p in enumerate(run):
            a=road[road.index(p)+1]-p
            u=V((-a.y,a.x,0)).normalized()
            if i%paso:continue
            for sign in [-1,1]:
                r=p+u*17*sign
                rod(r,r+Z*24,2.5 if juego else 1.75,'fa6837')
                if i>=paso:
                    d=previos[sign] if juego else run[i-4]+u*17*sign
                    if juego:
                        rod(d+Z*2,r+Z*2,3.2,'ab3436')
                        rod(d+Z*22,r+Z*22,3.3,'a43333')
                    rod(d+Z*24,r+Z*24,2.6 if juego else 2,'ff9e47')
                    rod(d+Z*(0 if i%(2*paso) else 23),r+Z*(23 if i%(2*paso) else 0),2.1 if juego else 1.26,'f64b27')
                    orb(r+Z*26,2.9,'ffffa2')
                previos[sign]=r
        if not juego:
            for x,y in [(-102,474),(120,321),(-168,458),(100,297),(-121,443)]:palm(x,y,R.uniform(64,101))
    elif L=='D':
        rapids(162,473,41,53)
    else:rapids(149,412,34,41)
    if L!='B':
        item('Parche junto a la ruta')
        x,y=cottage
        hill(x,y,56,48,'cc8e47')
        home(x,y,47,.18)
        for i in [-1,1]:tree(x+i*37,y-9,14,1,i==1)
        for k in range(2):
            a=x-17 if L!='A' else x+10
            b=y-65-33*k
            if dist(a,b,road2)>69**2 and dist(a,b,water2)>67**2:coffee(a,b,27)
    item('Orilla de la plaza')
    for i in range(34):
        t=R.uniform(.02,3.1)
        x,s=sal[0]+183*cos(t),sal[1]-61*sin(t)
        if abs(x)<84:continue
        orb(world(x,s,-1),(R.uniform(10,25),16,16),R.choice(foliage))
def torre(x,s):
    item('Torre junto a la plaza')
    p=world(x,s,0)
    block(p,32,34,86,'ffe6a4')
    for k in [61,84,108]:
        block(p+Z*k,37,39,5,'e06329')
    block(p+Z*89,28,32,19,'ffc476')
    for w in [-7,7]:block(p+V((w,-17,91)),7,4,14,'552443')
    for k in [-1,1]:block(p+V((k*13,-17,60)),4,4,24,'d54238')
    rod(p+Z*112,p+Z*136,23,'aa3040',4,1)
    rod(p+Z*135,p+Z*151,1.28,cream)
    rod(p+Z*145-V((6,0,0)),p+Z*145+V((6,0,0)),1.23,cream)
    rod(p+V((0,-17,74)),p+V((0,-21,74)),8,oil,16)
    rod(p+V((0,-21,74)),p+V((0,-22,74)),6.5,cream,16)
    rod(p+V((-4,-23,76)),p+V((0,-23,74)),1,wine)
    rod(p+V((0,-23,74)),p+V((1,-23,79)),1,wine)
def town():
    group('04 · Los patios de Cali')
    for i,((x,s),name) in enumerate(zip(sites,['siloe','plaza','iglesia','patio'])):
        k=(.9 if i==0 else .78) if L!='B' else (.83 if i!=3 else .69)
        if L=='C':k*=1.035
        if L=='B' or L=='D':
            item('Mirador '+name)
            hill(x,s,k*(80 if i==3 else 110),k*86,'6eaa51' if L=='B' else 'c97543')
        else:
            item('Suelo junto al barrio')
            hill(x,s,k*98,k*72,'b0604a' if L=='A' else '78354e')
        cali(name,x,s,k)
    item('Tres Cruces')
    x,s=cruces
    for i in [1,-1,0]:
        p=world(x+18*i,s,0)
        r=31 if i else 40
        orb(p,(33,28,r),foliage[1])
        block(p+Z*(r*.87),3,3,28,cream)
        block(p+Z*(r*.87+18),15,3,3,cream)
    group('05 · El balcón azul de Salento')
    x,s,scale=sal
    item('Plaza del pueblo')
    hill(x,s-2,171,85,'f0ac64')
    block(world(x,s-18,2.3),scale*11.6,scale*2.81,.38,'b86443')
    for j in range(3):
        for i in range(19):
            block(world(x+(i-9)*12,s-29+j*8,2.9),11.45,7/g,.2,R.choice(['db8555','f19e65','db9263']))
    # Los tejados del caserío continúan detrás del taller.
    for j in range(2):
        for k in range(-5,6):
            home(x+k*39+j*13,s+61+j*32+16*sin(2*k+j),R.uniform(29,38),.28*sin(2*k+j))
    torre(x+(-69 if L in 'AB' else 66),s+68)
    salento(x,s,scale)
    block(world(x,s+2,3),scale*1.48,scale*.24,scale*2.16,ink)
    block(world(x,s+1,4),scale*1.18,scale*.24,scale*1.74,'b45332')
    block(world(x,s+.6,5),scale*.093,scale*.37,scale*1.72,wine)
    item('Palmas de cera')
    for j in [-1,1]:
        for i in range(3):
            palm(x+j*(129+i*24),s+8+26*i,106+27*i+R.uniform(-13,9))
            tree(x+j*(137+i*21),s-15+26*i,17,1,i==1)
    item('Sombras de los aleros')
    for off in [-3.95,0,3.95]:
        block(world(x+off*scale,s-1.17*scale,3.34),scale*(4.9 if off==0 else 3.1),scale*.74,.15,'8b483b')
    item('Jardines')
    for i in range(12):
        q=x+R.choice([1,-1])*R.uniform(85,145)
        tree(q,s-40+R.uniform(-12,2),R.uniform(6,13),3,i%3==0)
    if L!='B':
        for x,s in [(207,239),(-208,127),(-230,399),(195,538),(-183,614),(-196,-8),(197,19)]:
            palm(x,s,R.uniform(77,138))
    if L in 'CD':
        group('06 · Nubes y vuelo')
        for i in range(5):
            item('Nube '+str(i))
            for j in range(8):
                orb(V(((j%4-1.5)*22,2*j,(j//4)*9)),(24,13,9+j),'ffb27b' if L=='C' else 'fff7e6')
            cloud=flush()
            for f in [1,193]:
                cloud.location=world((-1)**i*(253-38*f/193),150+117*i,84)
                cloud.keyframe_insert(data_path='location',frame=f)
        for i in range(4):
            item('Ave '+str(i))
            for sign in [-1,1]:
                face([V((0,0,0)),V((sign*5,0,6)),V((sign*12,0,5)),V((sign*5,0,3))],ink)
            ave=flush()
            for f in [1,193]:
                ave.location=world(-199+f*.87-15*i,724+i*17,123-i*9)
                ave.keyframe_insert(data_path='location',frame=f)
def markers():
    group('07 · Rótulos de juego')
    if L=='B':
        for j,(x,y) in enumerate([(-22,100),(43,214),(-38,334),(70,482),(-87,588),(0,659)]):
            item('Medallón '+str(j+1))
            for n,(r,c) in enumerate([(25,ink),(22,'cc5226'),(20,cream),(17,'058d86' if j<3 else 'f4961c')]):
                disc(x,y,144+n,r,c)
            if j<3:text(x,y+1,150,str(j+1),22,cream)
            else:star(x,y,150,14,ink)
    for x,s,label,sz,accent in tags:
        sign(x,s,label,sz,accent,L=='D' and label in ['SILOÉ','ALAMEDA','SAN ANTONIO','TEJO'])
    if L=='D':
        item('Huellas de la ruta')
        for x,s in [(-80,422),(79,564)]:
            disc(x,s,159,17,ink)
            disc(x,s,160,14,yellow)
            star(x,s,161,10,ink)
def scene(L):
    global g,h,sc,calim,inkmat,font,mats,R,verts,colors,faces,sun
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc=bpy.context.scene;sc.name=L+' · '+titles[L]
    bpy.context.preferences.filepaths.save_version=0
    sc.render.engine='CYCLES'
    sc.cycles.samples=1 if draft else 3
    sc.cycles.max_bounces=0;sc.cycles.use_denoising=False
    sc.view_settings.view_transform='Standard'
    sc.render.resolution_percentage=100
    sc.render.resolution_x=414 if draft else 828
    sc.render.resolution_y=855 if draft else 1710
    sc.render.image_settings.file_format='PNG'
    sc.render.image_settings.color_mode='RGB'
    sc.render.fps=24;sc.frame_end=193
    mats={}
    inkmat=bpy.data.materials.new('Tinta · luz pintada')
    inkmat.use_nodes=True
    nt=inkmat.node_tree;nt.nodes.clear()
    vc=nt.nodes.new('ShaderNodeVertexColor');vc.layer_name='Tinta'
    e=nt.nodes.new('ShaderNodeEmission')
    nt.links.new(vc.outputs[0],e.inputs[0])
    nt.links.new(e.outputs[0],nt.nodes.new('ShaderNodeOutputMaterial').inputs[0])
    font=bpy.data.fonts.load(str(dest/'Bungee.ttf'));font.pack()
    calim=import_cali()
    g={'A':.66,'B':.74,'C':.48,'D':.62}[L]
    h=sqrt(1-g*g)
    sun=V((-.58,-.41,.70)).normalized()
    R=random.Random(804+ord(L))
    verts=[];faces=[];colors=[]
    if '--vida' in args:
        for ob in calim:bpy.data.objects.remove(ob,do_unlink=True)
        vida=base/'vida.py'
        exec(compile(vida.read_text(encoding='utf8'),str(vida),'exec'),globals())
        return
    if '--norte' in args:
        for ob in calim:bpy.data.objects.remove(ob,do_unlink=True)
        norte=base/'norte.py'
        exec(compile(norte.read_text(encoding='utf8'),str(norte),'exec'),globals())
        return
    sky();ground();camino();town();details();markers();flush()
    for ob in calim:bpy.data.objects.remove(ob,do_unlink=True)
    cam=bpy.data.cameras.new('Recorrido')
    cam.type='ORTHO';cam.clip_end=4800
    camera=bpy.data.objects.new(cam.name,cam);sc.collection.objects.link(camera)
    sc.camera=camera
    # Un fotograma de comparación aparte del viaje de ocho segundos.
    frames=[(1,0,295,373),(14,0,295,373),(53,0,344,341),(97,0,471,286),
            (134,0,562,315),(178,0,632,349),(193,0,632,349)]
    if L=='C':frames=[(1,0,284,359),(14,0,284,359),(62,43,361,313),(102,14,485,285),
                     (132,-37,535,296),(178,0,623,337),(193,0,623,337)]
    if L=='D':frames[3]=(97,-12,474,287)
    if L=='A':frames[3]=(97,-26,467,307)
    if L in 'BD':frames=[(1,0,303,412),(12,0,303,412),(90,0,467,412),(140,0,606,406),(180,0,693,268),(193,0,693,268)]
    else:frames[-2:]=[(180,0,687,260),(193,0,687,260)]
    for f,x,s,w in frames+[(217,0,475,460)]:
        yaw=0 if f>193 else (.065 if L=='C' else .008 if L=='D' else 0)*sin((f-97)*pi/170)
        camera.rotation_euler=(atan2(h,g),0,yaw)
        camera.location=world(x,s)+camera.rotation_euler.to_matrix()@Z*1900
        cam.ortho_scale=w*950/460
        camera.keyframe_insert(data_path='location',frame=f)
        camera.keyframe_insert(data_path='rotation_euler',frame=f)
        cam.keyframe_insert(data_path='ortho_scale',frame=f)
    sc.frame_set(97)
    sc.camera.data.lens=52
    sc.timeline_markers.new('Cali',frame=1);sc.timeline_markers.new('Vista general',frame=217);sc.timeline_markers.new('Salento',frame=193)
    for a in bpy.context.screen.areas:
        if a.type=='VIEW_3D':
            v=a.spaces.active;v.region_3d.view_perspective='CAMERA';v.camera=camera
            v.overlay.show_overlays=False;v.shading.light='FLAT';v.shading.color_type='VERTEX'
    sc.render.filepath='//renders/'+L+'-'
    if juego:
        from exportar import exportar
        bpy.ops.wm.save_as_mainfile(filepath=str(base/'RutaD.blend'),compress=True)
        exportar(sc,dest,road)
        return
    if not draft:
        bpy.ops.wm.save_as_mainfile(filepath=str(base/(L+'.blend')),compress=True)
    sc.frame_set(217)
    sc.render.filepath=str(base/(L+'.png'))
    bpy.ops.render.render(write_still=True)
    if '--video' in args:
        sc.render.resolution_x=460
        sc.render.resolution_y=950
        sc.cycles.samples=2
        sc.render.use_persistent_data=True
        sc.render.image_settings.compression=10
        sc.render.filepath=str(dest.parents[1]/'Logs'/'RutaVertical'/L/'Mapa-')
        bpy.ops.render.render(animation=True)
    if '--muestras' in args:
        for k in [1,92,193]:
            sc.frame_set(k)
            sc.render.filepath=str(dest.parents[1]/'Logs'/(L+str(k)+'.png'))
            bpy.ops.render.render(write_still=True)
Z=V((0,0,1))
ink='26142e';cream='fff2c3';yellow='ffca33';wine='771d3c';oil='133956';teja='c24025'
petals=['ff6259','f94278','ffb024','f24540']
titles=dict(A='Colombia en miniatura',B='La ruta de los juegos',C='Colombia viva',D='De patio en patio')
for L in letters:
    shadow='263951'
    foliage=['367e48','0d6452','72a731','549438','189267']
    buildings=['d45130','f57e34','ab3d47','158992','dca041','66477a','bb374e']
    low,field='534169','74ae49'
    sites=[(-107,105),(116,204),(-104,323),(130,74)]
    cruces=(-178,343)
    fields=[(43,375),(-138,527)]
    sal=(0,696,21)
    if L=='A':
        path=[(-39,-201),(-6,74),(14,174),(-14,253),(9,325),(-92,414),(-45,492),(100,550),(77,611),(-5,660)]
        stream=[(-260,88),(-173,185),(-61,222),(108,308),(142,420),(165,537),(162,674),(243,760)]
        tags=[(1,47,'CALI',32,yellow),(0,639,'SALENTO',29,yellow)]
    elif L=='B':
        low,field='294780','119ba3'
        sites=[(-115,92),(132,208),(-126,333),(123,66)]
        path=[(-38,-201),(-22,100),(43,214),(-38,334),(70,482),(-87,588),(0,659)]
        stream=[(590,-120),(590,876)]
        fields=[(-139,454),(148,540)]
        tags=[(-125,52,'SILOÉ',21,ink),(122,169,'ALAMEDA',18,ink),(-121,295,'SAN ANTONIO',17,ink),(120,32,'MI PATIO',15,ink),(10,900,'SALENTO',31,yellow),(-66,393,'CALI',27,yellow)]
    elif L=='C':
        low,field='40244c','834568'
        foliage=['153755','2a5254','474569','6b3658','277262']
        buildings=['9f3553','c2514f','70547d','695590','8b4959','305374','a55450']
        sites=[(-114,82),(127,185),(-112,294),(131,50)]
        path=[(17,-201),(4,141),(55,254),(116,362),(-77,461),(-97,555),(18,658)]
        stream=[(-258,38),(-110,191),(-47,237),(17,395),(96,533),(161,650),(202,823)]
        sal=(0,700,24)
        fields=[(-144,406),(216,543)]
        tags=[(-102,38,'CALI',32,ink),(10,637,'SALENTO',27,ink)]
    else:
        low,field='342345','5a9f47'
        fields=[(75,447),(-147,485)]
        path=[(-42,-201),(-28,76),(32,184),(-19,306),(-80,422),(-20,486),(79,564),(53,609),(-4,660)]
        stream=[(-280,83),(-188,192),(-54,228),(36,341),(157,427),(160,593),(208,765)]
        tags=[(-109,54,'SILOÉ',20,'ba2445'),(112,154,'ALAMEDA',17,ink),(-111,283,'SAN ANTONIO',16,ink),(119,37,'MI PATIO',15,'037f71'),(57,383,'CALI',27,yellow),(0,643,'SALENTO',27,yellow)]
    cottage={'A':(25,449),'B':(0,0),'D':(-151,550),'C':(-184,551)}[L]
    scene(L)
