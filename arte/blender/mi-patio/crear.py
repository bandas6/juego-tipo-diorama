"""Maquetas de Mi Patio. Blender 5.3, sin complementos. Ver README.md."""
import bpy, bmesh, sys, random, argparse
from math import pi, sin, cos, tau, radians
from mathutils import Vector
from pathlib import Path

here = Path(__file__).resolve().parent
rec = here.parents[2] / 'prototipo/SiloeUnity/Assets/Resources'
work = rec.parents[1] / 'Logs/Patios'
work.mkdir(exist_ok=True,parents=True)
names = dict(A='A-Abuela',B='B-Esquina',C='C-Club',D='D-Mi-Patio')
arg = argparse.ArgumentParser()
arg.add_argument('--patios',default='ABCD')
arg.add_argument('--boceto',action='store_true')
arg.add_argument('--guardar',action='store_true')

if __name__=='__main__':
    args=arg.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
V=Vector
Z=V((0,0,1))
front=(pi/2,0,0)
ink='271831'; wine='671e38'; black='142035'; wood='843f2d'; bark='653137'
cedar='b65c31'; oak='e78f42'; gold='ffb925'; lemon='ffe068'; white='fff4cc'
tangerine='ff6227'; rose='f13e79'; red='dc283d'; terracotta='ce5130'
oil='103d4d'; jade='008776'; mint='22c9ac'; sky='32aed9'; indigo='274581'
leaves=['1f6740','339047','70ba33','bace37','08795b']
warm=('ffca59',3.2); light=('ffe598',5.3); neon=('ff3946',2.2)

def rgb(s):
    def comp(x):
        k=int(x,16)/255
        return ((k+.055)/1.055)**2.4 if k>.04045 else k/12.92
    return tuple(comp(s[i:i+2]) for i in (0,2,4))+(1,)

def mat(c):
    if isinstance(c,bpy.types.Material):return c
    if c in mats:return mats[c]
    col,power=c if isinstance(c,tuple) else (c,0)
    m=bpy.data.materials.new('Esmalte · '+col)
    m.diffuse_color=rgb(col)
    if not m.node_tree:m.use_nodes=True
    bs=m.node_tree.nodes.get('Principled BSDF')
    bs.inputs['Base Color'].default_value=rgb(col)
    bs.inputs['Roughness'].default_value=.65
    bs.inputs['Specular IOR Level'].default_value=.22
    if power:
        bs.inputs['Emission Color'].default_value=rgb(col)
        bs.inputs['Emission Strength'].default_value=power
    mats[c]=m
    return m

def section(name):
    global group
    group=bpy.data.collections.new(name)
    sc.collection.children.link(group)

def obj(n,data,pos,parent=None,rot=None):
    o=bpy.data.objects.new(n,data)
    group.objects.link(o)
    o.parent=parent
    o.location=pos
    if rot is not None:o.rotation_euler=rot
    if data is None:o.empty_display_size=.18
    return o

def root(n,x=0,y=0,z=0,a=0,s=1):
    o=obj(n,None,(x,y,z),rot=(0,0,a))
    o.scale=(s,s,s)
    return o

def mesh(n,vs,fs,c,p=None,loc=(0,0,0),rot=None):
    me=bpy.data.meshes.new(n)
    me.from_pydata(vs,[],fs)
    me.materials.append(mat(c))
    return obj(n,me,loc,p,rot)

def primitive(n,k,d,c,p,pos,rot=None,b=0,res=12):
    key=(k,tuple(d),c,res)
    if key not in shapes:
        bm=bmesh.new()
        if k=='c':bmesh.ops.create_cube(bm,size=1)
        if k=='s':bmesh.ops.create_icosphere(bm,subdivisions=res,radius=1)
        if k=='o':bmesh.ops.create_cone(bm,cap_ends=True,segments=res,radius1=1,radius2=1,depth=1)
        bmesh.ops.scale(bm,vec=d,verts=list(bm.verts))
        me=bpy.data.meshes.new(n)
        bm.to_mesh(me)
        bm.free()
        me.materials.append(mat(c))
        shapes[key]=me
    o=obj(n,shapes[key],pos,p,rot)
    if b:
        mod=o.modifiers.new('Canto','BEVEL')
        mod.width=b
        mod.segments=3 if b>.08 else 2
        mod.harden_normals=True
    return o

def box(p,pos,d,c,b=.018,rot=None,n='Módulo'):
    return primitive(n,'c',d,c,p,pos,rot,b)

def cyl(p,pos,r,h,c,rot=None,m=16,b=0,n='Torno'):
    return primitive(n,'o',(r,r,h),c,p,pos,rot,b,m)

def ball(p,pos,r,c,m=2,rot=None,n='Volumen'):
    if isinstance(r,(int,float)):r=(r,r,r)
    return primitive(n,'s',r,c,p,pos,rot,0,m)

def rod(p,u,v,r,c,m=8):
    u,v=V(u),V(v)
    return cyl(p,(u+v)/2,r,(u-v).length,c,(v-u).to_track_quat('Z','Y').to_euler(),m)

def star(p,pos,r,c,rot=front):
    pts=[(r*sin(i*pi/5)*(.48 if i%2 else 1),r*cos(i*pi/5)*(.48 if i%2 else 1),0) for i in range(10)]
    return mesh('Estrella',pts,[tuple(reversed(range(10)))],c,p,pos,rot)

def label(p,body,pos,w,c,h=.42,rot=front):
    cu=bpy.data.curves.new(body,'FONT')
    cu.font=font
    cu.body=body
    cu.align_x='CENTER'
    cu.align_y='CENTER'
    cu.size=min(h*1.84,w/len(body)/.39)
    cu.extrude=.009
    cu.bevel_depth=.002
    cu.materials.append(mat(c))
    return obj(body,cu,pos,p,rot)

