#!/usr/bin/env python3
"""Builds the three Aetherkin Vintage Story 1.22 prototype creatures:
  1. chronofox      - Twin-tailed temporal spirit fox with brass/quartz collar & glowing turquoise flame tips
  2. glimmerkit     - Adorable Stage-1 juvenile spirit-fox starter with oversized ears & glowing lantern tail
  3. galewingmanta  - Rideable 3-segment winged bioluminescent sky-manta with cargo saddle & brass lantern

Outputs (under assets/aetherkin/):
  - shapes/entity/<name>.json      (native Vintage Story cuboid JSON + bone hierarchy + animations + glow faces)
  - textures/entity/<name>.png     (128x128 hand-crafted painterly pixel-art texture atlases)
  - modicon.png                    (128x128 mod icon)
"""
from __future__ import annotations

import hashlib
import json
import math
import random
from pathlib import Path
from typing import Any

from PIL import Image, ImageDraw

from graze import graze
from knees import knees
from lay_down import lay
from strikes import strikes

ROOT = Path(__file__).resolve().parent.parent
ASSETS = ROOT / "assets" / "aetherkin"


# ---------------------------------------------------------------------------
# Painterly 128x128 pixel-art atlas builder (8x8 grid of 16x16 material tiles)
# ---------------------------------------------------------------------------

class Atlas128:
    """128x128 atlas organized into 16x16 tiles (col 0..7, row 0..7) with rich Vintage Story grain."""

    def __init__(self, seed_name: str):
        self.img = Image.new("RGBA", (128, 128), (0, 0, 0, 255))
        self.px = self.img.load()
        self.rng = random.Random(hashlib.sha256(seed_name.encode("utf-8")).digest())
        self.tiles: dict[str, tuple[int, int, int, int]] = {}

    def _clamp(self, v: float) -> int:
        return max(0, min(255, int(round(v))))

    def paint_tile(
        self,
        name: str,
        col: int,
        row: int,
        c_light: tuple[int, int, int],
        c_dark: tuple[int, int, int],
        style: str = "fur",
        accent: tuple[int, int, int] | None = None,
    ) -> None:
        x0, y0 = col * 16, row * 16
        for dy in range(16):
            for dx in range(16):
                u = dx / 15.0
                v = dy / 15.0
                if style == "fur":
                    stroke = math.sin(dx * 1.45 + dy * 0.35) * 0.14
                    speck = (self.rng.random() - 0.5) * 0.28
                    edge = 0.14 if (dx in (0, 15) or dy in (0, 15)) else 0.0
                    t = max(0.0, min(1.0, 0.36 + v * 0.26 + stroke + speck + edge))
                elif style == "gradient_v":
                    jitter = (self.rng.random() - 0.5) * 0.14
                    t = max(0.0, min(1.0, v * 0.92 + jitter))
                elif style == "metal":
                    rim = dx in (0, 15) or dy in (0, 15)
                    inner = dx in (1, 14) or dy in (1, 14)
                    sheen = abs(u - v) * 0.45 + (self.rng.random() - 0.5) * 0.16
                    t = 0.85 if rim else (0.15 if inner else max(0.0, min(1.0, sheen)))
                elif style == "glow":
                    dist = math.hypot(u - 0.5, v - 0.5) * 1.5
                    spark = (self.rng.random() - 0.5) * 0.12
                    t = max(0.0, min(1.0, dist * 0.85 + spark))
                elif style == "starry":
                    grad = 0.28 + 0.36 * abs(u - 0.5) + (self.rng.random() - 0.5) * 0.18
                    t = max(0.0, min(1.0, grad))
                elif style == "leather":
                    border = dx in (0, 15) or dy in (0, 15)
                    stitch = (dx in (2, 13) or dy in (2, 13)) and ((dx + dy) % 3 == 0)
                    grain = (self.rng.random() - 0.5) * 0.22 + 0.38
                    t = 0.88 if border else (0.12 if stitch else max(0.0, min(1.0, grain)))
                elif style == "wood":
                    grain = math.sin(dy * 1.9 + math.sin(dx * 0.4)) * 0.18 + (self.rng.random() - 0.5) * 0.16
                    t = max(0.0, min(1.0, 0.45 + grain))
                elif style == "eye_fox":
                    # Crisp almond-like dark-rimmed glowing turquoise spirit eye
                    if dy <= 2 or dy >= 13 or dx <= 1 or dx >= 14:
                        self.px[x0 + dx, y0 + dy] = (34, 22, 18, 255)
                        continue
                    if 4 <= dx <= 6 and 5 <= dy <= 7:
                        self.px[x0 + dx, y0 + dy] = (232, 255, 255, 255)
                        continue
                    t = 0.3 + math.hypot(u - 0.5, v - 0.5) * 0.7
                elif style == "eye_kit":
                    # Expressive dark-gold puppy eye with bright white glint & dark lash rim
                    if dy <= 1 or dy >= 14 or dx <= 1 or dx >= 14:
                        self.px[x0 + dx, y0 + dy] = (46, 26, 16, 255)
                        continue
                    if 3 <= dx <= 6 and 3 <= dy <= 6:
                        self.px[x0 + dx, y0 + dy] = (254, 252, 246, 255)
                        continue
                    if 5 <= dx <= 11 and 5 <= dy <= 11:
                        self.px[x0 + dx, y0 + dy] = (26, 16, 12, 255)
                        continue
                    t = 0.35 + math.hypot(u - 0.5, v - 0.5) * 0.65
                elif style == "lantern":
                    if dx in (0, 1, 14, 15) or dy in (0, 1, 14, 15) or dx in (7, 8):
                        self.px[x0 + dx, y0 + dy] = (86, 60, 30, 255)
                        continue
                    dist = math.hypot(u - 0.5, v - 0.5) * 1.4
                    t = max(0.0, min(1.0, dist * 0.78))
                else:
                    t = 0.5

                r = self._clamp(c_light[0] * (1 - t) + c_dark[0] * t)
                g = self._clamp(c_light[1] * (1 - t) + c_dark[1] * t)
                b = self._clamp(c_light[2] * (1 - t) + c_dark[2] * t)
                if style == "starry" and accent and self.rng.random() < 0.045:
                    r, g, b = accent
                elif style == "metal" and accent and 5 <= dx <= 10 and 5 <= dy <= 10 and (dx + dy) % 4 == 0:
                    r, g, b = accent
                self.px[x0 + dx, y0 + dy] = (r, g, b, 255)

        self.tiles[name] = (x0 + 1, y0 + 1, x0 + 15, y0 + 15)

    def save(self, path: Path) -> None:
        path.parent.mkdir(parents=True, exist_ok=True)
        self.img.save(path)


# ---------------------------------------------------------------------------
# Hierarchical Vintage Story cuboid builder
# ---------------------------------------------------------------------------

def _r(val: float) -> float:
    return round(float(val), 3)


