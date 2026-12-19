"""Run in Blender after TrackArtPreviewExport.ExportDamFresh."""
from pathlib import Path
import struct, math
import numpy as np
import bpy
from mathutils import Vector
base=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
f=open(base/'Logs/DamReview.bin','rb')
def read(fmt):
    return struct.unpack('<'+fmt,f.read(struct.calcsize('<'+fmt)))
def count():
    return read('i')[0]
eye=read('3f')
direction=Vector(read('3f'))
fov=read('f')[0]
mats={}
def material():
    color=read('3f')
    scale=read('2f')
    path=f.read(count()).decode()
    key=(color,scale,path)
    if key in mats: return mats[key]
    m=bpy.data.materials.new('Finish')
    m.use_nodes=True
    tree=m.node_tree
    bs=tree.nodes.get('Principled BSDF')
    bs.inputs['Base Color'].default_value=(*color,1)
    bs.inputs['Roughness'].default_value=.62
    if path and Path(path).suffix.lower() in ['.png','.jpg']:
        tex=tree.nodes.new('ShaderNodeTexImage')
        tex.image=bpy.data.images.load(path,check_existing=True)
        coord=tree.nodes.new('ShaderNodeTexCoord')
        mult=tree.nodes.new('ShaderNodeVectorMath')
        mult.operation='MULTIPLY'
        mult.inputs[1].default_value=(*scale,1)
        tree.links.new(coord.outputs['UV'],mult.inputs[0])
        tree.links.new(mult.outputs[0],tex.inputs[0])
        tint=tree.nodes.new('ShaderNodeMixRGB')
        tint.blend_type='MULTIPLY'
        tint.inputs[0].default_value=1
        tint.inputs[2].default_value=(*color,1)
        tree.links.new(tex.outputs[0],tint.inputs[1])
        tree.links.new(tint.outputs[0],bs.inputs['Base Color'])
    mats[key]=m
    return m
while (n:=count()):
    data=np.fromfile(f,'<f4',n*8).reshape(-1,8)
    materials=[]
    faces=[]
    groups=[]
    for i in range(count()):
        materials.append(material())
        idx=np.fromfile(f,'<i4',count()).reshape(-1,3)[:,::-1]
        faces.append(idx)
        groups.extend([i]*len(idx))
    if not faces: continue
    indices=np.concatenate(faces)
    mesh=bpy.data.meshes.new('Track')
    mesh.from_pydata(data[:,:3].tolist(),[],indices.tolist(),shade_flat=False)
    for m in materials: mesh.materials.append(m)
    mesh.polygons.foreach_set('material_index',np.array(groups,dtype=np.int32))
    mesh.uv_layers.new().data.foreach_set('uv',data[indices.flatten(),6:].flatten())
    mesh.normals_split_custom_set_from_vertices(data[:,3:6].tolist())
    scene.collection.objects.link(bpy.data.objects.new('Track',mesh))
bpy.ops.object.camera_add(location=eye)
cam=scene.camera=bpy.context.object
cam.rotation_euler=direction.to_track_quat('-Z','Y').to_euler()
cam.data.angle=2*math.atan(math.tan(math.radians(fov)/2)*16/9)
cam.data.clip_end=600
bpy.ops.object.light_add(type='SUN')
sun=bpy.context.object
sun.rotation_euler=Vector((.567,-.63,-.53)).to_track_quat('-Z','Y').to_euler()
sun.data.energy=4
sun.data.angle=.085
sun.data.color=(1,.79,.53)
scene.world=bpy.data.worlds.new('Valley')
scene.world.color=(.46,.661,.97)
scene.world.use_nodes=True
bg=scene.world.node_tree.nodes.get("Background")
bg.inputs[0].default_value=(.46,.69,1,1)
bg.inputs[1].default_value=1.15
scene.render.engine='CYCLES'
scene.cycles.samples=6
scene.cycles.max_bounces=3
scene.cycles.use_denoising=True
scene.render.resolution_x=1280
scene.render.resolution_y=720
scene.render.resolution_percentage=100
scene.render.filepath=str(base.parent/'Docs/Previews/Tracks/Dam56Blender.png')
bpy.ops.render.render(write_still=True)
