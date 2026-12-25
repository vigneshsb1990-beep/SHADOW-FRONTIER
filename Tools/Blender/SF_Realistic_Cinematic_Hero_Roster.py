import bpy, os
from mathutils import Vector

OUT=os.path.join(os.path.expanduser("~"),"SHADOW_FRONTIER_HERO_ASSETS")
os.makedirs(OUT,exist_ok=True)
HEROES=[
("Shadow_Warrior",(0.035,0.045,0.065,1),(0.12,0.012,0.025,1),(0.65,0.25,0.045,1),"warrior"),
("Royal_Paladin",(0.72,0.48,0.12,1),(0.08,0.12,0.22,1),(0.92,0.78,0.35,1),"paladin"),
("Night_Assassin",(0.045,0.055,0.075,1),(0.12,0.025,0.035,1),(0.35,0.025,0.04,1),"assassin"),
("Arcane_Battle_Mage",(0.12,0.08,0.32,1),(0.18,0.07,0.36,1),(0.15,0.55,0.95,1),"mage"),
("Storm_Archer",(0.16,0.22,0.16,1),(0.12,0.19,0.12,1),(0.62,0.42,0.18,1),"archer")]
def mat(n,c,metal=0,rough=.45,em=0):
 m=bpy.data.materials.new(n);m.diffuse_color=c;m.use_nodes=True;p=m.node_tree.nodes.get("Principled BSDF");p.inputs["Base Color"].default_value=c;p.inputs["Metallic"].default_value=metal;p.inputs["Roughness"].default_value=rough
 if em:p.inputs["Emission Color"].default_value=c;p.inputs["Emission Strength"].default_value=em
 return m
def sphere(n,loc,sc,m,parts):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=16,location=loc);o=bpy.context.object;o.name=n;o.scale=sc;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(m);parts.append(o)
def box(n,loc,dim,m,parts):
 bpy.ops.mesh.primitive_cube_add(size=1,location=loc);o=bpy.context.object;o.name=n;o.dimensions=dim;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(m);b=o.modifiers.new("Armor bevel","BEVEL");b.width=.035;b.segments=3;o.modifiers.new("Weighted normals","WEIGHTED_NORMAL");parts.append(o)
def rod(n,a,b,r,m,parts):
 a,b=Vector(a),Vector(b);d=b-a;bpy.ops.mesh.primitive_cylinder_add(vertices=16,radius=r,depth=d.length,location=(a+b)/2);o=bpy.context.object;o.name=n;o.rotation_mode="QUATERNION";o.rotation_quaternion=d.to_track_quat("Z","Y");o.data.materials.append(m);parts.append(o)
