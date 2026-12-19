"""Build the Copper Falls wheel and render seamless cladding swatches in Blender."""
import bpy
from math import sin, cos, pi
from pathlib import Path
from mathutils import Vector
out = Path(__file__).resolve().parent/'Assets/Game/Art/Mill'
out.mkdir(exist_ok=True, parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
mats={}
def mat(key, rgb):
    m=bpy.data.materials.new(key)
    m.diffuse_color=(*rgb,1)
    mats[key]=m
    return m
mat('Heartwood',(.31,.098,.043))
mat('Cypress',(.59,.26,.062))
mat('Hoop',(.052,.078,.095))
mat('Brass',(.98,.49,.087))
def finish(o,m,bevel):
    o.data.materials.append(mats[m])
    if bevel:
        mod=o.modifiers.new('Roundovers','BEVEL')
        mod.width=bevel
        mod.segments=2
        bpy.ops.object.modifier_apply(modifier=mod.name)
def plank(pos,size,a,m,bev=.028):
    bpy.ops.mesh.primitive_cube_add(size=1,location=pos)
    o=bpy.context.object
    o.scale=size
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    o.rotation_euler[1]=a
    finish(o,m,bev)
def disc(pos,r,d,m,n=24):
    bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=r,depth=d,location=pos,rotation=(pi/2,0,0))
    finish(bpy.context.object,m,.022)
# Local -Y faces road. A zero-centred axle gives Unity a stable spin axis.
disc((0,0,0),.48,3,'Hoop')
axle=bpy.context.object
for i in range(24):
    a=2*pi*i/24
    x,z=sin(a),cos(a)
    plank((x*4.17,0,z*4.17),(.165,1.81,.81),a+.23,'Cypress' if i%2 else 'Heartwood')
    plank((x*4.55,0,z*4.55),(.2,1.91,.09),a+.23,'Hoop',.012)
    for s in (-1,1):
        plank((x*3.96,s*.916,z*3.96),(1.08,.22,.44),a,'Heartwood')
        plank((x*4.076,s*1.037,z*4.076),(1.09,.045,.1),a,'Hoop',.01)
        disc((x*3.906,s*1.055,z*3.906),.075,.071,'Brass',8)
        if i%2==0:
            plank((x*2,s*.824,z*2),(.314,.205,3.65),a,'Cypress')
            plank((x*1.14,s*.86,z*1.14),(.39,.24,.18),a,'Hoop')
for s in (-1,1):
    for rad,y,d,m in [(1,.875,.38,'Heartwood'),(.91,1.083,.14,'Hoop'),(.62,1.21,.19,'Brass'),(.474,1.36,.21,'Hoop'),(.32,1.51,.12,'Brass')]:
        disc((0,s*y,0),rad,d,m)
    for i in range(8):
        a=pi*i/4
        disc((.774*sin(a),s*1.17,.774*cos(a)),.059,.105,'Brass',8)
bpy.ops.object.select_all(action='SELECT')
bpy.context.view_layer.objects.active=axle
bpy.ops.object.join()
axle.name='Copper Falls Waterwheel'
bpy.ops.object.transform_apply(location=False,rotation=True,scale=True)
bpy.ops.export_scene.fbx(filepath=str(out/'Wheel.fbx'),use_selection=True,axis_forward='-Z',axis_up='Y',bake_anim=False)
bpy.ops.object.delete()
# Tileable orthographic cladding bakes. Only static wood grain and plank recesses are baked.
scene.render.engine='CYCLES'
scene.cycles.samples=4
scene.cycles.use_denoising=True
scene.render.resolution_x=scene.render.resolution_y=512
scene.render.resolution_percentage=100
scene.render.image_settings.color_mode='RGB'
scene.view_settings.view_transform='Standard'
bpy.ops.object.camera_add(location=(0,0,3))
cam=scene.camera=bpy.context.object
cam.data.type='ORTHO'
cam.data.ortho_scale=2
bpy.ops.object.light_add(type='SUN')
sun=bpy.context.object
sun.rotation_euler=Vector((.4,-.65,-1)).to_track_quat('-Z','Y').to_euler()
sun.data.energy=3.6
sun.data.angle=.14
scene.world=bpy.data.worlds.new('Ambient')
scene.world.color=(.24,.24,.24)
for roof in (False,True):
    for k in range(4):
        m=mat('Panel'+str(k),(.75,)*3)
        m.use_nodes=True
        nodes=m.node_tree.nodes
        link=m.node_tree.links.new
        mul=nodes.new('ShaderNodeVectorMath')
        mul.operation='MULTIPLY'
        mul.inputs[1].default_value=(3,18,1)
        link(nodes.new('ShaderNodeTexCoord').outputs['Generated'],mul.inputs[0])
        noise=nodes.new('ShaderNodeTexNoise')
        noise.inputs['Scale'].default_value=2.4
        link(mul.outputs[0],noise.inputs[0])
        ramp=nodes.new('ShaderNodeValToRGB')
        lo=.29+.047*k
        ramp.color_ramp.elements[0].color=(lo,lo,lo,1)
        ramp.color_ramp.elements[0].position=.29
        ramp.color_ramp.elements[1].position=.67
        link(noise.outputs[0],ramp.inputs[0])
        link(ramp.outputs[0],nodes.get('Principled BSDF').inputs['Base Color'])
    cols=8 if roof else 2
    rows=8
    for j in range(-1,rows+1):
        for i in range(-1,cols+1):
            x=(i+.5+(j%2)*.5)*2/cols-1
            y=(j+.5)*2/rows-1
            plank((x,y,0),(2/cols-.006,2/rows-.007,.07),0,'Panel'+str(((i%cols)+j*3)%4),.016 if roof else .009)
            if roof: bpy.context.object.rotation_euler.x=-.145
    scene.render.filepath=str(out/('Shingles.png' if roof else 'Cedar.png'))
    bpy.ops.render.render(write_still=True)
    for o in list(scene.objects):
        if o.type=='MESH': bpy.data.objects.remove(o,do_unlink=True)
