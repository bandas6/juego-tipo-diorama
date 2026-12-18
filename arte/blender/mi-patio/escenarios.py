"""Escenarios de la copa. Se llama desde exportar.py -- --copa [--alameda | --doble]."""
import bpy, random
from math import sin, cos, pi, radians, atan
from mathutils import Vector
import crear as patio
from crear import (box, ball, cyl, rod, mesh, label, star, section, root, obj, pot,
                   grid, ink, wine, gold, jade, mint, red, oak, white, lemon, wood,
                   cedar, oil, rose, black, warm, light, front, leaves)

def cielo(zona,h,gira=None):
    # El degradado queda interpolado entre vértices, sin textura de fondo.
    bajo,alto=[((255,156,83),(73,41,112)),((255,220,134),(37,155,201)),
               ((218,91,133),(17,15,68))][zona]
    if gira:
        bajo,alto=[((255,224,135),(37,154,229)),((255,188,137),(52,55,140)),
                   ((255,176,66),(221,63,111))][zona]
    if gira=='Altagracia':bajo,alto=(255,237,147),(52,164,213)
    if gira=='Caldas':bajo,alto=(178,205,224),(70,67,126)
    if gira=='Salento':bajo,alto=(255,208,102),(78,181,224)
    t=max(0,min(1,(h-1.1)/7.5))
    return tuple(round(a*(1-t)+b*t) for a,b in zip(bajo,alto))

def cielo_y_lomas(zona):
    section('02 · Cielo y laderas')
    mesh('Cielo',[(-18,16,-4),(18,16,-4),(18,16,15),(-18,16,15)],
         [(0,1,2,3)],['be6170','75cfe0','493270'][zona])['tinta']=14
    for i in range(2):
        vs=[(-14,14-i,-4)]
        for j in range(35):
            x=j*.82-14
            vs.append((x,14-i,2.5-.54*i+.68*sin(1.2*i+x*.57)+rng.uniform(-.12,.13)))
        vs.append((14,14-i,-4))
        mesh('Farallones',vs,[tuple(range(len(vs)))],
             [('b55964','8f4659'),('459297','296674'),('58316c','37285f')][zona][i])
    if zona==2:
        for i in range(62):
            x,y,h=rng.uniform(-6,6),rng.uniform(9,12),rng.uniform(2.7,9.4)
            ball(None,(x,y,h),rng.uniform(.009,.035),light,1)
        for r,c in [(.64,'bf6b89'),(.53,'ed9377'),(.44,light)]:
            cyl(None,(1.48,10+r,3.506),r,.012,c,front,40)
    # Casitas escalonadas y torres al otro lado del valle.
    for fila in range(3):
        for i in range(-11,12):
            x=i*.59+rng.uniform(-.08,.08)
            y=10.8-fila*1.14
            altura=1.84+.31*sin(x*1.9)+rng.uniform(-.25,.43)-.31*fila
            if zona==0:altura+=max(0,x+.1)*.52
            if zona==2:altura+=rng.uniform(0,1.76) if fila==0 else rng.uniform(.1,.57)
            c=rng.choice(['a74437','af4e4b','f38955','d86143','f1aa59'] if zona==0
                         else ['313067','493567','212655','29234a','473363'])
            box(None,(x,y,altura/2),(.57,.64,altura),c,0)
            box(None,(x,y,altura),(.61,.69,.059),wine if zona==0 else '392852',0)
            for j in range(2 if zona==0 else 4):
                for k in range(2):
                    if rng.random()>.68:continue
                    z=altura-.19-j*.29
                    if z>.25:box(None,(x+k*.27-.133,y-.327,z),(.138,.02,.124),rng.choice([warm,light,'ff8547']),0)
    if zona==0:
        rod(None,(3.54,9.9,3.18),(3.54,9.9,4.56),.037,ink)
        star(None,(3.54,9.83,4.53),.46,light)

