"""Blender 5.3. blender -b -P prototype/turbo_studio.py"""
from pathlib import Path
import bpy, math
from mathutils import Vector, Matrix
base=Path(__file__).resolve().parent
out=base/'Assets/Game/Art/Pickups'
out.mkdir(parents=True,exist_ok=True)
preview=base.parent/'Docs/Previews' if base.name=='prototype' else base
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
pi=math.pi
ink='111F46'
ice='FFF8D0'
gold='FFB21B'
def mat(code):
    name='Pickup_'+code
    if name in bpy.data.materials:return bpy.data.materials[name]
    m=bpy.data.materials.new(name)
    m.use_nodes=True
    m.diffuse_color=tuple((i/255)**2.2 for i in bytes.fromhex(code))+(1,)
    sh=m.node_tree.nodes.get('Principled BSDF')
    sh.inputs['Base Color'].default_value=m.diffuse_color
    sh.inputs['Roughness'].default_value=.28
    if code==ice:
        sh.inputs['Emission Color'].default_value=m.diffuse_color
        sh.inputs['Emission Strength'].default_value=1.3
    return m
def add(c,loc,bevel=0,segments=1):
    obj=bpy.context.object
    obj.location=loc
    obj.data.materials.append(mat(c))
    if bevel:
        mod=obj.modifiers.new('Rim','BEVEL')
        mod.width=bevel
        mod.segments=segments
        bpy.ops.object.modifier_apply(modifier=mod.name)
    parts.append(obj)
    return obj
def box(c,loc,dim,bevel=.02,segments=1):
    bpy.ops.mesh.primitive_cube_add(size=1)
    bpy.context.object.scale=dim
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    return add(c,loc,bevel,segments)
def disc(c,y,r,n=24):
    bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=r,depth=.046,rotation=(pi/2,0,0))
    return add(c,(0,y,0),.008)
def stamp(c,y,points):
    curve=bpy.data.curves.new('Mark','CURVE')
    curve.dimensions='2D'
    curve.fill_mode='BOTH'
    curve.extrude=.013
    path=curve.splines.new('POLY')
    path.points.add(len(points)-1)
    for v,(x,z) in zip(path.points,points): v.co=(x,z,0,1)
    path.use_cyclic_u=True
    obj=bpy.data.objects.new('Mark',curve)
    scene.collection.objects.link(obj)
    bpy.ops.object.select_all(action='DESELECT')
    bpy.context.view_layer.objects.active=obj
    obj.select_set(True)
    bpy.ops.object.convert(target='MESH')
    add(c,(0,y,0)).rotation_euler.x=pi/2
def bolt(c,y,s=1):
    stamp(c,y,[(s*x,s*z) for x,z in [(-.047,.29),(.191,.29),(.058,.061),(.211,.061),(-.115,-.32),(-.033,-.063),(-.21,-.063)]])
def chevron(c,y,z):
    stamp(c,y,[(x,a+z) for x,a in [(-.26,-.128),(0,.002),(.26,-.128),(.26,.027),(0,.16),(-.26,.027)]])
