"""Paints the interior props' shared texture (REDESIGN_PLAN §6): one 2048 x 2048 atlas, drawn from scratch.

Eight invented founders' portraits in an oil-paint manner, the Concordat banner, the HELIOS wall map, a globe map,
papers (typed page, letter, curfew decree), a chalkboard with the lecture's formulas and a carpet runner.
Nobody real is painted; every picture is made of shapes, noise and filters. The regions are shared with the Blender
script (interior_atlas_regions.json).

Usage: python Tools/make_interior_atlas.py            (writes Assets/_Project/Art/Textures/Props/interior_atlas.png)
"""
import json
import math
import random
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parent.parent
R = json.loads((ROOT / "Tools" / "interior_atlas_regions.json").read_text())
OUT = ROOT / "Assets" / "_Project" / "Art" / "Textures" / "Props" / "interior_atlas.png"
FONTS = Path("C:/Windows/Fonts")


def font(name, size):
    try:
        return ImageFont.truetype(str(FONTS / name), size)
    except OSError:
        return ImageFont.load_default()


def noise(size, cell, seed, low=0, high=255):
    """Smooth value noise as an L image."""
    rng = random.Random(seed)
    w, h = max(2, size[0] // cell), max(2, size[1] // cell)
    small = Image.new("L", (w, h))
    small.putdata([rng.randint(low, high) for _ in range(w * h)])
    return small.resize(size, Image.BICUBIC)


def shade(colour, k):
    return tuple(max(0, min(255, int(c * k))) for c in colour)


def text_centre(draw, xy, text, fnt, fill):
    box = draw.textbbox((0, 0), text, font=fnt)
    draw.text((xy[0] - (box[2] - box[0]) / 2, xy[1] - (box[3] - box[1]) / 2 - box[1]), text, font=fnt, fill=fill)


# ---------- portraits ----------

def portrait(seed, skin, hair, coat, back, style):
    """Head and shoulders, light from the upper left. style: set of 'beard', 'moustache', 'bald', 'long', 'bun',
    'glasses', 'medal', 'robe'."""
    w, h = 768, 1024
    img = Image.new("RGB", (w, h), back)
    glow = Image.new("L", (w, h), 0)
    ImageDraw.Draw(glow).ellipse((90, 40, 620, 680), fill=120)
    img = Image.composite(Image.new("RGB", (w, h), shade(back, 1.9)), img, glow.filter(ImageFilter.GaussianBlur(120)))
    d = ImageDraw.Draw(img)
    cx, cy = 384, 380
    if "long" in style:
        d.ellipse((cx - 190, cy - 215, cx + 190, cy + 270), fill=shade(hair, 0.8))
    if "bun" in style:
        d.ellipse((cx - 85, cy - 300, cx + 85, cy - 150), fill=hair)
    # Shoulders and coat, darker away from the light.
    d.polygon([(70, h), (105, 760), (250, 655), (cx, 620), (520, 655), (665, 760), (700, h)], fill=coat)
    d.polygon([(cx + 20, 640), (520, 655), (665, 760), (700, h), (cx + 90, h)], fill=shade(coat, 0.62))
    # Neck, shirt, cravat, lapels.
    d.polygon([(cx - 62, 500), (cx + 62, 500), (cx + 78, 665), (cx - 78, 665)], fill=shade(skin, 0.7))
    d.polygon([(cx - 92, 640), (cx + 92, 640), (cx + 45, 860), (cx, 900), (cx - 45, 860)], fill=(222, 214, 196))
    d.polygon([(cx - 34, 655), (cx + 34, 655), (cx + 24, 830), (cx, 860), (cx - 24, 830)], fill=shade(coat, 0.45))
    d.polygon([(cx - 100, 632), (cx - 175, 690), (cx - 60, 960), (cx, 900)], fill=shade(coat, 1.35))
    d.polygon([(cx + 100, 632), (cx + 175, 690), (cx + 60, 960), (cx, 900)], fill=shade(coat, 0.8))
    if "robe" in style:
        d.polygon([(105, 760), (250, 655), (300, 660), (240, h), (70, h)], fill=(110, 28, 26))
        d.polygon([(665, 760), (520, 655), (470, 660), (530, h), (700, h)], fill=(74, 18, 18))
    if "medal" in style:
        d.line([(cx - 150, 720), (cx - 118, 800)], fill=(150, 30, 26), width=26)
        d.ellipse((cx - 140, 796, cx - 86, 850), fill=(214, 172, 84))
    # Head: base, then the shadow side, cheek and forehead light.
    for side in (-1, 1):
        d.ellipse((cx + side * 138 - 24, cy - 25, cx + side * 138 + 24, cy + 60), fill=shade(skin, 0.75))
    d.ellipse((cx - 140, cy - 185, cx + 140, cy + 175), fill=skin)
    d.polygon([(cx - 128, cy + 40), (cx + 128, cy + 40), (cx + 62, cy + 200), (cx, cy + 214), (cx - 62, cy + 200)], fill=skin)
    dark = Image.new("L", (w, h), 0)
    ImageDraw.Draw(dark).ellipse((cx + 5, cy - 200, cx + 260, cy + 240), fill=150)
    head = Image.new("L", (w, h), 0)
    hd = ImageDraw.Draw(head)
    hd.ellipse((cx - 140, cy - 185, cx + 140, cy + 175), fill=255)
    hd.polygon([(cx - 128, cy + 40), (cx + 128, cy + 40), (cx + 62, cy + 200), (cx, cy + 214), (cx - 62, cy + 200)], fill=255)
    img = Image.composite(Image.new("RGB", (w, h), shade(skin, 0.45)), img,
                          ImageChops.multiply(dark.filter(ImageFilter.GaussianBlur(45)), head))
    light = Image.new("L", (w, h), 0)
    ImageDraw.Draw(light).ellipse((cx - 120, cy - 150, cx - 10, cy + 60), fill=110)
    img = Image.composite(Image.new("RGB", (w, h), shade(skin, 1.3)), img,
                          ImageChops.multiply(light.filter(ImageFilter.GaussianBlur(32)), head))
    d = ImageDraw.Draw(img)
    # Eyes, brows, nose, mouth.
    for side in (-1, 1):
        ex = cx + side * 56
        d.ellipse((ex - 34, cy - 30, ex + 34, cy + 18), fill=shade(skin, 0.62))
        d.ellipse((ex - 22, cy - 15, ex + 22, cy + 9), fill=(214, 204, 188))
        d.ellipse((ex - 10, cy - 15, ex + 12, cy + 8), fill=(38, 28, 22))
        d.ellipse((ex - 6, cy - 11, ex, cy - 5), fill=(235, 230, 220))
        d.line([(ex - 36, cy - 38 + side * 4), (ex + 36, cy - 38 - side * 4)], fill=shade(hair, 0.7), width=13)
    d.polygon([(cx - 8, cy - 10), (cx + 14, cy + 72), (cx - 24, cy + 74)], fill=shade(skin, 1.15))
    d.polygon([(cx + 2, cy - 10), (cx + 30, cy + 74), (cx + 10, cy + 78)], fill=shade(skin, 0.6))
    d.line([(cx - 40, cy + 122), (cx + 38, cy + 121)], fill=(112, 52, 44), width=10)
    d.line([(cx - 26, cy + 136), (cx + 24, cy + 136)], fill=shade(skin, 0.78), width=8)
    if "beard" in style:
        d.polygon([(cx - 138, cy + 30), (cx - 96, cy + 108), (cx - 48, cy + 96), (cx + 48, cy + 96), (cx + 96, cy + 108),
                   (cx + 138, cy + 30), (cx + 104, cy + 230), (cx, cy + 330), (cx - 104, cy + 230)], fill=hair)
        d.line([(cx - 34, cy + 124), (cx + 32, cy + 124)], fill=(112, 52, 44), width=9)
    if "moustache" in style:
        d.polygon([(cx, cy + 84), (cx + 82, cy + 122), (cx + 44, cy + 126), (cx, cy + 110), (cx - 44, cy + 126), (cx - 82, cy + 122)], fill=hair)
    if "bald" in style:
        for side in (-1, 1):
            d.ellipse((cx + side * 126 - 34, cy - 100, cx + side * 126 + 34, cy + 40), fill=hair)
    else:
        d.pieslice((cx - 156, cy - 215, cx + 156, cy + 90), 178, 362, fill=hair)
        d.ellipse((cx - 118, cy - 128, cx + 118, cy + 40), fill=None)
        d.pieslice((cx - 118, cy - 112, cx + 118, cy + 30), 180, 360, fill=skin)
    if "glasses" in style:
        for side in (-1, 1):
            ex = cx + side * 56
            d.ellipse((ex - 42, cy - 42, ex + 42, cy + 36), outline=(196, 160, 84), width=6)
        d.line([(cx - 14, cy - 6), (cx + 14, cy - 6)], fill=(196, 160, 84), width=6)
    # Oil paint: soften, flatten into dabs, warp along noise, craquelure and varnish.
    img = img.filter(ImageFilter.GaussianBlur(3)).filter(ImageFilter.ModeFilter(13))
    tone = noise((w, h), 9, seed, 112, 146).filter(ImageFilter.GaussianBlur(2))
    img = ImageChops.overlay(img, Image.merge("RGB", (tone, tone, tone)))
    strokes = noise((w, h), 26, seed + 1, 108, 150)
    img = ImageChops.overlay(img, Image.merge("RGB", (strokes, strokes, strokes)))
    vignette = Image.new("L", (w, h), 95)
    ImageDraw.Draw(vignette).ellipse((-40, -60, w + 40, h + 40), fill=255)
    v = vignette.filter(ImageFilter.GaussianBlur(110))
    img = ImageChops.multiply(img, Image.merge("RGB", (v, v, v)))
    img = ImageChops.multiply(img, Image.new("RGB", (w, h), (255, 238, 205)))
    return img.resize(tuple(R["portrait_size"]), Image.LANCZOS)


PORTRAITS = [
    (11, (206, 160, 128), (196, 192, 184), (34, 30, 32), (38, 30, 22), {"beard", "moustache", "medal"}),
    (12, (216, 174, 146), (70, 42, 26), (44, 30, 46), (30, 36, 30), {"bun"}),
    (13, (198, 150, 118), (52, 40, 32), (52, 40, 28), (34, 28, 30), {"moustache", "glasses"}),
    (14, (214, 170, 142), (216, 212, 204), (30, 34, 44), (44, 34, 24), {"bald", "glasses", "robe"}),
    (15, (188, 134, 100), (30, 24, 22), (30, 40, 36), (40, 30, 26), {"beard", "moustache"}),
    (16, (222, 182, 156), (150, 92, 48), (26, 30, 48), (34, 30, 24), {"long", "medal"}),
    (17, (204, 158, 130), (120, 114, 108), (38, 26, 24), (26, 32, 36), {"moustache", "robe"}),
    (18, (170, 118, 86), (184, 180, 176), (40, 36, 44), (36, 32, 24), {"bun", "glasses", "robe"}),
]


# ---------- Concordat and maps ----------

def emblem(d, cx, cy, r, colour, hole):
    """The Concordat's sign: a cog wheel with a sword through it."""
    for i in range(12):
        a = math.radians(i * 30)
        p = [(cx + math.cos(a + o) * rr, cy + math.sin(a + o) * rr) for o, rr in ((-0.13, r * 0.9), (-0.09, r * 1.18), (0.09, r * 1.18), (0.13, r * 0.9))]
        d.polygon(p, fill=colour)
    d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=colour)
    d.ellipse((cx - r * 0.66, cy - r * 0.66, cx + r * 0.66, cy + r * 0.66), fill=hole)
    b = r * 0.13
    d.polygon([(cx - b, cy - r * 1.0), (cx + b, cy - r * 1.0), (cx + b * 0.8, cy + r * 1.75), (cx, cy + r * 2.05), (cx - b * 0.8, cy + r * 1.75)], fill=colour)
    d.rectangle((cx - r * 0.5, cy - r * 1.06, cx + r * 0.5, cy - r * 0.9), fill=colour)
    d.rectangle((cx - b * 0.7, cy - r * 1.5, cx + b * 0.7, cy - r * 1.0), fill=colour)
    d.ellipse((cx - b * 1.5, cy - r * 1.72, cx + b * 1.5, cy - r * 1.46), fill=colour)


