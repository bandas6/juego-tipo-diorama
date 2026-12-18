"""Inserto desmontable para las tres mesas de billar de Mi Patio."""
import sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(base.parent/'cali'))
from malla import *

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
# Los recortes del paño y la banda los hace SalonBillar en el mismo círculo.
# El cuero sube a la altura del pasamanos solo detrás de la boca.
for x in [-1.42,0,1.42]:
    for y in [-.71,.71]:
        centro=X*x+Y*y
        r=.098 if x else .09
        def perfil(i):
            u=X*cos(i*tau/40)+Y*sin(i*tau/40)
            borde=max(u.y*(1 if y>0 else -1),u.x*(1 if x>0 else -1) if x else -1)
            alto=max(0,min(1,(borde+.06)*3))
            z=.8+alto*.059
            return [centro+u*a+Z*h for a,h in [
                (r+.002,.773),(r+.002,z-.002),(r,z),(r-.006,z),
                (r-.010,z-.004),(r-.016,z-.007),(r-.021,.780),(r-.038,.718)]]
        anterior=perfil(0)
        fondo=[]
        for i in range(1,41):
            actual=perfil(i)
            for j,c in enumerate(['26182c','bd7338','f9cd83','512835','2b1b2a','170e20','0b0912']):
                cara([anterior[j],actual[j],actual[j+1],anterior[j+1]],c,.89+.13*cos(i*tau/40))
            fondo.append(actual[-1])
            anterior=actual
        cara(fondo,'070610')
pieza('Troneras')
exportar('Troneras')
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Troneras.blend'),compress=True)
