"""Dioramas originales de la gira. Escala común del carril de sapo."""
from math import sin, cos, pi, tau
from random import Random
from crear import (section, box, rod, ball, cyl, mesh, star, label, pot, ink, gold, white,
                   front, wine, jade, red, warm, light, mint, rose, wood, lemon, oil)
from escenarios import sarta

def bloque(x,y,z,w,d,h,c):
    return box(None,(x,y,z),(w,d,h),c,0)

def disco(x,y,z,r,c,n=24):
    return cyl(None,(x,y,z),r,.032,c,front,n)

def loma(y,color,f):
    v=[(-17,y,-4)]
    for j in range(57):
        x=j*.6-17
        v.append((x,y,f(x)+rng.uniform(-.14,.14)))
    v.append((17,y,-4))
    mesh('Perfil del valle',v,[tuple(range(len(v)))],color)

def flor(x,y,z,r,c):
    for j in range(7):
        a=j*tau/7
        disco(x+r*.63*cos(a),y,z+r*.63*sin(a),r*.39,c,7)
    disco(x,y-.023,z,r*.42,lemon,10)

def ventana(x,y,z,w,h,c):
    bloque(x,y,z,w+.038,.028,h+.027,ink)
    bloque(x,y-.022,z,w,.024,h,c)

def muro(c,d,h=.88):
    for z,w,a,t in [(h*.5,.36,h,c),(h-.12,.388,.07,d),(h+.03,.429,.092,d)]:
        bloque(0,2.6,z,11,w,a,t)
    for s in (-1,1):
        for i in range(7):
            x=s*(.43+i*.64)
            bloque(x,2.412,h*.46,.41,.022,.36,d)
            bloque(x,2.396,h*.46,.31,.018,.27,c)

def medellin():
    section('02 · Valle de ladrillo')
    loma(14,'738d88',lambda x:4.11+.92*sin(x*.61)+.077*abs(x))
    loma(12,'416862',lambda x:3.18+.98*cos(x*.7-1.8)+.15*abs(x))
    for j in range(3):
        for i in range(-11,12):
            x=i*.665+rng.uniform(-.055,.055)
            y=10.4-j*1.26
            h=2.2+.27*abs(x)+.6*cos(x*.89-1.85)+rng.uniform(-.19,.41)-j*.674
            c=rng.choice(['e06a42','bf4c33','fb8847','eec18a','ce474c'])
            bloque(x,y,h*.5,.656,.69,h,c)
            bloque(x,y,h,.728,.75,.073,'512743')
            for k in range(3):
                for t in range(2):
                    z=h-.226-.352*k
                    if z<.11:continue
                    bloque(x+(t-.5)*.283,y-.35,z,.176,.027,.18,rng.choice(['603245','182747','ffd489','f9ab5f']))
            if i%4==0:bloque(x+.09,y,h+.105,.211,.29,.25,'275273')
    section('03 · Cable sobre las laderas')
    for s in [-1,1]:
        x=4*s
        h=3.56+x*.104
        for j in [-1,1]:rod(None,(x+.27*j,5.4,0),(x,5.4,h+.27),.097,oil)
        bloque(x,5.4,h,.12,1.18,.14,ink)
    for j in range(2):
        y=4.98+j*.83
        rod(None,(-12,y,3.56-1.248),(12,y,3.56+1.248),.025,ink)
        for i in [-1,0,1]:
            x=6.8*i+(-1.12 if j==0 else 1.7)
            z=3.56+.104*x
            for dx,dy,dz,w,d,h,c in [(0,0,-.182,.044,.068,.4,ink),(0,0,-.36,.74,.58,.082,oil),
                 (0,0,-.62,.685,.51,.45,'172f4a'),(0,0,-.87,.69,.53,.178,'a4e34a' if j==0 else 'f7d128'),
                 (0,0,-1,.59,.47,.08,white),(-.159,-.26,-.59,.244,.021,.315,'51c9d7'),
                 (.159,-.26,-.59,.244,.021,.315,'8bd6da'),(0,0,-.04,.18,.08,.071,ink)]:
                bloque(x+dx,y+dy,z+dz,w,d,h,c)['tinta']=35+j
    section('04 · Silletas y corredor')
    muro('b34228','fab44d')
    for s in [-1,1]:
        x=s*1.608
        for a in [-1,1]:rod(None,(x+a*.34,1.87,.04),(x+a*.211,2.19,1.67),.055,wood)
        disco(x,2.10,1.456,.745,'713820')
        disco(x,2.04,1.456,.70,'174a41')
        for j in range(15):
            a=j*tau/15
            flor(x+.566*cos(a),1.99,1.456+.566*sin(a),.116,['fff4dc','ff4983','ff8328'][j%3])
        for j in range(8):
            a=j*tau/8
            flor(x+.319*cos(a),1.94,1.456+.319*sin(a),.125,rose if j%2 else red)
        flor(x,1.89,1.456,.195,'fff4a8')
        pot(None,s*2.20,.122,0,.76,True)
    sarta((-4,1.5,4.044),(4,1.5,4.044),23,.388,True)

