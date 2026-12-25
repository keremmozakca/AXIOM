"""The lecture blackboard, the two courtyard flags (INNOVATION_PLAN I10) and AXIOM's own flag for the closing film (P5).

  blackboard.png       chalk drawings and formulas on slate: the lens (1/f = 1/u + 1/v) on the left, the string and its resonance
                       (f = v / 2L) in the middle; the right side stays free for the controls, which are text in the scene.
  blackboard_glow.png  the same strokes in warm chalk with a ring round them; ChalkHighlight fades them in while Lenz speaks.
  chalk_grain.png      the grain of the chalk letters.
  flag_concordat.png, flag_academy.png, flag_axiom.png

The board is 8 x 2.5 m, positions below are metres from its top left corner. Everything is invented; the letters are
La Belle Aurore (OFL). Usage: python Tools/make_board_and_flags.py   (writes Assets/_Project/Art/Textures/Props)
"""
import math
import random

from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

from make_interior_atlas import ROOT, emblem, noise

OUT = ROOT / "Assets" / "_Project" / "Art" / "Textures" / "Props"
HAND = str(ROOT / "Assets" / "_Project" / "Art" / "UI" / "Fonts" / "LaBelleAurore.ttf")
PX = 768                       # pixels per metre while drawing
SIZE = (8 * PX, int(2.5 * PX))


class Chalk:
    """A hand with a piece of chalk: slightly shaky lines on a black mask."""

    def __init__(self):
        self.mask = Image.new("L", SIZE, 0)
        self.draw = ImageDraw.Draw(self.mask)
        self.rng = random.Random(7)

    def path(self, points, width=0.013, strength=225):
        shaky = [((x + self.rng.uniform(-1, 1) * 0.0022) * PX, (y + self.rng.uniform(-1, 1) * 0.0022) * PX) for x, y in points]
        self.draw.line(shaky, fill=strength, width=int(width * 1.25 * PX), joint="curve")

    def line(self, a, b, width=0.013, strength=225, dash=0.0):
        length = math.dist(a, b)
        at = lambda d: (a[0] + (b[0] - a[0]) * d / length, a[1] + (b[1] - a[1]) * d / length)
        if dash:
            d = 0.0
            while d < length:
                self.path([at(d), at(min(length, d + dash))], width, strength)
                d += dash * 1.8
        else:
            steps = max(2, int(length / 0.06))
            self.path([at(length * i / steps) for i in range(steps + 1)], width, strength)

    def arrow(self, a, b, width=0.013, head=0.055):
        self.line(a, b, width)
        angle = math.atan2(b[1] - a[1], b[0] - a[0])
        for turn in (2.6, -2.6):
            self.line(b, (b[0] + math.cos(angle + turn) * head, b[1] + math.sin(angle + turn) * head), width)

    def curve(self, f, a, b, width=0.013, steps=60):
        self.path([f(a + (b - a) * i / steps) for i in range(steps + 1)], width)

    def dot(self, x, y, r):
        self.draw.ellipse(((x - r) * PX, (y - r) * PX, (x + r) * PX, (y + r) * PX), fill=235)

    def text(self, x, y, words, size, bold=0.0055):
        """Centred on x, y. F and L are drawn by hand: in the font's loops nobody recognises them."""
        if words in ("F", "L", "2L"):
            if words == "2L":
                self.text(x - size * 0.3, y, "2", size, bold)
                x += size * 0.32
            h, w = size * 0.34, size * 0.4
            self.line((x - w / 2, y - h), (x - w / 2, y + h), 0.012 + size * 0.02)
            for at, reach in (((h, 1),) if words != "F" else ((-h, 1), (-h * 0.05, 0.75))):
                self.line((x - w / 2, y + at), (x - w / 2 + w * reach, y + at), 0.012 + size * 0.02)
            return
        font = ImageFont.truetype(HAND, int(size * PX))
        self.draw.text((x * PX, y * PX), words, font=font, fill=240, anchor="mm", stroke_width=int(bold * PX), stroke_fill=240)

    def fraction(self, x, y, top, bottom, size=0.34):
        self.text(x, y - size * 0.52, top, size)
        self.line((x - size * 0.46, y), (x + size * 0.46, y), 0.017)
        self.text(x, y + size * 0.55, bottom, size)

    def ring(self, x, y, rx, ry):
        """A quick loop round something, not quite closed."""
        self.curve(lambda t: (x + math.cos(t) * rx * (1 + 0.012 * t), y + math.sin(t) * ry * (1 + 0.015 * t)), -2.0, 4.7, 0.02, 90)


