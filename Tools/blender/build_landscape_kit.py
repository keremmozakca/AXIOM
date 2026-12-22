"""AXIOM landscape and city kit (REDESIGN_PLAN §5.4, §5.5, phase R4), generated in Blender.

Run inside Blender with __file__ set to this path, then call build_landscape(). It reuses the part collector of
build_interior_props.py (class Prop). 1 unit = 1 m, Z up, origin = on the ground in the middle; houses face -Y.
Exports to Assets/_Project/Art/Models/Landscape. Material slots (LandscapeKitBuilder.cs maps them):
  Bark, Foliage (leaf cards, alpha cut), FarTree (plain dark green), Rock,
  Brick, Stone, Plaster, Roof, Copper, Metal, Wood (the architecture kit's), WindowLit, WindowDark, StreetLamp

  Forest: Tree_Pine_A/B, Tree_Oak_A/B, Tree_Dead, Bush, Grass_Tuft, Rock_A/B/C near the walls; Tree_Far_Pine and
          Tree_Far_Oak (about 60 triangles) fill the slope behind them.
  City  : CityBlock_A/B/C, a terrace of four houses each (row houses, bay-window houses, a corner tower) with 4 m of
          foundation for the slope, and a simple _Far version of each; Church, Factory, SkyBeam (searchlight cone).
"""
import math
import os
import random

import bmesh
import bpy
from mathutils import Matrix, Vector

_HERE = os.path.dirname(os.path.abspath(__file__))
_ROOT = os.path.dirname(os.path.dirname(_HERE))
OUT_DIR = os.path.join(_ROOT, "Assets", "_Project", "Art", "Models", "Landscape")
_props = {"__file__": os.path.join(_HERE, "build_interior_props.py"), "__name__": "axiom_props"}
exec(open(_props["__file__"], encoding="utf-8").read(), _props)
Prop, euler, _kit = _props["Prop"], _props["euler"], _props["_kit"]
FOLIAGE = os.path.join(_ROOT, "Assets", "_Project", "Art", "Textures", "Landscape", "foliage_atlas.png")
CELLS = {"pine": (0, 0), "oak": (1, 0), "bush": (0, 1), "grass": (1, 1)}      # cells of the 2 x 2 atlas, from the top left
TILE = 2.0
FAR = False                             # set while a distant city block is built

COLOURS = {"Bark": (0.16, 0.11, 0.07), "FarTree": (0.05, 0.09, 0.05), "Rock": (0.35, 0.34, 0.33), "Brick": (0.32, 0.12, 0.08),
           "Stone": (0.5, 0.47, 0.42), "Plaster": (0.7, 0.66, 0.58), "Roof": (0.1, 0.11, 0.13), "Copper": (0.2, 0.42, 0.36),
           "Metal": (0.08, 0.08, 0.09), "Wood": (0.2, 0.12, 0.07), "WindowLit": (1.0, 0.7, 0.3), "WindowDark": (0.03, 0.04, 0.07),
           "StreetLamp": (1.0, 0.8, 0.45), "Beam": (0.8, 0.85, 1.0)}


def land_mat(name):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    tree = m.node_tree
    bsdf = next(n for n in tree.nodes if n.type == "BSDF_PRINCIPLED")
    if name == "Foliage":
        if not any(n.type == "TEX_IMAGE" for n in tree.nodes):
            tex = tree.nodes.new("ShaderNodeTexImage")
            tex.image = bpy.data.images.load(FOLIAGE, check_existing=True)
            tree.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
            tree.links.new(tex.outputs["Alpha"], bsdf.inputs["Alpha"])
    else:
        c = COLOURS[name]
        m.diffuse_color = (*c, 1)
        bsdf.inputs["Base Color"].default_value = (*c, 1)
    return m


_props["mat"] = land_mat                 # Prop.add looks its material up here