def banner():
    w, h = R["banner"][2:]
    img = Image.new("RGB", (w, h), (118, 18, 16))
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, 44, h), fill=(20, 18, 18))
    d.rectangle((w - 44, 0, w, h), fill=(20, 18, 18))
    for x in (52, w - 58):
        d.rectangle((x, 0, x + 6, h), fill=(186, 146, 70))
    d.ellipse((w / 2 - 136, 262, w / 2 + 136, 534), fill=(20, 18, 18))
    emblem(d, w / 2, 385, 84, (206, 164, 82), (20, 18, 18))
    f = font("georgiab.ttf", 40)
    for i, line in enumerate(("ORDER", "IS", "REASON")):
        text_centre(d, (w / 2, 690 + i * 62), line, f, (214, 176, 96))
    weave = noise((w, h), 3, 5, 100, 156)
    return ImageChops.overlay(img, Image.merge("RGB", (weave,) * 3))


def coastline(seed, cx, cy, rx, ry, rough=0.28):
    rng = random.Random(seed)
    waves = [(rng.randint(2, 11), rng.uniform(0, 6.28), rng.uniform(0.3, 1.0)) for _ in range(7)]
    pts = []
    for i in range(160):
        a = 2 * math.pi * i / 160
        k = 1 + rough * sum(m * math.sin(n * a + p) / n for n, p, m in waves)
        pts.append((cx + math.cos(a) * rx * k, cy + math.sin(a) * ry * k))
    return pts


