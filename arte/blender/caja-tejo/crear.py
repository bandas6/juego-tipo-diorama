"""Modelo de tejo de Siloé. Ejecutar en segundo plano, con --factory-startup."""
import bpy, math, random, sys, argparse
from mathutils import Vector
from pathlib import Path
from math import pi, sin, cos, radians, sqrt

base = Path(__file__).resolve().parent
args = argparse.ArgumentParser()
styles={'A':'A-Caricatura','B':'B-Artesanal','C':'C-Hibrida'}
args.add_argument('--estilo', choices=styles, required=True)
args.add_argument('--prueba', action='store_true')
args.add_argument('--solo-modelo', action='store_true')
opt = args.parse_args(sys.argv[sys.argv.index('--')+1:])
toon = opt.estilo == 'A'
hybrid = opt.estilo == 'C'
label = styles[opt.estilo]
if not bpy.app.background:
    raise RuntimeError('Ejecutar desde la terminal en una instancia nueva de Blender.')
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
bpy.context.preferences.filepaths.save_version=0
sc.name = 'Siloé · '+label
sc.render.engine='CYCLES'
sc.cycles.device='CPU'
sc.cycles.samples = 5 if opt.prueba else 24
sc.cycles.use_denoising=True
sc.cycles.max_bounces=4
sc.cycles.diffuse_bounces=2
sc.cycles.preview_samples=12
sc.render.resolution_x=1440
sc.render.resolution_y=1200
sc.render.resolution_percentage=50 if opt.prueba else 100
sc.render.image_settings.file_format='PNG'
sc.render.image_settings.color_mode='RGB'
sc.render.use_file_extension=True
sc.view_settings.view_transform='AgX'
sc.view_settings.look='AgX - Medium High Contrast'
sc.unit_settings.system='METRIC'
sc.world=bpy.data.worlds.new('Luz ambiente')
sc.world.color=(.25,.29,.42)
rng=random.Random(31)

def rgb(hexcode):
    def linear(v):
        return v/12.92 if v<=.04045 else ((v+.055)/1.055)**2.4
    return tuple(linear(int(hexcode[i:i+2],16)/255) for i in (0,2,4))+(1.,)

