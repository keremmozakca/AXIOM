"""Flat UI pictures that need no 3D: tintable line ornaments, menu paper, and the fog and vignette of the main menu.
Usage: python make_ui_textures.py <folder with 3.png 5.png 11.png and Parchment.jpg> <Assets/_Project/Art/UI/Sprites>
Sources: Wikimedia Commons (public domain Art Nouveau frames, 1901-1905), "Parchment textures" on OpenGameArt (CC0)."""
import sys
import numpy as np
from PIL import Image

src, out = sys.argv[1:3]


def ornament(name, target, width):  # black ink on clear -> white on clear, so that the Image colour tints it
    alpha = Image.open(f"{src}/{name}.png").convert("RGBA").getchannel("A")
    alpha = alpha.crop(alpha.point(lambda a: 255 if a > 100 else 0).getbbox())
    alpha = alpha.resize((width, round(alpha.height * width / alpha.width)), Image.LANCZOS)
    white = Image.new("RGBA", alpha.size, (255, 255, 255, 0))
    white.putalpha(alpha)
    white.save(f"{out}/{target}.png")
    print(target, white.size)


def leaf_frame():  # corners of the leaf frame, joined to a square, so that 9-slicing never stretches a leaf
    alpha = Image.open(f"{src}/11.png").convert("RGBA").getchannel("A")
    c = 420
    w, h = alpha.size
    square = Image.new("L", (2 * c + 40, 2 * c + 40), 0)
    corner = alpha.crop((0, 0, c, c))
    edge_x, edge_y = alpha.crop((w // 2, 0, w // 2 + 40, c)), alpha.crop((0, h // 2, c, h // 2 + 40))
    far = c + 40
    for flip_x in (False, True):
        for flip_y in (False, True):
            part = corner
            if flip_x: part = part.transpose(Image.FLIP_LEFT_RIGHT)
            if flip_y: part = part.transpose(Image.FLIP_TOP_BOTTOM)
            square.paste(part, (far if flip_x else 0, far if flip_y else 0))
    square.paste(edge_x, (c, 0)); square.paste(edge_x.transpose(Image.FLIP_TOP_BOTTOM), (c, far))
    square.paste(edge_y, (0, c)); square.paste(edge_y.transpose(Image.FLIP_LEFT_RIGHT), (far, c))
    square = square.resize((384, 384), Image.LANCZOS)
    white = Image.new("RGBA", square.size, (255, 255, 255, 0))
    white.putalpha(square)
    white.save(f"{out}/UI_LeafFrame.png")
    print("UI_LeafFrame", white.size, "border", round(c * 384 / (2 * c + 40)))


def paper():  # the parchment in the paper colour of the palette (#E8DFC8), its stains kept but softened
    a = np.asarray(Image.open(f"{src}/Parchment.jpg").convert("L").resize((1024, 768), Image.LANCZOS), float)
    shade = 1 + (a - a.mean()) / a.mean() * 0.6
    y, x = np.mgrid[-1:1:768j, -1:1:1024j]
    shade *= 1 - 0.16 * np.clip(np.maximum(abs(x), abs(y)) - 0.72, 0, 1) / 0.28  # worn edges
    rgb = np.array([0xE8, 0xDF, 0xC8]) * shade[..., None] ** np.array([0.8, 1.0, 1.35])
    Image.fromarray(np.clip(rgb, 0, 255).astype("uint8")).save(f"{out}/UI_Paper.png")


def fog():  # a strip that repeats from side to side
    rng, w, h = np.random.default_rng(7), 1024, 256
    x, y = np.arange(w) / w * 2 * np.pi, np.linspace(0, 1, h)[:, None]
    field = np.zeros((h, w))
    for k in range(1, 22):
        for _ in range(3):
            field += np.sin(k * x + rng.uniform(0, 6.28) + rng.uniform(-9, 9) * y) * np.cos(rng.uniform(1, 5) * y * 3 + rng.uniform(0, 6.28)) / k ** 1.1
    field = (field - field.min()) / np.ptp(field)
    alpha = np.clip(field * 1.5 - 0.35, 0, 1) * np.sin(np.pi * y) ** 1.3
    rgba = np.full((h, w, 4), 255, "uint8")
    rgba[..., 3] = (alpha * 230).astype("uint8")
    Image.fromarray(rgba).save(f"{out}/UI_Fog.png")


def vignette():
    y, x = np.mgrid[-1:1:288j, -1:1:512j]
    rgba = np.zeros((288, 512, 4), "uint8")
    rgba[..., 3] = (np.clip((np.hypot(x, y * 0.9) - 0.45) / 0.95, 0, 1) ** 1.6 * 235).astype("uint8")
    Image.fromarray(rgba).save(f"{out}/UI_Vignette.png")


leaf_frame()
ornament("5", "UI_FlowerFrame", 640)
ornament("3", "UI_TitlePlate", 1024)
paper(); fog(); vignette()
