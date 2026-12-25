"""AXIOM interior props (REDESIGN_PLAN §6, phase R3), generated in Blender.

Run inside Blender with __file__ set to this path, then call build_props().
Conventions of the existing props (PropKit.cs): 1 unit = 1 m, front = -Y, origin = middle of the footprint on the
floor. Wall pieces have their back at y = 0 and grow towards -Y, origin = middle of the bottom edge. Hanging and wall
lamps have their origin at the light. Materials are the M_PROP_* names PropKit maps to URP materials; M_PROP_Atlas
is the painted texture of make_interior_atlas.py (regions in interior_atlas_regions.json).
Every prop is one joined mesh, exported to Assets/_Project/Art/Models/Props/PROP_<name>.fbx.
"""
import json
import math
import os
import random

import bmesh
import bpy
from mathutils import Matrix, Vector

_HERE = os.path.dirname(os.path.abspath(__file__))
_ROOT = os.path.dirname(os.path.dirname(_HERE))
OUT_DIR = os.path.join(_ROOT, "Assets", "_Project", "Art", "Models", "Props")
ATLAS = os.path.join(_ROOT, "Assets", "_Project", "Art", "Textures", "Props", "interior_atlas.png")
REGIONS = json.load(open(os.path.join(_ROOT, "Tools", "interior_atlas_regions.json")))
_kit = {"__file__": os.path.join(_HERE, "build_architecture_kit.py"), "__name__": "axiom_kit"}
exec(open(_kit["__file__"]).read(), _kit)

COLOURS = {  # viewport only; Unity has the real values
    "DarkWood": (0.16, 0.09, 0.05), "Oak": (0.34, 0.21, 0.11), "Brass": (0.7, 0.5, 0.2), "Iron": (0.12, 0.12, 0.13),
    "Paper": (0.85, 0.8, 0.7), "Burlap": (0.5, 0.38, 0.24), "ConcordatRed": (0.5, 0.05, 0.04), "Black": (0.03, 0.03, 0.03),
    "Cream": (0.8, 0.76, 0.66), "Stone": (0.55, 0.53, 0.5), "Ceramic": (0.86, 0.85, 0.82), "GreenLeather": (0.08, 0.24, 0.14),
    "Book_Red": (0.3, 0.05, 0.04), "Book_Green": (0.05, 0.16, 0.08), "Book_Brown": (0.2, 0.1, 0.05), "Book_Navy": (0.04, 0.07, 0.2),
    "Steel": (0.6, 0.62, 0.64), "GreenGlass": (0.1, 0.5, 0.3), "ClearGlass": (0.7, 0.85, 0.9), "LampGlass": (1.0, 0.75, 0.4),
    "Flame": (1.0, 0.6, 0.15), "Ember": (1.0, 0.25, 0.04), "Radium": (0.3, 1.0, 0.45),
    "Blackboard": (0.12, 0.18, 0.15), "Canvas": (0.2, 0.19, 0.12),
}


# ---------- building blocks ----------

def mat(name):
    full = "M_PROP_" + name
    m = bpy.data.materials.get(full) or bpy.data.materials.new(full)
    if name == "Atlas":
        m.use_nodes = True
        tree = m.node_tree
        if not any(n.type == "TEX_IMAGE" for n in tree.nodes):
            tex = tree.nodes.new("ShaderNodeTexImage")
            tex.image = bpy.data.images.load(ATLAS, check_existing=True)
            bsdf = next(n for n in tree.nodes if n.type == "BSDF_PRINCIPLED")
            tree.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
    else:
        c = COLOURS[name]
        m.diffuse_color = (*c, 1)
        m.use_nodes = True
        bsdf = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
        bsdf.inputs["Base Color"].default_value = (*c, 1)
    return m


class Prop:
    """Collects parts, then joins them into one mesh."""

    def __init__(self, name):
        self.name, self.parts = "PROP_" + name, []

    def add(self, bm, material, move=None, recalc=True):
        if move is not None:
            bmesh.ops.transform(bm, matrix=move, verts=bm.verts)
        if recalc:
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.loops.layers.uv.verify()
        mesh = bpy.data.meshes.new(self.name)
        bm.to_mesh(mesh)
        bm.free()
        mesh.materials.append(mat(material))
        obj = bpy.data.objects.new(self.name, mesh)
        bpy.context.collection.objects.link(obj)
        self.parts.append(obj)
        return obj

    def box(self, size, centre, material, bevel=0.0, rot=(0, 0, 0)):
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1.0)
        for v in bm.verts:
            v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
        if bevel > 0:
            bmesh.ops.bevel(bm, geom=list(bm.edges), offset=min(bevel, min(size) * 0.45), segments=1, affect="EDGES")
        return self.add(bm, material, Matrix.Translation(centre) @ euler(rot))

    def lathe(self, profile, centre, material, segs=12, rot=(0, 0, 0), squash=(1, 1, 1)):
        """profile: [(radius, height)] from bottom to top, turned around the vertical axis."""
        bm = bmesh.new()
        rings = []
        for r, z in profile:
            if r <= 1e-4:
                rings.append([bm.verts.new((0, 0, z))])
            else:
                rings.append([bm.verts.new((r * math.cos(2 * math.pi * i / segs), r * math.sin(2 * math.pi * i / segs), z))
                              for i in range(segs)])
        for a, b in zip(rings, rings[1:]):
            for i in range(segs):
                j = (i + 1) % segs
                if len(a) > 1 and len(b) > 1:
                    bm.faces.new((a[i], a[j], b[j], b[i]))
                elif len(a) > 1:
                    bm.faces.new((a[i], a[j], b[0]))
                elif len(b) > 1:
                    bm.faces.new((a[0], b[j], b[i]))
        for ring in (rings[0], rings[-1]):
            if len(ring) > 1:
                bm.faces.new(ring)
        return self.add(bm, material, Matrix.Translation(centre) @ euler(rot) @ Matrix.Diagonal((*squash, 1)))

    def tube(self, points, radius, material, segs=6, closed=False):
        """A round bar along the points (radius may be a list, one per point)."""
        pts = [Vector(p) for p in points]
        radii = radius if isinstance(radius, (list, tuple)) else [radius] * len(pts)
        bm = bmesh.new()
        rings = []
        n = len(pts)
        up = None
        for k, p in enumerate(pts):
            before = pts[k - 1] if (k or closed) else p
            after = pts[(k + 1) % n] if (k < n - 1 or closed) else p
            d = (after - before).normalized()
            if up is None or abs(d.dot(up)) > 0.95:
                up = Vector((0, 0, 1)) if abs(d.z) < 0.9 else Vector((0, 1, 0))
            side = d.cross(up).normalized()
            up = side.cross(d).normalized()
            rings.append([bm.verts.new(p + (side * math.cos(2 * math.pi * i / segs) + up * math.sin(2 * math.pi * i / segs)) * radii[k])
                          for i in range(segs)])
        pairs = list(zip(rings, rings[1:])) + ([(rings[-1], rings[0])] if closed else [])
        for a, b in pairs:
            for i in range(segs):
                j = (i + 1) % segs
                bm.faces.new((a[i], a[j], b[j], b[i]))
        if not closed:
            bm.faces.new(rings[0])
            bm.faces.new(rings[-1])
        return self.add(bm, material)

    def ring(self, radius, thick, centre, material, segs=20, axis="Z", sides=6):
        pts = []
        for i in range(segs):
            a = 2 * math.pi * i / segs
            c, s = math.cos(a) * radius, math.sin(a) * radius
            pts.append(Vector(centre) + Vector({"Z": (c, s, 0), "Y": (c, 0, s), "X": (0, c, s)}[axis]))
        return self.tube(pts, thick, material, sides, closed=True)

    def prism(self, outline, y0, y1, material):
        """An XZ outline pulled along Y."""
        bm = bmesh.new()
        a = [bm.verts.new((x, y0, z)) for x, z in outline]
        b = [bm.verts.new((x, y1, z)) for x, z in outline]
        bm.faces.new(a)
        bm.faces.new(b[::-1])
        for i in range(len(outline)):
            j = (i + 1) % len(outline)
            bm.faces.new((a[i], a[j], b[j], b[i]))
        return self.add(bm, material)

    def picture(self, region, width, height, centre, rot=(0, 0, 0), grid=(1, 1), bend=None):
        """A piece of the atlas, facing -Y, centred. bend(u, v) -> y offset, for cloth."""
        bm = bmesh.new()
        uv = bm.loops.layers.uv.verify()
        x0, y0, w, h = region
        size = REGIONS["size"]
        nx, nz = grid
        verts = [[bm.verts.new(((i / nx - 0.5) * width, bend(i / nx, j / nz) if bend else 0.0, (j / nz - 0.5) * height))
                  for j in range(nz + 1)] for i in range(nx + 1)]
        for i in range(nx):
            for j in range(nz):
                face = bm.faces.new((verts[i][j], verts[i + 1][j], verts[i + 1][j + 1], verts[i][j + 1]))
                for loop, (a, b) in zip(face.loops, ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))):
                    loop[uv].uv = ((x0 + 1 + (w - 2) * a / nx) / size, 1 - (y0 + 1 + (h - 2) * (1 - b / nz)) / size)
        return self.add(bm, "Atlas", Matrix.Translation(centre) @ euler(rot), recalc=False)

    def done(self, sharp=35):
        obj = _kit["join"](self.name, self.parts)
        for poly in obj.data.polygons:
            poly.use_smooth = True
        obj.data.set_sharp_from_angle(angle=math.radians(sharp))
        return obj


