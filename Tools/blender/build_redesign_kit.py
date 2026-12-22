"""AXIOM redesign architecture modules (REDESIGN_PLAN §3, §5.1, §5.2), generated in Blender.

Run inside Blender:  exec(open(r"<project>/tools/blender/build_redesign_kit.py").read())
then:               build_redesign(OUT_DIR)
It reuses the helpers of build_architecture_kit.py (same folder) and follows its conventions:
  1 unit = 1 m, Z up, walls run along X (-2..+2), thickness along Y, origin = bottom centre.
  Pieces that stand out of a wall (buttress) grow towards -Y from y = 0 (the wall's outer face).
  Material slots: Stone, Brick, Glass, Wood, Roof, Copper, Plaster, Marble, Metal. The Unity tool
  (ArchitectureKitBuilder) maps them to URP materials. GLASS_ children become see-through panes,
  HAND_ children are clock hands that a script turns.
Built in its own scene ("AXIOM_RedesignKit") so nothing else in the open file is touched.

Modules (triangle budgets from the plan):
  A1 Wall_Brick_4m        brick wall, stone plinth and string course            ~300
  A2 Wall_TallWindow_4x8  two-storey brick wall, pointed window, tracery, glass  ~1200
  A3 Buttress_8m          stepped buttress with sloped caps                      ~500
  A4 Pinnacle_3m          octagonal pinnacle with a finial                       ~400
  A5 RoseWindow_6m        round window, 12 spokes, glass                         ~1500
  A6 Balustrade_4m        stone balustrade, 8 balusters                          ~600
  A7 Pediment_8m          triangular pediment with a compass relief              ~800
  A8 Cornice_4m           moulded cornice with dentils                           ~250
  A9 Spire_Central        octagonal drum, lucarnes, copper spire                 ~2000
  A10 Vault_Ceiling_4x4   groin vault with diagonal ribs and a keystone          ~600
  A11 Wainscot_Wall_4m    plaster wall with oak panelling                        ~400
  T1 Entablature_8m       architrave, frieze, cornice                            ~600
  T2 Column_Broken        broken column and a fallen drum                        ~700
  T3 Theatre_Tiers        the bowl's 8 tiers as smooth arcs, aisle slot (visual)  ~2000
  K2 ClockFace_4m         dial, hour marks, two hands                            ~800
  K3 Belfry_Spire         belfry with open arches and a pyramid spire            ~3000
"""
import math
import os

import bmesh
import bpy
from mathutils import Matrix, Vector

_HERE = os.path.dirname(os.path.abspath(__file__)) if "__file__" in globals() else None
_base = {"__file__": os.path.join(_HERE, "build_architecture_kit.py"), "__name__": "axiom_kit"}
exec(open(_base["__file__"]).read(), _base)
box, prism, boolean, join, arch_outline, arch_frame, box_uv, clean, export, material = (
    _base[n] for n in ("box", "prism", "boolean", "join", "arch_outline", "arch_frame", "box_uv", "clean",
                       "export", "material"))
OUT_DIR = os.path.join(os.path.dirname(os.path.dirname(_HERE)), "Assets", "_Project", "Art", "Models", "Architecture")
WALL_T = 0.5

COLOURS = {"Brick": (0.45, 0.17, 0.12, 1), "Copper": (0.25, 0.5, 0.42, 1), "Plaster": (0.85, 0.82, 0.76, 1),
           "Marble": (0.85, 0.84, 0.8, 1), "Metal": (0.2, 0.2, 0.22, 1)}


def mat_of(obj, name):
    """Give an object a single material slot of that name."""
    m = material(name)
    if name in COLOURS:
        m.diffuse_color = COLOURS[name]
    obj.data.materials.clear()
    obj.data.materials.append(m)
    return obj


def bm_object(name, bm, mat="Stone"):
    mesh = bpy.data.meshes.new(name)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    return mat_of(obj, mat)


