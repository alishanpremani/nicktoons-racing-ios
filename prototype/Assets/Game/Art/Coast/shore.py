"""Blender 5 background generator. Exports tinted, travel-ready meshes in Unity axes."""
from math import pi,sin,cos
from mathutils import Vector as V
import random,json,bpy
from pathlib import Path
bpy.ops.wm.read_factory_settings(use_empty=True)
random.seed(741)
colors='653826 92512D D78045 F9B263 15634A 27A963 8DD03B C8E763 FFF0CA E53A37 153048 FFB12D 2EBCCA F5697B 6B4AA5 E19754'.split()
Z=V((0,0,1))
def ray(a):return V((cos(a),sin(a),0))
verts=[];faces=[];dyes=[];models=[]
def face(c,*p):
    n=len(verts)
    verts.extend(p)
    faces.append(tuple(range(n,n+len(p))))
    dyes.append(c)
def loft(seq,c,n=12,p=V((0,0,0)),phase=0,oval=1):
    for j,(h,r) in enumerate(seq):
        rim=[p+V((r*cos(phase+i*2*pi/n),r*sin(phase+i*2*pi/n)*oval,h)) for i in range(n)]
        if j:
            for i in range(n):
                d=c[(j-1)%len(c)] if type(c)==list else c
                face(d,b[i-1],b[i],rim[i],rim[i-1])
        b=rim
    face(d,*rim)
def rod(a,b,r,c):
    d=b-a
    q=d.to_track_quat('Z','Y')
    off=len(verts)
    loft([(0,r),(d.length,r)],c,6)
    verts[off:]=[a+q@v for v in verts[off:]]
def finish(name):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(verts,[],faces)
    mesh.update()
    obj=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(obj)
    obj.location.x=len(models)*18
    pig=mesh.color_attributes.new(name='Albedo',type='FLOAT_COLOR',domain='POINT')
    points=[];ind=[]
    for poly,c in zip(mesh.polygons,dyes):
        for i in poly.vertices:
            x,y,z=mesh.vertices[i].co
            shade=.84+.13*poly.normal.z+.05*sin(z*1.4)
            pig.data[i].color=tuple((a/255)**2.2*shade for a in bytes.fromhex(colors[c]))+(1,)
            points.extend(round(v,4) for v in (x,z,-y,c,shade))
    for t in mesh.loop_triangles:ind.extend(t.vertices)
    assert max(ind)<len(points)//5
    print(name,len(ind)//3)
    models.append(dict(points=points,indices=ind))
    verts.clear();faces.clear();dyes.clear()
for k in range(11):
    p=V((.008*k*k,0,.69*k-.32))
    if k:rod(prev,p,.31-k*.011,1);rod(p-Z*.085,p,.34-k*.011,0)
    prev=p
for k in range(12):
    a=k*2.4
    D=ray(a);T=ray(a+pi*.5)
    for j in range(8):
        t=j/7
        mid=p+D*(t*3.29)+Z*(sin(t*2.78)*1.26+t*(k%3-1.58))
        w=.06+.72*sin(t*pi)
        if j:
            for s in (-1,1):
                tip=mid+T*w*s+D*.28-Z*.33
                color=4+(k%2)+(j>4)
                face(color,old,mid,tip)
                face(color,tip,mid,old)
                face(color,old,tip,old+T*s*w*.8-Z*.23)
                face(color,old+T*s*w*.8-Z*.23,tip,old)
        old=mid
for i in range(4):loft([(-.75,.05),(-.58,.21),(-.33,.21),(-.19,.09)],0,7,p+ray(i*1.57)*.29)
finish('Wind palm')
for k in range(2):
    for j in range(5):
        offset=ray(j*2.4)*(2.6 if j else 0)
        h=14 if j==0 else random.uniform(5,13)
        r=4 if j==0 else random.uniform(2.1,3.4)
        loft([(-2,r),(.22*h,r*.96),(.31*h,r*.98),(.58*h,r*.89),(.61*h,r*.87),(.93*h,r*.8),(h,r*.72),(h+.35,r*.7)], [1,15,2,3,15 if k else 2,4,5],8,offset,j*1.31)
    finish('Sandstone '+str(k))
loft([(-1,9),(1,7),(2,5),(2.7,3.5)], [1,2,3])
loft([(2.6,3.5),(4,3.25),(8,2.96),(12,2.68),(16,2.4),(20,2.07),(23,1.9)], [10,8,9,8,9,8],18)
loft([(22.9,2),(23.85,3.18),(24.15,3.18),(24.25,1.76),(27.6,1.76),(27.8,2.65),(30,.25)], [10,9,10,11,10,9],18)
for i in range(12):
    d=ray(i*pi/6)
    rod(d*1.79+Z*24,d*1.79+Z*27.8,.093,10)
    rod(d*3+Z*24,d*3+Z*25,.072,10)
    rod(d*3+Z*25,ray((i+1)*pi/6)*3+Z*25,.07,10)
    if i%3==0:
        for h,r in [(6,3.08),(14,2.55),(21,2.02)]:
            rod(d*(r-.23)+Z*h,d*(r+.05)+Z*h,.43,10)
finish('Beacon')
loft([(-.55,3.3),(.5,5),(.74,5.13),(.91,4.8)], [10,9,8],12,oval=.32)
rod(Z*.9,Z*10,.085,0)
for s in (-1,1):
    a=V((s*.22,0,1.4));b=V((s*4,0,1.4));c=V((s*.22,0,9.6 if s>0 else 7.3))
    for j in range(3):
        u,v=j/3,(j+1)/3
        q=[a.lerp(c,u),b.lerp(c,u),b.lerp(c,v),a.lerp(c,v)]
        if j==2:q.pop()
        face(8 if j!=1 else 12 if s>0 else 9,*q)
        face(8 if j!=1 else 12 if s>0 else 9,*reversed(q))
finish('Lateen')
loft([(-1,4.2),(.55,4.2),(5,4.2),(5.1,5.1),(5.62,5.1)], [10,12,8,11],16)
for i in range(16):
    d=ray(i*pi/8);e=ray((i+1)*pi/8)
    face(9 if i%2 else 8,d*5.1+Z*5.62,e*5.1+Z*5.62,Z*11)
    rod(d*4.2+Z*.5,d*4.2+Z*5,.12,8)
rod(Z*10.8,Z*13,.08,10)
face(11,Z*13,Z*11.42,Z*12.2+ray(0)*3.25)
face(11,Z*13,Z*12.2+ray(0)*3.25,Z*11.42)
finish('Marquee')
Path(__file__).with_name('Shore.json').write_text(json.dumps(dict(models=models,palette=colors),separators=(',',':')))