def euler(rot):
    x, y, z = (math.radians(a) for a in rot)
    return Matrix.Rotation(z, 4, "Z") @ Matrix.Rotation(y, 4, "Y") @ Matrix.Rotation(x, 4, "X")


def turned_leg(p, x, y, height, material="DarkWood", r=0.032):
    p.lathe([(r * 0.7, 0), (r * 0.8, height * 0.05), (r * 0.5, height * 0.12), (r, height * 0.45), (r * 1.15, height * 0.62),
             (r * 0.6, height * 0.7), (r * 1.2, height * 0.76), (r * 1.2, height)], (x, y, 0), material, 8)


def panelled(p, size, centre, columns, rows, material="DarkWood", face=-1, inset=0.05):
    """A carcass box with raised panels on its front (face -1) or back (+1)."""
    p.box(size, centre, material, 0.008)
    w, h = size[0] / columns, size[2] / rows
    y = centre[1] + face * (size[1] / 2 + 0.008)
    for c in range(columns):
        for r in range(rows):
            p.box((w - inset * 2, 0.018, h - inset * 2),
                  (centre[0] - size[0] / 2 + w * (c + 0.5), y, centre[2] - size[2] / 2 + h * (r + 0.5)), material, 0.007)


def drawers(p, x, y, z0, width, height, count, face, material="DarkWood"):
    h = height / count
    for i in range(count):
        z = z0 + h * (i + 0.5)
        p.box((width - 0.03, 0.02, h - 0.025), (x, y + face * 0.01, z), material, 0.006)
        p.lathe([(0.008, 0), (0.018, 0.012), (0.018, 0.02), (0, 0.028)], (x, y + face * 0.02, z), "Brass", 8, (90 * -face, 0, 0))


def candle_flame(p, centre, scale=1.0, material="Flame"):
    p.lathe([(0, 0), (0.014 * scale, 0.02 * scale), (0.012 * scale, 0.04 * scale), (0, 0.075 * scale)], centre, material, 6)


def books(p, x, y, z, thick, material, rot):
    p.box((0.17, 0.24, thick), (x, y, z + thick / 2), material, 0.004, (0, 0, rot))
    p.box((0.16, 0.232, thick * 0.72), (x + 0.008, y, z + thick / 2), "Paper", 0, (0, 0, rot))


# ---------- lights ----------

def wall_gas_lamp():
    """Origin = the light, 0.3 m in front of the wall (back plate at y = 0.3)."""
    p = Prop("WallGasLamp")
    wall = 0.3
    p.lathe([(0.0, 0), (0.085, 0), (0.085, 0.012), (0.06, 0.02), (0.035, 0.045), (0, 0.05)], (0, wall, -0.2), "Brass", 14, (90, 0, 0))
    arm = [(0, wall - 0.03, -0.2), (0, 0.2, -0.27), (0, 0.1, -0.29), (0, 0.02, -0.25), (0, 0, -0.16)]
    p.tube(arm, 0.013, "Brass", 8)
    curl = [(0, 0.2 + 0.05 * math.cos(a), -0.19 + 0.05 * math.sin(a)) for a in [i * 0.55 for i in range(-3, 7)]]
    p.tube(curl, [0.009 - 0.0005 * i for i in range(len(curl))], "Brass", 6)
    p.lathe([(0.02, 0), (0.045, 0.02), (0.075, 0.03), (0.075, 0.04)], (0, 0, -0.17), "Brass", 14)
    p.lathe([(0.012, -0.012), (0.012, 0.012)], (0.03, 0.09, -0.285), "Brass", 6, (0, 90, 0))
    p.lathe([(0.055, 0), (0.085, 0.05), (0.098, 0.11), (0.088, 0.17), (0.06, 0.22), (0.05, 0.26), (0.062, 0.29)],
            (0, 0, -0.13), "LampGlass", 14)
    return p.done()


def chandelier():
    """Origin = the light in the middle. The rod above ends at 0.45 m; PROP_ChandelierRod continues to the ceiling."""
    p = Prop("Chandelier")
    p.ring(0.6, 0.018, (0, 0, -0.18), "Brass", 28)
    p.ring(0.52, 0.01, (0, 0, -0.1), "Brass", 24, sides=4)
    p.ring(0.26, 0.012, (0, 0, 0.16), "Brass", 18, sides=5)
    p.lathe([(0, -0.42), (0.03, -0.4), (0.05, -0.36), (0.02, -0.32), (0.07, -0.26), (0.1, -0.2), (0.06, -0.12), (0.03, -0.08),
             (0.025, 0.12), (0.05, 0.16), (0.025, 0.2), (0.014, 0.24), (0.014, 0.45)], (0, 0, 0), "Brass", 12)
    for i in range(8):
        a = math.radians(45 * i)
        c, s = math.cos(a), math.sin(a)
        p.tube([(c * r, s * r, z) for r, z in ((0.07, -0.22), (0.22, -0.32), (0.42, -0.3), (0.56, -0.22), (0.6, -0.16))], 0.01, "Brass", 6)
        p.lathe([(0.015, 0), (0.05, 0.015), (0.05, 0.022), (0.02, 0.026)], (c * 0.6, s * 0.6, -0.165), "Brass", 10)
        p.lathe([(0.015, 0), (0.015, 0.12)], (c * 0.6, s * 0.6, -0.14), "Cream", 8)
        candle_flame(p, (c * 0.6, s * 0.6, -0.02), 1.1)
        if i % 2 == 0:
            p.tube([(c * 0.6, s * 0.6, -0.17), (c * 0.45, s * 0.45, 0.0), (c * 0.26, s * 0.26, 0.16), (c * 0.03, s * 0.03, 0.34)], 0.006, "Brass", 4)
    return p.done()


def chandelier_rod():
    """1 m of rod with a ceiling rose at the top; Unity stretches it (Y) to the ceiling. Origin = bottom."""
    p = Prop("ChandelierRod")
    p.lathe([(0.012, 0), (0.012, 1)], (0, 0, 0), "Brass", 8)
    return p.done()


def street_gas_lamp():
    """Origin = the ground; the lantern (light) is 3.6 m up."""
    p = Prop("StreetGasLamp")
    p.lathe([(0.2, 0), (0.2, 0.12), (0.15, 0.18), (0.13, 0.5), (0.16, 0.56), (0.09, 0.66), (0.07, 0.8), (0.055, 2.7), (0.08, 2.76),
             (0.05, 2.84), (0.04, 3.2), (0.1, 3.28), (0.12, 3.32)], (0, 0, 0), "Iron", 10)
    p.tube([(-0.32, 0, 3.02), (0.32, 0, 3.02)], 0.016, "Iron", 6)
    for s in (-1, 1):
        p.lathe([(0, -0.03), (0.03, 0), (0, 0.03)], (s * 0.33, 0, 3.02), "Iron", 6)
    p.lathe([(0.13, 0), (0.2, 0.48)], (0, 0, 3.34), "LampGlass", 4, (0, 0, 45))
    for i in range(4):
        a = math.radians(45 + 90 * i)
        p.tube([(math.cos(a) * 0.135, math.sin(a) * 0.135, 3.32), (math.cos(a) * 0.21, math.sin(a) * 0.21, 3.84)], 0.013, "Iron", 4)
    p.lathe([(0.24, 0), (0.24, 0.03), (0.13, 0.16), (0.07, 0.18), (0.07, 0.24), (0.03, 0.28), (0, 0.36)], (0, 0, 3.82), "Iron", 8, (0, 0, 22.5))
    return p.done()


def torch_stand():
    """Iron brazier on a tripod for the theatre. Origin = the ground; the fire (light) is 2.4 m up."""
    p = Prop("TorchStand")
    for i in range(3):
        a = math.radians(90 + 120 * i)
        c, s = math.cos(a), math.sin(a)
        p.tube([(c * 0.34, s * 0.34, 0), (c * 0.2, s * 0.2, 0.32), (c * 0.03, s * 0.03, 0.7)], [0.022, 0.02, 0.018], "Iron", 6)
    p.lathe([(0.035, 0.5), (0.045, 0.72), (0.028, 0.8), (0.028, 1.9), (0.06, 1.96), (0.03, 2.02), (0.1, 2.08), (0.2, 2.16), (0.23, 2.28), (0.2, 2.26), (0.12, 2.2)],
            (0, 0, 0), "Iron", 10)
    p.ring(0.235, 0.014, (0, 0, 2.29), "Iron", 14, sides=4)
    rng = random.Random(4)
    for i in range(9):
        a, r = rng.uniform(0, 6.28), rng.uniform(0.02, 0.15)
        p.box((0.08, 0.07, 0.06), (math.cos(a) * r, math.sin(a) * r, 2.24), "Ember", 0.015, (rng.uniform(0, 90), rng.uniform(0, 90), 0))
    for i in range(6):
        a, r = i * 1.05, 0.0 if i == 0 else 0.08
        k = 4.6 if i == 0 else rng.uniform(2.2, 3.4)
        candle_flame(p, (math.cos(a) * r, math.sin(a) * r, 2.24), k)
    return p.done()


# ---------- walls ----------

