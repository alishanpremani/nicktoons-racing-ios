"""Blender --background --factory-startup --python reef.py. Bake mobile reef templates."""
import bpy, random, struct, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from pathlib import Path
from math import sin,cos,pi
bpy.ops.wm.read_factory_settings(use_empty=True)
root=Path(__file__).resolve().parent
stream=open(root/'Reef.bytes','wb')
random.seed(768)
rand=random.uniform
Z=Vector((0,0,1))
def ray(a): return Vector((cos(a),sin(a),0))
def pigment(hex): return Vector(bytes.fromhex(hex))
def tube(rows,sides):
    for row,(pos,r,col) in enumerate(rows):
        offset=len(verts)
        for j in range(sides):
            verts.append(pos+ray(j*2*pi/sides)*r)
            colors.append(pigment(col))
            if row:
                a=offset+j
                b=offset+(j+1)%sides
                tris.extend([(a-sides,b-sides,a),(b-sides,b,a)])
def write(name):
    m=bpy.data.meshes.new(name)
    m.from_pydata(verts,[],tris)
    m.update()
    obj=bpy.data.objects.new(name,m)
    bpy.context.collection.objects.link(obj)
    obj.location.x=len(bpy.context.scene.objects)*2
    bvh=BVHTree.FromPolygons(verts,tris,all_triangles=True)
    attr=m.color_attributes.new(name='Baked',type='BYTE_COLOR',domain='POINT')
    stream.write(struct.pack('<ii',len(verts),len(tris)*3))
    for i,v in enumerate(m.vertices):
        n=v.normal
        rotation=n.to_track_quat('Z','Y')
        shade=.95+.16*n.z
        for j in range(24):
            u=(j+.5)/24
            d=rotation@(ray(j*2.39996)*math.sqrt(u)+Z*math.sqrt(1-u))
            if bvh.ray_cast(v.co+.0001*n,d,.32)[0] is not None: shade-=.022
        rgb=[max(0,min(255,int(x*shade))) for x in colors[i]]
        attr.data[i].color_srgb=tuple(x/255 for x in rgb)+(1,)
        x,y,z=v.co
        stream.write(struct.pack('<fffBBB',x,z,-y,*rgb))
    for t in tris: stream.write(struct.pack('<iii',*t))
    print(name,len(verts),len(tris))
    verts.clear();tris.clear();colors.clear()
verts,tris,colors=[],[],[]
for low,mid,light in [('741143','f04457','ffe089'),('33257d','a054eb','ff97e4'),('004577','00bcb8','caff92')]:
    for i in range(6):
        a=i*2.4
        height=1 if not i else rand(.44,.86)
        r=height*rand(.123,.18)
        radial=ray(a)
        def at(t): return Z*(height*t)+radial*(.034*t+.215*bool(i)+.15*t*t*bool(i))
        tube([(at(-.08),r*.59,low),(at(.5),r*.9,mid),(at(.89),r*.92,mid),
              (at(.969),r*1.09,light),(at(1),r*.91,light),(at(.959),r*.7,mid),
              (at(.784),r*.54,low),(at(.697),.001,'260d44')],8)
    write('Chalice '+mid)
for tone,edge in [('00b596','d4fd68'),('f65f32','fff181')]:
    for j in range(18):
        side=ray(2.4*j)
        h=rand(.64,1) if j<6 else rand(.3,.76)
        limb=[]
        for k in range(6):
            t=k/5
            p=side*(.05+.017*j+t*.174)+Z*(h*t-.055)+ray(2.4*j+.96)*sin(7*t+j)*.048
            limb.append((p,[.034,.057,.068,.061,.039,.002][k],['06446c',tone,tone,tone,edge,edge][k]))
        tube(limb,5)
    write('Flame grass '+tone)
for low,belly,light in [('702777','fc5ba1','ffecd2'),('294195','42cdec','f0fff2')]:
    tube([(Z*.46,.001,low),(Z*.49,.39,low),(Z*.445,.45,light),(Z*.5,.475,belly),
          (Z*.74,.397,belly),(Z*.862,.24,light),(Z*.90,.001,light)],18)
    for j in range(8):
        side=ray(j*pi/4)
        tube([(Z*(.46*t/6)+side*(.257+.05*cos(j+t)) + ray(j*pi/4+1.57)*sin(t+j)*.036,
              .004+.003*t,light if t<3 else belly) for t in range(7)],5)
    write('Drifting bell '+belly)
stream.close()
