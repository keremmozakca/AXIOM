"""AXIOM gadgets (INNOVATION_PLAN I5), generated in Blender.

Run inside Blender with __file__ set to this path, then call build_gadgets().
Same conventions as build_interior_props.py (1 unit = 1 m, front = -Y, PROP_<name>.fbx, M_PROP_* materials).
  PROP_Resonator  : a brass tuning fork on a turned grip, 27 cm, upright, origin = the middle (it tumbles around it).
  PROP_VoltaTrap  : a clockwork floor mine, 42 cm wide: glass bell with a copper coil, three Leyden jars. Origin = floor.
  PROP_GadgetCase : an open velvet-lined case for a spare gadget, 50 x 50 cm, front = -Y. Origin = floor.
"""
import math
import os

import bmesh
import bpy
from mathutils import Matrix, Vector

_HERE = os.path.dirname(os.path.abspath(__file__))
_props = {"__file__": os.path.join(_HERE, "build_interior_props.py"), "__name__": "axiom_props"}
exec(open(_props["__file__"]).read(), _props)
Prop, OUT_DIR = _props["Prop"], _props["OUT_DIR"]
_props["COLOURS"].update({"Copper": (0.75, 0.35, 0.2), "Tesla": (0.4, 0.7, 1.0)})


def bar(p, outline_points, half_width, half_depth, material):
    """A flat bar along points in the XZ plane, rectangular section with broken edges (the prongs of the fork)."""
    bm = bmesh.new()
    pts = [Vector((x, 0, z)) for x, z in outline_points]
    rings = []
    c = min(half_width, half_depth) * 0.35
    section = [(half_width - c, half_depth), (half_width, half_depth - c), (half_width, -half_depth + c), (half_width - c, -half_depth),
               (-half_width + c, -half_depth), (-half_width, -half_depth + c), (-half_width, half_depth - c), (-half_width + c, half_depth)]
    for k, q in enumerate(pts):
        d = (pts[min(k + 1, len(pts) - 1)] - pts[max(k - 1, 0)]).normalized()
        side = Vector((d.z, 0, -d.x))
        rings.append([bm.verts.new(q + side * a + Vector((0, b, 0))) for a, b in section])
    n = len(section)
    for a, b in zip(rings, rings[1:]):
        for i in range(n):
            bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
    bm.faces.new(rings[0])
    bm.faces.new(rings[-1])
    return p.add(bm, material)


def resonator():
    p = Prop("Resonator")
    # The fork: one bent bar, two prongs 14 cm long.
    bend = [(0.027 * math.cos(math.radians(a)), -0.012 + 0.027 * math.sin(math.radians(a))) for a in range(180, 361, 15)]
    bar(p, [(-0.0265, 0.135)] + bend + [(0.0265, 0.135)], 0.0062, 0.009, "Brass")
    for side in (-1, 1):  # sliding tuning weights with a steel screw
        p.box((0.02, 0.026, 0.02), (side * 0.0268, 0, 0.092), "Copper", 0.003)
        p.lathe([(0.0045, 0), (0.0045, 0.007), (0.003, 0.009)], (side * 0.0368, 0, 0.092), "Steel", 10, (0, 90 * side, 0))
    # Stem, collar with a scale ring, turned wooden grip and the ball that carries the sound on.
    p.lathe([(0.0075, -0.062), (0.0075, -0.036)], (0, 0, 0), "Brass", 14)
    p.lathe([(0.012, -0.068), (0.0165, -0.066), (0.0165, -0.058), (0.0125, -0.055), (0.0125, -0.051)], (0, 0, 0), "Copper", 18)
    p.lathe([(0.0085, -0.112), (0.0125, -0.108), (0.0135, -0.096), (0.0112, -0.084), (0.0135, -0.073), (0.0115, -0.067)], (0, 0, 0), "DarkWood", 18)
    p.lathe([(0.0, -0.137), (0.0085, -0.135), (0.0142, -0.128), (0.0155, -0.121), (0.0135, -0.114), (0.0085, -0.111)], (0, 0, 0), "Brass", 18)
    # The clockwork striker between the prongs: a small hammer on a spring.
    p.tube([(0.0, 0.011, -0.05), (0.0, 0.017, -0.015), (0.0, 0.013, 0.02), (0.0, 0.004, 0.038)], 0.0018, "Steel", 6)
    p.lathe([(0.0055, -0.012), (0.0055, 0.012)], (0, 0.002, 0.042), "Steel", 12, (0, 90, 0))
    return p.done(30)