def cylinder(name, radius, depth, centre, segments=8, mat="Stone", radius_top=None, axis="Z"):
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=segments, radius1=radius,
                          radius2=radius if radius_top is None else radius_top, depth=depth)
    if axis == "Y":
        bmesh.ops.rotate(bm, verts=bm.verts, cent=(0, 0, 0), matrix=Matrix.Rotation(math.radians(90), 3, "X"))
    bmesh.ops.translate(bm, verts=bm.verts, vec=Vector(centre))
    return bm_object(name, bm, mat)


def wedge(name, width, depth, h_front, h_back, z, y0=0.0, mat="Stone"):
    """Sloped cap: along X `width`, from y0 (back, at the wall) to y0 - depth (front), heights h_back -> h_front."""
    pts = [(-width / 2, y0, z), (width / 2, y0, z), (width / 2, y0 - depth, z), (-width / 2, y0 - depth, z),
           (-width / 2, y0, z + h_back), (width / 2, y0, z + h_back),
           (width / 2, y0 - depth, z + h_front), (-width / 2, y0 - depth, z + h_front)]
    bm = bmesh.new()
    v = [bm.verts.new(p) for p in pts]
    for f in ((0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)):
        bm.faces.new([v[i] for i in f])
    return bm_object(name, bm, mat)


def bands(name, length, heights, mat="Stone", extra=0.12, thick=0.22, depth=WALL_T):
    """Horizontal stone courses along X at the given heights (centre z)."""
    return [box(f"{name}_band{i}", (length, depth + extra, thick), (0, 0, z), mat) for i, z in enumerate(heights)]


# ---------- A: academy ----------

def wall_brick():
    body = mat_of(box("Wall_Brick_4m", (4.0, WALL_T, 4.0), (0, 0, 2.0)), "Brick")
    parts = [body] + bands("plinth", 4.0, [0.175], thick=0.35) + bands("course", 4.0, [3.89], extra=0.16)
    return join("Wall_Brick_4m", parts)


def wall_tall_window():
    """Two storeys (8 m). Window 1.8 m wide, sill 1.0, springing 4.8 above the sill: apex ~7.1 m."""
    w, spring, sill = 1.8, 4.8, 1.0
    body = mat_of(box("Wall_TallWindow_4x8", (4.0, WALL_T, 8.0), (0, 0, 4.0)), "Brick")
    boolean(body, prism("cut", arch_outline(w, spring), -1, 1, sill))
    frame = arch_frame("frame", w, spring, sill, WALL_T / 2 + 0.07)
    parts = [body, frame] + bands("plinth", 4.0, [0.175], thick=0.35) + bands("course", 4.0, [3.89, 7.89], extra=0.16)
    parts.append(box("sill", (w + 0.5, WALL_T + 0.24, 0.14), (0, 0, sill - 0.07)))
    parts.append(box("mullion", (0.12, 0.16, spring), (0, 0, sill + spring / 2)))
    parts.append(box("transom", (w, 0.16, 0.12), (0, 0, sill + 2.6)))
    # Tracery in the head: two small lancets under a ring.
    ring_z = sill + spring + 0.62
    ring = cylinder("ring", 0.42, 0.16, (0, 0, ring_z), segments=12, axis="Y")
    boolean(ring, cylinder("ring_cut", 0.32, 0.4, (0, 0, ring_z), segments=12, axis="Y"))
    parts.append(ring)
    for side in (-1, 1):
        dx = side * w / 4
        outer = [(x + dx, z) for x, z in arch_outline(w / 2 - 0.06, 0.15)]
        inner = [(x + dx, z) for x, z in arch_outline(w / 2 - 0.2, 0.1)]
        lancet = prism("lancet", outer, -0.08, 0.08, sill + spring - 0.25)
        boolean(lancet, prism("lancet_cut", inner, -0.2, 0.2, sill + spring - 0.2))
        parts.append(lancet)
    obj = join("Wall_TallWindow_4x8", parts)
    glass = mat_of(prism("GLASS_TallWindow", arch_outline(w, spring), -0.02, 0.02, sill), "Glass")
    glass.parent = obj
    return obj


