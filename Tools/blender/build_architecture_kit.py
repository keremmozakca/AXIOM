"""AXIOM gothic architecture kit, generated in Blender (run inside Blender: exec(open(path).read())).

Every module sits on a 4 m grid (1 Blender unit = 1 m) and is exported as its own FBX into
Assets/_Project/Art/Models/Architecture. Material slots are named (Stone, Glass, Wood, Floor, Roof); the Unity
prefab tool maps them to URP materials, so the same mesh can be stone or plaster, planks or marble.

Conventions (Blender axes; Unity turns Z-up into Y-up on import):
  walls  : run along X from -2 to +2, 0.5 m thick along Y, from z = 0 to 4. Origin = bottom centre.
  floors : 4 x 4 slab, top face at z = 0. Origin = top centre.
  stairs : 2 m wide, climb 2 m over 4 m along +Y. Origin = bottom front centre.
UVs are box-projected in object space at TILE metres per texture repeat, so neighbouring modules line up.
"""
import math
import os

import bmesh
import bpy
from mathutils import Vector

OUT_DIR = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))),
                       "Assets", "_Project", "Art", "Models", "Architecture") if "__file__" in globals() else None
TILE = 2.0          # metres per texture repeat
WALL_T = 0.5        # wall thickness
H = 4.0             # storey height


# ---------- helpers ----------

def clear_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for block in (bpy.data.meshes, bpy.data.materials):
        for item in list(block):
            if item.users == 0:
                block.remove(item)


def material(name):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    colours = {"Stone": (0.55, 0.51, 0.45, 1), "Glass": (0.2, 0.3, 0.5, 1), "Wood": (0.29, 0.17, 0.12, 1),
               "Floor": (0.42, 0.25, 0.16, 1), "Roof": (0.17, 0.18, 0.2, 1)}
    mat.diffuse_color = colours.get(name, (0.5, 0.5, 0.5, 1))
    return mat


def box(name, size, centre, mat="Stone"):
    """Axis-aligned box as a new object."""
    mesh = bpy.data.meshes.new(name)
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2])) + Vector(centre)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(material(mat))
    return obj


def arch_outline(width, spring, segments=10, ratio=0.8):
    """Pointed (two-centred) arch outline in XZ, from the floor up: list of (x, z).
    Each side is an arc of radius ratio*width whose centre sits on the springing line."""
    r = ratio * width
    c = r - width / 2.0                                  # centre offset from the middle
    apex = math.sqrt(r * r - c * c)
    pts = [(-width / 2, 0.0), (width / 2, 0.0), (width / 2, spring)]
    start = math.atan2(0.0, width / 2 + c)               # right side: centre at (-c, spring)
    end = math.atan2(apex, c)
    for i in range(1, segments + 1):
        a = start + (end - start) * i / segments
        pts.append((-c + r * math.cos(a), spring + r * math.sin(a)))
    for i in range(segments - 1, -1, -1):                # mirror for the left side
        a = start + (end - start) * i / segments
        pts.append((c - r * math.cos(a), spring + r * math.sin(a)))
    return pts