def portrait(index):
    p = Prop(f"Portrait_{index}")
    w, h, d = 1.0, 1.3, 0.07
    for size, centre in (((w, d, 0.12), (0, -d / 2, 0.06)), ((w, d, 0.12), (0, -d / 2, h - 0.06)),
                         ((0.12, d, h - 0.2), (-w / 2 + 0.06, -d / 2, h / 2)), ((0.12, d, h - 0.2), (w / 2 - 0.06, -d / 2, h / 2))):
        p.box(size, centre, "Brass", 0.028)
    for size, centre in (((w - 0.2, 0.05, 0.03), (0, -0.03, 0.125)), ((w - 0.2, 0.05, 0.03), (0, -0.03, h - 0.125)),
                         ((0.03, 0.05, h - 0.24), (-w / 2 + 0.125, -0.03, h / 2)), ((0.03, 0.05, h - 0.24), (w / 2 - 0.125, -0.03, h / 2))):
        p.box(size, centre, "DarkWood", 0.008)
    for x in (-1, 1):
        for z in (0.06, h - 0.06):
            p.lathe([(0.075, 0), (0.06, 0.02), (0.03, 0.024), (0, 0.034)], (x * (w / 2 - 0.06), -d + 0.005, z), "Brass", 8, (90, 0, 0))
    p.lathe([(0.1, 0), (0.08, 0.022), (0, 0.03)], (0, -d + 0.005, h - 0.05), "Brass", 10, (90, 0, 0))
    p.box((0.34, 0.012, 0.07), (0, -d - 0.004, 0.06), "Brass", 0.004)
    x, y = REGIONS["portraits"][index]
    p.picture((x, y, *REGIONS["portrait_size"]), w - 0.22, h - 0.22, (0, -0.025, h / 2))
    return p.done()


def notice_board():
    p = Prop("NoticeBoard")
    w, h = 1.6, 1.0
    p.box((w, 0.02, h), (0, -0.012, h / 2), "Burlap")
    for size, c in (((w + 0.04, 0.045, 0.06), (0, -0.022, 0.03)), ((w + 0.04, 0.045, 0.06), (0, -0.022, h - 0.03)),
                    ((0.06, 0.045, h), (-w / 2, -0.022, h / 2)), ((0.06, 0.045, h), (w / 2, -0.022, h / 2))):
        p.box(size, c, "DarkWood", 0.01)
    for region, x, z, k, tilt in (("decree", 0.0, 0.52, 1.75, 1), ("typed", -0.55, 0.62, 1.1, -4), ("letter", -0.3, 0.3, 0.9, 6),
                                  ("typed", 0.5, 0.34, 1.0, 3), ("letter", 0.56, 0.68, 1.1, -5), ("letter", -0.6, 0.27, 0.9, 2)):
        p.picture(REGIONS[region], 0.29 * k, 0.41 * k, (x, -0.027 - 0.001 * k, z), (0, tilt, 0))
        p.lathe([(0.01, 0), (0.01, 0.008), (0, 0.014)], (x, -0.03, z + 0.19 * k), "ConcordatRed", 6, (90, 0, 0))
    return p.done()


def banner():
    p = Prop("Banner")
    folds = lambda u, v: -0.05 + 0.028 * math.sin(u * 15.5 + 0.6) * (1.15 - v * 0.55)
    p.picture(REGIONS["banner"], 1.2, 3.0, (0, 0, 1.5), grid=(20, 4), bend=folds)
    p.tube([(-0.68, -0.05, 3.0), (0.68, -0.05, 3.0)], 0.02, "Brass", 8)
    for x in (-1, 1):
        p.lathe([(0.02, 0), (0.045, 0.03), (0.02, 0.07), (0, 0.13)], (x * 0.68, -0.05, 3.0), "Brass", 8, (0, 90 * x, 0))
        p.tube([(x * 0.5, 0, 3.05), (x * 0.5, -0.05, 3.04)], 0.012, "Iron", 5)
    return p.done()


def wall_map():
    p = Prop("WallMap")
    p.picture(REGIONS["map"], 3.0, 2.0, (0, -0.03, 1.0))
    for z in (0, 2.0):
        p.tube([(-1.58, -0.03, z), (1.58, -0.03, z)], 0.025, "DarkWood", 8)
        for x in (-1, 1):
            p.lathe([(0.03, 0), (0.035, 0.03), (0, 0.06)], (x * 1.58, -0.03, z), "Brass", 8, (0, 90 * x, 0))
    return p.done()


def chalkboard():
    p = Prop("Chalkboard_Small")
    w, h = 1.5, 1.0
    p.picture(REGIONS["chalk"], w - 0.1, h - 0.1, (0, -0.03, h / 2))
    p.box((w, 0.02, h), (0, -0.012, h / 2), "DarkWood")
    for size, c in (((w, 0.05, 0.06), (0, -0.026, 0.03)), ((w, 0.05, 0.06), (0, -0.026, h - 0.03)),
                    ((0.06, 0.05, h), (-w / 2 + 0.03, -0.026, h / 2)), ((0.06, 0.05, h), (w / 2 - 0.03, -0.026, h / 2))):
        p.box(size, c, "Oak", 0.01)
    p.box((w * 0.8, 0.09, 0.02), (0, -0.075, 0.0), "Oak", 0.005)
    for x in (-0.3, -0.22, 0.1):
        p.lathe([(0.007, 0), (0.007, 0.06)], (x, -0.08, 0.018), "Paper", 6, (0, 90, 20))
    p.box((0.12, 0.05, 0.035), (0.35, -0.08, 0.028), "Burlap", 0.008)
    return p.done()


def blackboard():
    """The lecture hall's board, 8.3 x 2.8 m: the slate carries blackboard.png (Tools/make_board_and_flags.py)."""
    p = Prop("Blackboard")
    w, h = 8.3, 2.8
    bm = bmesh.new()
    uv = bm.loops.layers.uv.verify()
    corners = ((-4.0, 0.15, 0, 0), (4.0, 0.15, 1, 0), (4.0, 2.65, 1, 1), (-4.0, 2.65, 0, 1))
    face = bm.faces.new([bm.verts.new((x, -0.03, z)) for x, z, _, _ in corners])
    for loop, (_, _, u, v) in zip(face.loops, corners):
        loop[uv].uv = (u, v)
    p.add(bm, "Blackboard", recalc=False)
    p.box((w, 0.05, h), (0, 0.02, h / 2), "DarkWood")
    for z in (0.075, h - 0.075):
        p.box((w, 0.1, 0.15), (0, 0, z), "Oak", 0.015)
    for x in (-1, 1):
        p.box((0.15, 0.1, h), (x * (w / 2 - 0.075), 0, h / 2), "Oak", 0.015)
        for z in (0.075, h - 0.075):
            p.box((0.22, 0.02, 0.22), (x * (w / 2 - 0.1), -0.055, z), "Brass", 0.008)
    p.box((6.4, 0.14, 0.03), (0, -0.11, 0.1), "Oak", 0.008)
    p.box((6.4, 0.015, 0.05), (0, -0.175, 0.12), "Oak", 0.004)
    for x, turn in ((-2.2, 20), (-2.05, 75), (0.4, 100), (1.7, 60), (1.86, 95)):
        p.lathe([(0.011, 0), (0.011, 0.085)], (x, -0.11, 0.127), "Cream", 6, (0, 90, turn))
    p.box((0.2, 0.07, 0.05), (2.5, -0.11, 0.14), "Burlap", 0.012, (0, 0, 14))
    return p.done()


def flagpole(name, height, wood, metal, spear):
    """A pole on a stone step; the cloth is a separate waving sheet (FlagsBuilder), its top 0.35 m under the pole's end."""
    p = Prop("Flagpole_" + name)
    p.box((0.8, 0.8, 0.22), (0, 0, 0.11), "Stone", 0.03)
    p.box((0.56, 0.56, 0.26), (0, 0, 0.35), "Stone", 0.03)
    p.lathe([(0.15, 0.48), (0.15, 0.54), (0.095, 0.6), (0.095, 0.85), (0.11, 0.87), (0.11, 0.9), (0.07, 0.92)], (0, 0, 0), metal, 14)
    p.lathe([(0.062, 0.5), (0.056, height * 0.5), (0.04, height)], (0, 0, 0), wood, 12)
    if spear:
        p.lathe([(0.06, 0), (0.06, 0.05), (0.025, 0.09), (0.03, 0.14), (0.075, 0.24), (0, 0.52)], (0, 0, height), metal, 4, squash=(1, 0.35, 1))
    else:
        p.lathe([(0.05, 0), (0.06, 0.03), (0.03, 0.06), (0.075, 0.11), (0.1, 0.17), (0.075, 0.23), (0.02, 0.27), (0, 0.33)], (0, 0, height), metal, 14)
    p.tube([(0.075, 0, 1.25), (0.07, 0, height * 0.5), (0.055, 0, height - 0.12)], 0.006, "Burlap", 4)
    p.tube([(0.05, 0, 1.2), (0.13, 0, 1.22), (0.13, 0, 1.3)], 0.014, metal, 6)
    p.tube([(0.05, 0, 1.45), (0.13, 0, 1.43), (0.13, 0, 1.35)], 0.014, metal, 6)
    return p.done()


def flagpole_concordat():
    return flagpole("Concordat", 8.6, "Iron", "Iron", True)


