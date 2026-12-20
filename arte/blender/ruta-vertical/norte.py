"""Segunda pieza del diorama. Ejecutar mapas.py -- D --unity --norte."""
from exportar import exportar
sky()
flush()
for ob in col.objects:
    ob.location.y+=1560/g
group('02 · Del Quindío al valle de Aburrá')
item('Laderas de café y corredores verdes')
linea=[(-4,660),(-60,727),(-84,820),(22,912),(100,982),(46,1064),(-23,1147),
       (-120,1216),(-152,1297),(-44,1365),(68,1437),(31,1510),(-25,1577),
       (18,1667),(131,1716),(150,1790),(74,1870),(-59,1934),(-111,2010),(-26,2112),(0,2202)]
road=curve([world(x,s) for x,s in linea],17)
ruta=[(q.x,q.y*g) for q in road]
prev=None
for s in range(752,2353,20):
    row=[]
    for x in range(-260,261,20):
        d=sqrt(dist(x,s,ruta))
        z=min(1,max(0,(d-31)/70))*R.uniform(2,38) if min(abs(s-t) for t in (1230,1750,2270))>105 else 0
        c=mix('69a43a' if s<1480 else '287c64','244050',z/52)
        row.append((world(x,s,z-1),mul(c,R.uniform(.84,1.17))))
        i=len(row)-1
        if i and prev:
            for tri in [(prev[i-1],prev[i],row[i]),(prev[i-1],row[i],row[i-1])]:
                face([p for p,_ in tri],[k for _,k in tri])
    prev=row
item('Calzada y lunares')
for k,z,c in [(20,0,shadow),(18,.21,'f6c084'),(16,.36,'8c5351'),(14,.55,'534362')]:
    ribbon(road[29:],k,z,c)
last=0
for i in range(30,len(road)):
    last+=(road[i]-road[i-1]).length
    if last>16:
        ellipse(road[i]+Z*1.2,3.6,3.6,yellow,10)
        last=0
item('Cafetales y pueblos')
for s in range(795,2200,32):
    if min(abs(s-t) for t in (1230,1750))<113:continue
    for x in range(-215,216,46):
        x+=R.uniform(-11,11)
        if dist(x,s,ruta)<45**2:continue
        if s>1870 or (s>1350 and R.random()<.33):
            home(x,s,R.uniform(22,38),R.uniform(-.28,.28),s>1870)
        else:tree(x,s,R.uniform(12,22),5,R.random()<.08,R.random()<.32)
for x,s in [(145,820),(-132,971),(-91,1060),(105,1105),(145,1342)]:
    coffee(x,s,54)

def jardin(x,y,r,c):
    p=world(x,y,3)
    rod(p,p+Z*r,r*.67,'be482f',9,r)
    rod(p+Z*r,p+Z*r*1.22,r*1.1,'ff9341',9)
    for j in range(5):
        q=p+V((cos(j*2.4),sin(j*2.4),2))*r*.8
        orb(q,.69*r,'217a48')
        orb(q+Z*r*.47,.48*r,c)