def make_box(
    name: str,
    frm: tuple[float, float, float],
    to: tuple[float, float, float],
    atlas: Atlas128,
    tile: str | dict[str, str],
    pivot: tuple[float, float, float] | None = None,
    rot: tuple[float, float, float] = (0.0, 0.0, 0.0),
    glow: int | dict[str, int] = 0,
    children: list[dict[str, Any]] | None = None,
    attachmentpoints: list[dict[str, Any]] | None = None,
    tex_key: str = "skin",
) -> dict[str, Any]:
    faces: dict[str, Any] = {}
    for face_name in ("north", "east", "south", "west", "up", "down"):
        tname = tile[face_name] if isinstance(tile, dict) else tile
        u0, v0, u1, v1 = atlas.tiles[tname]
        fobj: dict[str, Any] = {"texture": f"#{tex_key}", "uv": [u0, v0, u1, v1]}
        gval = glow.get(face_name, 0) if isinstance(glow, dict) else glow
        if gval > 0:
            fobj["glow"] = int(gval)
        faces[face_name] = fobj

    p = pivot if pivot is not None else (
        (frm[0] + to[0]) * 0.5,
        (frm[1] + to[1]) * 0.5,
        (frm[2] + to[2]) * 0.5,
    )
    elem: dict[str, Any] = {
        "name": name,
        "from": [_r(frm[0]), _r(frm[1]), _r(frm[2])],
        "to": [_r(to[0]), _r(to[1]), _r(to[2])],
        "rotationOrigin": [_r(p[0]), _r(p[1]), _r(p[2])],
        "faces": faces,
    }
    if abs(rot[0]) > 1e-4:
        elem["rotationX"] = _r(rot[0])
    if abs(rot[1]) > 1e-4:
        elem["rotationY"] = _r(rot[1])
    if abs(rot[2]) > 1e-4:
        elem["rotationZ"] = _r(rot[2])
    if attachmentpoints:
        elem["attachmentpoints"] = attachmentpoints
    if children:
        elem["children"] = children
    return elem


def make_shape_doc(
    modid: str,
    name: str,
    root_children: list[dict[str, Any]],
    animations: list[dict[str, Any]],
    tex_key: str = "skin",
) -> dict[str, Any]:
    origin = {
        "name": "Origin",
        "from": [8.0, 0.0, 8.0],
        "to": [8.0, 0.0, 8.0],
        "rotationOrigin": [8.0, 0.0, 8.0],
        "faces": {},
        "children": root_children,
    }
    return graze(strikes(lay(knees({
        "editor": {"collapsedPaths": "", "allAngles": True, "entityTextureMode": False},
        "textureWidth": 128,
        "textureHeight": 128,
        "textureSizes": {tex_key: [128, 128]},
        "textures": {tex_key: f"{modid}:entity/{name}"},
        "elements": [origin],
        "animations": animations,
    }))))


def make_anim(
    code: str,
    qty: int,
    keyframes: list[tuple[int, dict[str, dict[str, float]]]],
    on_end: str = "Repeat",
    on_stop: str = "EaseOut",
) -> dict[str, Any]:
    return {
        "name": code,
        "code": code,
        "quantityframes": qty,
        "onActivityStopped": on_stop,
        "onAnimationEnd": on_end,
        "keyframes": [
            {
                "frame": frame,
                "elements": {
                    bone: {k: _r(v) for k, v in vals.items()}
                    for bone, vals in elems.items()
                },
            }
            for frame, elems in keyframes
        ],
    }


def kf(rx: float = 0, ry: float = 0, rz: float = 0, ox: float = 0, oy: float = 0, oz: float = 0) -> dict[str, float]:
    return {
        "offsetX": ox,
        "offsetY": oy,
        "offsetZ": oz,
        "rotationX": rx,
        "rotationY": ry,
        "rotationZ": rz,
    }


# ---------------------------------------------------------------------------
# 1. CHRONOFOX (Adult Twin-Tailed Temporal Spirit Fox)
# ---------------------------------------------------------------------------

