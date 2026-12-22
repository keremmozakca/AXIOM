"""Turns Poly Haven texture sets into what URP Lit expects.

Poly Haven gives an ARM map (R = ambient occlusion, G = roughness, B = metalness). URP Lit wants a
"metallic map" (R = metallic, A = smoothness) and an occlusion map (it reads G). One mask image covers both:
    R = metalness, G = ambient occlusion, B = 0, A = 1 - roughness
so the material uses the same mask for _MetallicGlossMap and _OcclusionMap. The colour map gets the GRADING below, the OpenGL
normal map (Unity uses the OpenGL convention) is copied as it is; the mask is saved at 1K (detail matters less there).

Usage: python Tools/prepare_pbr_textures.py <polyhaven folder> <output folder> name [name ...]
"""
import shutil
import sys
from pathlib import Path

from PIL import Image, ImageEnhance

# Colour grading per texture so the set reads as one cold gothic palette: (brightness, saturation).
GRADING = {
    "medieval_blocks_02": (0.95, 0.45),   # warm sandstone -> weathered grey stone
    "plastered_stone_wall": (2.6, 0.7),   # very dark source (mean 68/255) -> pale lime plaster
    "roof_slates_02": (0.9, 0.6),
    "red_brick_03": (0.85, 0.75),       # Victorian red brick, a little darker and less orange
}


def prepare(source: Path, target: Path, name: str) -> None:
    out = target / name
    out.mkdir(parents=True, exist_ok=True)
    colour = Image.open(source / f"{name}_Diffuse_2k.jpg").convert("RGB")
    brightness, saturation = GRADING.get(name, (1.0, 1.0))
    colour = ImageEnhance.Color(ImageEnhance.Brightness(colour).enhance(brightness)).enhance(saturation)
    colour.save(out / f"{name}_BaseColor.jpg", quality=92)
    shutil.copyfile(source / f"{name}_nor_gl_2k.jpg", out / f"{name}_Normal.jpg")

    ao, rough, metal = Image.open(source / f"{name}_arm_2k.jpg").convert("RGB").split()
    smooth = rough.point(lambda value: 255 - value)
    black = Image.new("L", ao.size, 0)
    mask = Image.merge("RGBA", (metal, ao, black, smooth)).resize((1024, 1024), Image.LANCZOS)
    mask.save(out / f"{name}_Mask.png", optimize=True)
    print("prepared", name)


if __name__ == "__main__":
    src, dst = Path(sys.argv[1]), Path(sys.argv[2])
    for texture_name in sys.argv[3:]:
        prepare(src, dst, texture_name)