def build(cfg):
 name,mc,fc,ac,role=cfg
 bpy.ops.object.select_all(action="SELECT");bpy.ops.object.delete(use_global=False)
 parts=[];armor=mat(name+"_Armor",mc,.78,.28);cloth=mat(name+"_Fabric",fc,.08,.8);gold=mat(name+"_Trim",ac,.65,.3);skin=mat(name+"_Skin",(.34,.19,.13,1),0,.72);energy=mat(name+"_Energy",ac,.1,.2,3);leather=mat(name+"_Leather",(.035,.022,.018,1),0,.8)
 sphere("Pelvis",(0,0,1),(.30,.20,.20),cloth,parts);sphere("Torso",(0,0,1.48),(.39,.23,.43),armor,parts);box("Chest cuirass",(0,-.205,1.53),(.48,.09,.36),gold,parts);box("Abdominal armor",(0,-.19,1.25),(.34,.08,.20),armor,parts);sphere("Neck",(0,0,1.88),(.12,.12,.14),skin,parts);sphere("Head",(0,0,2.10),(.21,.20,.27),skin,parts);box("Face guard",(0,-.17,2.08),(.31,.07,.13),armor,parts);sphere("Left eye glow",(-.075,-.208,2.12),(.025,.014,.018),energy,parts);sphere("Right eye glow",(.075,-.208,2.12),(.025,.014,.018),energy,parts);box("Belt",(0,-.01,1.04),(.62,.27,.09),gold,parts)
 for s,side in [(-1,"L"),(1,"R")]:
  sphere(side+" pauldron",(s*.43,0,1.72),(.22,.23,.19),gold,parts);rod(side+" upper arm",(s*.46,0,1.64),(s*.59,0,1.30),.105,cloth,parts);sphere(side+" elbow",(s*.59,0,1.29),(.11,.11,.11),armor,parts);rod(side+" forearm",(s*.59,0,1.27),(s*.64,-.015,.94),.09,armor,parts);box(side+" vambrace",(s*.61,-.08,1.08),(.17,.12,.23),gold,parts);sphere(side+" hand",(s*.64,-.02,.88),(.09,.08,.11),skin,parts);sphere(side+" hip",(s*.16,0,.91),(.17,.17,.18),cloth,parts);rod(side+" thigh",(s*.16,0,.90),(s*.19,0,.51),.13,cloth,parts);sphere(side+" knee",(s*.19,-.09,.51),(.12,.12,.12),armor,parts);rod(side+" greave",(s*.19,0,.49),(s*.20,0,.15),.105,armor,parts);box(side+" boot",(s*.20,-.10,.11),(.22,.36,.17),leather,parts)
 if role=="paladin":box("Royal mantle",(0,.15,1.48),(.70,.10,.68),cloth,parts);sphere("Halo crest",(0,0,2.43),(.24,.06,.06),energy,parts)
 elif role=="assassin":box("Assassin hood",(0,.04,2.25),(.40,.34,.28),cloth,parts);rod("Left dagger",(-.64,-.04,.83),(-.64,-.04,.48),.035,gold,parts);rod("Right dagger",(.64,-.04,.83),(.64,-.04,.48),.035,gold,parts)
 elif role=="mage":rod("Arcane staff",(.82,0,.12),(.82,0,2.05),.045,leather,parts);sphere("Staff crystal",(.82,0,2.12),(.13,.13,.17),energy,parts);box("Mage robe hem",(0,.04,.83),(.72,.42,.18),cloth,parts)
 elif role=="archer":rod("Bow limb upper",(.90,-.02,.65),(.90,-.02,1.45),.025,gold,parts);rod("Bow limb lower",(.90,-.02,.65),(.90,-.02,.25),.025,gold,parts);rod("Bow string",(.90,-.02,.25),(.90,-.02,1.45),.008,energy,parts);box("Quiver",(-.30,.20,1.42),(.16,.18,.55),leather,parts)
 else:rod("Sword grip",(.64,-.02,.78),(.64,-.02,1.02),.035,leather,parts);box("Sword guard",(.64,-.02,1),(.30,.06,.05),gold,parts);box("Sword blade",(.64,-.02,1.34),(.10,.035,.62),armor,parts)
 bpy.ops.object.select_all(action="DESELECT")
 for o in parts:o.select_set(True)
 bpy.context.view_layer.objects.active=parts[0];bpy.ops.object.join();mesh=bpy.context.object;mesh.name=name+"_Mesh"
 arm=bpy.data.armatures.new(name+"_HumanoidSkeleton");rig=bpy.data.objects.new(name+"_Rig",arm);bpy.context.collection.objects.link(rig);bpy.ops.object.select_all(action="DESELECT");rig.select_set(True);bpy.context.view_layer.objects.active=rig;bpy.ops.object.mode_set(mode="EDIT")
 def bone(n,h,t,p=None):
  x=arm.edit_bones.new(n);x.head=h;x.tail=t
  if p:x.parent=arm.edit_bones[p]
 bone("Root",(0,0,.08),(0,0,.92));bone("Hips",(0,0,.92),(0,0,1.18),"Root");bone("Spine",(0,0,1.18),(0,0,1.48),"Hips");bone("Chest",(0,0,1.48),(0,0,1.82),"Spine");bone("Neck",(0,0,1.82),(0,0,1.96),"Chest");bone("Head",(0,0,1.96),(0,0,2.34),"Neck")
 for s,side in [(-1,"L"),(1,"R")]:
  bone("UpperArm."+side,(s*.43,0,1.72),(s*.59,0,1.29),"Chest");bone("Forearm."+side,(s*.59,0,1.29),(s*.64,0,.94),"UpperArm."+side);bone("Hand."+side,(s*.64,0,.94),(s*.64,0,.8),"Forearm."+side);bone("Thigh."+side,(s*.16,0,.94),(s*.19,0,.51),"Hips");bone("Shin."+side,(s*.19,0,.51),(s*.20,0,.15),"Thigh."+side);bone("Foot."+side,(s*.20,0,.15),(s*.20,-.24,.1),"Shin."+side)
 bpy.ops.object.mode_set(mode="OBJECT");bpy.ops.object.select_all(action="DESELECT");mesh.select_set(True);rig.select_set(True);bpy.context.view_layer.objects.active=rig
 try:bpy.ops.object.parent_set(type="ARMATURE_AUTO")
 except Exception as e:print("WEIGHT WARNING",name,e);mesh.parent=rig
 def action(n,keys):
  rig.animation_data_create();act=bpy.data.actions.new(name+"_"+n);rig.animation_data.action=act
  for frame,poses in keys:
   bpy.context.scene.frame_set(frame)
   for pb in rig.pose.bones:pb.rotation_mode="XYZ";pb.rotation_euler=(0,0,0)
   for bn,rot in poses.items():
    pb=rig.pose.bones.get(bn)
    if pb:pb.rotation_euler=rot
   for pb in rig.pose.bones:pb.keyframe_insert(data_path="rotation_euler",frame=frame,group=pb.name)
  act.use_fake_user=True
 action("Idle",[(1,{}),(12,{"Chest":(.025,0,0)}),(24,{})]);action("Run",[(1,{"UpperArm.L":(.65,0,0),"UpperArm.R":(-.65,0,0),"Thigh.L":(-.7,0,0),"Thigh.R":(.7,0,0)}),(7,{"UpperArm.L":(-.65,0,0),"UpperArm.R":(.65,0,0),"Thigh.L":(.7,0,0),"Thigh.R":(-.7,0,0)}),(13,{"UpperArm.L":(.65,0,0),"UpperArm.R":(-.65,0,0),"Thigh.L":(-.7,0,0),"Thigh.R":(.7,0,0)})]);action("Attack",[(1,{}),(7,{"UpperArm.R":(-1.5,0,0),"Forearm.R":(-.5,0,0)}),(12,{"UpperArm.R":(.9,0,0),"Forearm.R":(.4,0,0)}),(18,{})]);action("Hit",[(1,{}),(4,{"Chest":(.45,0,0),"Head":(-.2,0,0)}),(9,{})]);action("Death",[(1,{}),(12,{"Chest":(.8,0,0),"Hips":(.35,0,0)}),(24,{"Chest":(1.2,0,0),"Hips":(.7,0,0)})])
 # Preserve every action as its own NLA strip so the glTF exporter includes all five clips.
 for act in [a for a in bpy.data.actions if a.name.startswith(name+"_")]:
  track=rig.animation_data.nla_tracks.new();track.name=act.name
  track.strips.new(act.name,int(act.frame_range[0]),act)
 rig.animation_data.action=None;bpy.context.scene.frame_end=24;bpy.context.scene.frame_set(1);bpy.ops.object.select_all(action="DESELECT");mesh.select_set(True);rig.select_set(True);bpy.context.view_layer.objects.active=rig
 bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT,name+".blend"));bpy.ops.export_scene.gltf(filepath=os.path.join(OUT,name+".glb"),export_format="GLB",use_selection=True,export_animations=True,export_skins=True,export_materials="EXPORT");print("EXPORTED",name)
for hero in HEROES:build(hero)
print("ROSTER COMPLETE",OUT,"Review auto weights and animation deformation in Blender.")