def flagpole_academy():
    return flagpole("Academy", 7.2, "Oak", "Brass", False)


def radiator():
    p = Prop("Radiator")
    for i in range(9):
        x = -0.44 + i * 0.11
        p.box((0.085, 0.16, 0.5), (x, 0, 0.38), "Cream", 0.03)
        p.box((0.05, 0.19, 0.42), (x, 0, 0.38), "Cream", 0.02)
    for z in (0.2, 0.56):
        p.tube([(-0.5, 0, z), (0.5, 0, z)], 0.03, "Cream", 8)
    for x in (-0.44, 0.44):
        for y in (-0.05, 0.05):
            p.lathe([(0.028, 0), (0.02, 0.05), (0.03, 0.14)], (x, y, 0), "Cream", 6)
    p.tube([(0.5, 0, 0.2), (0.56, 0, 0.2), (0.56, 0, 0)], 0.018, "Brass", 6)
    p.lathe([(0.01, 0), (0.035, 0.01), (0.035, 0.022), (0, 0.03)], (0.56, 0, 0.25), "Brass", 8)
    return p.done()


def fireplace():
    p = Prop("Fireplace")
    # Black box with an open front, then the stone surround.
    p.box((1.2, 0.03, 1.0), (0, 0.24, 0.5), "Black")
    for x in (-0.6, 0.6):
        p.box((0.03, 0.4, 1.0), (x, 0.06, 0.5), "Black")
    p.box((1.2, 0.5, 0.04), (0, 0.02, 0.02), "Black")
    for x in (-1, 1):
        p.box((0.36, 0.5, 1.12), (x * 0.78, 0.03, 0.56), "Stone", 0.012)
        p.box((0.24, 0.05, 0.8), (x * 0.78, -0.235, 0.6), "Ceramic", 0.012)
        p.box((0.4, 0.56, 0.14), (x * 0.78, 0.01, 0.07), "Stone", 0.016)
        p.lathe([(0.02, 0), (0.09, 0.03), (0.11, 0.1), (0.06, 0.16), (0.1, 0.2)], (x * 0.78, -0.26, 1.02), "Ceramic", 10, (0, 0, 0), (1, 0.6, 1))
    p.box((1.96, 0.52, 0.24), (0, 0.02, 1.24), "Stone", 0.012)
    p.box((1.1, 0.05, 0.15), (0, -0.255, 1.24), "Ceramic", 0.012)
    p.lathe([(0.1, 0), (0.08, 0.03), (0.03, 0.04), (0, 0.05)], (0, -0.275, 1.24), "Brass", 12, (90, 0, 0))
    p.box((2.0, 0.6, 0.05), (0, 0, 1.385), "Ceramic", 0.014)
    p.box((2.1, 0.66, 0.05), (0, -0.02, 1.435), "Stone", 0.016)
    for i in range(7):                                               # grate
        p.tube([(-0.42 + i * 0.14, -0.14, 0.06), (-0.42 + i * 0.14, -0.16, 0.28)], 0.011, "Iron", 5)
    p.tube([(-0.46, -0.16, 0.28), (0.46, -0.16, 0.28)], 0.014, "Iron", 6)
    p.tube([(-0.46, -0.14, 0.1), (0.46, -0.14, 0.1)], 0.012, "Iron", 6)
    rng = random.Random(2)
    for i in range(16):
        p.box((0.11, 0.1, 0.08), (rng.uniform(-0.36, 0.36), rng.uniform(-0.05, 0.14), 0.09), "Ember" if i % 3 else "Black", 0.02,
              (rng.uniform(0, 90), rng.uniform(0, 90), rng.uniform(0, 90)))
    for x, y, r in ((-0.1, 0.05, 12), (0.14, 0.08, -18), (0.0, 0.0, 70)):
        p.lathe([(0.05, -0.3), (0.055, 0), (0.045, 0.3)], (x, y, 0.2), "Book_Brown", 7, (0, 90, r))
    for x, k in ((-0.16, 2.0), (0.0, 2.7), (0.15, 1.8), (0.07, 2.2)):
        candle_flame(p, (x, 0.05, 0.2), k)
    # On the mantel: a clock and two candlesticks.
    p.box((0.26, 0.14, 0.05), (0, 0.02, 1.485), "DarkWood", 0.008)
    p.box((0.2, 0.12, 0.24), (0, 0.02, 1.62), "DarkWood", 0.03)
    p.lathe([(0.075, 0), (0.075, 0.012), (0.06, 0.016)], (0, -0.04, 1.64), "Brass", 14, (90, 0, 0))
    p.lathe([(0.06, 0), (0, 0.001)], (0, -0.057, 1.64), "Cream", 14, (90, 0, 0))
    for x in (-0.7, 0.7):
        p.lathe([(0.055, 0), (0.05, 0.02), (0.015, 0.04), (0.02, 0.1), (0.012, 0.18), (0.03, 0.2), (0.03, 0.21)], (x, 0, 1.46), "Brass", 10)
        p.lathe([(0.013, 0), (0.013, 0.13)], (x, 0, 1.67), "Cream", 8)
    return p.done()


# ---------- furniture ----------

def bust_plinth():
    p = Prop("Bust_Plinth")
    p.box((0.5, 0.5, 0.1), (0, 0, 0.05), "Stone", 0.012)
    p.box((0.44, 0.44, 0.07), (0, 0, 0.135), "Stone", 0.02)
    p.box((0.36, 0.36, 0.78), (0, 0, 0.56), "Stone", 0.012)
    p.box((0.24, 0.02, 0.5), (0, -0.182, 0.58), "Ceramic", 0.008)
    p.box((0.44, 0.44, 0.06), (0, 0, 0.98), "Stone", 0.02)
    p.box((0.5, 0.5, 0.06), (0, 0, 1.04), "Stone", 0.012)
    p.box((0.2, 0.012, 0.06), (0, -0.196, 0.72), "Brass", 0.003)
    m = "Ceramic"
    p.lathe([(0.1, 0), (0.09, 0.03), (0.06, 0.06), (0.07, 0.09)], (0, 0, 1.07), m, 14)
    # Chest and shoulders: widest near the top, cut to a wedge below; a coat collar and lapels.
    p.lathe([(0.06, 0), (0.1, 0.03), (0.17, 0.1), (0.225, 0.19), (0.225, 0.225), (0.17, 0.26), (0.085, 0.29), (0.062, 0.31), (0.058, 0.38)],
            (0, 0, 1.13), m, 24, (0, 0, 0), (1.0, 0.58, 1))
    for x in (-1, 1):
        p.tube([(x * 0.03, 0.07, 1.46), (x * 0.085, 0.01, 1.45), (x * 0.075, -0.104, 1.385), (x * 0.05, -0.136, 1.33), (x * 0.012, -0.118, 1.24)],
               [0.014, 0.018, 0.022, 0.02, 0.008], m, 6)
    p.lathe([(0, 0), (0.03, 0.02), (0.026, 0.05), (0, 0.06)], (0, -0.105, 1.385), m, 8)
    # Head: a UV sphere pushed into a face (front = -Y), with hair and a beard.
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=28, v_segments=20, radius=1.0)
    g = lambda a, b, c: math.exp(-((a - b) / c) ** 2)
    for v in bm.verts:
        x, y, z = v.co
        front = max(0.0, -y)
        k = 1.0
        k += 0.34 * front * g(x, 0, 0.14) * g(z, -0.12, 0.2)                                  # nose
        k += 0.07 * front * g(z, 0.2, 0.09) * g(abs(x), 0.25, 0.28)                           # brow
        k -= 0.13 * front * g(z, 0.04, 0.09) * g(abs(x), 0.32, 0.13)                          # eye sockets
        k -= 0.05 * front * g(z, -0.4, 0.05) * g(x, 0, 0.25)                                  # mouth
        if z < -0.42 and y < 0.25:
            k += 0.26 * (0.5 + 0.5 * math.sin(x * 22)) * 0.25 + 0.3 * g(x, 0, 0.45) * front    # beard
        if z > 0.42 or (y > 0.1 and z > -0.35):
            k += 0.06 + 0.035 * math.sin(math.atan2(y, x) * 11 + z * 7)                       # hair
        for side in (-1, 1):
            k += 0.16 * g(x * side, 0.95, 0.12) * g(z, 0.0, 0.18) * g(y, 0.05, 0.16)          # ears
        v.co = Vector((x * 0.1 * k, y * 0.122 * k, z * 0.142 * (1.0 + (k - 1.0) * 0.5)))
    p.add(bm, m, Matrix.Translation((0, -0.01, 1.62)))
    return p.done(60)


