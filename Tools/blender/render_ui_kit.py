"""AXIOM UI kit: the brass parts of menus and HUD, modelled and rendered in Blender as transparent sprites.

Run inside Blender with __file__ set to this path, then call render_ui_kit(out_dir), or without a window:
  blender -b --python render_ui_kit.py -- <out_dir> [names, separated by commas]
Works in its own scene and removes it again.
1 unit = 100 pixels, camera looks straight down (-Z), +Y is up in the picture, light from the upper left.
  UI_Frame             256 x 256, 9-slice border 44 : moulded frame with a boss in every corner, open in the middle
  UI_Button_*          320 x 96,  9-slice border 34 : name plate with cut corners (Normal, Selected, Pressed, Disabled);
                                                      the plates are light, because the writing on them is dark ink
  UI_Slot              160 x 160, 9-slice border 26 : dark enamel in a thin brass rim (gadget slots, prompts, HUD cards)
  UI_Bar               256 x 48,  9-slice border 22 : rim of the health bar, open in the middle
  UI_Knob              64 x 64                      : slider handle
  UI_Seal              256 x 256                    : red wax seal with the three points of AXIOM
  UI_Emblem            512 x 512                    : the three points in a brass ring (main menu)
  UI_Eye_*             256 x 160                    : the alarm eye of the HUD (Calm shut, Tense half open, Alarm red)
  UI_Icon_*            256 x 256                    : the three gadgets, from the game's own models (the lens is made here)
"""
import math
import os
import random

import bmesh
import bpy
from mathutils import Vector

MODELS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "_Project", "Art", "Models", "Props")
_made = []


def material(name, colour, metallic=1.0, roughness=0.3, grain=0.06, glow=None, alpha=1.0):
    m = bpy.data.materials.new("UIKIT_" + name)
    m.use_nodes = True
    nodes, links = m.node_tree.nodes, m.node_tree.links
    b = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    b.inputs["Metallic"].default_value = metallic
    b.inputs["Alpha"].default_value = alpha
    noise = nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = 6.0
    noise.inputs["Detail"].default_value = 8.0
    ramp = nodes.new("ShaderNodeValToRGB")  # patina: darker in the hollows of the noise
    ramp.color_ramp.elements[0].position, ramp.color_ramp.elements[1].position = 0.3, 0.62
    ramp.color_ramp.elements[0].color = (*[c * (1 - 5 * grain) for c in colour], 1)
    ramp.color_ramp.elements[1].color = (*colour, 1)
    links.new(noise.outputs["Fac"], ramp.inputs["Fac"])
    links.new(ramp.outputs["Color"], b.inputs["Base Color"])
    rough = nodes.new("ShaderNodeMapRange")
    rough.inputs["To Min"].default_value, rough.inputs["To Max"].default_value = roughness + 0.15, roughness - 0.05
    links.new(noise.outputs["Fac"], rough.inputs["Value"])
    links.new(rough.outputs["Result"], b.inputs["Roughness"])
    if glow:
        b.inputs["Emission Color"].default_value = (*glow, 1)
        b.inputs["Emission Strength"].default_value = 1.6
    _made.append(m)
    return m


def add(scene, bm, mat, smooth=40):
    mesh = bpy.data.meshes.new("UIKIT")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(mat)
    o = bpy.data.objects.new("UIKIT", mesh)
    scene.collection.objects.link(o)
    for p in mesh.polygons:
        p.use_smooth = True
    mesh.set_sharp_from_angle(angle=math.radians(smooth))
    return o


def outline(w, h, cut=0.0, steps=6, notch=False):
    """Corner points of a w x h rectangle, counter-clockwise. cut = size of the corner; notch = scooped out, else rounded."""
    pts = []
    for cx, cy, start in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)):
        x, y = cx * w / 2, cy * h / 2
        if cut <= 0:
            pts.append((x, y))
            continue
        for i in range(steps + 1):
            if notch:
                a = math.radians(start + 270 - 90 * i / steps)
                pts.append((x + cut * math.cos(a), y + cut * math.sin(a)))
            else:
                a = math.radians(start + 90 * i / steps)
                pts.append((x - cx * cut + cut * math.cos(a), y - cy * cut + cut * math.sin(a)))
    return pts