def material(name, color, kind='', dark=None, rough=.48, metal=0, paper_fold=False):
    m=bpy.data.materials.new(name)
    m.diffuse_color=rgb(color)
    if not m.node_tree: m.use_nodes=True
    nodes=m.node_tree.nodes
    links=m.node_tree.links
    nodes.clear()
    def node(nt,x,y):
        n=nodes.new('ShaderNode'+nt)
        n.location=x,y
        return n
    def wire(a,b): links.new(a,b)
    output=node('OutputMaterial',930,150)
    p=node('BsdfPrincipled',600,150)
    wire(p.outputs[0],output.inputs['Surface'])
    p.inputs['Base Color'].default_value=rgb(color)
    p.inputs['Roughness'].default_value=rough
    p.inputs['Metallic'].default_value=metal
    if kind=='studio': return m
    if toon or (hybrid and paper_fold):
        normal=node('NewGeometry',-660,250)
        dot=node('VectorMath',-450,250)
        dot.operation='DOT_PRODUCT'
        dot.inputs[1].default_value=(-.49,-.38,.78)
        wire(normal.outputs['Normal'],dot.inputs[0])
        ramp=node('ValToRGB',-170,250)
        ramp.color_ramp.interpolation='CONSTANT'
        stops=ramp.color_ramp.elements
        stops.remove(stops[1])
        for i,(pos,k) in enumerate([(0,.32),(.25,.60),(.69,.86)]):
            stop=stops.new(pos) if i else stops[0]
            stop.color=tuple(k*c for c in rgb(color)[:3])+(1.,)
        wire(dot.outputs['Value'],ramp.inputs[0])
        wire(ramp.outputs[0],p.inputs['Base Color'])
        wire(ramp.outputs[0],p.inputs['Emission Color'])
        p.inputs['Emission Strength'].default_value=.14
        p.inputs['Specular IOR Level'].default_value=.09 if not metal else .3
        p.inputs['Roughness'].default_value=.65 if not metal else .32
    elif kind:
        coords=node('TexCoord',-1200,100)
        scale=node('VectorMath',-990,100)
        scale.operation='MULTIPLY'
        # Ejes locales para las vetas de los largueros y tablones.
        vec={'tablón':(6,5,1.4),'viga':(1.5,6,5),'lateral':(5,1.6,6),
             'arcilla':(1,1,.2),'arena':(1,1,.1),'acero':(1,1,2)}[kind]
        scale.inputs[1].default_value=vec
        wire(coords.outputs['Generated'],scale.inputs[0])
        noise=node('TexNoise',-725,230)
        noise.inputs['Scale'].default_value={'acero':48,'arcilla':8,'arena':13}.get(kind,4)
        noise.inputs['Detail'].default_value=5
        noise.inputs['Roughness'].default_value=.62
        noise.inputs['Distortion'].default_value=.18 if kind!='acero' else .01
        wire(scale.outputs[0],noise.inputs[0])
        ramp=node('ValToRGB',-360,300)
        a,b=ramp.color_ramp.elements
        a.position=.29
        a.color=rgb(dark or color)
        b.position=.68
        b.color=rgb(color)
        wire(noise.outputs['Fac'],ramp.inputs[0])
        wire(ramp.outputs[0],p.inputs['Base Color'])
        grain=node('TexNoise',-360,-160)
        grain.inputs['Scale'].default_value={'arcilla':148,'arena':290,'acero':100}.get(kind,16)
        grain.inputs['Detail'].default_value=3
        wire(scale.outputs[0],grain.inputs[0])
        bump=node('Bump',240,-155)
        bump.inputs['Strength'].default_value=.29 if kind!='acero' else .13
        bump.inputs['Distance'].default_value={'arcilla':.007,'arena':.004,'acero':.00045}.get(kind,.0018)
        wire(grain.outputs['Fac'],bump.inputs['Height'])
        wire(bump.outputs[0],p.inputs['Normal'])
    return m

def collection(name):
    global group
    group=bpy.data.collections.new(name)
    sc.collection.children.link(group)
    return group

def finish(obj,name,mat,parent=None,edge=0):
    obj.name=name
    if group not in obj.users_collection:
        for c in list(obj.users_collection): c.objects.unlink(obj)
        group.objects.link(obj)
    if parent: obj.parent=parent
    if mat: obj.data.materials.append(mat)
    if edge:
        b=obj.modifiers.new('Cantos redondeados','BEVEL')
        b.width=edge
        b.segments=3
        b.harden_normals=True
        b.angle_limit=radians(24)
        w=obj.modifiers.new('Normales','WEIGHTED_NORMAL')
        w.keep_sharp=True
    return obj

def empty(name,loc=(0,0,0),parent=None,rot=(0,0,0)):
    o=bpy.data.objects.new(name,None)
    group.objects.link(o)
    o.empty_display_size=.04
    o.location=loc
    o.rotation_euler=rot
    return finish(o,name,None,parent)

def box(name,loc,size,mat,parent=None,edge=.004,rot=(0,0,0)):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc,rotation=rot)
    o=bpy.context.object
    for v in o.data.vertices:
        v.co.x*=size[0];v.co.y*=size[1];v.co.z*=size[2]
    o.data.update()
    return finish(o,name,mat,parent,edge)

def mesh(name,vertices,faces,mat,parent=None,edge=0):
    data=bpy.data.meshes.new(name)
    data.from_pydata(vertices,[],faces)
    data.update()
    o=bpy.data.objects.new(name,data)
    group.objects.link(o)
    return finish(o,name,mat,parent,edge)

def cyl(name,loc,r,h,mat,parent=None,edge=0,rot=(0,0,0),n=48):
    bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=r,depth=h,location=loc,rotation=rot)
    return finish(bpy.context.object,name,mat,parent,edge)

