"""Paints the landscape's small textures (REDESIGN_PLAN §5.4, §5.5) from scratch:

  foliage_atlas.png  1024 x 1024, RGBA (alpha = leaf shape): pine branch (left top), oak leaf cluster (right top),
                     bush twigs (left bottom), dry grass tuft (right bottom). Used on the trees' leaf cards.
  sky_beam.png       64 x 256, white, alpha fading along the length and to the sides: the city's searchlight beams.

Colours bleed outwards under the transparent pixels, so no dark fringe shows at the leaf edges.
Usage: python Tools/make_foliage_textures.py
"""
import math
import random
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

OUT = Path(__file__).resolve().parent.parent / "Assets" / "_Project" / "Art" / "Textures" / "Landscape"
S = 1024                       # each cell is painted at 1024 and scaled down to 512


def tint(rng, base, spread=0.22):
    k = 1 + rng.uniform(-spread, spread)
    return tuple(max(0, min(255, int(c * k))) for c in base) + (255,)


def leaf(d, x, y, length, angle, width, fill, vein):
    """A lobed oak-like leaf drawn as a polygon along its midrib."""
    ca, sa = math.cos(angle), math.sin(angle)
    left, right = [], []
    for i in range(13):
        t = i / 12
        w = width * math.sin(math.pi * min(1, t * 1.02)) ** 0.7 * (1 + 0.28 * math.sin(t * 20))
        px, py = x + ca * length * t, y + sa * length * t
        left.append((px - sa * w, py + ca * w))
        right.append((px + sa * w, py - ca * w))
    d.polygon(left + right[::-1], fill=fill)
    d.line([(x, y), (x + ca * length * 0.92, y + sa * length * 0.92)], fill=vein, width=3)


def pine(rng):
    img = Image.new("RGBA", (S, S))
    d = ImageDraw.Draw(img)
    # The branch grows from the bottom middle (the trunk) to the top; needles on both sides of every twig.
    def twig(x0, y0, x1, y1, needle):
        n = int(math.hypot(x1 - x0, y1 - y0) / 7)
        a = math.atan2(y1 - y0, x1 - x0)
        for i in range(n):
            t = i / n
            x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            for side in (-1, 1):
                b = a + side * rng.uniform(0.5, 0.95)
                l = needle * rng.uniform(0.7, 1.1) * (1 - 0.45 * t)
                d.line([(x, y), (x + math.cos(b) * l, y + math.sin(b) * l)], fill=tint(rng, (52, 78, 48)), width=6)
        d.line([(x0, y0), (x1, y1)], fill=(66, 48, 34, 255), width=9)
    for i in range(9):
        y = S - 40 - i * 98
        reach = (S * 0.47) * (1 - i / 10.5)
        for side in (-1, 1):
            twig(S / 2, y, S / 2 + side * reach, y - reach * 0.62 - 20, 62)
    twig(S / 2, S - 5, S / 2, 30, 70)
    return img


def cluster(rng, base, count, length, width):
    img = Image.new("RGBA", (S, S))
    d = ImageDraw.Draw(img)
    for i in range(7):
        a = -math.pi / 2 + rng.uniform(-1.5, 1.5)
        d.line([(S / 2, S * 0.62), (S / 2 + math.cos(a) * 330, S * 0.62 + math.sin(a) * 330)], fill=(70, 52, 36, 255), width=8)
    for i in range(count):
        r, a = S * 0.36 * math.sqrt(rng.random()), rng.uniform(0, 2 * math.pi)
        x, y = S / 2 + math.cos(a) * r, S * 0.5 + math.sin(a) * r
        shade = 0.62 + 0.5 * i / count                       # later leaves lie on top and are lighter
        fill = tint(rng, tuple(int(c * shade) for c in base), 0.14)
        leaf(d, x, y, length * rng.uniform(0.75, 1.15), a + rng.uniform(-0.9, 0.9), width, fill, tuple(int(c * 0.7) for c in fill[:3]) + (255,))
    return img


def grass(rng):
    img = Image.new("RGBA", (S, S))
    d = ImageDraw.Draw(img)
    for i in range(150):
        x = S / 2 + rng.gauss(0, S * 0.17)
        lean, h = rng.gauss(0, 150) + (x - S / 2) * 0.5, rng.uniform(380, 900)
        pts = [(x + lean * t * t, S - h * t) for t in (k / 8 for k in range(9))]
        for k in range(8):
            d.line(pts[k:k + 2], fill=tint(rng, (96, 98, 58), 0.3), width=max(2, int(13 * (1 - k / 8))))
    return img


def bleed(img):
    """Spread the leaf colours into the transparent area (alpha untouched)."""
    base = img.copy()
    for radius in (4, 10, 24, 60):
        blurred = img.filter(ImageFilter.GaussianBlur(radius))
        r, g, b, a = blurred.split()
        un = Image.merge("RGB", [Image.eval(c, lambda v: v) for c in (r, g, b)])
        px = Image.new("RGBA", img.size)
        px.paste(un, (0, 0))
        mask = Image.eval(a, lambda v: 255 if v > 6 else 0)
        # un-premultiply: brighten the blurred colour by 1 / alpha
        data = [(min(255, p[0] * 255 // max(1, q)), min(255, p[1] * 255 // max(1, q)), min(255, p[2] * 255 // max(1, q)))
                for p, q in zip(un.getdata(), a.getdata())]
        un.putdata(data)
        solid = Image.eval(base.split()[3], lambda v: 255 if v > 0 else 0)
        rgb = base.convert("RGB")
        rgb.paste(un, (0, 0), Image.composite(Image.new("L", img.size, 0), mask, solid))
        base = Image.merge("RGBA", (*rgb.split(), Image.composite(Image.new("L", img.size, 255), mask, solid)))
    return Image.merge("RGBA", (*base.split()[:3], img.split()[3]))


def main():
    rng = random.Random(17)
    cells = [pine(rng), cluster(rng, (74, 88, 46), 120, 190, 44), cluster(rng, (58, 78, 44), 170, 120, 26), grass(rng)]
    atlas = Image.new("RGBA", (1024, 1024), (60, 74, 44, 0))
    for i, cell in enumerate(cells):
        small = cell.convert("RGBa").resize((512, 512), Image.LANCZOS).convert("RGBA")
        atlas.paste(bleed(small), ((i % 2) * 512, (i // 2) * 512))
    OUT.mkdir(parents=True, exist_ok=True)
    atlas.save(OUT / "foliage_atlas.png", optimize=True)
    beam = Image.new("RGBA", (64, 256))
    beam.putdata([(255, 255, 255, int(255 * (math.sin(math.pi * (x + 0.5) / 64) ** 2) * ((y + 0.5) / 256) ** 1.6)) for y in range(256) for x in range(64)])
    beam.save(OUT / "sky_beam.png")
    print("foliage_atlas.png", (OUT / "foliage_atlas.png").stat().st_size // 1024, "KB")


if __name__ == "__main__":
    main()