def buttress():
    parts = [box("b_low", (1.2, 2.0, 4.0), (0, -1.0, 2.0)),
             wedge("b_cap1", 1.2, 0.6, 0.0, 0.6, 4.0, y0=-1.4),
             box("b_mid", (1.0, 1.4, 3.0), (0, -0.7, 5.5)),
             wedge("b_cap2", 1.0, 0.5, 0.0, 0.5, 7.0, y0=-0.9),
             box("b_top", (0.8, 0.9, 1.0), (0, -0.45, 7.5)),
             wedge("b_cap3", 0.8, 0.9, 0.15, 0.6, 8.0, y0=0.0),
             box("b_plinth", (1.36, 2.16, 0.4), (0, -1.0, 0.2))]
    return join("Buttress_8m", parts)


def pinnacle():
    parts = [box("p_base", (0.8, 0.8, 0.3), (0, 0, 0.15)),
             cylinder("p_shaft", 0.3, 1.3, (0, 0, 0.95), segments=8),
             cylinder("p_ring", 0.36, 0.12, (0, 0, 1.66), segments=8),
             cylinder("p_spire", 0.3, 1.1, (0, 0, 2.27), segments=8, radius_top=0.02),
             cylinder("p_finial", 0.09, 0.2, (0, 0, 2.9), segments=6, radius_top=0.0)]
    return join("Pinnacle_3m", parts)


def rose_window():
    r_out, r_in, depth, cz = 3.0, 2.55, 0.6, 3.0
    frame = cylinder("rose_frame", r_out, depth, (0, 0, cz), segments=32, axis="Y")
    boolean(frame, cylinder("rose_cut", r_in, depth + 0.4, (0, 0, cz), segments=32, axis="Y"))
    parts = [frame, cylinder("rose_hub", 0.45, depth * 0.7, (0, 0, cz), segments=16, axis="Y")]
    inner = cylinder("rose_inner", 1.35, 0.22, (0, 0, cz), segments=24, axis="Y")
    boolean(inner, cylinder("rose_inner_cut", 1.22, 0.6, (0, 0, cz), segments=24, axis="Y"))
    parts.append(inner)
    for i in range(12):
        a = math.radians(i * 30)
        spoke = box(f"spoke{i}", (0.12, 0.2, r_in - 0.4), (0, 0, 0))
        spoke.rotation_euler = (0, a, 0)
        spoke.location = (math.sin(a) * (r_in + 0.4) / 2, 0, cz + math.cos(a) * (r_in + 0.4) / 2)
        parts.append(spoke)
    obj = join("RoseWindow_6m", parts)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    glass = mat_of(cylinder("GLASS_Rose", r_in, 0.04, (0, 0, cz), segments=32, axis="Y"), "Glass")
    glass.parent = obj
    return obj


def balustrade():
    parts = [box("bal_base", (4.0, 0.4, 0.15), (0, 0, 0.075)),
             box("bal_rail", (4.0, 0.46, 0.14), (0, 0, 0.93)),
             box("bal_post_l", (0.36, 0.36, 1.0), (-1.82, 0, 0.5)),
             box("bal_post_r", (0.36, 0.36, 1.0), (1.82, 0, 0.5))]
    for i in range(8):
        x = -1.4 + i * 0.4
        parts.append(cylinder(f"bal{i}_lo", 0.07, 0.25, (x, 0, 0.27), segments=6, radius_top=0.12))
        parts.append(cylinder(f"bal{i}_hi", 0.12, 0.46, (x, 0, 0.625), segments=6, radius_top=0.06))
    return join("Balustrade_4m", parts)