class Piece(Prop):
    """A Prop named without the PROP_ prefix, with leaf cards and box-projected UVs for the tiled materials."""

    def __init__(self, name):
        super().__init__(name)
        self.name = name
        self.cards = []                  # (corners, uv, normal) of every leaf card quad

    def card(self, cell, base, along, side, width, length, normal, bend=0.0):
        """A leaf card growing from `base` in direction `along`, `width` across `side`; two quads so it can droop."""
        cx, cy = CELLS[cell]
        along, side = along.normalized(), side.normalized()
        droop = Vector((0, 0, -bend * length))
        rows = [base, base + along * length * 0.55 + droop * 0.3, base + along * length + droop]
        for k in range(2):
            v0, v1 = (0.0, 0.55, 1.0)[k], (0.0, 0.55, 1.0)[k + 1]
            corners = [rows[k] - side * width / 2, rows[k] + side * width / 2, rows[k + 1] + side * width / 2, rows[k + 1] - side * width / 2]
            uv = [((cx + u) / 2, 1 - (cy + 1 - v) / 2) for u, v in ((0.01, v0 * 0.98 + 0.01), (0.99, v0 * 0.98 + 0.01), (0.99, v1 * 0.98 + 0.01), (0.01, v1 * 0.98 + 0.01))]
            self.cards.append((corners, uv, normal.normalized()))

    def done(self, sharp=40):
        normals = None
        if self.cards:
            bm = bmesh.new()
            layer = bm.loops.layers.uv.verify()
            for corners, uv, _ in self.cards:
                face = bm.faces.new([bm.verts.new(c) for c in corners])
                for loop, t in zip(face.loops, uv):
                    loop[layer].uv = t
            self.add(bm, "Foliage", recalc=False)
            self.parts.insert(0, self.parts.pop())        # first part: its loops come first after the join
            normals = [n for _, _, n in self.cards for _ in range(4)]
        for part in self.parts:
            if part.data.materials[0].name != "Foliage":
                box_uv(part)
        obj = _kit["join"](self.name, self.parts)
        for poly in obj.data.polygons:
            poly.use_smooth = True
        obj.data.set_sharp_from_angle(angle=math.radians(sharp))
        if normals:                      # leaves are lit as a round crown, not as flat cards
            all_normals = [Vector(n.vector) for n in obj.data.corner_normals]
            all_normals[:len(normals)] = normals
            obj.data.normals_split_custom_set([tuple(n) for n in all_normals])
        return obj


def box_uv(obj):
    """Box projection in object space, TILE metres per repeat (the architecture kit's convention)."""
    me = obj.data
    uv = me.uv_layers.active or me.uv_layers.new(name="UVMap")
    for poly in me.polygons:
        n = poly.normal
        ax = max(range(3), key=lambda k: abs(n[k]))
        for li in poly.loop_indices:
            co = me.vertices[me.loops[li].vertex_index].co
            u, v = ((co.y, co.z), (co.x, co.z), (co.x, co.y))[ax]
            uv.data[li].uv = (u / TILE, v / TILE)


# ---------- forest ----------

def pine(name, seed, height):
    p, rng = Piece(name), random.Random(seed)
    lean = Vector((rng.uniform(-0.3, 0.3), rng.uniform(-0.3, 0.3), 0))
    top = Vector((0, 0, height)) + lean
    p.tube([(0, 0, -0.6), lean * 0.4 + Vector((0, 0, height * 0.45)), top], [0.26, 0.15, 0.02], "Bark", 7)
    whorls = int(height * 1.05)
    for i in range(whorls):
        t = i / (whorls - 1)
        z = height * (0.16 + 0.82 * t)
        reach = (1 - t) ** 0.8 * height * 0.24 + 0.45
        count = 7 if t < 0.55 else 5
        for k in range(count):
            a = 2 * math.pi * k / count + i * 0.9 + rng.uniform(-0.2, 0.2)
            out = Vector((math.cos(a), math.sin(a), 0))
            along = out + Vector((0, 0, 0.12 + 0.5 * t))
            base = Vector((0, 0, z)) + lean * t
            p.card("pine", base, along, out.cross(Vector((0, 0, 1))), reach * 1.05, reach * rng.uniform(0.9, 1.1), out + Vector((0, 0, 0.55)), 0.3 * (1 - t))
    return p.done()


