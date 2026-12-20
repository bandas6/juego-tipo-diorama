"""Crear una copia articulada y hornear sus movimientos para Unity. Usar con Blender 5.3."""
from pathlib import Path
from math import radians, cos, sin, pi
from mathutils import Vector, Quaternion
import bpy, struct, sys

base=Path(__file__).resolve().parent
mirador='--mirador' in sys.argv
norte='--norte' in sys.argv
salento=norte or '--salento' in sys.argv
plaza=mirador or salento or '--alameda' in sys.argv
pareja='--pareja' in sys.argv or plaza
scene=bpy.context.scene if pareja else bpy.data.scenes['02 · Vista de tiro']
bpy.context.window.scene=scene
# Alturas relativas de tobillo, cadera, cuello, semiancho de la cintura y centro de la cabeza.
cast=[
    ('El Flaco',.122,.462,.735,.18,.59),
    ('El Mono',.085,.389,.654,.255,.49),
    ('Don Gilberto',.078,.503,.736,.24,.46),
    ('Doña Marleny',.072,.49,.677,.205,.50)]
if pareja:
    cast=[('Don Efra',.072,.475,.672,.195,.54),('La Caleña',.097,.466,.682,.18,.54)]

if plaza:
    # Pivotes propios. Se usan las mismas coordenadas de los recortes de alameda.cjs.
    cast=[('Nina',.083,.415,.667,.20,.416),('Lucho',.098,.39,.676,.265,.48),
          ('El Coste',.072,.387,.697,.19,.528),('El Tureño',.095,.428,.713,.245,.49),
          ('Javier el Paisa',.079,.399,.65,.232,.46)]
    recortes=[(627,0,1254),(627,627,1254),(512,0,1024),(512,512,1024),(512,1024,1024)]

if mirador:
    cast=[('Meli',.084,.467,.688,.2,.44),('Toto',.075,.458,.691,.175,.48),
          ('Doña Luz',.078,.451,.666,.25,.44),('Beto',.088,.436,.673,.28,.46),
          ('Vicky',.096,.483,.674,.18,.41)]
    recortes=[(512,0,1024),(512,480,1024),(512,990,1024),(627,0,1254),(627,627,1254)]

if salento:
    cast=[('Inés',.094,.411,.681,.22,.56),('Nico',.09,.426,.69,.177,.46)]
    recortes=[(627,0,1254),(627,627,1254)]

if norte:
    cast=[('Mauro',.092,.438,.70,.165,.548),('Vera',.088,.412,.685,.193,.416)]

def preparar_pareja():
    # Lámina a escala de un metro. Unity ubica cada cuerpo en el puesto que queda libre.
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete()
    if plaza:
        for i,(lado,x,h) in enumerate(recortes):
            archivo=base.parents[1]/'krita/grada'/('Alameda.png' if i<2 else 'Invitados.png')
            if mirador:archivo=archivo.with_name('Mirador.png' if i<3 else 'Finalistas.png')
            if salento:archivo=archivo.with_name('Norte.png' if norte else 'Salento.png')
            material=lamina(archivo)
            actor_plano(i,material,x,x+lado,0,h,lado*(2 if lado==627 else 3),h)
    else:
        material=lamina(base.parents[2]/'prototipo/SiloeUnity/Assets/Resources/Pareja.png')
        for i,(left,right,top,bottom) in enumerate([(108,599,0,1246),(655,1147,5,1245)]):
            actor_plano(i,material,left,right,top,bottom,1254,1254)
    bpy.context.view_layer.update()

def lamina(archivo):
    image=bpy.data.images.load(str(archivo),check_existing=True)
    if not image.packed_file:image.pack()
    material=bpy.data.materials.new('Tinta · Siloé')
    material.use_nodes=True
    tree=material.node_tree
    tree.nodes.clear()
    tex=tree.nodes.new('ShaderNodeTexImage')
    tex.image=image
    tex.location=(-540,100)
    ink=tree.nodes.new('ShaderNodeEmission')
    ink.location=(-205,100)
    clear=tree.nodes.new('ShaderNodeBsdfTransparent')
    clear.location=(-205,-100)
    blend=tree.nodes.new('ShaderNodeMixShader')
    blend.location=(30,0)
    output=tree.nodes.new('ShaderNodeOutputMaterial')
    output.location=(270,0)
    tree.links.new(tex.outputs['Color'],ink.inputs[0])
    tree.links.new(tex.outputs['Alpha'],blend.inputs[0])
    tree.links.new(clear.outputs[0],blend.inputs[1])
    tree.links.new(ink.outputs[0],blend.inputs[2])
    tree.links.new(blend.outputs[0],output.inputs[0])
    return material