def rings(scene, shapes, mat, fill=False, smooth=40):
    """Joins closed outlines [(points, z), ...] from outside to inside; fill closes the last one."""
    bm = bmesh.new()
    loops = [[bm.verts.new((x, y, z)) for x, y in pts] for pts, z in shapes]
    for a, b in zip(loops, loops[1:]):
        for i in range(len(a)):
            j = (i + 1) % len(a)
            bm.faces.new((a[i], a[j], b[j], b[i]))
    if fill:
        bm.faces.new(loops[-1])
    return add(scene, bm, mat, smooth)


def moulding(scene, w, h, profile, mat, cut=0.0, notch=False, fill=False, smooth=40):
    """profile: (distance from the outer edge, height)."""
    return rings(scene, [(outline(w - 2 * d, h - 2 * d, max(cut - d, 0.001) if cut and not notch else (cut + d * 0.6 if cut else 0), notch=notch), z)
                         for d, z in profile], mat, fill, smooth)


def dome(scene, x, y, radius, height, mat, base=0.0, collar=True, segments=48):
    profile = [(radius * 1.0, 0.0), (radius * 1.0, height * 0.25), (radius * 0.86, height * 0.38), (radius * 0.76, height * 0.25)] if collar else []
    r = radius * 0.72 if collar else radius
    profile += [(r * math.cos(math.radians(a)), height * 0.25 + height * 0.75 * math.sin(math.radians(a))) for a in range(0, 86, 9)]
    shapes = [([(x + q * math.cos(2 * math.pi * i / segments), y + q * math.sin(2 * math.pi * i / segments)) for i in range(segments)], base + z) for q, z in profile]
    return rings(scene, shapes, mat, True, 50)


def ring(scene, x, y, inner, outer, height, mat, base=0.0, segments=96):
    m, half = (inner + outer) / 2, (outer - inner) / 2
    shapes = [([(x + (m + half * math.cos(math.radians(a))) * math.cos(2 * math.pi * i / segments),
                 y + (m + half * math.cos(math.radians(a))) * math.sin(2 * math.pi * i / segments)) for i in range(segments)],
               base + height * math.sin(math.radians(a))) for a in range(0, 181, 15)]
    return rings(scene, shapes, mat, False, 50)


def three_points(scene, x, y, spread, radius, mat, base, height):
    for a in (90, 210, 330):
        dome(scene, x + spread * math.cos(math.radians(a)), y + spread * math.sin(math.radians(a)), radius, height, mat, base, collar=False)


def seal(scene, mat):
    random.seed(4)
    n = 96
    wobble = [(random.uniform(0.02, 0.09), k, random.uniform(0, 6.28)) for k in (3, 4, 5, 7, 9)]
    def edge(r):
        return [((r + sum(a * math.sin(k * t + f) for a, k, f in wobble) * r * 0.42) * math.cos(t), (r + sum(a * math.sin(k * t + f) for a, k, f in wobble) * r * 0.42) * math.sin(t))
                for t in (2 * math.pi * i / n for i in range(n))]
    def circle(r):
        return [(r * math.cos(2 * math.pi * i / n), r * math.sin(2 * math.pi * i / n)) for i in range(n)]
    shapes = [(edge(1.06), 0.0), (edge(1.1), 0.08), (edge(1.05), 0.17), (edge(0.95), 0.22), (circle(0.8), 0.21), (circle(0.76), 0.1), (circle(0.72), 0.09), (circle(0.1), 0.09)]
    rings(scene, shapes, mat, True, 60)
    ring(scene, 0, 0, 0.58, 0.64, 0.035, mat, 0.09)
    three_points(scene, 0, -0.05, 0.3, 0.125, mat, 0.08, 0.1)


def lens(scene, brass, glass, dark):
    ring(scene, 0.12, 0.16, 0.62, 0.84, 0.13, brass)
    ring(scene, 0.12, 0.16, 0.55, 0.64, 0.07, dark, 0.04)
    dome(scene, 0.12, 0.16, 0.6, 0.12, glass, 0.0, collar=False, segments=96)
    for r in (0.16, 0.3, 0.44):  # the rings of light that send people to sleep
        ring(scene, 0.12, 0.16, r - 0.012, r + 0.012, 0.012, bpy.data.materials["UIKIT_Light"], 0.11)
    for a in range(0, 360, 30):
        dome(scene, 0.12 + 0.73 * math.cos(math.radians(a)), 0.16 + 0.73 * math.sin(math.radians(a)), 0.035, 0.05, brass, 0.11, collar=False, segments=16)
    x, y = 0.12 - 0.84 * 0.7071, 0.16 - 0.84 * 0.7071
    ring(scene, x - 0.1, y - 0.1, 0.07, 0.13, 0.05, brass)
    for i in range(1, 6):  # chain
        ring(scene, x - 0.1 - 0.1 * i, y - 0.12 - 0.02 * i * i + 0.03 * i, 0.035, 0.065, 0.03, brass, 0.0, 32)