def mosaico(zona,tejo=False,canicas=False):
    section('01 · Piso y cenefas')
    oscuro,claro,medio=[('913e33','cf774b','c56140'),('826350','e4bb80','f2d298'),
                        ('44233d','924250','803943')][zona]
    if tejo:
        # El tejo conserva su arena, bordes y línea de tiro.
        for lado in [-1,1]:
            for i in range(10):
                y=.618-.37*i
                x=lado*1.11
                tinta=('962640','126462','2b3767')[zona]
                box(None,(x,y,.002),(.283,.352,.003),tinta,0)
                if zona==0:
                    star(None,(x,y,.005),.103,gold,None)
                elif zona==1:
                    box(None,(x,y,.005),(.151,.151,.002),lemon,0,(0,0,pi/4))
                    cyl(None,(x,y,.008),.056,.002,'f37227',m=8)
                else:
                    for j in range(4):
                        a=j*pi/2
                        cyl(None,(x+cos(a)*.068,y+sin(a)*.068,.005),.045,.002,'e59553',m=8)
                    cyl(None,(x,y,.007),.042,.002,white,m=8)
        return
    box(None,(0,-1.7,-.117),(11,12,.20),oscuro,0)
    grid(None,0,-1.7,11,12,22,24,[claro,medio,claro],-.009)
    borde,centro,detalle=[(wine,'9a3634',gold),('145c63','107b7c',lemon),('172552','30447a','e59553')][zona]
    # Alfombra junto al mueble y baldosas estampadas junto a la raya.
    for w,d,h,c in [(2.07,2.33,-.004,borde),(1.99,2.24,0,detalle),(1.94,2.18,.003,centro)]:
        box(None,(0,-.046,h),(w,d,.005),c,0)
    for i in range(-1,2):star(None,(i*.253,-.876,.009),.081,detalle,None)
    for lado in [-1,1]:
        for i in range(16):
            y=1.75-i*.5
            x=lado*1.25
            box(None,(x,y,-.005),(.48,.48,.006),borde,0)
            box(None,(x,y,0),(.283,.283,.003),centro if zona==0 else detalle,0,(0,0,pi/4))
            if zona==0:
                star(None,(x,y,.004),.145,detalle,None)
            elif zona==1:
                cyl(None,(x,y,.004),.094,.003,borde,m=8)
                cyl(None,(x,y,.007),.046,.002,'fd7232',m=8)
            else:
                for j in range(4):
                    a=j*pi/2
                    cyl(None,(x+cos(a)*.086,y+sin(a)*.086,.003),.061,.002,centro,m=8)
                cyl(None,(x,y,.006),.052,.002,white,m=8)
    # Sombras de apoyo de los cuatro vecinos. Unity ajusta los pies durante el zoom.
    for i,(x,y) in enumerate([(-3.182,.477),(.354,-1.274),(3.437,-1.104),(.518,.786)]):
        v=Vector((x-2.283,y-.661,0))/1.12
        a=.128
        o=ball(None,(v.x*cos(a)-v.y*sin(a),v.x*sin(a)+v.y*cos(a),.011),(.292,.139,.005),oscuro,2)
        o['tinta']=6+i
    if canicas:
        box(None,(0,-.046,.015),(2.09,2.35,.009),'515268',0)
        cyl(None,(0,.015,.024),.827,.009,white,m=56)['tinta']=10
        cyl(None,(0,.015,.035),.803,.009,'315259',m=56)['tinta']=10
        box(None,(0,-.94,.038),(1.69,.028,.01),lemon,0)['tinta']=10
        for i in range(7):
            a=i*pi/3
            r=.40 if i<6 else 0
            ball(None,(r*cos(a),r*sin(a),.099),.061,[red,lemon,white,jade,rose,'79bde6',gold][i])['tinta']=10
        return
    for x in [-.61,.61]:
        for y in [-.45,.45]:
            ball(None,(x,y,.008),(.192,.117,.003),borde,2)

