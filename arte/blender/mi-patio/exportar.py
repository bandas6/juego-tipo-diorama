"""Hornea el patio inicial como geometría CAL1. Ejecución en Blender 5.3."""
from pathlib import Path
import struct
import sys
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

base = Path(__file__).resolve().parent
destino = base.parents[2] / 'prototipo/SiloeUnity/Assets/Resources/PatioD.bytes'
gira=sys.argv[sys.argv.index('--gira')+1] if '--gira' in sys.argv else None
ciudades=('Medellin','Bogota','Cartagena','Salento','Altagracia','Caldas')
if gira=='Salento' and '--tejo' not in sys.argv:
    raise ValueError('El zaguán de Salento se exporta con --tejo')
if gira and (gira not in ciudades or any(s in sys.argv for s in ('--alameda','--doble'))):
    raise ValueError('Indica una sola ciudad de la gira')
alameda = '--alameda' in sys.argv or gira in ('Bogota','Altagracia')
doble = '--doble' in sys.argv or gira=='Cartagena'
variante = alameda or doble
copa = '--copa' in sys.argv or bool(gira)
if variante:
    destino=destino.with_name('SapoAlameda.bytes' if alameda else 'SapoDoble.bytes')
bpy.ops.wm.open_mainfile(filepath=str(base/'D-Mi-Patio.blend'))
escena = bpy.data.scenes['D · 01 · Primeros juegos']
bpy.context.window.scene = escena

def acabado(nombre,rgb):
    material=bpy.data.materials.new(nombre)
    material.diffuse_color=tuple((c/255)**2.2 for c in rgb)+(1,)
    return material

pano=acabado('Paño de billar',(152,33,60) if alameda else (33,85,154) if doble else (20,143,102))
azul=acabado('Azul de la galería',(14,79,103))
turquesa=acabado('Esmalte turquesa',(12,165,166))
cobre=acabado('Cobre',(233,126,57))
brillo=acabado('Cobre pulido',(255,173,101))
pino=acabado('Pino lacado',(184,87,36))
miel=acabado('Pino claro',(231,145,67))

def numerar(rotulo):
    # El cajón central de la segunda fila recoge la boca, los demás
    # corresponden a las tres filas de perforaciones.
    for fila in range(3):
        for columna in range(-2,3):
            valor=50 if fila==1 and columna==0 else 10*(fila+1)
            if fila==2 and columna==0:
                valor=40
            if doble and fila==2 and abs(columna)==2:
                valor=80
            if alameda and fila==2 and abs(columna)==2:
                valor=80
            n=rotulo.copy()
            n.data=rotulo.data.copy()
            n.data.body=str(valor)
            n.data.size=.126
            n.data.resolution_u=2
            n.data.bevel_depth=0
            n.data.extrude=.002
            n.location=(columna*.266,-.627,.516+fila*.195)
            escena.collection.objects.link(n)
            objetos.append(n)