def wall_map():
    w, h = R["map"][2:]
    img = Image.new("RGB", (w, h), (150, 164, 150))
    d = ImageDraw.Draw(img)
    for i in range(1, 12):
        d.line([(i * w / 12, 0), (i * w / 12, h)], fill=(128, 142, 130), width=1)
        d.line([(0, i * h / 8), (w, i * h / 8)], fill=(128, 142, 130), width=1)
    lands = [coastline(3, 420, 380, 270, 210), coastline(8, 850, 330, 190, 170), coastline(21, 760, 610, 130, 70), coastline(33, 150, 640, 90, 60)]
    for pts in lands:
        d.line(pts + [pts[0]], fill=(96, 104, 84), width=9)
        d.polygon(pts, fill=(206, 188, 142))
    d.polygon(coastline(5, 500, 360, 130, 105, 0.2), fill=(186, 96, 74))          # the occupied region
    rng = random.Random(9)
    for _ in range(34):                                                          # hills
        x, y = rng.randint(230, 960), rng.randint(230, 500)
        d.line([(x - 9, y + 7), (x, y - 7), (x + 9, y + 7)], fill=(128, 104, 72), width=2)
    small, big, tiny = font("georgiai.ttf", 24), font("georgiab.ttf", 40), font("times.ttf", 20)
    centre = (505, 352)
    for i in range(9):                                                           # HELIOS mirror array and its rays
        a = math.radians(200 + i * 20)
        x, y = centre[0] + math.cos(a) * 215, centre[1] + math.sin(a) * 175
        d.line([(x, y), centre], fill=(170, 24, 20), width=3)
        d.ellipse((x - 10, y - 10, x + 10, y + 10), fill=(214, 172, 60), outline=(90, 20, 16), width=3)
    d.ellipse((centre[0] - 15, centre[1] - 15, centre[0] + 15, centre[1] + 15), fill=(150, 20, 18))
    d.text((centre[0] + 24, centre[1] + 6), "ACADEMY", font=small, fill=(40, 26, 20))
    for text, x, y in (("The Northern Marches", 760, 250), ("Free Ports", 720, 604), ("Occupied Territory", 380, 440)):
        d.text((x, y), text, font=small, fill=(52, 38, 28))
    d.rectangle((14, 14, w - 14, h - 14), outline=(64, 44, 30), width=6)
    d.rectangle((26, 26, w - 26, h - 26), outline=(64, 44, 30), width=2)
    d.rectangle((w / 2 - 300, 40, w / 2 + 300, 104), fill=(222, 206, 164), outline=(64, 44, 30), width=3)
    text_centre(d, (w / 2, 72), "PROJECT HELIOS", big, (110, 20, 18))
    d.text((44, h - 62), "Mirror stations: 9     Range: 400 km     GENERAL STAFF OF THE CONCORDAT", font=tiny, fill=(52, 38, 28))
    return aged(img, 40)