def limb(p, rng, start, direction, length, radius, depth, tips):
    """A crooked limb that forks; collects its ends in `tips`."""
    pts, d = [Vector(start)], Vector(direction).normalized()
    for _ in range(3):
        d = (d + Vector((rng.uniform(-0.28, 0.28), rng.uniform(-0.28, 0.28), rng.uniform(-0.05, 0.22)))).normalized()
        pts.append(pts[-1] + d * length / 3)
    p.tube(pts, [radius, radius * 0.8, radius * 0.6, radius * 0.4], "Bark", 6 if depth > 1 else 4)
    tips.append((pts[-1], d))
    if depth > 0:
        for i in range(2 if depth == 1 else 3):
            q = pts[2 if i else 3]
            a = rng.uniform(0, 6.28)
            limb(p, rng, q, d + Vector((math.cos(a), math.sin(a), 0.25)) * 0.9, length * 0.66, radius * 0.45, depth - 1, tips)


def oak(name, seed, height):
    p, rng, tips = Piece(name), random.Random(seed), []
    p.tube([(0, 0, -0.6), (0.05, 0.02, 0.5), (0.12, -0.08, height * 0.28)], [0.55, 0.38, 0.32], "Bark", 9)
    for k in range(5):
        a = 2 * math.pi * k / 5 + rng.uniform(-0.3, 0.3)
        limb(p, rng, (0.12, -0.08, height * 0.26), (math.cos(a), math.sin(a), 0.9), height * 0.34, 0.17, 1, tips)
    centre, radii = Vector((0.1, 0, height * 0.63)), Vector((height * 0.36, height * 0.36, height * 0.33))
    for i in range(74):                                                # leaf cards over the crown, golden-angle spread
        z = 1 - 2 * (i + 0.5) / 74
        a, r = i * 2.39996, math.sqrt(1 - z * z)
        n = Vector((math.cos(a) * r, math.sin(a) * r, z))
        if n.z < -0.62:
            continue
        depth = rng.uniform(0.62, 1.0)
        at = centre + Vector((n.x * radii.x, n.y * radii.y, n.z * radii.z)) * depth
        spin = Matrix.Rotation(rng.uniform(0, 6.28), 3, n)
        side = spin @ n.orthogonal().normalized()
        along = (n.cross(side) + n * rng.uniform(-0.2, 0.7)).normalized()
        size = height * rng.uniform(0.2, 0.27)
        p.card("oak", at - along * size / 2, along, side, size, size, n + Vector((0, 0, 0.3)), 0.1)
    return p.done()


def dead_tree():
    p, rng, tips = Piece("Tree_Dead"), random.Random(5), []
    p.tube([(0, 0, -0.6), (0.1, 0.05, 1.6), (-0.1, 0.1, 3.4)], [0.36, 0.24, 0.17], "Bark", 8)
    for k in range(4):
        a = 1.6 * k + 0.4
        limb(p, rng, (-0.1, 0.1, 2.4 + k * 0.32), (math.cos(a), math.sin(a), 0.9), 3.2, 0.12, 2 if k % 2 else 1, tips)
    return p.done()


def bush():
    p, rng = Piece("Bush"), random.Random(8)
    for i in range(16):
        a = i * 2.4
        n = Vector((math.cos(a), math.sin(a), rng.uniform(0.3, 1.3))).normalized()
        side = Vector((-math.sin(a), math.cos(a), rng.uniform(-0.3, 0.3)))
        base = Vector((math.cos(a) * 0.35, math.sin(a) * 0.35, -0.1 + 0.25 * (i % 3)))
        p.card("bush", base, n + Vector((0, 0, 0.35)), side, 1.1, 1.15, n, 0.08)
    return p.done()


def grass_tuft():
    p = Piece("Grass_Tuft")
    for k in range(3):
        a = math.pi * k / 3
        p.card("grass", Vector((0, 0, -0.06)), Vector((0.05, 0, 1)), Vector((math.cos(a), math.sin(a), 0)), 1.0, 0.75, Vector((0, 0, 1)), 0.0)
    return p.done()