def imported(scene, name, mats, rotation, size):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(MODELS, name + ".fbx"))
    new = [o for o in bpy.data.objects if o not in before]
    meshes = [o for o in new if o.type == "MESH" and "COL" not in o.name]
    pivot = bpy.data.objects.new("UIKIT_Pivot", None)
    scene.collection.objects.link(pivot)
    bpy.context.view_layer.update()
    corners = [o.matrix_world @ Vector(c) for o in meshes for c in o.bound_box]
    low, high = [Vector(f(c[i] for c in corners) for i in range(3)) for f in (min, max)]
    scale = size / max(high - low)
    for o in new:
        if o not in meshes:
            o.hide_render = True
    for o in meshes:
        world = o.matrix_world.copy()
        o.parent = pivot
        o.matrix_world = world
        o.location -= (low + high) / 2
        for slot in o.material_slots:
            for key, m in mats.items():
                if slot.material and key.lower() in slot.material.name.lower():
                    slot.material = m
                    break
    pivot.rotation_euler = [math.radians(a) for a in rotation]
    pivot.scale = (scale,) * 3


def almond(w, up, low, steps=24):
    """The outline of an eye, counter-clockwise: the lids are two arcs that meet in the corners."""
    xs = [w / 2 - w * i / steps for i in range(steps + 1)]
    lid = lambda x: math.cos(math.pi * x / w) ** 1.3 if abs(x) < w / 2 - 1e-6 else 0.0
    return [(x, up * lid(x)) for x in xs] + [(x, -low * lid(x)) for x in reversed(xs[1:-1])]


def eye(scene, rim, inside, open_up, open_low, iris=None, pupil=None, radius=0.0):
    lids = [(0.0, 0.0), (0.0, 0.1), (0.045, 0.14), (0.09, 0.1), (0.12, 0.02)]
    rings(scene, [(almond(2.36 - 3.2 * d, max(open_up - d, 0.01) + 0.1, max(open_low - d, 0.01) + 0.1), z) for d, z in lids], rim)
    rings(scene, [(almond(2.1, open_up + 0.02, open_low + 0.02), 0.0), (almond(2.0, open_up, open_low), 0.01)], inside, True)
    if iris:
        ring(scene, 0, 0, radius * 0.82, radius, 0.09, rim, 0.0)
        dome(scene, 0, 0, radius * 0.84, 0.07, iris, 0.02, collar=False)
        dome(scene, 0, 0, radius * 0.38, 0.1, pupil, 0.05, collar=False)


def render(scene, camera, name, w, h, out_dir):
    camera.data.ortho_scale = max(w, h) / 100
    scene.render.resolution_x, scene.render.resolution_y = w, h
    scene.render.filepath = os.path.join(out_dir, name + ".png")
    bpy.ops.render.render(write_still=True, scene=scene.name)
    for o in [o for o in scene.objects if o.type not in ("CAMERA", "LIGHT")]:
        bpy.data.objects.remove(o, do_unlink=True)