def aged(img, seed, amount=70):
    stain = noise(img.size, 60, seed, 255 - amount, 255)
    grain = noise(img.size, 3, seed + 1, 222, 255)
    tone = ImageChops.multiply(stain, grain)
    return ImageChops.multiply(img, Image.merge("RGB", (tone, tone.point(lambda v: int(v * 0.97)), tone.point(lambda v: int(v * 0.86)))))


def globe():
    w, h = R["globe"][2:]
    img = Image.new("RGB", (w, h), (84, 112, 116))
    d = ImageDraw.Draw(img)
    for seed, x, y, rx, ry in ((2, 110, 92, 62, 46), (6, 150, 176, 36, 44), (12, 300, 96, 88, 44), (19, 310, 170, 34, 34), (27, 430, 182, 32, 20)):
        d.polygon(coastline(seed, x, y, rx, ry), fill=(202, 178, 124), outline=(110, 88, 56))
    for i in range(1, 12):
        d.line([(i * w / 12, 0), (i * w / 12, h)], fill=(66, 88, 90), width=1)
    for i in range(1, 6):
        d.line([(0, i * h / 6), (w, i * h / 6)], fill=(66, 88, 90), width=1)
    return aged(img, 60, 50)


# ---------- papers, board, carpet ----------

def page(kind):
    w, h = R[kind][2:]
    s = 3
    img = Image.new("RGB", (w * s, h * s), (232, 222, 196))
    d = ImageDraw.Draw(img)
    rng = random.Random(len(kind) * 7)
    if kind == "decree":
        d.rectangle((12, 12, w * s - 12, h * s - 12), outline=(140, 24, 20), width=9)
        emblem(d, w * s / 2, 130, 48, (140, 24, 20), (232, 222, 196))
        text_centre(d, (w * s / 2, 300), "CURFEW", font("georgiab.ttf", 92), (140, 24, 20))
        for i, line in enumerate(("From 21:00 every night", "no student may leave", "the dormitories.", "Violators will be", "arrested.")):
            text_centre(d, (w * s / 2, 400 + i * 54), line, font("georgia.ttf", 40), (36, 28, 24))
        text_centre(d, (w * s / 2, 710), "By order: Col. KESSLER", font("georgiai.ttf", 34), (36, 28, 24))
    else:
        typed = kind == "typed"
        for i in range(17 if typed else 12):
            y = 90 + i * (36 if typed else 50)
            x = 60
            while x < w * s - 110:
                length = rng.randint(18, 84)
                if typed:
                    d.rectangle((x, y, x + length, y + 11), fill=(70, 62, 58))
                else:
                    d.line([(x + k, y + 9 * math.sin(k * 0.45 + rng.random())) for k in range(0, length, 3)], fill=(42, 48, 92), width=4)
                x += length + 16
    return aged(img.resize((w, h), Image.LANCZOS), 80 + len(kind), 40)