def equals(c, x, y, w=0.1):
    for d in (-0.03, 0.03):
        c.line((x - w / 2, y + d), (x + w / 2, y + d), 0.017)


def plus(c, x, y, r=0.06):
    c.line((x - r, y), (x + r, y), 0.017)
    c.line((x, y - r), (x, y + r), 0.017)


def lens(c):
    """A real construction: f = 0.46, u = 1.15, so v = 0.767 and the picture is 2/3 as big, upside down."""
    f, u, v, h, x, y = 0.46, 1.15, 0.7667, 0.40, 1.42, 0.72
    c.line((0.14, y), (2.62, y), 0.009, 170)
    for side in (-1, 1):
        c.curve(lambda t: (x + side * 0.075 * (1 - t * t), y + 0.52 * t), -1, 1, 0.015)
    c.arrow((x - u, y), (x - u, y - h), 0.02)
    c.arrow((x + v, y), (x + v, y + h * v / u), 0.02)
    c.line((x - u, y - h), (x, y - h))
    c.line((x, y - h), (x + v * 1.18, y - h + h / f * v * 1.18))
    c.line((x - u, y - h), (x + v * 1.18, y + h * 1.18 * v / u))
    for side in (-1, 1):
        c.dot(x + side * f, y, 0.017)
        c.text(x + side * f + 0.02, y + (0.14 if side < 0 else -0.13), "F", 0.17)
    base = y + 0.62
    for a, b, name in ((x - u, x, "u"), (x, x + v, "v")):
        c.line((a, base - 0.05), (a, base + 0.05), 0.01)
        c.line((b, base - 0.05), (b, base + 0.05), 0.01)
        c.line((a, base), ((a + b) / 2 - 0.08, base), 0.01, 190)
        c.line(((a + b) / 2 + 0.08, base), (b, base), 0.01, 190)
        c.text((a + b) / 2, base - 0.01, name, 0.18)


def lens_formula(c):
    y = 1.93
    c.fraction(0.72, y, "1", "f")
    equals(c, 1.03, y)
    c.fraction(1.36, y, "1", "u")
    plus(c, 1.68, y)
    c.fraction(2.0, y, "1", "v")


def resonance(c):
    """A string between two pegs in its first natural frequency: half a wave fits on the length L."""
    a, b, y = 3.12, 4.62, 0.92
    for x in (a, b):
        c.line((x, y - 0.17), (x, y + 0.17), 0.024)
    swing = lambda side: (lambda t: (a + (b - a) * t, y - side * 0.2 * math.sin(math.pi * t)))
    c.curve(swing(1), 0, 1, 0.017)
    for i in range(0, 20, 2):
        c.curve(swing(-1), i / 20, (i + 1.1) / 20, 0.012, 6)
    c.line((a, y), (b, y), 0.008, 140, 0.04)
    base = y + 0.33
    c.arrow(((a + b) / 2 - 0.1, base), (a, base), 0.01, 0.04)
    c.arrow(((a + b) / 2 + 0.1, base), (b, base), 0.01, 0.04)
    c.text((a + b) / 2, base, "L", 0.18)


def resonance_formula(c):
    y = 1.73
    c.text(3.48, y - 0.02, "f", 0.36)
    equals(c, 3.76, y)
    c.fraction(4.14, y, "v", "2L", 0.32)


def therefore(c):
    for dx, dy in ((0, -0.075), (-0.085, 0.07), (0.085, 0.07)):
        c.dot(3.87 + dx, 2.3 + dy, 0.03)


