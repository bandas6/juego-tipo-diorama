"""Tres interiores de billar. El origen es el centro del piso de Billar.blend."""
import sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
madera='703329'; marfil='fff2bd'; nogal='48202b'; vino='2f162b'
ambar='ffac33'; luz='ffed93'; hoja1='1c7862'; hoja2='57bb72'
def caja(p,a,b,h,c):
    u,v,w=X*a/2,Y*b/2,Z*h/2
    for i,j,k,f in [(u,v,w,1),(v,u,-w,.51),(w,u,v,.78),(u,w,-v,.64),(v,w,u,.93),(w,v,-u,.85)]:
        cara([p+k+i+j,p+k+i-j,p+k-i-j,p+k-i+j],c,f)
def planta(p):
    tubo(p,p+Z*.41,.126,.20,'bb422a',9)
    tubo(p+Z*.35,p+Z*.42,.22,.22,'f9ac39',9)
    for j in range(9):
        ang=j*2.4
        a=X*cos(ang)+Y*sin(ang)
        hoja(p+Z*.37,p+Z*(.87+(j%4)*.125)+a*(.26+.1*(j%2)),a.cross(Z)*.09,a*.06,hoja1 if j%2 else hoja2)
def lampara(p,c):
    tubo(p,p+Z*1.64,.012,.012,vino,6)
    for z,h,r,s,k in [(0,.015,.242,.242,luz),(.015,.024,.25,.25,ambar),(.039,.136,.246,.073,c),(.175,.06,.074,.046,ambar)]:
        tubo(p+Z*z,p+Z*(h+z),r,s,k,14)
    tubo(p-Z*.04,p,.047,.114,marfil,12)
def guirnalda(p,a,d,tonos):
    for i in range(16):
        def en(t):
            return p+a*(d*(2*t-1))-Z*(.29*sin(pi*t))
        l,r=en(i/16),en((i+1)/16)
        tubo(l,r,.009,.009,vino,4)
        cara([l+.018*a,r-.018*a,(l+r)*.5-Z*(.19+.04*(i%2))],tonos[i%len(tonos)])
        if i%2:tubo(l-Z*.05,l,.03,.021,marfil,7)