def chalk():
    w, h = R["chalk"][2:]
    s = 2
    layer = Image.new("L", (w * s, h * s), 0)
    d = ImageDraw.Draw(layer)
    hand, big = font("Inkfree.ttf", 58), font("Inkfree.ttf", 76)
    d.text((50, 30), "1/f = 1/u + 1/v", font=big, fill=235)
    d.text((560, 60), "v = f · λ", font=hand, fill=210)
    base = 330
    d.line([(60, base), (820, base)], fill=190, width=4)
    d.ellipse((330, base - 120, 380, base + 120), outline=235, width=5)
    for y in (-80, 0, 80):
        d.line([(70, base + y), (355, base + y)], fill=200, width=4)
        d.line([(355, base + y), (640, base)], fill=200, width=4)
    d.text((622, base + 14), "F", font=hand, fill=235)
    d.line([(60 + x, 520 - 42 * math.sin(x * 0.045) * math.exp(-((x - 380) / 230) ** 2) * 1.6) for x in range(0, 760, 4)], fill=225, width=5)
    dust = noise((w * s, h * s), 5, 3, 120, 255)
    layer = ImageChops.multiply(layer, dust)
    smear = noise((w * s, h * s), 90, 4, 0, 46)
    board = Image.new("RGB", (w * s, h * s), (30, 44, 38))
    board = Image.composite(Image.new("RGB", board.size, (120, 130, 124)), board, smear)
    return Image.composite(Image.new("RGB", board.size, (232, 232, 222)), board, layer).resize((w, h), Image.LANCZOS)


