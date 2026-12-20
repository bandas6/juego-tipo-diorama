"""Empaqueta la D con el puente. La interfaz de Unity dibuja los rótulos táctiles."""
import struct

def exportar(sc,dest,road,norte=False):
    sc.frame_set(97)
    terreno,campero,cabina=({},[]),({},[]),({},[])
    for ob in sorted(sc.objects,key=lambda o:o.name):
        if ob.type!='MESH' or ob.hide_render or ob.users_collection[0].name.startswith('07'):continue
        coche=ob.name=='Campero'
        vs,ids=campero if coche else terreno
        efecto=ob.get('efecto',0)
        cable=norte and efecto==10
        if cable:
            vs,ids=cabina
            efecto=0
        if ob.name.startswith('Ave '):efecto=6
        if ob.name.startswith('Nube '):efecto=7
        if ob.name.startswith('Salto de la'):efecto=8
        m=ob.data
        colores=m.color_attributes['Tinta']
        posiciones=[v.co*ob.scale.x if coche else ob.matrix_world@v.co for v in m.vertices]
        if cable:
            # Centrar la primera cabina de RutaNorte en su punto de suspensión.
            # Las otras dos se instancian en Unity sobre la misma línea.
            for p in posiciones:
                p.x+=71
                p.y-=2254/.62
                p.z-=145-71*.2
        for tri in m.loop_triangles:
            puntos=[posiciones[k] for k in tri.vertices]
            if cable and puntos[0].x>50:continue
            if min(p.x for p in puntos)>248 or max(p.x for p in puntos)<-248:continue
            for p,l in zip(puntos,tri.loops):
                rgb=tuple(round(x*255) for x in colores.data[l].color_srgb[:3])
                e=9 if ob.name=='Quebrada y reflejos' and rgb[1]>180 else efecto
                v=struct.pack('<fff4B',p.x,p.z,p.y,*rgb,e)
                ids.append(vs.setdefault(v,len(vs)))
    piezas=[('RutaNorte',terreno),('RutaCabina',cabina)] if norte else [('RutaD',terreno),('CamperoD',campero)]
    for nombre,(vs,ids) in piezas:
        print(nombre,len(vs),len(ids)//3,'triángulos',set(p[-1] for p in vs))
        assert 0<len(vs)<=200000
        with (dest/(nombre+'.bytes')).open('wb') as f:
            f.write(struct.pack('<4sII',b'CAL1',len(vs),len(ids)))
            f.writelines(vs)
            f.write(struct.pack('<%dI'%len(ids),*ids))
    # Puntos de la misma curva que forma la calzada, incluyendo el eje del puente.
    with (dest/('CaminoNorte.bytes' if norte else 'CaminoD.bytes')).open('wb') as f:
        for p in road:f.write(struct.pack('<ff',p.x,p.y))
