"""Draws the icon of the game (Assets/_Project/Art/UI/AppIcon/AppIcon.png, 1024 x 1024, used in Player Settings > Default Icon).
Middle: AXIOM's porcelain mask under a dark hood (Tools/icon/axiom_portrait.png, rendered in Blender from the game's own model;
        the hood was made for this picture, in the game he wears a high collar).
Behind: AXIOM's sign for "therefore" as three seals of melted gold, the lit clock face of the tower and the city at night.
Bottom: a low strip of the Concordat's banner as it hangs in the game: wine red, black hems, gold lines, the cog and sword on black.
The gold is a height map (rounded shapes with drips) that is lit here, so it needs no 3D program.
Run: python Tools/make_app_icon.py   (needs Pillow and numpy)"""
import math
import random
from pathlib import Path

import numpy as np
from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parent.parent
FONT = str(ROOT / "Assets" / "_Project" / "Art" / "UI" / "Fonts" / "Cinzel-Bold.ttf")
PORTRAIT = ROOT / "Tools" / "icon" / "axiom_portrait.png"
OUT = ROOT / "Assets" / "_Project" / "Art" / "UI" / "AppIcon" / "AppIcon.png"

S = 1536                                       # drawn larger, then made smaller
GOLD, WINE, IRON = (222, 176, 88), (128, 20, 20), (18, 16, 17)
DOTS = ((0.5, 0.152, 2), (0.165, 0.505, 3), (0.835, 0.505, 3))   # centre x, y and number of drips
RADIUS = 0.108
PORTRAIT_SCALE, PORTRAIT_X, PORTRAIT_Y = 0.84, 0.093, 0.155   # size and top left corner of the portrait
STRIP_Y, STRIP_HALF, SEAL = 0.888, 0.054, 0.09  # centre and half height of the strip, radius of the seal

ys, xs = np.mgrid[0:S, 0:S].astype(np.float32) / S


# ---------- the night behind the sign ----------

def smooth(edge0, edge1, x):
    t = np.clip((x - edge0) / (edge1 - edge0), 0, 1)
    return t * t * (3 - 2 * t)


def background():
    cx, cy = 0.5, 0.45
    r, a = np.hypot(xs - cx, ys - cy), np.arctan2(ys - cy, xs - cx)
    light = np.exp(-(r / 0.30) ** 2)
    rays = (0.5 + 0.5 * np.sin(a * 17 + 1.3)) * (0.5 + 0.5 * np.sin(a * 29 + 4)) * np.exp(-(r / 0.46) ** 2)
    image = np.stack([8 + 12 * (1 - ys), 14 + 20 * (1 - ys), 40 + 44 * (1 - ys)], -1)
    image += light[..., None] * np.array([176, 104, -10]) + rays[..., None] * np.array([120, 74, 4])
    image *= (1 - 0.55 * smooth(0.45, 0.78, np.hypot(xs - 0.5, ys - 0.45)))[..., None]
    image = Image.fromarray(np.clip(image, 0, 255).astype(np.uint8))

    # The clock face: two rings, spokes and hour marks, as on the tower.
    face = Image.new("L", (S, S), 0)
    d = ImageDraw.Draw(face)
    for radius, width in ((0.405, 0.012), (0.335, 0.005), (0.13, 0.006)):
        box = [(cx - radius) * S, (cy - radius) * S, (cx + radius) * S, (cy + radius) * S]
        d.ellipse(box, outline=255, width=int(width * S))
    for i in range(12):
        t = i * math.pi / 6
        p = [(cx + math.cos(t) * q) * S for q in (0.13, 0.335)], [(cy + math.sin(t) * q) * S for q in (0.13, 0.335)]
        d.line([(p[0][0], p[1][0]), (p[0][1], p[1][1])], fill=150, width=int(0.004 * S))
        d.line([((cx + math.cos(t) * q) * S, (cy + math.sin(t) * q) * S) for q in (0.35, 0.392)], fill=255, width=int(0.013 * S))
    image.paste((255, 196, 96), mask=face.filter(ImageFilter.GaussianBlur(S * 0.012)).point(lambda v: int(v * 0.35)))
    image.paste((246, 190, 98), mask=face.point(lambda v: int(v * 0.42)))
    return image


def city(image):
    rng = random.Random(1897)
    d = ImageDraw.Draw(image)
    for layer, (base, colour) in enumerate((((0.715), (30, 26, 48)), ((0.765), (9, 10, 22)))):
        x = -0.02
        while x < 1.02:
            w, top = rng.uniform(0.05, 0.08), base + rng.uniform(-0.035, 0.03)
            d.rectangle((x * S, top * S, (x + w) * S, S), fill=colour)
            if rng.random() < 0.45:              # a spire
                d.polygon([((x + w * 0.2) * S, top * S), ((x + w * 0.5) * S, (top - rng.uniform(0.07, 0.11)) * S), ((x + w * 0.8) * S, top * S)], fill=colour)
            else:                                # a gable
                d.polygon([(x * S, top * S), ((x + w * 0.5) * S, (top - 0.03) * S), ((x + w) * S, top * S)], fill=colour)
            if layer == 1:
                for _ in range(3):
                    wx, wy = x + rng.uniform(0.012, w - 0.016), top + rng.uniform(0.008, 0.05)
                    d.rectangle((wx * S, wy * S, (wx + 0.006) * S, (wy + 0.010) * S), fill=(255, 196, 92))
            x += w
    return image