def display_case(name="DisplayCase"):
    p = Prop(name)
    w, d = 1.5, 0.6
    panelled(p, (w - 0.06, d - 0.06, 0.72), (0, 0, 0.44), 3, 1)
    p.box((w, d, 0.09), (0, 0, 0.045), "DarkWood", 0.012)
    p.box((w, d, 0.05), (0, 0, 0.82), "DarkWood", 0.012)
    p.box((w - 0.12, d - 0.12, 0.012), (0, 0, 0.852), "GreenLeather")
    z0, z1 = 0.845, 1.72
    for x in (-1, 1):
        for y in (-1, 1):
            p.box((0.03, 0.03, z1 - z0), (x * (w / 2 - 0.03), y * (d / 2 - 0.03), (z0 + z1) / 2), "Brass", 0.006)
    p.box((w, d, 0.05), (0, 0, z1 + 0.02), "DarkWood", 0.012)
    p.box((w - 0.1, d - 0.1, 0.04), (0, 0, z1 + 0.06), "DarkWood", 0.012)
    for size, c in (((w - 0.09, 0.006, z1 - z0), (0, -d / 2 + 0.03, (z0 + z1) / 2)), ((0.006, d - 0.09, z1 - z0), (-w / 2 + 0.03, 0, (z0 + z1) / 2)),
                    ((0.006, d - 0.09, z1 - z0), (w / 2 - 0.03, 0, (z0 + z1) / 2))):
        p.box(size, c, "ClearGlass")
    p.box((w - 0.09, 0.01, z1 - z0), (0, d / 2 - 0.035, (z0 + z1) / 2), "DarkWood")
    return p, w, d


def display_case_instruments():
    p, w, d = display_case()
    # Sextant: arc, two arms, a small telescope.
    arc = [(-0.45 + 0.2 * math.cos(math.radians(a)), 0, 1.22 + 0.2 * math.sin(math.radians(a))) for a in range(215, 326, 10)]
    p.tube(arc, 0.01, "Brass", 6)
    for a in (215, 270, 325):
        p.tube([(-0.45, 0, 1.22), (-0.45 + 0.2 * math.cos(math.radians(a)), 0, 1.22 + 0.2 * math.sin(math.radians(a)))], 0.007, "Brass", 5)
    p.lathe([(0.016, 0), (0.016, 0.1), (0.022, 0.1), (0.022, 0.13)], (-0.53, -0.02, 1.2), "Brass", 8, (0, 90, 0))
    p.tube([(-0.45, 0.02, 1.02), (-0.45, 0.02, 0.86)], 0.012, "DarkWood", 6)
    p.box((0.18, 0.12, 0.02), (-0.45, 0.02, 0.868), "DarkWood", 0.005)
    # Glass prism on a brass stand.
    p.prism([(-0.09, 1.04), (0.09, 1.04), (0.0, 1.19)], -0.11, 0.09, "GreenGlass")
    p.lathe([(0.08, 0), (0.07, 0.015), (0.014, 0.03), (0.014, 0.16), (0.06, 0.18)], (0, 0, 0.858), "Brass", 12)
    # A telescope on a tripod and a row of weights.
    p.lathe([(0.03, -0.2), (0.03, 0.02), (0.024, 0.02), (0.024, 0.14), (0.018, 0.14), (0.018, 0.24)], (0.45, 0.03, 1.24), "Brass", 10, (0, 70, 12))
    for i in range(3):
        a = math.radians(120 * i + 30)
        p.tube([(0.45, 0.03, 1.2), (0.45 + math.cos(a) * 0.11, 0.03 + math.sin(a) * 0.11, 0.86)], 0.006, "DarkWood", 5)
    for i in range(4):
        r = 0.026 - i * 0.004
        p.lathe([(r, 0), (r, r * 1.8), (r * 0.4, r * 2.1), (r * 0.6, r * 2.8), (0, r * 3)], (0.18 + i * 0.065, -0.16, 0.858), "Brass", 8)
    p.picture(REGIONS["letter"], 0.16, 0.22, (-0.12, -0.17, 0.862), (-90, 0, 12))
    return p.done()


def vitrine_radium():
    p, w, d = display_case("Vitrine_Radium")
    p.box((w - 0.1, d - 0.12, 0.014), (0, 0, 1.28), "ClearGlass")
    rng = random.Random(7)
    for shelf in (0.858, 1.288):
        for i in range(7):
            x = -0.54 + i * 0.18 + rng.uniform(-0.02, 0.02)
            y, h, r = rng.uniform(-0.1, 0.1), rng.uniform(0.11, 0.2), rng.uniform(0.026, 0.045)
            p.lathe([(r, 0), (r, h * 0.62), (r * 0.42, h * 0.78), (r * 0.42, h)], (x, y, shelf), "Radium" if rng.random() < 0.7 else "GreenGlass", 9)
            p.lathe([(r * 0.5, 0), (r * 0.55, 0.02), (r * 0.4, 0.03)], (x, y, shelf + h), "DarkWood", 7)
            p.picture(REGIONS["typed"], r * 1.1, r * 1.3, (x, y - r - 0.001, shelf + h * 0.3))
    return p.done()


def bench():
    p = Prop("Bench_Corridor")
    w = 2.0
    for i in range(3):
        p.box((w, 0.13, 0.035), (0, -0.16 + i * 0.145, 0.45), "Oak", 0.01)
    p.box((w - 0.16, 0.03, 0.08), (0, -0.2, 0.4), "Oak", 0.008)
    for x in (-w / 2 + 0.09, 0, w / 2 - 0.09):
        turned_leg(p, x, -0.18, 0.43, "Oak", 0.034)
        p.box((0.06, 0.05, 0.92), (x, 0.21, 0.46), "Oak", 0.01, (-4, 0, 0))
        p.box((0.05, 0.36, 0.05), (x, 0.0, 0.14), "Oak", 0.008)
    p.box((w, 0.035, 0.14), (0, 0.235, 0.86), "Oak", 0.014, (-4, 0, 0))
    p.box((w - 0.1, 0.03, 0.05), (0, 0.215, 0.56), "Oak", 0.01, (-4, 0, 0))
    for i in range(15):
        x = -w / 2 + 0.17 + i * (w - 0.34) / 14
        if abs(x) > 0.05:
            p.tube([(x, 0.216, 0.57), (x, 0.236, 0.8)], 0.012, "Oak", 5)
    for x in (-w / 2 + 0.05, w / 2 - 0.05):
        p.box((0.06, 0.42, 0.035), (x, 0.02, 0.66), "Oak", 0.012)
        p.tube([(x, -0.16, 0.46), (x, -0.16, 0.65)], 0.018, "Oak", 6)
    return p.done()


def chair():
    p = Prop("Chair_Wood")
    for x in (-1, 1):
        turned_leg(p, x * 0.19, -0.19, 0.44, r=0.026)
        p.tube([(x * 0.18, 0.24, 0), (x * 0.18, 0.2, 0.3), (x * 0.19, 0.2, 0.5), (x * 0.19, 0.235, 0.78), (x * 0.185, 0.275, 1.0)],
               [0.018, 0.02, 0.022, 0.019, 0.015], "DarkWood", 6)
        p.tube([(x * 0.185, -0.18, 0.2), (x * 0.182, 0.21, 0.2)], 0.011, "DarkWood", 5)
    p.tube([(-0.185, 0.0, 0.2), (0.185, 0.0, 0.2)], 0.011, "DarkWood", 5)
    p.box((0.46, 0.45, 0.05), (0, 0, 0.455), "DarkWood", 0.014)
    p.box((0.41, 0.4, 0.035), (0, -0.005, 0.49), "GreenLeather", 0.016)
    top = [(-0.21, 0.268, 0.97), (-0.12, 0.29, 1.02), (0, 0.296, 1.04), (0.12, 0.29, 1.02), (0.21, 0.268, 0.97)]
    p.tube(top, [0.02, 0.028, 0.032, 0.028, 0.02], "DarkWood", 6)
    p.tube([(-0.19, 0.225, 0.68), (0, 0.24, 0.69), (0.19, 0.225, 0.68)], 0.014, "DarkWood", 5)
    for x in (-0.09, 0, 0.09):
        p.tube([(x, 0.236, 0.69), (x * 1.1, 0.288, 1.0)], 0.011, "DarkWood", 5)
    return p.done()


def professor_desk():
    """1.8 wide, 0.9 deep, 0.8 high. Front (-Y) = the visitor's side; the professor sits behind (+Y), at the drawers."""
    p = Prop("ProfessorDesk")
    for x in (-1, 1):
        panelled(p, (0.48, 0.76, 0.66), (x * 0.6, 0, 0.4), 1, 1)
        p.box((0.52, 0.8, 0.07), (x * 0.6, 0, 0.035), "DarkWood", 0.012)
        drawers(p, x * 0.6, 0.38, 0.09, 0.44, 0.62, 3, 1)
    panelled(p, (0.74, 0.04, 0.5), (0, -0.33, 0.48), 2, 1)
    p.box((1.8, 0.9, 0.045), (0, 0, 0.775), "DarkWood", 0.014)
    p.box((1.5, 0.66, 0.008), (0, 0.02, 0.8), "GreenLeather")
    top = 0.803
    # Typewriter, facing the professor.
    p.box((0.34, 0.32, 0.07), (0.42, 0.12, top + 0.035), "Black", 0.02)
    p.box((0.32, 0.17, 0.12), (0.42, 0.04, top + 0.12), "Black", 0.035)
    p.lathe([(0.026, -0.2), (0.026, 0.2)], (0.42, 0.0, top + 0.2), "Iron", 10, (0, 90, 0))
    for x in (-1, 1):
        p.lathe([(0.032, 0), (0.032, 0.02)], (0.42 + x * 0.21, 0.0, top + 0.2), "Brass", 8, (0, 90, 0))
    p.picture(REGIONS["typed"], 0.2, 0.2, (0.42, 0.012, top + 0.3), (12, 0, 180))
    for r in range(3):
        for c in range(8):
            p.box((0.022, 0.02, 0.014), (0.42 - 0.13 + c * 0.037, 0.16 + r * 0.036, top + 0.088 - r * 0.012), "Cream", 0.005)
    # Papers, books, inkwell, pen, blotter.
    p.box((0.21, 0.3, 0.05), (-0.62, 0.1, top + 0.025), "Paper", 0.002, (0, 0, 7))
    p.picture(REGIONS["letter"], 0.2, 0.29, (-0.62, 0.1, top + 0.052), (-90, 0, 187))
    p.picture(REGIONS["typed"], 0.21, 0.3, (-0.18, 0.2, top + 0.006), (-90, 0, 172))
    p.picture(REGIONS["letter"], 0.21, 0.3, (-0.05, 0.16, top + 0.009), (-90, 0, 195))
    z = top
    for thick, material, rot in ((0.045, "Book_Red", 4), (0.035, "Book_Navy", -9), (0.05, "Book_Green", 14)):
        books(p, -0.66, -0.24, z, thick, material, rot + 90)
        z += thick
    p.lathe([(0.035, 0), (0.035, 0.03), (0.016, 0.045), (0.02, 0.055)], (0.02, -0.12, top), "GreenGlass", 8)
    p.box((0.16, 0.1, 0.014), (0.02, -0.12, top + 0.005), "Brass", 0.003)
    p.tube([(0.05, -0.1, top + 0.03), (0.13, -0.02, top + 0.17)], [0.003, 0.005], "Cream", 5)
    return p.done()