def point(p,pos,energy,col=(1,.39,.09),size=.42):
    l=bpy.data.lights.new('Bombillo','POINT')
    l.color=col
    l.energy=energy
    l.shadow_soft_size=size
    return obj('Bombillo',l,pos,p)

def grid(p,x,y,w,d,n,m,colors,z=.014):
    # Una malla por paño, para poder mover el juego con su piso.
    vs=[];fs=[];ids=[]
    for j in range(m):
        for i in range(n):
            a=x-w/2+i*w/n+.008
            b=y-d/2+j*d/m+.008
            h=len(vs)
            vs.extend([(a,b,z),(a+w/n-.016,b,z),(a+w/n-.016,b+d/m-.016,z),(a,b+d/m-.016,z)])
            fs.append((h,h+1,h+2,h+3))
            ids.append(rng.randrange(len(colors)))
    me=mesh('Tableta de barro',vs,fs,colors[0],p).data
    for c in colors[1:]:me.materials.append(mat(c))
    for f,i in zip(me.polygons,ids):f.material_index=i

def base():
    section('01 · Solar')
    p=root('Pedestal')
    for z,w,h,c,b in [(-.57,8.89,.26,ink,.12),(-.42,8.98,.12,gold,.05),(-.25,9.06,.29,oil if club else bark,.07),(-.095,9,.185,soil,.07)]:
        box(p,(0,0,z),(w,w+1.25,h),c,b)
    if garden:
        for i in range(31):
            x=sin(i*.72)*1.65
            y=-4.75+i*.287
            ball(p,(x,y,.005),(.41,.21,.034),rng.choice(['f5c988','fce0a9','ebb278']),2,(0,0,rng.uniform(-.4,.4)))
        for i in range(260):
            x=rng.uniform(-4.39,4.39);y=rng.uniform(-4.95,4.95)
            ball(p,(x,y,.006),(.088,.043,.009),rng.choice(['a9cc47','699b2d','99b53d']),1)
    else:
        grid(p,0,0,8.87,10.12,19,22,{'B':['c35337','cb6042','db6b48','b14d3a'],'C':['89a9a4','7d9b9b','99b2ac'],'D':['d98b54','e7a05f','efad72','d98850']}[code])
    # Acceso de frente y bordes de la parcela.
    for side in [-1,1]:
        x=side*4.38
        box(p,(x,0,.094),(.18,10.13,.2),trim,.045)
        box(p,(x,0,.194),(.19,10.13,.044),white)
        if garden or mix:
            for j in range(26):
                box(p,(x,-4.89+.385*j,.285),(.105,.27,.58+.10*cos(j)),white if garden else cedar,.025)
            box(p,(x,0,.377),(.132,10.08,.073),oak)
        box(p,(side*2.9,-4.985,.085),(3.07,.2,.18),trim,.04)
        box(p,(side*2.9,-4.985,.196),(3.08,.21,.055),gold)
        for y in [-4.9,4.78]:
            box(p,(x,y,.39),(.27,.27,.79),trim)
            box(p,(x,y,.815),(.32,.32,.08),white)
            ball(p,(x,y,.972),.148,warm)
    for i in range(3):
        box(p,(0,-5.13-.18*i,-.095-.158*i),(2.63+.08*i,.49,.17),oak if not club else jade,.039)
        box(p,(0,-5.378-.18*i,-.057-.158*i),(2.5+.08*i,.016,.035),white,.005)
    for i in range(9):
        box(p,((i-4)*.235,-4.7,.047),(.22,.42,.026),[red,lemon,jade,white][i%4],.006)

def tejo(x,y):
    section('02 · Tejo de Siloé')
    p=root('Cancha · mover aquí',x,y,.045)
    box(p,(0,0,.01),(2.24,5.64,.132),bark,.043)
    box(p,(0,0,.077),(2.03,5.52,.081),'eeae61',.022)
    for s in [-1,1]:
        for j in range(14):
            box(p,(1.066*s,(j-6.5)*.398,.136),(.135,.386,.128),[cedar,terracotta,oak][j%3] if not club else [gold,oil][j%2])
        box(p,(.969*s,0,.119),(.032,5.45,.008),white,0)
    for j in range(74):
        ball(p,(rng.uniform(-.92,.92),rng.uniform(-2.64,2.63),.118),(.027,.019,.003),rng.choice(['d38848','ffd887']),1)
    box(p,(0,-1.98,.122),(1.94,.06,.01),white,0)
    for i in range(5):star(p,((i-2)*.29,-2.47,.128),.091,white,None)
    with bpy.data.libraries.load(str(here.parent/'caja-tejo/C-Hibrida.blend'),link=False) as (a,b):
        b.collections=[n for n in a.collections if n[:2] in ('01','02','03','04')]
    for col in b.collections:group.children.link(col)
    caja=bpy.data.objects['Caja de tejo']
    caja.parent=p
    caja.location=(0,1.81,.12)
    caja.scale=(1.32,)*3
    disk=bpy.data.objects['Tejo · mover desde aquí']
    disk.parent=p
    disk.location=(0,-1.68,.131)
    disk.scale=(1.95,)*3
    label(p,'TEJO',(0,-.202,.13),1.252,white,.316,(0,0,0))