def pediment():
    tri = prism("ped_body", [(-4.0, 0.0), (4.0, 0.0), (0.0, 3.0)], -0.3, 0.3, 0.3)
    rake = prism("ped_rake", [(-4.3, 0.0), (4.3, 0.0), (0.0, 3.25)], -0.38, -0.2, 0.3)
    boolean(rake, prism("ped_rake_cut", [(-3.7, 0.0), (3.7, 0.0), (0.0, 2.75)], -1, 1, 0.42))
    parts = [box("ped_cornice", (8.4, 0.8, 0.3), (0, -0.05, 0.15)), tri, rake]
    # Compass relief in the tympanum: ring and a four-point star.
    ring = cylinder("ped_ring", 0.75, 0.12, (0, -0.33, 1.45), segments=20, axis="Y")
    boolean(ring, cylinder("ped_ring_cut", 0.62, 0.4, (0, -0.33, 1.45), segments=20, axis="Y"))
    parts.append(ring)
    star = prism("ped_star", [(0, 0.6), (0.12, 0.12), (0.6, 0), (0.12, -0.12), (0, -0.6), (-0.12, -0.12),
                              (-0.6, 0), (-0.12, 0.12)], -0.4, -0.3, 1.45)
    parts.append(star)
    return join("Pediment_8m", parts)


def cornice():
    profile = [(0.0, 0.0), (0.0, 0.8), (-0.75, 0.8), (-0.75, 0.66), (-0.55, 0.6), (-0.45, 0.45),
               (-0.3, 0.32), (-0.18, 0.18), (-0.12, 0.0)]
    bm = bmesh.new()
    left = [bm.verts.new((-2.0, y, z)) for y, z in profile]
    right = [bm.verts.new((2.0, y, z)) for y, z in profile]
    bm.faces.new(left[::-1])
    bm.faces.new(right)
    for i in range(len(profile)):
        j = (i + 1) % len(profile)
        bm.faces.new((left[i], left[j], right[j], right[i]))
    parts = [bm_object("cor_body", bm)]
    for i in range(16):
        parts.append(box(f"dentil{i}", (0.12, 0.12, 0.14), (-1.875 + i * 0.25, -0.24, 0.22)))
    return join("Cornice_4m", parts)


def spire_central():
    parts = [cylinder("sp_drum", 3.0, 4.0, (0, 0, 2.0), segments=8),
             cylinder("sp_ledge", 3.25, 0.3, (0, 0, 4.15), segments=8),
             mat_of(cylinder("sp_spire", 2.8, 9.4, (0, 0, 9.0), segments=8, radius_top=0.05), "Copper"),
             mat_of(cylinder("sp_finial", 0.12, 0.6, (0, 0, 14.0), segments=6, radius_top=0.0), "Copper")]
    for i in range(4):
        a = math.radians(i * 90 + 22.5)
        d = 2.2
        luc = box(f"luc{i}", (1.0, 0.9, 1.2), (0, 0, 0))
        roof = mat_of(prism(f"luc_roof{i}", [(-0.6, 0), (0.6, 0), (0, 0.7)], -0.5, 0.5), "Copper")
        roof.location.z = 0.6
        for o in (luc, roof):
            o.rotation_euler = (0, 0, a + math.radians(90))
        luc.location = (math.cos(a) * d, math.sin(a) * d, 5.6)
        roof.location = (math.cos(a) * d, math.sin(a) * d, 6.2)
        parts += [luc, roof]
    obj = join("Spire_Central", parts)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    return obj


