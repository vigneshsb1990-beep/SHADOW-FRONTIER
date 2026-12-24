import bpy, os, math
from mathutils import Vector

# SHADOW-FRONTIER: procedural humanoid enemy prototype for Blender 4.x/5.x.
# Run from Blender's Scripting workspace. Inspect rig weights and clips before production use.

NAME = "SF_Shadow_Warrior"
EXPORT = "SF_Shadow_Warrior.glb"

bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)

def mat(name, color, metal=0.0, rough=0.5, emission=0.0):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*color, 1)
    m.use_nodes = True
    p = m.node_tree.nodes.get("Principled BSDF")
    p.inputs["Base Color"].default_value = (*color, 1)
    p.inputs["Metallic"].default_value = metal
    p.inputs["Roughness"].default_value = rough
    if emission:
        p.inputs["Emission Color"].default_value = (*color, 1)
        p.inputs["Emission Strength"].default_value = emission
    return m

steel = mat("Obsidian Steel", (0.035, 0.045, 0.065), .85, .28)
silver = mat("Gunmetal", (.22, .25, .30), .8, .3)
cloth = mat("Crimson Cloth", (.09, .012, .025), .05, .8)
brass = mat("Aged Brass", (.42, .23, .06), .75, .3)
red = mat("Red Eye Emission", (.9, .005, .008), .1, .2, 4)
leather = mat("Dark Leather", (.055, .027, .016), .05, .8)

pieces = []
def finish(o, name, material, bevel=0):
    o.name = name
    o.data.materials.append(material)
    if bevel:
        b=o.modifiers.new("Soft edges","BEVEL"); b.width=bevel; b.segments=2
        o.modifiers.new("Weighted normals","WEIGHTED_NORMAL")
    pieces.append(o)
    return o

def sphere(name, loc, scale, material):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=12, location=loc)
    o=bpy.context.object; o.scale=scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(o,name,material)

def box(name, loc, dims, material, bevel=.035):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    o=bpy.context.object; o.dimensions=dims
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(o,name,material,bevel)

def rod(name, a, b, radius, material):
    a,b=Vector(a),Vector(b); d=b-a
    bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=radius, depth=d.length, location=(a+b)/2)
    o=bpy.context.object; o.rotation_mode="QUATERNION"
    o.rotation_quaternion=d.to_track_quat("Z","Y")
    return finish(o,name,material,.02)

# Character is upright on Z; front faces -Y.
sphere("Pelvis",(0,0,1.0),(.33,.23,.23),leather)
sphere("Torso",(0,0,1.52),(.46,.27,.46),steel)
box("Breastplate",(0,-.235,1.55),(.48,.07,.40),silver)
box("Abdominal plate",(0,-.22,1.23),(.36,.07,.22),steel)
sphere("Neck",(0,0,1.92),(.14,.14,.15),leather)
sphere("Helmet",(0,0,2.17),(.27,.24,.33),steel)
box("Helmet brow",(0,-.23,2.20),(.42,.07,.09),silver)
box("Helmet crest",(0,0,2.47),(.09,.12,.25),brass)
sphere("Left glowing eye",(-.105,-.222,2.17),(.04,.025,.025),red)
sphere("Right glowing eye",(.105,-.222,2.17),(.04,.025,.025),red)

for s,side in [(-1,"L"),(1,"R")]:
    sphere(side+" shoulder",(s*.52,0,1.78),(.25,.27,.22),silver)
    box(side+" shoulder plate",(s*.54,-.18,1.79),(.27,.12,.19),steel)
    rod(side+" upper arm",(s*.56,0,1.67),(s*.66,0,1.30),.12,leather)
    sphere(side+" elbow",(s*.66,0,1.29),(.13,.13,.13),silver)
    rod(side+" forearm",(s*.66,0,1.27),(s*.71,-.02,.91),.11,steel)
    box(side+" bracer",(s*.69,-.10,1.08),(.20,.13,.26),silver)
    sphere(side+" hand",(s*.71,-.02,.84),(.11,.11,.13),leather)
    sphere(side+" hip",(s*.18,0,.91),(.19,.19,.21),leather)
    rod(side+" thigh",(s*.18,0,.91),(s*.22,0,.52),.15,cloth)
    box(side+" knee",(s*.22,-.14,.53),(.22,.12,.17),silver)
    rod(side+" shin",(s*.22,0,.50),(s*.23,0,.16),.12,steel)
    box(side+" boot",(s*.23,-.10,.12),(.24,.40,.19),leather)
    box(side+" shin plate",(s*.23,-.12,.34),(.18,.09,.24),silver)

box("Belt",(0,-.02,1.05),(.68,.32,.11),brass)
box("Front tasset",(0,-.19,.87),(.32,.10,.28),steel)
# Sword held in right hand
rod("Sword grip",(.71,-.04,.70),(.71,-.04,.96),.045,leather)
box("Sword guard",(.71,-.04,.94),(.36,.07,.06),brass)
box("Sword blade",(.71,-.04,1.28),(.13,.045,.64),silver,.015)
box("Sword fuller",(.71,-.067,1.28),(.035,.012,.52),steel,.005)
sphere("Sword pommel",(.71,-.04,.56),(.07,.07,.07),brass)

# Join all geometry into one mesh.
bpy.ops.object.select_all(action="DESELECT")
for o in pieces: o.select_set(True)
bpy.context.view_layer.objects.active=pieces[0]
bpy.ops.object.join()
mesh=bpy.context.object; mesh.name=NAME+"_Mesh"
mesh.data.name=NAME+"_Geometry"