def globe_stand():
    p = Prop("Globe_Stand")
    for i in range(3):
        a = math.radians(90 + 120 * i)
        c, s = math.cos(a), math.sin(a)
        p.tube([(c * 0.27, s * 0.27, 0), (c * 0.23, s * 0.23, 0.12), (c * 0.08, s * 0.08, 0.26), (c * 0.03, s * 0.03, 0.42)],
               [0.022, 0.018, 0.022, 0.026], "DarkWood", 7)
    p.lathe([(0.03, 0.3), (0.045, 0.4), (0.025, 0.46), (0.035, 0.52), (0.02, 0.56)], (0, 0, 0), "DarkWood", 10)
    p.ring(0.31, 0.013, (0, 0, 0.84), "DarkWood", 28, sides=5)
    for i in range(4):
        a = math.radians(45 + 90 * i)
        p.tube([(math.cos(a) * 0.31, math.sin(a) * 0.31, 0.84), (math.cos(a) * 0.2, math.sin(a) * 0.2, 0.6), (0, 0, 0.53)], 0.01, "DarkWood", 5)
    p.ring(0.285, 0.008, (0, 0, 0.84), "Brass", 28, "Y", 5)
    bm = bmesh.new()
    uv = bm.loops.layers.uv.verify()
    x0, y0, w, h = REGIONS["globe"]
    nu, nv, radius = 20, 12, 0.265
    grid = [[bm.verts.new((radius * math.sin(math.pi * j / nv) * math.cos(2 * math.pi * i / nu),
                           radius * math.sin(math.pi * j / nv) * math.sin(2 * math.pi * i / nu), -radius * math.cos(math.pi * j / nv)))
             for j in range(nv + 1)] for i in range(nu + 1)]
    for i in range(nu):
        for j in range(nv):
            corners = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]
            if j == 0:
                corners = [(i, 0), (i + 1, 1), (i, 1)]
            elif j == nv - 1:
                corners = [(i, j), (i + 1, j), (i, nv)]
            face = bm.faces.new([grid[a][b] for a, b in corners])
            for loop, (a, b) in zip(face.loops, corners):
                loop[uv].uv = ((x0 + 1 + (w - 2) * a / nu) / 2048, 1 - (y0 + 1 + (h - 2) * (1 - b / nv)) / 2048)
    p.add(bm, "Atlas", Matrix.Translation((0, 0, 0.84)) @ euler((0, 23, 0)), recalc=False)
    return p.done()


def filing_cabinet():
    p = Prop("FilingCabinet")
    p.box((0.5, 0.58, 1.3), (0, 0.01, 0.72), "Oak", 0.01)
    p.box((0.52, 0.6, 0.08), (0, 0, 0.04), "Oak", 0.012)
    p.box((0.53, 0.62, 0.04), (0, 0, 1.38), "Oak", 0.012)
    for i in range(4):
        z = 0.24 + i * 0.315
        p.box((0.43, 0.02, 0.28), (0, -0.285, z), "Oak", 0.008)
        p.box((0.12, 0.012, 0.05), (0, -0.3, z + 0.06), "Brass", 0.003)
        p.box((0.095, 0.004, 0.032), (0, -0.307, z + 0.06), "Paper")
        p.tube([(-0.06, -0.295, z - 0.03), (-0.05, -0.325, z - 0.05), (0.05, -0.325, z - 0.05), (0.06, -0.295, z - 0.03)], 0.007, "Brass", 5)
    books(p, 0.06, 0.0, 1.4, 0.04, "Book_Brown", 12)
    books(p, 0.05, 0.01, 1.44, 0.05, "Book_Navy", -8)
    return p.done()


def meeting_table():
    p = Prop("MeetingTable_Long")
    p.box((6.0, 1.4, 0.06), (0, 0, 0.77), "DarkWood", 0.02)
    p.box((5.8, 1.2, 0.07), (0, 0, 0.71), "DarkWood", 0.012)
    p.box((5.3, 0.86, 0.008), (0, 0, 0.802), "GreenLeather")
    for x in (-2.2, 0, 2.2):
        for y in (-0.38, 0.38):
            p.lathe([(0.05, 0.08), (0.09, 0.14), (0.05, 0.2), (0.085, 0.38), (0.06, 0.52), (0.09, 0.58), (0.09, 0.68)], (x, y, 0), "DarkWood", 10)
        p.box((0.16, 1.1, 0.09), (x, 0, 0.055), "DarkWood", 0.022)
    p.box((4.4, 0.08, 0.08), (0, 0, 0.16), "DarkWood", 0.015)
    rng = random.Random(3)
    for i in range(8):
        x, y = -2.1 + (i % 4) * 1.4, -0.42 if i < 4 else 0.42
        kind = "typed" if i % 2 else "letter"
        p.picture(REGIONS[kind], 0.21, 0.3, (x + rng.uniform(-0.1, 0.1), y, 0.809 + 0.001 * i), (-90, 0, rng.uniform(-14, 14) + (0 if y < 0 else 180)))
        p.lathe([(0.03, 0), (0.034, 0.1), (0.03, 0.1), (0.026, 0.01)], (x + 0.32, y, 0.803), "ClearGlass", 8)
    p.picture(REGIONS["map"], 1.2, 0.8, (0.35, 0, 0.812), (-90, 0, 6))
    for x in (-1.5, 1.7):                                            # carafe on a tray, folder pile
        p.lathe([(0.13, 0), (0.14, 0.012), (0.13, 0.014)], (x, 0.0, 0.806), "Brass", 14)
        p.lathe([(0.055, 0), (0.07, 0.05), (0.06, 0.13), (0.025, 0.19), (0.032, 0.24)], (x, 0.0, 0.82), "ClearGlass", 12)
    for i, m in enumerate(("Book_Brown", "ConcordatRed", "Book_Brown")):
        p.box((0.24, 0.32, 0.018), (2.35, -0.1, 0.815 + i * 0.019), m, 0.003, (0, 0, i * 9 - 6))
    return p.done()


def bunk_bed():
    """2 m long (X), 1 m deep, 1.8 m high; ladder on the front."""
    p = Prop("BunkBed")
    for x in (-0.97, 0.97):
        for y in (-0.46, 0.46):
            p.tube([(x, y, 0), (x, y, 1.78)], 0.024, "Iron", 8)
            p.lathe([(0.02, 0), (0.036, 0.03), (0, 0.065)], (x, y, 1.78), "Brass", 8)
        for z in (0.75, 1.72):
            p.tube([(x, -0.46, z), (x, 0.46, z)], 0.017, "Iron", 6)
        for y in (-0.23, 0, 0.23):
            p.tube([(x, y, 0.36), (x, y, 0.75)], 0.01, "Iron", 5)
            p.tube([(x, y, 1.26), (x, y, 1.72)], 0.01, "Iron", 5)
    for z, blanket in ((0.36, "Book_Navy"), (1.26, "Book_Green")):
        for y in (-0.46, 0.46):
            p.box((1.94, 0.03, 0.06), (0, y, z), "Iron", 0.006)
        p.box((1.9, 0.88, 0.14), (0, 0, z + 0.09), "Cream", 0.04)
        p.box((1.28, 0.94, 0.07), (0.3, 0, z + 0.15), blanket, 0.028)
        p.box((1.28, 0.02, 0.2), (0.3, -0.468, z + 0.06), blanket, 0.008, (3, 0, 0))
        p.box((0.16, 0.945, 0.076), (-0.38, 0, z + 0.153), "Cream", 0.03)
        p.box((0.34, 0.6, 0.12), (-0.74, 0, z + 0.2), "Paper", 0.05, (0, -8, 0))
    for x in (0.52, 0.82):
        p.tube([(x, -0.5, 0), (x, -0.5, 1.6)], 0.014, "Iron", 6)
    for i in range(5):
        p.tube([(0.52, -0.5, 0.25 + i * 0.28), (0.82, -0.5, 0.25 + i * 0.28)], 0.011, "Iron", 5)
    return p.done()