def sapo(x,y,a=0):
    section('03 · Sapo')
    p=root('Sapo · mover aquí',x,y,.046,a,1.12)
    for s in [-1,1]:
        for t in [-1,1]:
            box(p,(s*.615,t*.45,.418),(.139,.145,.83),wood)
            box(p,(s*.615,t*.45,.08),(.165,.16,.16),gold)
    box(p,(0,0,.73),(1.398,1.09,.67),oil,.04)
    for i in range(3):
        box(p,(0,-.565,.51+i*.195),(1.337,.07,.173),jade if i%2 else trim)
        for j in range(5):
            box(p,((j-2)*.266,-.607,.503+i*.195),(.215,.027,.106),ink,.012)
            box(p,((j-2)*.266,-.629,.472+i*.195),(.151,.032,.015),gold,.004)
    box(p,(0,0,1.06),(1.52,1.24,.1),oak,.032)
    for s in [-1,1]:box(p,(s*.734,0,1.135),(.075,1.2,.126),red)
    for j in range(3):
        for i in range(-2,3):
            if i==0 and j>0:continue
            a,b=i*.279,-.388+j*.353
            cyl(p,(a,b,1.112),.105,.013,gold)
            cyl(p,(a,b,1.12),.081,.013,black)
    box(p,(0,.574,1.48),(1.51,.102,.89),red,.055)
    box(p,(0,.515,1.67),(1.409,.026,.39),wine,.025)
    label(p,'SAPO',(0,.472,1.68),1.069,lemon,.327)
    for s in [-1,1]:star(p,(s*.579,.465,1.68),.083,white)
    # Figura de bronce con boca hueca, ojos saltones y patas flexionadas.
    ball(p,(0,.084,1.29),(.314,.273,.217),gold)
    ball(p,(0,-.065,1.375),(.291,.198,.154),lemon)
    ball(p,(0,-.18,1.374),(.227,.127,.09),ink)
    ball(p,(0,-.176,1.298),(.245,.135,.035),gold)
    for s in [-1,1]:
        ball(p,(s*.165,-.078,1.535),.097,gold)
        ball(p,(s*.165,-.151,1.576),.052,ink)
        ball(p,(s*.283,.14,1.213),(.1,.164,.12),gold)
        rod(p,(s*.195,-.01,1.34),(s*.238,-.204,1.145),.042,gold)
        for j in [-1,0,1]:rod(p,(s*.238,-.204,1.145),(s*.238+j*.068,-.291,1.142),.021,lemon)
    for i in range(3):
        cyl(p,(-.49,-.473,1.14+i*.023),.092,.02,white,m=20)
    cyl(p,(-.49,-.473,1.198),.05,.008,cedar,m=20)

