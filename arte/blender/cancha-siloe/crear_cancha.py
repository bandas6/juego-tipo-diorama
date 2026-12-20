"""Genera un diorama y un encuadre de tiro compartiendo las mismas piezas."""
import sys, runpy
from pathlib import Path
out = Path(__file__).resolve().parent
art = out.parents[2]/'prototipo'/'tejo-arcade'/'arte'
preview = '--prueba' in sys.argv
sys.argv = ['blender','--','--estilo','C'] + (['--prueba'] if preview else [])
lib = runpy.run_path(str(out.parent/'caja-tejo'/'crear.py'))
globals().update({k:v for k,v in lib.items() if not k.startswith('_')})
sc.name='01 · Patio de Siloé'
for c in (studio, group):
    for ob in list(c.objects): bpy.data.objects.remove(ob,do_unlink=True)
    bpy.data.collections.remove(c)
# La tinta se reserva para el blanco, así no se dibujan líneas alrededor de los planos transparentes.
target=collection('05 · Tinta del blanco')
for ob in list(sc.objects):
    if ob.type=='MESH': target.objects.link(ob)
lines.select_by_collection=True
lines.collection=target
lines.linestyle.thickness=1.1 if preview else 2.1
disc.location=(0,-2.68,.001)
rng.seed(61)
def paint(title,col,power=0):
    m=material(title,col)
    if power:
        b=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
        b.inputs['Emission Color'].default_value=rgb(col)
        b.inputs['Emission Strength'].default_value=power
    return m

mint=paint('Cal turquesa','159A92')
trim=paint('Verde botella','12404A')
cream=paint('Marfil','FFF1BE')
juice=paint('Mandarina','FF8435')
tiles=[paint('Baldosa '+str(i),c) for i,c in enumerate(('9D4836','BC6041','D4764E','B35039'))]
roof=paint('Teja esmaltada','BA3422')
soil=paint('Tierra de corte','733427')
leaf=[paint('Mango '+str(i),c) for i,c in enumerate(('125141','457631','8DB535','C6CB33','217954'))]
bulb=paint('Luz cálida','FFCF65',6)
lamp=paint('Ventana encendida','FF9B34',1.3)
cable=paint('Alambre','241833')
pale=paint('Silla plástica','F6DFBF')
teal=paint('Zócalo esmaltado','075865')
blueblack=paint('Pizarra','18373E')
coral=paint('Flor','F83355')
navy=paint('Estudio noche','191937')

def rod(name,p,q,r,mat,parent=None,n=10):
    v=Vector(q)-Vector(p)
    return cyl(name,(Vector(q)+Vector(p))*.5,r,v.length,mat,parent,0,v.to_track_quat('Z','Y').to_euler(),n)
def ball(name,loc,r,mat,parent=None,sub=1):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1,location=loc)
    o=bpy.context.object
    o.scale=r
    return finish(o,name,mat,parent)
def point(name,pos,energy,size=.18):
    data=bpy.data.lights.new(name,'POINT')
    data.energy=energy
    data.color=(1,.47,.14)
    data.shadow_soft_size=size
    ob=bpy.data.objects.new(name,data)
    collection.__globals__['group'].objects.link(ob)
    ob.location=pos
def text(name,body,pos,h,mat,parent=None,limit=1.55):
    data=bpy.data.curves.new(name,'FONT')
    data.body=body
    data.align_x='CENTER'
    data.align_y='CENTER'
    data.size=h
    data.extrude=.005
    data.offset=0
    data.space_character=1.06
    ob=bpy.data.objects.new(name,data)
    collection.__globals__['group'].objects.link(ob)
    ob.parent=parent
    ob.location=pos
    ob.rotation_euler=front
    data.materials.append(mat)
    bpy.context.view_layer.update()
    if ob.dimensions.x>limit:data.size*=limit/ob.dimensions.x
    return ob