def rock(name, seed, size):
    p, rng = Piece(name), random.Random(seed)
    bm = bmesh.new()
    bmesh.ops.create_icosphere(bm, subdivisions=3, radius=1.0)
    planes = [(Vector((rng.gauss(0, 1), rng.gauss(0, 1), rng.gauss(0, 0.8))).normalized(), rng.uniform(0.6, 0.9)) for _ in range(11)]
    for v in bm.verts:
        for n, d in planes:                                            # flat broken faces
            over = v.co.dot(n) - d
            if over > 0:
                v.co -= n * over * 0.94
        v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2] + size[2] * 0.35)) * (1 + rng.uniform(-0.02, 0.02))
    p.add(bm, "Rock")
    return p.done(28)


def far_pine():
    p = Piece("Tree_Far_Pine")
    p.lathe([(0.22, -0.8), (0.18, 2.2)], (0, 0, 0), "Bark", 5)
    for z, r, h in ((1.6, 2.6, 5.0), (4.6, 2.0, 4.6), (7.8, 1.35, 4.6)):
        p.lathe([(r, z), (0, z + h)], (0, 0, 0), "FarTree", 7, (0, 0, z * 31))
    return p.done(20)


def far_oak():
    p, rng = Piece("Tree_Far_Oak"), random.Random(3)
    p.lathe([(0.4, -0.8), (0.28, 3.6)], (0, 0, 0), "Bark", 5)
    for centre, r in (((0, 0, 6.2), 3.2), ((1.7, 0.6, 5.2), 2.2), ((-1.5, -0.9, 5.4), 2.4)):
        bm = bmesh.new()
        bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r)
        for v in bm.verts:
            v.co *= rng.uniform(0.84, 1.1)
        p.add(bm, "FarTree", Matrix.Translation(centre))
    return p.done(20)


# ---------- city ----------

def window(p, rng, x, y, z, w, h, lit=0.42, frame="Stone", side=0):
    """A window on a front wall (y = the wall face, looking to -Y) or a side wall (side = +-1, y = position along it)."""
    material = "WindowLit" if rng.random() < lit else "WindowDark"
    if FAR:                                                            # only the pane: frames are not visible that far away
        flat = (x, y - 0.06, z) if side == 0 else (x + side * 0.06, y, z)
        p.box((w + 0.1, 0.06, h + 0.1) if side == 0 else (0.06, w + 0.1, h + 0.1), flat, material)
        return
    if side == 0:
        p.box((w + 0.24, 0.16, h + 0.24), (x, y, z), frame)
        p.box((w, 0.06, h), (x, y - 0.075, z), material)
        p.box((0.07, 0.08, h), (x, y - 0.1, z), frame)
        p.box((w + 0.45, 0.32, 0.12), (x, y - 0.05, z - h / 2 - 0.16), frame)
    else:
        p.box((0.12, w + 0.2, h + 0.2), (x, y, z), frame)
        p.box((0.06, w, h), (x + side * 0.06, y, z), material)


def chimney(p, x, y, z, h=1.8):
    p.box((1.0, 0.6, h), (x, y, z + h / 2), "Brick")
    if FAR:
        return
    p.box((1.15, 0.75, 0.16), (x, y, z + h), "Stone")
    for dx in (-0.28, 0.0, 0.28):
        p.lathe([(0.1, 0), (0.08, 0.5)], (x + dx, y, z + h + 0.05), "Brick", 6)