def rules(c):
    c.line((2.84, 0.14), (2.86, 2.36), 0.011, 150)
    c.line((4.9, 0.14), (4.88, 2.36), 0.011, 150)
    c.line((3.12, 0.5), (4.62, 0.49), 0.013)
    c.line((5.35, 0.5), (7.45, 0.495), 0.013)


def layer(*parts):
    c = Chalk()
    for part in parts:
        part(c)
    return ImageChops.multiply(c.mask, noise(SIZE, 5, 3, 130, 255))


def board():
    chalk = layer(lens, lens_formula, resonance, resonance_formula, therefore, rules)
    slate = Image.new("RGB", SIZE, (52, 74, 63))
    # What a sponge leaves: broad pale strokes and the ghost of an older lecture.
    wiped = Image.new("L", SIZE, 0)
    d = ImageDraw.Draw(wiped)
    rng = random.Random(11)
    for _ in range(46):
        x, y = rng.uniform(0, SIZE[0]), rng.uniform(0, SIZE[1])
        d.line([(x, y), (x + rng.uniform(500, 1500), y + rng.uniform(-260, 260))], fill=rng.randint(12, 38), width=rng.randint(60, 150))
    wiped = ImageChops.multiply(wiped.filter(ImageFilter.GaussianBlur(26)), noise(SIZE, 40, 4, 90, 255))
    ghost = Chalk()
    for x, y, words in ((6.2, 0.9, "E = h v"), (6.6, 1.7, "sin a = n sin b"), (1.6, 1.4, "c = 299 792")):
        ghost.text(x, y, words, 0.3)
    slate = Image.composite(Image.new("RGB", SIZE, (150, 158, 150)), slate, wiped)
    slate = Image.composite(Image.new("RGB", SIZE, (150, 158, 150)), slate, ghost.mask.filter(ImageFilter.GaussianBlur(9)).point(lambda v: v // 14))
    halo = chalk.filter(ImageFilter.GaussianBlur(7)).point(lambda v: v // 5)
    slate = Image.composite(Image.new("RGB", SIZE, (190, 195, 188)), slate, halo)
    return Image.composite(Image.new("RGB", SIZE, (236, 235, 224)), slate, chalk).resize((4096, 1024), Image.LANCZOS)


def glow():
    def marks(c):
        lens_formula(c)
        c.ring(1.36, 1.93, 1.02, 0.44)
        resonance(c)
        resonance_formula(c)
        c.ring(3.87, 1.73, 0.72, 0.42)
        corners = [(4.98, 0.08), (7.93, 0.08), (7.93, 2.42), (4.98, 2.42)]
        for i in range(4):
            c.line(corners[i], corners[(i + 1) % 4], 0.02)

    strokes = layer(marks)
    halo = strokes.filter(ImageFilter.GaussianBlur(30)).point(lambda v: min(255, int(v * 1.3)))
    alpha = ImageChops.lighter(strokes, halo).resize((2048, 512), Image.LANCZOS)
    image = Image.new("RGB", alpha.size, (255, 214, 128))
    image.putalpha(alpha)
    return image


# ---------- flags, 3:2, drawn 1536 x 1024 ----------

W, H = 1536, 1024


def cloth(image):
    weave = noise((W, H), 3, 5, 104, 152)
    return ImageChops.overlay(image, Image.merge("RGB", (weave,) * 3)).resize((1024, 1024), Image.LANCZOS)


def concordat():
    """Red, with an iron band in the middle and the cog and sword on it."""
    image = Image.new("RGB", (W, H), (128, 20, 20))
    d = ImageDraw.Draw(image)
    d.rectangle((W * 0.3, 0, W * 0.7, H), fill=(36, 38, 42))
    for x in (W * 0.3, W * 0.7):
        d.rectangle((x - 9, 0, x + 9, H), fill=(150, 156, 164))
    emblem(d, W / 2, H * 0.45, 178, (196, 202, 208), (36, 38, 42))
    return cloth(image)


def academy():
    """Navy with a brass edge: an open book, a lens that bends three rays, and the sign for "therefore"."""
    navy, brass, cream = (24, 34, 74), (206, 164, 88), (236, 226, 198)
    image = Image.new("RGB", (W, H), navy)
    d = ImageDraw.Draw(image)
    d.rectangle((34, 34, W - 34, H - 34), outline=brass, width=16)
    d.rectangle((66, 66, W - 66, H - 66), outline=brass, width=5)
    x = W / 2
    # The shield.
    half, top, side = 300, 118, 560
    shield = [(x - half, top), (x + half, top), (x + half, side)]
    shield += [(x + half * math.cos(t), side + 350 * math.sin(t)) for t in [math.pi / 2 * i / 20 for i in range(21)]]
    shield += [(x - half * math.cos(t), side + 350 * math.sin(t)) for t in [math.pi / 2 * (20 - i) / 20 for i in range(21)]]
    d.polygon(shield, fill=(17, 24, 54))
    d.line(shield + shield[:2], fill=brass, width=16, joint="curve")
    for dx, dy in ((0, -34), (-42, 34), (42, 34)):
        d.ellipse((x + dx - 21, 212 + dy - 21, x + dx + 21, 212 + dy + 21), fill=brass)
    # The lens and its rays.
    y = 420
    for dy in (-62, 0, 62):
        d.line([(x - 236, y + dy), (x, y + dy), (x + 216, y)], fill=cream, width=9)
    lens_shape = [(x + s * 42 * (1 - t * t), y + 112 * t) for s, ts in ((1, range(-10, 11)), (-1, range(10, -11, -1))) for t in [i / 10 for i in ts]]
    d.polygon(lens_shape, fill=(150, 190, 214))
    d.line(lens_shape + lens_shape[:1], fill=brass, width=9)
    # The open book.
    y = 700
    for s in (-1, 1):
        leaf = [(x, y - 62), (x + s * 70, y - 92), (x + s * 205, y - 74), (x + s * 205, y + 66), (x + s * 70, y + 48), (x, y + 80)]
        d.polygon(leaf, fill=cream)
        d.line(leaf + leaf[:1], fill=brass, width=9, joint="curve")
        for row in range(4):
            d.line([(x + s * 40, y - 40 + row * 28), (x + s * 178, y - 44 + row * 28)], fill=(120, 108, 92), width=5)
    return cloth(image)


def axiom():
    """A bed sheet dyed black, the sign for "therefore" painted on it by hand in gold; paint has run down from the dots."""
    rng = random.Random(4213)
    image = Image.new("RGB", (W, H), (20, 21, 27))
    d = ImageDraw.Draw(image)
    x, y, gold = W / 2, H * 0.47, (226, 178, 84)
    for dx, dy in ((0, -205), (-205, 150), (205, 150)):
        rim = []
        for i in range(48):
            t, r = 2 * math.pi * i / 48, 112 + rng.uniform(-5, 5)
            rim.append((x + dx + r * math.cos(t), y + dy + r * math.sin(t)))
        d.polygon(rim, fill=gold)
        for _ in range(3):
            at, long = x + dx + rng.uniform(-70, 70), rng.uniform(60, 150)
            d.line([(at, y + dy + 60), (at, y + dy + 100 + long)], fill=gold, width=9)
            d.ellipse((at - 8, y + dy + 92 + long, at + 8, y + dy + 112 + long), fill=gold)
    streaks = noise((W, H), 6, 9, 96, 160)
    return cloth(ImageChops.overlay(image, Image.merge("RGB", (streaks,) * 3)))


def main():
    grain = Image.new("RGB", (128, 128), (255, 255, 255))
    grain.putalpha(ImageChops.lighter(noise((128, 128), 2, 9, 60, 255), noise((128, 128), 7, 10, 120, 255)))
    for name, image in (("blackboard", board()), ("blackboard_glow", glow()), ("chalk_grain", grain),
                        ("flag_concordat", concordat()), ("flag_academy", academy()),
                        ("flag_axiom", axiom())):
        image.save(OUT / f"{name}.png", optimize=True)
        print(name, image.size, (OUT / f"{name}.png").stat().st_size // 1024, "KB")


if __name__ == "__main__":
    main()
