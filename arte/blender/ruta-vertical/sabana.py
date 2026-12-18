"""Finca del telar y Bogotá. mapas.py -- D --unity --vida --sabana"""
group('Entre montañas · la Sabana')
def oveja(p,r):
    for j in [-1,1]:
        for k in [-1,1]:
            a=p+V((j*.47,k*.27,0))*r
            rod(a,a+Z*.63*r,.12*r,ink,6)
    for j in range(7):
        a=p+V((cos(tau*j/7)*.51,sin(tau*j/7)*.22,.87+.12*(j%2)))*r
        orb(a,r*.57,cream)
    q=p+V((.86,-.33,.9))*r
    orb(q,(.53*r,.48*r,.53*r),'502a3c')
    for j in [-1,1]:
        orb(q+V((j*.47,0,.27))*r,(.27*r,.17*r,.15*r),'3c2738')
        orb(q+V((j*.21,-.409,.03))*r,.091*r,'fff5c0')
    orb(q+Z*.45*r,(r*.52,r*.46,r*.23),cream)

item('La ovejita del telar')
rod(Z*0,Z*.05,.203,ink,20)
rod(Z*.05,Z*.073,.202,yellow,20)
oveja(V((-.02,0,.074)),.132)
guardar('Ovejita',0,0)

item('Camino de montaña')
linea=[(0,2202),(42,2300),(142,2390),(71,2450),(-68,2512),(-117,2596),(-33,2661),
       (0,2730),(100,2807),(157,2905),(56,2970),(-62,3028),(-153,3110),(-73,3176),(0,3230)]
pista=curve([world(x,s) for x,s in linea],18)
ruta=[(q.x,q.y*g) for q in pista]
with (dest/'CaminoSabana.bytes').open('wb') as f:
    for q in pista:f.write(struct.pack('<ff',q.x,q.y))
# Planos de cordillera y cielo detrás de la capital
for j,(s,c) in enumerate([(3900,'84bada'),(3482,'536880'),(3435,'426479'),(3370,'245366')]):
    d=-410+73*j
    for x in range(-330,320,20):
        def alto(k):return s if j==0 else s+44*sin(.022*k+j)+sin(.076*k)*10
        face([px(x,3110,d),px(x+20,3110,d),px(x+20,alto(x+20),d),px(x,alto(x),d)],c)
for i in range(18):
    x=R.uniform(-220,220);s=R.uniform(3460,3610)
    for j in range(3):placard(x+9*j,s+3*j,-382,24-4*j,4,'fff3cf',2)
for s in range(2330,3340,30):
    for x in range(-270,270,30):
        c=R.choice(['6da746','589145','659646','6eab68']) if s<3070 else R.choice(['366660','486d68'])
        if 2500<s<2640 and x>=60:c=R.choice(['3298a2','48bbc3'])
        a=world(x,s,-1)
        face([a,a+V((30,0,0)),a+V((30,30/g,0)),a+V((0,30/g,0))],c)
for k,z,c in [(20,0,shadow),(18,.21,'f6c084'),(16,.36,'8c5351'),(14,.55,'534362')]:ribbon(pista,k,z,c)
d=0
for j,q in enumerate(pista[1:]):
    d+=(q-pista[j]).length
    if d>16:ellipse(q+Z*1.3,3.6,3.6,yellow,9);d=0
for s in range(2365,3155,38):
    if abs(s-2790)<120:continue
    for x in range(-213,224,54):
        if dist(x,s,ruta)<46**2 or (2490<s<2680 and x>47):continue
        if s>2940 and R.random()<.66:home(x,s,35,.18,True)
        elif R.random()<.65:tree(x,s,R.uniform(13,23),1,False,True)
        else:oveja(world(x,s,0),R.uniform(6,10))
def cerca(x,s):
    for j in range(6):
        a=world(x+13*j,s,2)
        rod(a,a+Z*16,2.2,cream,5)
        if j<5:rod(a+Z*10,a+V((13,0,10)),1.8,teja,5)