def vault_ceiling():
    """Groin vault over 4 x 4 m: two crossing barrel vaults. Springs at z = 0 in the four corners; every side is an
    open arch with its crown at 1.5 m, so bays in a row join into one continuous corridor vault (the corridor runs
    along X; a transverse rib marks the +X edge). Closed above by a flat top, so the normals point down inside."""
    n, half, crown, top = 16, 2.0, 1.5, 1.56
    arc = lambda s_: crown * math.cos(math.pi * s_ / (2 * half))
    bm = bmesh.new()
    for k in range(4):
        # The panel towards +X (|y| <= x): its height depends on y only, so strips along X are flat and the groin
        # creases on the diagonals are exact.
        rot = Matrix.Rotation(math.radians(90 * k), 3, "Z")
        vert = lambda x, y, z: bm.verts.new(rot @ Vector((x, y, z)))
        for i in range(n):
            y0, y1 = -half + 2 * half * i / n, -half + 2 * half * (i + 1) / n
            corners = [(abs(y0), y0), (half, y0), (half, y1), (abs(y1), y1)]
            corners = [c for j, c in enumerate(corners) if c != corners[j - 1]]      # a triangle at the corners
            bm.faces.new([vert(x, y, arc(y)) for x, y in corners])
            bm.faces.new([vert(half, y0, arc(y0)), vert(half, y1, arc(y1)), vert(half, y1, top), vert(half, y0, top)])
            bm.faces.new([vert(half, y0, top), vert(half, y1, top), vert(0, 0, top)])
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
    parts = [bm_object("vault_shell", bm, "Plaster")]

    def rib(p0, p1, thick):
        d = p1 - p0
        piece = box("rib", (thick, d.length + 0.03, thick), (0, 0, 0))
        piece.rotation_euler = d.to_track_quat("Y", "Z").to_euler()
        piece.location = (p0 + p1) / 2
        parts.append(piece)

    m = 12
    steps = [-half + 2 * half * i / m for i in range(m + 1)]
    for t0, t1 in zip(steps, steps[1:]):
        for side in (1, -1):                                                         # the two diagonals
            rib(Vector((t0, side * t0, arc(t0) - 0.04)), Vector((t1, side * t1, arc(t1) - 0.04)), 0.14)
        rib(Vector((half, t0, arc(t0) - 0.06)), Vector((half, t1, arc(t1) - 0.06)), 0.24)   # transverse arch
    parts.append(cylinder("keystone", 0.24, 0.2, (0, 0, crown - 0.12), segments=8))
    obj = join("Vault_Ceiling_4x4", parts)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    return obj


def wainscot_wall():
    t = 0.3
    parts = [mat_of(box("ws_wall", (4.0, t, 4.0), (0, 0, 2.0)), "Plaster"),
             mat_of(box("ws_panel", (4.0, t + 0.08, 1.2), (0, 0, 0.6)), "Wood"),
             mat_of(box("ws_dado", (4.0, t + 0.14, 0.08), (0, 0, 1.24)), "Wood"),
             mat_of(box("ws_skirt", (4.0, t + 0.12, 0.16), (0, 0, 0.08)), "Wood"),
             mat_of(box("ws_cornice", (4.0, t + 0.16, 0.14), (0, 0, 3.93)), "Plaster")]
    for side in (-1, 1):
        for i in range(4):
            parts.append(mat_of(box(f"ws_frame{side}_{i}", (0.8, 0.04, 0.75), (-1.5 + i, side * (t / 2 + 0.06), 0.68)), "Wood"))
    return join("Wainscot_Wall_4m", parts)


# ---------- T: open-air theatre ----------

def entablature():
    parts = [mat_of(box("en_arch", (8.0, 0.9, 0.5), (0, 0, 0.25)), "Marble"),
             mat_of(box("en_frieze", (8.0, 0.8, 0.55), (0, 0, 0.775)), "Marble"),
             mat_of(box("en_cornice", (8.4, 1.1, 0.25), (0, 0, 1.175)), "Marble"),
             mat_of(box("en_top", (8.2, 0.95, 0.15), (0, 0, 1.375)), "Marble")]
    for i in range(10):
        parts.append(mat_of(box(f"triglyph{i}", (0.3, 0.06, 0.45), (-3.6 + i * 0.8, -0.42, 0.775)), "Marble"))
    return join("Entablature_8m", parts)