def volta_trap():
    p = Prop("VoltaTrap")
    # Foot: a dark plate in an iron hoop on six brass claws.
    p.lathe([(0.17, 0.012), (0.205, 0.012), (0.21, 0.018), (0.21, 0.042), (0.203, 0.048), (0.19, 0.048)], (0, 0, 0), "Iron", 40)
    p.lathe([(0.19, 0.04), (0.19, 0.05), (0.12, 0.055), (0.0, 0.055)], (0, 0, 0), "DarkWood", 40)
    for i in range(6):
        t = math.radians(60 * i + 30)
        c, s = math.cos(t), math.sin(t)
        p.lathe([(0.014, 0.0), (0.016, 0.006), (0.01, 0.014), (0.009, 0.05), (0.013, 0.053), (0.0, 0.058)], (0.206 * c, 0.206 * s, 0), "Brass", 12)
    # Contact ring the current jumps from.
    p.ring(0.172, 0.0045, (0, 0, 0.062), "Copper", 40)
    # The heart: a coil around a ceramic core, under a glass bell.
    p.lathe([(0.075, 0.053), (0.082, 0.058), (0.082, 0.07), (0.072, 0.076), (0.0, 0.076)], (0, 0, 0), "Brass", 28)
    p.lathe([(0.026, 0.074), (0.026, 0.182), (0.0, 0.186)], (0, 0, 0), "Ceramic", 16)
    turns, steps = 9, 16
    p.tube([(0.034 * math.cos(2 * math.pi * k / steps), 0.034 * math.sin(2 * math.pi * k / steps), 0.082 + 0.092 * k / (turns * steps))
            for k in range(turns * steps + 1)], 0.0042, "Copper", 6)
    p.lathe([(0.0, 0.184), (0.012, 0.186), (0.02, 0.196), (0.022, 0.207), (0.017, 0.219), (0.0, 0.227)], (0, 0, 0), "Tesla", 18)
    p.lathe([(0.071, 0.074), (0.072, 0.15), (0.066, 0.196), (0.049, 0.23), (0.024, 0.248), (0.0, 0.252)], (0, 0, 0), "ClearGlass", 28)
    p.lathe([(0.0, 0.248), (0.009, 0.25), (0.007, 0.258), (0.0115, 0.268), (0.0, 0.278)], (0, 0, 0), "Brass", 14)
    # Three Leyden jars, wired to the coil.
    for i in range(3):
        t = math.radians(120 * i - 90)
        x, y = 0.128 * math.cos(t), 0.128 * math.sin(t)
        p.lathe([(0.027, 0.053), (0.0285, 0.056), (0.0285, 0.093), (0.027, 0.095)], (x, y, 0), "Steel", 18)
        p.lathe([(0.0265, 0.095), (0.0265, 0.112), (0.018, 0.12), (0.013, 0.122)], (x, y, 0), "ClearGlass", 18)
        p.lathe([(0.014, 0.119), (0.014, 0.127), (0.004, 0.129), (0.004, 0.142), (0.008, 0.147), (0.0, 0.155)], (x, y, 0), "Brass", 12)
        k = Vector((math.cos(t), math.sin(t), 0))
        p.tube([Vector((x, y, 0.147)), k * 0.112 + Vector((0, 0, 0.142)), k * 0.09 + Vector((0, 0, 0.112)), k * 0.076 + Vector((0, 0, 0.074))], 0.003, "Copper", 6)
    # The winding key at the front.
    p.lathe([(0.006, 0), (0.006, 0.03)], (0, -0.205, 0.032), "Steel", 10, (90, 0, 0))
    for side in (-1, 1):
        p.ring(0.012, 0.0032, (side * 0.013, -0.24, 0.032), "Brass", 16, "Y", 6)
    return p.done(30)


def gadget_case():
    p = Prop("GadgetCase")
    w, d, h, wall = 0.5, 0.5, 0.11, 0.016
    p.box((w, d, wall), (0, 0, wall / 2 + 0.006), "DarkWood", 0.003)
    for side in (-1, 1):
        p.box((wall, d, h), (side * (w - wall) / 2, 0, h / 2 + 0.006), "DarkWood", 0.003)
        p.box((w - 2 * wall, wall, h), (0, side * (d - wall) / 2, h / 2 + 0.006), "DarkWood", 0.003)
    p.box((w - 2 * wall, d - 2 * wall, 0.02), (0, 0, 0.033), "ConcordatRed", 0.006)  # velvet
    # The lid stands open behind, lined with the same velvet; hinges at the back edge.
    lean = Matrix.Translation((0, d / 2 - 0.004, h + 0.008)) @ Matrix.Rotation(math.radians(-14), 4, "X")

    def lid(size, centre, material, bevel):
        obj = p.box(size, centre, material, bevel)
        obj.data.transform(lean)

    lid((w, 0.014, d), (0, 0.03, d / 2), "DarkWood", 0.003)
    for side in (-1, 1):
        lid((wall, 0.045, d), (side * (w - wall) / 2, 0.0075, d / 2), "DarkWood", 0.003)
    for z in (wall / 2, d - wall / 2):
        lid((w - 2 * wall, 0.045, wall), (0, 0.0075, z), "DarkWood", 0.003)
    lid((w - 2 * wall, 0.01, d - 2 * wall), (0, 0.02, d / 2), "ConcordatRed", 0.004)
    for x in (-0.14, 0.14):
        p.lathe([(0.0065, -0.03), (0.0065, 0.03)], (x, d / 2 + 0.004, h + 0.008), "Brass", 10, (0, 90, 0))
    # Brass corners, latch and the two handles.
    for sx in (-1, 1):
        for sy in (-1, 1):
            p.box((0.05, 0.05, 0.03), (sx * (w / 2 - 0.022), sy * (d / 2 - 0.022), 0.017), "Brass", 0.004)
        p.tube([(sx * (w / 2 + 0.002), -0.055, 0.075), (sx * (w / 2 + 0.024), -0.045, 0.062), (sx * (w / 2 + 0.024), 0.045, 0.062),
                (sx * (w / 2 + 0.002), 0.055, 0.075)], 0.005, "Brass", 8)
    p.box((0.05, 0.008, 0.045), (0, -d / 2 - 0.002, 0.092), "Brass", 0.002)
    return p.done(30)


MODULES = [resonator, volta_trap, gadget_case]


def build_gadgets(out_dir=OUT_DIR):
    scene = bpy.data.scenes.get("AXIOM_Gadgets") or bpy.data.scenes.new("AXIOM_Gadgets")
    bpy.context.window.scene = scene
    for obj in list(scene.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    result = []
    for i, make in enumerate(MODULES):
        obj = make()
        _props["_kit"]["export"](obj, out_dir)
        obj.location = (i * 0.5, 0, 0)
        result.append((obj.name, sum(len(f.vertices) - 2 for f in obj.data.polygons), tuple(round(s, 3) for s in obj.dimensions)))
    return result