def actor_plano(i,material,left,right,top,bottom,ancho,alto):
    name=cast[i][0]
    mesh=bpy.data.meshes.new(name)
    w=(right-left)/(bottom-top)/2
    mesh.from_pydata([(-w,0,0),(w,0,0),(w,0,1),(-w,0,1)],[],[(0,1,2,3)])
    mesh.materials.append(material)
    uv=mesh.uv_layers.new()
    for k,(x,y) in enumerate([(left,bottom),(right,bottom),(right,top),(left,top)]):
        uv.data[k].uv=(x/ancho,1-y/alto)
    actor=bpy.data.objects.new(name,mesh)
    actor.location.x=(i-(len(cast)-1)*.5)*.59
    scene.collection.objects.link(actor)

# En cada pose: fotograma, flexión de rodilla, torso, cabeza, giro,
# hombros, elevación relativa al cuerpo, inclinación hacia la cámara.
clips={
    'Respirar':[(0,0,0,0,0,0,0,0),(19,5,1,1,1,1,0,-1),(41,1,-1,-1,-2,-1,0,1),(64,0,0,0,0,0,0,0)],
    'Seguir':[(0,0,0,0,0,0,0,0),(7,13,4,1,5,1,0,4),(17,17,6,3,8,-1,0,6)],
    'Festejar':[(0,0,0,0,0,0,0,0),(3,23,4,3,5,-3,0,5),(7,4,-6,-7,-6,5,.112,-6),
        (10,9,-5,-4,-3,3,.064,-4),(13,24,2,3,1,-3,0,4),(17,1,-2,-5,2,3,.043,-4),
        (21,15,1,3,1,0,0,3),(26,0,-1,-2,-1,0,0,-1),(32,0,0,0,0,0,0,0)],
    'Asombro':[(0,0,0,0,0,0,0,0),(3,6,-9,-8,-7,5,.028,-6),(6,14,-7,-4,-5,2,0,-2),
        (11,8,2,5,3,-2,0,3),(17,4,3,-2,6,0,0,1),(25,0,0,0,0,0,0,0)],
    'Lamento':[(0,0,0,0,0,0,0,0),(6,13,4,6,1,-2,0,7),(11,15,4,7,-10,-1,0,8),
        (17,15,4,1,11,0,0,7),(23,12,2,4,-6,0,0,6),(32,0,0,0,0,0,0,0)],
    'Asentir':[(0,0,0,0,0,0,0,0),(5,10,1,6,2,1,0,6),(10,1,0,-4,-1,-1,0,-3),
        (15,6,1,4,1,1,0,4),(23,0,0,0,0,0,0,0)]}
starts={}
frame=1
for clip,keys in clips.items():
    starts[clip]=frame
    frame+=keys[-1][0]+6

def smooth(v):
    v=min(1,max(0,v))
    return v*v*(3-2*v)