# ---------- the sign ----------

def sign_distance():
    """How far each point is inside the sign (negative = outside), as a share of the icon. Drops and drips melt into each other."""
    lengths = {2: (0.05, 0.05), 3: (0.045, 0.10, 0.03)}
    result = np.full((S, S), -1, np.float32)

    def melt(a, b, k):
        h = np.clip(0.5 + 0.5 * (a - b) / k, 0, 1)
        return b + (a - b) * h + k * h * (1 - h)

    for cx, cy, drips in DOTS:
        a = np.arctan2(ys - cy, xs - cx)
        blob = RADIUS * (1 + 0.012 * np.sin(3 * a + cx * 9) + 0.008 * np.sin(5 * a + cy * 7)) - np.hypot(xs - cx, ys - cy)
        for i in range(drips):
            x = cx + RADIUS * (-0.62 + 1.24 * (i + 0.5) / drips) * (1 if cx <= 0.5 else -1)
            end, thick = cy + RADIUS + lengths[drips][i], 0.0115 if i != 2 else 0.0095
            t = np.clip((ys - cy) / (end - cy), 0, 1)
            drip = thick * (0.85 + 0.45 * t ** 6) - np.hypot(xs - x, ys - (cy + t * (end - cy)))
            blob = melt(blob, drip, 0.020)
        result = np.maximum(result, blob)
    return result


def soften(field, sigma):
    """Gaussian blur of a height map (Pillow only blurs 8-bit pictures, which would show steps in the light)."""
    fy, fx = np.fft.fftfreq(S)[:, None], np.fft.rfftfreq(S)[None, :]
    return np.fft.irfft2(np.fft.rfft2(field) * np.exp(-2 * (math.pi * sigma * S) ** 2 * (fx ** 2 + fy ** 2)), (S, S)).astype(np.float32)


def molten_gold(distance):
    rim = RADIUS * 0.5                            # round at the edge, nearly flat in the middle, like sealing wax
    t = np.clip(distance / rim, 0, 1)
    height = rim * np.sqrt(np.clip(1 - (1 - t) ** 2, 0, 1)) * 0.85 + 0.10 * np.maximum(distance, 0)
    centre = smooth(0.55, 1.0, t)               # the middle of a drop needs more softening than its edge and the thin drips
    height = soften(height, 0.0045) * (1 - centre) + soften(height, 0.014) * centre
    dy, dx = np.gradient(height, 1 / S)
    n = np.stack([-dx, -dy, np.ones_like(dx)], -1)
    n /= np.linalg.norm(n, axis=-1, keepdims=True)

    # What the metal mirrors: a warm sky above, a dark horizon, light from the street below, the cool moon at the right edge.
    up, side = -n[..., 1], n[..., 0]
    shade = 0.30 + 0.52 * smooth(-0.15, 0.75, up) - 0.24 * np.exp(-((up + 0.18) / 0.16) ** 2) + 0.24 * smooth(0.35, 0.9, -up)
    key = np.array([-0.45, -0.62, 0.64], np.float32)
    lit = np.clip((n * key).sum(-1), 0, 1)
    shade = shade * 0.75 + 0.42 * lit
    ramp = np.array([[46, 20, 6], [128, 70, 18], [212, 148, 48], [250, 208, 112], [255, 246, 206]], np.float32)
    at = np.clip(shade, 0, 1) * (len(ramp) - 1)
    low = np.clip(at.astype(int), 0, len(ramp) - 2)
    colour = ramp[low] + (ramp[low + 1] - ramp[low]) * (at - low)[..., None]
    colour += (np.clip(lit, 0, 1) ** 38)[..., None] * np.array([150, 140, 110])
    colour += (smooth(0.62, 0.95, side) * 0.55)[..., None] * np.array([40, 74, 130])
    return Image.fromarray(np.clip(colour, 0, 255).astype(np.uint8))


# ---------- the strip ----------

def emblem(d, cx, cy, r, colour, hole):
    """The Concordat's sign, as in make_interior_atlas.py: a cog wheel with a sword through it."""
    for i in range(12):
        a = math.radians(i * 30)
        d.polygon([(cx + math.cos(a + o) * q, cy + math.sin(a + o) * q)
                   for o, q in ((-0.13, r * 0.9), (-0.09, r * 1.2), (0.09, r * 1.2), (0.13, r * 0.9))], fill=colour)
    d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=colour)
    d.ellipse((cx - r * 0.66, cy - r * 0.66, cx + r * 0.66, cy + r * 0.66), fill=hole)
    b = r * 0.14
    d.polygon([(cx - b, cy - r), (cx + b, cy - r), (cx + b * 0.8, cy + r * 1.35), (cx, cy + r * 1.62), (cx - b * 0.8, cy + r * 1.35)], fill=colour)
    d.rectangle((cx - r * 0.5, cy - r * 1.12, cx + r * 0.5, cy - r * 0.92), fill=colour)
    d.rectangle((cx - b * 0.7, cy - r * 1.45, cx + b * 0.7, cy - r), fill=colour)
    d.ellipse((cx - b * 1.5, cy - r * 1.68, cx + b * 1.5, cy - r * 1.42), fill=colour)