collection('06 · Solar y carril')
box('Pedestal',(-.38,-1.47,-.33),(5.94,5.92,.18),trim,edge=.086)
box('Línea miel',(-.38,-1.47,-.245),(5.88,5.87,.045),gold,edge=.018)
box('Corte de tierra',(-.38,-1.47,-.15),(5.88,5.87,.21),soil,edge=.055)
box('Patio',(-.38,-1.47,-.075),(5.86,5.86,.085),walnut,edge=.035)
box('Carril de arena',(0,-1.74,-.025),(1.8,5.22,.05),sand,edge=.014)
# Módulos de ladrillo combinados en una sola malla para las aceras.
def pavement(x1,x2,y1,y2,cols,rows):
    vs=[]; fs=[];indices=[]
    for j in range(rows):
        for i in range(cols):
            x=x1+(x2-x1)*i/cols; y=y1+(y2-y1)*j/rows
            w=(x2-x1)/cols-.012; h=(y2-y1)/rows-.012
            k=len(vs)
            vs.extend((x+dx,y+dy,z) for z in (-.04,0) for dx,dy in ((0,0),(w,0),(w,h),(0,h)))
            fs.extend(tuple(k+i for i in f) for f in ((4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)))
            indices.extend([rng.randrange(4)]*5)
    o=mesh('Adoquines',vs,fs,tiles[0],edge=.006)
    for m in tiles[1:]:o.data.materials.append(m)
    for p,i in zip(o.data.polygons,indices): p.material_index=i
pavement(-3.27,-.92,-4.34,1.39,7,19)
pavement(.92,2.52,-4.34,1.39,5,19)
pavement(-.92,.92,.82,1.39,6,2)
for s in [-1,1]:
    for j in range(14):
        box('Borde del carril',(s*.9,-4.17+.37*j,.02),(.105,.363,.094),tiles[j%4],edge=.012)
box('Línea de tiro',(0,-3.59,.001),(1.69,.041,.003),cream,edge=0)
for i in range(5):
    star('Estrella de piso',((i-2)*.196,-3.91,.002),.063,cream,None)
box('Muro bajo',(.68,1.245,.404),(3.69,.175,.87),teal,edge=.027)
box('Remate',(.68,1.245,.86),(3.73,.21,.08),tiles[2],edge=.016)
for i in range(18):
    x=-1.13+.20*i
    mesh('Friso pintado',[(x,1.155,.77),(x+.097,1.155,.63),(x+.194,1.155,.77)],[(0,1,2)],(yellow,red,cobalt,cream)[i%4])
# Tienda de barrio
collection('07 · Tienda El Patio')
shop=empty('Tienda',(-2.13,.41,0),rot=(0,0,.12))
box('Fachada', (0,0,.94),(1.96,1.38,1.88),mint,shop,.034)
box('Zócalo',(0,-.696,.173),(1.94,.038,.34),trim,shop)
box('Hueco de atención',(0,-.708,1.01),(1.62,.055,.926),blueblack,shop)
for x in [-.84,.84]:
    box('Marco',(x,-.742,1.03),(.065,.1,1),woods[1],shop)
for z in [.705,1.085,1.45]:
    box('Repisa',(0,-.802,z),(1.68,.245,.042),beam,shop)
for j in range(2):
    for i in range(10):
        x=(i-4.5)*.142
        z=.73+j*.38
        tone=[red,blue,yellow,juice,leaf[1]][(i+2*j)%5]
        cyl('Gaseosa',(x,-.806,z+.08),.044,.16,tone,shop,.006,n=10)
        cyl('Etiqueta',(x,-.806,z+.085),.045,.055,cream,shop,n=10)
        cyl('Cuello',(x,-.806,z+.18),.021,.067,tone,shop,n=10)
        cyl('Tapa',(x,-.806,z+.217),.024,.012,red,shop,n=10)
box('Mostrador',(0,-.886,.325),(1.72,.4,.65),teal,shop,.018)
for i in range(11):
    box('Listón del frente',((i-5)*.149,-1.095,.324),(.133,.032,.62),mint,shop)
box('Barra',(0,-.89,.669),(1.84,.54,.076),beam,shop,.021)
for x in [-.74,.74]:
    box('Pilar',(x,-1.04,1.11),(.052,.052,.82),cream,shop)
box('Cubierta',(0,0,1.914),(2.21,1.61,.082),roof,shop,.023)
for i in range(18):
    x=(i-8.5)*.12
    rod('Teja',(x,-.81,1.958),(x,.81,1.958),.058,tiles[i%3+1],shop)
    col=cream if i%2 else red
    box('Toldo',(x,-.97,1.573),(.122,.69,.038),col,shop,.009,(.23,0,0))
    box('Faldón',(x,-1.293,1.44),(.122,.034,.127),col,shop,.014)