def pool(x,y,a=0):
    section('04 · Billar')
    p=root('Billar · mover aquí',x,y,.044,a)
    for s in [-1,1]:
        for t in [-1,1]:
            cyl(p,(1.18*s,.515*t,.406),.139,.812,wood)
            for z in [.08,.54]:cyl(p,(1.18*s,.515*t,z),.157,.073,gold)
    box(p,(0,0,.77),(3.16,1.8,.33),bark,.105)
    box(p,(0,0,.916),(3.24,1.87,.131),oak,.063)
    box(p,(0,0,.986),(3.02,1.65,.052),'09965e',.028)
    for s in [-1,1]:
        box(p,(s*1.536,0,1.044),(.166,1.656,.134),wood,.031)
        box(p,(0,s*.853,1.044),(3.162,.147,.134),wood,.03)
        for k in [-1,0,1]:
            cyl(p,(k*1.444,s*.785,1.114),.102,.029,gold)
            cyl(p,(k*1.444,s*.785,1.131),.085,.02,ink)
        for i in range(8):cyl(p,((i-3.5)*.36,s*.864,1.113),.017,.009,white)
    for j in range(4):
        for i in range(j+1):
            ball(p,(.37+j*.13,.146*(i-j*.5),1.081),.072,[gold,red,white,indigo,tangerine,ink,sky,white,lemon,red][i+(j*(j+1))//2])
    ball(p,(-.775,-.021,1.081),.072,white)
    rod(p,(-1.32,.275,1.06),(.59,.672,1.06),.023,white)
    rod(p,(-1.32,.275,1.06),(-.78,.389,1.06),.033,gold)

def silla(p,x,y,a,c=white):
    q=obj('Silla plástica',None,(x,y,0),p,(0,0,a))
    box(q,(0,0,.479),(.57,.57,.087),c,.042)
    for s in [-1,1]:
        for t in [-1,1]:rod(q,(s*.264,t*.256,.01),(s*.206,t*.21,.46),.044,c)
        rod(q,(s*.254,-.2,.47),(s*.254,-.18,.678),.026,c)
        box(q,(s*.248,.008,.695),(.066,.506,.063),c)
    for k in range(-2,3):rod(q,(k*.119,.233,.503),(k*.119,.295,.938),.042,c)
    box(q,(0,.298,.957),(.59,.076,.16),c,.03)

def domino(x,y,a=0):
    section('05 · El dominó')
    p=root('Partida de dominó',x,y,.04,a)
    for s in [-1,1]:
        for t in [-1,1]:rod(p,(s*.52,t*.52,.02),(s*.435,t*.435,.835),.058,white)
        silla(p,s*.963,0,-pi/2*s)
    if garden:silla(p,0,.93,0)
    box(p,(0,0,.824),(1.32,1.32,.145),white,.067)
    box(p,(0,0,.898),(1.214,1.214,.019),jade if not barrio else red,.009)
    for i,(x,y,a) in enumerate([(-.39,0,0),(-.17,0,0),(.01,0,pi/2),(.185,0,0),(.337,.071,pi/2),(.34,.296,pi/2)]):
        q=obj('Ficha',None,(x,y,.928),p,(0,0,a))
        box(q,(0,0,0),(.211,.107,.045),white,.01)
        box(q,(0,0,.024),(.009,.098,.006),ink,0)
        for k in [-1,1]:
            for j in range(1+(i+k)%3):cyl(q,(k*.064-.021+j*.021,-.021+.022*j,.026),.01,.007,ink,m=6)
    for i in range(5):box(p,((i-2)*.147,-.445,.973),(.114,.064,.168),lemon)
    for s in [-1,1]:
        cyl(p,(s*.489,.448,.997),.075,.174,sky if s==1 else gold)

def pot(p,x,y,z=0,s=1,flower=True):
    q=obj('Matera',None,(x,y,z+.018),p)
    q.scale=(s,)*3
    cyl(q,(0,0,.177),.199,.354,terracotta)
    cyl(q,(0,0,.324),.228,.102,oak)
    cyl(q,(0,0,.381),.19,.027,wood)
    for j in range(9):
        a=j*2.4
        ball(q,(.169*cos(a),.169*sin(a),.57),(.105,.066,rng.uniform(.22,.396)),leaves[j%5],1,(0,.84 if j%3 else .38,a))
    if flower:
        for j in range(5):
            a=j*2.4
            ball(q,(.16*cos(a),.136*sin(a),.762+.056*(j%3)),.104,rose if j%2 else red,1)
            ball(q,(.16*cos(a),.136*sin(a)-.068,.802+.056*(j%3)),.043,gold,1)

def mango(x,y,s=1):
    p=root('Mango de la abuela',x,y,0,s=s)
    rod(p,(0,0,0),(-.175,0,1.58),.226,bark)
    rod(p,(-.175,0,1.52),(.136,0,2.65),.177,wood)
    for j in range(8):
        a=j*2.4
        v=V((.835*cos(a),.766*sin(a),2.435+.33*(j%3)))
        rod(p,(-.14,0,1.325),v,.103,wood)
        ball(p,v,(.844,.74,.69),leaves[j%3],2)
        ball(p,v+V((.169*cos(a),.183*sin(a),.285)),(.678,.555,.582),leaves[1+j%3])
        for k in range(3):
            ball(p,v+V((-.18+.15*k,-.665,-.376+.115*(k%2))),(.099,.104,.148),[gold,tangerine,lemon][k])
    ball(p,(0,0,3.43),(1,.89,.821),leaves[2])
    ball(p,(-.22,-.27,3.875),(.63,.542,.475),leaves[3])

def palm(x,y,h):
    p=root('Palma',x,y)
    for i in range(11):
        cyl(p,(0,0,h*(i+.5)/11),.147-.004*i,h/11+.005,[oak,cedar][i%2],m=9,b=.016)
    for i in range(12):
        q=obj('Palma · hoja',None,(0,0,h),p,(0,-.23*(i%3),i*2.4))
        vs=[(0,0,0),(.49,-.236,.277),(.49,0,.388),(.49,.236,.277),(.91,-.158,.112),(.91,0,.244),(.91,.158,.112),(1.247,0,-.287)]
        mesh('Hoja',vs,[(0,1,2),(0,2,3),(1,4,5,2),(2,5,6,3),(4,7,5),(5,7,6)],leaves[(i+1)%5],q)
    for s in [-1,1]:ball(p,(s*.127,-.105,h-.13),.148,oak)

def perro(x,y,a=0):
    p=root('Firulais',x,y,.04,a,1.2)
    ball(p,(-.124,.175,.278),(.263,.349,.277),oak)
    for i in [-1,1]:
        ball(p,(i*.156,-.065,.104),(.104,.165,.102),white)
        ball(p,(i*.156,0,.264),(.077,.082,.18),oak)
    cyl(p,(0,-.034,.472),.197,.094,red)
    ball(p,(0,-.03,.688),(.297,.26,.253),oak,3)
    ball(p,(0,-.245,.634),(.161,.137,.118),white)
    ball(p,(0,-.367,.687),(.077,.044,.048),ink)
    for i in [-1,1]:
        ball(p,(i*.12,-.263,.77),.039,ink)
        ball(p,(i*.277,-.08,.694),(.092,.106,.193),bark,2,(.1,-i*.32,0))
    rod(p,(-.12,.36,.183),(-.486,.456,.292),.062,oak)
    rod(p,(-.486,.456,.292),(-.572,.45,.464),.049,white)

def rocola(x,y,a=0):
    p=root('Rocola',x,y,.04,a)
    box(p,(0,0,.734),(1.076,.683,1.45),wine,.112)
    cyl(p,(0,0,1.319),.539,.66,wine,front,32)
    for r,c in [(.465,warm),(.395,red),(.342,('45ffed',2)),(.276,oil)]:
        cyl(p,(0,-.405+r*.12,1.303),r,.062,c,front,32)
    for i in range(7):
        a=i*pi/6
        rod(p,(0,-.42,1.3),(.256*cos(a),-.42,1.3+.256*sin(a)),.017,gold)
    for s in [-1,1]:
        box(p,(s*.443,-.363,.768),(.086,.091,1.169),warm,.035)
        box(p,(s*.334,-.363,.768),(.046,.082,1.169),mint,.019)
    box(p,(0,-.39,.637),(.563,.084,.824),ink)
    for i in range(7):box(p,(0,-.45,.389+.084*i),(.452,.033,.036),oak)
    box(p,(0,-.425,1.134),(.752,.113,.258),lemon)
    label(p,'SALSA',(0,-.501,1.134),.655,red,.165)
    point(p,(0,-.611,1.14),17,(1,.153,.031))

def marquee(p,title,y,z,w):
    box(p,(0,y,z),(w,.258,.953),ink,.103)
    box(p,(0,y-.137,z),(w-.09,.077,.884),gold,.035)
    box(p,(0,y-.196,z),(w-.205,.067,.767),red if barrio else oil,.028)
    label(p,title,(0,y-.258,z),w-1.18,('ffebaf',1) if barrio else white,.642)
    for s in [-1,1]:
        star(p,(s*(w/2-.37),y-.246,z),.183,lemon)
        for i in range(15):ball(p,((w-.206)*(i/14-.5),y-.178,z+s*.413),.034,light)

def casa(x,y,w,shop=False):
    p=root('Tienda' if shop else 'Casa de la abuela',x,y,.015)
    c=(jade if barrio else '04a7a0') if shop else 'ffb72d'
    box(p,(0,.025,1.33),(w,2.17,2.66),c,.058)
    box(p,(0,-1.061,.274),(w,.096,.544),trim)
    if not shop:
        for sx in [-1.79,0,1.79]:
            door=sx==0
            z=1 if door else 1.367
            box(p,(sx,-1.125,z),(1.383,.127,2.09 if door else 1.317),white,.039)
            box(p,(sx,-1.205,z),(1.161,.084,1.94 if door else 1.132),oil)
            for i in range(4):
                if door:box(p,(sx+(i-1.5)*.251,-1.254,z),(.233,.054,1.81),jade)
                else:
                    box(p,(sx+(i-1.5)*.257,-1.249,z),(.216,.05,.908),warm)
                    box(p,(sx,-1.29,z),(1.17,.07,.064),trim)
            if door:
                ball(p,(sx+.372,-1.316,.97),.063,gold)
                box(p,(sx,-1.39,.075),(1.51,.55,.148),terracotta)
            else:
                box(p,(sx,-1.37,.825),(1.32,.32,.311),cedar)
                for j in range(5):
                    ball(p,(sx+(j-2)*.24,-1.39,1.065),.166,leaves[j%3],1)
                    ball(p,(sx+(j-2)*.245,-1.507,1.15),.104,rose,2)
        label(p,'DOÑA LUZ',(0,-1.206,2.262),1.72,oil,.207)
    else:
        box(p,(0,-1.085,1.421),(w-.519,.092,1.64),black)
        for j in range(2):
            box(p,(0,-1.251,.989+.495*j),(w-.63,.31,.072),oak)
            for i in range(int((w-.802)/.256)):
                xx=-w/2+.517+i*.256
                tone=[red,jade,tangerine,gold,sky][(i+j*2)%5]
                z=1.193+j*.49
                cyl(p,(xx,-1.24,z),.076,.254,tone,m=9)
                cyl(p,(xx,-1.24,z),.078,.111,white,m=9)
                cyl(p,(xx,-1.24,z+.186),.034,.12,tone,m=9)
        box(p,(0,-1.41,.489),(w-.42,.748,.977),trim,.046)
        for j in range(int((w-.557)/.208)):
            box(p,(-w/2+.396+j*.208,-1.79,.456),(.189,.053,.838),jade)
        box(p,(0,-1.488,.979),(w-.312,.856,.127),oak,.035)
        for j in range(4 if barrio else 3):
            xx=(j-(1.5 if barrio else 1))*1.01
            if j in (1,2) or mix:continue
            cyl(p,(xx,-2.236,.33),.067,.617,oil)
            cyl(p,(xx,-2.236,.083),.2,.117,ink)
            cyl(p,(xx,-2.236,.69),.257,.156,red,m=20,b=.035)
        for s in [-1,1]:
            box(p,(s*(w/2-.201),-1.719,1.57),(.106,.125,1.516),white)
            point(p,(s*w*.238,-1.657,1.72),32)
        for i in range(15):
            a=(w+.26)/15
            xx=(i-7)*a
            tone=(red if barrio else tangerine) if i%2==0 else white
            box(p,(xx,-1.368,2.385),(a+.003,.955,.069),tone,.015,(.268,0,0))
            box(p,(xx,-1.833,2.166),(a,.054,.212),tone,.024)
        marquee(p,'LA ESQUINA' if barrio else 'MI PATIO',-1.209,2.916,w*.889)
    if barrio:
        box(p,(0,.023,2.677),(w+.29,2.448,.192),wine,.076)
        box(p,(0,.075,2.862),(w+.143,2.226,.169),oil,.05)
        box(p,(0,.077,2.959),(w+.17,2.237,.049),red)
        for j in range(6):box(p,(0,-.861+j*.378,2.993),(w-.91,.178,.042),wine)
        for s in [-1,1]:
            for i in range(3):
                box(p,(s*(w/2-.241),-.3,2.888+i*.184),(.398,1.519-i*.227,.146),gold if i==1 else red)
        for k in range(3):
            box(p,(0,-.339,3.131+k*.15),(3.82-.56*k,.338,.145),[red,warm,wine][k])
        for dy,r,tone in [(-.566,.631,wine),(-.679,.565,warm),(-.727,.505,red)]:
            cyl(p,(0,dy,3.444),r,.111,tone,front,36)
        star(p,(0,-.81,3.476),.433,light)
        return
    # Cumbrera y dos faldones, con canales de barro.
    for s in [-1,1]:
        box(p,(0,s*.689,2.944),(w+.396,1.531,.123),terracotta,.037,(-s*.377,0,0))
        for i in range(int((w+.359)/.195)):
            xx=-w/2-.09+i*.195
            rod(p,(xx,0,3.296),(xx,s*1.409,2.741),.097,[terracotta,'ed6a35','d94e21','ec7846'][i%4])
    rod(p,(-w/2-.237,0,3.33),(w/2+.237,0,3.33),.135,cedar)
    for s in [-1,1]:
        box(p,(s*(w/2-.08),-1.168,1.256),(.146,.163,2.51),white)
        pot(p,s*(w/2-.014),-1.909,0,1.07)

def trophy(p,x,y,z,s=1):
    q=obj('Copa',None,(x,y,z),p)
    q.scale=(s,)*3
    cyl(q,(0,0,.071),.269,.153,ink)
    cyl(q,(0,0,.185),.209,.09,gold)
    cyl(q,(0,0,.35),.077,.43,oak)
    ball(q,(0,0,.631),(.338,.332,.33),gold)
    cyl(q,(0,0,.797),.346,.33,gold)
    cyl(q,(0,0,.963),.375,.069,lemon)
    cyl(q,(0,0,1),.283,.009,oak)
    for s in [-1,1]:
        for j in range(8):
            def pt(a):return (s*(.311+.203*sin(a)),0,.717+.191*cos(a))
            rod(q,pt(j*pi/8),pt((j+1)*pi/8),.035,lemon)

def jardin(x,y,w,d):
    p=root('Jardín',x,y,.021)
    box(p,(0,0,-.027),(w,d,.081),'83b83c',.036)
    for i in range(24):
        xx=rng.uniform(-.46,.46)*w
        yy=rng.uniform(-.46,.46)*d
        ball(p,(xx,yy,.018),(.069,.035,.006),rng.choice(leaves[1:4]),1)

def flores(x,y,largo,n=6):
    p=root('Veraneras',x,y,.02)
    for i in range(n):
        xx=largo*(i/(n-1)-.5)
        z=.186+rng.random()*.112
        ball(p,(xx,0,z*.66),(.295,.236,z),leaves[i%3])
        ball(p,(xx+.058,-.076,z+.105),(.148,.134,.126),leaves[3],1)
        for j in [-1,1]:
            ball(p,(xx+.11*j,-.151,z+.08+.061*j),.087,[rose,lemon,tangerine][(i+j)%3],2)
            ball(p,(xx+.11*j,-.21,z+.125+.061*j),.032,white)

def tapete(x,y,w,d,c,edge):
    p=root('Isla',x,y,.02)
    box(p,(0,0,.001),(w,d,.013),c,.005)
    for s in [-1,1]:
        box(p,(s*(w/2-.08),0,.009),(.031,d-.137,.006),edge,0)
        box(p,(0,s*(d/2-.073),.009),(w-.137,.036,.006),edge,0)

def estadio():
    p=root('Sede del club',0,3.585)
    for j in range(3):
        box(p,(0,j*.671-.312,.235+j*.25),(8.273,.708,.446+j*.5),oil,.04)
        box(p,(0,j*.671-.312,.47+j*.5),(8.344,.747,.097),white)
        for i in range(11):
            if i in (4,5,6):continue
            x=(i-5)*.716
            c=[jade,sky,lemon][(i//2+j)%3]
            box(p,(x,j*.671-.402,.576+j*.5),(.603,.451,.136),c,.049)
            box(p,(x,j*.671-.143,.763+j*.5),(.62,.121,.476),c,.052,(-.169,0,0))
    box(p,(0,.092,1.116),(2.31,2.53,2.226),oil,.053)
    box(p,(0,.092,2.206),(2.596,2.551,.133),gold)
    trophy(p,0,-.46,2.285,1.27)
    for i in range(3):
        box(p,(0,-1.252,1.665-.516*i),(2.182,.131,.417),jade)
        for s in [-1,1]:star(p,(s*.889,-1.335,1.665-.516*i),.124,lemon)
        label(p,['CLUB','DEL','BARRIO'][i],(0,-1.348,1.665-.516*i),1.42,white,.329)
    for s in [-1,1]:
        box(p,(s*2.766,.552,3.106),(2.986,1.955,.247),oil,.059,(.085,0,0))
        box(p,(s*2.766,-.445,3.096),(3.028,.072,.298),gold)
        for i in range(3):
            star(p,(s*2.77+(i-1)*.487,-.496,3.122),.119,ink)
        for i in range(5):
            box(p,(s*2.77+(i-2)*.581,.509,3.264),(.56,1.965,.092),[mint,jade][i%2],.023,(.085,0,0))
        for x in [1.411,4.06]:
            box(p,(s*x,1.242,1.876),(.164,.152,2.408),trim)
        rod(p,(s*1.239,1.208,1),(s*1.239,1.208,4.411),.045,white)
        for j in range(3):
            box(p,(s*1.812,1.206,4.287-.181*j),(1.147,.06,.18),[gold,indigo,red][j])
        rod(p,(s*3.958,-.28,.1),(s*3.958,-.28,3.659),.049,oil)
        for j in range(4):
            box(p,(s*3.893+(j-1.5)*.202,-.293,3.655),(.197,.162,.345),ink)
            ball(p,(s*3.893+(j-1.5)*.202,-.397,3.693),.091,light)
    q=root('Reserva · ampliación',-2.48,-3.716,.035)
    box(q,(0,0,.035),(2.922,1.852,.074),oil,.036)
    for s in [-1,1]:
        for i in range(7):box(q,((i-3)*.36,s*.76,.083),(.233,.037,.014),mint,0)
        for i in range(4):box(q,(s*1.281,(i-1.5)*.364,.083),(.039,.228,.014),mint,0)
    cyl(q,(0,0,.102),.534,.046,jade,m=32)
    for a in [0,pi/2]:box(q,(0,0,.14),(.607,.153,.059),lemon,.012,(0,0,a))


def guirnalda(a,b,n,caida=.4,flags=True):
    a,b=V(a),V(b)
    def pt(t):return a.lerp(b,t)-Z*caida*4*t*(1-t)
    for i in range(n):
        p,q=pt(i/n),pt((i+1)/n)
        rod(None,p,q,.016,ink,6)
        v=pt((i+.5)/n)
        if i%2 and flags:
            mesh('Banderín',[p.lerp(q,.066),p.lerp(q,.934),v-Z*.369],[(0,1,2)],[gold,sky,red,white,mint][(i//2)%5])
        else:
            rod(None,v,v-Z*.082,.042,ink)
            ball(None,v-Z*.142,(.078,.078,.099),light)
            if i%4==0:point(None,v-Z*.274,15 if barrio else 5)

def luces():
    section('08 · Verbena')
    if mix:
        guirnalda((-3.252,2.13,2.797),(-1.332,2.147,2.678),7,.094)
    for s in [-1,1]:
        pos=(4.31*s,-3.871,2.456)
        rod(None,pos,(4.31*s,-3.871,0),.062,wood)
        ball(None,pos,.105,gold)
        guirnalda((s*4.19,2.79,3.267),pos,14,.232)
        rod(None,(s*4.19,2.79,3.338),(s*4.19,2.79,0),.069,wood)
    if garden:guirnalda((-4.19,2.79,3.267),(4.19,2.79,3.267),19,.538,True)
    if barrio:guirnalda((-4.19,2.79,3.24),(4.129,2.79,3.26),23,.73,True)

def personas():
    section('09 · Personajes de Siloé')
    # Orientadas a la cámara, como láminas de la grada. Sin redibujar ojos ni siluetas.
    for id,x,y,flip in reparto:
        nombre={0:'Don Efra',1:'La Caleña',6:'Nina',7:'Lucho',8:'El Coste',9:'El Tureño',10:'Javier'}[id]
        im=bpy.data.images.load(str(rec/('Pareja.png' if id<2 else 'Verbena/cuerpo%d.png'%id)),check_existing=True)
        if not im.packed_file:im.pack()
        u,v=[(.086,.48),(.519,.919)][id] if id<2 else (0,1)
        h=1.914 if id<2 else 2.045
        w=(v-u)*im.size[0]/im.size[1]*h/2
        if flip:u,v=v,u
        m=bpy.data.materials.new(nombre)
        if not m.node_tree:m.use_nodes=True
        tree=m.node_tree
        tree.nodes.clear()
        new=lambda n:tree.nodes.new('ShaderNode'+n)
        tex=new('TexImage');tex.image=im
        em=new('Emission');em.inputs[1].default_value=1.08
        mixshader=new('MixShader')
        for first,second in [(tex.outputs[0],em.inputs[0]),(tex.outputs[1],mixshader.inputs[0]),(new('BsdfTransparent').outputs[0],mixshader.inputs[1]),(em.outputs[0],mixshader.inputs[2]),(mixshader.outputs[0],new('OutputMaterial').inputs[0])]:
            tree.links.new(first,second)
        for node in tree.nodes:node.location=(160*(list(tree.nodes).index(node)-2),100 if node==em else 0)
        o=mesh(nombre,[(-w,0,0),(w,0,0),(w,h,0),(-w,h,0)],[(0,1,2,3)],m,None,(x,y,.052),sc.camera.rotation_euler)
        uv=o.data.uv_layers.new()
        for i,pair in enumerate([(u,0),(v,0),(v,1),(u,1)]):uv.data[i].uv=pair
        o.visible_shadow=False
        ball(None,(x,y,.031),(w*.908,.19,.018),'543034',2,(0,0,.236))

def cam(name,pos,at,span):
    data=bpy.data.cameras.new(name)
    data.type='ORTHO'
    data.ortho_scale=span
    return obj(name,data,pos,rot=(V(at)-V(pos)).to_track_quat('-Z','Y').to_euler())

def area(pos,col,e,size):
    lamp=bpy.data.lights.new('Caja de luz','AREA')
    lamp.color=col
    lamp.energy=e
    lamp.shape='DISK'
    lamp.size=size
    obj('Caja de luz',lamp,pos,rot=(-V(pos)).to_track_quat('-Z','Y').to_euler())

def estudio():
    section('10 · Cámara y ambiente')
    sc.world=bpy.data.worlds.new('Ambiente')
    sc.world.color=(.38,.35,.51) if not barrio else (.084,.068,.224)
    sc.camera=cam('Mi Patio · vista general',(4.25,-19,18.4),(0,0,1.02),14.43)
    box(None,(0,0,-.831),(140,140,.234),'211934',0)
    area((-5,-6,11),(1,.764,.491),1210 if not barrio else 197,5.4)
    area((7,-3,7),(.44,.68,1),935 if not barrio else 362,6.2)
    area((0,6,9),(1,.52,.232) if not club else (.38,.85,1),1422 if not barrio else 476,4)
    if barrio:
        point(None,(-3,0,3.5),229,(1,.16,.04),1.5)
        point(None,(3,-1,3.76),362,(.08,.3,1),1.5)
        point(None,(-1.68,-3.21,3.18),134,(1,.611,.26),1.127)
        point(None,(1,.519,2.7),98,(1,.78,.411),1.072)
        point(None,(0,4.71,3.6),188,(1,.056,.077),2)
        point(None,(4.711,1.092,1.64),192,(.014,.337,1),1.19)
    sc.render.engine='CYCLES'
    sc.cycles.device='CPU'
    sc.cycles.use_denoising=True
    sc.cycles.max_bounces=3
    sc.cycles.diffuse_bounces=2
    sc.cycles.samples=5 if args.boceto else 24
    sc.render.resolution_x=1200
    sc.render.resolution_y=1410
    sc.render.resolution_percentage=42 if args.boceto else 100
    sc.render.image_settings.file_format='PNG'
    sc.render.image_settings.color_mode='RGB'
    sc.view_settings.view_transform='AgX'
    sc.view_settings.look='AgX - Medium High Contrast'
    sc.view_settings.exposure=-.08
    sc.render.filepath='//'+names[code]+'.png'
    for screen in bpy.data.screens:
        for editor in screen.areas:
            if editor.type=='VIEW_3D':
                v=editor.spaces.active
                v.region_3d.view_perspective='CAMERA'
                v.camera=sc.camera
                v.overlay.show_overlays=False
                v.shading.color_type='MATERIAL'

def ensamblar():
    global sc,rng,shapes,mats,font,trim,soil,garden,barrio,club,mix,reparto
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.preferences.filepaths.save_version=0
    sc=bpy.context.scene
    sc.name=names[code]
    font=bpy.data.fonts.load(str(rec/'Bungee.ttf'))
    font.pack()
    rng=random.Random(7423)
    shapes={};mats={}
    garden,barrio,club,mix=[code==k for k in 'ABCD']
    trim={'A':jade,'B':wine,'C':oil,'D':oil}[code]
    soil={'A':'84b53d','B':wood,'C':oil,'D':cedar}[code]
    base()
    if garden:
        tejo(-2.237,-1.154)
        sapo(2.343,1.006,-.15)
        domino(2.371,-2.917,-.22)
        section('06 · Corredor y jardín')
        casa(-.714,3.752,5.92)
        mango(3.214,3.334)
        mango(-3.848,.069,.582)
        flores(2.905,-4.539,2.032,9)
        flores(-2.719,-4.524,1.663)
        flores(3.52,2.396,1.04)
        flores(-3.677,1.766,.736,4)
        perro(-.173,-3.526,.39)
        reparto=[(0,-.353,1.227,False),(1,3.23,-1.084,True),(6,-.45,-1.805,True)]
    elif barrio:
        tejo(1.099,-1.426)
        sapo(-2.21,.52,.159)
        pool(-2.243,-3.619,.027)
        domino(3.221,-2.008,-pi/2)
        section('06 · Estadero')
        casa(-.704,3.816,5.795,True)
        rocola(3.044,3.234,-.25)
        for s in [-1,1]:
            for j in range(12):
                box(None,(4.365*s,4.586-.682*j,.367),(.101,.651,.52),indigo if j%2 else jade)
                box(None,(4.365*s,4.586-.682*j,.658),(.131,.681,.054),warm)
        tapete(-2.184,-3.578,3.733,2.37,oil,lemon)
        flores(3.167,-4.611,1.436)
        palm(-3.871,3.134,3.57)
        reparto=[(8,3.052,.487,False),(1,-.625,-1.409,True),(7,-3.511,-.951,True),(6,-.518,.527,True)]
    elif club:
        tejo(-1.958,.267)
        sapo(1.882,1.137,-.092)
        pool(2.218,-3.334)
        section('06 · Palco')
        estadio()
        tapete(2.184,-3.341,3.772,2.38,oil,gold)
        tapete(1.873,.966,2.681,2.952,jade,white)
        for i in range(3):
            star(None,(1.898+i*.309,-.217,.054),.119,lemon,None)
        palm(-3.87,1.201,3.04)
        palm(3.811,1.807,3.31)
        reparto=[(0,-3.527,-.635,False),(9,-.111,-1.443,True),(10,3.567,-.499,False)]
    else:
        tejo(-1.23,-1.364)
        sapo(2.283,.661,-.128)
        pool(2.303,-3.661,-.014)
        domino(-3.294,-1.79,pi/2)
        section('06 · Casa y tienda')
        casa(.407,3.775,4.726,True)
        mango(-3.192,3.245,1.057)
        rocola(3.479,3.092,-.292)
        jardin(-3.188,3.326,2.311,3.146)
        jardin(-3.315,-4.129,2.108,1.593)
        section("04b · Base del billar")
        tapete(2.303,-3.61,3.623,2.279,oil,gold)
        section("06b · Acceso")
        tapete(2.283,.622,2.316,2.494,jade,lemon)
        for i in range(3):star(None,(2.015+.277*i,-.339,.06),.099,gold,None)
        for i in range(3):
            ball(None,(-3.342+i*.287,1.154,.034),(.19,.154,.021),white)
        flores(-3.285,1.796,1.526)
        flores(-3.21,-4.699,1.62)
        perro(-2.917,-3.68,.369)
        reparto=[(0,-3.182,.477,False),(1,.354,-1.274,False),(6,3.437,-1.104,False),(8,.518,.786,False)]
    section('07 · Materas')
    for x,y,s in [(-3.694,-4.446,1.28),(3.932,-4.503,1.184),(-3.951,1.618,1),(3.885,.787,1.02),(-1.719,-4.631,.68),(1.728,-4.591,.719)]:
        if not club or y<0:pot(None,x,y,0,s)
    luces()
    estudio()
    personas()
    if mix:
        # Las dos escenas enlazan los mismos muebles, cámara, personajes y materiales.
        completa=sc
        sc=completa.copy()
        sc.name="D · 01 · Primeros juegos"
        sc.use_fake_user=True
        completa.name="D · 02 · Patio completo"
        for col in list(sc.collection.children):
            if col.name.startswith(('04 ·','04b ·','05 ·')):sc.collection.children.unlink(col)
        section('04 · Espacio para crecer')
        jardin(2.3,-3.57,3.6,2.203)
        q=root('Parcela disponible',2.3,-3.57,.05)
        for lado in [-1,1]:
            for i in range(9):box(q,((i-4)*.37,lado*.976,.008),(.218,.042,.012),white,0)
            for i in range(5):box(q,(lado*1.631,(i-2)*.37,.008),(.046,.22,.012),white,0)
        cyl(q,(0,0,.066),.558,.091,oil,m=32,b=.032)
        for a in [0,pi/2]:box(q,(0,0,.122),(.59,.146,.04),lemon,.011,(0,0,a))
        banquito=root('El descanso',-3.413,-1.838,.056)
        for i in [-1,1]:silla(banquito,-.058,i*.628,pi/2+i*.22,white)
        pot(banquito,.29,.05,0,.827)
        sc.render.filepath='//D-Inicio.png'
        inicial=sc
        sc=completa
    print('PATIO',code,len(sc.objects),'objetos',flush=True)
    if not args.boceto:
        bpy.ops.wm.save_as_mainfile(filepath=str(here/(names[code]+'.blend')),compress=True)
    if not args.guardar:
        sc.render.filepath=str((work if args.boceto else here)/(names[code]+'.png'))
        bpy.ops.render.render(write_still=True)
        if mix:
            inicial.render.filepath=str((work if args.boceto else here)/"D-Inicio.png")
            bpy.ops.render.render(write_still=True,scene=inicial.name)

if __name__=='__main__':
    for code in args.patios:ensamblar()
