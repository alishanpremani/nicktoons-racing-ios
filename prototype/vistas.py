"""Original scenic miniatures. Run Blender -b -t 3 -P vistas.py [-- save] from prototype.
The optional blend is an editable contact sheet. Every object is authored around a local
mount. Keep vertex color Paint (sRGB, alpha = motion weight) when modifying geometry.
"""
import bpy, math, random, struct, sys
from pathlib import Path
from mathutils import Vector as V
from math import sin, cos, tau

bpy.ops.wm.read_factory_settings(use_empty=True)
folder = Path(__file__).resolve().parent / 'Assets/Game/Resources/Vistas'
rng = random.Random(512)
verts, faces, colors, models = [], [], [], []
ink, navy, white, gold, red, cyan = '1b263e','244d69','ffefd2','ffbf33','fa493b','29ddd1'

def point(p,c,w=0):
    x,y,z=p
    verts.append((x,-z,y))
    colors.append((*[v/255 for v in bytes.fromhex(c)],w))
    return len(verts)-1

def face(c,*pts,w=0):
    faces.append([point(p,c,w) for p in pts])

def rod(c,a,b,r,R=None,n=8):
    d=V(b)-V(a)
    u=d.orthogonal().normalized()
    v=d.cross(u).normalized()
    rings=[]
    for p,size in [(V(a),r),(V(b),R if R!=None else r)]:
        rings.append([point(p+size*(u*cos(i*tau/n)+v*sin(i*tau/n)),c) for i in range(n)])
    lo,hi=rings
    faces.extend((lo[::-1],hi))
    for i in range(n): faces.append([lo[i-1],lo[i],hi[i],hi[i-1]])

def body(c,p,s,n=10,m=6,w=0):
    x,y,z=p
    last=None
    for j in range(m+1):
        a=(j/m-.5)*math.pi
        ring=[point((x+s[0]*cos(a)*sin(tau*i/n),y+s[1]*sin(a),z+s[2]*cos(a)*cos(tau*i/n)),c,w) for i in range(n)]
        if last:
            for i in range(n):
                if j==1: faces.append([last[i],ring[i],ring[i-1]])
                elif j==m: faces.append([last[i-1],last[i],ring[i]])
                else: faces.append([last[i-1],last[i],ring[i],ring[i-1]])
        last=ring

