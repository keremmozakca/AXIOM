"""AXIOM guard weapons (INNOVATION_PLAN I4), generated in Blender.

Run inside Blender with __file__ set to this path, then call build_weapons().
Same conventions as build_interior_props.py (1 unit = 1 m, front = -Y, PROP_<name>.fbx, M_PROP_* materials).
  PROP_Revolver     : barrel towards -Y, origin = the middle of the grip, where the palm closes.
  PROP_Baton        : shaft towards +Z, origin = the middle of the leather grip.
  PROP_Holster      : back at y = 0, origin = the belt. The revolver hangs in it with the barrel down.
  PROP_BatonFrog    : the leather loop on the belt that holds the baton; back at y = 0, origin = the belt.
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

BORE = 0.062  # height of the barrel above the grip's middle


def loft(p, rings, material):
    """Closed rings of points, joined one after the other, with both ends capped."""
    bm = bmesh.new()
    loops = [[bm.verts.new(v) for v in ring] for ring in rings]
    n = len(loops[0])
    for a, b in zip(loops, loops[1:]):
        for i in range(n):
            bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
    bm.faces.new(loops[0])
    bm.faces.new(loops[-1])
    return p.add(bm, material)


def oval(centre, across, along, axis_a, axis_b, n=12, square=2.6):
    """A rounded rectangle around centre: `across` along axis_a, `along` along axis_b (half sizes)."""
    points = []
    for i in range(n):
        t = 2 * math.pi * i / n
        c, s = math.cos(t), math.sin(t)
        points.append(Vector(centre) + Vector(axis_a) * across * math.copysign(abs(c) ** (2 / square), c)
                      + Vector(axis_b) * along * math.copysign(abs(s) ** (2 / square), s))
    return points


def side_plate(p, outline, half, material, bevel=0.0015):
    """A YZ outline, `half` thick to each side of x = 0, with broken edges."""
    bm = bmesh.new()
    a = [bm.verts.new((-half, y, z)) for y, z in outline]
    b = [bm.verts.new((half, y, z)) for y, z in outline]
    bm.faces.new(a)
    bm.faces.new(b[::-1])
    for i in range(len(outline)):
        j = (i + 1) % len(outline)
        bm.faces.new((a[i], a[j], b[j], b[i]))
    if bevel:
        bmesh.ops.bevel(bm, geom=list(bm.edges), offset=bevel, segments=1, affect="EDGES")
    return p.add(bm, material)


def revolver():
    p = Prop("Revolver")
    along = (90, 0, 0)  # lathe axis turned from +Z to -Y
    # Barrel: octagonal, with a rib, a sighted muzzle ring and the ejector rod below.
    p.lathe([(0.0115, 0.0), (0.0105, 0.118)], (0, -0.075, BORE), "Iron", 8, along)
    p.lathe([(0.0128, 0.0), (0.0128, 0.012), (0.0095, 0.014), (0.0058, 0.0142), (0.0056, 0.004)], (0, -0.186, BORE), "Iron", 16, along)
    p.box((0.006, 0.122, 0.005), (0, -0.135, BORE + 0.0125), "Iron", 0.001)
    p.lathe([(0.0045, 0), (0.0045, 0.092), (0.006, 0.094), (0.006, 0.104), (0.003, 0.106)], (0, -0.075, BORE - 0.0165), "Steel", 10, along)
    side_plate(p, [(-0.193, BORE + 0.014), (-0.18, BORE + 0.014), (-0.183, BORE + 0.025), (-0.189, BORE + 0.025)], 0.0014, "Brass", 0)
    # Frame: top strap, recoil shield, the hump behind the hammer; the cylinder sits in its window.
    side_plate(p, [(-0.08, BORE + 0.022), (0.004, BORE + 0.021), (0.012, BORE + 0.012), (0.03, BORE - 0.004), (0.034, BORE - 0.02),
                   (0.022, BORE - 0.036), (0.0, BORE - 0.038), (-0.08, BORE - 0.027), (-0.08, BORE - 0.021), (-0.012, BORE - 0.023),
                   (-0.012, BORE + 0.0165), (-0.08, BORE + 0.0165)], 0.0085, "Iron")
    p.box((0.019, 0.012, 0.045), (0, -0.074, BORE - 0.002), "Iron", 0.003)
    p.lathe([(0.0225, 0), (0.0225, 0.006), (0.019, 0.009)], (0, 0.002, BORE - 0.003), "Iron", 18, along)
    # Cylinder with six flutes and the cartridge rims at its back.
    bm = bmesh.new()
    rings = []
    for y, flute, r in ((-0.0105, 0, 0.0205), (-0.013, 0, 0.0215), (-0.034, 0.0, 0.0215), (-0.038, 0.0045, 0.0215), (-0.064, 0.0052, 0.0212), (-0.0665, 0.004, 0.019)):
        ring = []
        for i in range(48):
            t = 2 * math.pi * i / 48
            depth = flute * max(0.0, math.cos(6 * t)) ** 1.5
            ring.append(bm.verts.new(((r - depth) * math.cos(t), y, BORE - 0.003 + (r - depth) * math.sin(t))))
        rings.append(ring)
    for a, b in zip(rings, rings[1:]):
        for i in range(48):
            bm.faces.new((a[i], a[(i + 1) % 48], b[(i + 1) % 48], b[i]))
    bm.faces.new(rings[0])
    bm.faces.new(rings[-1])
    p.add(bm, "Steel")
    # Hammer, trigger and guard.
    side_plate(p, [(0.012, BORE + 0.008), (0.02, BORE + 0.02), (0.031, BORE + 0.027), (0.037, BORE + 0.024), (0.03, BORE + 0.016),
                   (0.026, BORE + 0.002), (0.018, BORE - 0.004)], 0.0032, "Steel", 0.0008)
    side_plate(p, [(-0.021, 0.026), (-0.017, 0.026), (-0.0195, 0.012), (-0.026, 0.004), (-0.028, 0.005), (-0.0235, 0.013)], 0.0025, "Steel", 0.0006)
    p.tube([(0, 0.004, 0.018), (0, -0.006, 0.004), (0, -0.02, -0.003), (0, -0.036, -0.0005), (0, -0.045, 0.012), (0, -0.047, 0.029)], 0.0028, "Iron", 8)
    # Grip: a steel backbone between two swelling walnut scales, raked backwards.
    outline = [(0.0, 0.034), (0.028, 0.036), (0.031, 0.016), (0.026, -0.002), (0.029, -0.024), (0.038, -0.05), (0.036, -0.057),
               (0.004, -0.06), (0.002, -0.05), (-0.004, -0.024), (-0.006, 0.0), (-0.002, 0.018)]
    side_plate(p, outline, 0.0085, "Iron")
    rings = []
    for z, y, ry, rx in ((0.026, 0.0125, 0.0135, 0.0095), (0.012, 0.0115, 0.0155, 0.0125), (-0.004, 0.0098, 0.0148, 0.0142),
                         (-0.024, 0.0125, 0.0155, 0.0152), (-0.042, 0.0175, 0.0162, 0.0148), (-0.054, 0.0205, 0.0158, 0.0125)):
        rings.append(oval((0, y, z), rx, ry, (1, 0, 0), (0, 1, 0), 16))
    loft(p, rings, "DarkWood")
    for side in (-1, 1):
        p.lathe([(0.006, 0), (0.006, 0.0014), (0.004, 0.0022), (0, 0.0022)], (side * 0.0125, 0.0115, 0.013), "Brass", 14, (0, 90 * side, 0))
    p.ring(0.0085, 0.0014, (0, 0.021, -0.069), "Steel", 14, "X", 6)
    return p.done(30)


def baton():
    p = Prop("Baton")
    p.lathe([(0.0, 0.052), (0.0135, 0.052), (0.0145, 0.075), (0.0165, 0.16), (0.0185, 0.27), (0.0185, 0.325), (0.0165, 0.338),
             (0.0105, 0.346), (0.0, 0.348)], (0, 0, 0), "DarkWood", 18)
    p.lathe([(0.0158, 0.05), (0.0178, 0.0515), (0.0178, 0.0595), (0.0158, 0.061)], (0, 0, 0), "Brass", 18)
    p.lathe([(0.0186, 0.292), (0.0202, 0.2935), (0.0202, 0.301), (0.0186, 0.3025)], (0, 0, 0), "Brass", 18)
    # The grip: leather wound around it, so its outline is ribbed.
    profile = [(0.0, -0.058)]
    for i in range(14):
        z = -0.056 + i * 0.0077
        profile += [(0.0138, z), (0.0156, z + 0.0028), (0.0156, z + 0.0049)]
    p.lathe(profile + [(0.0138, 0.0518)], (0, 0, 0), "Black", 14)
    p.lathe([(0.0, -0.079), (0.0125, -0.078), (0.0185, -0.071), (0.0185, -0.064), (0.0145, -0.057)], (0, 0, 0), "DarkWood", 16)
    p.tube([(0.016, 0, -0.068), (0.032, 0.004, -0.085), (0.036, 0.006, -0.115), (0.02, 0.004, -0.14), (0.002, 0, -0.138), (-0.012, -0.004, -0.112),
            (-0.018, -0.002, -0.085), (-0.016, 0, -0.068)], 0.0022, "Black", 6)
    return p.done(35)


def holster():
    p = Prop("Holster")
    # A leather pouch that narrows towards the muzzle; open at the top, the grip stands out of it.
    rings = []
    for z, y, half_x, half_y in ((-0.225, 0.0, 0.017, 0.012), (-0.215, -0.002, 0.021, 0.016), (-0.14, 0.0, 0.026, 0.0185),
                                 (-0.09, 0.006, 0.036, 0.0245), (-0.045, 0.008, 0.041, 0.026), (-0.035, 0.008, 0.043, 0.028)):
        rings.append(oval((y, -0.031, z), half_x, half_y, (1, 0, 0), (0, 1, 0), 18, 2.8))
    loft(p, rings, "Black")
    p.box((0.058, 0.007, 0.14), (0.006, -0.006, -0.05), "Black", 0.002)                        # back plate up to the belt
    p.box((0.066, 0.012, 0.05), (0.006, -0.002, 0.0), "Black", 0.003)                          # belt loop
    p.tube([(-0.034, -0.03, -0.052), (-0.031, -0.0565, -0.05), (0.02, -0.058, -0.052), (0.047, -0.04, -0.054), (0.047, -0.02, -0.055)], 0.0028, "Black", 6)
    p.lathe([(0.0055, 0), (0.0055, 0.002), (0.003, 0.0042), (0, 0.0042)], (0.004, -0.0572, -0.075), "Brass", 14, (90, 0, 0))
    p.box((0.024, 0.004, 0.05), (0.004, -0.0555, -0.055), "Black", 0.0015)                     # retaining strap
    obj = p.done(40)
    obj.data.transform(Matrix.Scale(-1, 4, (1, 0, 0)))  # mirrored: on the right hip the butt of the revolver points backwards
    obj.data.flip_normals()
    return obj


def baton_frog():
    p = Prop("BatonFrog")
    p.box((0.036, 0.01, 0.052), (0, -0.003, 0), "Black", 0.0025)
    p.box((0.024, 0.005, 0.045), (0, -0.007, -0.035), "Black", 0.0015)
    p.ring(0.0225, 0.0032, (0, -0.031, -0.058), "Brass", 20, "Z", 8)
    p.lathe([(0.0045, 0), (0.0045, 0.002), (0, 0.0035)], (0, -0.0095, -0.02), "Brass", 12, (90, 0, 0))
    return p.done(40)


MODULES = [revolver, baton, holster, baton_frog]


def build_weapons(out_dir=OUT_DIR):
    scene = bpy.data.scenes.get("AXIOM_GuardWeapons") or bpy.data.scenes.new("AXIOM_GuardWeapons")
    bpy.context.window.scene = scene
    for obj in list(scene.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    result = []
    for i, make in enumerate(MODULES):
        obj = make()
        _props["_kit"]["export"](obj, out_dir)
        obj.location = (i * 0.25, 0, 0)
        result.append((obj.name, sum(len(f.vertices) - 2 for f in obj.data.polygons), tuple(round(s, 3) for s in obj.dimensions)))
    return result