def render_ui_kit(out_dir, only=None):
    os.makedirs(out_dir, exist_ok=True)
    window = bpy.context.window or bpy.context.window_manager.windows[0]
    home = window.scene
    scene = bpy.data.scenes.new("UIKIT")
    window.scene = scene
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 64
    scene.cycles.use_denoising = True
    scene.render.film_transparent = True
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA"
    scene.view_settings.view_transform = "Standard"
    world = scene.world = bpy.data.worlds.new("UIKIT")
    world.use_nodes = True
    wn, wl = world.node_tree.nodes, world.node_tree.links
    background = next(n for n in wn if n.type == "BACKGROUND")  # a soft studio: bright above, dark below, for the metal to mirror
    coord, split, ramp = wn.new("ShaderNodeTexCoord"), wn.new("ShaderNodeSeparateXYZ"), wn.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].color, ramp.color_ramp.elements[1].color = (0.05, 0.04, 0.035, 1), (1.0, 0.93, 0.8, 1)
    ramp.color_ramp.elements[0].position, ramp.color_ramp.elements[1].position = 0.25, 0.9
    remap = wn.new("ShaderNodeMapRange")
    remap.inputs["From Min"].default_value = -1.0
    wl.new(coord.outputs["Generated"], split.inputs[0])
    wl.new(split.outputs["Y"], remap.inputs["Value"])
    wl.new(remap.outputs["Result"], ramp.inputs["Fac"])
    wl.new(ramp.outputs["Color"], background.inputs["Color"])
    background.inputs["Strength"].default_value = 0.9
    camera = bpy.data.objects.new("UIKIT_Camera", bpy.data.cameras.new("UIKIT"))
    camera.data.type = "ORTHO"
    camera.location = (0, 0, 10)
    scene.collection.objects.link(camera)
    scene.camera = camera
    light = bpy.data.objects.new("UIKIT_Light", bpy.data.lights.new("UIKIT", "AREA"))
    light.data.energy, light.data.size = 420, 3
    light.location = (-4, 5, 6)
    light.rotation_euler = (Vector((0, 0, 0)) - light.location).to_track_quat("-Z", "Y").to_euler()
    scene.collection.objects.link(light)

    brass = material("Brass", (0.56, 0.36, 0.13), roughness=0.34)
    dark = material("DarkBrass", (0.3, 0.19, 0.075), roughness=0.42)
    gold = material("Gold", (0.85, 0.58, 0.2), roughness=0.27, grain=0.03)
    plate = material("Plate", (0.95, 0.66, 0.32), roughness=0.4, grain=0.04, glow=(0.035, 0.022, 0.008))
    plate_lit = material("PlateLit", (1.0, 0.8, 0.42), roughness=0.36, grain=0.02, glow=(0.15, 0.1, 0.035))
    plate_down = material("PlateDown", (0.8, 0.53, 0.25), roughness=0.42, grain=0.05)
    plate_off = material("PlateOff", (0.3, 0.27, 0.23), metallic=0.4, roughness=0.6, grain=0.04)
    amber = material("Amber", (0.8, 0.45, 0.08), metallic=0.0, roughness=0.2, glow=(0.35, 0.17, 0.02))
    ruby = material("Ruby", (0.8, 0.03, 0.02), metallic=0.0, roughness=0.2, glow=(0.6, 0.02, 0.01))
    enamel = material("Enamel", (0.012, 0.014, 0.022), metallic=0.0, roughness=0.35)
    wax = material("Wax", (0.36, 0.012, 0.012), metallic=0.0, roughness=0.33, grain=0.03)
    glass = material("Glass", (0.05, 0.11, 0.3), metallic=0.0, roughness=0.1, glow=(0.08, 0.2, 0.6))
    material("Light", (0.4, 0.7, 1.0), metallic=0.0, roughness=0.4, glow=(0.45, 0.75, 1.0))
    copper = material("Copper", (0.62, 0.24, 0.11), roughness=0.3)
    steel = material("Steel", (0.42, 0.44, 0.47), roughness=0.3)
    wood = material("Wood", (0.13, 0.05, 0.025), metallic=0.0, roughness=0.45)
    clear = material("Clear", (0.3, 0.55, 0.9), metallic=0.0, roughness=0.08, glow=(0.03, 0.07, 0.16), alpha=0.28)
    parts = {"Brass": brass, "Copper": copper, "Steel": steel, "Wood": wood, "Glass": clear, "Tesla": bpy.data.materials["UIKIT_Light"], "Iron": steel}

    def frame():
        moulding(scene, 2.44, 2.44, [(0, 0), (0.0, 0.07), (0.03, 0.1), (0.07, 0.1), (0.1, 0.05), (0.15, 0.05), (0.18, 0.08), (0.21, 0.08), (0.23, 0.0)], brass)
        for x in (-1, 1):
            for y in (-1, 1):
                moved = moulding(scene, 0.38, 0.38, [(0, 0), (0, 0.12), (0.025, 0.145), (0.06, 0.145), (0.08, 0.11)], brass, 0.06, True, True)
                moved.location = (x * 1.055, y * 1.055, 0)
                dome(scene, x * 1.055, y * 1.055, 0.115, 0.13, gold, 0.1)

    def button(rim, plate, depth):
        moulding(scene, 3.12, 0.88, [(0, 0), (0, 0.08), (0.02, 0.1), (0.05, 0.1), (0.075, 0.1 - depth)], rim, 0.13, True)
        moulding(scene, 2.97, 0.73, [(0, 0.1 - depth), (0.03, 0.1 - depth)], plate, 0.175, True, True)
        moulding(scene, 2.9, 0.66, [(0, 0.1 - depth), (0.008, 0.112 - depth), (0.016, 0.1 - depth)], rim, 0.2, True)

    def slot():
        moulding(scene, 1.54, 1.54, [(0, 0), (0, 0.06), (0.02, 0.08), (0.045, 0.08), (0.065, 0.03)], brass, 0.12, True)
        moulding(scene, 1.42, 1.42, [(0, 0.02), (0.05, 0.02)], enamel, 0.16, True, True)
        moulding(scene, 1.32, 1.32, [(0, 0.02), (0.008, 0.032), (0.016, 0.02)], dark, 0.19, True)

    def bar():
        moulding(scene, 2.5, 0.42, [(0, 0), (0, 0.06), (0.02, 0.08), (0.045, 0.08), (0.07, 0.0)], brass, 0.1, True)

    def emblem():
        ring(scene, 0, 0, 1.95, 2.3, 0.22, brass)
        ring(scene, 0, 0, 1.78, 1.86, 0.08, gold)
        for i in range(36):
            a = 2 * math.pi * i / 36
            dome(scene, 2.125 * math.cos(a), 2.125 * math.sin(a), 0.055, 0.07, gold, 0.2, collar=False, segments=16)
        three_points(scene, 0, -0.12, 0.92, 0.42, gold, 0.0, 0.42)

    jobs = {
        "UI_Frame": (frame, 256, 256),
        "UI_Button_Normal": (lambda: button(brass, plate, 0.05), 320, 96),
        "UI_Button_Selected": (lambda: button(gold, plate_lit, 0.05), 320, 96),
        "UI_Button_Pressed": (lambda: button(brass, plate_down, 0.085), 320, 96),
        "UI_Button_Disabled": (lambda: button(plate_off, plate_off, 0.05), 320, 96),
        "UI_Eye_Calm": (lambda: eye(scene, brass, plate_down, 0.17, 0.24), 256, 160),
        "UI_Eye_Tense": (lambda: eye(scene, gold, enamel, 0.32, 0.36, amber, enamel, 0.33), 256, 160),
        "UI_Eye_Alarm": (lambda: eye(scene, gold, enamel, 0.6, 0.56, ruby, enamel, 0.46), 256, 160),
        "UI_Slot": (slot, 160, 160),
        "UI_Bar": (bar, 256, 48),
        "UI_Knob": (lambda: dome(scene, 0, 0, 0.29, 0.2, gold), 64, 64),
        "UI_Seal": (lambda: seal(scene, wax), 256, 256),
        "UI_Emblem": (emblem, 512, 512),
        "UI_Icon_Resonator": (lambda: imported(scene, "PROP_Resonator", parts, (-90 + 20, 0, -35), 2.3), 256, 256),
        "UI_Icon_Volta": (lambda: imported(scene, "PROP_VoltaTrap", parts, (-52, 0, 0), 2.3), 256, 256),
        "UI_Icon_Mesmer": (lambda: lens(scene, brass, glass, dark), 256, 256),
    }
    try:
        for name, (build, w, h) in jobs.items():
            if only and name not in only:
                continue
            build()
            render(scene, camera, name, w, h, out_dir)
    finally:
        window.scene = home
        for o in list(scene.objects):
            bpy.data.objects.remove(o, do_unlink=True)
        bpy.data.scenes.remove(scene)
        bpy.data.worlds.remove(world)
        while _made:
            bpy.data.materials.remove(_made.pop())


if __name__ == "__main__" and bpy.app.background:
    import sys
    args = sys.argv[sys.argv.index("--") + 1:]
    render_ui_kit(args[0], args[1].split(",") if len(args) > 1 else None)