def row_house(p, rng, x, wall, floors=4, w=8.0, d=10.0):
    """Row house: rusticated ground floor, sash windows, cornice, mansard roof with dormers."""
    f = 3.2
    top = f * floors
    p.box((w, d, top + 4), (x, 0, top / 2 - 2), wall)
    p.box((w + 0.04, d + 0.1, f), (x, 0, f / 2), "Stone")
    p.box((w + 0.1, d + 0.7, 0.35), (x, 0, top), "Stone")
    p.box((w, d + 0.3, 0.18), (x, 0, f), "Stone")
    door = rng.choice((-1, 1)) * 2.5
    p.box((1.3, 0.3, 2.5), (x + door, -d / 2, 1.25), "Wood")
    window(p, rng, x + door, -d / 2 - 0.12, 2.75, 1.1, 0.45, 0.8)
    for col in (-2.5, 0.0, 2.5):
        if abs(col - door) > 0.1:
            window(p, rng, x + col, -d / 2 - 0.05, 1.6, 1.3, 1.7)
        for k in range(1, floors):
            window(p, rng, x + col, -d / 2, f * k + 1.75, 1.15, 1.8)
    # Mansard: steep lower slope, flat top, two dormers.
    bm = bmesh.new()
    lower = [(x - w / 2, -d / 2 - 0.1, top), (x + w / 2, -d / 2 - 0.1, top), (x + w / 2, d / 2 + 0.1, top), (x - w / 2, d / 2 + 0.1, top)]
    upper = [(x - w / 2, -d / 2 + 1.3, top + 2.8), (x + w / 2, -d / 2 + 1.3, top + 2.8), (x + w / 2, d / 2 - 1.3, top + 2.8), (x - w / 2, d / 2 - 1.3, top + 2.8)]
    a, b = [bm.verts.new(v) for v in lower], [bm.verts.new(v) for v in upper]
    bm.faces.new(b)
    bm.faces.new(a[::-1])
    for i in range(4):
        bm.faces.new((a[i], a[(i + 1) % 4], b[(i + 1) % 4], b[i]))
    p.add(bm, "Roof")
    for col in (-1.9, 1.9):
        p.box((1.5, 1.5, 1.8), (x + col, -d / 2 + 1.0, top + 1.15), "Stone")
        window(p, rng, x + col, -d / 2 + 0.2, top + 1.15, 0.85, 1.15)
        p.prism([(x + col - 0.95, top + 2.05), (x + col + 0.95, top + 2.05), (x + col, top + 2.75)], -d / 2 + 0.1, -d / 2 + 1.9, "Roof")
    chimney(p, x + w / 2 - 0.7, 1.5, top + 2.4)


def bay_house(p, rng, x, wall, floors=4, w=8.0, d=10.0):
    """House with a two-window bay and a steep gable to the street."""
    f = 3.2
    top = f * floors
    p.box((w, d, top + 4), (x, 0, top / 2 - 2), wall)
    for k in range(1, floors + 1):
        p.box((w + 0.06, d + 0.24, 0.16), (x, 0, f * k), "Stone")
    bx = x - 1.7
    p.box((3.2, 1.3, f * (floors - 1) + 0.6), (bx, -d / 2 - 0.5, f + (f * (floors - 1)) / 2 - 0.3), "Stone")
    for k in range(1, floors):
        z = f * k + 1.7
        for dx in (-0.75, 0.75):
            window(p, rng, bx + dx, -d / 2 - 1.15, z, 1.0, 1.9)
        window(p, rng, x + 2.3, -d / 2, z, 1.2, 1.8)
    window(p, rng, bx, -d / 2, 1.6, 2.2, 1.8, 0.6)
    p.box((1.4, 0.3, 2.5), (x + 2.3, -d / 2, 1.25), "Wood")
    gable = [(x - w / 2 - 0.2, top), (x + w / 2 + 0.2, top), (x, top + 5.0)]
    p.prism(gable, -d / 2 - 0.25, d / 2 + 0.25, "Roof")
    p.prism([(x - w / 2 + 0.5, top + 0.02), (x + w / 2 - 0.5, top + 0.02), (x, top + 4.3)], -d / 2 - 0.32, -d / 2, wall)
    window(p, rng, x, -d / 2 - 0.34, top + 1.5, 1.1, 1.5)
    chimney(p, x + 2.4, 2.0, top + 1.4, 3.2)