box('Aviso',(0,-.81,2.045),(1.81,.092,.425),trim,shop,.03)
box('Fondo del aviso',(0,-.865,2.045),(1.735,.022,.365),yellow,shop,.007)
text('Rótulo','EL PATIO',(0,-.888,2.045),.351,red,shop,1.42)
for x in [-.77,.77]:star('Estrella de aviso',(x,-.89,2.04),.072,blue,shop,front)
point('Luz del mostrador',(-2.02,-.71,1.26),13)
for i in range(2):
    x=-2.48+.64*i
    cyl('Butaco',(x,-1.09,.426),.173,.076,red,None,.02,n=24)
    for k in [-1,1]:
        for l in [-1,1]:
            rod('Pata',(x+k*.11,-1.09+l*.11,.01),(x+k*.077,-1.09+l*.077,.4),.021,walnut)
collection('08 · Sillas y tablero')
def chair(x,y,angle):
    p=empty('Silla',(x,y,.014),rot=(0,0,angle))
    box('Asiento',(0,0,.363),(.472,.447,.065),pale,p,.025)
    for s in [-1,1]:
        for t in [-1,1]:
            rod('Pata',(s*.216,t*.219,0),(s*.184,t*.173,.36),.027,pale,p)
        rod('Apoyo',(s*.213,-.161,.37),(s*.22,-.16,.565),.019,pale,p)
        box('Brazo',(s*.218,.008,.568),(.045,.404,.042),pale,p,.015)
    for k in range(-3,4):
        rod('Respaldo',(k*.072,.176,.367),(k*.072,.25,.806),.022,pale,p)
    box('Cabecera',(0,.25,.81),(.486,.064,.112),pale,p,.026)
chair(-2.87,-1.86,1.11)
chair(-2.81,-2.66,1.33)
chair(2.11,-2.16,-1.27)
board=empty('Tanteador',(2.05,-1.15,0),rot=(0,0,-.36))
for s in [-1,1]: box('Pie de tablero',(s*.218,0,.42),(.05,.05,.84),beam,board)
box('Marco de pizarra',(0,0,.824),(.714,.076,.52),beam,board,.016)
box('Pizarra',(0,-.045,.824),(.652,.028,.462),blueblack,board)
text('Puntaje','0 : 0',(0,-.063,.82),.225,cream,board)
collection('09 · Mango y materas')
def tree(x,y):
    trunk=empty('Mango',(x,y,0))
    rod('Tronco',(0,0,0),(-.08,.021,.85),.145,walnut,trunk)
    rod('Tronco',(-.08,.021,.8),(.085,.05,1.86),.111,walnut,trunk)
    for i in range(7):
        a=i*2.4
        pt=(.566*cos(a),.495*sin(a),1.75+(i%3)*.18)
        rod('Rama',(-.045,0,1.11),pt,.058,walnut,trunk)
        ball('Copa',pt,(.535,.44,.44),leaf[i%3],trunk,2)
        ball('Hojas',(pt[0]*1.25,pt[1]*1.25,pt[2]+.136),(.316,.353,.27),leaf[(i+1)%4],trunk)
        for j in range(3):
            ball('Mango maduro',(pt[0]+(j-1)*.10,pt[1]-.31,pt[2]-.31+.056*(j%2)),(.058,.047,.089),[juice,yellow][j%2],trunk,2)
    ball('Copa alta',(.08,.02,2.33),(.68,.68,.48),leaf[1],trunk,2)
    ball('Brote alto',(.085,-.03,2.56),(.48,.46,.34),leaf[2],trunk)
tree(1.72,.41)
def plant(x,y,size):
    p=empty('Matera',(x,y,.008))
    p.scale=(size,)*3
    cyl('Barro',(0,0,.119),.139,.234,tiles[1],p,.017,n=12)
    cyl('Borde',(0,0,.23),.161,.068,tiles[2],p,.009,n=12)
    cyl('Abono',(0,0,.266),.135,.012,walnut,p,n=12)
    for i in range(9):
        a=i*2.4
        q=ball('Hoja',(.10*cos(a),.10*sin(a),.377),(.066,.044,rng.uniform(.15,.29)),leaf[i%5],p)
        q.rotation_euler=(0,.86 if i%3 else .41,a)
    for i in [-1,0,1]:
        ball('Flor',(.085*i,0,.56-.08*abs(i)),(.05,.05,.069),coral,p)