def letrero(p,texto,tono):
    # Al mirar hacia +X, la derecha de la pantalla es -Y.
    glifos={'S':'974631','I':'28','L':'713','O':'13971','E':'9713','A':'1793',
            'M':'17593','D':'178631','N':'1739','T':'79','Á':'1793','É':'9713'}
    extras={'E':['45'],'É':['45'],'A':['46'],'T':['82'],'I':['79','13']}
    def punto(n,x):
        k=int(n)-1
        return p-Y*(x+(k%3-1)*.048)+Z*((k//3-1)*.074)
    w=len(texto)*.151+.26
    caja(p+X*.052,.09,w+.06,.39,nogal)
    caja(p+X*.016,.022,w,.34,tono)
    for s in [-1,1]:
        caja(p+Z*.137*s,.024,w-.044,.014,ambar)
    for j,c in enumerate(texto):
        if c==' ':continue
        x=(j-(len(texto)-1)/2)*.151
        for trazo in [glifos[c]]+extras.get(c,[]):
            for a,b in zip(trazo,trazo[1:]):
                u,v=punto(a,x),punto(b,x)
                normal=(v-u).normalized().cross(X)*.013
                cara([u+normal,v+normal,v-normal,u-normal],marfil)
        if c=='É':caja(punto(8,x)+Z*.029,.008,.033,.014,marfil)
def salon(id,nombre,pared,puerta,lamparaColor,tonos):
    # Todas las caras interiores quedan fuera del radio de órbita de la cámara.
    for a,b,d,w in [(X,Y,3.68,3.04),(-X,-Y,3.68,3.04),(Y,-X,3.04,3.68),(-Y,X,3.04,3.68)]:
        def bloque(x,y,z,l,h,g,c):
            caja(a*(d-x)+b*y+Z*z,g if a.x else l,l if a.x else g,h,c)
        bloque(0,0,1.63,2*w,3.32,.11,pared)
        bloque(.07,0,.44,2*w,.88,.042,puerta)
        for i in range(-10,11):
            bloque(.11,i*w/11,.41,.025,.82,.025,nogal)
        for alto,c in [(.11,nogal),(.78,ambar),(.87,madera),(.93,nogal),(2.44,nogal)]:
            bloque(.115,0,alto,2*w,.054,.067,c)
        for s in [-1,1]:
            bloque(.13,s*(w-.14),1.31,.19,2.61,.17,madera)
            # Persianas de madera y cristales del fondo.
            centro=s*w*.58
            bloque(.12,centro,1.60,1.12,1.23,.09,nogal)
            bloque(.18,centro,1.60,1.02,1.13,.042,'284055')
            for j in range(-4,5):
                bloque(.209,centro,1.59+j*.115,.96,.066,.033,puerta if j%3 else madera)
            bloque(.236,centro,1.59,.046,1.16,.028,nogal)
            bloque(.21,centro,.99,1.23,.082,.20,madera)
            planta(a*(d-.43)+b*(s*(w-.61)))
            lampara(a*(d-.92)+b*(s*.94)+Z*1.786,lamparaColor)
        guirnalda(a*(d-.29)+Z*2.37,b,w-.2,tonos)
        if a==X:
            bloque(.4,0,.51,2.92,.98,.49,nogal)
            bloque(.4,0,1.017,3.04,.083,.65,'bc6538')
            for i in range(-5,6):
                bloque(.67,i*.24,.55,.215,.74,.065,puerta)
                q=a*(d-.45)+b*(i*.245)+Z*1.06
                tubo(q,q+Z*.12,.042,.052,tonos[i%4],7)
                tubo(q+Z*.12,q+Z*.132,.052,.05,marfil,7)
            letrero(X*(d-.19)+Z*1.63-Y*.42,nombre,puerta)
        elif a==-X:
            for i in range(-3,4):
                q=a*(d-.22)+b*(i*.16)+Z*.28
                tubo(q,q+Z*1.48,.026,.012,marfil if i%2 else ambar,6)
            for z in [.31,1.34]:bloque(.25,0,z,1.38,.11,.16,madera)
        elif id==0:
            # Ventana al cerro con casas y luces.
            bloque(.12,0,1.52,1.87,1.10,.06,'283450')
            for i in range(11):
                for j in range(3):
                    y=(i-5)*.149
                    h=.97+.125*j+.05*(i%3)+.024*i
                    bloque(.19-.012*j,y,h,.137,.136,.031,tonos[(i+j)%4])
                    bloque(.21-.012*j,y+.02,h,.037,.041,.012,luz)
        elif id==1:
            # Toldo del puesto de frutas de la plaza de Alameda.
            for i in range(9):
                bloque(.34,(i-4)*.192,1.83,.192,.23,.48,marfil if i%2 else 'c43c34')
                for j in range(3):
                    q=a*(d-.32-j*.11)+b*((i-4)*.16)+Z*1.08
                    tubo(q,q+Z*.09,.077,.046,['fab940','70b643','e5592c'][i%3],7)
            bloque(.43,0,.85,1.81,.33,.57,madera)
        else:
            # Balcón con flores para San Antonio.
            bloque(.15,0,1.48,1.59,1.07,.06,'362336')
            for i in range(9):
                bloque(.37,(i-4)*.18,1.16,.04,.47,.046,marfil)
                q=a*(d-.41)+b*((i-4)*.18)+Z*1.36
                tubo(q,q+Z*.13,.064,.085,'e45429',7)
                for j in range(3):
                    u=q+b*((j-1)*.052)+Z*(.17+.055*(j%2))
                    tubo(u,u+Z*.059,.058,.037,'fa5582' if i%2 else 'f7ad31',6)
            bloque(.38,0,1.365,1.72,.064,.14,madera)
    pieza('Salon'+str(id))
    exportar('Salon'+str(id))
    bpy.data.objects['Salon'+str(id)].location.y=id*7
salon(0,'SILOÉ','b3543b','13565a','167760',['f3ad36','29a69c','dc4142','ffd992'])
salon(1,'ALAMEDA','da8a38','90342a','cc3c2d',['fff1ba','cb4732','f6b224','86bf47'])
salon(2,'SAN ANTONIO','b98474','553063','a84073',['ed6e8b','f0b950','5fa7af','ffe6a0'])
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        v=area.spaces.active
        v.shading.light='FLAT'
        v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,7,1.25)
        v.region_3d.view_distance=17
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Salones.blend'),compress=True)
