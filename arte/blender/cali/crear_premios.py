"""Piezas de Mi Patio. Blender 5.3. Metros, Z arriba, cámara hacia +Y."""
from pathlib import Path
from math import pi, cos, sin
from mathutils import Vector
import bpy, bmesh, struct, sys

BASE=Path(__file__).resolve().parent
RECURSOS=BASE.parents[2]/'prototipo/SiloeUnity/Assets/Resources'
def exportar():
    for pieza in ['Matera','Faroles']:
        obj=bpy.data.objects[pieza]
        m=obj.data
        col=m.color_attributes['Tinta']
        indices=[]
        vertices={}
        for tri in m.loop_triangles:
            for i in tri.loops:
                v=m.vertices[m.loops[i].vertex_index].co
                c=col.data[i].color_srgb
                data=struct.pack('<fff4B',v.x,v.z,v.y,*(round(t*255) for t in c[:3]),5 if c[3]<.5 else 0)
                indices.append(vertices.setdefault(data,len(vertices)))
        with (RECURSOS/(pieza+'.bytes')).open('wb') as f:
            f.write(struct.pack('<4sII',b'CAL1',len(vertices),len(indices)))
            f.writelines(vertices.keys())
            f.write(struct.pack('<%dI'%len(indices),*indices))
        print(pieza,len(vertices),'vértices',len(indices)//3,'triángulos')

if '--exportar' in sys.argv:
    exportar()
    sys.exit(0)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
sc=bpy.context.scene
V=Vector
Z=V((0,0,1))
Y=V((0,1,0))
X=V((1,0,0))
negro='29162f'
tau=2*pi
vtx=[];caras=[];tintas=[]
def cara(pts,color,k=1,luz=False):
    rgba=tuple(min(1,int(color[i:i+2],16)*k/255) for i in (0,2,4))+(0 if luz else 1,)
    caras.append(tuple(range(len(vtx),len(vtx)+len(pts))))
    vtx.extend(pts);tintas.extend(rgba*len(pts))
def pieza(nombre):
    m=bpy.data.meshes.new(nombre)
    m.from_pydata(vtx,[],caras)
    m.update()
    c=m.color_attributes.new(name='Tinta',type='BYTE_COLOR',domain='CORNER')
    c.data.foreach_set('color_srgb',tintas)
    bm=bmesh.new();bm.from_mesh(m)
    bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.00001)
    bm.to_mesh(m);bm.free();m.update()
    ob=bpy.data.objects.new(nombre,m)
    sc.collection.objects.link(ob)
    vtx.clear();caras.clear();tintas.clear()
    return ob
def tubo(a,b,r,s,c,n=10,luz=False):
    eje=(b-a).normalized()
    u=eje.orthogonal().normalized()
    w=eje.cross(u)
    anillo=[u*cos(tau*i/n)+w*sin(tau*i/n) for i in range(n)]
    for i,p in enumerate(anillo):
        q=anillo[i-1]
        cara([a+p*r,b+p*s,b+q*s,a+q*r],c,.9-.17*p.x+.18*p.z-.07*p.y,luz)
    cara([b+p*s for p in anillo],c,1.08,luz)
    cara([a+p*r for p in reversed(anillo)],c,.72,luz)
def hoja(a,b,u,w,c):
    medio=(a+b)*.5
    punta=medio+w
    for q,k in [(medio+u,.8),(medio-u,1.1)]:
        cara([a,punta,q],c,k*.82)
        cara([b,punta,q],c,k)
for base,h,r,s,color in [
    (.006,.045,.128,.136,negro),(.045,.195,.136,.179,'067779'),
    (.195,.22,.179,.18,'ffab23'),(.22,.266,.18,.193,'12ac97'),
    (.266,.29,.20,.20,negro),(.29,.33,.209,.21,'ff6539'),(.33,.335,.186,.186,'41223f')]:
    tubo(Z*base,Z*h,r,s,color,14)
for i in range(12):
    a=i*tau/12
    n=V((sin(a),cos(a),0));t=n.cross(Z)
    hoja(.28*Z+n*.036,n*.237+Z*(.424+i%3*.084),t*.057,n*.055,['36934d','85cc36','28ae63'][i%3])
for i,(x,y,h,r) in enumerate([(-.115,.02,.61,.112),(.08,.06,.735,.117),(.11,-.055,.533,.097),(-.03,-.075,.497,.084)]):
    centro=V((x,y,h))
    tubo(.32*Z,centro,.016,.012,'579947',6)
    n=V((x*3,-1,.49)).normalized();u=n.cross(Z).normalized();w=u.cross(n)
    for j in range(10):
        v=u*cos(j*tau/10)+w*sin(j*tau/10)
        hoja(centro,centro+v*r+n*.023,v.cross(n)*r*.26,n*.026,['ffad0a','ffdf2b'][j%2])
    tubo(centro,centro+n*.036,r*.46,r*.38,'7c332e',10)
    tubo(centro+n*.037,centro+n*.039,r*.25,r*.24,'411c26',8)
pieza('Matera')
# Faroles de papel plegado, sobre un cable independiente por encima de la guirnalda común.
def punto(t):
    return V((-1.81+t*3.95,-1.72+t*1.12,2.41+.13*t+.58-.26*4*t*(1-t)))
for i in range(2):
    a=punto(i)
    tubo(a-Z*.58,a,.023,.023,'8e5536')
    tubo(a-Z*.05,a+Z*.05,.035,.035,'ffcb32')
for i in range(24):
    tubo(punto(i/24),punto((i+1)/24),.009,.009,negro,4)
for i in range(9):
    p=punto((i+.5)/9)
    tubo(p,p-Z*.064,.009,.009,negro,5)
    color=['ff4769','ffb622','18e9c8'][i%3]
    for a,b,r,s,c in [(.05,.075,.071,.071,negro),(.075,.129,.074,.122,color),
                      (.129,.224,.122,.122,color),(.224,.28,.122,.073,color),
                      (.28,.303,.067,.067,negro),(.303,.354,.012,.017,'ffb330')]:
        tubo(p-Z*a,p-Z*b,r,s,c,10,c==color)
    for j in range(3):
        a=.135+.036*j
        tubo(p-Z*a,p-Z*(a+.011),.124,.124,'ffe89b',10,True)
pieza('Faroles')
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        v=area.spaces.active
        v.shading.light='FLAT';v.shading.color_type='VERTEX'
        v.region_3d.view_location=(0,-.5,1.4)
        v.region_3d.view_distance=5
bpy.ops.wm.save_as_mainfile(filepath=str(BASE/'Premios.blend'),compress=True)
exportar()