def bogota():
    section('02 · Cerros al atardecer')
    loma(14,'5a547a',lambda x:3.55+1.34*cos((x-1.91)*.46)+.24*cos(x*2))
    loma(12,'282e52',lambda x:2.67+1.14*cos((x-2.02)*.59))
    disco(-2.5,13.44,5.4,.548,light,48)
    for k in range(33):
        x=rng.uniform(-6.8,6.8)
        disco(x,12.5,rng.uniform(5.35,9.54),rng.uniform(.013,.033),light,7)
    for i in range(-9,10):
        x=i*.844;y=8.95+rng.uniform(-.45,.45)
        h=rng.uniform(1.25,2.51)+max(0,-x)*.155
        bloque(x,y,h*.5,.791,.71,h,rng.choice(['40244a','65365c','824655','352a4a']))
        for j in range(int(h/.31)):
            for k in range(3):
                if rng.random()<.32:continue
                bloque(x+(k-1)*.213,y-.37,h-.18-j*.31,.139,.031,.129,rng.choice([warm,'732e58','dd6c57','ffcf7c']))
    # Capilla de silueta clara y sendero de luz sobre el cerro.
    x=1.88
    bloque(x,11.65,3.97,1.54,.59,.68,white)
    bloque(x,11.43,4.25,1.62,.41,.203,'863341')
    bloque(x-.51,11.36,4.38,.311,.446,.98,white)
    disco(x-.51,11.123,4.66,.085,ink,14)
    cyl(None,(x-.51,11.32,4.93),.234,.123,'352245',m=8)
    bloque(x-.51,11.32,5.18,.04,.05,.437,light)
    bloque(x-.51,11.32,5.23,.24,.05,.04,light)
    for i in range(33):
        h=i/32
        disco(x+1.6*h+.21*sin(h*17),11.26,3.72-h*1.72,.026,warm,8)
    section('03 · Fachadas y balcones')
    muro('203961','e69e44',.73)
    for s in [-1,1]:
        x=s*3.375
        bloque(x,3.13,1.63,2.43,1.26,3.26,'e79726' if s<0 else 'be5464')
        for k in range(4):
            bloque(x,3.11,3.23+.081*k,2.78-.086*k,1.77-.27*k,.109,'873547')
        for z in [1.74,3.12]:bloque(x,2.408,z,2.59,.206,.133,white)
        for i in [-1,0,1]:
            a=x+.69*i
            for z in [.94,2.464]:
                ventana(a,2.433,z,.557,1.078,'0e485f')
                ventana(a,2.389,z+.113,.379,.534,'ffca6e')
                for k in [-1,1]:bloque(a+.222*k,2.365,z,.082,.087,.973,'149592')
                bloque(a,2.332,z+.095,.04,.041,.57,oil)
                bloque(a,2.332,z+.095,.406,.041,.044,oil)
        bloque(x,2.21,1.937,2.33,.47,.106,'522743')
        bloque(x,2.03,2.345,2.33,.084,.09,ink)
        for j in range(13):
            bloque(x+(j-6)*.181,2.03,2.158,.045,.062,.379,ink)
            if j%2==0:flor(x+(j-6)*.181,1.94,2.189,.119,rose if j%3 else red)
        x=1.37*s
        for h,r,d,c in [(.26,.122,.52,oil),(1.36,.048,1.85,ink),(2.199,.17,.096,oil),(2.447,.156,.409,light),(2.698,.218,.093,ink),(2.81,.097,.16,gold)]:
            cyl(None,(x,1.88,h),r,d,c,m=8)
        for a in range(4):
            rod(None,(x+.105*(-1)**a,1.88+(-1)**(a//2)*.105,2.2),(x+.132*(-1)**a,1.88+(-1)**(a//2)*.132,2.68),.012,ink)
    sarta((-4,2.44,4.48),(4,2.44,4.48),22,.752,False)

def cartagena():
    section('02 · Bahía, murallas y vela')
    disco(-1.244,13,3.98,1.157,'ffb75b',48)
    disco(-1.244,12.93,3.98,.984,light,48)
    bloque(0,11,-.55,34,9.3,5.45,'048298')
    for j in range(95):
        x=rng.uniform(-9,9)
        bloque(x,6.32,2.098-rng.random()*.97,rng.uniform(.062,.58),.027,.029,rng.choice([mint,'43d1cf','edc567','6ce1d4']))['tinta']=37
    for i in range(16):
        x=2.81+i*.39
        h=rng.uniform(.5,1.9)
        bloque(x,10,2.1+h*.5,.34,.47,h,'a65558' if i%3 else '86345d')
    x=-.73
    for o in [bloque(x,6.14,2.16,1.409,.123,.128,wood),bloque(x,6.14,2.86,.032,.03,1.339,ink),
              mesh('Vela mayor',[(x-.077,6.12,3.47),(x-.077,6.12,2.29),(x-.638,6.12,2.29)],[(0,1,2)],white),
              mesh('Vela coral',[(x+.053,6.12,3.36),(x+.053,6.12,2.29),(x+.62,6.12,2.29)],[(0,1,2)],red)]:
        o['tinta']=38
    muro('dd8338','ffcb61',1.13)
    for i in range(-5,6):bloque(i*.77,2.63,1.28,.461,.355,.334,'e3a855')
    section('03 · Torre del reloj y palmeras')
    x=1.75
    for z,w,h,c in [(1.56,1.51,2.99,'f4a322'),(2.9,1.76,.127,white),(3.55,1.09,1.216,'e69722'),(4.133,1.34,.152,white),(4.36,.897,.39,wood)]:
        bloque(x,5.29,z,w,.762,h,c)
    for s in [-1,1]:
        bloque(x+s*.482,4.879,3.545,.09,.082,1.089,white)
    for y,r,c in [(4.853,.39,ink),(4.814,.323,white),(4.77,.039,ink)]:
        disco(x,y,3.548,r,c)
    rod(None,(x,4.758,3.548),(x+.19,4.758,3.635),.023,ink)
    rod(None,(x,4.758,3.548),(x-.128,4.758,3.696),.026,ink)
    for i in range(6):cyl(None,(x,5.29,4.59+i*.086),.52-.077*i,.089,'4b3152',m=8)
    cyl(None,(x,5.29,5.22),.036,.389,gold)
    for s in [-1,1]:
        x=s*(2.68 if s<0 else 3.43)
        for i in range(17):
            cyl(None,(x-.029*i*s,2.22,.13+.21*i),.167-i*.0047,.235,'86412e' if i%2 else 'bd6233',m=8)
        x-=.482*s
        for j in range(14):
            a=j*tau/14
            largo=rng.uniform(.87,1.84)
            f=3.69+sin(j*6.1)*.23
            p=(x,2.22,3.54)
            q=(x+.55*largo*cos(a),2.22+.55*largo*sin(a),f+.32)
            r=(x+largo*cos(a),2.22+largo*sin(a),f-.46)
            v=(q[0]+.215*sin(a),q[1]-.215*cos(a),q[2]-.192)
            w=(q[0]-.215*sin(a),q[1]+.215*cos(a),q[2]-.192)
            mesh('Hoja tropical',[p,v,q,w,r],[(0,1,2),(0,2,3),(1,4,2),(3,2,4)],['176c52','09a175','77a931'][j%3])['tinta']=39
        pot(None,1.72*s,.861,0,.81,True)

def altagracia():
    section('02 · Cafetal en terrazas')
    for j,c in enumerate(['609e92','29756a','205646']):
        loma(14-j*2,c,lambda x:4.84-j*.99+1.08*cos(x*.62+1.8*j)+abs(x)*.07)
    for j in range(4):
        for i in range(-9,10):
            x=i*.54+j*.18
            z=1.02+j*.36+.23*x
            y=5+j*.8
            ball(None,(x,y,z),(.47,.36,.52),['33682e','609428','158249'][i%3],1)
            for k in range(3):
                ball(None,(x+.109*k,y-.307,z+.18*sin(i+k)),.056,red,1)
    section('03 · Corredor de guadua y zinc')
    muro('176957','ec9c41',.79)
    bloque(0,2.38,1.15,1.65,.11,2.3,'254957')
    for s in (-1,1):
        x=2.56*s
        rod(None,(x,.74,0),(x,.74,4.24),.105,wood)
        rod(None,(x,.74,2.87),(x*.63,.74,3.83),.074,wood)
        for i in range(6):
            bloque(s*(1+i*.28),2.36,1.18,.063,.085,.84,wood)
        bloque(s*1.69,2.36,1.62,1.66,.14,.11,'ffaf37')
        pot(None,1.71*s,.61,0,1.05,True)
    for i in range(-21,22):
        x=i*.171
        rod(None,(x,-.44,4.37),(x,1.58,3.85),.105,'476173' if i%2 else '8297a0')
    bloque(0,.74,3.85,7,.17,.16,wood)
    rod(None,(-4,1.6,3.75),(4,1.6,3.75),.097,oil)
    sarta((-3,.81,3.85),(3,.81,3.85),17,.35,True)

def caldas():
    section('02 · Bajo el toldo de la loza')
    bloque(0,2.8,2.5,12,.36,5,'ffb670')
    bloque(0,2.57,.48,12,.19,.96,'66386a')
    ventana(0,2.5,1.43,1.35,2.86,'382843')
    for j in range(8):
        bloque(-.57+j*.163,2.46,1.36,.14,.05,2.65,'78405e')
    for s in (-1,1):
        x=2.07*s
        ventana(x,2.51,1.84,2.19,1.93,'252345')
        for k in range(3):
            z=.99+k*.59
            bloque(x,2.27,z,2.34,.53,.088,wood)
            for i in range(5):
                a=x+(i-2)*.41
                c=['21b3bd','ff682f','ffc93a','ffffcc','ab49b5'][(i+2*k)%5]
                ball(None,(a,2.25,z+.215),(.182,.182,.186),c)
                cyl(None,(a,2.25,z+.38),.122,.082,c)
                cyl(None,(a,2.25,z+.401),.143,.031,white)
                cyl(None,(a,2.25,z+.22),.185,.032,white)
        pot(None,2.03*s,.49,0,.84,True)
    for i in range(-15,16):
        x=i*.33
        c='ffe5ae' if i%2 else 'c23065'
        rod(None,(x,2.44,4.05),(x,.61,3.29),.217,c)
        disco(x,.58,3.27,.174,c)
    label(None,'LOZA DE VERA',(0,2.36,3.08),1.82,'612052',.28)

def construir(zona,gira):
    global rng
    rng=Random(210+zona)
    mesh('Cielo',[(-18,16,-4),(18,16,-4),(18,16,15),(-18,16,15)],[(0,1,2,3)],'5893db')['tinta']=14
    if gira=='Altagracia':altagracia()
    elif gira=='Caldas':caldas()
    else:(medellin,bogota,cartagena)[zona]()
