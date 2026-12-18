"""Hornea el patio inicial como geometría CAL1. Ejecución en Blender 5.3."""
from pathlib import Path
import struct
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

base = Path(__file__).resolve().parent
destino = base.parents[2] / 'prototipo/SiloeUnity/Assets/Resources/PatioD.bytes'
bpy.ops.wm.open_mainfile(filepath=str(base/'D-Mi-Patio.blend'))
escena = bpy.data.scenes['D · 01 · Primeros juegos']
bpy.context.window.scene = escena

# Descartar el estudio y las láminas. En el teléfono los cuatro puestos usan los
# esqueletos animados de la partida. Las sombras de sus pies sí van en el suelo.
objetos = []
for o in escena.objects:
    if o.type not in ('MESH','FONT') or o.name in ('Don Efra','La Caleña','Nina','El Coste'):
        continue
    if o.dimensions.x > 100:
        continue
    if o.type == 'FONT':
        o.data.resolution_u = 3
        o.data.bevel_depth = 0
    else:
        for m in o.modifiers:
            if m.type == 'BEVEL':
                m.show_viewport = m.width >= .032 or (o.parent and o.parent.name.startswith('Sapo'))
                m.segments = 1
    objetos.append(o)

dg = bpy.context.evaluated_depsgraph_get()
sol = Vector((-.54,-.62,1)).normalized()
rayos = [Vector(d).normalized() for d in [(-.6,-.38,1),(-.34,-.83,1),(.74,-.6,1),(.36,.71,1),(-.76,.6,1)]]
puntos,caras,datos = [],[],[]

def srgb(x):
    return 255*(12.92*x if x<=.0031308 else 1.055*x**(1/2.4)-.055)

for original in objetos:
    obj = original.evaluated_get(dg)
    m = obj.to_mesh()
    inicio = len(puntos)
    puntos.extend(obj.matrix_world @ v.co for v in m.vertices)
    sombra=any(c.name.startswith('09 · Personajes') for c in original.users_collection)
    for t in m.loop_triangles:
        cara = tuple(inicio+i for i in t.vertices)
        material = m.materials[t.material_index]
        color = tuple(srgb(k) for k in material.diffuse_color[:3])
        tipo = 0
        if material.name.startswith('Esmalte · ff6227') and obj.parent and obj.parent.name=='Tienda':
            tipo = 4  # franjas del toldo
        if material.node_tree:
            bs = material.node_tree.nodes.get('Principled BSDF')
            if bs and bs.inputs['Emission Strength'].default_value>0:
                tipo = 5
        if sombra:
            # Cuatro sombras de contacto en el mismo orden que Grada.EnPatio.
            x,y,_=obj.matrix_world.translation
            tipo=6 if x<0 else 7 if x<1 and y<0 else 8 if x>1 else 9
        caras.append(cara)
        datos.append((color,tipo))
    obj.to_mesh_clear()

# Luz de tarde y oclusión horneadas en los vértices. No requiere luces ni
# materiales por mueble en Android. El alfa es un identificador para Barrio.shader.
bvh = BVHTree.FromPolygons(puntos,caras,all_triangles=True)
indices,vertices=[],{}
for (ia,ib,ic),(color,tipo) in zip(caras,datos):
    a,b,c = puntos[ia],puntos[ib],puntos[ic]
    normal=(b-a).cross(c-a)
    if normal.length_squared<1e-17:
        continue
    normal.normalize()
    luz=.73+.35*max(0,normal.dot(sol))+.076*normal.z
    for v in (a,b,c):
        k=luz
        if tipo==5:
            k=1.22
        elif normal.z>-.6 and max((a-b).length_squared,(b-c).length_squared,(c-a).length_squared)<2.4:
            origen=v+normal*.004
            for r in rayos:
                if normal.dot(r)>0:
                    d=bvh.ray_cast(origen,r,1.35)[3]
                    if d is not None:
                        k-=.086*(1-d/1.35)
        rgb=[min(255,max(0,round(x*k))) for x in color]
        data=struct.pack('<fff4B',v.x,v.z,v.y,*rgb,tipo)
        indices.append(vertices.setdefault(data,len(vertices)))
assert 0<len(vertices)<200000
with destino.open('wb') as f:
    f.write(struct.pack('<4sII',b'CAL1',len(vertices),len(indices)))
    f.writelines(vertices)
    f.write(struct.pack('<%dI'%len(indices),*indices))
print('Mi Patio D:',len(vertices),'vértices,',len(indices)//3,'triángulos,',destino.stat().st_size,'bytes')
