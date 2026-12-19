"""blender -b --factory-startup -P spillway.py. X points downstream, Z up."""
from pathlib import Path
import math, random, struct
import bpy
base = Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
rng=random.Random(42)
sink=(base/'Cascade.bytes').open('wb')
def emit(name, verts, faces, color):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(verts,[],faces)
    obj=bpy.data.objects.new(name,mesh)
    bpy.context.scene.collection.objects.link(obj)
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=(*color,1)
    mesh.materials.append(mat)
    for p in mesh.polygons:
        p.use_smooth=True
    mesh.calc_loop_triangles()
    sink.write(struct.pack('<ii',len(mesh.vertices),len(mesh.loop_triangles)))
    for v in mesh.vertices:
        sink.write(struct.pack('<fff',*v.co))
    for tri in mesh.loop_triangles:
        sink.write(struct.pack('<iii',*tri.vertices))
# Horizontal lip, roll, free fall and flared foot.
profile=[(-.45,10.13),(.04,10.12),(.31,10.06),(.53,9.88),(.77,9.51),
         (.98,8.91),(1.25,7.68),(1.57,5.43),(1.89,3),(2.15,1.37),(2.46,.57),(2.8,.16)]
v=[]; f=[]
for j,(x,z) in enumerate(profile):
    for i in range(33):
        t=i/32
        swell=.5+.5*math.sin(t*26+.14*z)
        v.append((x+(.085*math.cos(64*t)+.22*swell)*min(1,max(0,x)),
                  (t-.5)*(6.42-.45*math.sin(z*.31)),z))
        if i and j:
            k=len(v)-1
            f.append((k-34,k-33,k,k-1))
emit('Falls',v,f,(.07,.49,.76))
# Overlapping domes form a frothy apron at the impact line.
v=[]; f=[]
for i in range(17):
    x=rng.uniform(2.22,2.8)
    y=(i-8)*.35
    r=rng.uniform(.36,.66)
    h=rng.uniform(.48,1.17)
    for j in range(5):
        start=len(v)
        for n in range(8):
            a=math.pi*n/4
            size=r*math.cos(j*.385)*rng.uniform(.9,1.08)
            v.append((x+size*math.cos(a),y+size*math.sin(a),.08+h*math.sin(j*.385)))
            if j:
                k=start+n
                l=start+(n+1)%8
                f.append((k-8,l-8,l,k))
    f.append(tuple(range(start,start+8)))
emit('Foam',v,f,(.72,.94,1))
sink.close()
bpy.ops.wm.save_as_mainfile(filepath=str(base.parents[3]/'CopperFalls.blend'))