def tower_house(p, rng, x, wall, floors=5, w=8.0, d=10.0):
    """Narrow, tall corner house with a round-ish stair tower and a copper cone."""
    f = 3.2
    top = f * floors
    p.box((w, d, top + 4), (x, 0, top / 2 - 2), wall)
    p.box((w + 0.12, d + 0.5, 0.35), (x, 0, top), "Stone")
    p.lathe([(2.0, -4), (2.0, top + 2.6), (2.25, top + 2.7), (2.25, top + 3.0)], (x - w / 2 + 1.2, -d / 2 + 0.9, 0), "Stone", 10)
    p.lathe([(2.4, 0), (0.9, 3.2), (0.06, 6.2)], (x - w / 2 + 1.2, -d / 2 + 0.9, top + 3.0), "Copper", 10)
    for k in range(floors + 1):
        window(p, rng, x - w / 2 + 1.2, -d / 2 - 1.1, f * k + 1.7, 0.8, 1.5, 0.5)
        if k < floors:
            for col in (0.9, 3.0):
                window(p, rng, x + col, -d / 2, f * k + 1.7, 1.1, 1.8)
    p.prism([(x - w / 2 - 0.15, top + 0.1), (x + w / 2 + 0.15, top + 0.1), (x, top + 3.6)], -d / 2 - 0.2, d / 2 + 0.2, "Roof")
    chimney(p, x + 2.6, 1.0, top + 1.6, 2.6)


def street_lamps(p, count, length, y):
    for i in range(count):
        x = -length / 2 + length * (i + 0.5) / count
        p.lathe([(0.12, -0.5), (0.07, 0.6), (0.05, 3.6)], (x, y, 0), "Metal", 5)
        p.lathe([(0.14, 0), (0.24, 0.5), (0, 0.8)], (x, y, 3.6), "StreetLamp", 5)


def city_block(name, seed, houses, far=False):
    """far: the same terrace for the rows more than 100 m away, about a third of the triangles."""
    global FAR
    FAR = far
    p, rng = Piece(name + ("_Far" if far else "")), random.Random(seed)
    walls = {"b": "Brick", "s": "Stone", "p": "Plaster"}
    for i, (kind, wall, floors) in enumerate(houses):
        x = (i - (len(houses) - 1) / 2) * 8.0
        {"row": row_house, "bay": bay_house, "tower": tower_house}[kind](p, rng, x, walls[wall], floors)
    end = len(houses) * 4.0
    for side in (-1, 1):                                               # a few windows in the end walls
        for k in range(1, 4):
            for y in (-2.0, 1.6):
                window(p, rng, side * (end + 0.0), y, 3.2 * k + 1.7, 1.0, 1.5, 0.3, "Stone", side)
    street_lamps(p, 2, end * 2, -7.2)
    FAR = False
    return p.done(30)


BLOCKS = [("CityBlock_A", 11, [("row", "b", 4), ("row", "s", 4), ("bay", "b", 4), ("row", "p", 3)]),
          ("CityBlock_B", 12, [("bay", "p", 4), ("bay", "b", 3), ("row", "b", 5), ("tower", "b", 5)]),
          ("CityBlock_C", 13, [("tower", "s", 5), ("row", "p", 4), ("row", "b", 4), ("bay", "s", 4)])]


def church():
    p, rng = Piece("Church"), random.Random(21)
    p.box((10, 24, 18), (0, 12, 5), "Stone")
    p.prism([(-5.6, 14), (5.6, 14), (0, 22)], 0.2, 24.4, "Roof")
    p.box((8.4, 8.4, 30), (0, -2, 11), "Stone")
    for z in (9, 17, 26):
        p.box((8.9, 8.9, 0.5), (0, -2, z), "Stone")
    for x in (-1, 1):
        for y in (-1, 1):
            p.lathe([(0.8, 26), (0.8, 28.5), (0, 33)], (x * 3.8, -2 + y * 3.8, 0), "Copper", 6)
            p.box((1.3, 1.3, 27), (x * 4.3, -2 + y * 4.3, 9), "Stone")
    p.lathe([(4.4, 26.2), (3.6, 28), (0.12, 45)], (0, -2, 0), "Copper", 8, (0, 0, 22.5))
    p.lathe([(0.5, 0), (0, 0.9)], (0, -2, 44.6), "Copper", 6)
    for x in (-1.6, 1.6):
        window(p, rng, x, -6.25, 21.5, 1.5, 5.5, 1.0)
    window(p, rng, 0, -6.25, 12.6, 2.4, 4.5, 1.0)
    p.box((3, 0.5, 5), (0, -6.2, 2.5), "Wood")
    for side in (-1, 1):
        for k in range(5):
            window(p, rng, side * 5.05, 5 + k * 4.2, 8.0, 1.5, 6, 0.8, "Stone", side)
    return p.done(30)


