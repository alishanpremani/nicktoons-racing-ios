"""Rebuild deployment FBXs, transparent inventory art, and a Blender contact sheet.
Blender --background --factory-startup --python-exit-code 1 --python weapon_models.py
Append -- --gold for the powered inventory and matching deployed models.
"""
import bpy, math, sys
from pathlib import Path
from mathutils import Vector
from math import sin, cos, pi
base=Path(__file__).resolve().parent
out=base/'Assets/Game/Resources/Weapons'
icons=base/'Assets/Game/Resources/ItemIcons'
powered='--gold' in sys.argv
if powered:
    out=out/'Gold'
    icons=icons/'Gold'
out.mkdir(parents=True,exist_ok=True)
icons.mkdir(parents=True,exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
objects={}
parts=[]
navy='142147'
white='FFFCE9'
gold='FFBC21'
mint='35F2EF'
pink='FF3873'
blue='275CB5'
ink='24162F'
orange='FF6528'
def finish(code):
    name='W_'+code
    if name in bpy.data.materials: return bpy.data.materials[name]
    m=bpy.data.materials.new(name)
    m.use_nodes=True
    color=tuple((v/255)**2.2 for v in bytes.fromhex(code))+(1,)
    m.diffuse_color=color
    shader=m.node_tree.nodes.get('Principled BSDF')
    shader.inputs['Base Color'].default_value=color
    shader.inputs['Roughness'].default_value=.31
    if code in (white,mint,gold):
        shader.inputs['Emission Color'].default_value=color
        shader.inputs['Emission Strength'].default_value=.32
    return m
def add(c,p,s=(1,1,1),r=(0,0,0),smooth=False):
    o=bpy.context.object
    o.data.materials.append(finish(c))
    o.location=p
    o.scale=s
    o.rotation_euler=r
    if smooth:
        for f in o.data.polygons: f.use_smooth=True
    parts.append(o)
    return o
def orb(c,p,s,r=(0,0,0),n=12):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=n,ring_count=n//2,radius=1)
    return add(c,p,(s,s,s) if type(s)!=tuple else s,r,True)
def box(c,p,s,b=.035,r=(0,0,0)):
    bpy.ops.mesh.primitive_cube_add(size=1)
    o=add(c,p,s,r)
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    if b:
        mod=o.modifiers.new('Soft trim','BEVEL')
        mod.segments=2
        mod.width=b
        mod.harden_normals=True
        bpy.ops.object.modifier_apply(modifier=mod.name)
    return o
front=(pi/2,0,0)
def disk(c,p,a,d,r=(0,0,0),top=None,n=20):
    bpy.ops.mesh.primitive_cone_add(vertices=n,radius1=a,radius2=top or a,depth=d)
    o=add(c,p,r=r)
    for f in o.data.polygons: f.use_smooth=len(f.vertices)==4
def ring(c,p,a,d,r=(0,0,0)):
    bpy.ops.mesh.primitive_torus_add(major_radius=a,minor_radius=d,major_segments=24,minor_segments=6)
    add(c,p,r=r,smooth=True)
def line(c,pts,r=.035):
    curve=bpy.data.curves.new('Stroke','CURVE')
    curve.dimensions='3D'
    curve.bevel_depth=r
    curve.resolution_u=3
    curve.bevel_resolution=0
    curve.use_fill_caps=True
    path=curve.splines.new('BEZIER')
    path.bezier_points.add(len(pts)-1)
    for p,v in zip(path.bezier_points,pts):
        p.co=v
        p.handle_left_type=p.handle_right_type='AUTO'
    o=bpy.data.objects.new('Stroke',curve)
    sc.collection.objects.link(o)
    bpy.ops.object.select_all(action='DESELECT')
    o.select_set(True)
    bpy.context.view_layer.objects.active=o
    bpy.ops.object.convert(target='MESH')
    add(c,(0,0,0),smooth=True)
def radial(n):
    for i in range(n):
        a=i*2*pi/n
        yield sin(a),-cos(a),a
def eyes(y,z,gap=.14,h=.10):
    for i in [-1,1]:
        x=i*gap
        orb(ink,(x,y,z),(h*.7,h*.53,h))
        orb(white,(x-h*.17,y-h*.48,z+h*.38),h*.21,n=8)
# Keep each base silhouette and signature pigment while shaping bright gold
# detailing that suggests the effect. The same model creates the HUD icon.
def trim(name):
    honey='E57C0D'
    lemon='FFF089'
    if name=='Coconut':
        # Triple brass band and fire vents.
        for z in (-.21,0,.21):
            ring(gold,(0,0,z),.478 if not z else .432,.034)
        for x,y,a in radial(8):
            disk(gold,(x*.304,y*.304,.426),.077,.2,top=.012,n=6)
    elif name=='Bubble':
        # Crossed orbital bands trapping a second pearl.
        for i in (-1,1): ring(gold,(0,0,0),.472,.028,(.71,i*.77,.06))
        orb(gold,(.142,-.454,-.095),.092)
        orb(white,(.118,-.523,-.059),.023,n=8)
    elif name=='Jellyfish':
        # Lightning tiara with storm spikes and tilted brows.
        ring(gold,(0,0,.373),.376,.044)
        for x,y,a in radial(7):
            disk(gold,(x*.31,y*.31,.455),.101,.222,top=.009,n=6)
        for i in (-1,1): box(ink,(i*.137,-.413,.297),(.20,.056,.052),.012,(0,-i*.34,0))
    elif name=='Powder':
        # Gold cap, diffuser collars and three puffs.
        disk(gold,(0,0,.384),.305,.109,top=.28)
        ring(gold,(0,0,-.322),.321,.048)
        for i in (-1,0,1):
            orb(lemon,(i*.136,0,.545+.057*(i==0)),.077,n=10)
    elif name=='Crouton':
        # Bursting seam, glowing crumbs on beveled corners.
        for i in (-1,1):
            box(gold,(0,0,i*.34),(.903,.742,.114),.04)
            for j in (-1,1):
                box(lemon,(i*.435,-.217,j*.413),(.164,.16,.158),.034,(i*.42,.45,j*.72))
    elif name=='Trashcan':
        for z in (-.274,.245): ring(gold,(0,0,z),.37+z*.1,.042)
        disk(gold,(0,0,.446),.455,.089,top=.36)
        for i in (-1,1): box(lemon,(i*.425,0,.24),(.074,.18,.17),.016)
    elif name=='GrittyLitter':
        box(gold,(0,0,-.068),(.94,.741,.115),.047)
        for i in (-1,1):
            box(gold,(i*.19,0,.244),(.206,.206,.206),.04,(.14,.28,i*.62))
            orb(lemon,(i*.19,-.07,.329),.039,n=8)
    elif name=='Goooze':
        # Flared gilded halo in the outer spill.
        ring(gold,(0,0,-.164),.451,.039)
        for x,y,a in radial(8):
            orb(gold,(x*.48,y*.48,-.138),(.076,.127,.058),(0,0,a))
    elif name=='TotemMagic':
        # A matched pair of boost gems.
        for i in (-1,1):
            box(gold,(i*.155,-.259,-.389),(.178,.068,.178),.018,(0,pi/4,0))
            orb(mint,(i*.155,-.293,-.389),.051,n=8)
            disk(gold,(i*.377,0,.295),.103,.362,(0,.48*i,0),top=.014,n=6)
    elif name=='CameraFlash':
        ring(gold,(0,-.31,0),.264,.055,front)
        box(gold,(0,0,.381),(.601,.32,.236))
        for i in (-1,1):
            box(lemon,(i*.39,-.138,.479),(.056,.067,.205),.011,(0,.68*i,0))
    elif name=='Stumpy':
        ring(gold,(0,0,-.285),.407,.044)
        ring(gold,(0,0,.282),.336,.042)
        for i in (-1,1):
            orb(gold,(i*.44,-.016,.165),(.139,.141,.089),(0,i*.88,0))
    elif name=='Shield':
        # Outward arrowheads emphasize returning projectiles.
        for i in (-1,1):
            for j in range(3):
                box(gold,(i*(.444-j*.037),0,.245-j*.108),(.293-.04*j,.105,.091),.025,(0,-i*.41,0))
        orb(lemon,(0,-.179,.315),.075)
    elif name=='TimeMachine':
        # Two mirrored brass dials.
        for i in (-1,1):
            disk(gold,(i*.43,-.125,.055),.147,.148,front)
            disk(ink,(i*.43,-.205,.055),.109,.037,front)
            line(lemon,[(i*.43,-.236,.139),(i*.43,-.236,.055),(i*.49,-.236,.035)],.017)

def export(name):
    if powered: trim(name)
    bpy.ops.object.select_all(action='DESELECT')
    for o in parts: o.select_set(True)
    bpy.context.view_layer.objects.active=parts[0]
    bpy.ops.object.join()
    parts.clear()
    o=bpy.context.object
    bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    bpy.ops.object.origin_set(type='ORIGIN_GEOMETRY',center='BOUNDS')
    o.location=(0,0,0)
    o.scale=(1/max(o.dimensions),)*3
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    o.name=o.data.name=name
    objects[name]=o
    bpy.ops.export_scene.fbx(filepath=str(out/(name+'.fbx')),use_selection=True,
        bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',bake_space_transform=True)
    print('Asset',name,len(o.data.loop_triangles),len(o.data.materials))
    o.hide_render=True

# Split fruit with cream rim, coconut pits and palm sprig.
orb('803415',(0,0,0),(.475,.475,.49),n=24)
for x,y,a in radial(12):
    if abs(a)<.01: continue
    line('AD5320',[(x*f,y*f,z) for f,z in [(.27,-.39),(.456,-.13),(.46,.12),(.38,.29)]],.012)
for i in [-1,1]:
    orb('62CE29' if i==1 else '24AB43',(.19*i,0,.49),(.31,.11,.084),(0,-i*.43,0))
ring('FFC567',(0,0,.33),.34,.036)
disk(white,(0,0,.36),.338,.06)
disk('673317',(0,0,.397),.233,.022)
for x,z in [(-.12,.125),(.12,.125),(0,-.05)]:
    disk('421B10',(x,-.459,z),.074,.04,front)
export('Coconut')

orb('2792EB',(0,0,0),(.46,.46,.48),n=24)
for c,a,d in [(mint,.44,.04),('8E4BEE',.383,.039),(white,.33,.016)]:
    ring(c,(0,-math.sqrt(.46**2-a*a),0),a,d,front)
orb(white,(-.143,-.402,.214),(.106,.045,.051),(.44,.55,0))
orb(mint,(.14,-.446,-.1),.092)
orb(white,(.24,-.36,.206),.04)
export('Bubble')

orb('FA449B',(0,0,.17),(.45,.45,.36),n=20)
for x,y,a in radial(8):
    orb('FF92BC',(x*.36,y*.36,.041),(.13,.13,.105))
    line('C6238C',[(x*.27,y*.27,0),(x*.32+.045,y*.27,-.19),(x*.28-.03,y*.34,-.35-.085*cos(3*a))],.047)
eyes(-.418,.215,.126,.083)
for x in [-1,1]:
    orb(white,(.235*x,-.225,.399),(.052,.056,.04))
export('Jellyfish')

# Powder shaker
disk('FF90B8',(0,0,0),.32,.78,top=.275)
for z in [-.34,.32]: ring('DE357B',(0,0,z),.296,.038)
disk(mint,(0,0,.41),.27,.12,top=.245)
for x,y,a in radial(7): disk(navy,(x*.155,y*.155,.472),.024,.01,n=8)
for x,z,s in [(-.1,0,.115),(.1,0,.115),(0,.07,.15)]:
    orb(white,(x,-.302,z),(s,.044,s))
for i in [-1,1]: orb(mint,(.08*i,-.309,-.177),.035)
export('Powder')

box('B9511B',(0,0,0),(.86,.72,.86),.145)
box('FFBF42',(0,-.33,.005),(.781,.148,.77),.072)
for x,z,s in [(-.21,.25,.072),(.14,.21,.11),(.29,-.14,.043),(-.23,-.2,.095),(.13,-.27,.055)]:
    orb('D07820',(x,-.404,z),(s,.012,s*.68))
for x,z in [(.02,-.11),(-.08,.12),(.17,-.08),(-.25,.02)]:
    box('53771D',(x,-.422,z),(.095,.028,.04),.011,(0,5*x,0))
export('Crouton')

steel='89BACE'
disk('45718F',(0,0,0),.32,.77,top=.409)
for x,y,a in radial(12):
    line(steel,[(.33*x,.33*y,-.297),(.401*x,.401*y,.302)],.024)
ring(steel,(0,0,-.359),.33,.035)
disk(navy,(0,0,.35),.438,.093)
disk(steel,(0,0,.424),.45,.073,top=.34)
box(navy,(0,0,.493),(.26,.102,.102))
box(gold,(0,-.39,0),(.41,.096,.39),.041,(0,pi/4,0))
box(navy,(0,-.45,.034),(.063,.055,.192))
orb(navy,(0,-.45,-.118),.042)
export('Trashcan')

box('7041B1',(0,0,-.117),(.88,.68,.38),.123)
box(pink,(0,0,-.004),(.926,.733,.137),.057)
orb('DBAC72',(0,0,.054),(.435,.342,.162),n=18)
for i in range(29):
    a=i*2.4
    f=(i/29)**.5
    orb(('F9D886','935D4A','C58345')[i%3],(f*.367*sin(a),f*.277*cos(a),.225-f*f*.106),.072,n=8)
for x,z,s in [(0,-.18,.076),(-.12,-.115,.032),(.12,-.115,.032),(0,-.08,.032)]:
    orb(white,(x,-.35,z),(s,.022,s*.82),n=8)
export('GrittyLitter')

orb('7CD71C',(0,0,.06),(.397,.4,.338),n=20)
for x,y,a in radial(9):
    orb('80F225',(x*.32,y*.32,-.119),(.16,.159,.131+.047*sin(a*3)))
for x,y,z,s in [(-.23,0,.31,.133),(.21,0,.492,.069),(.137,-.15,.377,.095),(-.45,-.21,.155,.048)]:
    orb('C0FC25',(x,y,z),s)
eyes(-.36,.097)
line(ink,[(-.083,-.436,-.015),(0,-.479,-.044),(.083,-.436,-.015)],.017)
export('Goooze')

box('6A2C23',(0,0,0),(.626,.444,.87),.105)
for i in [-1,1]:
    box(mint,(0,0,i*.402),(.72,.482,.089))
    box(gold,(0,0,i*.475),(.68,.489,.079))
    box(orange,(i*.36,0,.085),(.114,.133,.375),.04,(0,.48*i,0))
    disk(gold,(i*.16,-.23,.126),.113,.065,front)
    disk(ink,(i*.16,-.267,.126),.069,.027,front)
    box(mint,(i*.16,-.283,.245),(.295,.089,.072),.022,(0,-.301*i,0))
disk(orange,(0,-.282,-.032),.101,.212,top=.046,n=5)
box(ink,(0,-.22,-.217),(.48,.073,.154))
for i in range(5):
    box(white,((i-2)*.082,-.263,-.196),(.069,.042,.092),.012)
export('TotemMagic')

box(navy,(0,0,0),(1,.414,.647),.091)
box('ED3851',(0,0,.024),(1.012,.42,.451),.054)
box(steel,(0,0,.37),(.47,.303,.194))
box(white,(0,-.166,.37),(.372,.051,.129))
disk(pink,(-.349,0,.342),.097,.081)
orb(gold,(.362,-.218,.144),.054)
for c,y,a in [(navy,-.222,.296),(steel,-.281,.256),(navy,-.327,.205),(blue,-.363,.165)]:
    disk(c,(0,y,0),a,.065,front)
orb(mint,(-.038,-.396,.044),(.082,.015,.069))
orb(white,(-.073,-.414,.072),.034)
export('CameraFlash')

disk('803818',(0,0,0),.368,.744,top=.307)
for x,y,a in radial(8):
    orb('A2451B',(x*.32,y*.32,-.243),(.089,.166,.216),(.51,0,a))
    line('602414',[(x*.36,y*.36,-.192),(x*.319,y*.319,.346)],.025)
for i in [-1,1]:
    disk('A2451B',(.387*i,0,.117),.102,.342,(0,.895*i,0))
    disk('FFD281',(.52*i,0,.223),.102,.022,(0,.895*i,0))
    box(ink,(i*.141,-.317,.195),(.227,.063,.067),.012,(0,-i*.387,0))
disk('FFD281',(0,0,.385),.31,.042)
for s in [.095,.187,.275]: ring('CA721E',(0,0,.407),s,.011)
eyes(-.322,.093,.123,.084)
export('Stumpy')

# Fish roe in a protective gold-edged crest.
orb(blue,(0,0,0),(.423,.19,.46),n=20)
for col,y,f,r in [(gold,-.086,1,.044),(mint,-.137,.847,.023)]:
    line(col,[(x*f,y,z*f) for x,z in [(0,-.481),(-.34,-.216),(-.433,.25),(0,.443),(.433,.25),(.34,-.216),(0,-.481)]],r)
for x,z in [(0,-.144),(-.133,.095),(.133,.095)]:
    orb(orange,(x,-.194,z),.138,n=16)
    orb(white,(x-.048,-.302,z+.063),.031)
export('Shield')

disk(navy,(0,0,0),.426,.289,front)
disk(blue,(0,-.144,0),.396,.093,front)
ring(gold,(0,-.204,0),.414,.058,front)
ring(mint,(0,-.196,0),.31,.012,front)
for x,y,a in radial(12): box(white,(x*.335,-.21,-y*.335),(.029,.032,.064),.007,(0,a,0))
line(white,[(-.163,-.236,.108),(0,-.236,0),(.132,-.236,.222)],.028)
orb(orange,(0,-.25,0),.063)
disk(orange,(0,0,.456),.113,.112)
for i in [-1,1]:
    orb(mint,(i*.428,0,.01),(.098,.149,.241))
export('TimeMachine')

sc.render.engine='CYCLES'
sc.cycles.samples=16
sc.cycles.use_denoising=True
sc.render.resolution_percentage=100
sc.render.resolution_x=sc.render.resolution_y=320
sc.render.film_transparent=True
sc.render.image_settings.file_format='PNG'
sc.render.image_settings.color_mode='RGBA'
sc.view_settings.view_transform='Standard'
sc.world=bpy.data.worlds.new('Studio')
sc.world.color=(.46,.49,.6)
for p,w,d in [((-3,-4,5),530,4),((2,2,3),415,2),((3,-4,0),119,4)]:
    bpy.ops.object.light_add(type='AREA',location=p)
    l=bpy.context.object
    l.data.energy=w
    l.data.shape='DISK'
    l.data.size=d
    l.rotation_euler=(-l.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(1.7,-5,2.05))
cam=sc.camera=bpy.context.object
cam.rotation_euler=(-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.type='ORTHO'
bpy.context.view_layer.update()
view=cam.matrix_world.inverted()
for name,o in objects.items():
    points=[view@v.co for v in o.data.vertices]
    extent=[(min(v[i] for v in points),max(v[i] for v in points)) for i in [0,1]]
    cam.data.ortho_scale=max(hi-lo for lo,hi in extent)*1.125
    cam.data.shift_x,cam.data.shift_y=[(lo+hi)/2/cam.data.ortho_scale for lo,hi in extent]
    o.hide_render=False
    sc.render.filepath=str(icons/(name+'.png'))
    bpy.ops.render.render(write_still=True)
    o.hide_render=True

# Flat-lit contact sheet of the actual HUD textures.
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
sc.render.engine='CYCLES'
sc.cycles.samples=24
sc.cycles.use_denoising=False
sc.render.resolution_percentage=100
sc.render.resolution_x=1800
sc.render.resolution_y=1080
sc.view_settings.view_transform='Standard'
sc.world=bpy.data.worlds.new('Night')
sc.world.node_tree.nodes.get("Background").inputs[0].default_value=(.009,.022,.053,1)
bpy.ops.object.camera_add(location=(0,0,10))
cam=sc.camera=bpy.context.object
cam.data.type='ORTHO'
cam.data.ortho_scale=10
def surface(path=None):
    m=bpy.data.materials.new('Inventory')
    m.use_nodes=True
    tree=m.node_tree
    shader=tree.nodes.new('ShaderNodeEmission')
    output=tree.nodes.get('Material Output')
    tree.links.new(shader.outputs[0],output.inputs[0])
    if path:
        tex=tree.nodes.new('ShaderNodeTexImage')
        tex.image=bpy.data.images.load(str(path))
        tree.links.new(tex.outputs[0],shader.inputs[0])
        mix=tree.nodes.new('ShaderNodeMixShader')
        clear=tree.nodes.new('ShaderNodeBsdfTransparent')
        tree.links.new(tex.outputs[1],mix.inputs[0])
        tree.links.new(clear.outputs[0],mix.inputs[1])
        tree.links.new(shader.outputs[0],mix.inputs[2])
        tree.links.new(mix.outputs[0],output.inputs[0])
    bpy.context.object.data.materials.append(m)
for i,name in enumerate(objects):
    x,y=(i%5-2)*1.96+(1.96 if i>=10 else 0),2.1-1.95*(i//5)
    bpy.ops.mesh.primitive_plane_add(size=1.55,location=(x,y,0))
    surface(icons/(name+'.png'))
    bpy.ops.object.text_add(location=(x,y-.86,.01))
    f=bpy.context.object.data
    f.body={'Shield':'Fish Egg Shield','Powder':'Talcum Powder','TotemMagic':'Totem Magic','TimeMachine':'Time Machine','CameraFlash':'Camera Flash','GrittyLitter':'Gritty Litter'}.get(name,name).upper()
    f.size=.177
    f.align_x='CENTER'
    surface()
sc.render.filepath=str(base.parent/'Docs'/('PoweredWeaponRoster.png' if powered else 'WeaponRoster.png'))
bpy.ops.render.render(write_still=True)
