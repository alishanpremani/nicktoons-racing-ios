"""Generate rotating pickup candidates and a Cycles material study."""
import bpy, math
from pathlib import Path
from mathutils import Vector
base=Path(__file__).resolve().parent
out=base/'Assets/Game/Art/Pickups'
out.mkdir(exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
def finish(code):
    name='Pickup_'+code
    if name in bpy.data.materials: return bpy.data.materials[name]
    m=bpy.data.materials.new(name)
    m.use_nodes=True
    color=tuple((v/255)**2.2 for v in bytes.fromhex(code))+(1,)
    m.diffuse_color=color
    shader=m.node_tree.nodes.get('Principled BSDF')
    shader.inputs['Base Color'].default_value=color
    shader.inputs['Roughness'].default_value=.31
    if code in ('59FFEE','FFF8D0'):
        shader.inputs['Emission Color'].default_value=color
        shader.inputs['Emission Strength'].default_value=.65
    return m
def add(color,loc):
    o=bpy.context.object
    o.data.materials.append(finish(color))
    o.location=loc
    parts.append(o)
    return o
def box(color,loc,size,r=.04):
    bpy.ops.mesh.primitive_cube_add(size=1)
    o=add(color,loc)
    o.scale=size
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    mod=o.modifiers.new('Soft trim','BEVEL')
    mod.segments=3
    mod.width=r
    bpy.ops.object.modifier_apply(modifier=mod.name)
    return o
def stroke(color,points,r):
    curve=bpy.data.curves.new('Stroke','CURVE')
    curve.dimensions='3D'
    curve.bevel_depth=r
    curve.resolution_u=4
    curve.bevel_resolution=1
    curve.use_fill_caps=True
    line=curve.splines.new('BEZIER')
    line.bezier_points.add(len(points)-1)
    for p,v in zip(line.bezier_points,points):
        p.co=v
        p.handle_left_type=p.handle_right_type='AUTO'
    o=bpy.data.objects.new('Stroke',curve)
    scene.collection.objects.link(o)
    bpy.ops.object.select_all(action='DESELECT')
    o.select_set(True)
    bpy.context.view_layer.objects.active=o
    bpy.ops.object.convert(target='MESH')
    add(color,(0,0,0))
def question(color):
    stroke(color,[(x,-.596,z) for x,z in [(-.17,.116),(-.128,.244),(.026,.277),(.163,.196),(.147,.068),(.021,-.041),(0,-.135)]],.068)
    bpy.ops.mesh.primitive_cylinder_add(vertices=16,radius=.078,depth=.072,rotation=(math.pi/2,0,0))
    add(color,(0,-.616,-.276))
for index,name in enumerate(['Ribbon','Pulse','Cargo']):
    parts=[]
    gold,red,ink,light,mint='FFBD13','E02749','17172E','FFF8D0','59FFEE'
    if index==0:
        body=box(gold,(0,0,0),(1.14,1.14,1.14),.115)
        for angle in [0,math.pi/2]:
            box(red,(0,0,.566),(1.15,.155,.034)).rotation_euler.z=angle
        for s in (-1,1):
            stroke(red,[(0,0,.62),(s*.24,0,.794),(s*.364,0,.727),(s*.294,0,.631),(0,0,.62)],.054)
        box(red,(0,0,.637),(.211,.18,.167),.07)
    if index==1:
        body=box('7641FF',(0,0,0),(1.146,)*3,.176)
        box(mint,(0,0,.565),(.665,.665,.031),.014).rotation_euler.z=math.pi/4
        box(ink,(0,0,.582),(.53,.53,.021),.01).rotation_euler.z=math.pi/4
    if index==2:
        body=box('FF6714',(0,0,0),(1.15,)*3,.075)
        for x in (-.47,.47):
            for y in (-.47,.47):
                for z in (-.47,.47):
                    box(ink,(x,y,z),(.267,)*3,.042)
    for side in range(4):
        start=len(parts)
        if index==0:
            box(red,(0,-.56,.424),(1.09,.063,.115))
            question(ink)
        elif index==1:
            box(ink,(0,-.558,0),(.822,.061,.846),.03)
            for s in (-1,1):
                box(mint,(0,-.553,s*.458),(.635,.059,.049))
            question(mint)
        else:
            box(ink,(0,-.556,0),(.761,.082,.856))
            for x in [-.24,0,.24]:
                box(gold,(x,-.586,.502),(.117,.025,.111),.008).rotation_euler.y=.43
            question(light)
        for o in parts[start:]:
            o.location.rotate(__import__('mathutils').Euler((0,0,side*math.pi/2)))
            o.rotation_euler.rotate_axis('Z',side*math.pi/2)
    bpy.ops.object.select_all(action='DESELECT')
    for o in parts: o.select_set(True)
    bpy.context.view_layer.objects.active=body
    bpy.ops.object.join()
    body.name=name
    bpy.ops.export_scene.fbx(filepath=str(out/(name+'.fbx')),use_selection=True,bake_anim=False,add_leaf_bones=False)
    body.location.x=(index-1)*2.04
    body.rotation_euler.z=-.38
bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,-.645))
bpy.context.object.data.materials.append(finish('223354'))
def point(o): o.rotation_euler=(Vector((0,0,.03))-o.location).to_track_quat('-Z','Y').to_euler()
for pos,power,size in [((-3,-4,6),610,5),((3,2,4),810,3),((4,-5,1),240,4)]:
    bpy.ops.object.light_add(type='AREA',location=pos)
    l=bpy.context.object
    l.data.energy=power
    l.data.shape='DISK'
    l.data.size=size
    point(l)
bpy.ops.object.camera_add(location=(0,-10,2.8))
scene.camera=bpy.context.object
point(scene.camera)
scene.camera.data.type='ORTHO'
scene.camera.data.ortho_scale=6.32
scene.world=bpy.data.worlds.new('Studio')
scene.world.color=(.21,.27,.4)
scene.render.engine='CYCLES'
scene.cycles.samples=12
scene.cycles.use_denoising=True
scene.render.resolution_x=1560
scene.render.resolution_y=555
scene.render.resolution_percentage=100
scene.render.filepath=str(base.parent/'Docs/Previews/WeaponBoxes.png')
bpy.ops.wm.save_as_mainfile(filepath=str(base/'WeaponBoxes.blend'))
bpy.ops.render.render(write_still=True)