def tablero(tapa):
    # Sustituir la tapa de exhibición por una sola malla perforada. En cada
    # celda la madera llega al aro, que baja hasta el interior del cajón.
    from math import cos, sin, tau
    v, f, mat = [], [], []
    def banda(a,b,k):
        for i in range(len(a)):
            j = (i+1)%len(a)
            f.append((a[i],a[j],b[j],b[i]))
            mat.append(k)
    def borde(x,y,r,h,rect=None):
        indices = []
        for i in range(24):
            u,w = cos(tau*i/24),sin(tau*i/24)
            if rect:
                # Seis tramos por lado, con las esquinas compartidas.
                l,d,b,t = rect
                m = max(abs(u),abs(w))
                px,py = (l+d+(d-l)*u/m)/2,(b+t+(t-b)*w/m)/2
            else:
                px,py = x+u*r,y+w*r
            indices.append(len(v))
            v.append((px,py,h))
        return indices
    limites = [-.62,-.366,.11,.62] if alameda else [-.62,-.225,.144,.62]
    filas = [-.49,-.242,.388] if alameda else [-.388,-.062,.361]
    for j,y in enumerate(filas):
        xs = [-.59,-.372,0,.372,.59] if j else [i*.279 for i in range(-2,3)]
        if alameda and j:
            xs=[-.59,-.308,0,.308,.59] if j==1 else [-.258,0,.258]
        cortes = [-.76]+[(a+b)/2 for a,b in zip(xs,xs[1:])]+[.76]
        for i,x in enumerate(xs):
            contorno = borde(x,y,0,1.11,(cortes[i],cortes[i+1],limites[j],limites[j+1]))
            if j and not x:
                f.append(contorno)
                mat.append(0)
                continue
            exterior = borde(x,y,.105,1.11)
            aro = borde(x,y,.092,1.118)
            fondo = borde(x,y,.092,1.054)
            banda(contorno,exterior,0)
            banda(exterior,aro,1)
            banda(aro,fondo,2)
            f.append(fondo)
            mat.append(2)
    banda(borde(0,0,0,1.01,(-.76,.76,-.62,.62)),borde(0,0,0,1.11,(-.76,.76,-.62,.62)),3)
    # Perforar el frente del espaldar. El aro sobresale 8 mm del plano
    # local y el fondo oscuro queda justo antes de la madera posterior.
    inicio=len(v)
    for x in (-.264,.264):
        rect=(-.755,0,1.035,1.925) if x<0 else (0,.755,1.035,1.925)
        marco=borde(x,1.325,0,-.523,rect)
        aro=borde(x,1.325,.092,-.515)
        fondo=borde(x,1.325,.092,-.607)
        exterior=borde(x,1.325,.108,-.523)
        banda(marco,exterior,4)
        banda(exterior,aro,1)
        banda(aro,fondo,2)
        f.append(fondo)
        mat.append(2)
    banda(borde(0,0,0,-.615,(-.755,.755,1.035,1.925)),borde(0,0,0,-.523,(-.755,.755,1.035,1.925)),4)
    v[inicio:]=[(x,-d,h) for x,h,d in v[inicio:]]
    mesh = bpy.data.meshes.new('Tapa de juego')
    mesh.from_pydata(v,[],f)
    for m in (pano,laton,interior,miel,respaldo):
        mesh.materials.append(m)
    for cara,k in zip(mesh.polygons,mat):
        cara.material_index=k
    tapa.modifiers.clear()
    tapa.location=(0,0,0)
    tapa.scale=(1,1,1)
    tapa.data=mesh

def figuras():
    # Transformar la figura completa respecto al paño, incluidas patas y pupilas.
    for o in list(objetos):
        if not o.parent or not o.parent.name.startswith('Sapo'):
            continue
        x,y,z=o.location
        if variante and o.type=='FONT':
            o.data.body='ALAMEDA' if alameda else 'DOBLE'
            o.data.size=.36
        elif alameda and (abs(z-1.48)<.001 or abs(z-1.67)<.001):
            o.material_slots[0].link='OBJECT'
            o.material_slots[0].material=azul if z>1.6 else turquesa
        elif z>1.13 and z<1.60 and abs(x)<.40 and abs(y)<.37:
            # La figura superior va empotrada en el espaldar, sin patas.
            cabeza=any(abs(z-h)<.0001 for h in (1.375,1.374,1.298,1.535,1.576))
            for lado in ([-1,1] if alameda else [0] if doble and cabeza else []):
                copia=o.copy()
                copia.location=(lado*.462+.40*x,(.49 if doble else -.005)+.40*y,
                                (1.27 if doble else 1.11)+.40*(z-1.11))
                copia.scale*=.40
                if abs(z-1.374)>.0001 and abs(z-1.576)>.0001:
                    copia.material_slots[0].link='OBJECT'
                    copia.material_slots[0].material=brillo if abs(z-1.375)<.001 else cobre
                escena.collection.objects.link(copia)
                objetos.append(copia)
            escala=.46 if alameda else .50
            o.location=(escala*x,escala*y-.005,1.11+escala*(z-1.11))
            o.scale*=escala

