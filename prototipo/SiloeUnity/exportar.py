"""Copiar las mallas evaluadas desde el .blend, en metros y sin complementos."""
import bpy, struct, math
from pathlib import Path
from collections import defaultdict

sc=bpy.data.scenes['02 · Vista de tiro']
bpy.context.window.scene=sc
luces=0
for obj in sc.objects:
    for mod in obj.modifiers:
        if mod.type=='BEVEL':
            mod.segments=1
            if mod.width<.005:mod.show_viewport=False
bpy.context.view_layer.update()
deps=bpy.context.evaluated_depsgraph_get()
groups=defaultdict(lambda: ({}, []))

grada=['El Flaco','El Mono','Don Gilberto','Doña Marleny']
def part(obj):
    if obj.name=='Lomas de Cali':return 'Cielo'
    if obj.name in grada:return 'Personas'
    for i,nombre in enumerate(grada):
        if obj.name=='Sombra de '+nombre:return 'Sombra '+str(i)
    if obj.name=='Estudio':return 'Suelo'
    ancestor=obj
    while ancestor:
        if ancestor.name.startswith('Mecha '):return ancestor.name
        if ancestor.name.startswith('Tejo ·'):return 'Disco'
        ancestor=ancestor.parent
    if any(c.name.startswith(('07 ·','08 ·','09 ·')) for c in obj.users_collection):return 'Tienda'
    return 'Patio'

def pigment(m):
    name=m.name
    col=list(m.diffuse_color[:3])
    mode=0
    if name.startswith('Cedro'):mode=1
    if name.startswith('Miel'):mode=2
    if name=='Greda húmeda':mode=3
    if name=='Arena fina':mode=4
    if name=='Luz cálida':mode=5
    if name.startswith(('Acero','Latón')):mode=6
    if name.startswith('Mecha'):mode=7
    return [*(round(255*min(1,max(0,c))**(1/2.2)) for c in col),mode]

for obj in sc.objects:
    if obj.type not in ('MESH','FONT') or obj.hide_render:continue
    key=part(obj)
    vtx,idx=groups[key]
    ob=obj.evaluated_get(deps)
    me=ob.to_mesh()
    matrix=ob.matrix_world
    norm=matrix.to_3x3().inverted().transposed()
    pos=[matrix @ v.co for v in me.vertices]
    colors=[pigment(m) for m in me.materials]
    tex=me.uv_layers.active if key in ('Cielo','Personas') else None
    # El primer par de UV del patio se reserva para el viento y la guirnalda.
    bandera=obj.name.startswith('Banderín')
    punta=min(p.z for p in pos) if bandera else 0
    bombillo=obj.name.startswith('Bombillo')
    if bombillo:luces+=1
    follaje=obj.name.startswith(('Copa','Mango maduro'))
    normals=me.corner_normals
    for t in me.loop_triangles:
        for li in t.loops:
            p=pos[me.loops[li].vertex_index]
            n=(norm @ normals[li].vector).normalized()
            uv=tex.data[li].uv if tex else (0,0)
            if bandera and p.z<punta+.01:uv=(1,0)
            if bombillo:uv=(2,luces)
            if follaje:uv=(3,0)
            if obj.name.startswith(('Toldo','Faldón')) and colors[t.material_index][1]<160:uv=(4,0)
            packed=struct.pack('<8f4B',p.x,p.z,p.y,round(n.x,3),round(n.z,3),round(n.y,3),*uv,*colors[t.material_index])
            idx.append(vtx.setdefault(packed,len(vtx)))
    ob.to_mesh_clear()

print(groups.keys())
assert all('Mecha '+str(i) in groups for i in range(1,5))
assert all('Sombra '+str(i) in groups for i in range(4))
dest=Path(__file__).parent/'Assets'/'Resources'/'Cancha.bytes'
with dest.open('wb') as f:
    f.write(struct.pack('<i',len(groups)))
    for name,(vs,indices) in sorted(groups.items()):
        b=name.encode()
        f.write(bytes([len(b)])+b+struct.pack('<ii',len(vs),len(indices)))
        f.writelines(vs.keys())
        f.write(struct.pack('<%di'%len(indices),*indices))
        print(name,len(vs),len(indices)//3)