def build(index,actor):
    name,ankle,hip,neck,waist,face=cast[index]
    old=actor.data
    x0,_,_=old.vertices[0].co
    width=-2*x0
    h=max(v.co.z for v in old.vertices)
    tex=[tuple(pt.uv) for pt in old.uv_layers.active.data]
    assert width>0 and len(tex)==4
    def pt(x,z):return Vector(((x-.5)*width,0,h*z))
    rig=bpy.data.objects.new('Rig '+name,bpy.data.armatures.new(name+' · huesos'))
    actor.users_collection[0].objects.link(rig)
    rig.matrix_world=actor.matrix_world.copy()
    rig.show_in_front=True
    rig.data.display_type='STICK'
    bpy.context.view_layer.objects.active=rig
    bpy.ops.object.mode_set(mode='EDIT')
    def bone(label,x,z,parent=None):
        b=rig.data.edit_bones.new(label)
        b.head=pt(x,z)
        b.tail=pt(x,z+.08)
        if parent:b.parent=rig.data.edit_bones[parent]
    bone('Cadera',.5,hip)
    bone('Pecho',.5,hip,'Cadera')
    bone('Cabeza',face,neck,'Pecho')
    knee=(hip+ankle)*.5
    for side,d in (('I',-1),('D',1)):
        x=.5+d*.16
        bone('Muslo'+side,x,hip,'Cadera')
        bone('Pierna'+side,x,knee,'Muslo'+side)
        bone('Pie'+side,x,ankle,'Pierna'+side)
        bone('Brazo'+side,.5+d*waist,neck-.06,'Pecho')
        bone('Codo'+side,.5+d*(waist+.10),(hip+neck)/2,'Brazo'+side)
    bpy.ops.object.mode_set(mode='OBJECT')
    vs=[];uv=[];fs=[];weights=[]
    nx,nz=22,48
    for j in range(nz+1):
        z=j/nz
        for i in range(nx+1):
            x=i/nx
            side='I' if x<.5 else 'D'
            delta=abs(x-.5)
            v=pt(x,z)
            # Relieve del pecho y de la cara. Las suelas se mantienen en el plano de apoyo.
            v.y=-.033*h*max(0,1-4*delta*delta)*smooth((z-ankle)/.17)
            if plaza:
                # Volúmenes del cráneo, esternón, hombros, piernas y calzado.
                def lomo(cx,cz,rx,rz):
                    return max(0,1-((x-cx)/rx)**2-((z-cz)/rz)**2)**.65
                v.y-=h*(.068*lomo(face,neck+.14,.38,.165)
                    +.054*lomo(.5,(neck+hip)/2,.44,.225)
                    +.035*lomo(.5+(.18 if x>.5 else -.18),knee,.17,.22)
                    +.035*lomo(.5+(.26 if x>.5 else -.26),ankle*.6,.19,ankle*.64))
                if index in (1,3):
                    v.y-=h*.037*lomo(.5,neck-.116,.40,.085)
            vs.append(tuple(v))
            uv.append((tex[0][0]*(1-x)+tex[1][0]*x,tex[0][1]*(1-z)+tex[2][1]*z))
            if z>neck-.038:
                a,b,w='Pecho','Cabeza',smooth((z-neck+.038)/.076)
            elif z>=hip-.022:
                arm=smooth((delta-waist+.015)/.105)*smooth((neck-.025-z)/.058)*smooth((z-hip+.025)/.07)
                if arm>.02:
                    a,b,w='Pecho',('Brazo' if z>(hip+neck)*.5 else 'Codo')+side,arm
                else:
                    a,b,w='Cadera','Pecho',smooth((z-hip+.022)/.105)
            elif z>knee+.05:
                a,b,w='Muslo'+side,'Cadera',smooth((z-hip+.115)/.092)
            elif z>ankle+.04:
                a,b,w='Pierna'+side,'Muslo'+side,smooth((z-knee+.05)/.1)
            else:
                a,b,w='Pie'+side,'Pierna'+side,smooth((z-ankle+.03)/.07)
            weights.append((a,b,w))
            if i<nx and j<nz:
                k=j*(nx+1)+i
                fs.append((k,k+1,k+nx+2,k+nx+1))
    mesh=bpy.data.meshes.new(name+' · piel')
    mesh.from_pydata(vs,[],fs)
    mesh.materials.append(old.materials[0])
    actor.data=mesh
    groups={b.name:actor.vertex_groups.new(name=b.name) for b in rig.data.bones}
    layer=mesh.uv_layers.new()
    for loop in mesh.loops:layer.data[loop.index].uv=uv[loop.vertex_index]
    for k,(a,b,w) in enumerate(weights):
        if w<1:groups[a].add([k],1-w,'REPLACE')
        if w>0:groups[b].add([k],w,'REPLACE')
    mod=actor.modifiers.new('Esqueleto','ARMATURE')
    mod.object=rig
    sign=1 if index<2 else -1
    if plaza:
        sign=-1
        strength=((.89,1.14) if norte else (.82,1.07) if salento else (1.13,.95,.72,.63,.97) if mirador else (1.02,.65,1.04,.92,.79))[index]
    elif pareja:
        sign=1 if index==0 else -1
        strength=(.74,1.03)[index]
    else:strength=(1,.96,.68,.80)[index]
    def rot(axis,angle):return Quaternion(Vector([int('XYZ'.index(axis)==i) for i in range(3)]),radians(angle))
    def pose(label,q,f,offset=Vector((0,0,0))):
        p=rig.pose.bones[label]
        rest=p.bone.matrix_local.to_quaternion()
        p.rotation_mode='QUATERNION'
        p.rotation_quaternion=rest.inverted()@q@rest
        p.location=rest.inverted()@offset
        p.keyframe_insert('rotation_quaternion',frame=f,group=label)
        p.keyframe_insert('location',frame=f,group=label)
    for clip,keys in clips.items():
        if norte:
            # Mauro mantiene los brazos cruzados y marca dos golpes con los hombros.
            # Vera se inclina para leer la trayectoria y se balancea al celebrar.
            reposo=(0,0,0,0,0,0,0,0)
            if index==0:
                if clip=='Asentir':
                    keys=[reposo,(4,11,2,8,1,0,0,6),(8,1,0,-5,0,0,0,-5),
                          (13,12,2,9,0,0,0,6),(17,2,-1,-4,0,0,0,-4),(23,*reposo[1:])]
                if clip=='Festejar':
                    keys=[reposo,(4,21,5,6,0,0,0,6),(8,1,-4,-5,-5,0,.067,-5),
                          (13,18,3,5,4,0,0,5),(18,1,-4,-6,4,0,.054,-4),
                          (23,15,0,4,0,0,0,4),(32,*reposo[1:])]
                if clip=='Lamento':
                    keys=[reposo,(8,17,8,11,-3,0,0,8),(17,13,5,5,-12,0,0,7),
                          (23,11,3,4,9,0,0,3),(32,*reposo[1:])]
            else:
                if clip=='Seguir':
                    keys=[reposo,(7,10,3,5,4,0,0,2),(17,20,10,6,10,0,0,6)]
                if clip=='Festejar':
                    keys=[reposo,(3,17,5,5,2,0,0,4),(7,1,-7,-5,-7,1,.092,-5),
                          (12,18,-3,6,2,1,0,4),(17,3,7,5,6,1,0,-3),
                          (24,4,-5,-4,-4,0,0,1),(32,*reposo[1:])]
                if clip=='Lamento':
                    keys=[reposo,(5,9,6,7,5,1,0,4),(11,20,11,4,8,1,0,7),
                          (18,14,-6,-9,-7,1,0,-5),(25,5,-2,3,1,0,0,2),(32,*reposo[1:])]
        for k,bend,lean,nod,turn,arms,jump,pitch in keys:
            f=starts[clip]+k
            bend*=strength
            if plaza:
                salto=((.63,.99) if norte else (.48,.86) if salento else (.81,.52,.26,.17,.73) if mirador else (1.08,.18,.64,.89,.29))[index]
                # Hombros y manos conservan el contacto al cruzar los brazos o usar los bolsillos.
                arms*=(.65,.21,.95,.20,.38)[index]
                acento=sin(pi*k/keys[-1][0])**2
                if clip=='Festejar':
                    if index==0:nod+=acento*7*sin(k*.9)
                    if index==1:pitch+=acento*10*sin(k*.59)
                    if index==2:lean+=acento*9*sin(k*.43)
                    if index==3:turn+=acento*12*sin(k*.44)
                    if index==4:nod+=acento*10*sin(k*.55)
                elif clip=='Lamento':
                    turn+=acento*(6,-5,8,-3,6)[index]
                    pitch+=acento*(4,6,3,5,2)[index]
            else:salto=(.30,.92)[index] if pareja else (1,1.22,.15,.42)[index]
            lift=jump*salto-(hip-ankle)*(1-cos(radians(bend)))
            pose('Cadera',Quaternion(),f,Vector((0,0,h*lift)))
            pose('Pecho',rot('Y',sign*lean*strength)@rot('X',pitch*.58)@rot('Z',turn*.45*sign),f)
            pose('Cabeza',rot('X',pitch)@rot('Y',sign*nod*strength)@rot('Z',turn*sign),f)
            for side,d in (('I',-1),('D',1)):
                pose('Muslo'+side,rot('X',-bend),f)
                pose('Pierna'+side,rot('X',2*bend),f)
                pose('Pie'+side,rot('X',-bend),f)
                pose('Brazo'+side,rot('Y',-arms*d*.55),f)
                pose('Codo'+side,rot('Y',arms*d*1.18),f)
    return rig