def finish(name):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(verts,[],faces)
    mesh.update()
    paint=mesh.color_attributes.new(name='Paint',type='BYTE_COLOR',domain='POINT')
    for dest,col in zip(paint.data,colors): dest.color_srgb=col
    mesh.color_attributes.active_color=paint
    obj=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(obj)
    obj.location=(len(models)%4*45,len(models)//4*30,0)
    models.append(obj)
    verts.clear();faces.clear();colors.clear()

def export(course):
    with open(folder/(course+'.bytes'),'wb') as f:
        f.write(struct.pack('<II',1,len(models)))
        for obj in models:
            mesh=obj.data
            mesh.calc_loop_triangles()
            data=mesh.color_attributes['Paint'].data
            f.write(struct.pack('<16sII',obj.name.encode(),len(mesh.vertices),len(mesh.loop_triangles)))
            for v,col in zip(mesh.vertices,data):
                x,y,z=v.co
                f.write(struct.pack('<fff4B',x,z,-y,*[round(t*255) for t in col.color_srgb]))
            for t in mesh.loop_triangles: f.write(struct.pack('<3H',*t.vertices))
            print(course,obj.name,len(mesh.loop_triangles))
    for obj in models: obj.location.y+=['Boardwalk','Timber','Foundry','Pelagic'].index(course)*75
    models.clear()

# Scalloped fabric balloon with alternating gores, waist stripe, suspension and wicker basket.
def balloon():
    profile=[(.76,1.9),(1.1,2.25),(2.25,3.7),(3.25,5.35),(3.6,6.6),(3.65,7.1),(3.42,8.45),(2.62,9.6),(1.4,10.35),(.12,10.6)]
    for i in range(32):
        def at(k,j):
            r,y=profile[j]
            a=tau*k/32
            r*=.965 if k%2==0 else 1
            return (cos(a)*r,y,sin(a)*r)
        for j in range(len(profile)-1):
            c=([red,white,red,gold][(i//2)%4] if j>1 else navy) if j!=4 else white
            face(c,at(i,j),at(i,j+1),at(i+1,j+1),at(i+1,j))
    for s in (-1,1):
        for q in (-1,1): rod(ink,(s*.48,.5,q*.48),(s*.58,2,q*.58),.04)
    rod('a75530',(0,-.7,0),(0,.58,0),.68,.88,10)
    rod(gold,(0,.46,0),(0,.66,0),.92)
    body(gold,(0,1,0),(.23,.58,.23),6,4)
balloon()
finish('Balloon')
def bunting(palette,sag):
    for i in range(26):
        def knot(j): return ((j-13)*1.3,10.9-sag*sin(math.pi*j/26),0)
        a,b=knot(i),knot(i+1)
        rod(ink,a,b,.045,n=4)
        faces.append([point(a,palette[i%len(palette)]),point(b,palette[i%len(palette)]),
                      point(((a[0]+b[0])/2,a[1]-1.18,.18),palette[i%len(palette)],1)])
    for s in (-1,1):
        x=16.9*s
        rod(navy,(x,-4,0),(x,11.3,0),.21,.115)
        for j in range(4): rod(white,(x,7+j,0),(x,7.36+j,0),.15)
        body(gold,(x,11.4,0),(.29,.36,.29),8,4)
bunting([red,gold,cyan,white],1.65)
finish('Regatta')
# Pavilion wheel, separate bearing to keep the frame still.
for s in (-1,1):
    for z in (-1,1): rod(navy,(s*5,-18,z*2.3),(0,0,z*1.4),.55,.32)
    rod(white,(s*4,-14,-1.9),(-s*4,-14,-1.9),.18)
finish('Bearing')
for j in range(24):
    def rim(k,r,z=0): return (r*cos(k*tau/24),r*sin(k*tau/24),z)
    for r,c in [(11.7,red),(10.5,gold)]:
        rod(c,rim(j,r),rim(j+1,r),.2,n=6)
    rod(white,rim(j,10.5),rim(j+1,11.7),.10,n=4)
    if not j%2:
        rod(white,(0,0,0),rim(j,11.7),.13,n=5)
        x,y,_=rim(j,12.25)
        body([cyan,red,gold][(j//2)%3],(x,y,0),(1.28,1.28,1.15),8,5)
        body(navy,(x,y,-.6),(.84,.84,.7),8,5)
rod(red,(0,0,-2),(0,0,2),1.65,n=20)
rod(gold,(0,0,-2.1),(0,0,2.1),1.1,n=14)
finish('Sunwheel')
export('Boardwalk')

# Riveted rail trestle and timber bents.
rust,iron,cedar='bb4a22','234350','8a4a32'
for side in (-1,1):
    x=17*side
    for z in (-1.25,1.25):
        rod(cedar,(x,-4,z),(x,11.4,z),.72,.4)
        rod(iron,(x,3,z),(x*.73,9,z),.34,n=4)
        for h in (1,4,7,10): rod(gold,(x,h,z),(x,h+.26,z),.66)
    rod(iron,(x,5,-1.7),(x,5,1.7),.27)
for z in (-1.25,1.25):
    for y in (9.2,12.6): rod(iron,(-20,y,z),(20,y,z),.45,n=4)
    for i in range(10):
        x=i*4-20
        rod(rust,(x,9.2,z),(x+4,12.6,z),.25,n=4)
        rod(rust,(x,12.6,z),(x+4,9.2,z),.25,n=4)
        rod(iron,(x,9.2,z),(x,12.6,z),.21,n=4)
        body(gold,(x,9.2,z*1.27),(.18,.18,.18),6,3)
for i in range(-20,21): rod(cedar,(i,9.36,-1.72),(i,9.36,1.72),.34,n=4)
finish('Trestle')
# Autumn vine canopy.
for k in range(14):
    x,y,z=rng.uniform(-1.5,1.5),rng.uniform(1,3.8),rng.uniform(-2,2)
    rod(cedar,(0,-1,0),(x,y,z),.145,.04,5)
    for i in range(4):
        p=V((x,y,z))
        a=tau*i/4+k
        d=V((cos(a),rng.uniform(.18,1.1),sin(a)))
        u=V((sin(a),0,-cos(a)))*.39
        c=rng.choice(['e7481c','f57320','ffa51d','af3025','ffd74c'])
        faces.append([point(p,c),point(p+d*.5-u,c,.3),point(p+d,c,.8),point(p+d*.5+u,c,.3)])
finish('Sumac')
for i in range(36):
    x,y,z=rng.uniform(-9,9),rng.uniform(-2,3),rng.uniform(-4,4)
    face(rng.choice([red,gold,'ff9420']),(x,y,z),(x+.2,y+.18,z),(x+.38,y+.04,z+.15),(x+.19,y-.08,z+.13),w=(y+2)/5)
finish('Leaves')
for i in range(34):
    x,y,z=rng.uniform(-.7,.7),rng.uniform(0,1.3),rng.uniform(-3.6,3.6)
    body(rng.choice(['dafffd','a3e8fd','ffffff']),(x,y,z),(.11,.19,.12),5,3,y/1.8)
finish('Spray')
export('Timber')
# Wetlands. Heat exchanger with vents, striped shroud and three rotating impellers.
acid='caff36'
for s in (-1,1):
    x=17.3*s
    rod(ink,(x,-5,0),(x,10,0),1.1)
    rod(iron,(x,7,0),(x*.73,10,0),.78)
    for j in range(5):
        rod(acid,(x,1+j*.65,0),(x,1.3+j*.65,0),1.13)
    rod(navy,(x,10,0),(x,15,0),1.28)
    rod(cyan,(x,14.7,0),(x,15.3,0),1.15)
for y,r in [(10,1.1),(14,.36)]:
    rod(ink,(-18,y,0),(18,y,0),r,n=10)
    for x in range(-16,17,4): rod(navy,(x-.26,y,0),(x+.26,y,0),r*1.18,n=10)
for y in (9.7,10.3):
    rod(acid,(-14,y,-1.05),(14,y,-1.05),.073,n=5)
for x in (-8,0,8):
    rod(iron,(x,12,1),(x,12,-1.25),3.45,n=24)
    rod('061328',(x,12,-1.25),(x,12,-1.33),3.1,n=24)
    for j in range(12):
        a=j*tau/12
        body(cyan,(x+3.28*sin(a),12+3.28*cos(a),-1.31),(.115,.115,.12),6,3)
finish('HeatExchange')
for j in range(7):
    a=j*tau/7
    def blade(r,k,z): return (r*cos(k+a),r*sin(k+a),z)
    face('67b0ac',blade(.52,0,0),blade(2.88,.19,.03),blade(2.77,.7,-.3),blade(.6,.65,-.25))
    face(acid,blade(2.55,.18,.01),blade(2.89,.19,.02),blade(2.78,.7,-.31),blade(2.55,.7,-.3))
rod(gold,(0,0,-.42),(0,0,.05),.72,n=12)
finish('Fan')
for j in range(13):
    x,z=rng.uniform(-1,1),rng.uniform(-1.3,1.3)
    h=rng.uniform(1.3,3.6)
    rod('22735c',(x,-1,z),(x,h,z),.103,.04,5)
    a=rng.uniform(0,tau)
    for s in (-1,1):
        face('66bb63',(x,0,z),(x+.2,h*.35,z),(x+cos(a)*s,h*.75,z+sin(a)*s),(x-.16,h*.4,z),w=.4)
    body('c94b43',(x,h,z),(.15,.46,.15),6,4)
    body(acid,(x,h+.43,z),(.08,.12,.08),5,3)
finish('Reeds')
for i in range(20):
    p=(rng.uniform(-1.8,1.8),rng.uniform(.5,4.6),rng.uniform(-4,4))
    body(rng.choice([acid,'fff093']),p,(.07,.09,.07),4,2,1)
finish('Fireflies')
# Night survey blimp with ventral cabin, luminous ports, stabilizers.
body('227886',(0,0,0),(8.6,3.02,2.87),24,12)
for x in (-4,4):
    rod(ink,(x-.4,0,0),(x+.4,0,0),2.79,2.79,20)
    rod(acid,(x-.15,0,0),(x+.15,0,0),2.83,2.83,20)
body(ink,(0,-2.84,0),(3.12,1.21,1.66))
for j in range(7):
    x=(j-3)*.62
    body(cyan,(x,-3.24,-1.46+x*x*.11),(.23,.23,.14),8,4)
for j in range(4):
    a=j*tau/4
    face('ec6544',(-5.8,cos(a)*1.72,sin(a)*1.72),(-7.3,cos(a)*4,sin(a)*4),(-9.75,cos(a)*3.72,sin(a)*3.72),(-8,0,0))
finish('Airship')
export('Foundry')

# Blue water. Mantas with flexing wings, pale undersides and spotted backs.
for s in (-1,1):
    rows=[(0,0,2.1,-2.1),(.86,.12,1.75,-2.4),(1.8,.08,1.2,-1.67),(3.6,.35,.23,-1.1),(5.2,.77,-.92,-1.45)]
    def at(j,k):
        x,y,a,b=rows[j]
        return (s*x,y+.32*sin(k*math.pi)*(1-x/5.2),a+(b-a)*k)
    for j in range(4):
        for k in range(4):
            c=['20b3c8','276eaf','31428c','46368b'][k]
            pts=[at(j,k*.25),at(j+1,k*.25),at(j+1,(k+1)*.25),at(j,(k+1)*.25)]
            faces.append([point(p,c,(p[0]/5.2)**2) for p in pts])
            faces.append([point((x,y-.09,z),'8cfff5' if k!=3 else '4580af',(x/5.2)**2) for x,y,z in pts])
    for j in (1,2,3):
        x,y,z=at(j,.5)
        body('aefbf9',(x,y,z),(.125,.065,.105),6,3,(x/5.2)**2)
    rod('26bbd2',(.72*s,0,-1.83),(s,-.14,-2.99),.2,.07)
    body(ink,(.86*s,.09,-2.14),(.19,.19,.18))
    body('71ffdd',(.86*s,.08,-2.26),(.1,.12,.1),6,4)
rod(navy,(0,0,1),(0,-.42,6),.18,.04)
finish('Manta')
for i in range(8):
    x,y,z=rng.uniform(-2.5,2.5),rng.uniform(-1.6,1.6),rng.uniform(-3,3)
    body([gold,'ff6164',white][i%3],(x,y,z),(.66,.29,.15),8,4)
    face(red,(x-.47,y,z),(x-1.01,y+.32,z),(x-.96,y-.29,z),w=1)
    for side in (-1,1): body(ink,(x+.33,y+.06,z+side*.12),(.057,.065,.05),5,3)
finish('Shoal')
def branch(a,angle,length,r,n):
    d=V((sin(angle),cos(angle),rng.uniform(-.16,.16)))
    b=a+length*d
    rod(['ffab81','ff6979','e93c77','a02f78','652e71'][n],a,b,r,r*.76,5)
    if n:
        for s in [-1,1]: branch(b,.73*angle+s*rng.uniform(.31,.86),length*.81,r*.74,n-1)
    else: body('ffdab3',b,(.114,.16,.114),5,3,.3)
for j in range(3): branch(V((0,-.65,0)),(j-1)*.85,1.52,.245,4)
finish('SeaFan')
for j in range(18):
    x,y,z=rng.uniform(-1,1),rng.uniform(0,7),rng.uniform(-1,1)
    r=rng.uniform(.06,.2)
    body('43daca',(x,y,z),(r,r,r),6,4,y/7)
    body('e6fff9',(x+r*.42,y+r*.6,z-r*.53),(r*.34,r*.32,r*.35),5,3,y/7)
finish('Pearls')
export('Pelagic')
if 'save' in sys.argv:
    bpy.ops.wm.save_as_mainfile(filepath=str(folder.parents[3]/'Logs/Vistas.blend'),compress=True)