def wardrobe():
    """1.1 x 2 x 0.6. The right-hand door (+X) stands open; AXIOM's cloak (PROP_WardrobeCloak) hangs inside."""
    p = Prop("Wardrobe")
    w, d, h = 1.1, 0.56, 1.86
    p.box((w, d + 0.04, 0.1), (0, 0, 0.05), "DarkWood", 0.014)
    p.box((w + 0.04, d + 0.06, 0.06), (0, 0, h + 0.03), "DarkWood", 0.018)
    p.box((w - 0.08, d - 0.04, 0.07), (0, 0.0, h + 0.09), "DarkWood", 0.02)
    p.box((w, 0.02, h - 0.1), (0, d / 2 - 0.01, h / 2 + 0.05), "DarkWood")
    for x in (-w / 2 + 0.015, w / 2 - 0.015):
        p.box((0.03, d, h - 0.1), (x, 0, h / 2 + 0.05), "DarkWood", 0.005)
    p.box((w - 0.06, d - 0.02, 0.02), (0, 0, 0.11), "DarkWood")
    p.tube([(-w / 2, 0.02, 1.68), (w / 2, 0.02, 1.68)], 0.012, "Brass", 6)
    # Left door closed, with two raised panels; right door swung open 105 degrees about its outer edge.
    door = (w / 2 - 0.012, 0.025, h - 0.14)

    def leaf(matrix):
        start = len(p.parts)
        p.box(door, (door[0] / 2, -0.0125, door[2] / 2), "DarkWood", 0.005)
        for z, ph in ((0.42, 0.66), (1.24, 0.82)):
            p.box((door[0] - 0.14, 0.02, ph), (door[0] / 2, -0.03, z), "DarkWood", 0.008)
        p.lathe([(0.008, 0), (0.02, 0.014), (0.02, 0.022), (0, 0.032)], (door[0] - 0.045, -0.025, 0.86), "Brass", 8, (90, 0, 0))
        for obj in p.parts[start:]:
            obj.data.transform(matrix)
            if matrix.determinant() < 0:
                obj.data.flip_normals()

    leaf(Matrix.Translation((-w / 2 + 0.006, -d / 2, 0.12)))
    leaf(Matrix.Translation((w / 2 - 0.006, -d / 2, 0.12)) @ Matrix.Rotation(math.radians(105), 4, "Z") @ Matrix.Diagonal((-1, 1, 1, 1)))
    p.box((0.2, 0.3, 0.1), (0.24, 0.0, 0.17), "Book_Brown", 0.02)     # shoe box
    return p.done()


def wardrobe_cloak():
    """AXIOM's cloak on a hanger, in the open half of PROP_Wardrobe (same origin). Hidden once worn. Unity hangs the mask on it (MaskProp)."""
    p = Prop("WardrobeCloak")
    cx = 0.26
    p.tube([(cx, 0.02, 1.7), (cx, 0.02, 1.62), (cx, 0.02, 1.58)], 0.006, "Brass", 5)
    p.tube([(cx - 0.2, 0.02, 1.5), (cx, 0.02, 1.58), (cx + 0.2, 0.02, 1.5)], 0.013, "DarkWood", 6)
    bm = bmesh.new()
    n, rows = 40, 7
    rings = []
    for j in range(rows + 1):
        t = j / rows
        ring = []
        for i in range(n):
            a = 2 * math.pi * i / n
            fold = 1 + (0.03 + 0.13 * t) * math.sin(a * 9 + 0.5)
            rx, ry = (0.07 + 0.15 * min(1, t * 2.6)) * fold, (0.05 + 0.1 * min(1, t * 1.6)) * fold
            ring.append(bm.verts.new((cx + math.cos(a) * rx, 0.02 + math.sin(a) * ry, 1.57 - 1.26 * t - (0.05 * math.cos(a) ** 2 if j == 1 else 0))))
        rings.append(ring)
    for a, b in zip(rings, rings[1:]):
        for i in range(n):
            bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
    bm.faces.new(rings[0])
    bm.faces.new(rings[-1])
    p.add(bm, "Black")
    p.lathe([(0.07, 0), (0.1, 0.07), (0.09, 0.075)], (cx, 0.02, 1.52), "ConcordatRed", 14, (0, 0, 0), (1, 0.7, 1))
    return p.done()


def lens():
    """Lenz's lens on its little foot, for the opening film: a brass ring of 9 cm with a thick glass. Origin = under the foot."""
    p = Prop("Lens")
    c = (0, 0, 0.082)
    p.ring(0.046, 0.0048, c, "Brass", 40, "Y", 8)
    p.lathe([(0.0, -0.011), (0.018, -0.0095), (0.034, -0.005), (0.044, 0.0), (0.034, 0.005), (0.018, 0.0095), (0.0, 0.011)], c, "LampGlass", 40, (90, 0, 0))
    p.tube([(0, 0, 0.034), (0, 0, 0.008)], 0.004, "Brass", 8)
    p.lathe([(0.0, 0), (0.03, 0), (0.031, 0.004), (0.014, 0.01), (0.005, 0.014)], (0, 0, 0), "Brass", 28)
    return p.done()


def trunk():
    p = Prop("Trunk")
    w, d, h = 0.8, 0.5, 0.32
    p.box((w, d, h), (0, 0, h / 2 + 0.02), "Book_Brown", 0.014)
    lid = [(-d / 2, 0)] + [(-d / 2 * math.cos(math.pi * i / 8), 0.14 * math.sin(math.pi * i / 8) + 0.03) for i in range(9)] + [(d / 2, 0)]
    bm = bmesh.new()
    a = [bm.verts.new((-w / 2, y, h + 0.03 + z)) for y, z in lid]
    b = [bm.verts.new((w / 2, y, h + 0.03 + z)) for y, z in lid]
    bm.faces.new(a)
    bm.faces.new(b[::-1])
    for i in range(len(lid)):
        j = (i + 1) % len(lid)
        bm.faces.new((a[i], a[j], b[j], b[i]))
    p.add(bm, "Book_Brown")
    for x in (-0.24, 0.24):
        strap = [(x, -d / 2 - 0.008, 0.02), (x, -d / 2 - 0.008, h + 0.05)] + \
                [(x, -(d / 2 + 0.008) * math.cos(math.pi * i / 8), h + 0.065 + 0.145 * math.sin(math.pi * i / 8)) for i in range(1, 8)] + \
                [(x, d / 2 + 0.008, h + 0.05), (x, d / 2 + 0.008, 0.02)]
        for (p0, p1) in zip(strap, strap[1:]):
            v = Vector(p1) - Vector(p0)
            mid = (Vector(p0) + Vector(p1)) / 2
            p.box((0.05, v.length + 0.004, 0.012), mid, "DarkWood", 0.003, (math.degrees(math.atan2(v.z, v.y)), 0, 0))
        p.box((0.065, 0.016, 0.05), (x, -d / 2 - 0.016, h - 0.04), "Brass", 0.005)
    for x in (-1, 1):
        for y in (-1, 1):
            p.box((0.05, 0.05, 0.06), (x * (w / 2 - 0.018), y * (d / 2 - 0.018), 0.045), "Brass", 0.01)
        p.tube([(x * (w / 2 + 0.01), -0.07, 0.22), (x * (w / 2 + 0.035), -0.05, 0.18), (x * (w / 2 + 0.035), 0.05, 0.18), (x * (w / 2 + 0.01), 0.07, 0.22)], 0.012, "DarkWood", 5)
    p.box((0.09, 0.016, 0.09), (0, -d / 2 - 0.01, h + 0.01), "Brass", 0.006)
    return p.done()


def carpet_runner():
    """2 m wide (X), 4 m long (Y), flat on the floor. The pattern joins the next runner."""
    p = Prop("Carpet_Runner")
    p.picture(REGIONS["carpet"], 2.0, 4.0, (0, 0, 0.012), (-90, 0, 0))
    return p.done()


def loose_papers():
    p = Prop("LoosePapers")
    rng = random.Random(12)
    for i in range(11):
        kind = "typed" if i % 3 else "letter"
        p.picture(REGIONS[kind], 0.21, 0.3, (rng.uniform(-0.8, 0.8), rng.uniform(-0.6, 0.6), 0.008 + i * 0.0015), (-90, 0, rng.uniform(0, 360)))
    return p.done()


def canvas(name, height, half=(0.62, 1.12), step=0.04):
    """A sheet of heavy canvas (P3) as a height field: height(x, y) in metres. The long side runs along Y."""
    p = Prop(name)
    nx, ny = int(2 * half[0] / step), int(2 * half[1] / step)
    bm = bmesh.new()
    grid = []
    for i in range(nx + 1):
        row = []
        for j in range(ny + 1):
            x, y = half[0] * (2 * i / nx - 1), half[1] * (2 * j / ny - 1)
            wx, wy = x * (1 + 0.035 * math.sin(3.1 * y + 0.7)), y * (1 + 0.025 * math.sin(4.3 * x + 1.9))
            row.append(bm.verts.new((wx, wy, height(i, j, nx, ny, x, y))))
        grid.append(row)
    for i in range(nx):
        for j in range(ny):
            bm.faces.new((grid[i][j], grid[i + 1][j], grid[i + 1][j + 1], grid[i][j + 1]))
    p.add(bm, "Canvas", recalc=False)
    return p