def annulus(name,loc,r,inner,h,mat,parent=None,edge=.001,n=64):
    vs=[]; faces=[]
    for radius,z in [(r,-h/2),(r,h/2),(inner,h/2),(inner,-h/2)]:
        vs.extend((radius*cos(i*2*pi/n),radius*sin(i*2*pi/n),z) for i in range(n))
    for j in range(4):
        for i in range(n):
            a=i; b=(i+1)%n; k=(j+1)%4
            faces.append((a+j*n,b+j*n,b+k*n,a+k*n))
    o=mesh(name,vs,faces,mat,parent,edge)
    o.location=loc
    return o

def prism(name,points,z,h,mat,parent=None,edge=.001):
    n=len(points)
    vs=[(x,y,level) for level in [z,z+h] for x,y in points]
    faces=[tuple(reversed(range(n))),tuple(range(n,2*n))]
    faces.extend((i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n))
    return mesh(name,vs,faces,mat,parent,edge)

def star(name,loc,r,mat,parent,rot=(0,0,0)):
    pts=[(cos(pi/2+i*pi/5)*r*(.47 if i%2 else 1),sin(pi/2+i*pi/5)*r*(.47 if i%2 else 1)) for i in range(10)]
    o=prism(name,pts,0,.002,mat,parent,.00045)
    o.location=loc
    o.rotation_euler=rot
    return o

woods=[material('Cedro '+str(i+1),c,'tablón',d) for i,(c,d) in enumerate([
    ('C96A32','662E16'),('EB9346','86421F'),('B85A2A','532619'),('D67C37','713417')])]
beam=material('Miel · frontal','FFAB4A','viga','9D451D')
side=material('Miel · lateral','FFAB4A','lateral','99411A')
walnut=material('Nogal','78371D','viga','381920')
clay=material('Greda húmeda','A9522B','arcilla','77381F',.87)
shadow=material('Interior del bocín','241525',rough=.94)
steel=material('Acero','DADCE4','acero','767185',.26,.83)
iron=material('Acero pavonado','495169','acero','262636',.32,.7)
gold=material('Latón','FFC13D',rough=.3,metal=.48)
blue=material('Esmalte petróleo','096169',rough=.4)
red=material('Bermellón','DC2820')
cobalt=material('Azul rey','154ABD')
yellow=material('Amarillo','FFCD24')
paper=material('Mecha · fucsia','FF155B',rough=.72,paper_fold=True)
fold=material('Mecha · pliegue','FF7496',rough=.68,paper_fold=True)
under=material('Mecha · canto','B50C3C',paper_fold=True)
sand=material('Arena fina','DE9C57','arena','BE7839',.91)
plinth=material('Zócalo','123343',rough=.46)
floor_mat=material('Fondo del estudio','29314E','studio',rough=.87)
collection('01 · Estructura')
root=empty('Caja de tejo')
tray=empty('Plano de tiro · 30 grados',(0,0,.38),root,(pi/6,0,0))
front=(pi/2,0,0)
box('Lecho',(0,0,-.092),(1.115,1.10,.026),walnut,tray)
for s in (-1,1):
    box('Larguero',(s*.533,0,-.038),(.068,1.136,.132),side,tray,.009)
    box('Travesaño',(0,s*.534,-.038),(.998,.068,.132),beam,tray,.008)
    # Bastidor triangular que sostiene la caja levantada.
    pts=[(-.407,.003),(.55,.003),(.55,.568)]
    vs=[(s*.485+dx,y,z) for dx in [-.037,.037] for y,z in pts]
    mesh('Apoyo en cuña',vs,[(2,1,0),(3,4,5),(0,1,4,3),(1,2,5,4),(2,0,3,5)],walnut,root,.006)
    box('Pie',(s*.485,.087,.023),(.096,.986,.046),blue,root,.008)
    box('Poste posterior',(s*.47,.622,.512),(.086,.08,1.024),walnut,root,.01)
    for k in (-1,1):
        box('Cantonera',(s*.533,k*.51,.03),(.069,.112,.008),blue,tray,.003)
        for dy in [-.028,.028]:
            cyl('Remache de latón',(s*.533,k*.51+dy,.036),.008,.006,gold,tray,.001,n=12)