# Humanoid armature
ad=bpy.data.armatures.new(NAME+"_Armature")
rig=bpy.data.objects.new(NAME+"_Rig",ad); bpy.context.collection.objects.link(rig)
bpy.context.view_layer.objects.active=rig
rig.select_set(True); mesh.select_set(False)
bpy.ops.object.mode_set(mode="EDIT")
def addbone(n,h,t,parent=None):
    b=ad.edit_bones.new(n); b.head=h; b.tail=t
    if parent: b.parent=ad.edit_bones[parent]
    return b
addbone("Root",(0,0,.08),(0,0,.95))
addbone("Hips",(0,0,.95),(0,0,1.2),"Root")
addbone("Spine",(0,0,1.2),(0,0,1.52),"Hips")
addbone("Chest",(0,0,1.52),(0,0,1.85),"Spine")
addbone("Neck",(0,0,1.85),(0,0,2.0),"Chest")
addbone("Head",(0,0,2.0),(0,0,2.4),"Neck")
for s,side in [(-1,"L"),(1,"R")]:
    addbone("UpperArm."+side,(s*.53,0,1.78),(s*.66,0,1.30),"Chest")
    addbone("Forearm."+side,(s*.66,0,1.30),(s*.71,0,.91),"UpperArm."+side)
    addbone("Hand."+side,(s*.71,0,.91),(s*.71,0,.76),"Forearm."+side)
    addbone("Thigh."+side,(s*.18,0,.98),(s*.22,0,.52),"Hips")
    addbone("Shin."+side,(s*.22,0,.52),(s*.23,0,.16),"Thigh."+side)
    addbone("Foot."+side,(s*.23,0,.16),(s*.23,-.25,.10),"Shin."+side)
bpy.ops.object.mode_set(mode="OBJECT")

# Bind with automatic weights; if Blender cannot calculate weights, retain parent link
bpy.ops.object.select_all(action="DESELECT")
mesh.select_set(True); rig.select_set(True); bpy.context.view_layer.objects.active=rig
try:
    bpy.ops.object.parent_set(type="ARMATURE_AUTO")
except Exception as e:
    print("Weight binding warning; inspect mesh weights manually:", e)
    mesh.parent=rig

# Create five simple keyframed prototype actions.
def action(name, frames):
    rig.animation_data_create()
    for pb in rig.pose.bones:
        pb.rotation_mode="XYZ"; pb.rotation_euler=(0,0,0); pb.location=(0,0,0)
    for frame, pose in frames:
        bpy.context.scene.frame_set(frame)
        for bone_name, rot in pose.items():
            pb=rig.pose.bones.get(bone_name)
            if pb:
                pb.rotation_euler=rot
                pb.keyframe_insert(data_path="rotation_euler",frame=frame,group=bone_name)
    act=rig.animation_data.action
    if act:
        act.name=name; act.use_fake_user=True
    rig.animation_data.action=None

action("SF_Idle",[(1,{"Chest":(0,0,0)}),(12,{"Chest":(.02,0,0)}),(24,{"Chest":(0,0,0)})])
action("SF_Run",[(1,{"UpperArm.L":(.7,0,0),"UpperArm.R":(-.7,0,0),"Thigh.L":(-.8,0,0),"Thigh.R":(.8,0,0)}),(7,{"UpperArm.L":(-.7,0,0),"UpperArm.R":(.7,0,0),"Thigh.L":(.8,0,0),"Thigh.R":(-.8,0,0)}),(13,{"UpperArm.L":(.7,0,0),"UpperArm.R":(-.7,0,0),"Thigh.L":(-.8,0,0),"Thigh.R":(.8,0,0)})])
action("SF_Attack",[(1,{"UpperArm.R":(-.3,0,0),"Forearm.R":(-.3,0,0)}),(7,{"UpperArm.R":(-1.8,0,0),"Forearm.R":(-.7,0,0),"Chest":(-.2,0,0)}),(12,{"UpperArm.R":(1.0,0,0),"Forearm.R":(.5,0,0),"Chest":(.2,0,0)}),(18,{"UpperArm.R":(-.3,0,0),"Forearm.R":(-.3,0,0)})])
action("SF_Hit",[(1,{"Chest":(0,0,0)}),(4,{"Chest":(.5,0,0),"Head":(-.2,0,0)}),(9,{"Chest":(0,0,0),"Head":(0,0,0)})])
action("SF_Death",[(1,{"Chest":(0,0,0),"Hips":(0,0,0)}),(12,{"Chest":(1.0,0,0),"Hips":(.5,0,0)}),(24,{"Chest":(1.3,0,0),"Hips":(.8,0,0)})])

rig.animation_data.action=bpy.data.actions.get("SF_Idle")
bpy.context.scene.frame_end=24
bpy.context.scene.frame_set(1)

# Save blend beside this script's chosen path (home directory by default).
blend_path=os.path.join(os.path.expanduser("~"),"SF_Shadow_Warrior.blend")
bpy.ops.wm.save_as_mainfile(filepath=blend_path)

# Export only mesh and rig as GLB.
bpy.ops.object.select_all(action="DESELECT")
mesh.select_set(True); rig.select_set(True); bpy.context.view_layer.objects.active=rig
glb_path=os.path.join(os.path.dirname(blend_path),EXPORT)
bpy.ops.export_scene.gltf(filepath=glb_path,export_format="GLB",
    use_selection=True,export_animations=True,export_skins=True,
    export_materials="EXPORT")

print("Created:",blend_path)
print("Exported:",glb_path)
print("Actions: SF_Idle, SF_Run, SF_Attack, SF_Hit, SF_Death")
print("Prototype only: inspect deformation and animation before Unity use.")