def prism(name, outline, y_min, y_max, z_offset=0.0, mat="Stone"):
    """Extrude an XZ outline along Y."""
    mesh = bpy.data.meshes.new(name)
    bm = bmesh.new()
    front = [bm.verts.new((x, y_min, z + z_offset)) for x, z in outline]
    back = [bm.verts.new((x, y_max, z + z_offset)) for x, z in outline]
    bm.faces.new(front[::-1])
    bm.faces.new(back)
    n = len(outline)
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((front[i], front[j], back[j], back[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(material(mat))
    return obj


def boolean(target, cutter, op="DIFFERENCE"):
    mod = target.modifiers.new("bool", "BOOLEAN")
    mod.operation = op
    mod.object = cutter
    mod.solver = "EXACT"
    bpy.context.view_layer.objects.active = target
    bpy.ops.object.modifier_apply(modifier=mod.name)
    bpy.data.objects.remove(cutter, do_unlink=True)


def join(name, objects):
    bpy.ops.object.select_all(action="DESELECT")
    for o in objects:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    bpy.ops.object.join()
    obj = bpy.context.view_layer.objects.active
    obj.name = name
    obj.data.name = name
    return obj


def box_uv(obj):
    """Object-space box projection: each face takes the two axes it is most parallel to."""
    me = obj.data
    bm = bmesh.new()
    bm.from_mesh(me)
    uv = bm.loops.layers.uv.verify()
    for face in bm.faces:
        n = face.normal
        ax = max(range(3), key=lambda k: abs(n[k]))
        for loop in face.loops:
            co = loop.vert.co
            if ax == 0:
                u, v = co.y * (1 if n.x > 0 else -1), co.z
            elif ax == 1:
                u, v = co.x * (-1 if n.y > 0 else 1), co.z
            else:
                u, v = co.x, co.y
            loop[uv].uv = (u / TILE, v / TILE)
    bm.to_mesh(me)
    bm.free()


def clean(obj):
    """Merge doubles, dissolve flat leftovers from booleans, recalc normals."""
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(obj.data)
    bm.free()
    for poly in obj.data.polygons:
        poly.use_smooth = False


# ---------- modules ----------

def wall_shell(name):
    """Plain 4 m wall with a plinth at the bottom and a cornice at the top."""
    # Unioned (not just joined) so the wall is one closed solid: later boolean cuts need that.
    body = box(name, (4.0, WALL_T, H), (0, 0, H / 2))
    boolean(body, box(name + "_plinth", (4.0, WALL_T + 0.12, 0.35), (0, 0, 0.175)), "UNION")
    boolean(body, box(name + "_cornice", (4.0, WALL_T + 0.16, 0.22), (0, 0, H - 0.11)), "UNION")
    return body


def arch_frame(name, width, spring, sill, depth):
    """Raised stone moulding around an arch opening (outer arch minus inner arch)."""
    outer = prism(name, arch_outline(width + 0.36, spring), -depth, depth, sill - 0.18)
    inner = prism(name + "_cut", arch_outline(width, spring), -depth - 0.1, depth + 0.1, sill - 0.01)
    boolean(outer, inner)
    return outer


def wall_plain():
    return wall_shell("Wall_4m")


def wall_door():
    """Doorway: pointed arch 2.4 m wide, 3.3 m high (agents and the player walk through)."""
    w, spring = 2.4, 1.55
    wall = wall_shell("Wall_Door_4m")
    boolean(wall, prism("cut", arch_outline(w, spring), -1, 1, -0.05))
    frame = arch_frame("frame", w, spring, 0.0, WALL_T / 2 + 0.07)
    frame_cut = box("frame_floor", (6, 2, 1), (0, 0, -0.5))   # keep the threshold flat
    boolean(frame, frame_cut)
    return join("Wall_Door_4m", [wall, frame])


def wall_window():
    """Lancet window: 1.3 m wide, sill at 1.1 m, apex ~3.4 m; stained-glass pane and a centre mullion."""
    w, spring, sill = 1.3, 1.25, 1.1
    wall = wall_shell("Wall_Window_4m")
    boolean(wall, prism("cut", arch_outline(w, spring), -1, 1, sill))
    frame = arch_frame("frame", w, spring, sill, WALL_T / 2 + 0.07)
    sill_ledge = box("sill", (w + 0.5, WALL_T + 0.24, 0.12), (0, 0, sill - 0.06))
    mullion = box("mullion", (0.1, 0.14, spring + 0.75), (0, 0, sill + (spring + 0.75) / 2))
    obj = join("Wall_Window_4m", [wall, frame, sill_ledge, mullion])
    # The pane is its own child object: Unity gives it no shadow, an invisible blocker collider and a layer
    # that guards see through (GLASS_ prefix).
    glass = prism("GLASS_Window", arch_outline(w, spring), -0.02, 0.02, sill, mat="Glass")
    glass.parent = obj
    return obj


def wall_gate():
    """8 m tall gate module (two storeys) with a monumental pointed arch 3.2 m wide and ~5.4 m high.
    Its string course at 4 m lines up with the cornice / plinth of the stacked 4 m walls beside it."""
    w, spring = 3.2, 3.0
    body = box("Wall_Gate_4m", (4.0, WALL_T, 2 * H), (0, 0, H))
    for name, height, size_z, extra in (("plinth", 0.175, 0.35, 0.12), ("cornice_lo", H - 0.11, 0.22, 0.16),
                                         ("plinth_hi", H + 0.175, 0.35, 0.12), ("cornice", 2 * H - 0.11, 0.22, 0.16)):
        boolean(body, box(name, (4.0, WALL_T + extra, size_z), (0, 0, height)), "UNION")
    boolean(body, prism("cut", arch_outline(w, spring), -1, 1, -0.05))
    frame = arch_frame("frame", w, spring, 0.0, WALL_T / 2 + 0.1)
    boolean(frame, box("frame_floor", (6, 2, 1), (0, 0, -0.5)))
    return join("Wall_Gate_4m", [body, frame])


def column():
    shaft = bpy.data.meshes.new("Column_4m")
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=12, radius1=0.26, radius2=0.26, depth=H - 0.6)
    bmesh.ops.translate(bm, verts=bm.verts, vec=(0, 0, 0.3 + (H - 0.6) / 2))
    bm.to_mesh(shaft)
    bm.free()
    obj = bpy.data.objects.new("Column_4m", shaft)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(material("Stone"))
    base = box("base", (0.75, 0.75, 0.3), (0, 0, 0.15))
    capital = box("capital", (0.72, 0.72, 0.3), (0, 0, H - 0.15))
    return join("Column_4m", [obj, base, capital])


def pillar():
    """Square pier that hides the joint where two walls meet at a corner."""
    body = box("Pillar_4m", (0.7, 0.7, H), (0, 0, H / 2))
    boolean(body, box("base", (0.85, 0.85, 0.4), (0, 0, 0.2)), "UNION")
    boolean(body, box("top", (0.86, 0.86, 0.24), (0, 0, H - 0.12)), "UNION")
    return body


def floor_slab():
    return box("Floor_4x4", (4.0, 4.0, 0.2), (0, 0, -0.1), mat="Floor")


def stairs():
    """8 steps of 0.25 m rise and 0.5 m tread; a hidden ramp (COL_Stairs_Ramp) is exported for the collider."""
    steps = []
    for i in range(8):
        steps.append(box(f"step{i}", (2.0, 0.5, 0.25 * (i + 1)), (0, 0.25 + 0.5 * i, 0.125 * (i + 1)), mat="Floor"))
    obj = join("Stairs_2m", steps)
    mesh = bpy.data.meshes.new("COL_Stairs_Ramp")
    bm = bmesh.new()
    v = [bm.verts.new(p) for p in ((-1, 0, 0), (1, 0, 0), (1, 4, 2), (-1, 4, 2), (-1, 4, 0), (1, 4, 0))]
    bm.faces.new((v[0], v[1], v[2], v[3]))      # slope
    bm.faces.new((v[0], v[3], v[4]))            # left side
    bm.faces.new((v[1], v[5], v[2]))            # right side
    bm.faces.new((v[3], v[2], v[5], v[4]))      # back
    bm.faces.new((v[0], v[4], v[5], v[1]))      # bottom
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    col = bpy.data.objects.new("COL_Stairs_Ramp", mesh)
    bpy.context.collection.objects.link(col)
    col.parent = obj
    return obj


def railing():
    parts = [box("rail_top", (4.0, 0.14, 0.08), (0, 0, 0.96), mat="Wood"),
             box("rail_bottom", (4.0, 0.1, 0.06), (0, 0, 0.12), mat="Wood")]
    for i in range(5):
        x = -2.0 + i
        parts.append(box(f"post{i}", (0.12 if i in (0, 4) else 0.07, 0.12 if i in (0, 4) else 0.07, 0.92),
                         (x if i < 4 else 1.94, 0, 0.46), mat="Wood"))
    for i in range(12):                               # thin balusters between the posts
        x = -1.84 + i * (3.68 / 11)
        parts.append(box(f"bal{i}", (0.035, 0.035, 0.78), (x, 0, 0.53), mat="Wood"))
    return join("Railing_4m", parts)


def roof_slope():
    """4 x 4 m roof panel rising 45 degrees along +Y (two of them make a gable over an 8 m wide hall)."""
    slab = box("Roof_Slope_4m", (4.0, 4.0 * math.sqrt(2) + 0.3, 0.18), (0, 0, 0), mat="Roof")
    slab.rotation_euler = (math.radians(45), 0, 0)
    slab.location = (0, 2.0, 2.0)
    bpy.context.view_layer.objects.active = slab
    slab.select_set(True)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    return slab


def gable():
    """Triangular end wall for an 8 m wide hall with a 45 degree roof (base 8 m, peak 4 m above z = 0)."""
    obj = prism("Wall_Gable_8m", [(-4.0, 0.0), (4.0, 0.0), (0.0, 4.0)], -WALL_T / 2, WALL_T / 2)
    return obj


MODULES = [wall_plain, wall_door, wall_window, wall_gate, column, pillar, floor_slab, stairs, railing, roof_slope, gable]


def export(obj, out_dir):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    for child in obj.children:
        child.select_set(True)
    bpy.context.view_layer.objects.active = obj
    path = os.path.join(out_dir, obj.name + ".fbx")
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_UNITS",
                             axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                             object_types={"MESH"}, use_mesh_modifiers=True, mesh_smooth_type="FACE",
                             add_leaf_bones=False, bake_anim=False)
    return path


def build(out_dir):
    clear_scene()
    os.makedirs(out_dir, exist_ok=True)
    built = []
    for i, make in enumerate(MODULES):
        obj = make()
        clean(obj)
        box_uv(obj)
        for child in obj.children:
            clean(child)
            box_uv(child)
        built.append(obj)
    for obj in built:
        export(obj, out_dir)
    # lay them out side by side for a look in Blender (after export, so every FBX has its origin at 0)
    for i, obj in enumerate(built):
        obj.location.x = i * 6.0
    return [(o.name, len(o.data.polygons)) for o in built]
