"""Blender source for the wetland refinery, export a packed mobile mesh library."""
from pathlib import Path
from math import sin, cos, pi, sqrt
import random, struct
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

folder=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
random.seed(8888)
R=random.uniform
palette=['182437','324459','526977','94b1ac','e4d2aa','b4472d','eb7325','ffb819',
         '362734','4b4437','133e44','136359','27966e','7abe44','bbc93c','68407a',
         '00e8e4','c4ff3c','ff498b','ffd857']
materials=[]
for i,hexcode in enumerate(palette):
    m=bpy.data.materials.new(hexcode)
    m.diffuse_color=tuple((n/255)**2.2 for n in bytes.fromhex(hexcode))+(1,)
    materials.append(m)
models=[]
parts=[]
def tint(i):
    o=bpy.context.object
    o.data.materials.append(materials[i])
    parts.append(o)
    return o
def box(i,loc,size,roll=0):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc)
    o=tint(i)
    o.scale=size
    o.rotation_euler.y=roll
def stone(i,loc,size,detail=1):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=detail,location=loc)
    o=tint(i)
    o.scale=size
    o.rotation_euler.z=R(0,6)
    for v in o.data.vertices: v.co*=R(.82,1.15)
def tube(i,a,b,r,t=None,n=10):
    a,b=Vector(a),Vector(b)
    bpy.ops.mesh.primitive_cone_add(vertices=n,radius1=r,radius2=r if t is None else t,
        depth=(b-a).length,location=(a+b)*.5)
    o=tint(i)
    o.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler()
def vertical(i,x,y,z,h,r,t=None,n=14):
    tube(i,(x,y,z),(x,y,z+h),r,t,n)
def finish(name):
    bpy.ops.object.select_all(action='DESELECT')
    for p in parts: p.select_set(True)
    bpy.context.view_layer.objects.active=parts[0]
    bpy.ops.object.join()
    o=bpy.context.object
    o.name=name
    bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    m=o.data
    m.calc_loop_triangles()
    m.update()
    tree=BVHTree.FromPolygons([v.co for v in m.vertices],[t.vertices[:] for t in m.loop_triangles],all_triangles=True)
    colors=m.color_attributes.new(name='Baked',type='FLOAT_COLOR',domain='POINT')
    mats=[0]*len(m.vertices)
    for f in m.polygons:
        for k in f.vertices: mats[k]=palette.index(o.data.materials[f.material_index].name)
    data=bytearray()
    for v in m.vertices:
        normal=v.normal
        orient=normal.to_track_quat('Z','Y')
        rays=18
        occ=0
        for i in range(rays):
            a=2.39996*i
            u=(i+.5)/rays
            d=orient@Vector((cos(a)*sqrt(1-u),sin(a)*sqrt(1-u),sqrt(u)))
            if tree.ray_cast(v.co+normal*.002,d,2.2)[0] is not None: occ+=1
        shade=min(1,max(.24,.84+.21*normal.z-.55*occ/rays))
        k=mats[v.index]
        if k>=16: shade=1
        colors.data[v.index].color=tuple(c*shade for c in materials[k].diffuse_color[:3])+(1,)
        x,y,z=v.co
        data.extend(struct.pack('<fffBB',x,z,y,k,round(31*shade)))
    for t in m.loop_triangles:
        a,b,c=t.vertices
        data.extend(struct.pack('<HHH',a,c,b))
    footprint=max(sqrt(v.co.x**2+v.co.y**2) for v in m.vertices)
    print(name,len(m.vertices),len(m.loop_triangles),footprint)
    models.append(struct.pack('<iif',len(m.vertices),len(m.loop_triangles),footprint)+data)
    o.location.x=32*len(models)
    parts.clear()

# Ribbed cooling stack with spiral service lights and hazard bands.
z=0
for height,r,end,k in [(1.6,5,4.9,1),(.8,5,5,7),(2.6,4.9,4.4,1),(6,4.4,3,3),
                       (3,3,2.86,3),(2,2.86,2.95,5),(2,2.95,3.2,4),
                       (2.2,3.2,3.72,5),(.52,3.95,3.95,1),(.23,3.8,3.8,16)]:
    vertical(k,0,0,z,height,r,end,20)
    z+=height