def carpet():
    w, h = R["carpet"][2:]
    img = Image.new("RGB", (w, h), (98, 20, 22))
    d = ImageDraw.Draw(img)
    gold, navy, cream = (182, 138, 66), (24, 30, 54), (206, 186, 146)
    d.rectangle((0, 0, 46, h), fill=navy)
    d.rectangle((w - 46, 0, w, h), fill=navy)
    for x in (50, w - 56):
        d.rectangle((x, 0, x + 6, h), fill=gold)
    # The pattern repeats every h / 8 so runners laid end to end join without a seam.
    step = h / 8
    for i in range(9):
        y = i * step
        for x in (23, w - 23):
            d.polygon([(x, y - 26), (x + 14, y), (x, y + 26), (x - 14, y)], fill=gold)
            d.polygon([(x, y - 12), (x + 7, y), (x, y + 12), (x - 7, y)], fill=(98, 20, 22))
        d.polygon([(w / 2, y - 50), (w / 2 + 112, y), (w / 2, y + 50), (w / 2 - 112, y)], outline=gold, fill=(70, 14, 18))
        d.polygon([(w / 2, y - 30), (w / 2 + 62, y), (w / 2, y + 30), (w / 2 - 62, y)], fill=navy, outline=cream)
        d.ellipse((w / 2 - 14, y - 14, w / 2 + 14, y + 14), fill=cream)
        for x in (110, w - 110):
            d.ellipse((x - 11, y + step / 2 - 11, x + 11, y + step / 2 + 11), fill=gold)
            d.ellipse((x - 5, y + step / 2 - 5, x + 5, y + step / 2 + 5), fill=navy)
    pile = noise((w, h), 2, 6, 92, 164)
    return ImageChops.overlay(img, Image.merge("RGB", (pile,) * 3))


def main():
    atlas = Image.new("RGB", (R["size"], R["size"]), (90, 80, 66))
    for (x, y), args in zip(R["portraits"], PORTRAITS):
        atlas.paste(portrait(*args), (x, y))
    for name, image in (("banner", banner()), ("map", wall_map()), ("globe", globe()), ("typed", page("typed")),
                        ("letter", page("letter")), ("decree", page("decree")), ("chalk", chalk()), ("carpet", carpet())):
        atlas.paste(image, tuple(R[name][:2]))
    OUT.parent.mkdir(parents=True, exist_ok=True)
    atlas.save(OUT, optimize=True)
    print(OUT, atlas.size, OUT.stat().st_size // 1024, "KB")


if __name__ == "__main__":
    main()