for i in range(9):
    x=(i-4)*.135
    h=1.014+.055*cos(x*3.8)+rng.uniform(-.012,.012)
    box('Tabla %02d'%(i+1),(x,.545,h/2),(.133,.066,h),woods[[2,1,0,3,1,0,3,1,2][i]],root,.009)
    for z in [.755,.967]:
        cyl('Perno de tablero',(x,.509,z),.010,.008,iron,root,.002,front,12)
for h in [.15,.95]:
    box('Refuerzo del respaldo',(0,.594,h),(1.19,.048,.078),beam,root,.006)
box('Faja frontal',(0,-.57,-.039),(1.111,.008,.082),blue,tray,.003)
for z,mat in [(-.035,yellow),(-.046,cobalt),(-.057,red)]:
    box('Tricolor',(0,-.575,z),(1.04,.004,.011),mat,tray,.001)
box('Insignia',(0,-.584,-.039),(.135,.017,.093),iron,tray,.008)
star('Estrella de Siloé',(0,-.593,-.039),.041,gold,tray,front)
for s in [-1,1]:
    cyl('Tornillo frontal',(s*.531,-.577,-.04),.013,.012,gold,tray,.002,front,8)

collection('02 · Greda y bocín')
# Malla anular: bordes exterior cuadrado e interior circular, sin cara sobre el hueco.
N=128; rows=40
prints=[(-.32,.24,.075),(.29,.32,.064),(.21,-.36,.07),(-.24,-.22,.056),(-.41,-.36,.045)]
def depth(x,y):
    return max(max(0,1-((x-u)**2+(y-v)**2)/r**2)**2 for u,v,r in prints)
verts=[]; faces=[]
for j in range(rows+1):
    t=j/rows
    for i in range(N):
        a=2*pi*i/N
        x,y=cos(a),sin(a)
        r=.082*(1-t)+.501*t/max(abs(x),abs(y))
        z=(.004*sin(27*x*r)*cos(22*y*r)+rng.uniform(-.0018,.0018))*min(1,j/4)
        z-=.019*depth(x*r,y*r)
        verts.append((x*r,y*r,z))
for j in range(rows):
    for i in range(N):
        a=j*N+i; b=j*N+(i+1)%N
        faces.append((a,a+N,b+N,b))
surface=mesh('Arcilla perforada',verts,faces,clay,tray)
for light,dark in [('903D21','612717'),('BB602F','863923'),('763119','512317')]:
    surface.data.materials.append(material('Tierra · '+light,light,'arcilla',dark,.88))
for p in surface.data.polygons:
    p.use_smooth=True
    if not toon: continue
    x,y,z=p.center
    if depth(x,y)>.42:
        p.material_index=1
    elif rng.random()<.018:
        p.material_index=rng.choice([1,2])
annulus('Bocín · camisa',(0,0,-.035),.086,.072,.084,iron,tray,.001)
annulus('Bocín · borde pulido',(0,0,.006),.089,.071,.014,steel,tray,.0024)
cyl('Fondo del hueco',(0,0,-.077),.081,.004,shadow,tray)

collection('03 · Mechas independientes')
for i in range(4):
    a=pi/4+i*pi/2
    pivot=empty('Mecha %d'%(i+1),(.077*cos(a),.077*sin(a),.0135),tray,(0,.041,a))
    prism('Papel triangular',[(0,0),(.118,-.068),(.118,.068)],0,.004,under,pivot)
    # Dos caras de papel con un doblez elevado en el centro.
    mesh('Ala rosa',[(0,0,.004),(.118,-.068,.004),(.118,0,.016)],[(0,1,2)],paper,pivot)
    mesh('Ala salmón',[(0,0,.004),(.118,0,.016),(.118,.068,.004)],[(0,1,2)],fold,pivot)
    mesh('Doble fondo',[(.118,-.068,.004),(.118,.068,.004),(.118,0,.016)],[(0,1,2)],under,pivot)