def local(s,taller=False):
    group('04 · El pasaje de Vera' if taller else '03 · El mirador de Mauro')
    item('Patio y andenes')
    fondo='6e4281' if taller else '116269'
    color='ea5396' if taller else 'f04225'
    hill(0,s-27,143,121,'be7759' if taller else 'da923f')
    for j in range(8):
        block(world(0,s-72+j*10,2),200,15,1,'e3a978' if j%2 else 'f6bf84')
    item('Taller de loza' if taller else 'Terraza del cafetal')
    block(world(0,s+28,3),190,72,89,'fff0c4' if taller else 'ffbe38')
    block(world(0,s-10,3),191,5,20,fondo)
    for x in [-63,0,63]:
        z=3 if x==0 else 30
        block(world(x,s-11,z),40,5,68 if x==0 else 38,fondo)
        block(world(x,s-14,z+3),30,4,61 if x==0 else 30,'51253f' if not x else '183348')
        for j in [-1,1]:
            block(world(x+10*j,s-16,z+6),4,4,48 if not x else 25,'eb8051' if taller else '1db594')
        block(world(x,s-18,68),45,7,4,color)
    for i in range(-15,16):
        x=i*6.7
        rod(world(x,s-27,87),world(x,s+26,115),4.7,'b34c38' if taller else '436b86',7)
        rod(world(x,s+26,115),world(x,s+62,90),4.7,'963738' if taller else '3f586f',7)
        if taller:
            c='fff5b7' if i%4<2 else color
            rod(world(x,s-15,75),world(x,s-44,64),4.7,c)
            orb(world(x,s-44,63),(4.7,4,6),c)
    # Macetas altas de barro y los dos tonos del balcón identifican cada entrada.
    for x in [-73,73]:
        block(world(x,s-17,71),29,7,6,fondo)
        for j in [-1,0,1]:
            jardin(x+j*9,s-17,4,petals[j])
    for x in [-97,97]:
        block(world(x,s-39,3),6,7,82,fondo)
        for j in range(4):
            jardin(x*.78,s-32-j*11,6,petals[j])
    if not taller:
        for x in [-52,52]:
            for j in range(7):block(world(x+7*j-21,s-56,3),3,3,21,fondo)
            block(world(x,s-56,23),49,5,4,'ff522c')
    else:
        for i in range(5):
            p=world(-50+i*23,s-38,4)
            r=7+i%3
            rod(p,p+Z*15,6,['ff8341','1eb6ab','6743a1'][i%3],12,r)
            rod(p+Z*15,p+Z*18,r+2,cream,12)
            ellipse(p+Z*18.5,r-1,r-1,ink)
    for x in [-154,154]:
        home(x,s+25,82,.06 if x>0 else -.08)
        tree(x,s-46,28,1,True)
        if not taller:palm(x*1.1,s+49,128)
    for i in range(20):
        x=i*12-114
        p=world(x,s-43,91+.0015*x*x)
        rod(p,p+V((12,0,.036*x)),.85,ink,4)
        face([p,p+V((9,0,0)),p+V((4,0,-13))],[yellow,'27cdc3','ff5962',cream][i%4])

local(1230)
local(1750,True)
group('05 · Medellín')
item('Ladrillos de la ladera')
for i in range(-4,5):
    for j in range(2):
        x=49*i
        p=world(x,2318-j*37,1)
        pisos=R.randint(4,7)-j*2
        block(p,45,44,15*pisos,R.choice(['e45535','ffc767','bd463e','ff8f38']))
        for k in range(pisos):
            for l in [-1,0,1]:
                block(p+V((l*13,-23,15*k+3)),7,2,8,R.choice([oil,ink,cream]))
        block(p+Z*15*pisos,47,46,3,ink)
item('Plaza de flores y estación del cable')
hill(0,2232,165,110,'ffa856')
for x in [-118,118]:
    palm(x,2195,117)
    for j in range(5):jardin(x*.8,2195+j*14,10,petals[j%4])
    for i in range(5):
        block(world(x*.45,2203+i*10,2),104,15,1,'f7b779' if i%2 else 'ffce88')
    rod(world(x,2254,1),world(x,2254,145+x*.2),4,oil)
for y in [2249,2260]:
    rod(world(-260,y,93),world(260,y,197),1.4,ink)
item('Cabinas del cable')
for x in [-71,42,148]:
    p=world(x,2254,145+x*.2)
    rod(p,p-Z*13,2,ink)
    block(p-Z*48,37,31,36,'f6ba22')
    block(p-Z*38,39,33,18,oil)
    for i in [-1,1]:block(p+V((8*i,-17,-35)),10,2,12,'80dbdf')
    block(p-Z*17,41,35,6,cream)
flush()['efecto']=10
flush()
cam=bpy.data.cameras.new('Camino del norte')
cam.type='ORTHO';cam.clip_end=4800;cam.ortho_scale=750
camera=bpy.data.objects.new(cam.name,cam);sc.collection.objects.link(camera);sc.camera=camera
camera.rotation_euler=(atan2(h,g),0,0)
for i,s in enumerate([1230,1750,2270]):
    camera.location=world(0,s)+camera.rotation_euler.to_matrix()@Z*1900
    camera.keyframe_insert(data_path='location',frame=i*96+1)
sc.frame_set(1)
if '--solo-malla' not in args:
    bpy.ops.wm.save_as_mainfile(filepath=str(base/'RutaNorte.blend'),compress=True)
exportar(sc,dest,road,True)