def folds(x, y, seed):
    """Creases of an old sheet: a few straight ridges in different directions."""
    rnd = random.Random(seed)
    z = 0.0
    for _ in range(9):
        a, at, width, high = rnd.uniform(0, math.pi), rnd.uniform(-0.8, 0.8), rnd.uniform(0.03, 0.07), rnd.uniform(0.012, 0.035)
        d = x * math.cos(a) + y * math.sin(a) - at + 0.03 * math.sin(5 * (y * math.cos(a) - x * math.sin(a)))
        z += high * math.exp(-(d / width) ** 2)
    return z


def canvas_flat():
    """The free sheet: flat on the floor, creased, one corner turned over."""
    def height(i, j, nx, ny, x, y):
        corner = max(0.0, (x - 0.25) + (y - 0.75))
        return 0.012 + folds(x, y, 3) + 0.16 * min(1.0, corner / 0.45) * math.sin(math.pi * min(1.0, corner / 0.75))
    return canvas("Canvas_Flat", height).done(60)


def canvas_covered():
    """The sheet over a man on his back: it hangs like a membrane from head, chest, arms, knees and boots."""
    half, step = (0.62, 1.12), 0.04
    nx, ny = int(2 * half[0] / step), int(2 * half[1] / step)
    lumps = [(0, 0.80, 0.11, 0.12, 0.25), (0, 0.42, 0.21, 0.25, 0.27), (0, 0.05, 0.19, 0.24, 0.24), (0.33, 0.25, 0.07, 0.3, 0.13),
             (-0.31, 0.3, 0.07, 0.26, 0.13), (0.12, -0.35, 0.09, 0.3, 0.18), (-0.12, -0.35, 0.09, 0.3, 0.18),
             (0.13, -0.86, 0.06, 0.1, 0.24), (-0.14, -0.84, 0.06, 0.1, 0.23)]  # x, y, half width, half length, height
    def body(x, y):
        return max(h * math.sqrt(max(0.0, 1 - min(1.0, ((x - cx) / (1.25 * w)) ** 2 + ((y - cy) / (1.25 * l)) ** 2)))
                   for cx, cy, w, l, h in lumps)
    solid = [[body(half[0] * (2 * i / nx - 1), half[1] * (2 * j / ny - 1)) for j in range(ny + 1)] for i in range(nx + 1)]
    z = [row[:] for row in solid]
    for _ in range(260):
        z = [[solid[i][j] if i in (0, nx) or j in (0, ny) else
              max(solid[i][j], 0.25 * (z[i - 1][j] + z[i + 1][j] + z[i][j - 1] + z[i][j + 1]) - 0.0022) for j in range(ny + 1)] for i in range(nx + 1)]
    def height(i, j, nx, ny, x, y):
        edge = max(abs(x) / half[0], abs(y) / half[1])
        return 0.012 + max(0.0, z[i][j]) + folds(x, y, 8) * (0.6 if edge > 0.7 else 0.35)
    return canvas("Canvas_Covered", height, half, step).done(60)


def hand_lantern():
    """The guards' gas lantern (R5). Origin = the grip in the hand; it hangs 0.42 m below, the light is 0.3 m down."""
    p = Prop("HandLantern")
    p.tube([(-0.075, 0, -0.17), (-0.08, 0, -0.08), (-0.045, 0, -0.012), (0.045, 0, -0.012), (0.08, 0, -0.08), (0.075, 0, -0.17)], 0.005, "Iron", 5)
    p.lathe([(0.012, -0.05), (0.013, 0.05)], (0, 0, -0.012), "DarkWood", 8, (0, 90, 0))
    p.lathe([(0.012, 0), (0.05, -0.02), (0.075, -0.045), (0.08, -0.065), (0.06, -0.066)], (0, 0, -0.14), "Iron", 10)
    p.lathe([(0.052, 0), (0.062, 0.07), (0.052, 0.14)], (0, 0, -0.35), "LampGlass", 10)
    for i in range(4):
        a = math.radians(45 + 90 * i)
        p.tube([(math.cos(a) * 0.07, math.sin(a) * 0.07, -0.205), (math.cos(a) * 0.07, math.sin(a) * 0.07, -0.36)], 0.004, "Iron", 4)
    p.lathe([(0.0, 0), (0.078, 0), (0.078, 0.04), (0.055, 0.055)], (0, 0, -0.405), "Brass", 10)
    return p.done()


MODULES = [hand_lantern, wall_gas_lamp, chandelier, chandelier_rod, street_gas_lamp, torch_stand, notice_board, banner, wall_map, chalkboard,
           blackboard, flagpole_concordat, flagpole_academy,
           radiator, fireplace, bust_plinth, display_case_instruments, vitrine_radium, bench, chair, professor_desk,
           globe_stand, filing_cabinet, meeting_table, bunk_bed, wardrobe, wardrobe_cloak, lens, trunk, carpet_runner,
           loose_papers] + [(lambda i=i: portrait(i)) for i in range(8)]


def table_radio():
    """The radio of the closing film (P5): a round-topped wooden set, cloth behind a fretwork, a lit dial, three knobs."""
    p = Prop("TableRadio")
    w, d, h = 0.36, 0.22, 0.46

    def arch(width, height, depth, y, z, material, segs=14):
        """A plate with a half round top, standing at height z, its front at y."""
        r = width / 2
        rim = [(-r, 0), (r, 0)] + [(r * math.cos(math.pi * i / segs), height - r + r * math.sin(math.pi * i / segs)) for i in range(segs + 1)]
        bm = bmesh.new()
        front = [bm.verts.new((x, y, z + up)) for x, up in rim]
        back = [bm.verts.new((x, y + depth, z + up)) for x, up in rim]
        bm.faces.new(front)
        bm.faces.new(back[::-1])
        for i in range(len(rim)):
            j = (i + 1) % len(rim)
            bm.faces.new((front[i], front[j], back[j], back[i]))
        p.add(bm, material)

    arch(w, h - 0.02, d, -d / 2, 0.02, "DarkWood")
    arch(w - 0.05, h - 0.07, 0.006, -d / 2 - 0.005, 0.045, "Oak")
    p.box((w + 0.03, d + 0.03, 0.028), (0, 0, 0.014), "DarkWood", 0.008)
    # Loudspeaker: cloth and four curved bars in front of it.
    arch(0.23, 0.2, 0.004, -d / 2 - 0.008, 0.2, "Burlap")
    for x in (-0.07, -0.024, 0.024, 0.07):
        top = 0.285 + math.sqrt(max(0.0, 0.115 ** 2 - x * x))
        p.box((0.011, 0.014, top - 0.2), (x, -d / 2 - 0.012, (top + 0.2) / 2), "DarkWood", 0.003)
    p.box((0.24, 0.014, 0.012), (0, -d / 2 - 0.012, 0.2), "DarkWood", 0.003)
    # Dial: a lit half moon of glass in a brass ring, a needle.
    p.lathe([(0.0, 0), (0.044, 0), (0.044, 0.006), (0.0, 0.009)], (0, -d / 2 - 0.008, 0.138), "LampGlass", 20, (90, 0, 0))
    p.tube([(0.048 * math.cos(math.pi * i / 12), -d / 2 - 0.012, 0.138 + 0.048 * math.sin(math.pi * i / 12)) for i in range(24)], 0.0055, "Brass", 6, closed=True)
    p.box((0.003, 0.002, 0.04), (0.009, -d / 2 - 0.0185, 0.15), "Black", 0, (0, 26, 0))
    for i in range(7):
        a = math.radians(-60 + 20 * i)
        p.box((0.002, 0.002, 0.008), (0.036 * math.sin(a), -d / 2 - 0.0165, 0.138 + 0.036 * math.cos(a)), "Black", 0, (0, math.degrees(a), 0))
    for x in (-0.1, 0, 0.1):
        p.lathe([(0.017, 0), (0.017, 0.016), (0.013, 0.02), (0.0, 0.021)], (x, -d / 2 - 0.008, 0.069), "Black", 12, (90, 0, 0))
        p.lathe([(0.021, 0), (0.021, 0.003)], (x, -d / 2 - 0.007, 0.069), "Brass", 12, (90, 0, 0))
    return p.done()


MODULES += [canvas_flat, canvas_covered, table_radio]


def build_props(out_dir=OUT_DIR, only=None):
    """Builds every prop in the scene AXIOM_InteriorProps, exports it, then lays them out in rows for a look."""
    scene = bpy.data.scenes.get("AXIOM_InteriorProps") or bpy.data.scenes.new("AXIOM_InteriorProps")
    bpy.context.window.scene = scene
    for obj in list(scene.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    os.makedirs(out_dir, exist_ok=True)
    result, x, y, row = [], 0.0, 0.0, 0.0
    for make in MODULES:
        if only and make.__name__ not in only:
            continue
        obj = make()
        _kit["export"](obj, out_dir)
        size = obj.dimensions
        obj.location = (x + size.x / 2, y, 0)
        x += size.x + 0.7
        row = max(row, size.y)
        if x > 13:
            x, y, row = 0.0, y + max(2.6, row + 1.2), 0.0
        result.append((obj.name, sum(len(f.vertices) - 2 for f in obj.data.polygons), tuple(round(s, 2) for s in size)))
    return result