def strip(image):
    y, half = STRIP_Y * S, STRIP_HALF * S
    cloth = Image.new("RGB", (S, S), WINE)
    d = ImageDraw.Draw(cloth)
    hem, line = half * 0.20, half * 0.075
    for s in (-1, 1):
        d.rectangle((0, min(y + s * half, y + s * (half - hem)), S, max(y + s * half, y + s * (half - hem))), fill=IRON)
        at = y + s * (half - hem - line)
        d.rectangle((0, at - line, S, at + line), fill=GOLD)
    font = ImageFont.truetype(FONT, int(S * 0.058))
    for x, words in ((0.225, "ORDER IS"), (0.775, "REASON")):
        d.text((x * S, y), words, font=font, fill=GOLD, anchor="mm")
    weave = Image.fromarray(np.random.default_rng(3).integers(96, 160, (S // 3, S // 3), dtype=np.uint8)).resize((S, S), Image.BICUBIC)
    cloth = ImageChops.overlay(cloth, Image.merge("RGB", (weave,) * 3))
    folds = 0.96 + 0.16 * np.sin(xs * 15 + 0.6) + 0.07 * np.sin(xs * 37 + ys * 9)
    cloth = Image.fromarray(np.clip(np.asarray(cloth, np.float32) * folds[..., None], 0, 255).astype(np.uint8))

    mask = Image.new("L", (S, S), 0)
    ImageDraw.Draw(mask).rectangle((0, y - half, S, y + half), fill=255)
    seal = Image.new("L", (S, S), 0)
    r = SEAL * S
    ImageDraw.Draw(seal).ellipse((S / 2 - r, y - r, S / 2 + r, y + r), fill=255)
    both = ImageChops.lighter(mask, seal)
    image.paste((0, 0, 0), mask=ImageChops.offset(both, 0, int(S * 0.006)).filter(ImageFilter.GaussianBlur(S * 0.014)).point(lambda v: int(v * 0.8)))
    image.paste(cloth, mask=mask)

    d = ImageDraw.Draw(image)
    d.ellipse((S / 2 - r, y - r, S / 2 + r, y + r), fill=GOLD)
    q = r * 0.93
    d.ellipse((S / 2 - q, y - q, S / 2 + q, y + q), fill=IRON)
    emblem(d, S / 2, y, r * 0.52, GOLD, IRON)
    return image


def portrait(image):
    size = int(PORTRAIT_SCALE * S)
    layer = Image.new("RGBA", (S, S))
    layer.paste(Image.open(PORTRAIT).convert("RGBA").resize((size, size), Image.LANCZOS), (int(PORTRAIT_X * S), int(PORTRAIT_Y * S)))
    alpha = layer.getchannel("A")
    image.paste((3, 3, 10), mask=alpha.filter(ImageFilter.GaussianBlur(S * 0.02)).point(lambda v: int(v * 0.8)))
    image.paste(layer.convert("RGB"), mask=alpha)
    fade = Image.fromarray((smooth(STRIP_Y - 0.11, STRIP_Y, ys) * 235).astype(np.uint8))   # into the dark behind and below the strip
    image.paste((9, 9, 18), mask=fade)
    return image


def main():
    image = city(background())
    distance = sign_distance()
    inside = Image.fromarray((np.clip(distance * S / 1.5 + 0.5, 0, 1) * 255).astype(np.uint8))
    image.paste((255, 168, 60), mask=inside.filter(ImageFilter.GaussianBlur(S * 0.035)).point(lambda v: int(v * 0.42)))
    image.paste((4, 4, 12), mask=ImageChops.offset(inside, int(S * 0.006), int(S * 0.012)).filter(ImageFilter.GaussianBlur(S * 0.012)).point(lambda v: int(v * 0.75)))
    image.paste(molten_gold(distance), mask=inside)
    image = strip(portrait(image))

    shape = Image.new("L", (S, S), 0)
    ImageDraw.Draw(shape).rounded_rectangle((0, 0, S - 1, S - 1), radius=S * 0.17, fill=255)
    edge = Image.new("L", (S, S), 0)
    ImageDraw.Draw(edge).rounded_rectangle((0, 0, S - 1, S - 1), radius=S * 0.17, outline=255, width=int(S * 0.012))
    image.paste((196, 146, 66), mask=edge)
    image.putalpha(shape)
    OUT.parent.mkdir(parents=True, exist_ok=True)
    image.resize((1024, 1024), Image.LANCZOS).save(OUT, optimize=True)
    print(OUT.relative_to(ROOT), OUT.stat().st_size // 1024, "KB")


if __name__ == "__main__":
    main()