def export():
    dest=base.parents[2]/'prototipo'/'SiloeUnity'/'Assets'/'Resources'/'GradaAnimada.bytes'
    if pareja:dest = dest.with_name('ParejaAnimada.bytes')
    if plaza:dest=dest.with_name('NorteAnimado.bytes' if norte else 'SalentoAnimado.bytes' if salento else 'MiradorAnimado.bytes' if mirador else 'AlamedaAnimada.bytes')
    scene.frame_set(1)
    with dest.open('wb') as out:
        def put(fmt,*args):out.write(struct.pack('<'+fmt,*args))
        def string(name):
            b=name.encode()
            put('B',len(b))
            out.write(b)
        put('ii',len(cast),scene.render.fps)
        for index,(name,*_) in enumerate(cast):
            actor=scene.objects[name]
            rig=scene.objects['Rig '+name]
            origin=actor.matrix_world.translation if pareja else Vector()
            m=actor.data
            bones=list(rig.data.bones)
            ids={b.name:i for i,b in enumerate(bones)}
            string(name)
            put('iii',len(bones),len(m.vertices),len(m.loop_triangles)*3)
            for b in bones:
                string(b.name)
                p=rig.matrix_world@b.head_local-origin
                put('3f',p.x,p.z,p.y)
            uv={l.vertex_index:m.uv_layers.active.data[l.index].uv for l in m.loops}
            if plaza:
                lado,x,_=recortes[index]
                width=2 if lado==627 else 3
                uv={i:(u*width-x/lado,v) for i,(u,v) in uv.items()}
            for v in m.vertices:
                p=actor.matrix_world@v.co-origin
                weights=sorted([(g.weight,ids[actor.vertex_groups[g.group].name]) for g in v.groups],reverse=True)
                assert 1<=len(weights)<=2 and abs(sum(g[0] for g in weights)-1)<.0001,(name,v.index,weights)
                put('6fBB',p.x,p.z,p.y,*uv[v.index],weights[0][0],weights[0][1],weights[-1][1])
            for tri in m.loop_triangles:put('3H',*tri.vertices)
            put('i',len(clips))
            for clip,keys in clips.items():
                string(clip)
                count=keys[-1][0]+1
                put('i',count)
                for k in range(count):
                    scene.frame_set(starts[clip]+k)
                    world=rig.matrix_world
                    for b in bones:
                        posed=world@rig.pose.bones[b.name].matrix
                        q=(posed@(world@b.matrix_local).inverted()).to_quaternion()
                        p=posed.translation-origin
                        put('7f',p.x,p.z,p.y,-q.x,-q.z,-q.y,q.w)
            print(name,len(bones),'huesos',len(m.vertices),'vértices')
    scene.frame_set(1)
    print(dest,dest.stat().st_size)

if '--exportar' not in sys.argv:
    if pareja:preparar_pareja()
    scene.render.fps=24
    scene.frame_start,scene.frame_end=1,frame-6
    for clip,start in starts.items():scene.timeline_markers.new(clip,frame=start)
    for i,(name,*_) in enumerate(cast):build(i,scene.objects[name])
    scene.frame_set(1)
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(base/('Grada-Norte.blend' if norte else 'Grada-Salento.blend' if salento else 'Grada-Mirador.blend' if mirador else 'Grada-Alameda.blend' if plaza else 'Pareja-Siloe.blend' if pareja else 'Grada-Siloe.blend')))
export()
