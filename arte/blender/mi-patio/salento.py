"""El zaguán de Inés. La calle y la cancha comparten una malla y un paso abierto."""
from math import sin, cos, pi, tau
from random import Random
from crear import section, box, rod, ball, mesh, pot, ink, gold, white, warm, mint, red, rose, lemon, wine, oil
from viajes import bloque as b, disco
from escenarios import sarta, aviso

azul='0872ae'
azulete='00bec5'
miel='fdb637'
claro='ffefd2'
teja='b5422b'
verde='00765a'
rng=Random(707)

def palma(x,y,h):
    p=(x,y,h)
    rod(None,(x-.28,y,0),p,.073,'877365',7)
    rod(None,(x-.27,y-.045,0),(x,y-.045,h-.03),.04,'ffdb94',6)
    for i in range(12):
        a=i*2.4
        z=.9-i*.112
        d=1.1+.16*sin(a*7)
        q=(x+d*.56*cos(a),y+d*.56*sin(a),h+z)
        v=(q[0]-.19*sin(a),q[1]+.19*cos(a),q[2]-.09)
        w=(q[0]+.19*sin(a),q[1]-.19*cos(a),q[2]-.09)
        fin=(x+d*cos(a),y+d*sin(a),h+z-.46)
        mesh('Hoja de palma',[p,v,q,w,fin],[(0,1,2),(0,2,3),(1,4,2),(2,4,3)],['09685c','378736','99b52f'][i%3])['tinta']=39

def ventana(x,y,z,w,h,c,d):
    b(x,y,z,w+.13,.09,h+.16,c)
    b(x,y-.055,z,w,.04,h,oil)
    for s in [-1,1]:
        a=x+s*w*.246
        b(a,y-.09,z,w*.45,.04,h-.06,d)
        b(a,y-.12,z,w*.34,.03,h*.83,c)
        for i in range(5):
            b(a,y-.15,z+h*(.32-.16*i),w*.32,.03,h*.067,d)
    b(x,y-.12,z-h*.5,w+.23,.32,.09,c)

def jardinera(x,y,z,w):
    b(x,y,z,w,.21,.21,teja)
    b(x,y,z+.07,w+.04,.24,.07,'ff8550')
    for i in range(9):
        u=x+w*(i-4)*.105
        a=z+rng.uniform(.14,.28)
        ball(None,(u,y-.045,z+.13),(.14,.15,.16),['5b9d31','098755','235838'][i%3],1)
        ball(None,(u,y-.15,a),.092,[rose,'ff3162','ff796a',lemon][i%4],1)
        if i%2:ball(None,(u,y-.218,a+.015),.033,white,1)

def alero(x,y,z,w):
    box(None,(x,y,z),(w,1.78,.13),teja,0,(.26,0,0))
    b(x,y-.853,z-.23,w,.12,.117,wine)
    for i in range(round(w/.167)):
        u=x-w*.5+.085+.167*i
        rod(None,(u,y-.901,z-.18),(u,y+.85,z+.29),.082,['ed5729','d84924','e56832'][i%3],6)

def corredor(x,y,z,w,c,d):
    b(x,y-.31,z,w,.85,.145,c)
    b(x,y-.73,z,w,.07,.074,d)
    for j in range(round(w/.183)):
        u=x-w*.5+.09+.183*j
        b(u,y-.662,z+.41,.064,.07,.67,c)
        b(u,y-.662,z+.4,.093,.091,.16,d)
    for a in [.17,.61,.77]:b(x,y-.66,z+a,w,.11,.078,c if a<.7 else d)
    for s in (-1,1):
        u=x+s*(.5*w-.15)
        b(u,y-.65,z+.94,.11,.11,1.9,c)
        rod(None,(u,y-.65,z+1.29),(u-.4*s,y-.65,z+1.78),.058,c,6)
        jardinera(x+s*w*.31,y-.81,z+.69,w*.25)

def pueblo():
    section('02 · Cordillera y palmas de cera')
    mesh('Cielo',[(-27,16,-8),(27,16,-8),(27,16,23),(-27,16,23)],[(0,1,2,3)],'58a9dc')['tinta']=14
    for i,(y,c) in enumerate([(14,'8d96a4'),(12,'519287'),(10,'296956')]):
        v=[(-23,y,-6)]
        for j in range(81):
            x=(j-40)*.56
            v.append((x,y,10.8-i*1.98+1.3*sin(.59*x+i*2)+.58*sin(1.35*x)+rng.uniform(-.13,.15)))
        mesh('Filo de montaña',v+[(23,y,-6)],[tuple(range(len(v)+1))],c)
    for x,y,h in [(-4,6,8.3),(-2.3,6,5.8),(2.5,7,7),(3.5,6,5.6),(6,4,9.1),(-5,3,10.3),(-6.9,3,8.8),(5,4,7.9)]:
        palma(x,y,h)
    for i in range(-5,6):
        x=i*1.49
        h=2.7+.16*abs(i)+rng.uniform(-.33,.31)
        b(x,7,h*.5,1.48,1,h,[white,'feb857','fac583'][i%3])
        b(x,6.96,h,1.57,1.28,.19,teja)
        for s in [-1,1]:b(x+.34*s,6.47,h-.42,.4,.1,.52,[verde,red,azul][i%3])

