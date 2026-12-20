"""Blender source for the five linked, winged shield crests."""
import bpy, math
from mathutils import Matrix, Vector
from pathlib import Path
bpy.ops.wm.read_factory_settings(use_empty=True)
parts=[]
def paint(o,hexcode):
    rgb=[int(hexcode[i:i+2],16)/255 for i in [0,2,4]]
    c=o.data.color_attributes.new(name='Tint',type='BYTE_COLOR',domain='CORNER')
    for loop in c.data: loop.color_srgb=(*rgb,1)
    parts.append(o)
def slab(outline,r,depth,tint):
    mesh=bpy.data.meshes.new('Plate')
    o=bpy.data.objects.new('Plate',mesh)
    bpy.context.collection.objects.link(o)
    n=len(outline)
    verts=[(x,-y,h) for y in [r,r+depth] for x,h in outline]
    faces=[list(range(n)),list(reversed(range(n,2*n)))]
    for i in range(n):
        j=(i+1)%n
        faces.append([j,i,i+n,j+n])
    mesh.from_pydata(verts,[],faces)
    mesh.update()
    bpy.context.view_layer.objects.active=o
    mod=o.modifiers.new('Machined edge','BEVEL')
    mod.width=min(depth*.42,.022)
    mod.segments=2
    bpy.ops.object.modifier_apply(modifier=mod.name)
    paint(o,tint)
navy='11234A'
gold='FFBA26'
aqua='34F9FC'
for index in range(5):
    start=len(parts)
    crest=[(0,.39),(.37,.245),(.33,-.09),(.21,-.26),(0,-.4),(-.21,-.26),(-.33,-.09),(-.37,.245)]
    for size,r,depth,col in [(1,1.52,.105,navy),(.95,1.614,.056,gold),(.824,1.662,.042,'135C9A'),(.715,1.7,.026,navy)]:
        slab([(x*size,z*size) for x,z in crest],r,depth,col)
    for side in (-1,1):
        for k,col in enumerate([aqua,gold]):
            shape=[(.29,.18),(.68,.3),(.53,.107),(.29,.04)]
            slab([(side*x*(1-.14*k),z-.166*k) for x,z in shape][::side],1.54,.068,col)
    for x,z in [(-.107,.077),(.107,.077),(0,-.101)]:
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=.095,location=(x,-1.73,z))
        paint(bpy.context.object,'FF5D14')
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=.027,location=(x-.027,-1.815,z+.038))
        paint(bpy.context.object,'FFFACA')
    for part in parts[start:]:
        part.matrix_world=Matrix.Rotation(index*math.tau/5,4,'Z')@part.matrix_world
bpy.ops.object.select_all(action='SELECT')
bpy.context.view_layer.objects.active=parts[0]
bpy.ops.object.join()
bpy.context.object.name='Winged guard'
bpy.ops.export_scene.fbx(filepath=str(Path(__file__).parent/'Assets/Game/Resources/ShieldGuard.fbx'),
                         use_selection=True,colors_type='SRGB',bake_anim=False,add_leaf_bones=False)