def factory():
    p, rng = Piece("Factory"), random.Random(31)
    w, d, h = 28.0, 18.0, 9.0
    p.box((w, d, h + 4), (0, 0, h / 2 - 2), "Brick")
    p.box((w + 0.3, d + 0.3, 0.4), (0, 0, h), "Stone")
    for i in range(4):                                                 # saw-tooth roof with lit north lights
        x = -w / 2 + 3.5 + i * 7
        p.prism([(x - 3.5, h), (x + 3.5, h), (x - 3.4, h + 3.6)], -d / 2, d / 2, "Roof")
        p.box((0.08, d - 1.5, 2.6), (x - 3.5, 0, h + 1.8), "WindowLit")
    for i in range(7):
        for k in range(2):
            window(p, rng, -w / 2 + 2.6 + i * 3.8, -d / 2, 2.6 + k * 3.8, 2.2, 2.2, 0.55)
    for x, top in ((8.5, 27.0), (12.0, 23.0)):
        p.lathe([(1.7, -4), (1.6, 4), (1.05, top - 1.2), (1.35, top - 1.0), (1.35, top - 0.3), (1.05, top)], (x, d / 2 + 2.4, 0), "Brick", 10)
        p.lathe([(1.14, 0), (1.14, 0.9)], (x, d / 2 + 2.4, top - 4), "Stone", 10)
    street_lamps(p, 3, w, -d / 2 - 2)
    return p.done(30)


def sky_beam():
    """Open cone 90 m long along +Z (Unity: up), UV v = 1 at the lamp, 0 at the far end."""
    bm = bmesh.new()
    uv = bm.loops.layers.uv.verify()
    n = 16
    rings = [[bm.verts.new((r * math.cos(2 * math.pi * i / n), r * math.sin(2 * math.pi * i / n), z)) for i in range(n + 1)] for r, z in ((0.6, 0), (7.0, 90))]
    for i in range(n):
        face = bm.faces.new((rings[0][i], rings[0][i + 1], rings[1][i + 1], rings[1][i]))
        # 0..1..0 round the cone: every side fades towards its outline
        for loop, (u, v) in zip(face.loops, ((i, 0), (i + 1, 0), (i + 1, 1), (i, 1))):
            t = (u * 4 / n) % 2
            loop[uv].uv = (t / 2 if t <= 1 else 1 - t / 2, 0.02 if v == 0 else 0.98)
    p = Piece("SkyBeam")
    p.add(bm, "Beam", recalc=False)
    obj = _kit["join"]("SkyBeam", p.parts)
    return obj


MODELS = [lambda: pine("Tree_Pine_A", 1, 14.0), lambda: pine("Tree_Pine_B", 2, 11.0), lambda: oak("Tree_Oak_A", 3, 11.5),
          lambda: oak("Tree_Oak_B", 4, 9.0), dead_tree, bush, grass_tuft, lambda: rock("Rock_A", 1, (1.5, 1.1, 0.9)),
          lambda: rock("Rock_B", 2, (0.9, 0.8, 1.1)), lambda: rock("Rock_C", 7, (2.2, 1.5, 1.0)), far_pine, far_oak,
          church, factory, sky_beam] + [(lambda b=b, f=f: city_block(*b, far=f)) for b in BLOCKS for f in (False, True)]


def build_landscape(out_dir=OUT_DIR, only=None):
    scene = bpy.data.scenes.get("AXIOM_Landscape") or bpy.data.scenes.new("AXIOM_Landscape")
    bpy.context.window.scene = scene
    for obj in list(scene.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    os.makedirs(out_dir, exist_ok=True)
    result, x, y = [], 0.0, 0.0
    for make in MODELS:
        obj = make()
        if only and obj.name not in only:
            bpy.data.objects.remove(obj, do_unlink=True)
            continue
        _kit["export"](obj, out_dir)
        size = obj.dimensions
        obj.location = (x + size.x / 2, y, 0)
        x += size.x + 2.5
        if x > 75:
            x, y = 0.0, y + 42.0
        result.append((obj.name, sum(len(f.vertices) - 2 for f in obj.data.polygons), tuple(round(s, 1) for s in size)))
    return result