def sarta(a,b,n,caida,fiesta=False):
    a,b=Vector(a),Vector(b)
    def punto(t):
        return a.lerp(b,t)-Vector((0,0,4*t*(1-t)*caida))
    for i in range(n):
        p,q=punto(i/n),punto((i+1)/n)
        rod(None,p,q,.014,ink,6)
        u=(p+q)/2
        if fiesta and i%2:
            mesh('Banderín',[p.lerp(q,.09),p.lerp(q,.91),u-Vector((0,0,.29))],
                 [(0,1,2)],[gold,rose,mint,white,red][i//2%5])
        else:
            rod(None,u,u-Vector((0,0,.079)),.03,ink)
            ball(None,u-Vector((0,0,.114)),(.06,.06,.073),light)

def aviso(texto,x,y,z,w,h,base,letra):
    box(None,(x,y,z),(w,.09,h),ink,.056)
    box(None,(x,y-.045,z),(w-.05,.05,h-.05),base,.04)
    t=label(None,texto,(x,y-.08,z),w-.15,letra,h*.616)
    t.data.size=min(t.data.size,(w-.23)/len(texto)/.48)
    for lado in [-1,1]:
        for k in [-1,1]:
            ball(None,(x+lado*(w/2-.085),y-.084,z+k*(h/2-.082)),.022,letra,1)

def tejado(x,y,z,w,rojo):
    box(None,(x,y,z),(w,.99,.087),wood,.012,(.29,0,0))
    n=int(w/.153)
    for i in range(n):
        xx=x-w/2+(i+.5)*w/n
        rod(None,(xx,y-.503,z-.125),(xx,y+.5,z+.176),.083,
            [rojo,'b94830',rojo,'fb8441'][i%4],8)

def siloe():
    section('03 · Estadero de la loma')
    # Tienda abierta a la izquierda, hueco a la derecha para la ladera.
    box(None,(-1.73,3.74,1.48),(4.53,.24,3.06),'ec8539',.036)
    box(None,(-1.73,3.57,1.35),(4.16,.14,2.18),oil)
    for i in range(3):
        z=.66+i*.51
        box(None,(-1.79,3.39,z),(4.02,.42,.078),oak)
        for j in range(16):
            if j in [2,11]:continue
            x=-3.57+j*.233
            c=[jade,red,'36a7ba','e6582d',gold][(i+j)%5]
            cyl(None,(x,3.33,z+.155),.071,.235,c,m=9)
            cyl(None,(x,3.33,z+.302),.034,.107,c,m=9)
            cyl(None,(x,3.33,z+.141),.073,.104,white,m=9)
            cyl(None,(x,3.33,z+.358),.044,.033,gold,m=9)
    for x in [-3.55,.35]:
        box(None,(x,2.97,1.48),(.15,.16,3.02),'a83134')
    box(None,(-1.63,2.85,.462),(3.94,.66,.94),jade,.047)
    box(None,(-1.63,2.85,.946),(4.09,.81,.107),oak,.04)
    for i in range(17):box(None,(-3.49+i*.229,2.497,.45),(.199,.05,.787),oil)
    for i in range(15):
        x=-3.719+i*.295
        c='f63b31' if i%2==0 else 'ffe8a1'
        box(None,(x,3.23,2.69),(.297,1.18,.074),c,0,(.37,0,0))
        box(None,(x,2.688,2.412),(.296,.054,.164),c,.027)
        cyl(None,(x,2.685,2.333),.147,.056,c,front,12)
    aviso('SILOÉ',-1.48,2.57,2.423,1.94,.543,red,lemon)
    patio.rocola(-1.69,1.833,.16)
    section('04 · Gradas y vecinos')
    for j in range(10):
        x=.52+j*.27
        box(None,(x,3.84,.081*j),(.285,1.62,.17*j+.2),'ab4d35',.015)
        box(None,(x,3.84,.166*j+.115),(.295,1.66,.043),'ffbf62',.01)
    for i in range(4):
        rod(None,(.55+i*.81,3.01,.16+i*.491),(.55+i*.81,3.01,.78+i*.491),.034,jade)
    rod(None,(.49,3.01,.74),(3.28,3.01,2.45),.054,mint)
    pot(None,1.255,1.43,0,1.41)
    pot(None,2.123,1.96,0,1.08)
    patio.palm(3.12,2.3,3.17)
    sarta((-3.7,2.84,3.66),(4,2.86,3.96),21,1.02,True)
    sarta((-4,4.5,4.85),(4.2,5.1,4.27),19,.55,True)

def canasta(x,y,z,fruta):
    p=root('Cajón de mercado',x,y,z)
    box(p,(0,0,.16),(.896,.736,.25),wood)
    for lado in [-1,1]:
        for j in range(3):
            box(p,(0,lado*.36,.08+j*.116),(.94,.048,.089),oak if j==2 else cedar,.009)
            box(p,(lado*.46,0,.08+j*.116),(.051,.726,.089),oak if j==2 else cedar,.009)
        for k in [-1,1]:box(p,(k*.42,lado*.38,.181),(.064,.046,.37),oak,.009)
    if fruta==3:
        for i in range(3):
            for j in range(2):
                xx=(i-1)*.293
                yy=(j-.5)*.33
                ball(p,(xx,yy,.482),(.141,.15,.267),'f59b10')
                for k in range(5):
                    a=k*2.4
                    ball(p,(xx+.055*cos(a),yy+.055*sin(a),.802),(.047,.074,.181),
                         leaves[k],1,(0,.48,a))
                for k in range(3):
                    for l in range(2):
                        ball(p,(xx-.054+.098*l,yy-.133,.401+.094*k),(.035,.02,.041),lemon,1)
    elif fruta==4:
        for j in range(2):
            for i in range(2):
                xx=(i-.5)*.444
                yy=(j-.5)*.303
                for r,c in [(.222,jade),(.192,lemon),(.169,'ff3841')]:
                    cyl(p,(xx,yy-.227+r*.32,.493),r,.095,c,front,18)
                for a in range(6):
                    ball(p,(xx+.103*sin(a*1.047),yy-.226,.493+.106*cos(a*1.047)),.017,ink,1)
    else:
        colores=[('ffb720','ff8423'),('ee2938','ff5758'),('a3d428','69c04a')][fruta]
        for j in range(3):
            for i in range(4):
                for k in range(2 if i<3 and j<2 else 1):
                    v=Vector(((i-1.5)*.218+.116*k,(j-1)*.216+.109*k,.353+.16*k+rng.uniform(-.023,.023)))
                    ball(p,v,.124,colores[(i+k+j)%2],n='Fruta')
                    if (i+j)%2:ball(p,v+Vector((.04,0,.105)),(.087,.039,.024),jade,1,(0,-.48,0))

def alameda():
    section('03 · Galería y estructura del mercado')
    # Cubierta a dos aguas sobre los puestos de madera.
    for y in [3.1,5.8,8.5]:
        for s in [-1,1]:
            box(None,(2.63*s,y,1.54),(.156,.195,3.08),oil)
            rod(None,(0,y,4.003),(s*3.4,y,2.65),.098,jade)
            rod(None,(0,y,2.88),(s*1.52,y,3.375),.063,oil)
        box(None,(0,y,2.86),(5.98,.156,.13),oil)
        box(None,(0,y,3.42),(.112,.16,1.14),jade)
    for s in [-1,1]:
        for j in range(9):
            box(None,(1.7*s,3.575+j*.68,3.394),(3.66,.684,.054),['f29522','ffcd54'][j%2],0,(0,s*.379,0))
    for i in range(-2,3):
        x=i*1.15
        rod(None,(x,4.12,3.92-.38*abs(x)),(x,4.12,2.67),.016,ink)
        cyl(None,(x,4.12,2.632),.184,.094,'ed5635',m=12)
        ball(None,(x,4.12,2.564),.09,light)
    section('04 · Puestos de fruta')
    for s in [-1,1]:
        for j in range(3):
            x=s*(1.015+j*.968)
            box(None,(x,2.15,.369),(.967,1.19,.744),wood)
            for i in range(7):
                box(None,(x+(i-3)*.137,1.55,.369),(.127,.067,.724),'d98430' if i%2 else cedar,.009)
            box(None,(x,2.15,.775),(.967,1.23,.09),gold,.01)
            canasta(x,1.897,.81,([0,4,2] if s==-1 else [1,3,0])[j])
            canasta(x,2.655,1.13,([2,1,3] if s==-1 else [3,0,2])[j])
        canasta(s*1.552,1.02,0,2 if s==1 else 1)
        for i in range(9):
            c=jade if i%2==0 else white
            x=(.675+i*.327)*s
            box(None,(x,2.107,2.52),(.329,1.425,.071),c,0,(.301,0,0))
            box(None,(x,1.446,2.24),(.327,.052,.163),c,.007)
            cyl(None,(x,1.444,2.186),.163,.055,c,front,12)
        for i in range(5):
            ball(None,(s*2.149,1.578,2.075-i*.096),(.222-.016*i,.081,.096),gold,2,(.1,s*.301,0))
    aviso('GALERÍA',0,1.325,2.318,2.283,.497,oil,lemon)
    for i in range(2):
        s=2*i-1
        star(None,(s*.978,1.22,2.318),.099,gold)
        pot(None,s*2.749,.59,.01,1.6)
    for i in range(-2,3):
        for j in range(8):
            ball(None,(i*.97+(j%4-1.5)*.225,4.62,.69+.19*(j//4)),.148,[gold,red,mint][i%3],1)
    box(None,(0,4.71,.29),(5.07,.891,.58),jade)

def farol(x,y,z,s=1):
    p=root('Farol de forja',x,y,z,s=s)
    for h,r in [(-.24,.183),(.24,.192),(.295,.122),(.361,.057),(-.312,.054)]:
        cyl(p,(0,0,h),r,.075,ink,m=6)
    cyl(p,(0,0,0),.143,.429,light,m=6)
    for i in range(6):
        a=i*pi/3
        rod(p,(.145*cos(a),.145*sin(a),-.224),(.145*cos(a),.145*sin(a),.224),.018,ink)

def mirador():
    section('03 · Terraza y balaustrada')
    for s in [-1,1]:
        box(None,(1.75*s,2.23,.218),(3.5,.293,.43),'ed9f64')
        for i in range(12):
            x=s*(.145+i*.293)
            cyl(None,(x,2.23,.663),.067,.502,'944338',m=9)
            ball(None,(x,2.23,.682),(.102,.102,.151),cedar)
        box(None,(1.75*s,2.23,.947),(3.5,.376,.113),'a2483b',.044)
        for x in [1.115,2.47]:
            box(None,(x*s,2.23,.56),(.318,.362,1.119),'ffbd7d',.026)
            box(None,(x*s,2.23,1.15),(.373,.393,.106),'d85c3f',.023)
        farol(s*1.115,2.23,1.452,.74)
        section('04 · Balcón '+('izquierdo' if s<0 else 'derecho'))
        box(None,(s*3,3.741,1.888),(2.144,1.214,3.91),'ffda9a',.043)
        for x in [2.38,3.321]:
            box(None,(x*s,3.101,2.29),(.783,.152,2.21),'106067',.028)
            for i in [-1,1]:
                box(None,(x*s+i*.158,3.01,2.68),(.247,.058,.927),warm)
                for j in range(5):
                    box(None,(x*s+i*.158,2.939,1.679+j*.084),(.256,.063,.038),mint,.006)
            for j in range(3):
                box(None,(x*s,2.952,2.411+j*.244),(.643,.062,.044),oil,.003)
        box(None,(s*2.93,2.677,1.356),(2.386,1.292,.188),wood)
        for i in range(11):
            cyl(None,(s*(1.817+i*.207),2.11,1.707),.041,.629,'15605d',m=8)
        box(None,(s*2.86,2.11,2.039),(2.224,.156,.1),jade)
        tejado(s*2.985,2.57,3.74,2.61,'d86546')
        rod(None,(s*1.812,2.22,3.6),(s*1.812,2.22,3.01),.021,ink)
        farol(s*1.812,2.22,2.687,.947)
        pot(None,s*1.41,.972,.015,1.389)
        for i in range(49):
            x=s*rng.uniform(1.66,3.557)
            z=2.02+rng.uniform(-.232,.161)+.109*sin(x*8)
            ball(None,(x,2.007,z),(.176,.143,.149),rng.choice(['165c57','177255','318b48']),1)
            for k in range(2):
                ball(None,(x+rng.uniform(-.106,.106),1.862,z+rng.uniform(-.11,.11)),rng.uniform(.06,.123),
                     rng.choice(['bc1d65','fc3472','ff77a4']),1)
    section('05 · Campanario de la colina')
    # Campanario escalonado de ladrillo con vanos y campanas.
    x,y=-2.105,6.338
    box(None,(x,y,-1.281),(2.271,1.21,2.59),'c28365',0)
    for i in range(-4,5):
        altura=.07+.28*cos(i*1.32)
        box(None,(i*.677,5.02,altura-2.5),(.666,.91,5),['472758','602c66','52365e'][i%3],0)
        tejado(i*.677,4.72,altura,.672,'b84246')
    box(None,(x,y,1.048),(2.271,1.21,2.129),'ffcd94',.024)
    tejado(x,y-.127,2.087,2.51,'b94434')
    for j in range(2):
        for i in range(2-j):
            xx=x+(i-.5*(1-j))*.624
            z=2.501+j*.704
            box(None,(xx,y-.59,z),(.615,.192,.767),'d3613c',.025)
            box(None,(xx,y-.708,z-.044),(.363,.043,.417),ink,0)
            cyl(None,(xx,y-.706,z+.153),.182,.056,ink,front,18)
            ball(None,(xx,y-.768,z+.041),(.1,.074,.122),gold)
            cyl(None,(xx,y-.775,z-.041),.136,.045,lemon)
            box(None,(xx,y-.59,z+.394),(.741,.314,.079),'ffad64')
    rod(None,(x,y-.601,3.623),(x,y-.601,4.09),.042,warm)
    rod(None,(x-.172,y-.601,3.933),(x+.172,y-.601,3.933),.04,warm)
    sarta((-2.002,2.31,3.518),(2.03,2.324,3.868),12,.453)
    sarta((-4,4.42,4.911),(3.55,4.183,4.78),16,.416)


def puestos_tejo(zona):
    section('02 · Al fondo de la cancha')
    if zona==0:
        patio.rocola(1.424,.331,-.216)
        for o in patio.group.objects:
            if o.name.startswith('Rocola'):
                o.scale=(.698,)*3
    elif zona==1:
        for lado in [-1,1]:
            racimo=root('Racimo',lado*1.422,-1.021,1.682)
            rod(racimo,(0,0,.096),(0,0,-.34),.022,jade)
            for i in range(5):
                ball(racimo,(.03*lado*(i%2),0,-.065-i*.083),
                     (.144-.013*i,.067,.061),gold if i%2 else lemon,2,(0,.27*lado,0))
    else:
        cielo_y_lomas(zona)
        mirador()

def tinta(o,tipo):
    # Códigos de vértice del material Barrio. Las partes rígidas del mueble no se animan.
    if o.get('tinta',0)>=35:return o['tinta']
    if o.name.startswith('Banderín'):return 15
    if o.parent:
        n=o.parent.name
        if n.startswith('Rocola') and tipo==5:return 20
        if n.startswith('Farol de forja') and o.parent.scale.x>.85:return 19
        if n.startswith('Racimo'):return 21
        if n.startswith('Matera') and o.location.z>.43:return 18
    if o.type=='MESH' and o.data.name.startswith('Hoja'):return 18
    if abs(o.location.y-1.444)<.001 and abs(o.location.z-2.186)<.001:return 16
    if tipo==5 and o.location.y>7:return 17
    if tipo==5:return 22
    return o.get('tinta',tipo)

def montar(zona,mesa,rotulo,ruta,tejo=False,guardar=True,gira=None):
    global rng
    rng=patio.rng=random.Random(231+zona)
    patio.mats={}
    patio.shapes={}
    patio.font=rotulo.data.font
    sc=patio.sc=bpy.data.scenes.new(ruta.stem)
    bpy.context.window.scene=sc
    section('00 · Mueble de competición')
    ancla=rotulo.parent
    if not tejo:
        for o in ([ancla]+mesa if gira!='Caldas' else []):patio.group.objects.link(o)
    # Cada decorado comparte las coordenadas locales de la física del sapo.
    if gira!='Salento':mosaico(zona,tejo,gira=='Caldas')
    if gira=='Salento':
        import salento
        salento.construir()
    elif gira:
        import viajes
        viajes.construir(zona,gira)
    elif tejo:
        puestos_tejo(zona)
    else:
        cielo_y_lomas(zona)
        (siloe,alameda,mirador)[zona]()
    section('90 · Cámara de la raya y luz de trabajo')
    eje=root('Centro del escenario') if tejo else root('Centro del escenario',*ancla.location,ancla.rotation_euler.z,ancla.scale.x)
    for o in list(sc.objects):
        if o==ancla or o==eje or o.parent:continue
        o.parent=eje
    for o in sc.objects:
        if o.type=='FONT':
            o.data.resolution_u=3
            o.data.bevel_depth=0
        if o.parent!=ancla:
            for m in o.modifiers:
                if m.type=='BEVEL':
                    m.show_render=m.show_viewport=m.width>=.034
                    m.segments=1
    # Cámara equivalente a CarrilSapo.Encuadrar(...,0) en formato 720 × 1538.
    alto=400*1538/720
    focal=.85*alto
    ang=radians(6.4)
    cam=bpy.data.cameras.new('Desde la raya')
    cam.sensor_fit='VERTICAL'
    cam.lens=cam.sensor_height*focal/alto
    sc.camera=obj('Desde la raya',cam,(0,-7.9*cos(ang),1.11+7.9*sin(ang)),eje,
                  (pi/2-ang-atan(.084*alto/focal),0,0))
    if tejo:
        cam.lens=cam.sensor_height*400/(.9*alto)
        sc.camera.location=(0,-4.65,1.58)
        sc.camera.rotation_euler=(pi/2-atan(1.11/4.65),0,0)
    if gira=='Salento':
        exterior=bpy.data.cameras.new('Calle de los balcones')
        exterior.sensor_fit='HORIZONTAL'
        exterior.lens=exterior.sensor_width*.95
        obj('Calle de los balcones',exterior,(0,-15,3.25),eje,(pi/2-.11,0,0))
    sc.render.resolution_x=720
    sc.render.resolution_y=1538
    sc.render.resolution_percentage=100
    sc.view_settings.view_transform='Standard'
    sc.world=bpy.data.worlds.new('Luz del patio')
    sc.world.color=(.39,.34,.44)
    sol=bpy.data.lights.new('Luz de tarde','SUN')
    sol.energy=2.1
    sol.angle=.28
    obj('Luz de tarde',sol,(0,0,7),eje,(.61,-.54,0))
    for area in bpy.context.screen.areas:
        if area.type=='VIEW_3D':
            v=area.spaces.active
            v.region_3d.view_perspective='CAMERA'
            v.camera=sc.camera
            v.overlay.show_overlays=False
            v.shading.color_type='MATERIAL'
    # Guardar una copia autónoma de la escena sin las maquetas de otros juegos.
    bpy.context.view_layer.update()
    # Únicamente en la copia de trabajo en memoria. Mantener los espacios de
    # Blender para que al abrir el archivo entre directamente en la cámara.
    for otra in list(bpy.data.scenes):
        if otra!=sc:bpy.data.scenes.remove(otra)
    bpy.context.preferences.filepaths.save_version=0
    if guardar:bpy.ops.wm.save_as_mainfile(filepath=str(ruta),copy=True,compress=True)
    return sc,[o for o in sc.objects if o.type in ('MESH','FONT')]
