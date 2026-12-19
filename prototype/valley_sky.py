"""Render a seamless panoramic sky for the Dam Prix Unity skybox."""
from pathlib import Path
import bpy
base=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
s=bpy.context.scene
s.render.engine='CYCLES'
s.cycles.samples=2
s.cycles.use_denoising=False
s.render.resolution_x=2048
s.render.resolution_y=1024
s.render.resolution_percentage=100
bpy.ops.object.camera_add()
cam=s.camera=bpy.context.object
cam.data.type='PANO'
cam.data.panorama_type='EQUIRECTANGULAR'
cam.rotation_euler.x=1.570796327
world=s.world=bpy.data.worlds.new('Autumn afternoon')
world.use_nodes=True
nodes=world.node_tree.nodes
link=world.node_tree.links.new
def node(name,x,y):
    n=nodes.new('ShaderNode'+name)
    n.location=(x,y)
    return n
def ramp(source,x,y,colors):
    r=node('ValToRGB',x,y)
    el=r.color_ramp.elements
    for i,(pos,color) in enumerate(colors):
        e=el[i] if i<2 else el.new(pos)
        e.position=pos
        e.color=(*color,1)
    link(source,r.inputs[0])
    return r.outputs[0]
coord=node('TexCoord',-1350,0)
xyz=node('SeparateXYZ',-1080,280)
link(coord.outputs['Generated'],xyz.inputs[0])
import sys
coast="--coast" in sys.argv
marsh="--marsh" in sys.argv
sky=ramp(xyz.outputs[2],-750,350,[(0,(1.35,.97,.59)),(.74,(.055,.21,.55)),(.24,(.41,.713,1.15))])
if coast:
    sky=ramp(xyz.outputs[2],-760,590,[(0,(.49,1.21,1.68)),(.75,(.008,.14,.68)),(.24,(.07,.56,1.37))])
if marsh:
    sky=ramp(xyz.outputs[2],-760,590,[(0,(1.1,.55,.33)),(.75,(.028,.029,.16)),(.25,(.23,.14,.38))])
warp=node('VectorMath',-1070,-100)
warp.operation='MULTIPLY'
warp.inputs[1].default_value=(1,1,3.4)
link(coord.outputs['Generated'],warp.inputs[0])
noise=node('TexNoise',-820,-160)
noise.inputs['Scale'].default_value=4
noise.inputs['Detail'].default_value=6
link(warp.outputs[0],noise.inputs[0])
cloud=ramp(noise.outputs[0],-530,-240,[(.51,(0,0,0)),(.68,(.91,.91,.91))])
mix=node('MixRGB',-240,210)
link(sky,mix.inputs[1])
link(cloud,mix.inputs[0])
mix.inputs[2].default_value=(1.7,1.5,1.28,1)
if marsh: mix.inputs[2].default_value=(.58,.35,.44,1)
link(mix.outputs[0],nodes.get('Background').inputs[0])
s.render.filepath=str(base/'Assets/Game/Art'/('CoastSky.png' if coast else 'MarshSky.png' if marsh else 'AutumnSky.png'))
bpy.ops.render.render(write_still=True)