collection('04 · Disco móvil')
disc=empty('Tejo · mover desde aquí',(.21,-.744,.003),root,(0,0,.24))
cyl('Disco de acero',(0,0,.019),.066,.038,steel,disc,.008,n=64)
annulus('Banda pavonada',(0,0,.018),.0664,.065,.010,iron,disc,.0003)
cyl('Anverso',(0,0,.038),.055,.002,iron,disc,.0006,n=64)
annulus('Aro dorado',(0,0,.04),.048,.043,.002,gold,disc,.0005)
star('Marca del jugador',(0,0,.039),.036,yellow,disc)

studio=collection('05 · Exposición · ocultar para aislar la caja')
box('Base de exposición',(0,-.103,-.094),(1.49,1.635,.117),plinth,None,.048)
box('Filete',(0,-.103,-.056),(1.482,1.626,.018),gold,None,.008)
box('Piso de tierra',(0,-.103,-.029),(1.467,1.613,.058),sand,None,.024)
box('Suelo de estudio',(0,0,-.178),(200,200,.05),floor_mat,None,0)

collection('06 · Cámaras e iluminación')
def aim(obj,where):
    obj.rotation_euler=(Vector(where)-obj.location).to_track_quat('-Z','Y').to_euler()

def camera(name,loc,look,lens):
    data=bpy.data.cameras.new(name)
    data.lens=lens
    data.clip_start=.01
    o=bpy.data.objects.new(name,data)
    group.objects.link(o)
    o.location=loc
    aim(o,look)
    return o

def area(name,loc,power,tint,size):
    data=bpy.data.lights.new(name,'AREA')
    data.energy=power
    data.color=tint
    data.shape='DISK'
    data.size=size
    o=bpy.data.objects.new(name,data)
    group.objects.link(o)
    o.location=loc
    aim(o,(0,0,.25))

area('Principal',(-1.8,-2.2,3.3),158,(1,.83,.64),1.7)
area('Relleno',(2.3,-.6,1.95),80,(.63,.77,1),1.8)
area('Contraluz',(.25,1.45,2.45),136,(1,.64,.32),1.35)
main=camera('01 · Tres cuartos',(1.65,-3.82,2.28),(0,-.10,.31),60)
straight=camera('02 · Frontal',(0,-3.35,1.63),(0,-.03,.325),51)
detail=camera('03 · Bocín y mechas',(.155,-.68,1.395),(0,0,.38),64)
sc.camera=main
if toon or hybrid:
    sc.render.use_freestyle=True
    fs=sc.view_layers[0].freestyle_settings
    lines=fs.linesets[0] if len(fs.linesets) else fs.linesets.new('Tinta')
    lines.select_by_edge_types=True
    lines.select_crease=False
    lines.select_border=True
    lines.select_silhouette=True
    lines.select_external_contour=True
    if not lines.linestyle: lines.linestyle=bpy.data.linestyles.new('Tinta')
    lines.linestyle.color=(.014,.006,.021)
    lines.linestyle.thickness=4.2 if not opt.prueba else 2.3
    lines.linestyle.caps='ROUND'
for screen in bpy.data.screens:
    for region in screen.areas:
        if region.type=='VIEW_3D':
            view=region.spaces.active
            view.region_3d.view_perspective='CAMERA'
            view.overlay.show_overlays=False
            view.shading.color_type='MATERIAL'
            view.shading.show_cavity=True
bpy.ops.object.select_all(action='DESELECT')
sc.render.filepath='//'+label+'.png'
if __name__ == '__main__' and not opt.prueba:
    bpy.ops.wm.save_as_mainfile(filepath=str(base/(label+'.blend')))
if __name__ == '__main__' and not opt.solo_modelo:
    for cam,suffix in [(main,''),(straight,'-frente'),(detail,'-detalle')]:
        sc.camera=cam
        sc.render.filepath=str(base/(('prueba-' if opt.prueba else '')+label+suffix+'.png'))
        bpy.ops.render.render(write_still=True)
        if opt.prueba: break

