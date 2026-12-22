"""AXIOM wardrobe (REDESIGN_PLAN §7, phase R5): clothes, hair and hats for the professors, the girls and the officers.

Run inside Blender with __file__ set to this path, then call build_wardrobe(raw_assets_folder).
Clothes are cut out of the Quaternius bodies (CC0): the wanted part of the body is copied with its bone weights,
smoothed, pushed outwards and trimmed with straight cuts, so it follows every animation the body does. Cloth is one layer: the
Unity materials draw both sides. Skirts and coat tails are built as rings and weighted to pelvis, thighs and calves. Hair, hats and moustaches hang on the Head bone.
Both bodies have the same 65 bones, so CostumeKit.cs re-binds the pieces to any character by bone name.
Bodies face +Y here; x > 0 is the character's "_r" side.

Exports to Assets/_Project/Art/Models/Characters/Costume:
  MEN_Costume.fbx   : SKIN_Men, SUIT_*, LENZ_*, MOUSTACHE_*, HAIR_*, COAT_*, CAP_*, STRAP, MONOCLE,
                      TROUSERS, BREECHES, SHOES_Men, BOOTS, TUNIC, NECKTIE, APRON
  WOMEN_Costume.fbx : SKIN_Women, BLOUSE, SHORTJACKET, SKIRT_*, ACADEMY_*, SOCKS, SHOES, HAIR_Long, HAIR_Buns
"""
import contextlib
import io
import math
import os
import random

import bmesh
import bpy
from mathutils import Matrix, Vector
from mathutils.kdtree import KDTree

_ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT_DIR = os.path.join(_ROOT, "Assets", "_Project", "Art", "Models", "Characters", "Costume")
PACK = os.path.join("extracted", "Universal Base Characters[Standard]")
COLOURS = {"SUIT_Jacket": (0.12, 0.11, 0.12), "SUIT_Vest": (0.2, 0.16, 0.12), "SUIT_Bow": (0.3, 0.04, 0.04), "LENZ_Hair": (0.85, 0.84, 0.8),
           "BLOUSE": (0.85, 0.83, 0.78), "SHORTJACKET": (0.1, 0.14, 0.13), "SKIRT_Long": (0.1, 0.1, 0.12), "ACADEMY_Jacket": (0.08, 0.11, 0.25),
           "SKIRT_Pleated": (0.13, 0.13, 0.16), "SOCKS": (0.75, 0.73, 0.7), "SHOES": (0.03, 0.03, 0.03), "COAT": (0.2, 0.22, 0.21), "CAP_Band": (0.5, 0.05, 0.04)}


