"""Run with Blender -b SpongeBob_WIP.blend --python-exit-code 1 -P sculpt_driver.py"""
import bpy
from math import sin, cos, exp, pi
from pathlib import Path
base = Path(bpy.data.filepath).parent
body = bpy.data.objects['Cube']
body.name = 'Reef Sculpt'
bpy.context.view_layer.objects.active = body
body.select_set(True)
def paint(o, name):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    o.data.materials.clear()
    o.data.materials.append(mat)
    for f in o.data.polygons:
        f.use_smooth = True
paint(body,'Foam')
# Work in metres. The starting mesh has a rounded rim and shallow sculpt marks.
pits = [(-.38,1.08,.068),(.40,1.04,.046),(.405,.78,.034),(-.418,.68,.032),
        (.35,.438,.057),(-.36,.465,.047),(-.29,.385,.021),(.29,1.13,.022)]
back = pits + [(-.21,.91,.053),(.14,1.01,.072),(.26,.66,.043),(-.06,.58,.064),
               (-.32,.745,.035),(.045,.805,.026),(.12,.43,.023),(-.115,1.12,.031)]
for v in body.data.vertices:
    a,b,c=v.co
    x=a*.414*(1+.038*c+.021*sin(10*c)+.012*sin(17*c))
    z=.751+c*.391+.014*sin(31*x)+.009*cos(17*x+2*b)
    d=sum(exp(-(((x-u)/r)**2+((z-w)/(.84*r))**2)**1.8)*r*.62
          for u,w,r in (pits if b<0 else back))
    y=.34+b*(.56-d*2.5+.011*sin(27*x+12*z))
    v.co=(x,y,z)
bpy.ops.object.mode_set(mode='EDIT')
bpy.ops.mesh.select_all(action='SELECT')
bpy.ops.uv.cube_project(cube_size=1.05)
bpy.ops.object.mode_set(mode='OBJECT')
mod=body.modifiers.new('Mobile reduction','DECIMATE')
mod.ratio=.205
bpy.ops.object.modifier_apply(modifier=mod.name)
body.data.materials.append(bpy.data.materials.new('Honey'))
for f in body.data.polygons:
    x,y,z=f.center
    if any(((x-u)/r)**2+((z-w)/(.84*r))**2<.58 for u,w,r in (pits if y<.34 else back)):
        f.material_index=1
def part(mat,x,z,depth,w,h,t,angle=0,bevel=0):
    if bevel:
        bpy.ops.mesh.primitive_cube_add(size=1)
    else:
        bpy.ops.mesh.primitive_uv_sphere_add(segments=20,ring_count=12,radius=.5)
    o=bpy.context.object
    o.location=(x,-depth,z)
    o.scale=(w,t,h)
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    if bevel:
        m=o.modifiers.new('Rolled edge','BEVEL')
        m.width=bevel
        m.segments=4
        bpy.ops.object.modifier_apply(modifier=m.name)

    o.rotation_euler.y=angle
    paint(o,mat)
    if bevel:
        for f in o.data.polygons:
            f.use_smooth=f.area<.003
part('Linen',0,.272,-.34,.946,.166,.455,bevel=.042)
part('Cocoa',0,.145,-.34,.95,.154,.46,bevel=.04)
part('Ink',0,.212,-.34,.958,.035,.465,bevel=.012)
part('Velvet',0,.495,-.095,.568,.216,.076)
# Lift the corners while tapering the lip into the cheeks.
for v in bpy.context.object.data.vertices:
    u=v.co.x/.284
    v.co.z=v.co.z*(1-.4*u*u)+.118*u*u
part('Rose',0,.437,-.072,.245,.083,.034)
for s in (-1,1):
    part('Linen',s*.113,.306,-.099,.159,.104,.046,-s*.48,.016)
    part('Linen',s*.269,.211,-.102,.048,.05,.023,bevel=.006)
    part('Butter',s*.301,.639,-.105,.308,.176,.088)
    part('Peach',s*.351,.643,-.068,.123,.101,.023)
    for i in range(3):
        part('Rust',s*(.32+i*.029),.64+.018*(i%2),-.056,.018,.018,.01)
    part('Linen',s*.056,.55,-.048,.096,.113,.047,s*.05,.015)
    for i in (-1,0,1):
        part('Ink',s*.181+i*.103,1.049-.024*abs(i),-.108,.028,.128,.028,i*.42,.013)
    part('Linen',s*.18,.855,-.095,.377,.423,.195)
    part('Ink',s*.153,.848,-.006,.188,.202,.049)
    part('Lagoon',s*.153,.848,.004,.17,.186,.047)
    part('Ink',s*.153,.849,.023,.109,.127,.036)
    part('Linen',s*.153-.023,.88,.041,.04,.042,.014)
    part('Linen',s*.153+.024,.827,.041,.016,.016,.008)
part('Butter',0,.708,.025,.114,.13,.31)
part('Ruby',0,.218,-.058,.083,.177,.055,bevel=.024)
part('Ruby',0,.304,-.052,.084,.084,.058,pi/4,.012)
bpy.ops.object.select_all(action='SELECT')
bpy.context.view_layer.objects.active=body
bpy.ops.object.join()
bpy.ops.wm.save_as_mainfile(filepath=str(base/'ReefDriver.blend'))
bpy.ops.export_scene.fbx(filepath=str(base/'Assets/Game/Art/ReefDriver.fbx'),
    use_selection=True,add_leaf_bones=False,bake_anim=False,axis_forward='-Z',axis_up='Y')