def column_broken():
    shaft = mat_of(cylinder("cb_shaft", 0.26, 2.4, (0, 0, 1.5), segments=12), "Marble")
    cutter = box("cb_cut", (2, 2, 2), (0, 0, 0))
    cutter.rotation_euler = (math.radians(18), math.radians(10), 0)
    cutter.location = (0, 0, 2.3 + 1.0)
    boolean(shaft, cutter)
    parts = [mat_of(box("cb_base", (0.75, 0.75, 0.3), (0, 0, 0.15)), "Marble"), shaft]
    drum = mat_of(cylinder("cb_drum", 0.26, 0.9, (1.1, 0.4, 0.26), segments=12, axis="Y"), "Marble")
    drum.rotation_euler = (0, 0, math.radians(35))
    parts.append(drum)
    obj = join("Column_Broken", parts)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    return obj


def theatre_tiers():
    """The bowl's eight stone tiers as smooth arcs (TheatreBuilder: centre = origin at orchestra level, east half from
    -90 to +90 degrees through +X, an aisle slot 2.4 m wide on the +X axis). Tier i: r 6+i .. 7+i, top 0.5 (i+1).
    Visual only: Unity keeps the greybox tier boxes as invisible colliders. Blender +X / +Y = Unity +X / +Z."""
    parts = []
    for i in range(8):
        r0, r1, top = 6.0 + i, 7.0 + i, 0.5 * (i + 1)
        gap = math.degrees(math.asin(1.2 / r0))
        for sign in (-1, 1):
            n = math.ceil((90.0 - gap) / 5.0)
            bm = bmesh.new()
            ring = []
            for k in range(n + 1):
                a = math.radians(sign * (gap + (90.0 - gap) * k / n))
                c, s_ = math.cos(a), math.sin(a)
                ring.append([bm.verts.new((c * r0, s_ * r0, 0)), bm.verts.new((c * r1, s_ * r1, 0)),
                             bm.verts.new((c * r1, s_ * r1, top)), bm.verts.new((c * r0, s_ * r0, top))])
            for k in range(n):
                p, q = ring[k], ring[k + 1]
                bm.faces.new((p[3], q[3], q[2], p[2]))       # tread
                bm.faces.new((p[0], q[0], q[3], p[3]))       # riser, faces the orchestra
                if i == 7:
                    bm.faces.new((p[1], p[2], q[2], q[1]))   # outer back of the top tier
            bm.faces.new(ring[0])                            # aisle side
            bm.faces.new(ring[-1][::-1])                     # stage-line end
            parts.append(bm_object(f"tier{i}_{sign}", bm, "Stone" if i % 2 else "Marble"))
    return join("Theatre_Tiers", parts)


# ---------- K: clock tower ----------

def clock_face():
    parts = [mat_of(cylinder("cf_rim", 2.0, 0.3, (0, 0, 2.0), segments=32, axis="Y"), "Stone"),
             mat_of(cylinder("cf_dial", 1.8, 0.34, (0, 0, 2.0), segments=32, axis="Y"), "Plaster")]
    for i in range(12):
        a = math.radians(i * 30)
        mark = mat_of(box(f"cf_mark{i}", (0.1, 0.06, 0.34 if i % 3 == 0 else 0.22), (0, 0, 0)), "Metal")
        mark.rotation_euler = (0, a, 0)
        r = 1.5
        mark.location = (math.sin(a) * r, -0.2, 2.0 + math.cos(a) * r)
        parts.append(mark)
    obj = join("ClockFace_4m", parts)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    # Hands: own objects with their pivot at the dial centre, pointing up (+Z) at rest.
    for name, length, width, y in (("HAND_Hour", 1.0, 0.12, -0.25), ("HAND_Minute", 1.45, 0.07, -0.3)):
        hand = mat_of(box(name, (width, 0.04, length), (0, 0, length / 2 - 0.15)), "Metal")
        hand.location = (0, y, 2.0)
        hand.parent = obj
        hand.matrix_parent_inverse = obj.matrix_world.inverted()
    return obj