for p in [(-3.01,-.71,1.11),(-1.63,-1.52,.8),(-3.03,-3.38,1.47),(-1.33,-3.87,.96),(2.27,-3.82,1.45),(1.84,-4.02,.8),(1.96,-2.95,.97),(-.89,.924,.83),(1.85,-.18,1.13)]:
    plant(*p)
collection('10 · Alumbrado y banderines')
def garland(p,q,count,drop,flags=True):
    start,end=Vector(p),Vector(q)
    def pt(t): return start.lerp(end,t)-Vector((0,0,drop*4*t*(1-t)))
    for i in range(count):
        a,b=pt(i/count),pt((i+1)/count)
        rod('Cable',a,b,.009,cable,n=6)
        if flags and i%2:
            v=pt((i+.5)/count)-Vector((0,0,.197))
            tri=mesh('Banderín',[a.lerp(b,.08),a.lerp(b,.92),v],[(0,1,2)],(yellow,cobalt,red,leaf[2])[(i//2)%4])
            tri.modifiers.new('Tela','SOLIDIFY').thickness=.004
        else:
            v=pt((i+.5)/count)
            rod('Rosca',v,v-Vector((0,0,.066)),.022,cable)
            ball('Bombillo',v-Vector((0,0,.091)),(.047,.047,.066),bulb,sub=2)
            if i%4==0:point('Luz de guirnalda',v-Vector((0,0,.15)),4)
for x,y,h in [(-1.81,-1.72,2.41),(2.14,-.6,2.54),(-1.74,-4.03,1.74),(2.35,-3.57,1.61)]:
    rod('Poste',(x,y,0),(x,y,h+.05),.036,woods[1])
    cyl('Anclaje',(x,y,.108),.068,.216,teal,edge=.01,n=12)
garland((-1.81,-1.72,2.41),(2.14,-.6,2.54),15,.11)
garland((-1.81,-1.72,2.41),(-1.74,-4.03,1.74),13,.303)
garland((2.14,-.6,2.54),(2.35,-3.57,1.61),13,.308)

# Materiales 2D en planos con UV recortadas. La mirada se dibuja en el shader.
collection('11 · Público')
def illustration(name,path,rect,points,flip=False,eyes=(),strength=1.04):
    im=bpy.data.images.load(str(art/path),check_existing=True)
    if not im.packed_file: im.pack()
    w,h=im.size
    x,y,dx,dy=rect
    u=(x/w,(x+dx)/w)
    if flip:u=u[::-1]
    top,bottom=1-y/h,1-(y+dy)/h
    m=bpy.data.materials.new(name)
    if not m.node_tree: m.use_nodes=True
    nt=m.node_tree
    nt.nodes.clear()
    def create(kind,x,y):
        n=nt.nodes.new('ShaderNode'+kind)
        n.location=x,y
        return n
    wire=nt.links.new
    img=create('TexImage',-540,330)
    img.image=im
    uv=create('TexCoord',-1100,-100)
    wire(uv.outputs['UV'],img.inputs['Vector'])
    color=img.outputs[0]
    if eyes:
        uvpx=create('VectorMath',-910,-95)
        uvpx.operation='MULTIPLY'
        uvpx.inputs[1].default_value=(w,h,1)
        wire(uv.outputs['UV'],uvpx.inputs[0])
        for i,(ex,ey,r) in enumerate(eyes):
            dist=create('VectorMath',-666,-i*215)
            dist.operation='DISTANCE'
            wire(uvpx.outputs[0],dist.inputs[0])
            dist.inputs[1].default_value=(ex,h-ey,0)
            test=create('Math',-440,-i*215)
            test.operation='LESS_THAN'
            wire(dist.outputs['Value'],test.inputs[0])
            test.inputs[1].default_value=r
            blend=create('MixRGB',-200+i*202,231)
            wire(test.outputs[0],blend.inputs[0])
            wire(color,blend.inputs[1])
            blend.inputs[2].default_value=rgb('15101D')
            color=blend.outputs[0]
    em=create('Emission',260,180)
    wire(color,em.inputs[0])
    em.inputs[1].default_value=strength
    mix=create('MixShader',510,320)
    wire(img.outputs[1],mix.inputs[0])
    wire(create('BsdfTransparent',260,0).outputs[0],mix.inputs[1])
    wire(em.outputs[0],mix.inputs[2])
    wire(mix.outputs[0],create('OutputMaterial',725,330).inputs[0])
    obj=mesh(name,points,[(0,1,2,3)],m)
    tex=obj.data.uv_layers.new()
    for i,co in enumerate([(u[0],bottom),(u[1],bottom),(u[1],top),(u[0],top)]):
        tex.data[i].uv=co
    obj.visible_shadow=False
    obj.visible_diffuse=False
    obj.visible_glossy=False
    return obj
cast=[
 ('El Flaco',(-1.19,-1.3),1.61,(24,8,295,992),[(216,116,8),(246,108,7)]),
 ('El Mono',(-.91,-.02),1.16,(374,164,342,835),[(550,352,9),(586,327,6)]),
 ('Don Gilberto',(.90,.13),1.41,(778,56,277,944),[(832,166,9),(889,179,10)]),
 ('Doña Marleny',(1.18,-1.34),1.29,(1120,107,414,893),[(1322,295,10),(1395,278,9)])]
for name,(x,y),height,rect,eyes in cast:
    w=height*rect[2]/rect[3]*.5
    actor=illustration(name,'grada.png',rect,[(-w,0,0),(w,0,0),(w,0,height),(-w,0,height)],name=='Doña Marleny',eyes)
    lift=.07 if name in ('El Mono','Don Gilberto') else 0
    if lift:
        box('Escalón',(x,y,lift/2),(.5,.32,lift),tiles[2],edge=.012)
    actor.location=(x,y,lift-.018)
    actor.rotation_euler.z=.39 if x<0 else .024
    ball('Sombra de '+name,(x,y,.002+lift),(w*.93,.084,.006),shadow,sub=2)
collection('12 · Cámaras y luces')
area('Luz de atardecer',(-3.5,-3,5.9),395,(1,.60,.38),3.7)
area('Luz del cielo',(3.8,-1.9,4.8),367,(.46,.55,1),3.8)
area('Luz de borde',(0,3.3,5.2),790,(1,.48,.18),3)
point('Luz de la caja',(0,-.87,1.45),21,.35)
sc.world.color=(.087,.078,.205)
hero=camera('Diorama',(2.73,-10.6,7.67),(-.4,-1.43,.65),50)
hero.data.type='ORTHO'
hero.data.ortho_scale=8.34
play=camera('Primer tiro',(0,-4.65,1.58),(0,0,.47),40)
play.data.sensor_fit='HORIZONTAL'
sc.camera=hero
sc.render.resolution_x=1460
sc.render.resolution_y=1380
sc.cycles.samples=4 if preview else 18
sc.render.resolution_percentage=45 if preview else 100
sc.render.filepath='//Diorama.png'
second=sc.copy()
second.use_fake_user=True
second.name='02 · Vista de tiro'
second.camera=play
second.render.resolution_x=960
second.render.resolution_y=1920
second.render.filepath='//Primer-tiro.png'
# Telón de Siloé: solo el paisaje del fondo ya usado en el prototipo.
back=collection('13 · Telón de juego')
sky=illustration('Lomas de Cali','siloe.png',(0,0,887,369),[(-20.65,5,-.28),(4.85,5,-.28),(4.85,5,8.05),(-20.65,5,8.05)],strength=.92)
sc.collection.children.unlink(back)
second.collection.children.link(back)
collection('14 · Piso de presentación')
box('Estudio',(-.38,-1,-.45),(130,130,.06),navy,edge=0)
for screen in bpy.data.screens:
    for region in screen.areas:
        if region.type=='VIEW_3D':
            view=region.spaces.active
            view.region_3d.view_perspective='CAMERA'
            view.camera=hero
            view.overlay.show_overlays=False
bpy.ops.object.select_all(action='DESELECT')
if not preview:
    bpy.ops.wm.save_as_mainfile(filepath=str(out/'Cancha-Siloe.blend'))
for scene in [sc,second]:
    scene.render.filepath=str(out/(('prueba-' if preview else '')+scene.render.filepath[2:]))
    bpy.ops.render.render(write_still=True,scene=scene.name)

