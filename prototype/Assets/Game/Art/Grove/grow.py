"""Run Blender --background --factory-startup --python grow.py to regenerate source and Unity templates."""
import bpy, random, math, json
from pathlib import Path
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from math import sin, cos, pi
dest=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
random.seed(173)
rand=random.uniform
def radial(a):
    return Vector((cos(a),sin(a),0))
Z=Vector((0,0,1))
def ring(p,r,n,phase,shade,first=False,teeth=0,drop=0):
    off=len(verts)
    for i in range(n):
        tooth=i%2
        a=phase+i*2*pi/n
        verts.append(p+radial(a)*r*(1-tooth*teeth)*rand(.91,1)+Z*drop*(tooth+rand(-.35,.35)))
        tint.append(shade+rand(-.07,.07))
        if not first:
            j=off+i
            k=off+(i+1)%n
            faces.extend([(j-n,k-n,j),(j,k-n,k)])
def cone(a,b,r):
    ring(a,r,5,0,.18,True)
    ring(b,.33*r,5,0,.72)
def cluster(p,r,t):
    # Create overlapping asymmetrical crown lobes from jittered icosahedra.
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1)
    o=bpy.context.object
    off=len(verts)
    for v in o.data.vertices:
        q=v.co
        verts.append(p+Vector((q.x*r,q.y*r,q.z*r*1.18))*rand(.83,1.12))
        tint.append(t+q.z*.38+rand(-.12,.12))
    for f in o.data.polygons:
        faces.append(tuple(off+i for i in f.vertices))
    bpy.data.objects.remove(o,do_unlink=True)
def make(maple,variant):
    global verts,faces,tint
    verts,faces,tint=[],[],[]
    lean=radial(variant)*.028
    cone(Vector((0,0,0)),Z*.82+lean,.033 if maple else .026)
    if maple:
        for k in range(6):
            a=k*2.4+variant
            p=radial(a)*rand(.134,.177)+Z*(.51+.046*k)
            cone(Z*(.27+.045*k),p,.018)
            cluster(p,rand(.127,.153),6.65+.158*k)
            cluster(p+radial(a+.71)*.074+Z*.09,.094,7.19+.16*k)
        cluster(Z*.824+lean,.153,8.09)
    else:
        # Stagger boughs at alternating heights, with upturned green tips.
        for j in range(6):
            a=variant+.74*j
            base=Z*(.15+.119*j)+lean*j/6
            r=.188-.019*j
            n=16 if j<4 else 12
            c=2.38+.195*j
            ring(base+Z*.023,.02,n,a,c,True)
            ring(base,r,n,a,c+.41,False,.48,.046)
            ring(base+Z*.079,r*.72,n,a+.048,c+1.11,False,.32,.031)
            ring(base+Z*(.21 if j<5 else .245),.003,n,a,c+.93)
        for j in range(9):
            a=2.4*j+variant
            p=Z*(.23+j*.067)+radial(a)*(.118-j*.008)
            ring(p,.052,5,a,3.28,True)
            ring(p+Z*.102-radial(a)*.045,.003,5,a,4.17)
    m=bpy.data.meshes.new(('Maple' if maple else 'Fir')+str(variant))
    m.from_pydata(verts,[],faces)
    m.update()
    tree=BVHTree.FromPolygons(verts,faces,all_triangles=True)
    pigment=m.color_attributes.new(name='PigmentAO',type='FLOAT_COLOR',domain='POINT')
    vdata=[]
    for i,v in enumerate(m.vertices):
        n=v.normal
        orient=n.to_track_quat('Z','Y')
        hits=0
        for ray in range(36):
            u=(ray+.5)/36
            direction=orient@(radial(ray*2.39996)*math.sqrt(1-u)+Z*math.sqrt(u))
            if tree.ray_cast(v.co+n*.0005,direction,.24)[0] is not None:
                hits+=1
        illumination=max(.08,min(.96,.72-.61*hits/36+.18*n.z))
        shade=max(0,min(9.9,tint[i]))
        pigment.data[i].color=(shade/16,illumination,0,1)
        x,y,z=v.co
        vdata.extend(round(value,5) for value in (x,z,-y,shade,illumination))
    obj=bpy.data.objects.new(m.name,m)
    bpy.context.collection.objects.link(obj)
    obj.location.x=variant*.69+(1.5 if maple else 0)
    return dict(points=vdata,indices=[i for tri in faces for i in tri])
trees=[make(maple,i) for maple in (False,True) for i in range(2)]
print([(len(t['points'])//5,len(t['indices'])//3) for t in trees])
(dest/'Crowns.json').write_text(json.dumps(dict(trees=trees),separators=(',',':')))
# Keep the editable source outside Assets so Unity does not launch Blender on import.
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(dest.parents[3]/'CopperGrove.blend'))