# Descartar el estudio y las láminas. En el teléfono los cuatro puestos usan los
# esqueletos animados de la partida. Las sombras de sus pies sí van en el suelo.
objetos = []
for o in escena.objects:
    if o.type not in ('MESH','FONT') or o.name in ('Don Efra','La Caleña','Nina','El Coste'):
        continue
    if o.dimensions.x > 100:
        continue
    if (variante or copa) and not (o.parent and o.parent.name.startswith('Sapo')):
        continue
    if o.parent and o.parent.name.startswith('Sapo'):
        x,y,z = o.location
        if o.type=='FONT':
            rotulo=o
        if abs(y+.565)<.001 or abs(z-.418)<.001 or abs(z-1.135)<.001:
            o.material_slots[0].link='OBJECT'
            o.material_slots[0].material=miel if abs(y+.565)<.001 else pino
        if abs(x+.49)<.001 and abs(y+.473)<.001:
            continue  # pila de fichas de la maqueta
        if abs(z-1.112)<.001:
            laton=o.data.materials[0]
            continue
        if abs(z-1.12)<.001:
            interior=o.data.materials[0]
            continue
        if abs(z-1.29)<.001:
            o.scale.x*=.275/.314
        if abs(z-1.213)<.001 and abs(abs(x)-.283)<.001:
            o.location.x=.212 if x>0 else -.212
            o.location.y=.10  # recoger las patas para dejar libre la fila de 30
        if abs(z-1.48)<.001:
            respaldo=turquesa if alameda else azul if doble else o.data.materials[0]
            o.location.y=.62
            o.scale.y*=.01/.102
        if abs(z-1.06)<.001:
            tapa=o
    if o.type == 'FONT':
        o.data.resolution_u = 3
        o.data.bevel_depth = 0
    else:
        for m in o.modifiers:
            if m.type == 'BEVEL':
                m.show_viewport = m.width >= .032 or (o.parent and o.parent.name.startswith('Sapo'))
                m.segments = 1
    objetos.append(o)

tablero(tapa)
figuras()
numerar(rotulo)
if copa:
    sys.dont_write_bytecode=True
    sys.path.insert(0,str(base))
    import escenarios
    zona=2 if doble else 1 if alameda else 0
    tejo='--tejo' in sys.argv
    nombre=('EntornoTejo' if tejo else 'Copa')+('Siloe','Alameda','SanAntonio')[zona]
    if gira:
        nombre=('TejoViaje' if tejo else 'Viaje')+gira
        rotulo.data.body='ALTAGRACIA' if gira=='Altagracia' else ('MEDELLÍN','BOGOTÁ','CARTAGENA')[zona]
        rotulo.data.size=.245 if gira=='Altagracia' else .32 if zona!=2 else .276
    destino=destino.with_name(nombre+'.bytes')
    escena,objetos=escenarios.montar(zona,objetos,rotulo,base/(nombre+'.blend'),tejo,'--solo-malla' not in sys.argv,gira)
if not copa and not variante:
    # Dar espacio al adorno de la izquierda sin sacar al perro del jardín.
    perro=next((o for o in escena.objects if o.name.startswith('Firulais') and abs(o.location.x+2.917)<.01),None)
    if perro:perro.location.x-=.48
    # Letreros intercambiables, con la tipografía y la posición de la tienda original.
    sys.dont_write_bytecode=True
    sys.path.insert(0,str(base.parent/'cali'))
    import malla
    rotulo_local=next(o for o in objetos if o.type=='FONT' and o.data.body=='MI PATIO')
    objetos.remove(rotulo_local)
    for i,nombre in enumerate(['MI PATIO','LA ESQUINA','EL PARCHE','LA CANCHA','EL SOLAR','LA VERBENA','EL CHONTADURO','LA SUCURSAL','LA TERRAZA','EL ZAGUÁN']):
        if '--rotulo-salento' in sys.argv and i!=9:continue
        rotulo_local.data.body=nombre
        rotulo_local.data.size=min(1.18,3.02/len(nombre)/.39)
        bpy.context.view_layer.update()
        rot=rotulo_local.evaluated_get(bpy.context.evaluated_depsgraph_get())
        letrero=rot.to_mesh()
        ancho=max(v.co.x for v in letrero.vertices)-min(v.co.x for v in letrero.vertices)
        for tri in letrero.loop_triangles:
            pts=[]
            for j in tri.vertices:
                pos=letrero.vertices[j].co.copy()
                pos.x*=min(1,3.03/ancho)
                pts.append(rot.matrix_world @ pos)
            malla.cara(pts,'ffdc48' if i==9 else 'fff1c4',1,True)
        rot.to_mesh_clear()
        clave='AvisoPatio'+str(i)
        malla.pieza(clave)
        malla.exportar(clave)
    if '--rotulo-salento' in sys.argv:sys.exit(0)