for j in range(14):
    a=2*pi*j/14
    x,y=cos(a),sin(a)
    tube(2,(x*4.91,y*4.91,.3),(x*2.89,y*2.89,14),.13,n=5)
    tube(19,(x*4.86,y*4.86,3),(x*4.72,y*4.72,4.35),.13,n=5)
vertical(0,0,0,z,.04,3.45,n=20)
finish('Reactor')

# Pressurised neon tanks with large protected glass cores.
for x,y,h in [(-1.65,0,7),(1.4,.7,10)]:
    vertical(1,x,y,-.25,h,1.41,n=12)
    for z in (1.3,h-2):
        vertical(6,x,y,z,.39,1.55,n=12)
        vertical(0,x,y,z+.39,.2,1.55,n=12)
    vertical(17,x,y,2,h-4.12,1.43,n=12)
    for i in range(8):
        a=i*pi/4
        vertical(2,x+1.465*cos(a),y+1.465*sin(a),1.64,h-3,.115,n=5)
    vertical(3,x,y,h-.2,.71,1.44,.71,n=12)
    vertical(1,x,y,h+.5,.4,.8)
    vertical(18,x,y,h+.9,.3,.55)
finish('Tanks')

# Suspended conduits and articulated ceiling trusses in the factory.
box(1,(0,0,.6),(29,.87,.36))
for s in (-1,1):
    for j in range(5):
        x=s*(2.85+2.25*j)
        tube(2,(x-1.18,0,.5),(x+1.18,0,-.18),.142,n=6)
        tube(2,(x-1.18,0,-.18),(x+1.18,0,.5),.142,n=6)
    box(0,(s*7,0,-.17),(14,.5,.28))
    box(18 if s>0 else 17,(s*7,0,-.34),(13.9,.39,.098))
    for j in range(2):
        x=s*(8+j*2.1)
        tube(5 if j else 2,(x,-3.55,.12),(x,3.55,.12),.57,n=12)
        for y in (-2.6,2.6):
            tube(0,(x,y-.14,.12),(x,y+.14,.12),.705,n=12)
            tube(16,(x,y-.035,.12),(x,y+.035,.12),.71,n=12)
box(0,(0,0,-.08),(3.8,1.4,.81))
for j in range(3): box(19,(1.03*(j-1),0,-.509),(.76,1,.07))
finish('Conduit')

# Water tupelo, hanging willow tendrils and fan roots.
vertical(9,0,0,-.82,6,.71,.33,8)
for j in range(8):
    a=j*2.4
    x,y=cos(a),sin(a)
    tube(9,(0,0,1.6),(1.42*x,1.42*y,-.34),.52,.25,n=5)
    z=R(5,8.3)
    tube(9,(0,0,3.04),(x*1.8,y*1.8,z),.31,.104,n=6)
    stone(11+j%3,(x*1.87,y*1.87,z),(1.94,1.76,1.588))
    for t in (-.4,.3):
        px,py=2.76*x+t*y,2.76*y-t*x
        tube(10+j%3,(px,py,z+.13),(px*1.1,py*1.1,z-R(1.45,3.5)),.355,.033,n=4)
stone(12,(0,0,8.1),(2.75,2.57,2.25),2)
finish('Willow')
stone(10,(0,0,-.22),(2.2,1.77,.93),2)
for i in range(11):
    x,y=R(-1.3,1.3),R(-.85,.85)
    tube(11+i%4,(x,y,.24),(x*1.5,y*1.4,R(1.28,2.45)),.34,.014,n=4)
for i in range(3):
    x,y=R(-.88,.88),R(-1,1)
    z=R(.96,1.84)
    vertical(4,x,y,.25,z-.25,.13,.08,6)
    vertical(17,x,y,z,.137,.45,.48,8)
    vertical(15,x,y,z+.137,.35,.48,.14,8)
finish('Reeds')
(folder/'Refinery.bytes').write_bytes(bytes.fromhex(''.join(palette))+b''.join(models))