def casona(x,s,k):
    a=world(x,s,3)
    block(a,170*k,61*k,85*k,cream)
    for i in range(-2,3):
        b=a+V((i*32,-32,0))*k
        block(b,26*k,5*k,65*k,'176452')
        block(b+V((0,-3,5))*k,18*k,3*k,51*k,oil)
        if i:
            block(b+V((0,-5,4))*k,31*k,3*k,21*k,cream)
            for j in range(5):orb(b+V((j*5-10,-9,25))*k,3.5*k,petals[j%4])
    for i in range(-13,14):
        a=world(x+i*7*k,s,3)
        for j in [-1,1]:rod(a+Z*113*k,a+V((0,j*48,82))*k,5*k,'b74528',6)
    for i in [-1,1]:block(world(x+84*i*k,s-25*k,1),6*k,6*k,87*k,'934026')
hill(0,2767,157,138,'e5ae64')
casona(0,2813,1.06)
for j in [-1,1]:
    tree(133*j,2802,29,3,True)
    cerca(-119 if j<0 else 39,2737)
    for k in range(2):oveja(world(j*(69+34*k),2712+5*k,3),12)
for i in range(4):
    x=-66+23*i
    for k in range(6):block(world(x,2775,32+k*6),19,4,6,[['c52c4b','ffbf28','61235c'],['268a91','ffd888','083448']][i%2][k%3])
for j in range(5):orb(world(62+j*5,2768,12+j%2*10),10,petals[j%4])
# Torres de ladrillo, cerro con santuario y transporte rojo
for i in range(-5,6):
    x=i*43
    if 1<=i<=3:continue
    pisos=R.randint(4,9)
    a=world(x,3310,2)
    block(a,41,37,17*pisos,'af5141' if i%2 else '396383')
    block(a+Z*(17*pisos),43,36,5,cream)
    for j in range(pisos):
        for k in range(3):block(a+V((k*12-12,-20,5+17*j)),8,3,9,oil if R.random()<.8 else cream)
orb(world(95,3330,8),(101,75,118),'28634a')
a=world(95,3330,117)
block(a,62,32,34,cream)
block(a+Z*30,66,36,7,teja)
block(a+Z*37,20,20,26,cream)
block(a+Z*62,24,23,6,teja)
block(a+Z*68,3,4,15,cream);block(a+Z*76,13,4,3,cream)
hill(0,3279,156,118,'dc8754')
for i in range(7):block(world(0,3233+i*12,2),244,19,1,'ffc587' if i%2 else 'eda368')
for j in [-1,1]:tree(j*133,3244,20,3,True)
for x in [-71,-3]:
    a=world(x,3288,6)
    block(a,66,31,33,'ce2836')
    block(a+Z*32,66,31,5,cream)
    for k in range(4):block(a+V((k*16-24,-16,14)),14,3,15,oil)
    for k in [-1,1]:rod(a+V((k*21,-12,2)),a+V((k*21,-18,2)),6,ink,10)
guardar('Sabana',0,0)

item('Faroles y luciérnagas')
for s in [110,205,320,665,1160,1680,2206,2726,3238]:
    x0=-106 if s==110 or s==320 else 115 if s==205 else 0
    for signo in [-1,1]:
        p=world(x0+signo*(52 if x0 else 108),s,3)
        rod(p,p+Z*49,1.75,ink,6)
        rod(p+Z*47,p+Z*50,6,ink,6)
        rod(p+Z*62,p+Z*70,9,ink,6,1)
        tramo(0)
        rod(p+Z*50,p+Z*62,5,'ffe379',7,7)
        tramo(22)
for s in range(28,3300,24):
    for j in [-1,1]:
        p=world(j*R.uniform(55,205),s,R.uniform(26,89))
        orb(p,1.9,yellow)
tramo(23)
guardar('Faroles',0,0)
sc.name='La Sabana · Cucunubá y Bogotá'
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Sabana.blend'),compress=True)
