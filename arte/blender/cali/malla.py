"""Geometría de Cali. Blender 5.3. Metros, Z arriba, cámara hacia +Y."""
from pathlib import Path
from math import pi, cos, sin
from mathutils import Vector
import bpy, bmesh, struct, sys

BASE=Path(__file__).resolve().parent
RECURSOS=BASE.parents[2]/'prototipo/SiloeUnity/Assets/Resources'
def exportar(*nombres,marcas=None):
    for pieza in nombres:
        obj=bpy.data.objects[pieza]
        etiqueta=(marcas or {}).get(pieza)
        m=obj.data
        col=m.color_attributes['Tinta']
        indices=[]
        vertices={}
        for tri in m.loop_triangles:
            for i in tri.loops:
                v=obj.matrix_world @ m.vertices[m.loops[i].vertex_index].co
                c=col.data[i].color_srgb
                data=struct.pack('<fff4B',v.x,v.z,v.y,*(round(t*255) for t in c[:3]),etiqueta(v) if etiqueta else (5 if c[3]<.5 else 0))
                indices.append(vertices.setdefault(data,len(vertices)))
        with (RECURSOS/(pieza+'.bytes')).open('wb') as f:
            f.write(struct.pack('<4sII',b'CAL1',len(vertices),len(indices)))
            f.writelines(vertices.keys())
            f.write(struct.pack('<%dI'%len(indices),*indices))
        print(pieza,len(vertices),'vértices',len(indices)//3,'triángulos')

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
    bpy.context.scene.collection.objects.link(ob)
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
