"""Shared Vintage Story 1.22 native cuboid JSON & painterly 128x128 atlas builder."""
from __future__ import annotations

import hashlib
import math
import random
from pathlib import Path
from typing import Any

from PIL import Image

from graze import graze
from knees import knees
from lay_down import lay
from strikes import strikes

ROOT = Path(__file__).resolve().parent.parent
ASSETS = ROOT / "assets" / "aetherkin"


class Atlas128:
    """128x128 atlas organized into 16x16 painterly tiles (col 0..7, row 0..7)."""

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
                elif style == "scales":
                    # Overlapping scalloped dragon/fish scales
                    row_i = dy // 4
                    shift = 2 if (row_i % 2 == 1) else 0
                    sx = ((dx + shift) % 4) / 3.0
                    sy = (dy % 4) / 3.0
                    rim = 0.32 if (sy > 0.72 or abs(sx - 0.5) > 0.42) else 0.0
                    noise = (self.rng.random() - 0.5) * 0.18
                    t = max(0.0, min(1.0, 0.24 + sy * 0.35 + rim + noise))
                elif style == "crystal":
                    # Faceted sharp crystalline diagonals with specular highlights
                    facet = abs(((u * 1.7 + v * 1.1) % 0.6) - 0.3) * 2.4
                    edge_hi = -0.25 if (dx in (1, 14) or dy in (1, 14)) else 0.0
                    speck = (self.rng.random() - 0.5) * 0.12
                    t = max(0.0, min(1.0, facet + edge_hi + speck))
                elif style == "magma":
                    # Cracked basalt crust over glowing molten veins
                    crack = math.sin(dx * 0.85 + math.sin(dy * 0.7) * 2.2)
                    crack2 = math.cos(dy * 0.9 - math.sin(dx * 0.6) * 1.8)
                    is_vein = abs(crack + crack2) < 0.36
                    if is_vein and accent:
                        self.px[x0 + dx, y0 + dy] = (accent[0], accent[1], accent[2], 255)
                        continue
                    grain = (self.rng.random() - 0.5) * 0.26
                    t = max(0.0, min(1.0, 0.55 + grain))
                elif style == "moth_wing":
                    # Velvety scalloped moth wing with subtle venation & golden rim
                    border = dx in (0, 1, 14, 15) or dy in (0, 1, 14, 15)
                    vein = (abs(u - 0.5) < 0.06) or (abs(v - 0.5) < 0.06)
                    if border and accent:
                        self.px[x0 + dx, y0 + dy] = (accent[0], accent[1], accent[2], 255)
                        continue
                    powder = (self.rng.random() - 0.5) * 0.20
                    t = max(0.0, min(1.0, 0.32 + (0.28 if vein else 0.0) + v * 0.25 + powder))
                elif style == "moss":
                    # Tufted velvety woodland moss with tiny bright flecks
                    clump = math.sin(dx * 0.9) * math.cos(dy * 0.9) * 0.22
                    speck = (self.rng.random() - 0.5) * 0.34
                    t = max(0.0, min(1.0, 0.42 + clump + speck))
                elif style == "bark":
                    # Deep vertical wood/stone bark ridges
                    ridge = math.sin(dx * 1.65 + math.sin(dy * 0.5) * 0.8) * 0.28
                    speck = (self.rng.random() - 0.5) * 0.22
                    t = max(0.0, min(1.0, 0.48 + ridge + speck))
                elif style == "wicker":
                    # Cross-woven basket weave
                    cell_x = (dx // 3) % 2
                    cell_y = (dy // 3) % 2
                    weave = 0.25 if (cell_x ^ cell_y) else 0.68
                    gap = 0.22 if (dx % 3 == 0 or dy % 3 == 0) else 0.0
                    t = max(0.0, min(1.0, weave + gap + (self.rng.random() - 0.5) * 0.14))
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
                elif style == "leather":
                    border = dx in (0, 15) or dy in (0, 15)
                    stitch = (dx in (2, 13) or dy in (2, 13)) and ((dx + dy) % 3 == 0)
                    grain = (self.rng.random() - 0.5) * 0.22 + 0.38
                    t = 0.88 if border else (0.12 if stitch else max(0.0, min(1.0, grain)))
                elif style == "eye_dragon":
                    # Fierce dark-rimmed glowing slit-pupil dragon eye
                    if dy <= 2 or dy >= 13 or dx <= 1 or dx >= 14:
                        self.px[x0 + dx, y0 + dy] = (24, 18, 18, 255)
                        continue
                    if 7 <= dx <= 8 and 4 <= dy <= 11:
                        self.px[x0 + dx, y0 + dy] = (22, 14, 12, 255)
                        continue
                    if 4 <= dx <= 5 and 4 <= dy <= 6:
                        self.px[x0 + dx, y0 + dy] = (252, 250, 238, 255)
                        continue
                    t = 0.2 + math.hypot(u - 0.5, v - 0.5) * 0.75
                elif style == "eye_moth":
                    # Large glossy dark insect eye with warm specular shine
                    if dx <= 1 or dx >= 14 or dy <= 1 or dy >= 14:
                        self.px[x0 + dx, y0 + dy] = (22, 28, 20, 255)
                        continue
                    if 3 <= dx <= 6 and 3 <= dy <= 6:
                        self.px[x0 + dx, y0 + dy] = (232, 246, 224, 255)
                        continue
                    t = 0.35 + math.hypot(u - 0.5, v - 0.5) * 0.65
                else:
                    t = 0.5

                r = self._clamp(c_light[0] * (1 - t) + c_dark[0] * t)
                g = self._clamp(c_light[1] * (1 - t) + c_dark[1] * t)
                b = self._clamp(c_light[2] * (1 - t) + c_dark[2] * t)
                if style == "moss" and accent and self.rng.random() < 0.06:
                    r, g, b = accent
                elif style == "scales" and accent and (dx + dy) % 7 == 0 and self.rng.random() < 0.25:
                    r, g, b = accent
                self.px[x0 + dx, y0 + dy] = (r, g, b, 255)

        self.tiles[name] = (x0 + 1, y0 + 1, x0 + 15, y0 + 15)

    def save(self, path: Path) -> None:
        path.parent.mkdir(parents=True, exist_ok=True)
        self.img.save(path)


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


def count_elements(elems: list[dict[str, Any]]) -> int:
    total = 0
    for e in elems:
        if e.get("faces"):
            total += 1
        total += count_elements(e.get("children", []))
    return total