dg = bpy.context.evaluated_depsgraph_get()
sol = Vector((-.54,-.62,1)).normalized()
rayos = [Vector(d).normalized() for d in [(-.6,-.38,1),(-.34,-.83,1),(.74,-.6,1),(.36,.71,1),(-.76,.6,1)]]
puntos,caras,datos = [],[],[]
suaves={}

def srgb(x):
    return 255*(12.92*x if x<=.0031308 else 1.055*x**(1/2.4)-.055)

for original in objetos:
    # El dominó ocupa la ampliación. Conservar el jardín y retirar el marcador.
    if original.parent and original.parent.name.startswith('Parcela disponible'):
        continue
    obj = original.evaluated_get(dg)
    m = obj.to_mesh()
    inicio = len(puntos)
    puntos.extend(obj.matrix_world @ v.co for v in m.vertices)
    if copa and original.name.startswith('Fruta'):
        # Una normal por vértice para compartir las caras de las frutas.
        rot=obj.matrix_world.to_3x3().inverted().transposed()
        for v in m.vertices:suaves[inicio+v.index]=(rot@v.normal).normalized()
    sombra=any(c.name.startswith('09 · Personajes') for c in original.users_collection)
    for t in m.loop_triangles:
        cara = tuple(inicio+i for i in t.vertices)
        material = obj.material_slots[t.material_index].material
        color = tuple(srgb(k) for k in material.diffuse_color[:3])
        tipo = 0
        if material.name.startswith('Esmalte · ff6227') and obj.parent and obj.parent.name=='Tienda':
            tipo = 4  # franjas del toldo
        if material.node_tree:
            bs = material.node_tree.nodes.get('Principled BSDF')
            if bs and bs.inputs['Emission Strength'].default_value>0:
                tipo = 5
        padre=original.parent
        if padre and (padre.name.startswith('Parcela disponible') or
                      (padre.name.startswith('Matera') and abs(padre.location.x-1.728)<.001) or
                      (padre.name.startswith('Pedestal') and abs(original.location.y+4.985)<.001)):
            tipo=10  # despejar el carril del sapo durante el duelo
        if not variante and not copa and padre and padre.name.startswith('Sapo'):
            tipo=11  # retirar la mesa local al elegir la de Alameda
        if not copa and padre:
            if padre.name.startswith('Mango de la abuela') and original.location.z>1.8:
                tipo=23
            if padre.name.startswith('Firulais'):
                if original.location.z>.52:tipo=24
                elif original.location.y>.30:tipo=25
        if copa:
            tipo=escenarios.tinta(original,tipo)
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
    for indice,v in zip((ia,ib,ic),(a,b,c)):
        k=luz
        if indice in suaves:
            normal=suaves[indice]
            k=.73+.35*max(0,normal.dot(sol))+.076*normal.z
        if tipo in (5,17,20,22):
            k=1.22
        elif normal.z>-.6 and max((a-b).length_squared,(b-c).length_squared,(c-a).length_squared)<2.4:
            origen=v+normal*.004
            for r in rayos:
                if normal.dot(r)>0:
                    d=bvh.ray_cast(origen,r,1.35)[3]
                    if d is not None:
                        k-=.086*(1-d/1.35)
        rgb=[min(255,max(0,round(x*k))) for x in color]
        if copa and tipo==14:
            rgb=escenarios.cielo(zona,v.z,gira)
        # Fijar al cable los vértices superiores de los banderines y al toldo su dobladillo.
        codigo=tipo
        if tipo==15 and v.z>min(a.z,b.z,c.z)+.06:codigo=0
        if tipo==16 and v.z>2.50:codigo=0
        data=struct.pack('<fff4B',v.x,v.z,v.y,*rgb,codigo)
        indices.append(vertices.setdefault(data,len(vertices)))
assert 0<len(vertices)<200000
with destino.open('wb') as f:
    f.write(struct.pack('<4sII',b'CAL1',len(vertices),len(indices)))
    f.writelines(vertices)
    f.write(struct.pack('<%dI'%len(indices),*indices))
print(destino.name,len(vertices),'vértices,',len(indices)//3,'triángulos,',destino.stat().st_size,'bytes')