def build(k,full):
    global parts
    parts=[]
    body='FF550E' if full else 'FFDC09'
    edge='FFB51A' if full else 'FFFA75'
    low='B91C14' if full else 'FF8D00'
    main=box(body,(0,0,0),(1,1,1),[.108,.226,.07,.156,.24,.178][k],2)
    if k==0:
        for sign in [-1,1]:
            box(edge,(0,0,sign*.39),(1.022,1.022,.074),.034)
        box(ink,(0,0,.5),(.53,.53,.043),.02).rotation_euler.z=pi/4
        box(edge,(0,0,.525),(.29,.29,.055),.025).rotation_euler.z=pi/4
    if k==1:
        for z in (-.419,.419):
            box(ink,(0,0,z),(.99,.99,.13),.064,2)
            box(edge,(0,0,z),(.998,.998,.045),.022)
    if k==2:
        for x in (-.411,.411):
            for y in (-.411,.411):
                for z in (-.411,.411):
                    box(ink,(x,y,z),(.252,)*3,.051)
                    box(edge,(x,y,z*1.302),(.105,.105,.026),.01)
    if k==3:
        for z in (-.34,.34):
            box(low,(0,0,z),(1.047,1.047,.123),.059)
    if k==4:
        for z in (-.45,.45):
            bpy.ops.mesh.primitive_cylinder_add(vertices=20,radius=.39,depth=.17)
            add(ink,(0,0,z),.042)
            bpy.ops.mesh.primitive_cylinder_add(vertices=20,radius=.30,depth=.035)
            add(edge,(0,0,z*1.185),.014)
    if k==5:
        for a in (0,pi/2):
            box(ink,(0,0,0),(1.024,.23,1.024),.109,2).rotation_euler.z=a
    for side in range(4):
        start=len(parts)
        if k==0:
            box(ink,(0,-.493,0),(.698,.041,.698),.02).rotation_euler.y=pi/4
            bolt(ice,-.533,1.07)
        elif k==1:
            box(low,(0,-.484,0),(.77,.055,.593),.027)
            for z in [-.142,.139]:chevron(ice,-.527,z)
        elif k==2:
            box(ink,(0,-.493,0),(.544,.06,.813),.024)
            bolt(edge,-.538)
        elif k==3:
            disc(ink,-.513,.366,8)
            stamp(ice,-.551,[(math.sin(i*pi/5)*(.307 if i%2==0 else .16),math.cos(i*pi/5)*(.307 if i%2==0 else .16)) for i in range(10)])
        elif k==4:
            disc(ink,-.466,.448)
            disc(low,-.498,.382)
            for i in range(7):
                a=i*2*pi/7
                stamp(edge,-.539,[(x*math.cos(a)-z*math.sin(a),x*math.sin(a)+z*math.cos(a)) for x,z in [(0,.11),(-.142,.284),(.004,.348),(.122,.323),(.08,.105)]])
            disc(ink,-.553,.156)
            disc(ice,-.574,.106)
        else:
            disc(edge,-.5,.41,12)
            disc(ink,-.529,.34,12)
            stamp(ice,-.574,[(-.22,-.071),(-.19,.156),(-.097,.044),(0,.209),(.097,.044),(.19,.156),(.22,-.071)])
            box(ice,(0,-.574,-.132),(.375,.03,.048),.01)
        rot=Matrix.Rotation(side*pi/2,3,'Z')
        for obj in parts[start:]:
            obj.location=rot@obj.location
            obj.rotation_euler=(rot@obj.rotation_euler.to_matrix()).to_euler()
    bpy.ops.object.select_all(action='DESELECT')
    for o in parts:o.select_set(True)
    bpy.context.view_layer.objects.active=main
    bpy.ops.object.join()
    if k==0:
        main.name='TurboFlare' if full else 'TurboSun'
        main.data.calc_loop_triangles()
        print(main.name,len(main.data.loop_triangles))
        bpy.ops.export_scene.fbx(filepath=str(out/(main.name+'.fbx')),use_selection=True,bake_anim=False,add_leaf_bones=False)
    return main
for k in range(6):
    for full in (False,True):
        obj=build(k,full)
        obj.location=((k%3-1)*3.86+(.776 if full else -.776),2.61 if k<3 else 0,0)
        obj.rotation_euler.z=-.44
bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,-.616))
bpy.context.object.data.materials.append(mat('16243E'))
# Set a steep camera and lean all models back to show tops and emblems.
for o in list(scene.objects):
    if o.type=='MESH' and o.name!='Plane':
        o.location.z=.205
        o.rotation_euler=(Matrix.Rotation(-.69,3,'X') @ o.rotation_euler.to_matrix()).to_euler()
ang=.61
center=Vector((0,1.31,.27))
def aim(o):o.rotation_euler=(center-o.location).to_track_quat('-Z','Y').to_euler()
for pos,power,size in [((-4,-3,7),740,5),((3,6,4),910,4),((5,-4,5),640,4)]:
    bpy.ops.object.light_add(type='AREA',location=pos)
    o=bpy.context.object
    o.data.energy=power
    o.data.shape='DISK'
    o.data.size=size
    aim(o)
bpy.ops.object.camera_add(location=center+Vector((0,-math.sin(ang),math.cos(ang)))*12)
scene.camera=bpy.context.object
aim(scene.camera)
scene.camera.data.type='ORTHO'
scene.camera.data.ortho_scale=11.7
font=bpy.data.fonts.load('/System/Library/Fonts/Supplemental/Arial Bold.ttf')
for i,title in enumerate(['BOLT','AFTERBURN','HIGH VOLTAGE','STARFIRE','TURBINE','ROYAL']):
    loc=scene.camera.location+scene.camera.rotation_euler.to_matrix()@Vector(((i%3-1)*3.86,.10 if i<3 else -2.04,-6))
    bpy.ops.object.text_add(location=loc,rotation=scene.camera.rotation_euler)
    txt=bpy.context.object.data
    txt.body=f'{i+1:02d}   /   '+title
    txt.font=font
    txt.size=.29
    txt.align_x='CENTER'
    txt.align_y='CENTER'
    txt.materials.append(mat(ice))
scene.world=bpy.data.worlds.new('Studio')
scene.world.color=(.22,.28,.38)
scene.render.engine='CYCLES'
scene.cycles.samples=8
scene.cycles.use_denoising=True
scene.render.resolution_x=1872
scene.render.resolution_y=804
scene.render.resolution_percentage=100
scene.render.filepath=str(preview/'TurboChoices.png')
bpy.ops.render.render(write_still=True)
