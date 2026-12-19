"""Render the menu's fixed showroom. The driver is a live Unity camera."""
from pathlib import Path
import bpy, math
from mathutils import Vector
base=Path(__file__).resolve().parent
out=base/'Assets/Game/Resources/Garage'
out.mkdir(exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
s=bpy.context.scene
def mat(name,rgb,glow=0,metal=0):
    m=bpy.data.materials.new(name)
    m.use_nodes=True
    b=m.node_tree.nodes.get('Principled BSDF')
    b.inputs['Base Color'].default_value=(*rgb,1)
    b.inputs['Roughness'].default_value=.34
    b.inputs['Metallic'].default_value=metal
    b.inputs['Emission Color'].default_value=(*rgb,1)
    b.inputs['Emission Strength'].default_value=glow
    return m
night=mat('Navy',(.009,.018,.054),0,.45)
indigo=mat('Cobalt',(.021,.064,.22),.1,.45)
aqua=mat('Neon',(.015,.67,1),3)
ice=mat('Porcelain',(.88,.95,1),.5)
amber=mat('Saffron',(1,.39,.006),.58)
black=mat('Ink',(.003,.006,.022))
def apply(m): bpy.context.object.data.materials.append(m)
def block(loc,dims,m):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc)
    bpy.context.object.scale=dims
    apply(m)
block((0,0,-.42),(40,40,.1),night)
block((0,5,4),(40,.2,10),night)
for i in range(-11,12):
    block((i*.665,4.8,3),(.605,.18,10),indigo if i%4 else night)
    block((i*.665,4.68,3),(.022,.05,10),aqua if i%5==0 else indigo)
for r in [3.64,3.98,4.04]:
    bpy.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=.042 if r==3.64 else .017,location=(0,3.68,.16),rotation=(math.pi/2,0,0))
    apply(aqua if r!=3.98 else amber)
for z,r,d,m in [(-.23,4.08,.25,black),(-.1,4.04,.07,aqua),(-.048,4.04,.072,indigo),(0,4,.04,night)]:
    bpy.ops.mesh.primitive_cylinder_add(vertices=128,radius=r,depth=d,location=(0,0,z))
    apply(m)
for radius,m in [(3.81,aqua),(3.23,indigo),(3.14,indigo)]:
    bpy.ops.mesh.primitive_torus_add(major_radius=radius,minor_radius=.019,location=(0,0,.02))
    apply(m)
for i in range(88):
    a=math.tau*i/88
    block((3.57*math.cos(a),3.57*math.sin(a),.025),(.21,.14,.012),ice if i%4==0 else indigo)
    bpy.context.object.rotation_euler.z=a
bpy.ops.object.camera_add(location=(0,-19,6.7))
cam=s.camera=bpy.context.object
cam.rotation_euler=(Vector((0,0,1.47))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.type='ORTHO'
cam.data.ortho_scale=10
def word(txt,w,y,m,depth):
    bpy.ops.object.text_add()
    o=bpy.context.object
    o.data.body=txt
    o.data.align_x='CENTER'
    o.data.align_y='CENTER'
    o.data.shear=.23
    o.data.space_character=1.05
    o.data.extrude=.028
    o.data.bevel_depth=.014
    bpy.context.view_layer.update()
    o.scale=Vector((1,1,1))*(w/o.dimensions.x)
    o.rotation_euler=cam.rotation_euler
    o.location=Vector((0,0,1.47))+cam.rotation_euler.to_matrix()@Vector((0,y,depth))
    apply(m)
for txt,w,y,m in [('NICKTOONS',4.5,4.28,ice),('RACING',5.45,3.35,amber)]:
    word(txt,w+.09,y-.074,black,3.4)
    word(txt,w,y,m,3.61)
for side in [-1,1]:
    for i in range(4):
        for j in range(3):
            if (i+j)%2: continue
            loc=Vector((0,0,1.47))+cam.rotation_euler.to_matrix()@Vector((side*(3.23+i*.24)+j*.044,3.39+j*.24,3.5))
            block(loc,(.24,.24,.03),ice)
            bpy.context.object.rotation_euler=cam.rotation_euler
for p,color,power in [((-4,-3,6),(.4,.7,1),460),((4,-1,5),(.16,.47,1),530),((0,-6,7),(1,.87,.62),335)]:
    bpy.ops.object.light_add(type='AREA',location=p)
    l=bpy.context.object
    l.rotation_euler=(-l.location).to_track_quat('-Z','Y').to_euler()
    l.data.energy=power
    l.data.color=color
    l.data.size=5
s.render.engine='CYCLES'
s.cycles.samples=10
s.cycles.max_bounces=3
s.cycles.use_denoising=True
s.render.resolution_x=s.render.resolution_y=1280
s.render.resolution_percentage=100
s.render.filepath=str(out/'Stage.png')
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Garage.blend'))
bpy.ops.render.render(write_still=True)