def smoothstep(a, b, x):
    t = max(0.0, min(1.0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


def import_fbx(path):
    before = set(bpy.data.objects)
    with contextlib.redirect_stdout(io.StringIO()):
        bpy.ops.import_scene.fbx(filepath=path)
    return [o for o in bpy.data.objects if o not in before]


class Tailor:
    """One body with its armature, and the pieces cut for it."""

    def __init__(self, body_path, body_name):
        objects = import_fbx(body_path)
        self.arm = next(o for o in objects if o.type == "ARMATURE")
        self.body = next(o for o in objects if o.type == "MESH" and o.name.lower().startswith(body_name))
        self.extras = [o for o in objects if o.type == "MESH" and o is not self.body]
        self.groups = [g.name for g in self.body.vertex_groups]
        me = self.body.data
        self.tree = KDTree(len(me.vertices))
        for v in me.vertices:
            self.tree.insert(self.body.matrix_world @ v.co, v.index)
        self.tree.balance()
        self.pieces = []
        head = [self.body.matrix_world @ v.co for v in me.vertices if self.main_bone(v) == "Head"]
        self.top = max(p.z for p in head)
        face = [p for p in head if abs(p.x) < 0.012 and self.top - 0.2 < p.z < self.top - 0.08]
        self.nose = max(face, key=lambda p: p.y)
        eyes = next(o for o in self.extras if o.name.startswith("Eyes"))
        right = [p for p in (eyes.matrix_world @ v.co for v in eyes.data.vertices) if p.x > 0]
        self.eye = Vector((sum(p.x for p in right) / len(right), max(p.y for p in right), sum(p.z for p in right) / len(right)))

    def main_bone(self, vertex):
        best = max(vertex.groups, key=lambda g: g.weight, default=None)
        return self.groups[best.group] if best else ""

    def bone(self, name):
        return self.arm.matrix_world @ self.arm.data.bones[name].head_local

    # ---------- finishing ----------

    def piece(self, bm, name, sharp=50, keep=1.0):
        """bm -> skinned object with this body's vertex groups (weights already in the deform layer).
        keep: share of the triangles left after simplifying (weights and UVs are kept)."""
        mesh = bpy.data.meshes.new(name)
        bm.to_mesh(mesh)
        bm.free()
        obj = bpy.data.objects.new(name, mesh)
        bpy.context.collection.objects.link(obj)
        for g in self.groups:
            obj.vertex_groups.new(name=g)
        if keep < 1.0:
            obj.modifiers.new("Simplify", "DECIMATE").ratio = keep
            simple = bpy.data.meshes.new_from_object(obj.evaluated_get(bpy.context.evaluated_depsgraph_get()),
                                                     preserve_all_data_layers=True, depsgraph=bpy.context.evaluated_depsgraph_get())
            obj.modifiers.clear()
            obj.data = simple
            bpy.data.meshes.remove(mesh)
            mesh = simple
            mesh.name = name
        for poly in mesh.polygons:
            poly.use_smooth = True
        mesh.set_sharp_from_angle(angle=math.radians(sharp))
        m = bpy.data.materials.new(name)
        colour = next((c for k, c in COLOURS.items() if name.startswith(k)), (0.4, 0.38, 0.35))
        m.diffuse_color = (*colour, 1)
        mesh.materials.append(m)
        obj.parent = self.arm
        obj.matrix_parent_inverse = self.arm.matrix_world.inverted()
        obj.modifiers.new("Armature", "ARMATURE").object = self.arm
        self.pieces.append(obj)
        return obj

    def bind(self, bm, weights=None):
        """Weights for built geometry: a fixed bone name, a function position -> {bone: weight}, or the nearest body vertex."""
        layer = bm.verts.layers.deform.verify()
        for v in bm.verts:
            if isinstance(weights, str):
                w = {weights: 1.0}
            elif callable(weights):
                w = weights(v.co)
            else:
                source = self.body.data.vertices[self.tree.find(v.co)[1]]
                w = {self.groups[g.group]: g.weight for g in source.groups}
            for name, value in w.items():
                if value > 0.004:
                    v[layer][self.groups.index(name)] = value

    # ---------- cutting cloth from the body ----------

    def cloth(self, keep, offset, smooth=6, cuts=(), wrap=None):
        """The body faces whose vertices pass keep(position, main bone), smoothed and pushed out by `offset`.
        cuts: (point, normal) planes; everything on the normal's side is cut away with a straight edge.
        wrap(position, normal) -> extra displacement."""
        bm = bmesh.new()
        bm.from_mesh(self.body.data)
        bm.transform(self.body.matrix_world)
        bm.verts.ensure_lookup_table()
        main = [self.main_bone(v) for v in self.body.data.vertices]
        bmesh.ops.delete(bm, geom=[v for v in bm.verts if not keep(v.co, main[v.index])], context="VERTS")
        for _ in range(smooth):
            inner = [v for v in bm.verts if not v.is_boundary]
            bmesh.ops.smooth_vert(bm, verts=inner, factor=0.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)
        for _ in range(5):                                             # round off the jagged edge the selection leaves
            edge = {v: [e.other_vert(v) for e in v.link_edges if e.is_boundary] for v in bm.verts if v.is_boundary}
            middle = {v: sum((n.co for n in near), Vector()) / len(near) for v, near in edge.items() if len(near) == 2}
            for v, m in middle.items():
                v.co = v.co.lerp(m, 0.5)
        bm.normal_update()
        move = [(v, v.normal * (offset(v.co) if callable(offset) else offset) + (wrap(v.co, v.normal) if wrap else Vector())) for v in bm.verts]
        for v, d in move:
            v.co += d
        for point, normal in cuts:
            bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=point, plane_no=normal, clear_outer=True)
        bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
        self.hem(bm, 0.008)
        return bm

    @staticmethod
    def hem(bm, depth):
        """Turns the open edges a little inwards, so cloth looks thick at its borders."""
        bm.normal_update()
        edges = [e for e in bm.edges if e.is_boundary]
        normals = {v: v.normal.copy() for e in edges for v in e.verts}
        new = bmesh.ops.extrude_edge_only(bm, edges=edges)["geom"]
        kd = KDTree(len(normals))
        keys = list(normals)
        for i, v in enumerate(keys):
            kd.insert(v.co, i)
        kd.balance()
        for v in [g for g in new if isinstance(g, bmesh.types.BMVert)]:
            v.co -= normals[keys[kd.find(v.co)[1]]] * depth

    # ---------- built cloth ----------

    def slice(self, z, bones=("pelvis", "spine_01", "spine_02", "thigh_l", "thigh_r")):
        """Half widths and middle of the body at height z."""
        pts = [self.body.matrix_world @ v.co for v in self.body.data.vertices if abs(v.co.z - z) < 0.03 and self.main_bone(v) in bones]
        return max(abs(p.x) for p in pts), (max(p.y for p in pts) - min(p.y for p in pts)) / 2, (max(p.y for p in pts) + min(p.y for p in pts)) / 2

    def skirt_weights(self, stiff=0.0):
        hip, knee = self.bone("thigh_r").z, self.bone("calf_r").z

        def weights(p):
            t = smoothstep(hip + 0.09, hip - 0.24, p.z) * (0.9 - stiff)
            side = smoothstep(-0.075, 0.075, p.x)
            low = smoothstep(knee + 0.02, knee - 0.32, p.z) * 0.45
            return {"pelvis": 1 - t, "thigh_r": t * side * (1 - low), "thigh_l": t * (1 - side) * (1 - low),
                    "calf_r": t * side * low, "calf_l": t * (1 - side) * low}
        return weights

    def tails(self, top, hem, flare, ease, pleats=0, depth=0.0, gap=0.0, rows=9, n=64, stiff=0.0, back=0.0):
        """A skirt or coat tails: rings from `top` to `hem` (heights). flare: extra radius at the hem; gap: half angle in
        degrees left open at the front; pleats: how many folds, `depth` deep at the hem."""
        bm = bmesh.new()
        hx, hy, cy = self.slice(top)
        wide = self.slice(self.bone("thigh_r").z - 0.03)                       # hips: the cloth must clear them
        rings = []
        start, span = math.radians(gap), 2 * math.pi - 2 * math.radians(gap)
        count = n if gap == 0 else n + 1
        for r in range(rows + 1):
            t = r / rows
            z = top + (hem - top) * t
            hip = smoothstep(0, 0.22, t)
            rx = hx + (max(wide[0], hx) - hx) * hip + ease + flare * t
            ry = hy + (max(wide[1], hy) - hy) * hip + ease + flare * 0.85 * t
            ring = []
            for i in range(count):
                a = start + span * i / n                                      # 0 = the front (+Y)
                fold = 0.0
                if pleats:
                    fold = (abs(((a * pleats / (2 * math.pi)) % 1) - 0.5) * 2 - 0.5) * depth * smoothstep(0.02, 0.4, t)
                else:
                    fold = math.sin(a * 7 + 0.6) * 0.008 * t + math.sin(a * 3) * 0.006 * t
                ring.append(bm.verts.new((math.sin(a) * (rx + fold), cy + math.cos(a) * (ry + fold) - back * t * (math.cos(a) < 0), z)))
            rings.append(ring)
        for a, b in zip(rings, rings[1:]):
            for i in range(n):
                j = (i + 1) % count
                bm.faces.new((a[i], a[j], b[j], b[i]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        f = max(bm.faces, key=lambda q: q.calc_center_median().y)
        if f.normal.y < 0:
            bmesh.ops.reverse_faces(bm, faces=bm.faces)
        self.bind(bm, self.skirt_weights(stiff))
        return bm


# ---------- small shapes ----------

def loft(rings, cap=True):
    bm = bmesh.new()
    rows = [[bm.verts.new(p) for p in ring] for ring in rings]
    n = len(rows[0])
    for a, b in zip(rows, rows[1:]):
        for i in range(n):
            bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
    if cap:
        bm.faces.new(rows[0])
        bm.faces.new(rows[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm


def tube(points, radii, sides=6, flat=1.0):
    """A tapered strand; `flat` squeezes it along the local up axis."""
    pts = [Vector(p) for p in points]
    rings, up = [], Vector((0, 0, 1))
    for k, p in enumerate(pts):
        d = (pts[min(k + 1, len(pts) - 1)] - pts[max(k - 1, 0)]).normalized()
        if abs(d.dot(up)) > 0.95:
            up = Vector((0, 1, 0))
        side = d.cross(up).normalized()
        u = side.cross(d).normalized()
        rings.append([p + (side * math.cos(2 * math.pi * i / sides) + u * math.sin(2 * math.pi * i / sides) * flat) * radii[k] for i in range(sides)])
    return loft(rings)


def merge(parts):
    out = bmesh.new()
    for bm in parts:
        mesh = bpy.data.meshes.new("tmp")
        bm.to_mesh(mesh)
        bm.free()
        out.from_mesh(mesh)
        bpy.data.meshes.remove(mesh)
    return out


def ring(centre, radius, thick, axis="Y", n=16, sides=5):
    rings = []
    for i in range(n + 1):
        a = 2 * math.pi * i / n
        d = Vector((math.cos(a), 0, math.sin(a))) if axis == "Y" else Vector((math.cos(a), math.sin(a), 0))
        o = Vector((0, 1, 0)) if axis == "Y" else Vector((0, 0, 1))
        rings.append([centre + d * (radius + math.cos(2 * math.pi * k / sides) * thick) + o * math.sin(2 * math.pi * k / sides) * thick for k in range(sides)])
    return loft(rings, cap=False)


ARMS = ("clavicle", "upperarm", "lowerarm")
TORSO = ("pelvis", "spine", "clavicle", "neck")


def is_part(bone, names):
    return bone.startswith(names)


def front_opening(width_top, z_top, width_low, z_low):
    """Two slanted cut planes that open a jacket in a V: returns the test for faces between them."""
    def inside(p):
        w = width_low + (width_top - width_low) * max(0.0, (p.z - z_low) / (z_top - z_low))
        return abs(p.x) < w and p.y > 0
    return inside


def open_front(bm, width_top, z_top, width_low, z_low):
    """Cuts a V-shaped front opening with straight edges."""
    slope = (width_top - width_low) / (z_top - z_low)
    for side in (1, -1):
        normal = Vector((side, 0, -slope)).normalized()
        point = Vector((side * width_low, 0, z_low))
        front = [f for f in bm.faces if f.calc_center_median().y > 0.0]
        geom = list({v for f in front for v in f.verts}) + list({e for f in front for e in f.edges}) + front
        bmesh.ops.bisect_plane(bm, geom=geom, plane_co=point, plane_no=normal)
    test = front_opening(width_top, z_top, width_low, z_low)
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if test(f.calc_center_median())], context="FACES")
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")


def lapels(t, bm_jacket_offset, width_top, z_top, width_low, z_low, broad=0.055):
    """Two folded lapels along the V of an open jacket, laid on the chest."""
    parts = []
    for side in (1, -1):
        bm = bmesh.new()
        rows = []
        for i in range(7):
            k = i / 6
            z = z_low + (z_top - z_low) * k
            inner = width_low + (width_top - width_low) * k
            w = broad * math.sin(math.pi * min(1, 0.12 + 0.78 * k)) * (1.25 if 0.6 < k < 0.8 else 1.0)
            row = []
            for x in (inner, inner + w * 0.5, inner + w):
                p = Vector((side * x, 0.3, z))
                hit = t.surface(p, bm_jacket_offset + 0.006)
                row.append(bm.verts.new(hit))
            rows.append(row)
        for a, b in zip(rows, rows[1:]):
            for j in range(2):
                bm.faces.new((a[j], a[j + 1], b[j + 1], b[j]) if side < 0 else (a[j], b[j], b[j + 1], a[j + 1]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        if sum(f.normal.y for f in bm.faces) < 0:
            bmesh.ops.reverse_faces(bm, faces=bm.faces)
        Tailor.hem(bm, 0.006)
        t.bind(bm)
        parts.append(bm)
    return merge(parts)


def surface(self, p, offset):
    """The body's front surface at (x, z), `offset` metres out."""
    origin = self.body.matrix_world.inverted() @ Vector((p.x, 1.0, p.z))
    ok, hit, normal, _ = self.body.ray_cast(origin, self.body.matrix_world.inverted().to_3x3() @ Vector((0, -1, 0)))
    if not ok:
        return Vector((p.x, 0.1, p.z))
    n = (self.body.matrix_world.to_3x3() @ normal).normalized()
    return self.body.matrix_world @ hit + n * offset


Tailor.surface = surface


def jacket(t, name, offset, hem_z, cuff_x, collar_z, opening=None, flare=0.02, skirt=None):
    """Torso and sleeves. opening: (width at the collar, width at the hem, height where the V closes) or None (closed).
    skirt: (height of the waist seam, front gap in degrees, flare): the part below hangs as one skirt over both legs."""
    hem, hem_z = hem_z, (skirt[0] - 0.012 if skirt else hem_z)
    waist = t.bone("spine_01").z

    def ease(p):
        return offset + flare * smoothstep(waist + 0.08, hem_z, p.z) + 0.004 * smoothstep(0.3, cuff_x, abs(p.x))

    # The shoulders stay whole: the neck hole follows the neck bone's part of the body, not a straight cut.
    bm = t.cloth(lambda p, b: is_part(b, ("pelvis", "spine", "clavicle", "upperarm", "lowerarm", "hand", "thigh")) and p.z > hem_z - 0.06, ease, 7,
                 [((cuff_x, 0, 0), (1, 0, 0)), ((-cuff_x, 0, 0), (-1, 0, 0)), ((0, 0, hem_z), (0, 0, -1))])
    if opening:
        top, low, close = opening
        open_front(bm, top, collar_z + 0.02, low, close)
        bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
        bm = merge([bm, lapels(t, offset, top, collar_z - 0.005, max(low, 0.004), close)])
    if skirt:
        seam, gap, wide = skirt
        bm = merge([bm, t.tails(seam, hem, wide, offset + 0.012, gap=gap, rows=6, n=40, stiff=0.15)])
    return t.piece(bm, name, keep=0.75)


def skin(t, name, shins):
    """The skin that shows between the clothes: head, neck, throat, hands (and the shins under a skirt). Characters wear it
    instead of the whole body, so nothing can poke through the cloth and there is less to draw."""
    neck, hand, knee = t.bone("neck_01").z, t.bone("hand_r").x, t.bone("calf_r").z

    def seen(p, b):
        return (is_part(b, ("Head", "neck")) or (p.z > neck - 0.15 and abs(p.x) < 0.11 and p.y > -0.03) or abs(p.x) > hand - 0.09
                or (shins and p.z < knee + 0.06))
    bm = bmesh.new()
    bm.from_mesh(t.body.data)
    bm.transform(t.body.matrix_world)
    bm.verts.ensure_lookup_table()
    main = [t.main_bone(v) for v in t.body.data.vertices]
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not seen(v.co, main[v.index])], context="VERTS")
    return t.piece(bm, name, 180, keep=0.62)


def shoes(t, name, height=0.1, shaft=0.0):
    """shaft: height of a boot leg on top (0 = shoes). Closed leather shoes: each foot is measured in slices and wrapped in one smooth shape, so no toes show."""
    parts = []
    for side in (1, -1):
        foot = [p for p in (t.body.matrix_world @ v.co for v in t.body.data.vertices) if p.x * side > 0.01 and p.z < 0.13]
        y0, y1 = min(p.y for p in foot), max(p.y for p in foot)
        ankle = t.bone("foot_r").y
        rings = []
        for k in range(12):
            u = k / 11
            y = y0 - 0.012 + (y1 - y0 + 0.028) * u
            near = [p for p in foot if abs(p.y - max(y0 + 0.012, min(y1 - 0.02, y))) < 0.022]
            x0, x1 = min(p.x for p in near), max(p.x for p in near)
            end = math.sin(math.pi * min(1, max(0.0, min(u * 4.5, (1 - u) * 5.5)) * 0.5)) if 0 < u < 1 else 0.0
            cx, rx = (x0 + x1) / 2, ((x1 - x0) / 2 + 0.011) * (0.45 + 0.55 * end)
            top = min(height, max(p.z for p in near if p.z < height + 0.02) + 0.014)
            top = (height if y < ankle + 0.045 else top) * (0.5 + 0.5 * end)
            ring = []
            for i in range(14):
                a = 2 * math.pi * i / 14
                z = math.sin(a)
                ring.append(Vector((cx + math.cos(a) * rx * (1.0 if z < 0 else 1 - 0.18 * z), y, -0.008 if z < -0.35 else 0.02 + (top - 0.02) * max(0, z))))
            rings.append(ring)
        bm = loft(rings)
        t.bind(bm)
        parts.append(bm)
    if shaft:
        leg = t.cloth(lambda p, b: is_part(b, ("calf", "foot", "thigh")) and 0.05 < p.z < shaft + 0.08, lambda p: 0.017 + 0.012 * smoothstep(0.2, shaft, p.z), 9,
                      [((0, 0, shaft), (0, 0, 1)), ((0, 0, 0.075), (0, 0, -1))])
        parts.append(leg)
    return t.piece(merge(parts), name, 55)


def trousers(t, name, end=0.07):
    """Straight cloth legs: smoothed well past the muscles, wider towards the shoe. A higher `end` makes riding breeches:
    full at the thigh, tight at the knee, and they end inside the boots."""
    knee, hip = t.bone("calf_r").z, t.bone("thigh_r").z

    def ease(p):
        if end > 0.2:
            return 0.010 + 0.020 * smoothstep(hip, hip - 0.12, p.z) * smoothstep(knee + 0.02, knee + 0.2, p.z)
        return 0.012 + 0.016 * smoothstep(hip, knee, p.z) + 0.012 * smoothstep(knee, 0.12, p.z)
    bm = t.cloth(lambda p, b: is_part(b, ("pelvis", "spine_01", "thigh", "calf", "foot")) and end - 0.025 < p.z < 1.1, ease, 16,
                 [((0, 0, 1.045), (0, 0, 1)), ((0, 0, end), (0, 0, -1))])
    return t.piece(bm, name, keep=0.8)


def necktie(t, name, z_top, z_low):
    parts = []
    c = t.surface(Vector((0, 0, z_top)), 0.024)
    parts.append(loft([[c + Vector((x * w, d, z)) for x, d in ((-1, 0), (1, 0), (1, 0.012), (-1, 0.012))] for w, z in ((0.017, 0.016), (0.02, 0.004), (0.011, -0.022))]))
    rows = []
    for i in range(9):
        k = i / 8
        z = z_top - 0.02 - (z_top - 0.02 - z_low) * k
        w = 0.012 + 0.024 * min(1, k * 1.25) if k < 0.92 else 0.002
        q = t.surface(Vector((0, 0, z)), 0.019)
        rows.append([Vector((x * w, q.y + d, z)) for x, d in ((-1, 0), (1, 0), (1, 0.006), (-1, 0.006))])
    parts.append(loft(rows))
    bm = merge(parts)
    t.bind(bm)
    return t.piece(bm, name, 40)


def apron(t, name):
    """The janitor's canvas apron: a bib and a front panel to the knee, over the work shirt."""
    bm = bmesh.new()
    rows = []
    top, waist, hem = 1.32, 1.03, 0.5
    lower = t.skirt_weights()
    for r in range(13):
        k = r / 12
        z = top + (hem - top) * k
        bib = z > waist + 0.02
        hx, hy, cy = t.slice(max(z, t.bone("thigh_r").z - 0.03), ("pelvis", "spine_01", "spine_02", "spine_03", "thigh_l", "thigh_r"))
        reach = math.radians(38 if bib else 38 + 34 * smoothstep(waist + 0.02, waist - 0.05, z))
        flare = 0.05 * smoothstep(waist, hem, z) + 0.034 * smoothstep(1.06, 0.96, z)   # clear of the shirt's skirt
        rows.append([bm.verts.new((math.sin(a) * (min(hx, 0.19) + 0.05 + flare), cy + math.cos(a) * (hy + 0.045 + flare), z)) for a in [-reach + 2 * reach * i / 16 for i in range(17)]])
    for a, b in zip(rows, rows[1:]):
        for i in range(16):
            bm.faces.new((a[i], a[i + 1], b[i + 1], b[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if sum(f.normal.y for f in bm.faces) < 0:
        bmesh.ops.reverse_faces(bm, faces=bm.faces)
    layer = bm.verts.layers.deform.verify()
    del layer
    body = t.body.data.vertices

    def weights(p):
        if p.z < waist:
            return lower(p)
        source = body[t.tree.find(p)[1]]
        return {t.groups[g.group]: g.weight for g in source.groups}
    t.bind(bm, weights)
    return t.piece(bm, name)


def buttons(t, name, xs, zs, offset, radius=0.009):
    parts = []
    for x in xs:
        for z in zs:
            c = t.surface(Vector((x, 0, z)), offset)
            bm = loft([[c + Vector((math.cos(a) * r, y, math.sin(a) * r)) for a in [2 * math.pi * i / 8 for i in range(8)]] for r, y in ((radius, -0.003), (radius, 0.004), (radius * 0.6, 0.007))])
            t.bind(bm)
            parts.append(bm)
    return t.piece(merge(parts), name)


def collar_stand(t, name, z0, z1, ease, lean=0.0, gap=0.0):
    """A standing collar round the neck."""
    hx, hy, cy = t.slice((z0 + z1) / 2, ("neck_01", "Head", "spine_03", "clavicle_l", "clavicle_r"))
    hx, hy = min(hx, 0.075), min(hy, 0.085)
    rings = []
    g = math.radians(gap)
    for k in range(5):
        z = z0 + (z1 - z0) * min(1, k / 2) if k < 3 else z1 - (z1 - z0) * (k - 2) / 2
        e = ease + lean * (min(k, 4 - k) / 2) - (0.006 if k > 2 else 0)
        rings.append([Vector((math.sin(a) * (hx + e), cy + math.cos(a) * (hy + e), z)) for a in [g + (2 * math.pi - 2 * g) * i / 28 for i in range(29)]])
    bm = bmesh.new()
    rows = [[bm.verts.new(p) for p in r] for r in rings]
    for a, b in zip(rows, rows[1:]):
        for i in range(28):
            bm.faces.new((a[i], a[i + 1], b[i + 1], b[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    outer = max(bm.faces, key=lambda q: q.calc_center_median().y)
    if outer.normal.y < 0:
        bmesh.ops.reverse_faces(bm, faces=bm.faces)
    t.bind(bm)
    return t.piece(bm, name)


def bow_tie(t, name, z):
    c = t.surface(Vector((0, 0, z)), 0.028)
    parts = []
    for side in (1, -1):
        parts.append(loft([[c + Vector((side * x, y * d, h * s)) for y, s in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for x, h, d in ((0.004, 0.01, 0.006), (0.026, 0.02, 0.009), (0.05, 0.026, 0.006))]))
    parts.append(loft([[c + Vector((x, y * 0.01, s * 0.012)) for y, s in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for x in (-0.01, 0.01)]))
    bm = merge(parts)
    t.bind(bm)
    return t.piece(bm, name, 30)


# ---------- heads ----------

def pack_hair(t, raw, source, name, shift=(0, 0, 0), scale=1.0):
    """A hairstyle of the Quaternius pack (modelled facing -Y at the height of its body)."""
    obj = next(o for o in import_fbx(os.path.join(raw, PACK, "Hairstyles", "Origin at 0", "FBX (Unity)", source + ".fbx")) if o.type == "MESH")
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bm.transform(obj.matrix_world)
    bpy.data.objects.remove(obj, do_unlink=True)
    centre = Vector((0, 0, t.top - 0.1))
    for v in bm.verts:
        p = Vector((-v.co.x, -v.co.y, v.co.z))                    # turn round to face +Y
        v.co = centre + (p - centre) * scale + Vector(shift)
    for layer in list(bm.verts.layers.deform):
        bm.verts.layers.deform.remove(layer)
    t.bind(bm, "Head")
    return t.piece(bm, name, 60, keep=0.7)


def wild_hair(t, name, seed=5):
    """Lenz: a big white shock of hair, thin on top of the forehead, standing off at the sides."""
    rng = random.Random(seed)
    line = t.eye.z
    base = t.cloth(lambda p, b: b == "Head" and (p.z > line + 0.055 + 0.05 * smoothstep(0.0, 0.08, p.y) or (p.y < 0.01 and p.z > line - 0.045)), 0.012, 3)
    parts = [base]
    layer = base.verts.layers.deform.verify()
    del layer
    scalp = [(v.co.copy(), v.normal.copy()) for v in base.verts]
    centre = Vector((0, sum(p.y for p, _ in scalp) / len(scalp), line + 0.03))
    for i in range(115):
        p, n = rng.choice(scalp)
        side = abs(p.x) / 0.08
        length = rng.uniform(0.045, 0.085) * (0.75 + 0.6 * side)
        out = ((p - centre).normalized() * 0.8 + n * 0.5 + Vector((rng.uniform(-0.5, 0.5), rng.uniform(-0.7, 0.1), rng.uniform(-0.1, 0.55)))).normalized()
        droop = Vector((rng.uniform(-0.3, 0.3), -0.25, -0.55))
        pts = [p - n * 0.01, p + out * length * 0.45, p + out * length * 0.85 + droop * length * 0.25, p + out * length + droop * length * 0.75]
        r = rng.uniform(0.009, 0.015)
        parts.append(tube(pts, [r, r * 0.95, r * 0.6, 0.0012], 5, 0.6))
    bm = merge(parts)
    for l in list(bm.verts.layers.deform):
        bm.verts.layers.deform.remove(l)
    t.bind(bm, "Head")
    return t.piece(bm, name, 60)


def moustache(t, name, width, thick, droop, seed=2):
    """Bushy (Lenz) or thin and waxed (Hale)."""
    rng = random.Random(seed)
    lip = t.nose + Vector((0, -0.014, -0.027))
    parts = []
    strands = 9 if thick > 0.006 else 2
    for side in (1, -1):
        for k in range(strands):
            lift = (k / max(1, strands - 1) - 0.5) * thick * 1.6
            pts = []
            for i in range(5):
                u = i / 4
                x = width * u
                q = t.surface(Vector((side * x, 0, lip.z)), 0.004 + thick * 0.55 * (1 - 0.5 * u))
                pts.append(Vector((side * x, q.y, lip.z + lift * (1 - 0.6 * u) - droop * u * u + rng.uniform(-0.001, 0.001))))
            parts.append(tube(pts, [thick * 0.55, thick * 0.75, thick * 0.7, thick * 0.45, 0.0008], 5))
    bm = merge(parts)
    t.bind(bm, "Head")
    return t.piece(bm, name, 60)


def officer_cap(t):
    """Peaked cap: tall front, red band, black visor, brass badge."""
    line = t.top - 0.07
    cy = -0.012
    def oval(rx, ry, z, tilt=0.0, n=28):
        return [Vector((math.sin(2 * math.pi * i / n) * rx, cy + math.cos(2 * math.pi * i / n) * ry, z + tilt * math.cos(2 * math.pi * i / n))) for i in range(n)]
    band = loft([oval(0.102, 0.122, line), oval(0.106, 0.126, line), oval(0.107, 0.127, line + 0.038, 0.004), oval(0.103, 0.123, line + 0.038, 0.004)], cap=False)
    crown = loft([oval(0.104, 0.124, line + 0.036, 0.004), oval(0.128, 0.148, line + 0.072, 0.016), oval(0.134, 0.153, line + 0.084, 0.02),
                  oval(0.122, 0.141, line + 0.094, 0.022), oval(0.05, 0.06, line + 0.096, 0.012), oval(0.002, 0.002, line + 0.096)])
    visor = bmesh.new()
    rows = []
    for k, (r, drop) in enumerate(((0.0, 0.0), (0.03, -0.012), (0.056, -0.03), (0.055, -0.034), (0.03, -0.017), (0.0, -0.005))):
        rows.append([visor.verts.new((math.sin(a) * (0.104 + r * 0.75), cy + math.cos(a) * (0.124 + r) , line + 0.004 + drop)) for a in [math.radians(-62 + 124 * i / 14) for i in range(15)]])
    for a, b in zip(rows, rows[1:]):
        for i in range(14):
            visor.faces.new((a[i], a[i + 1], b[i + 1], b[i]))
    bmesh.ops.recalc_face_normals(visor, faces=visor.faces)
    c = Vector((0, cy + 0.139, line + 0.062))
    badge = loft([[c + Vector((math.cos(a) * r, y, math.sin(a) * r * 1.15)) for a in [2 * math.pi * i / 12 for i in range(12)]] for r, y in ((0.019, -0.004), (0.019, 0.004), (0.011, 0.009))])
    for bm, name in ((band, "CAP_Band"), (crown, "CAP_Crown"), (visor, "CAP_Visor"), (badge, "CAP_Badge")):
        t.bind(bm, "Head")
        t.piece(bm, name, 40)


def build_men(raw):
    t = Tailor(os.path.join(raw, PACK, "Base Characters", "Unity", "Superhero_Male_FullBody.fbx") if os.path.exists(os.path.join(raw, PACK, "Base Characters", "Unity", "Superhero_Male_FullBody.fbx"))
               else os.path.join(_ROOT, "Assets", "_Project", "Art", "Models", "Characters", "Base", "Superhero_Male_FullBody.fbx"), "superhero")
    neck, waist = t.bone("neck_01").z, t.bone("spine_01").z
    # Three-piece suit: waistcoat, open jacket with lapels, bow tie. Trousers, shoes and shirt collar are the students'.
    vest = t.cloth(lambda p, b: is_part(b, TORSO + ("thigh",)) and abs(p.x) < 0.24 and p.z > 0.86, 0.013, 7,
                   [((0, 0, 0.93), (0, 0, -1)), ((0.185, 0, 0), (1, 0, 0)), ((-0.185, 0, 0), (-1, 0, 0)), ((0, 0, neck - 0.03), (0, 0, 1))])
    open_front(vest, 0.07, neck - 0.03, 0.0, neck - 0.17)
    t.piece(vest, "SUIT_Vest")
    shirt = t.cloth(lambda p, b: is_part(b, TORSO) and p.z > neck - 0.26 and abs(p.x) < 0.13 and p.y > -0.02, 0.008, 4, [((0, 0, neck + 0.012), (0, 0, 1))])
    t.piece(shirt, "SUIT_Shirt")
    jacket(t, "SUIT_Jacket", 0.026, 0.80, 0.685, neck - 0.005, (0.075, 0.045, waist + 0.06), 0.012, (1.0, 14, 0.035))
    buttons(t, "SUIT_Buttons", [0.0], [0.99, 1.07, 1.15, 1.23], 0.016)
    bow_tie(t, "SUIT_Bow", neck - 0.022)
    wild_hair(t, "LENZ_Hair")
    moustache(t, "MOUSTACHE_Bushy", 0.042, 0.0105, 0.016)
    moustache(t, "MOUSTACHE_Thin", 0.034, 0.0042, 0.002)
    pack_hair(t, raw, "Hair_SimpleParted", "HAIR_Parted")
    pack_hair(t, raw, "Hair_Beard", "HAIR_Beard")
    pack_hair(t, raw, "Hair_Buzzed", "HAIR_Buzzed")
    # Greatcoat (guards in wool, Kessler in leather): body with sleeves over the tunic, tails to the knee, high collar.
    jacket(t, "COAT_Body", 0.034, 0.93, 0.70, neck + 0.01, None, 0.004)
    tails = t.tails(1.0, 0.44, 0.075, 0.042, gap=1.2, rows=9, stiff=0.06, back=0.02)
    t.piece(tails, "COAT_Tails")
    collar_stand(t, "COAT_Collar", neck - 0.02, neck + 0.065, 0.034, 0.012, 16)
    buttons(t, "COAT_Buttons", [-0.062, 0.062], [1.06, 1.16, 1.26, 1.36], 0.038, 0.011)
    t.piece(t.tails(1.035, 0.985, 0.0, 0.05, rows=2, n=40), "COAT_Belt")
    band = t.cloth(lambda p, b: b.startswith("upperarm") and p.x < 0, 0.046, 6, [((-0.29, 0, 0), (1, 0, 0)), ((-0.37, 0, 0), (-1, 0, 0))])
    t.piece(band, "COAT_Armband")
    officer_cap(t)
    skin(t, "SKIN_Men", False)
    # Everyday pieces for all men: trousers, shoes, boots, a closed tunic (guards; the janitor's work shirt), tie, apron.
    trousers(t, "TROUSERS")
    trousers(t, "BREECHES", 0.34)
    shoes(t, "SHOES_Men", 0.105)
    shoes(t, "BOOTS", 0.13, 0.45)
    jacket(t, "TUNIC", 0.024, 0.79, 0.70, neck, None, 0.012, (1.0, 1.0, 0.04))
    buttons(t, "TUNIC_Buttons", [0.0], [1.1, 1.18, 1.26, 1.34], 0.029, 0.01)
    necktie(t, "NECKTIE", neck - 0.02, 1.2)
    apron(t, "APRON")
    # Cross strap from the right shoulder to the left hip, in front and behind.
    strap = []
    for face in (1, -1):
        bm = bmesh.new()
        rows = []
        for i in range(15):
            k = i / 14
            x, z = 0.115 - 0.26 * k, neck - 0.035 - (neck - 1.03) * k
            origin = t.body.matrix_world.inverted() @ Vector((x, face * 1.0, z))
            ok, hit, _, _ = t.body.ray_cast(origin, t.body.matrix_world.inverted().to_3x3() @ Vector((0, -face, 0)))
            y = (t.body.matrix_world @ hit).y + face * 0.034 if ok else face * 0.12
            rows.append([bm.verts.new((x + dx, y + face * dy, z + dx * 0.55)) for dx, dy in ((-0.019, 0), (-0.019, 0.006), (0.019, 0.006), (0.019, 0))])
        for a, b in zip(rows, rows[1:]):
            for j in range(3):
                bm.faces.new((a[j], a[j + 1], b[j + 1], b[j]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        if sum(f.normal.y for f in bm.faces) * face < 0:
            bmesh.ops.reverse_faces(bm, faces=bm.faces)
        t.bind(bm)
        strap.append(bm)
    t.piece(merge(strap), "STRAP", 40)
    mono = merge([ring(t.eye + Vector((0, 0.012, 0)), 0.021, 0.0022), tube([t.eye + Vector((0.02, 0.011, -0.004)), t.eye + Vector((0.038, -0.01, -0.05)), t.eye + Vector((0.045, -0.02, -0.12))], [0.0012] * 3, 4)])
    t.bind(mono, "Head")
    t.piece(mono, "MONOCLE")
    return t


def build_women(raw):
    t = Tailor(os.path.join(raw, PACK, "Base Characters", "Unity", "Superhero_Female_FullBody.fbx"), "superhero")
    neck, waist, hand = t.bone("neck_01").z, t.bone("spine_01").z, t.bone("hand_r").x
    jacket(t, "BLOUSE", 0.009, waist + 0.0, hand - 0.012, neck + 0.045, None, 0.0)
    jacket(t, "SHORTJACKET", 0.021, waist - 0.05, hand - 0.05, neck - 0.02, (0.06, 0.03, waist + 0.1), 0.034)
    t.piece(t.tails(waist + 0.02, 0.24, 0.13, 0.016, rows=11), "SKIRT_Long")
    jacket(t, "ACADEMY_Jacket", 0.018, 0.93, hand - 0.02, neck - 0.03, (0.055, 0.0, neck - 0.17), 0.05)
    shirt = t.cloth(lambda p, b: is_part(b, TORSO) and p.z > neck - 0.24 and abs(p.x) < 0.11 and p.y > -0.04, 0.008, 4, [((0, 0, neck + 0.02), (0, 0, 1))])
    t.piece(shirt, "ACADEMY_Shirt")
    bow_tie(t, "ACADEMY_Ribbon", neck - 0.032)
    buttons(t, "ACADEMY_Buttons", [-0.03, 0.03], [waist + 0.0, waist + 0.08, waist + 0.16], 0.024)
    t.piece(t.tails(waist + 0.0, 0.54, 0.10, 0.02, pleats=22, depth=0.022, rows=8, n=132), "SKIRT_Pleated")
    t.piece(t.cloth(lambda p, b: is_part(b, ("calf", "foot", "thigh")) and 0.05 < p.z < 0.56, 0.006, 3, [((0, 0, 0.47), (0, 0, 1)), ((0, 0, 0.085), (0, 0, -1))]), "SOCKS")
    shoes(t, "SHOES")
    skin(t, "SKIN_Women", True)
    collar_stand(t, "BLOUSE_Collar", neck - 0.005, neck + 0.05, 0.012, 0.002)
    pack_hair(t, raw, "Hair_Long", "HAIR_Long")
    pack_hair(t, raw, "Hair_Buns", "HAIR_Buns")
    return t


def export(t, filename):
    bpy.ops.object.select_all(action="DESELECT")
    for o in [t.arm] + t.pieces:
        o.select_set(True)
    bpy.context.view_layer.objects.active = t.arm
    with contextlib.redirect_stdout(io.StringIO()):
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT_DIR, filename), use_selection=True, object_types={"ARMATURE", "MESH"},
                                 add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=False, mesh_smooth_type="FACE")


def build_wardrobe(raw, write=True):
    scene = bpy.data.scenes.get("AXIOM_Wardrobe") or bpy.data.scenes.new("AXIOM_Wardrobe")
    bpy.context.window.scene = scene
    for obj in list(scene.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    men, women = build_men(raw), build_women(raw)
    if write:
        export(men, "MEN_Costume.fbx")
        export(women, "WOMEN_Costume.fbx")
    return men, women