def campero():
    # Transporte de la plaza con costales de café sobre la parrilla.
    section('06 · Campero de la plaza')
    x,y=-3.28,-8.11
    b(x,y,.49,1.56,1.04,.39,'d22c37')
    b(x,y,.83,1.48,.94,.37,'382438')
    b(x+.29,y,.89,.51,.95,.28,'aed2bf')
    b(x+.61,y,.61,.65,1.07,.27,'ee3731')
    b(x+.68,y-.55,.62,.57,.045,.045,lemon)
    b(x-.15,y,1.17,1.42,1.04,.13,'752d33')
    for i in range(3):
        b(x-.77+i*.68,y-.49,.875,.053,.08,.53,red)
        ball(None,(x-.6+i*.43,y,1.38),(.28,.37,.23),'e1a658' if i!=1 else 'c98949',1)
    for s in [-1,1]:
        u=x+s*.53
        for r,d,c in [(.29,.55,ink),(.177,.57,claro),(.105,.6,'ae2734')]:
            disco(u,y-d,.29,r,c,12)
        b(x,y+s*.47,1.44,1.4,.036,.057,oil)
    disco(x+.812,y-.561,.675,.073,warm,10)

def taller():
    section('03 · Taller bajo el balcón azul')
    y=-5.64
    for s in [-1,1]:
        x=s*1.72
        b(x,y,1.31,1.64,.3,2.62,claro)
        b(x,y-.15,.42,1.64,.1,.84,azul)
        b(x,y-.21,.83,1.64,.09,.079,azulete)
        ventana(x,y-.17,1.54,1.09,1.1,azul,azulete)
        jardinera(x,y-.42,.94,1.1)
        b(s*.917,y-.1,1.22,.19,.51,2.44,azul)
        b(s*.86,y-.348,1.16,.064,.05,2.32,miel)
        pot(None,s*1.23,y-.77,0,.86)
    b(0,y,2.4,1.77,.36,.4,azul)
    b(0,y,3.54,5.08,.32,2.04,claro)
    for x in [-1.55,0,1.55]:ventana(x,y-.16,3.46,1,1.48,azul,azulete)
    for s in (-1,1):b(s*2.48,y-.16,2.23,.13,.13,4.46,azul)
    corredor(0,y-.15,2.48,5.04,azul,azulete)
    aviso('TEJO',0,y-.93,2.58,1.87,.61,azul,lemon)
    alero(0,y-.31,4.63,5.37)
    for s,c,d in [(-1,'d12a45',miel),(1,verde,mint)]:
        x=s*4.12
        b(x,y+.21,1.93,3.17,.48,3.86,white)
        b(x,y-.04,.46,3.16,.09,.92,c)
        for z in [1.48,2.94]:ventana(x,y-.06,z,1.85,1.07,c,d)
        corredor(x,y,2.12,3.1,c,d)
        alero(x,y,4.11,3.22)
        aviso('CAFÉ' if s==1 else 'PAN',s*3.62,y-.75,2.05,1.27,.47,c,white)
        pot(None,s*3.12,y-.68,0,1.25)
    section('04 · Calle empedrada')
    b(0,-11,-.12,28,13,.18,'724653')
    for j in range(16):
        for k in range(-9,10):
            x=k*.576+.288*(j%2)
            b(x,-6.02-.372*j,-.05,.56,.358,.089,rng.choice(['c17456','df8659','b16855','e99467']) if j<5 else rng.choice(['815865','815669','916973','9e6a6b']))
    b(0,-7.72,-.023,15,.1,.095,miel)
    sarta((-5,-7.1,5.47),(5,-7.1,5.6),23,.72,True)
    for x in [-6.7,6.7]:
        b(x,y+.65,1.52,2.2,1,3.04,'fa9b3d')
        ventana(x,y+.12,1.49,1.42,1.55,wine,rose)
        b(x,y+.4,3.06,2.42,1.6,.21,teja)
    # Jardín y aviso de madera sobre la acera de la cafetería.
    pot(None,2.34,-7.17,0,1.21)
    pot(None,3.61,-7.22,0,1.56)
    aviso('CAFÉ',2.98,-7.29,.61,.78,.75,verde,white)
    for s in [-1,1]:b(2.98+s*.31,-7.31,.16,.07,.14,.32,wine)
    campero()

def patio():
    section('05 · El zaguán de Inés')
    b(0,-1.2,-.082,10,9,.135,'be633f')
    for s in [-1,1]:
        for i in range(12):
            y=1-.404*i
            x=s*1.12
            b(x,y,.003,.295,.39,.004,azul)
            box(None,(x,y,.009),(.17,.17,.005),lemon,0,(0,0,pi/4))
            b(x,y,.014,.075,.075,.004,red)
        x=1.94*s
        b(x,2.68,1.22,2.54,.38,2.47,claro)
        b(x,2.45,.37,2.54,.095,.76,azul)
        ventana(x,2.45,1.54,1.24,1.25,azul,azulete)
        jardinera(x,2.12,.84,1.36)
        alero(x,2.29,2.65,2.61)
        for j in range(5):
            y=1.63-j*1.32
            b(2.28*s,y,1.07,.12,.13,2.14,azul)
            b(2.28*s,y,.22,.195,.195,.44,miel)
            b(2.66*s,y,1.1,.14,1.33,2.2,claro)
            b(2.52*s,y,2.2,.95,1.33,.16,teja)
        pot(None,s*1.67,.71,0,1.03)
    b(0,2.7,.57,1.36,.32,1.16,azul)
    b(0,2.66,1.18,1.46,.42,.09,azulete)
    aviso('SALENTO',0,2.24,1.49,1.86,.48,azul,lemon)
    sarta((-2.3,1.53,2.64),(2.3,1.53,2.63),14,.31,True)

def construir():
    pueblo()
    taller()
    patio()
