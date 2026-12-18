"""Inventario de la ruta. Usar mapas.py -- D --unity --vida.
Los pivotes son locales. El canal alfa identifica articulaciones en VidaRuta.shader.
"""
group('Vida · carretera y plazas')
def guardar(nombre,x,y):
    obj=flush()
    m=obj.data
    tinta=m.color_attributes['Tinta'].data
    vs,ids={},[]
    for tri in m.loop_triangles:
        for k,l in zip(tri.vertices,tri.loops):
            p=m.vertices[k].co
            rgb=tuple(round(a*255) for a in tinta[l].color_srgb[:3])
            marca=next((e for n,e in grupos if k<n),0)
            v=struct.pack('<fff4B',p.x,p.z,p.y,*rgb,marca)
            ids.append(vs.setdefault(v,len(vs)))
    nombre='Ruta'+nombre
    print(nombre,len(vs),len(ids)//3,'triángulos')
    with (dest/(nombre+'.bytes')).open('wb') as f:
        f.write(struct.pack('<4sII',b'CAL1',len(vs),len(ids)))
        f.writelines(vs)
        f.write(struct.pack('<%dI'%len(ids),*ids))
    obj.location=V((x,y,0))
    grupos.clear()
grupos=[]
def tramo(marca):grupos.append((len(verts),marca))
if '--sabana' in args:
    archivo=base/'sabana.py'
    exec(compile(archivo.read_text(encoding='utf8'),str(archivo),'exec'),globals())
    raise SystemExit(0)
def caja(x,y,z,a,b,d,c):block(V((x,y,z)),a,b,d,c)
def eje(x,y,z):return V((x,y,z))
def flor(p,r,c):
    for k in range(5):
        orb(p+V((cos(k*tau/5),0,sin(k*tau/5)))*r*.67,r*.52,c)
    orb(p+V((0,-.42*r,0)),.46*r,yellow)
def carro(bus):
    item('Chiva de verbena' if bus else 'Camioneta de naranjas')
    color='ef3228' if bus else '12bcaa'
    largo=40 if bus else 33
    ellipse(Z*.22,12,largo*.63,'382444')
    caja(0,0,3,18,largo,4,ink)
    caja(0,0,6,19,largo,6,color)
    caja(0,0,7,19.4,largo+.3,2,yellow)
    for j in [-1,1]:
        for k in [-1,1]:
            p=eje(8*j,k*(largo*.5-7),4.1)
            rod(p,p+eje(3*j,0,0),4.1,ink,10)
            rod(p+eje(3*j,0,0),p+eje(3.5*j,0,0),2.1,cream,8)
        caja(j*6.6,largo*.5,7,3.6,1,3,cream)
        caja(j*6.6,-largo*.5,5,4,1,2,'fa5146')
    caja(0,largo*.5,5,8,1,4,oil)
    caja(0,largo*.5,3,21,2,2,cream)
    if bus:
        caja(0,-2,11,19.6,35,2,'0db997')
        caja(0,-2,13,18,34,8,oil)
        for j in [-1,1]:
            for i in range(5):caja(j*9,-18+i*8,12,1.8,1.6,10,yellow)
            caja(j*5,15,14,7,1,5,'80dbdf')
        caja(0,-2,21,21,37,2,cream)
        caja(0,-2,23,21,37,1.4,'016dc4')
        for j in [-1,1]:
            caja(j*9,-3,24,1.4,33,3,yellow)
            for k in [-14,8]:
                caja(j*5,k,24,6,6,4,'e78726' if j<0 else 'dd3432')
        for k in [-12,11]:caja(0,k,28,18,1,1,cream)
        caja(0,-3,24,14,10,4,'19bc76')
        caja(0,-3,28,2,10,1,yellow)
    else:
        caja(0,6,11,17,12,7,oil)
        caja(0,12,12,14,1,5,'86efdf')
        caja(0,6,18,19,14,2.5,cream)
        caja(0,-8,12,18,15,2,'8d4428')
        for j in [-1,1]:caja(j*9,-8,12,1.1,16,4,'ffb325')
        for j in range(4):
            for k in range(3):
                p=eje(4*j-6,-12+k*4,15)
                orb(p,2.6,'ff8a12' if (j+k)%3 else yellow)
                if (j+k)%2:orb(p+Z*2,(1.9,1,1),'65982c')
    guardar('Chiva' if bus else 'Frutera',-58 if bus else -22,52)
carro(True)
carro(False)

def vecino(i):
    item(['Recogedor de café','Vendedora de flores','Repartidor'][i])
    piel=['a65332','7a3a2e','d57a4b'][i]
    camisa=[yellow,'f44379','16b9b5'][i]
    ellipse(Z*.15,8,4,'713b40')
    tramo(0)
    for j in [-1,1]:
        a=eje(j*2.4,0,2.5)
        rod(a,a+Z*9,2,'283451',7)
        orb(a+eje(0,-1,-.9),(2.4,3.6,1.7),ink)
        tramo(11 if j<0 else 12)
        a=eje(j*5,0,18)
        rod(a,a+eje(j*1.7,0,-6),2.25,camisa,7,1.7)
        orb(a+eje(j*1.7,0,-7),1.8,piel)
        tramo(18 if j<0 else 17)
    rod(Z*9,Z*20,5.3,camisa,9,4.8)
    rod(Z*10,Z*12,5.45,oil,9)
    if i==1:rod(Z*6,Z*13,7,'76205a',10,4.8)
    orb(Z*25,(6.4,6,6.4),piel)
    orb(eje(0,1.3,28),(7,6,5),ink)
    for j in [-1,1]:
        orb(eje(j*2.8,-5.3,25),(1.1,.75,1.45),ink)
        orb(eje(j*5.7,0,25),1.25,piel)
    orb(eje(0,-5.65,22.5),(1.45,.5,.52),cream)
    if i==0:
        rod(Z*29,Z*30.5,9,cream,12)
        rod(Z*30,Z*35,5.8,cream,9,4.3)
        rod(Z*30,Z*32,6,ink,10)
        caja(0,-5,10,7,4,6,'9a502e')
        for x in [-2,0,2]:orb(eje(x,-5,16),1.4,'e83b2f')
    elif i==1:
        orb(eje(0,2,33),4.5,ink)
        flor(eje(5,-4,29),2.6,cream)
        for k in range(7):
            flor(eje(7*sin(k*2.4),5.6,19+7*cos(k*2.4)),3.3,petals[k%4])
    else:
        rod(Z*28,Z*32,7,'1786cf',10,5)
        orb(eje(0,-5,28),(6,5,1),yellow)
        caja(0,5,11,10,6,9,'d24622')
        caja(0,6,18,11,6,2,yellow)
    guardar(['Cafetero','Florista','Mensajero'][i],18+27*i,46)
for i in range(3):vecino(i)

item('Puesto de tinto')
ellipse(Z*.12,18,9,'733b42')
caja(0,0,2,23,12,12,'cb5127')
caja(0,0,13,26,14,2,yellow)
for j in [-1,1]:
    rod(eje(j*10,0,6),eje(j*10,-7,6),5,ink,10)
    rod(eje(j*10,-7,6),eje(j*10,-8,6),2.4,cream,9)
rod(eje(0,4,15),eje(0,4,40),.9,oil,6)
for k in range(12):
    p=eje(0,4,41)
    a,b=[eje(19*cos(i*tau/12),19*sin(i*tau/12),-7) for i in (k,k+1)]
    c='ef374e' if k%2 else cream
    face([p,p+a,p+b],c)
    face([p+a,p+b,p+b-Z*3,p+a-Z*3],mul(c,.83))
for x in [-6,0,6]:
    rod(eje(x,-4,15),eje(x,-4,20),2,cream,7,2.7)
    ellipse(eje(x,-4,20.1),2.3,2.3,'572835')
tramo(0)
for k in range(3):
    orb(eje(-6,-4,21),(1.5,1.5,2.1),cream)
    tramo(13+k)
guardar('Tinto',-50,-15)
item('Mariposa amarilla')
rod(-Z,Z*2,.54,ink,5)
tramo(0)
for j in [-1,1]:
    for k in [-1,1]:
        p=eje(j*3,2*k,0)
        ellipse(p,3.6 if k==1 else 2.5,2.6,ink,7)
        ellipse(p+Z*.2,3 if k==1 else 2,2.1,yellow if k==1 else 'ff873e',7)
    tramo(16)
guardar('Mariposa',0,-8)
sc.name='Vida · piezas de la ruta vertical'
bpy.ops.wm.save_as_mainfile(filepath=str(base/'VidaRuta.blend'),compress=True)