def build_chronofox() -> dict[str, Any]:
    atlas = Atlas128("chronofox_v2")
    atlas.paint_tile("amber", 0, 0, (238, 148, 56), (176, 84, 24), "fur")
    atlas.paint_tile("amber_deep", 1, 0, (206, 112, 36), (138, 58, 18), "fur")
    atlas.paint_tile("cream", 2, 0, (246, 232, 200), (210, 186, 146), "fur")
    atlas.paint_tile("stocking", 3, 0, (112, 60, 30), (46, 24, 14), "gradient_v")
    atlas.paint_tile("paw", 4, 0, (64, 36, 22), (28, 16, 10), "fur")
    atlas.paint_tile("nose", 5, 0, (44, 34, 32), (16, 12, 12), "metal")
    atlas.paint_tile("ear_inner", 6, 0, (246, 220, 182), (202, 158, 118), "fur")
    atlas.paint_tile("ear_tip", 7, 0, (110, 56, 26), (40, 22, 12), "gradient_v")
    atlas.paint_tile("brass", 0, 1, (212, 166, 78), (112, 78, 28), "metal", accent=(98, 178, 168))
    # Rich saturated turquoise-cyan so emissive glow stays jewel-bright cyan rather than blowing out white
    atlas.paint_tile("cyan_gem", 1, 1, (108, 248, 246), (16, 164, 186), "glow")
    atlas.paint_tile("flame_mid", 2, 1, (132, 242, 240), (24, 186, 204), "glow")
    atlas.paint_tile("flame_tip", 3, 1, (156, 252, 252), (18, 176, 212), "glow")
    atlas.paint_tile("eye_cyan", 4, 1, (112, 248, 250), (14, 148, 174), "eye_fox")
    atlas.paint_tile("tail_blend", 5, 1, (242, 198, 116), (192, 116, 44), "gradient_v")
    atlas.save(ASSETS / "textures" / "entity" / "chronofox.png")

    amber_belly = {"north": "amber", "east": "amber", "south": "amber", "west": "cream", "up": "amber_deep", "down": "cream"}

    def make_ear(side_name: str, z_pos: float, tilt_x: float, yaw_y: float) -> dict[str, Any]:
        return make_box(
            side_name,
            (2.0, 2.75, z_pos),
            (2.85, 5.25, z_pos + 1.3),
            atlas,
            {"north": "amber_deep", "east": "amber_deep", "south": "amber_deep", "west": "ear_inner", "up": "ear_tip", "down": "amber"},
            pivot=(2.42, 2.8, z_pos + 0.65),
            rot=(tilt_x, yaw_y, -8.0),
            children=[
                make_box(
                    f"{side_name}_Tip",
                    (0.1, 2.4, 0.2),
                    (0.74, 3.55, 1.1),
                    atlas,
                    "ear_tip",
                    pivot=(0.42, 2.4, 0.65),
                    rot=(0.0, 0.0, -5.0),
                )
            ],
        )

    head = make_box(
        "Head",
        (-1.4, 2.7, -0.4),
        (2.4, 5.8, 3.2),
        atlas,
        {"north": "amber", "east": "amber_deep", "south": "amber", "west": "amber", "up": "amber_deep", "down": "cream"},
        pivot=(1.4, 3.4, 1.4),
        rot=(0.0, 0.0, 28.0),
        children=[
            # Sleek tapered cream cheek fluff swept smoothly along jawline (no blocky overhang)
            make_box("CheekL", (0.9, 0.15, 3.25), (3.1, 1.35, 3.92), atlas, "cream", pivot=(1.6, 0.75, 3.45), rot=(8.0, -22.0, 0.0)),
            make_box("CheekR", (0.9, 0.15, -0.32), (3.1, 1.35, 0.35), atlas, "cream", pivot=(1.6, 0.75, 0.15), rot=(-8.0, 22.0, 0.0)),
            # Tapered fox muzzle + chin + nose
            make_box(
                "Snout",
                (-2.35, 0.5, 1.05),
                (0.45, 1.75, 2.55),
                atlas,
                {"north": "amber", "east": "amber", "south": "amber", "west": "amber", "up": "amber_deep", "down": "cream"},
                pivot=(0.35, 1.2, 1.8),
                rot=(0.0, 0.0, 5.0),
                children=[
                    make_box("Nose", (-0.32, 0.6, 0.42), (0.3, 1.18, 1.08), atlas, "nose"),
                    make_box("Jaw", (0.35, -0.4, 0.18), (2.45, 0.18, 1.32), atlas, "cream", pivot=(2.25, 0.0, 0.75), rot=(0.0, 0.0, -4.0)),
                ],
            ),
            # Sleek flush-set slanted glowing turquoise spirit eyes (recessed cleanly on front-sides!)
            make_box("EyeL", (-0.06, 1.48, 2.38), (0.72, 2.08, 3.66), atlas, "eye_cyan", glow=195),
            make_box("EyeR", (-0.06, 1.48, -0.06), (0.72, 2.08, 1.22), atlas, "eye_cyan", glow=195),
            # Delicate glowing diamond cyan rune flush on forehead
            make_box("ForeheadRune", (-0.1, 2.18, 1.48), (0.2, 2.82, 2.12), atlas, "cyan_gem", pivot=(0.0, 2.5, 1.8), rot=(45.0, 0.0, 0.0), glow=215),
            make_ear("EarL", 2.2, 20.0, 14.0),
            make_ear("EarR", 0.1, -20.0, -14.0),
        ],
    )

    collar = make_box(
        "Collar",
        (-0.38, 0.9, -0.38),
        (3.18, 2.05, 3.18),
        atlas,
        "brass",
        pivot=(1.4, 1.5, 1.4),
        rot=(0.0, 0.0, 14.0),
        children=[
            make_box(
                "CollarMedallion",
                (-0.48, -0.5, 1.12),
                (0.22, 0.9, 2.44),
                atlas,
                "brass",
                pivot=(0.0, 0.2, 1.78),
                rot=(0.0, 0.0, -10.0),
                children=[
                    make_box("CollarGemFront", (-0.12, 0.22, 0.24), (0.18, 1.18, 1.08), atlas, "cyan_gem", glow=225),
                ],
            ),
            make_box("CollarGemL", (1.3, 0.22, 3.35), (2.25, 0.92, 3.74), atlas, "cyan_gem", glow=205),
            make_box("CollarGemR", (1.3, 0.22, -0.18), (2.25, 0.92, 0.21), atlas, "cyan_gem", glow=205),
            make_box("CollarGemBack", (3.35, 0.22, 1.3), (3.74, 0.92, 2.25), atlas, "cyan_gem", glow=205),
        ],
    )

    neck = make_box(
        "Neck",
        (-1.35, 1.75, 0.9),
        (1.45, 5.2, 3.7),
        atlas,
        {"north": "amber", "east": "amber_deep", "south": "amber", "west": "cream", "up": "amber_deep", "down": "cream"},
        pivot=(0.7, 2.0, 2.3),
        rot=(0.0, 0.0, -28.0),
        children=[collar, head],
    )

    # Graceful sweeping S-curved twin flame tails (flowing backward & gently rising — NOT vertical cylinders!)
    def make_twin_tail(side: str, z_base: float, yaw_spread: float, pitch_base: float) -> dict[str, Any]:
        return make_box(
            f"Tail{side}_Base",
            (4.4, 1.75, z_base),
            (7.8, 3.45, z_base + 1.65),
            atlas,
            "amber",
            pivot=(4.6, 2.6, z_base + 0.82),
            rot=(0.0, yaw_spread, pitch_base),
            children=[
                make_box(
                    f"Tail{side}_Mid",
                    (2.9, -0.2, -0.2),
                    (6.8, 1.95, 1.85),
                    atlas,
                    "tail_blend",
                    pivot=(3.1, 0.85, 0.82),
                    rot=(0.0, yaw_spread * 0.25, 16.0),
                    children=[
                        make_box(
                            f"Tail{side}_Tip",
                            (3.3, 0.2, 0.22),
                            (6.5, 1.9, 1.82),
                            atlas,
                            "flame_mid",
                            pivot=(3.5, 1.05, 1.02),
                            rot=(0.0, yaw_spread * 0.15, 18.0),
                            glow=175,
                            children=[
                                make_box(
                                    f"Tail{side}_Flame",
                                    (2.7, 0.35, 0.35),
                                    (5.5, 1.5, 1.3),
                                    atlas,
                                    "flame_tip",
                                    pivot=(2.9, 0.9, 0.82),
                                    rot=(0.0, 0.0, 14.0),
                                    glow=225,
                                )
                            ],
                        )
                    ],
                )
            ],
        )

    def make_hind_leg(side: str, z_pos: float) -> dict[str, Any]:
        return make_box(
            f"LegB{side}_Upper",
            (2.8, -1.6, z_pos),
            (4.65, 1.9, z_pos + 1.4),
            atlas,
            "amber",
            pivot=(3.72, 1.6, z_pos + 0.7),
            rot=(0.0, 0.0, 12.0),
            children=[
                make_box(
                    f"LegB{side}_Lower",
                    (0.55, -3.9, 0.16),
                    (1.6, 0.4, 1.24),
                    atlas,
                    "stocking",
                    pivot=(1.08, 0.25, 0.7),
                    rot=(0.0, 0.0, -16.0),
                    children=[
                        make_box(f"PawB{side}", (-0.35, -0.3, -0.05), (1.1, 0.65, 1.12), atlas, "paw")
                    ],
                )
            ],
        )

    def make_front_leg(side: str, z_pos: float) -> dict[str, Any]:
        return make_box(
            f"LegF{side}_Upper",
            (0.45, -1.8, z_pos),
            (2.0, 1.7, z_pos + 1.35),
            atlas,
            "amber",
            pivot=(1.22, 1.4, z_pos + 0.68),
            rot=(0.0, 0.0, -4.0),
            children=[
                make_box(
                    f"LegF{side}_Lower",
                    (0.22, -3.7, 0.14),
                    (1.28, 0.4, 1.2),
                    atlas,
                    "stocking",
                    pivot=(0.75, 0.25, 0.67),
                    rot=(0.0, 0.0, 4.0),
                    children=[
                        make_box(f"PawF{side}", (-0.35, -0.25, -0.05), (1.1, 0.65, 1.1), atlas, "paw")
                    ],
                )
            ],
        )

    abdomen = make_box(
        "Abdomen",
        (4.5, 0.25, 0.3),
        (9.5, 3.85, 4.3),
        atlas,
        amber_belly,
        pivot=(4.8, 2.05, 2.3),
        children=[
            make_twin_tail("L", 2.15, -26.0, 10.0),
            make_twin_tail("R", 0.2, 26.0, 18.0),
            make_hind_leg("L", 2.75),
            make_hind_leg("R", -0.15),
        ],
    )

    chest_ruff = make_box(
        "ChestRuff",
        (-0.8, 0.18, 0.6),
        (1.35, 3.2, 4.0),
        atlas,
        "cream",
        pivot=(0.4, 1.7, 2.3),
        rot=(0.0, 0.0, -14.0),
    )

    body = make_box(
        "Body",
        (-4.2, 5.4, -2.3),
        (1.0, 9.6, 2.3),
        atlas,
        amber_belly,
        pivot=(-1.6, 7.5, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "3.0", "posY": "2.1", "posZ": "2.3", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            chest_ruff,
            neck,
            abdomen,
            make_front_leg("L", 3.25),
            make_front_leg("R", 0.0),
        ],
    )

    animations = [
        make_anim("idle", 40, [
            (0, {"Body": kf(oy=0.0), "Head": kf(ry=0.0, rz=0.0), "EarL": kf(), "EarR": kf(),
                 "TailL_Base": kf(ry=0.0, rz=0.0), "TailL_Mid": kf(), "TailR_Base": kf(ry=0.0, rz=0.0), "TailR_Mid": kf()}),
            (10, {"Body": kf(oy=0.14), "Head": kf(ry=5.0, rz=-2.0), "EarL": kf(rz=-6.0), "EarR": kf(rz=2.0),
                  "TailL_Base": kf(ry=7.0, rz=5.0), "TailL_Mid": kf(ry=6.0, rz=4.0), "TailR_Base": kf(ry=-6.0, rz=-3.0), "TailR_Mid": kf(ry=-5.0, rz=4.0)}),
            (20, {"Body": kf(oy=0.0), "Head": kf(ry=0.0, rz=1.0), "EarL": kf(), "EarR": kf(),
                  "TailL_Base": kf(ry=0.0, rz=0.0), "TailL_Mid": kf(), "TailR_Base": kf(ry=0.0, rz=0.0), "TailR_Mid": kf()}),
            (30, {"Body": kf(oy=0.12), "Head": kf(ry=-5.0, rz=-1.5), "EarL": kf(rz=2.0), "EarR": kf(rz=-7.0),
                  "TailL_Base": kf(ry=-7.0, rz=-3.0), "TailL_Mid": kf(ry=-6.0, rz=3.0), "TailR_Base": kf(ry=7.0, rz=5.0), "TailR_Mid": kf(ry=6.0, rz=4.0)}),
        ]),
        make_anim("walk", 32, [
            (0, {"Body": kf(oy=-0.15, rz=-2.0), "Head": kf(rz=2.0),
                 "LegFL_Upper": kf(rz=22.0), "LegFL_Lower": kf(rz=-16.0),
                 "LegFR_Upper": kf(rz=-20.0), "LegFR_Lower": kf(rz=8.0),
                 "LegBL_Upper": kf(rz=-18.0), "LegBL_Lower": kf(rz=10.0),
                 "LegBR_Upper": kf(rz=20.0), "LegBR_Lower": kf(rz=-14.0),
                 "TailL_Base": kf(ry=8.0), "TailR_Base": kf(ry=8.0)}),
            (8, {"Body": kf(oy=0.2, rz=1.5), "Head": kf(rz=-1.5),
                 "LegFL_Upper": kf(rz=0.0), "LegFL_Lower": kf(rz=0.0),
                 "LegFR_Upper": kf(rz=0.0), "LegFR_Lower": kf(rz=-22.0),
                 "LegBL_Upper": kf(rz=0.0), "LegBL_Lower": kf(rz=-18.0),
                 "LegBR_Upper": kf(rz=0.0), "LegBR_Lower": kf(rz=0.0),
                 "TailL_Base": kf(ry=0.0), "TailR_Base": kf(ry=0.0)}),
            (16, {"Body": kf(oy=-0.15, rz=-2.0), "Head": kf(rz=2.0),
                  "LegFL_Upper": kf(rz=-20.0), "LegFL_Lower": kf(rz=8.0),
                  "LegFR_Upper": kf(rz=22.0), "LegFR_Lower": kf(rz=-16.0),
                  "LegBL_Upper": kf(rz=20.0), "LegBL_Lower": kf(rz=-14.0),
                  "LegBR_Upper": kf(rz=-18.0), "LegBR_Lower": kf(rz=10.0),
                  "TailL_Base": kf(ry=-8.0), "TailR_Base": kf(ry=-8.0)}),
            (24, {"Body": kf(oy=0.2, rz=1.5), "Head": kf(rz=-1.5),
                  "LegFL_Upper": kf(rz=0.0), "LegFL_Lower": kf(rz=-22.0),
                  "LegFR_Upper": kf(rz=0.0), "LegFR_Lower": kf(rz=0.0),
                  "LegBL_Upper": kf(rz=0.0), "LegBL_Lower": kf(rz=0.0),
                  "LegBR_Upper": kf(rz=0.0), "LegBR_Lower": kf(rz=-18.0),
                  "TailL_Base": kf(ry=0.0), "TailR_Base": kf(ry=0.0)}),
        ]),
        make_anim("run", 20, [
            (0, {"Body": kf(oy=0.5, rz=-8.0), "Abdomen": kf(rz=10.0), "Head": kf(rz=6.0),
                 "LegFL_Upper": kf(rz=36.0), "LegFR_Upper": kf(rz=28.0),
                 "LegBL_Upper": kf(rz=-32.0), "LegBR_Upper": kf(rz=-26.0),
                 "TailL_Base": kf(rz=-12.0), "TailR_Base": kf(rz=-12.0)}),
            (10, {"Body": kf(oy=-0.2, rz=7.0), "Abdomen": kf(rz=-10.0), "Head": kf(rz=-5.0),
                  "LegFL_Upper": kf(rz=-30.0), "LegFR_Upper": kf(rz=-24.0),
                  "LegBL_Upper": kf(rz=34.0), "LegBR_Upper": kf(rz=28.0),
                  "TailL_Base": kf(rz=8.0), "TailR_Base": kf(rz=8.0)}),
        ]),
        make_anim("sit", 30, [
            (0, {"Body": kf(oy=-1.4, rz=-34.0), "Neck": kf(rz=12.0), "Head": kf(rz=20.0), "Abdomen": kf(rz=-12.0),
                 "LegFL_Upper": kf(rz=32.0), "LegFR_Upper": kf(rz=32.0),
                 "LegBL_Upper": kf(rz=-56.0), "LegBL_Lower": kf(rz=96.0),
                 "LegBR_Upper": kf(rz=-56.0), "LegBR_Lower": kf(rz=96.0),
                 "TailL_Base": kf(ry=-30.0, rz=-10.0), "TailR_Base": kf(ry=30.0, rz=-10.0)}),
            (15, {"Body": kf(oy=-1.3, rz=-35.0), "Neck": kf(rz=12.0), "Head": kf(ry=5.0, rz=20.0), "Abdomen": kf(rz=-12.0),
                  "LegFL_Upper": kf(rz=33.0), "LegFR_Upper": kf(rz=33.0),
                  "LegBL_Upper": kf(rz=-56.0), "LegBL_Lower": kf(rz=96.0),
                  "LegBR_Upper": kf(rz=-56.0), "LegBR_Lower": kf(rz=96.0),
                  "TailL_Base": kf(ry=-24.0, rz=-6.0), "TailR_Base": kf(ry=24.0, rz=-6.0)}),
        ]),
        make_anim("hurt", 12, [
            (0, {"Body": kf(), "Head": kf()}),
            (5, {"Body": kf(oy=0.6, rz=-14.0), "Head": kf(rz=-12.0)}),
            (11, {"Body": kf(), "Head": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0, {"Body": kf()}),
            (14, {"Body": kf(oy=-4.6, rx=84.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "chronofox", [body], animations)
    out = ASSETS / "shapes" / "entity" / "chronofox.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 2. GLIMMERKIT (Adorable Stage-1 Juvenile Spirit-Fox Starter)
# ---------------------------------------------------------------------------

def build_glimmerkit() -> dict[str, Any]:
    atlas = Atlas128("glimmerkit_v2")
    atlas.paint_tile("apricot", 0, 0, (246, 166, 76), (190, 98, 34), "fur")
    atlas.paint_tile("apricot_top", 1, 0, (224, 130, 48), (162, 74, 24), "fur")
    atlas.paint_tile("cream", 2, 0, (252, 238, 210), (218, 194, 156), "fur")
    atlas.paint_tile("sock", 3, 0, (98, 54, 30), (42, 24, 14), "gradient_v")
    atlas.paint_tile("ear_inner", 4, 0, (250, 224, 190), (210, 166, 130), "fur")
    atlas.paint_tile("ear_tip", 5, 0, (104, 54, 28), (38, 20, 12), "gradient_v")
    atlas.paint_tile("nose", 6, 0, (46, 32, 30), (16, 12, 12), "metal")
    atlas.paint_tile("eye_kit", 7, 0, (232, 156, 54), (88, 44, 14), "eye_kit")
    atlas.paint_tile("flame_mid", 0, 1, (132, 244, 242), (24, 186, 206), "glow")
    atlas.paint_tile("flame_tip", 1, 1, (158, 252, 252), (18, 178, 214), "glow")
    atlas.paint_tile("tail_blend", 2, 1, (246, 204, 124), (196, 120, 46), "gradient_v")
    atlas.save(ASSETS / "textures" / "entity" / "glimmerkit.png")

    kit_body_tiles = {"north": "apricot", "east": "apricot", "south": "apricot", "west": "cream", "up": "apricot_top", "down": "cream"}

    def make_big_ear(name: str, z_pos: float, tilt_x: float, yaw_y: float) -> dict[str, Any]:
        return make_box(
            name,
            (1.6, 2.5, z_pos),
            (2.4, 5.1, z_pos + 1.4),
            atlas,
            {"north": "apricot_top", "east": "apricot_top", "south": "apricot_top", "west": "ear_inner", "up": "ear_tip", "down": "apricot"},
            pivot=(2.0, 2.6, z_pos + 0.7),
            rot=(tilt_x, yaw_y, -10.0),
            children=[
                make_box(f"{name}_Tip", (0.1, 2.45, 0.25), (0.7, 3.55, 1.15), atlas, "ear_tip")
            ],
        )

    head = make_box(
        "Head",
        (-2.5, 2.2, 0.1),
        (1.2, 5.3, 3.7),
        atlas,
        {"north": "apricot", "east": "apricot_top", "south": "apricot", "west": "apricot", "up": "apricot_top", "down": "cream"},
        pivot=(0.6, 2.6, 1.9),
        rot=(0.0, 0.0, 4.0),
        children=[
            # Soft tucked cream cheeks
            make_box("CheekL", (0.95, 0.15, 3.3), (2.75, 1.25, 3.92), atlas, "cream", pivot=(1.6, 0.7, 3.4), rot=(10.0, -20.0, 0.0)),
            make_box("CheekR", (0.95, 0.15, -0.32), (2.75, 1.25, 0.3), atlas, "cream", pivot=(1.6, 0.7, 0.2), rot=(-10.0, 20.0, 0.0)),
            make_box(
                "Snout",
                (-1.55, 0.32, 1.1),
                (0.3, 1.42, 2.5),
                atlas,
                {"north": "apricot", "east": "apricot", "south": "apricot", "west": "cream", "up": "apricot", "down": "cream"},
                children=[
                    make_box("Nose", (-0.28, 0.55, 0.42), (0.24, 1.05, 0.98), atlas, "nose"),
                ],
            ),
            # Big expressive warm eyes flush on head corners
            make_box("EyeL", (-0.06, 1.32, 2.38), (0.65, 2.15, 3.66), atlas, "eye_kit"),
            make_box("EyeR", (-0.06, 1.32, -0.06), (0.65, 2.15, 1.22), atlas, "eye_kit"),
            make_big_ear("EarL", 2.15, 22.0, 14.0),
            make_big_ear("EarR", 0.05, -22.0, -14.0),
        ],
    )

    # Tapered bouncy lantern-flame tail (flowing backward-and-up gracefully)
    tail = make_box(
        "Tail_Base",
        (5.0, 1.4, 1.15),
        (7.7, 3.05, 2.65),
        atlas,
        "apricot",
        pivot=(5.2, 2.2, 1.9),
        rot=(0.0, 0.0, 20.0),
        children=[
            make_box(
                "Tail_Mid",
                (2.2, -0.15, -0.15),
                (5.2, 1.75, 1.65),
                atlas,
                "tail_blend",
                pivot=(2.4, 0.8, 0.75),
                rot=(0.0, 0.0, 22.0),
                children=[
                    make_box(
                        "Tail_Glow",
                        (2.5, 0.15, 0.18),
                        (4.9, 1.65, 1.52),
                        atlas,
                        "flame_mid",
                        pivot=(2.7, 0.9, 0.85),
                        rot=(0.0, 0.0, 18.0),
                        glow=180,
                        children=[
                            make_box(
                                "Tail_Flame",
                                (2.1, 0.25, 0.28),
                                (4.1, 1.25, 1.08),
                                atlas,
                                "flame_tip",
                                pivot=(2.3, 0.75, 0.68),
                                rot=(0.0, 0.0, 14.0),
                                glow=230,
                            )
                        ],
                    )
                ],
            )
        ],
    )

    def make_kit_leg(name: str, x_pos: float, z_pos: float) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -3.1, z_pos),
            (x_pos + 1.05, 0.6, z_pos + 1.05),
            atlas,
            {"north": "sock", "east": "sock", "south": "sock", "west": "sock", "up": "apricot", "down": "sock"},
            pivot=(x_pos + 0.52, 0.4, z_pos + 0.52),
            children=[
                make_box(f"{name}_Paw", (-0.28, 0.0, -0.04), (1.05, 0.58, 1.09), atlas, "sock")
            ],
        )

    body = make_box(
        "Body",
        (-2.8, 3.1, -1.9),
        (2.8, 6.4, 1.9),
        atlas,
        kit_body_tiles,
        pivot=(0.0, 4.75, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "2.8", "posY": "1.65", "posZ": "1.9", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("ChestTuft", (-0.52, 0.25, 0.75), (0.85, 2.5, 3.05), atlas, "cream", rot=(0.0, 0.0, -12.0)),
            head,
            tail,
            make_kit_leg("LegFL", 0.6, 2.55),
            make_kit_leg("LegFR", 0.6, 0.2),
            make_kit_leg("LegBL", 3.9, 2.55),
            make_kit_leg("LegBR", 3.9, 0.2),
        ],
    )

    animations = [
        make_anim("idle", 36, [
            (0, {"Body": kf(), "Head": kf(), "Tail_Base": kf(), "Tail_Mid": kf()}),
            (9, {"Body": kf(oy=0.14), "Head": kf(rx=7.0, ry=6.0), "Tail_Base": kf(ry=14.0, rz=6.0), "Tail_Mid": kf(ry=10.0)}),
            (18, {"Body": kf(), "Head": kf(), "Tail_Base": kf(), "Tail_Mid": kf()}),
            (27, {"Body": kf(oy=0.14), "Head": kf(rx=-7.0, ry=-6.0), "Tail_Base": kf(ry=-14.0, rz=6.0), "Tail_Mid": kf(ry=-10.0)}),
        ]),
        make_anim("walk", 24, [
            (0, {"Body": kf(oy=0.15, rz=-2.5), "LegFL": kf(rz=26.0), "LegFR": kf(rz=-24.0), "LegBL": kf(rz=-24.0), "LegBR": kf(rz=26.0), "Tail_Base": kf(ry=10.0)}),
            (12, {"Body": kf(oy=0.15, rz=2.5), "LegFL": kf(rz=-24.0), "LegFR": kf(rz=26.0), "LegBL": kf(rz=26.0), "LegBR": kf(rz=-24.0), "Tail_Base": kf(ry=-10.0)}),
        ]),
        make_anim("run", 16, [
            (0, {"Body": kf(oy=0.45, rz=-9.0), "LegFL": kf(rz=38.0), "LegFR": kf(rz=32.0), "LegBL": kf(rz=-34.0), "LegBR": kf(rz=-28.0), "Tail_Base": kf(rz=-12.0)}),
            (8, {"Body": kf(oy=-0.1, rz=8.0), "LegFL": kf(rz=-32.0), "LegFR": kf(rz=-26.0), "LegBL": kf(rz=36.0), "LegBR": kf(rz=30.0), "Tail_Base": kf(rz=10.0)}),
        ]),
        make_anim("sit", 28, [
            (0, {"Body": kf(oy=-0.8, rz=-30.0), "Head": kf(rz=26.0), "LegFL": kf(rz=28.0), "LegFR": kf(rz=28.0), "LegBL": kf(rz=-54.0), "LegBR": kf(rz=-54.0), "Tail_Base": kf(ry=-24.0, rz=-12.0)}),
            (14, {"Body": kf(oy=-0.75, rz=-31.0), "Head": kf(rx=5.0, rz=27.0), "LegFL": kf(rz=29.0), "LegFR": kf(rz=29.0), "LegBL": kf(rz=-54.0), "LegBR": kf(rz=-54.0), "Tail_Base": kf(ry=-16.0, rz=-8.0)}),
        ]),
        make_anim("hurt", 10, [
            (0, {"Body": kf()}),
            (4, {"Body": kf(oy=0.5, rz=-15.0)}),
            (9, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 14, [
            (0, {"Body": kf()}),
            (12, {"Body": kf(oy=-2.6, rx=84.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "glimmerkit", [body], animations)
    out = ASSETS / "shapes" / "entity" / "glimmerkit.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 3. GALEWING MANTA (Rideable Bioluminescent Flying Sky-Manta Mount)
# ---------------------------------------------------------------------------

def build_galewingmanta() -> dict[str, Any]:
    atlas = Atlas128("galewingmanta_v2")
    atlas.paint_tile("indigo", 0, 0, (68, 76, 138), (28, 34, 72), "starry", accent=(134, 234, 246))
    atlas.paint_tile("indigo_deep", 1, 0, (48, 56, 108), (20, 24, 54), "starry", accent=(158, 242, 252))
    atlas.paint_tile("belly", 2, 0, (242, 232, 208), (204, 190, 162), "fur")
    # Rich bioluminescent seafoam-aqua
    atlas.paint_tile("aqua_glow", 3, 0, (118, 248, 242), (18, 178, 198), "glow")
    atlas.paint_tile("leather", 4, 0, (148, 92, 50), (88, 50, 26), "leather")
    atlas.paint_tile("leather_dark", 5, 0, (108, 64, 36), (56, 32, 18), "leather")
    atlas.paint_tile("cloth", 6, 0, (226, 206, 168), (176, 152, 114), "leather")
    atlas.paint_tile("wood", 7, 0, (132, 88, 50), (82, 50, 26), "wood")
    atlas.paint_tile("brass", 0, 1, (214, 170, 84), (118, 84, 34), "metal")
    atlas.paint_tile("lantern", 1, 1, (255, 224, 112), (236, 134, 24), "lantern")
    atlas.save(ASSETS / "textures" / "entity" / "galewingmanta.png")

    manta_skin = {"north": "indigo", "east": "indigo_deep", "south": "indigo", "west": "indigo", "up": "indigo", "down": "belly"}

    def make_wing(side: str, sign: int) -> dict[str, Any]:
        if sign > 0:
            inner_from, inner_to, inner_pivot = (1.5, 0.55, 10.2), (14.2, 2.55, 18.2), (7.2, 1.55, 10.4)
            mid_from, mid_to, mid_pivot = (2.2, 0.3, 7.4), (12.0, 1.75, 15.0), (6.5, 1.0, 7.6)
            tip_from, tip_to, tip_pivot = (2.6, 0.25, 7.0), (8.8, 1.15, 13.8), (5.0, 0.7, 7.2)
            yaw_in, yaw_mid, yaw_tip = 12.0, 14.0, 16.0
            # Natural soaring dihedral arch (Inner slightly lifted, Mid gently sweeping, Tip curled up!)
            arch_in, arch_mid, arch_tip = -5.0, -4.0, -10.0
        else:
            inner_from, inner_to, inner_pivot = (1.5, 0.55, -7.2), (14.2, 2.55, 0.8), (7.2, 1.55, 0.6)
            mid_from, mid_to, mid_pivot = (2.2, 0.3, -7.0), (12.0, 1.75, 0.6), (6.5, 1.0, 0.4)
            tip_from, tip_to, tip_pivot = (2.6, 0.25, -6.2), (8.8, 1.15, 0.6), (5.0, 0.7, 0.4)
            yaw_in, yaw_mid, yaw_tip = -12.0, -14.0, -16.0
            arch_in, arch_mid, arch_tip = 5.0, 4.0, 10.0

        wing_tip = make_box(
            f"Wing{side}_Tip",
            tip_from,
            tip_to,
            atlas,
            manta_skin,
            pivot=tip_pivot,
            rot=(arch_tip, yaw_tip, 0.0),
            children=[
                make_box(f"Wing{side}_TipGlow", (1.6, 0.82, 1.5), (3.1, 0.98, 5.2), atlas, "aqua_glow", glow=205)
            ],
        )

        wing_mid = make_box(
            f"Wing{side}_Mid",
            mid_from,
            mid_to,
            atlas,
            manta_skin,
            pivot=mid_pivot,
            rot=(arch_mid, yaw_mid, 0.0),
            children=[
                make_box(f"Wing{side}_MidStripeA", (2.8, 1.38, 1.2), (4.3, 1.54, 6.4), atlas, "aqua_glow", glow=195),
                make_box(f"Wing{side}_MidStripeB", (5.4, 1.38, 2.0), (6.4, 1.54, 6.0), atlas, "aqua_glow", glow=185),
                wing_tip,
            ],
        )

        return make_box(
            f"Wing{side}_Inner",
            inner_from,
            inner_to,
            atlas,
            manta_skin,
            pivot=inner_pivot,
            rot=(arch_in, yaw_in, 0.0),
            children=[
                make_box(f"Wing{side}_InnerStripeA", (2.4, 1.92, 1.2), (4.2, 2.1, 6.8), atlas, "aqua_glow", glow=195),
                make_box(f"Wing{side}_InnerStripeB", (5.4, 1.92, 2.2), (6.6, 2.1, 6.4), atlas, "aqua_glow", glow=185),
                wing_mid,
            ],
        )

    def make_tail_streamer(side: str, z_pos: float, yaw_deg: float) -> dict[str, Any]:
        return make_box(
            f"Tail{side}_Base",
            (15.2, 0.9, z_pos),
            (22.5, 1.8, z_pos + 0.95),
            atlas,
            "indigo_deep",
            pivot=(15.4, 1.35, z_pos + 0.48),
            rot=(0.0, yaw_deg, -4.0),
            children=[
                make_box(
                    f"Tail{side}_Tip",
                    (6.8, 0.15, 0.15),
                    (13.8, 0.72, 0.8),
                    atlas,
                    "aqua_glow",
                    pivot=(7.0, 0.45, 0.48),
                    rot=(0.0, yaw_deg * 0.4, 5.0),
                    glow=200,
                )
            ],
        )

    saddle = make_box(
        "SaddleBlanket",
        (3.6, 2.85, 2.2),
        (11.8, 3.35, 8.8),
        atlas,
        "cloth",
        attachmentpoints=[
            {"code": "Rider", "posX": "4.2", "posY": "1.45", "posZ": "3.3", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("SaddleSeat", (1.2, 0.45, 1.0), (6.6, 1.35, 5.6), atlas, "leather"),
            make_box("SaddlePommel", (0.7, 1.15, 1.35), (2.1, 2.25, 5.25), atlas, "leather_dark"),
            make_box("SaddleCantle", (5.8, 1.15, 1.25), (7.1, 2.35, 5.35), atlas, "leather_dark"),
            make_box("Bedroll", (6.9, 0.75, 1.1), (8.6, 2.35, 5.5), atlas, "cloth", rot=(0.0, 0.0, 6.0)),
            make_box(
                "SaddleBagL",
                (2.2, -0.55, 5.55),
                (6.8, 1.65, 7.65),
                atlas,
                "leather",
                rot=(10.0, 0.0, 0.0),
                children=[make_box("BuckleL", (1.8, 0.85, 2.02), (2.8, 1.45, 2.24), atlas, "brass")],
            ),
            make_box(
                "SaddleBagR",
                (2.2, -0.55, -1.05),
                (6.8, 1.65, 1.05),
                atlas,
                "leather",
                rot=(-10.0, 0.0, 0.0),
                children=[make_box("BuckleR", (1.8, 0.85, -0.14), (2.8, 1.45, 0.08), atlas, "brass")],
            ),
            make_box(
                "LanternPost",
                (0.9, 1.35, 4.9),
                (1.65, 6.2, 5.65),
                atlas,
                "wood",
                pivot=(1.25, 1.4, 5.25),
                rot=(8.0, 0.0, -10.0),
                children=[
                    make_box(
                        "LanternArm",
                        (-2.4, 4.35, 0.05),
                        (0.65, 4.95, 0.65),
                        atlas,
                        "wood",
                        children=[
                            make_box(
                                "BrassLantern",
                                (0.1, -2.15, -0.45),
                                (1.6, -0.25, 1.05),
                                atlas,
                                {"north": "lantern", "east": "lantern", "south": "lantern", "west": "lantern", "up": "brass", "down": "brass"},
                                pivot=(0.85, -0.1, 0.3),
                                glow={"north": 235, "east": 235, "south": 235, "west": 235},
                            )
                        ],
                    )
                ],
            ),
        ],
    )

    body = make_box(
        "Body",
        (-8.0, 5.2, -5.5),
        (8.0, 8.2, 5.5),
        atlas,
        manta_skin,
        pivot=(0.0, 6.7, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "8.0", "posY": "1.5", "posZ": "5.5", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("BellyKeel", (1.5, -0.65, 1.4), (13.8, 0.3, 9.6), atlas, "belly"),
            make_box("HeadBrow", (-2.6, 0.55, 1.6), (1.4, 2.35, 9.4), atlas, manta_skin),
            make_box("HeadLobeL", (-5.8, 0.65, 8.3), (0.8, 2.15, 10.6), atlas, manta_skin, pivot=(0.4, 1.4, 9.3), rot=(0.0, -16.0, 5.0)),
            make_box("HeadLobeR", (-5.8, 0.65, 0.4), (0.8, 2.15, 2.7), atlas, manta_skin, pivot=(0.4, 1.4, 1.7), rot=(0.0, 16.0, 5.0)),
            make_box("EyeL", (-1.8, 1.05, 9.85), (0.2, 1.95, 10.85), atlas, "aqua_glow", glow=215),
            make_box("EyeR", (-1.8, 1.05, 0.15), (0.2, 1.95, 1.15), atlas, "aqua_glow", glow=215),
            make_box("BackGlowL", (0.4, 2.88, 7.2), (3.8, 3.08, 9.2), atlas, "aqua_glow", glow=200),
            make_box("BackGlowR", (0.4, 2.88, 1.8), (3.8, 3.08, 3.8), atlas, "aqua_glow", glow=200),
            make_box("RearMantle", (14.6, 0.45, 2.2), (18.4, 2.35, 8.8), atlas, manta_skin),
            make_wing("L", +1),
            make_wing("R", -1),
            make_tail_streamer("L", 6.6, -12.0),
            make_tail_streamer("R", 3.4, 12.0),
            saddle,
        ],
    )

    animations = [
        make_anim("hover", 48, [
            (0, {"Body": kf(oy=0.0),
                 "WingL_Inner": kf(rx=-10.0), "WingL_Mid": kf(rx=-6.0), "WingL_Tip": kf(rx=6.0),
                 "WingR_Inner": kf(rx=10.0),  "WingR_Mid": kf(rx=6.0),  "WingR_Tip": kf(rx=-6.0),
                 "TailL_Base": kf(rz=5.0), "TailR_Base": kf(rz=5.0), "BrassLantern": kf(rz=4.0)}),
            (12, {"Body": kf(oy=0.55),
                  "WingL_Inner": kf(rx=6.0),   "WingL_Mid": kf(rx=-12.0), "WingL_Tip": kf(rx=-10.0),
                  "WingR_Inner": kf(rx=-6.0),  "WingR_Mid": kf(rx=12.0),  "WingR_Tip": kf(rx=10.0),
                  "TailL_Base": kf(rz=-4.0), "TailR_Base": kf(rz=-4.0), "BrassLantern": kf(rz=-3.0)}),
            (24, {"Body": kf(oy=0.15),
                  "WingL_Inner": kf(rx=14.0),  "WingL_Mid": kf(rx=10.0),  "WingL_Tip": kf(rx=-12.0),
                  "WingR_Inner": kf(rx=-14.0), "WingR_Mid": kf(rx=-10.0), "WingR_Tip": kf(rx=12.0),
                  "TailL_Base": kf(rz=-7.0), "TailR_Base": kf(rz=-7.0), "BrassLantern": kf(rz=-6.0)}),
            (36, {"Body": kf(oy=-0.35),
                  "WingL_Inner": kf(rx=-4.0),  "WingL_Mid": kf(rx=12.0),  "WingL_Tip": kf(rx=14.0),
                  "WingR_Inner": kf(rx=4.0),   "WingR_Mid": kf(rx=-12.0), "WingR_Tip": kf(rx=-14.0),
                  "TailL_Base": kf(rz=2.0), "TailR_Base": kf(rz=2.0), "BrassLantern": kf(rz=2.0)}),
        ]),
        make_anim("fly", 32, [
            (0, {"Body": kf(oy=-0.2, rz=5.0),
                 "WingL_Inner": kf(rx=-20.0), "WingL_Mid": kf(rx=-12.0), "WingL_Tip": kf(rx=8.0),
                 "WingR_Inner": kf(rx=20.0),  "WingR_Mid": kf(rx=12.0),  "WingR_Tip": kf(rx=-8.0),
                 "TailL_Base": kf(rz=-6.0), "TailR_Base": kf(rz=-6.0), "BrassLantern": kf(rz=14.0)}),
            (8, {"Body": kf(oy=0.8, rz=2.0),
                 "WingL_Inner": kf(rx=10.0),  "WingL_Mid": kf(rx=-18.0), "WingL_Tip": kf(rx=-16.0),
                 "WingR_Inner": kf(rx=-10.0), "WingR_Mid": kf(rx=18.0),  "WingR_Tip": kf(rx=16.0),
                 "TailL_Base": kf(rz=4.0), "TailR_Base": kf(rz=4.0), "BrassLantern": kf(rz=10.0)}),
            (16, {"Body": kf(oy=0.35, rz=6.0),
                  "WingL_Inner": kf(rx=24.0),  "WingL_Mid": kf(rx=16.0),  "WingL_Tip": kf(rx=-14.0),
                  "WingR_Inner": kf(rx=-24.0), "WingR_Mid": kf(rx=-16.0), "WingR_Tip": kf(rx=14.0),
                  "TailL_Base": kf(rz=8.0), "TailR_Base": kf(rz=8.0), "BrassLantern": kf(rz=16.0)}),
            (24, {"Body": kf(oy=-0.4, rz=8.0),
                  "WingL_Inner": kf(rx=-6.0),  "WingL_Mid": kf(rx=18.0),  "WingL_Tip": kf(rx=20.0),
                  "WingR_Inner": kf(rx=6.0),   "WingR_Mid": kf(rx=-18.0), "WingR_Tip": kf(rx=-20.0),
                  "TailL_Base": kf(rz=-2.0), "TailR_Base": kf(rz=-2.0), "BrassLantern": kf(rz=12.0)}),
        ]),
        make_anim("hurt", 12, [
            (0, {"Body": kf()}),
            (5, {"Body": kf(oy=0.7, rz=-12.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0, {"Body": kf()}),
            (14, {"Body": kf(oy=-4.5, rx=14.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "galewingmanta", [body], animations)
    out = ASSETS / "shapes" / "entity" / "galewingmanta.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


def build_modicon() -> None:
    img = Image.new("RGBA", (128, 128), (22, 28, 46, 255))
    d = ImageDraw.Draw(img)
    d.rectangle([4, 4, 123, 123], outline=(206, 164, 82, 255), width=4)
    d.rectangle([12, 12, 115, 115], fill=(32, 42, 68, 255), outline=(66, 214, 224, 255), width=2)
    outer = [(64, 20), (96, 40), (96, 88), (64, 108), (32, 88), (32, 40)]
    inner = [(64, 34), (84, 46), (84, 82), (64, 94), (44, 82), (44, 46)]
    d.polygon(outer, fill=(142, 102, 46, 255), outline=(232, 196, 110, 255))
    d.polygon(inner, fill=(68, 226, 232, 255), outline=(224, 255, 252, 255))
    d.polygon([(64, 44), (74, 64), (64, 84), (54, 64)], fill=(238, 255, 255, 255))
    img.save(ROOT / "modicon.png")


def count_elements(elems: list[dict[str, Any]]) -> int:
    total = 0
    for e in elems:
        if e.get("faces"):
            total += 1
        total += count_elements(e.get("children", []))
    return total


def main() -> None:
    from creatures_juveniles import (
        build_cindernewt,
        build_cloudling,
        build_driftray,
        build_item_icons,
        build_kelppup,
        build_pebbleshell,
        build_quartzhatchling,
        build_silkgrub,
    )
    from creatures_land import build_kilndrake, build_mossback, build_tidehound
    from creatures_sky import build_aurelung, build_lumenmoth, build_prismwyvern, build_sovereignwyrm

    specs = [
        ("chronofox", build_chronofox()),
        ("glimmerkit", build_glimmerkit()),
        ("galewingmanta", build_galewingmanta()),
        ("aurelung", build_aurelung()),
        ("prismwyvern", build_prismwyvern()),
        ("lumenmoth", build_lumenmoth()),
        ("kilndrake", build_kilndrake()),
        ("tidehound", build_tidehound()),
        ("mossback", build_mossback()),
        ("cloudling", build_cloudling()),
        ("quartzhatchling", build_quartzhatchling()),
        ("cindernewt", build_cindernewt()),
        ("silkgrub", build_silkgrub()),
        ("driftray", build_driftray()),
        ("kelppup", build_kelppup()),
        ("pebbleshell", build_pebbleshell()),
        ("sovereignwyrm", build_sovereignwyrm()),
    ]
    build_item_icons()
    if not (ROOT / "modicon.png").exists():
        build_modicon()
    for name, doc in specs:
        print(f"{name:16s} {count_elements(doc['elements']):3d} cuboids, {len(doc['animations'])} animations")


if __name__ == "__main__":
    main()