def belfry_spire():
    """12 x 12 m belfry storey (open pointed arches on four sides) with a pyramid spire; total ~12 m."""
    parts = []
    for side in range(4):
        wall = mat_of(box(f"bf_wall{side}", (12.0, 0.6, 5.0), (0, 0, 2.5)), "Brick")
        for x in (-3.0, 3.0):
            cut = prism("bf_cut", arch_outline(2.4, 2.2), -1, 1, 0.8)
            cut.location.x = x
            bpy.context.view_layer.objects.active = cut
            bpy.ops.object.select_all(action="DESELECT")
            cut.select_set(True)
            bpy.ops.object.transform_apply(location=True)
            boolean(wall, cut)
        wall.rotation_euler = (0, 0, math.radians(90 * side))
        wall.location = Vector((0, -5.7, 0)).to_3d()
        wall.location.rotate(Matrix.Rotation(math.radians(90 * side), 3, "Z"))
        parts.append(wall)
    for cx in (-5.7, 5.7):
        for cy in (-5.7, 5.7):
            parts.append(box(f"bf_pier{cx}{cy}", (1.2, 1.2, 5.6), (cx, cy, 2.8)))
            parts.append(mat_of(cylinder(f"bf_pin{cx}{cy}", 0.35, 1.8, (cx, cy, 6.5), segments=8, radius_top=0.02), "Copper"))
    parts.append(box("bf_cornice", (12.6, 12.6, 0.3), (0, 0, 5.15)))
    spire = mat_of(cylinder("bf_spire", 6.4, 6.5, (0, 0, 8.55), segments=4, radius_top=0.05), "Copper")
    spire.rotation_euler = (0, 0, math.radians(45))
    parts.append(spire)
    parts.append(mat_of(cylinder("bf_finial", 0.12, 0.9, (0, 0, 12.2), segments=6, radius_top=0.0), "Copper"))
    obj = join("Belfry_Spire", parts)
    # The first part (a wall) sat 5.7 m off centre: apply the location too, so the origin is the tower's axis.
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    return obj


def fence_iron():
    """Cast-iron fence, 4 x 1.5 m, spear points (F6): on top of the low walls round the hilltop."""
    parts = [mat_of(box("fi_rail_lo", (4.0, 0.05, 0.05), (0, 0, 0.14)), "Metal"), mat_of(box("fi_rail_hi", (4.0, 0.05, 0.05), (0, 0, 1.12)), "Metal"),
             mat_of(box("fi_rail_mid", (4.0, 0.04, 0.04), (0, 0, 0.98)), "Metal")]
    for i in range(20):
        x = -1.9 + i * 0.2
        parts.append(mat_of(box(f"fi_bar{i}", (0.026, 0.026, 1.24), (x, 0, 0.62)), "Metal"))
        parts.append(mat_of(cylinder(f"fi_tip{i}", 0.036, 0.16, (x, 0, 1.31), segments=4, radius_top=0.0), "Metal"))
    parts.append(mat_of(box("fi_post", (0.09, 0.09, 1.4), (-2.0, 0, 0.7)), "Metal"))
    parts.append(mat_of(cylinder("fi_ball", 0.08, 0.14, (-2.0, 0, 1.46), segments=6, radius_top=0.02), "Metal"))
    return join("Fence_Iron_4m", parts)


MODULES = [fence_iron, wall_brick, wall_tall_window, buttress, pinnacle, rose_window, balustrade, pediment, cornice,
           spire_central, vault_ceiling, wainscot_wall, entablature, column_broken, theatre_tiers,
           clock_face, belfry_spire]


def build_redesign(out_dir=OUT_DIR, only=None):
    scene = bpy.data.scenes.get("AXIOM_RedesignKit") or bpy.data.scenes.new("AXIOM_RedesignKit")
    bpy.context.window.scene = scene
    for obj in list(scene.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    os.makedirs(out_dir, exist_ok=True)
    results = []
    for i, make in enumerate(MODULES):
        if only and make.__name__ not in only:
            continue
        obj = make()
        for o in [obj] + list(obj.children):
            clean(o)
            box_uv(o)
        export(obj, out_dir)
        obj.location.x = i * 16.0
        tris = sum(len(p.vertices) - 2 for o in [obj] + list(obj.children) for p in o.data.polygons)
        results.append((obj.name, tris))
    return results
