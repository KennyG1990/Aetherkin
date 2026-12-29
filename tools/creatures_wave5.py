#!/usr/bin/env python3
"""Wave 5 Gold-Standard Creature Builders (Coastal Monsoon & Peat Bog Families):
  26. tidenewt         - Stage I coral-frilled coastal drakeling (Maelstrom Draconidae)
  27. tempestleviathan - Stage II/Elder wave-skimming Monsoon Sea-Dragon sky-mount (Maelstrom Draconidae)
  28. mireling         - Stage I wide-eyed mossy bog hatchling (Fen Basiliscidae)
  29. bogstalker       - Stage II/Elder heavy bark-armored Fen Basilisk land mount (Fen Basiliscidae)

Run directly (`python tools/creatures_wave5.py`) to generate all 4 native VS 1.22.8
JSON shapes and painterly 128x128 RGBA texture atlases.
"""
from __future__ import annotations

import json
import math
from typing import Any

from shape_kit import ASSETS, Atlas128, count_elements, kf, make_anim, make_box, make_shape_doc


def paint_round_eye(
    atlas: Atlas128,
    name: str,
    col: int,
    row: int,
    iris_light: tuple[int, int, int],
    iris_dark: tuple[int, int, int],
    rim: tuple[int, int, int] = (20, 32, 34),
) -> None:
    """Expressive luminous round juvenile eye with dark pupil & bright specular catchlight."""
    x0, y0 = col * 16, row * 16
    for dy in range(16):
        for dx in range(16):
            r = math.hypot((dx - 7.5) / 6.8, (dy - 7.5) / 6.8)
            if r > 1.02 or dx in (0, 15) or dy in (0, 15):
                atlas.px[x0 + dx, y0 + dy] = (rim[0], rim[1], rim[2], 255)
            elif r < 0.36:
                atlas.px[x0 + dx, y0 + dy] = (14, 22, 24, 255)
            else:
                t = max(0.0, min(1.0, (r - 0.36) / 0.64))
                atlas.px[x0 + dx, y0 + dy] = (
                    int(iris_light[0] * (1 - t) + iris_dark[0] * t),
                    int(iris_light[1] * (1 - t) + iris_dark[1] * t),
                    int(iris_light[2] * (1 - t) + iris_dark[2] * t),
                    255,
                )
    for px_i, py_i in ((5, 5), (6, 5), (5, 6), (10, 10)):
        atlas.px[x0 + px_i, y0 + py_i] = (250, 255, 252, 255)
    atlas.tiles[name] = (x0 + 1, y0 + 1, x0 + 15, y0 + 15)


# ---------------------------------------------------------------------------
# 26. TIDE NEWT (Stage I Coral-Frilled Coastal Drakeling)
# ---------------------------------------------------------------------------

def build_tidenewt() -> dict[str, Any]:
    atlas = Atlas128("tidenewt_v1")
    atlas.paint_tile("sea_teal", 0, 0, (92, 188, 184), (34, 96, 106), "scales", accent=(168, 242, 236))
    atlas.paint_tile("deep_teal", 1, 0, (54, 128, 134), (20, 58, 72), "scales")
    atlas.paint_tile("belly_aqua", 2, 0, (218, 244, 238), (146, 198, 194), "scales")
    atlas.paint_tile("coral_frill", 3, 0, (254, 148, 132), (192, 68, 62), "glow")
    atlas.paint_tile("aqua_fin", 4, 0, (148, 248, 242), (46, 174, 186), "gradient_v")
    atlas.paint_tile("aqua_glow", 5, 0, (186, 254, 250), (62, 206, 222), "glow")
    atlas.paint_tile("claw_slate", 6, 0, (52, 82, 88), (22, 38, 44), "metal")
    paint_round_eye(atlas, "eye_aqua", 7, 0, (176, 252, 246), (34, 152, 168))
    atlas.save(ASSETS / "textures" / "entity" / "tidenewt.png")

    newt_body = {
        "north": "sea_teal",
        "east": "sea_teal",
        "south": "sea_teal",
        "west": "sea_teal",
        "up": "deep_teal",
        "down": "belly_aqua",
    }

    def make_leg(name: str, x_pos: float, z_pos: float, sign: int) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -2.5, z_pos),
            (x_pos + 1.8, 1.1, z_pos + 1.6),
            atlas,
            "sea_teal",
            pivot=(x_pos + 0.9, 0.85, z_pos + 0.8),
            rot=(sign * 12.0, 0.0, 0.0),
            children=[
                make_box(f"{name}_WebFoot", (-0.95, -0.15, 0.05), (1.7, 0.65, 1.55), atlas, "claw_slate"),
            ],
        )

    def make_coral_gills(side: str, sign: int) -> dict[str, Any]:
        z0 = 3.5 if sign > 0 else -1.8
        z1 = 5.4 if sign > 0 else 0.1
        piv_z = 3.6 if sign > 0 else 0.0
        return make_box(
            f"Gill{side}_Upper",
            (2.4, 1.7, z0),
            (3.7, 2.7, z1),
            atlas,
            "coral_frill",
            pivot=(2.8, 2.2, piv_z),
            rot=(sign * 20.0, sign * 24.0, 18.0),
            glow=205,
            children=[
                make_box(
                    f"Gill{side}_Lower",
                    (0.2, -1.2, 0.0),
                    (1.3, -0.2, 1.8),
                    atlas,
                    "coral_frill",
                    pivot=(0.6, -0.7, 0.9),
                    rot=(-sign * 16.0, sign * 10.0, -14.0),
                    glow=195,
                ),
            ],
        )

    head = make_box(
        "Head",
        (-3.6, 1.1, 0.7),
        (1.0, 4.3, 4.3),
        atlas,
        {"north": "sea_teal", "east": "deep_teal", "south": "sea_teal", "west": "sea_teal", "up": "deep_teal", "down": "belly_aqua"},
        pivot=(0.6, 2.2, 2.5),
        rot=(0.0, 0.0, 4.0),
        children=[
            make_box("Snout", (-2.0, 0.35, 0.65), (0.6, 2.2, 2.95), atlas, "sea_teal"),
            make_box("Jaw", (-1.7, -0.2, 0.85), (0.8, 0.6, 2.75), atlas, "belly_aqua"),
            make_box("EyeL", (0.2, 1.45, 3.35), (1.7, 2.75, 3.85), atlas, "eye_aqua", glow=235),
            make_box("EyeR", (0.2, 1.45, -0.25), (1.7, 2.75, 0.25), atlas, "eye_aqua", glow=235),
            make_coral_gills("L", +1),
            make_coral_gills("R", -1),
        ],
    )

    tail = make_box(
        "Tail1",
        (8.6, 0.55, 1.1),
        (14.4, 2.85, 3.9),
        atlas,
        newt_body,
        pivot=(9.0, 1.7, 2.5),
        rot=(0.0, 0.0, -4.0),
        children=[
            make_box("TailFin1", (1.0, 2.1, 1.05), (5.2, 3.8, 1.75), atlas, "aqua_fin", glow=190),
            make_box(
                "Tail2",
                (5.4, 0.2, 0.5),
                (11.4, 1.85, 2.3),
                atlas,
                "deep_teal",
                pivot=(5.6, 1.0, 1.4),
                children=[
                    make_box("TailFinTip", (3.6, -0.25, 0.5), (8.2, 2.05, 1.3), atlas, "aqua_glow", glow=215),
                ],
            ),
        ],
    )

    body = make_box(
        "Body",
        (-4.5, 2.5, -2.5),
        (4.7, 6.0, 2.5),
        atlas,
        newt_body,
        pivot=(0.1, 4.25, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "4.6", "posY": "1.75", "posZ": "2.5", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("DorsalFin1", (1.4, 3.2, 2.15), (5.0, 5.2, 2.85), atlas, "aqua_fin", rot=(0.0, 0.0, 12.0), glow=190),
            make_box("DorsalFin2", (5.0, 3.1, 2.15), (8.4, 5.0, 2.85), atlas, "aqua_glow", rot=(0.0, 0.0, 16.0), glow=200),
            make_leg("LegFL", 1.2, 3.9, +1),
            make_leg("LegFR", 1.2, -0.5, -1),
            make_leg("LegBL", 6.2, 3.8, +1),
            make_leg("LegBR", 6.2, -0.4, -1),
            head,
            tail,
        ],
    )

    animations = [
        make_anim("idle", 36, [
            (0,  {"Body": kf(oy=0.0),  "Head": kf(rz=2.0),  "Tail1": kf(ry=9.0),  "Tail2": kf(ry=-8.0)}),
            (9,  {"Body": kf(oy=0.18), "Head": kf(rz=-2.5), "Tail1": kf(ry=-9.0), "Tail2": kf(ry=9.0)}),
            (18, {"Body": kf(oy=0.0),  "Head": kf(rz=1.5),  "Tail1": kf(ry=8.0),  "Tail2": kf(ry=-7.0)}),
            (27, {"Body": kf(oy=-0.1), "Head": kf(rz=-2.0), "Tail1": kf(ry=-8.0), "Tail2": kf(ry=8.0)}),
        ]),
        make_anim("walk", 22, [
            (0,  {"Body": kf(oy=0.0),  "LegFL": kf(rz=26.0),  "LegBR": kf(rz=24.0),  "LegFR": kf(rz=-24.0), "LegBL": kf(rz=-22.0), "Tail1": kf(ry=16.0),  "Tail2": kf(ry=-14.0)}),
            (6,  {"Body": kf(oy=0.28), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=6.0)}),
            (11, {"Body": kf(oy=0.0),  "LegFL": kf(rz=-24.0), "LegBR": kf(rz=-22.0), "LegFR": kf(rz=26.0),  "LegBL": kf(rz=24.0),  "Tail1": kf(ry=-16.0), "Tail2": kf(ry=14.0)}),
            (17, {"Body": kf(oy=0.28), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=-6.0)}),
        ]),
        make_anim("run", 14, [
            (0,  {"Body": kf(oy=0.0, rz=-5.0), "LegFL": kf(rz=38.0),  "LegFR": kf(rz=32.0),  "LegBL": kf(rz=-36.0), "LegBR": kf(rz=-30.0), "Tail1": kf(ry=18.0)}),
            (4,  {"Body": kf(oy=0.6, rz=4.0),  "LegFL": kf(rz=-16.0), "LegFR": kf(rz=-14.0), "LegBL": kf(rz=18.0),  "LegBR": kf(rz=16.0),  "Tail1": kf(ry=-18.0)}),
            (7,  {"Body": kf(oy=0.1, rz=6.0),  "LegFL": kf(rz=-34.0), "LegFR": kf(rz=-30.0), "LegBL": kf(rz=34.0),  "LegBR": kf(rz=30.0),  "Tail1": kf(ry=-16.0)}),
            (11, {"Body": kf(oy=0.45, rz=-4.0),"LegFL": kf(rz=16.0),  "LegFR": kf(rz=14.0),  "LegBL": kf(rz=-16.0), "LegBR": kf(rz=-14.0), "Tail1": kf(ry=16.0)}),
        ]),
        make_anim("sit", 24, [
            (0,  {"Body": kf(oy=-1.4, rz=-6.0), "Head": kf(rz=8.0), "Tail1": kf(ry=28.0), "Tail2": kf(ry=32.0), "LegFL": kf(rz=22.0), "LegFR": kf(rz=22.0), "LegBL": kf(rz=-34.0), "LegBR": kf(rz=-34.0)}),
            (12, {"Body": kf(oy=-1.3, rz=-7.0), "Head": kf(rz=9.0), "Tail1": kf(ry=24.0), "Tail2": kf(ry=28.0), "LegFL": kf(rz=22.0), "LegFR": kf(rz=22.0), "LegBL": kf(rz=-34.0), "LegBR": kf(rz=-34.0)}),
        ]),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=0.7, rz=-14.0), "Head": kf(rz=-12.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-2.2, rx=92.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "tidenewt", [body], animations)
    out = ASSETS / "shapes" / "entity" / "tidenewt.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 27. TEMPEST LEVIATHAN (Stage II / Indeterminate Elder Monsoon Sea-Dragon)
# ---------------------------------------------------------------------------

def build_tempestleviathan() -> dict[str, Any]:
    atlas = Atlas128("tempestleviathan_v1")
    atlas.paint_tile("ocean_scale", 0, 0, (78, 162, 174), (24, 68, 92), "scales", accent=(148, 244, 246))
    atlas.paint_tile("abyssal_blue", 1, 0, (44, 96, 126), (16, 38, 64), "scales")
    atlas.paint_tile("belly_silver", 2, 0, (216, 240, 244), (134, 184, 198), "scales")
    atlas.paint_tile("hydro_sail", 3, 0, (148, 250, 248), (42, 174, 196), "gradient_v")
    atlas.paint_tile("aqua_glow", 4, 0, (186, 254, 252), (56, 212, 232), "glow")
    atlas.paint_tile("coral_edge", 5, 0, (246, 152, 142), (168, 66, 74), "glow")
    atlas.paint_tile("eye_aqua", 6, 0, (188, 255, 250), (24, 168, 192), "eye_dragon")
    atlas.paint_tile("claw_abyss", 7, 0, (46, 68, 84), (16, 26, 38), "metal")
    atlas.paint_tile("saddle_leather", 0, 1, (98, 72, 54), (48, 34, 24), "leather")
    atlas.paint_tile("brass_trim", 1, 1, (224, 186, 94), (124, 88, 30), "metal")
    atlas.save(ASSETS / "textures" / "entity" / "tempestleviathan.png")

    lev_body = {
        "north": "ocean_scale",
        "east": "ocean_scale",
        "south": "ocean_scale",
        "west": "belly_silver",
        "up": "abyssal_blue",
        "down": "belly_silver",
    }

    def make_hydrofoil_wing(side: str, sign: int) -> dict[str, Any]:
        # Body Z spans [-4.2, +4.2] -> width 8.4.
        # WingL_Mid spans local [13.6, 28.4] (depth 14.8); WingR_Mid spans local [-14.4, 0.4] (depth 14.8).
        if sign > 0:
            z0, z1, p1 = 8.2, 22.4, 8.4
            m0, m1, p2 = 13.6, 28.4, 14.0
            t0, t1, p3 = 14.2, 26.8, 14.6
            spur_z0, spur_z1 = 12.6, 14.6
            tip_q0, tip_q1 = 1.4, 12.4
        else:
            z0, z1, p1 = -14.0, 0.2, 0.0
            m0, m1, p2 = -14.4, 0.4, 0.2
            t0, t1, p3 = -12.2, 0.4, 0.2
            spur_z0, spur_z1 = 0.2, 2.2
            tip_q0, tip_q1 = 0.2, 11.2

        return make_box(
            f"Wing{side}_Inner",
            (1.6, 3.6, z0),
            (6.8, 5.4, z1),
            atlas,
            "abyssal_blue",
            pivot=(3.0, 4.5, p1),
            rot=(-sign * 14.0, sign * 6.0, 0.0),
            children=[
                make_box(f"Wing{side}_HydroSail1", (3.2, -0.35, 0.6), (14.4, 0.7, 13.6), atlas, "hydro_sail", glow=185),
                make_box(f"Wing{side}_CoralTrim1", (12.6, -0.4, 1.2), (15.4, 0.55, 13.0), atlas, "aqua_glow", glow=210),
                make_box(
                    f"Wing{side}_Mid",
                    (0.2, 0.15, m0),
                    (5.2, 1.5, m1),
                    atlas,
                    "abyssal_blue",
                    pivot=(1.8, 0.85, p2),
                    rot=(-sign * 9.0, sign * 10.0, 0.0),
                    children=[
                        make_box(f"Wing{side}_HydroSpur", (-2.4, 0.3, spur_z0), (0.6, 1.4, spur_z1), atlas, "aqua_glow", rot=(0.0, 0.0, -18.0), glow=215),
                        make_box(f"Wing{side}_HydroSail2", (2.6, -0.3, 0.5), (14.6, 0.65, 14.3), atlas, "hydro_sail", glow=200),
                        make_box(
                            f"Wing{side}_Tip",
                            (0.4, 0.1, t0),
                            (4.4, 1.1, t1),
                            atlas,
                            "ocean_scale",
                            pivot=(1.6, 0.6, p3),
                            rot=(sign * 8.0, sign * 14.0, 0.0),
                            children=[
                                make_box(f"Wing{side}_TipVane", (2.2, -0.25, tip_q0), (12.4, 0.6, tip_q1), atlas, "aqua_glow", glow=225),
                            ],
                        ),
                    ],
                ),
            ],
        )

    head = make_box(
        "Head",
        (-6.0, 4.4, -0.5),
        (1.6, 9.0, 5.1),
        atlas,
        {"north": "ocean_scale", "east": "abyssal_blue", "south": "ocean_scale", "west": "ocean_scale", "up": "abyssal_blue", "down": "belly_silver"},
        pivot=(1.0, 5.8, 2.3),
        rot=(0.0, 0.0, 22.0),
        children=[
            make_box("Snout", (-4.4, 0.8, 0.7), (0.8, 3.4, 4.9), atlas, "ocean_scale"),
            make_box("Jaw", (-4.0, -0.35, 1.0), (1.0, 1.0, 4.6), atlas, "belly_silver"),
            make_box("EyeL", (0.2, 2.2, 5.15), (2.1, 3.4, 5.8), atlas, "eye_aqua", glow=240),
            make_box("EyeR", (0.2, 2.2, -0.2), (2.1, 3.4, 0.45), atlas, "eye_aqua", glow=240),
            make_box("HornL", (3.2, 3.4, 3.9), (4.6, 9.2, 5.1), atlas, "aqua_glow", pivot=(3.8, 3.8, 4.5), rot=(18.0, 0.0, 48.0), glow=210),
            make_box("HornR", (3.2, 3.4, 0.5), (4.6, 9.2, 1.7), atlas, "aqua_glow", pivot=(3.8, 3.8, 1.1), rot=(-18.0, 0.0, 48.0), glow=210),
            make_box("GillFrillL", (3.0, 0.5, 5.2), (7.2, 2.9, 6.6), atlas, "hydro_sail", rot=(18.0, -14.0, 12.0), glow=200),
            make_box("GillFrillR", (3.0, 0.5, -1.0), (7.2, 2.9, 0.4), atlas, "hydro_sail", rot=(-18.0, 14.0, 12.0), glow=200),
            make_box("BarbelL", (-2.6, -1.4, 4.2), (-1.4, 0.4, 4.9), atlas, "aqua_glow", pivot=(-2.0, 0.2, 4.55), rot=(12.0, 0.0, 26.0), glow=195),
            make_box("BarbelR", (-2.6, -1.4, 0.7), (-1.4, 0.4, 1.4), atlas, "aqua_glow", pivot=(-2.0, 0.2, 1.05), rot=(-12.0, 0.0, 26.0), glow=195),
        ],
    )

    neck = make_box(
        "Neck",
        (-5.8, 2.8, 1.9),
        (2.2, 9.8, 6.5),
        atlas,
        lev_body,
        pivot=(1.6, 4.2, 4.2),
        rot=(0.0, 0.0, -24.0),
        children=[
            make_box("NeckFin1", (4.4, 1.8, 1.6), (7.8, 5.4, 3.0), atlas, "hydro_sail", rot=(0.0, 0.0, 20.0), glow=205),
            make_box("NeckFin2", (4.6, 5.0, 1.7), (7.6, 8.0, 2.9), atlas, "aqua_glow", rot=(0.0, 0.0, 24.0), glow=215),
            head,
        ],
    )

    # 4-segment fluke-tailed marine rudder tail
    tail4 = make_box(
        "Tail4",
        (6.8, 0.2, 0.4),
        (14.0, 2.2, 2.4),
        atlas,
        "abyssal_blue",
        pivot=(7.0, 1.2, 1.4),
        children=[
            make_box("TailFluke", (6.2, -0.5, -0.2), (14.2, 2.6, 2.2), atlas, "aqua_glow", rot=(0.0, 0.0, 12.0), glow=230),
            make_box("TailFin4", (2.6, 1.8, 0.55), (7.6, 4.4, 1.45), atlas, "hydro_sail", rot=(0.0, 0.0, 24.0), glow=215),
        ],
    )
    tail3 = make_box(
        "Tail3",
        (7.6, 0.25, 0.5),
        (15.2, 2.95, 3.3),
        atlas,
        lev_body,
        pivot=(7.8, 1.6, 1.9),
        children=[
            make_box("TailFin3", (1.8, 2.4, 0.9), (6.0, 4.8, 1.9), atlas, "hydro_sail", rot=(0.0, 0.0, 22.0), glow=205),
            tail4,
        ],
    )
    tail2 = make_box(
        "Tail2",
        (8.4, 0.3, 0.6),
        (16.8, 3.9, 4.4),
        atlas,
        lev_body,
        pivot=(8.6, 2.1, 2.5),
        children=[
            make_box("TailFin2", (2.0, 3.2, 1.3), (6.4, 6.0, 2.5), atlas, "hydro_sail", rot=(0.0, 0.0, 20.0), glow=205),
            tail3,
        ],
    )
    tail1 = make_box(
        "Tail1",
        (16.0, 1.6, 1.7),
        (25.2, 5.8, 6.7),
        atlas,
        lev_body,
        pivot=(16.4, 3.7, 4.2),
        children=[
            make_box("TailFin1", (2.2, 3.8, 1.9), (6.6, 7.0, 3.1), atlas, "hydro_sail", rot=(0.0, 0.0, 20.0), glow=205),
            tail2,
        ],
    )

    # Saddle spans x=4.2..12.8 on Body -> dorsal BackFin1 (0.8..3.8) & BackFin2 (13.4..16.2) stay strictly clear!
    saddle = make_box(
        "Saddle",
        (4.2, 6.4, 0.2),
        (12.8, 7.9, 8.2),
        atlas,
        "saddle_leather",
        attachmentpoints=[
            {"code": "Rider", "posX": "4.3", "posY": "1.9", "posZ": "4.0", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("SaddlePommel", (0.2, 1.2, 1.5), (2.0, 3.3, 6.5), atlas, "saddle_leather", rot=(0.0, 0.0, -14.0)),
            make_box("SaddleCantle", (6.6, 1.2, 1.2), (8.4, 3.5, 6.8), atlas, "saddle_leather", rot=(0.0, 0.0, 16.0)),
            make_box("SaddleBuckleL", (3.6, -2.6, 7.9), (4.8, -1.2, 8.4), atlas, "brass_trim"),
            make_box("SaddleBuckleR", (3.6, -2.6, -0.4), (4.8, -1.2, 0.1), atlas, "brass_trim"),
        ],
    )

    def make_sea_leg(name: str, x_pos: float, z_pos: float, sign: int) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -4.6, z_pos),
            (x_pos + 3.4, 2.0, z_pos + 2.6),
            atlas,
            "abyssal_blue",
            pivot=(x_pos + 1.7, 1.4, z_pos + 1.3),
            rot=(sign * 10.0, 0.0, 28.0),
            children=[
                make_box(f"{name}_WebClaw", (-1.4, -1.2, 0.15), (2.6, 0.45, 2.45), atlas, "claw_abyss"),
            ],
        )

    body = make_box(
        "Body",
        (-8.2, 9.0, -4.2),
        (8.6, 15.6, 4.2),
        atlas,
        lev_body,
        pivot=(0.2, 12.3, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "8.4", "posY": "3.3", "posZ": "4.2", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("BackFin1", (0.8, 6.2, 3.5), (3.8, 10.4, 4.9), atlas, "hydro_sail", rot=(0.0, 0.0, 22.0), glow=210),
            make_box("BackFin2", (13.4, 6.0, 3.6), (16.2, 9.6, 4.8), atlas, "aqua_glow", rot=(0.0, 0.0, 26.0), glow=215),
            make_box("ChestStrap", (1.0, -0.35, -0.35), (2.8, 6.4, 8.75), atlas, "saddle_leather"),
            make_sea_leg("LegFL", 1.8, 6.2, +1),
            make_sea_leg("LegFR", 1.8, -0.4, -1),
            make_sea_leg("LegBL", 11.4, 6.0, +1),
            make_sea_leg("LegBR", 11.4, -0.2, -1),
            make_hydrofoil_wing("L", +1),
            make_hydrofoil_wing("R", -1),
            saddle,
            neck,
            tail1,
        ],
    )

    animations = [
        make_anim("hover", 42, [
            (0,  {"Body": kf(oy=0.0),  "WingL_Inner": kf(rx=-16.0), "WingL_Mid": kf(rx=-10.0), "WingL_Tip": kf(rx=8.0),   "WingR_Inner": kf(rx=16.0),  "WingR_Mid": kf(rx=10.0),  "WingR_Tip": kf(rx=-8.0),  "Tail1": kf(ry=10.0, rz=4.0),  "Tail2": kf(ry=-10.0)}),
            (11, {"Body": kf(oy=0.9),  "WingL_Inner": kf(rx=15.0),  "WingL_Mid": kf(rx=-12.0), "WingL_Tip": kf(rx=-11.0), "WingR_Inner": kf(rx=-15.0), "WingR_Mid": kf(rx=12.0),  "WingR_Tip": kf(rx=11.0),  "Tail1": kf(ry=-10.0, rz=-4.0),"Tail2": kf(ry=10.0)}),
            (21, {"Body": kf(oy=0.2),  "WingL_Inner": kf(rx=24.0),  "WingL_Mid": kf(rx=12.0),  "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-24.0), "WingR_Mid": kf(rx=-12.0), "WingR_Tip": kf(rx=12.0),  "Tail1": kf(ry=-8.0, rz=-6.0), "Tail2": kf(ry=8.0)}),
            (32, {"Body": kf(oy=-0.6), "WingL_Inner": kf(rx=-5.0),  "WingL_Mid": kf(rx=12.0),  "WingL_Tip": kf(rx=12.0),  "WingR_Inner": kf(rx=5.0),   "WingR_Mid": kf(rx=-12.0), "WingR_Tip": kf(rx=-12.0), "Tail1": kf(ry=8.0, rz=3.0),   "Tail2": kf(ry=-8.0)}),
        ]),
        make_anim("fly", 30, [
            (0,  {"Body": kf(oy=-0.2, rz=4.0), "Neck": kf(rz=-4.0), "WingL_Inner": kf(rx=-22.0), "WingL_Mid": kf(rx=-14.0), "WingL_Tip": kf(rx=10.0),  "WingR_Inner": kf(rx=22.0),  "WingR_Mid": kf(rx=14.0),  "WingR_Tip": kf(rx=-10.0), "Tail1": kf(ry=14.0, rz=6.0),  "Tail2": kf(ry=-14.0)}),
            (8,  {"Body": kf(oy=1.0, rz=2.0),  "Neck": kf(rz=-2.0), "WingL_Inner": kf(rx=18.0),  "WingL_Mid": kf(rx=-14.0), "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-18.0), "WingR_Mid": kf(rx=14.0),  "WingR_Tip": kf(rx=12.0),  "Tail1": kf(ry=-14.0, rz=-3.0),"Tail2": kf(ry=14.0)}),
            (15, {"Body": kf(oy=0.3, rz=3.0),  "Neck": kf(rz=-3.0), "WingL_Inner": kf(rx=28.0),  "WingL_Mid": kf(rx=14.0),  "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-28.0), "WingR_Mid": kf(rx=-14.0), "WingR_Tip": kf(rx=12.0),  "Tail1": kf(ry=-10.0, rz=-7.0),"Tail2": kf(ry=10.0)}),
            (23, {"Body": kf(oy=-0.7, rz=5.0), "Neck": kf(rz=-5.0), "WingL_Inner": kf(rx=-7.0),  "WingL_Mid": kf(rx=14.0),  "WingL_Tip": kf(rx=14.0),  "WingR_Inner": kf(rx=7.0),   "WingR_Mid": kf(rx=-14.0), "WingR_Tip": kf(rx=-14.0), "Tail1": kf(ry=12.0, rz=4.0),  "Tail2": kf(ry=-12.0)}),
        ]),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=1.0, rz=-14.0), "Head": kf(rz=-16.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-8.2, rx=94.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "tempestleviathan", [body], animations)
    out = ASSETS / "shapes" / "entity" / "tempestleviathan.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 28. MIRELING (Stage I Mossy Willow-Green Bog Hatchling)
# ---------------------------------------------------------------------------

def build_mireling() -> dict[str, Any]:
    atlas = Atlas128("mireling_v1")
    atlas.paint_tile("willow_moss", 0, 0, (142, 178, 86), (62, 92, 38), "moss", accent=(212, 232, 118))
    atlas.paint_tile("peat_dark", 1, 0, (98, 114, 62), (42, 54, 28), "scales")
    atlas.paint_tile("belly_olive", 2, 0, (206, 218, 148), (134, 152, 86), "scales")
    atlas.paint_tile("lantern_glow", 3, 0, (236, 252, 134), (156, 212, 54), "glow")
    atlas.paint_tile("bog_fin", 4, 0, (194, 224, 96), (92, 132, 42), "gradient_v")
    atlas.paint_tile("twig_horn", 5, 0, (124, 96, 62), (56, 42, 24), "bark")
    atlas.paint_tile("claw_bog", 6, 0, (74, 68, 48), (32, 28, 20), "metal")
    paint_round_eye(atlas, "eye_marsh", 7, 0, (254, 236, 108), (196, 132, 18), rim=(28, 36, 18))
    atlas.save(ASSETS / "textures" / "entity" / "mireling.png")

    mire_body = {
        "north": "willow_moss",
        "east": "willow_moss",
        "south": "willow_moss",
        "west": "willow_moss",
        "up": "peat_dark",
        "down": "belly_olive",
    }

    def make_leg(name: str, x_pos: float, z_pos: float, sign: int) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -2.5, z_pos),
            (x_pos + 1.8, 1.1, z_pos + 1.6),
            atlas,
            "willow_moss",
            pivot=(x_pos + 0.9, 0.85, z_pos + 0.8),
            rot=(sign * 10.0, 0.0, 0.0),
            children=[
                make_box(f"{name}_WebFoot", (-0.9, -0.15, 0.05), (1.7, 0.65, 1.55), atlas, "claw_bog"),
            ],
        )

    head = make_box(
        "Head",
        (-3.6, 1.3, 0.7),
        (1.0, 4.6, 4.3),
        atlas,
        {"north": "willow_moss", "east": "peat_dark", "south": "willow_moss", "west": "willow_moss", "up": "peat_dark", "down": "lantern_glow"},
        pivot=(0.6, 2.3, 2.5),
        rot=(0.0, 0.0, 6.0),
        children=[
            make_box("Snout", (-1.9, 0.4, 0.7), (0.6, 2.25, 2.9), atlas, "willow_moss"),
            make_box("ThroatPouch", (-1.1, -0.75, 0.85), (1.6, 0.55, 2.75), atlas, "lantern_glow", glow=220),
            make_box("EyeL", (0.15, 1.5, 3.35), (1.75, 2.95, 3.88), atlas, "eye_marsh", glow=235),
            make_box("EyeR", (0.15, 1.5, -0.28), (1.75, 2.95, 0.25), atlas, "eye_marsh", glow=235),
            make_box("AntlerL", (2.2, 3.0, 2.5), (3.4, 5.2, 3.3), atlas, "twig_horn", pivot=(2.7, 3.2, 2.9), rot=(18.0, 0.0, 26.0)),
            make_box("AntlerR", (2.2, 3.0, 0.3), (3.4, 5.2, 1.1), atlas, "twig_horn", pivot=(2.7, 3.2, 0.7), rot=(-18.0, 0.0, 26.0)),
            make_box("FrillL", (2.4, 0.5, 3.4), (4.5, 2.3, 4.4), atlas, "bog_fin", rot=(18.0, -16.0, 0.0), glow=175),
            make_box("FrillR", (2.4, 0.5, -0.8), (4.5, 2.3, 0.2), atlas, "bog_fin", rot=(-18.0, 16.0, 0.0), glow=175),
        ],
    )

    tail = make_box(
        "Tail1",
        (8.6, 0.55, 1.1),
        (14.2, 2.8, 3.9),
        atlas,
        mire_body,
        pivot=(9.0, 1.65, 2.5),
        rot=(0.0, 0.0, -4.0),
        children=[
            make_box("TailCrest1", (1.2, 2.1, 1.05), (4.8, 3.5, 1.75), atlas, "bog_fin", glow=175),
            make_box(
                "Tail2",
                (5.2, 0.2, 0.5),
                (11.0, 1.75, 2.3),
                atlas,
                "peat_dark",
                pivot=(5.4, 0.95, 1.4),
                children=[
                    make_box("TailTipGlow", (4.4, 0.1, 0.35), (7.2, 1.45, 1.45), atlas, "lantern_glow", glow=205),
                ],
            ),
        ],
    )

    body = make_box(
        "Body",
        (-4.5, 2.5, -2.5),
        (4.7, 6.0, 2.5),
        atlas,
        mire_body,
        pivot=(0.1, 4.25, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "4.6", "posY": "1.75", "posZ": "2.5", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("CrestFin1", (1.4, 3.2, 2.15), (4.8, 5.7, 2.85), atlas, "bog_fin", rot=(0.0, 0.0, 14.0), glow=190),
            make_box("CrestFin2", (4.8, 3.1, 2.15), (8.2, 5.3, 2.85), atlas, "lantern_glow", rot=(0.0, 0.0, 18.0), glow=200),
            make_leg("LegFL", 1.2, 3.9, +1),
            make_leg("LegFR", 1.2, -0.5, -1),
            make_leg("LegBL", 6.2, 3.8, +1),
            make_leg("LegBR", 6.2, -0.4, -1),
            head,
            tail,
        ],
    )

    animations = [
        make_anim("idle", 38, [
            (0,  {"Body": kf(oy=0.0),  "Head": kf(rz=2.0),  "Tail1": kf(ry=8.0),  "Tail2": kf(ry=-7.0)}),
            (10, {"Body": kf(oy=0.18), "Head": kf(rz=-3.0), "Tail1": kf(ry=-8.0), "Tail2": kf(ry=8.0)}),
            (19, {"Body": kf(oy=0.0),  "Head": kf(rz=1.5),  "Tail1": kf(ry=7.0),  "Tail2": kf(ry=-6.0)}),
            (29, {"Body": kf(oy=-0.1), "Head": kf(rz=-2.0), "Tail1": kf(ry=-7.0), "Tail2": kf(ry=7.0)}),
        ]),
        make_anim("walk", 22, [
            (0,  {"Body": kf(oy=0.0),  "LegFL": kf(rz=26.0),  "LegBR": kf(rz=24.0),  "LegFR": kf(rz=-24.0), "LegBL": kf(rz=-22.0), "Tail1": kf(ry=14.0),  "Tail2": kf(ry=-12.0)}),
            (6,  {"Body": kf(oy=0.3),  "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=5.0)}),
            (11, {"Body": kf(oy=0.0),  "LegFL": kf(rz=-24.0), "LegBR": kf(rz=-22.0), "LegFR": kf(rz=26.0),  "LegBL": kf(rz=24.0),  "Tail1": kf(ry=-14.0), "Tail2": kf(ry=12.0)}),
            (17, {"Body": kf(oy=0.3),  "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=-5.0)}),
        ]),
        make_anim("run", 14, [
            (0,  {"Body": kf(oy=0.0, rz=-6.0), "LegFL": kf(rz=38.0),  "LegFR": kf(rz=32.0),  "LegBL": kf(rz=-36.0), "LegBR": kf(rz=-30.0), "Tail1": kf(ry=16.0)}),
            (4,  {"Body": kf(oy=0.65, rz=4.0), "LegFL": kf(rz=-16.0), "LegFR": kf(rz=-14.0), "LegBL": kf(rz=18.0),  "LegBR": kf(rz=16.0),  "Tail1": kf(ry=-16.0)}),
            (7,  {"Body": kf(oy=0.1, rz=6.0),  "LegFL": kf(rz=-34.0), "LegFR": kf(rz=-30.0), "LegBL": kf(rz=34.0),  "LegBR": kf(rz=30.0),  "Tail1": kf(ry=-14.0)}),
            (11, {"Body": kf(oy=0.45, rz=-4.0),"LegFL": kf(rz=16.0),  "LegFR": kf(rz=14.0),  "LegBL": kf(rz=-16.0), "LegBR": kf(rz=-14.0), "Tail1": kf(ry=14.0)}),
        ]),
        make_anim("sit", 24, [
            (0,  {"Body": kf(oy=-1.4, rz=-6.0), "Head": kf(rz=8.0), "Tail1": kf(ry=26.0), "Tail2": kf(ry=30.0), "LegFL": kf(rz=22.0), "LegFR": kf(rz=22.0), "LegBL": kf(rz=-34.0), "LegBR": kf(rz=-34.0)}),
            (12, {"Body": kf(oy=-1.3, rz=-7.0), "Head": kf(rz=9.0), "Tail1": kf(ry=22.0), "Tail2": kf(ry=26.0), "LegFL": kf(rz=22.0), "LegFR": kf(rz=22.0), "LegBL": kf(rz=-34.0), "LegBR": kf(rz=-34.0)}),
        ]),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=0.8, rz=-14.0), "Head": kf(rz=-12.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-2.2, rx=92.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "mireling", [body], animations)
    out = ASSETS / "shapes" / "entity" / "mireling.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 29. BOGSTALKER (Stage II / Indeterminate Elder Heavy Fen Basilisk Mount)
# ---------------------------------------------------------------------------

def build_bogstalker() -> dict[str, Any]:
    atlas = Atlas128("bogstalker_v1")
    atlas.paint_tile("peat_bark", 0, 0, (112, 98, 66), (48, 42, 28), "bark", accent=(148, 178, 86))
    atlas.paint_tile("moss_ridge", 1, 0, (124, 152, 74), (52, 74, 34), "moss", accent=(218, 236, 114))
    atlas.paint_tile("belly_mud", 2, 0, (162, 152, 114), (86, 80, 56), "scales")
    atlas.paint_tile("reed_antler", 3, 0, (132, 102, 64), (56, 40, 22), "bark")
    atlas.paint_tile("lantern_sac", 4, 0, (242, 252, 128), (154, 214, 48), "glow")
    atlas.paint_tile("eye_marsh", 5, 0, (254, 226, 94), (192, 114, 14), "eye_dragon")
    atlas.paint_tile("claw_bog", 6, 0, (66, 62, 48), (24, 22, 18), "metal")
    atlas.paint_tile("saddle_leather", 7, 0, (118, 76, 44), (58, 36, 20), "leather")
    atlas.paint_tile("brass_trim", 0, 1, (206, 172, 82), (108, 78, 28), "metal")
    atlas.save(ASSETS / "textures" / "entity" / "bogstalker.png")

    bog_body = {
        "north": "peat_bark",
        "east": "peat_bark",
        "south": "peat_bark",
        "west": "peat_bark",
        "up": "moss_ridge",
        "down": "belly_mud",
    }

    def make_swamp_leg(name: str, x_pos: float, z_pos: float, sign: int) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -6.2, z_pos),
            (x_pos + 4.2, 2.0, z_pos + 3.6),
            atlas,
            "peat_bark",
            pivot=(x_pos + 2.1, 1.3, z_pos + 1.8),
            rot=(sign * 8.0, 0.0, 0.0),
            children=[
                make_box(f"{name}_MossPlate", (-0.2, 2.0, -0.2), (4.4, 4.8, 3.8), atlas, "moss_ridge"),
                make_box(f"{name}_WebClaw", (-2.2, -0.2, -0.2), (3.8, 1.3, 3.8), atlas, "claw_bog"),
            ],
        )

    def make_reed_antler(side: str, sign: int) -> dict[str, Any]:
        z_base = 4.6 if sign > 0 else 0.4
        return make_box(
            f"Antler{side}",
            (3.2, 4.4, z_base),
            (4.8, 10.6, z_base + 1.4),
            atlas,
            "reed_antler",
            pivot=(4.0, 4.6, z_base + 0.7),
            rot=(sign * 22.0, 0.0, 38.0),
            children=[
                make_box(
                    f"Antler{side}_Fork",
                    (-1.0, 2.4, 0.2),
                    (0.4, 6.2, 1.2),
                    atlas,
                    "reed_antler",
                    pivot=(-0.2, 2.6, 0.7),
                    rot=(sign * 10.0, 0.0, -28.0),
                ),
                make_box(
                    f"Antler{side}_Tip",
                    (0.6, 3.8, 0.2),
                    (1.8, 7.6, 1.2),
                    atlas,
                    "reed_antler",
                    pivot=(1.0, 4.0, 0.7),
                    rot=(sign * 14.0, 0.0, 16.0),
                ),
            ],
        )

    head = make_box(
        "Head",
        (-6.2, 1.6, -0.5),
        (1.6, 6.8, 5.9),
        atlas,
        {"north": "peat_bark", "east": "peat_bark", "south": "peat_bark", "west": "peat_bark", "up": "moss_ridge", "down": "belly_mud"},
        pivot=(1.0, 3.6, 2.7),
        rot=(0.0, 0.0, 12.0),
        children=[
            make_box("Snout", (-4.8, 1.0, 0.8), (0.8, 4.0, 5.6), atlas, "peat_bark"),
            make_box("SnoutRidge", (-3.8, 3.8, 2.2), (1.0, 5.2, 4.2), atlas, "moss_ridge"),
            make_box("Jaw", (-4.4, -0.4, 1.0), (1.0, 1.2, 5.4), atlas, "belly_mud"),
            make_box("EyeL", (0.2, 2.6, 5.95), (2.2, 3.9, 6.55), atlas, "eye_marsh", glow=235),
            make_box("EyeR", (0.2, 2.6, -0.15), (2.2, 3.9, 0.45), atlas, "eye_marsh", glow=235),
            make_box("BrowSpikeL", (2.6, 1.4, 5.9), (6.2, 2.8, 7.2), atlas, "reed_antler", rot=(16.0, -14.0, 12.0)),
            make_box("BrowSpikeR", (2.6, 1.4, -0.8), (6.2, 2.8, 0.5), atlas, "reed_antler", rot=(-16.0, 14.0, 12.0)),
            make_reed_antler("L", +1),
            make_reed_antler("R", -1),
        ],
    )

    neck = make_box(
        "Neck",
        (-5.2, 1.8, 2.3),
        (2.4, 8.0, 7.7),
        atlas,
        bog_body,
        pivot=(1.8, 4.4, 5.0),
        rot=(0.0, 0.0, -14.0),
        children=[
            # Iconic glowing willow-green marsh-lantern throat sacs!
            make_box("ThroatLantern", (-1.4, -2.0, 0.8), (4.6, 1.6, 4.6), atlas, "lantern_sac", glow=240),
            make_box("ThroatLanternL", (0.8, -1.2, 4.2), (4.6, 1.8, 6.0), atlas, "lantern_sac", glow=230),
            make_box("ThroatLanternR", (0.8, -1.2, -0.6), (4.6, 1.8, 1.2), atlas, "lantern_sac", glow=230),
            head,
        ],
    )

    tail = make_box(
        "Tail1",
        (15.4, 1.4, 2.0),
        (24.4, 6.4, 8.0),
        atlas,
        bog_body,
        pivot=(15.8, 3.9, 5.0),
        rot=(0.0, 0.0, -8.0),
        children=[
            make_box("TailRidge1", (1.8, 4.6, 2.2), (6.4, 6.8, 3.8), atlas, "moss_ridge", rot=(0.0, 0.0, 14.0)),
            make_box(
                "Tail2",
                (8.4, 0.35, 0.85),
                (16.8, 4.1, 5.15),
                atlas,
                bog_body,
                pivot=(8.6, 2.2, 3.0),
                rot=(0.0, 0.0, -6.0),
                children=[
                    make_box("TailRidge2", (1.8, 3.4, 1.5), (6.0, 5.2, 2.8), atlas, "moss_ridge", rot=(0.0, 0.0, 16.0)),
                    make_box(
                        "Tail3",
                        (7.8, 0.25, 0.65),
                        (15.6, 2.9, 3.65),
                        atlas,
                        "peat_bark",
                        pivot=(8.0, 1.55, 2.15),
                        rot=(0.0, 0.0, -4.0),
                        children=[
                            make_box("TailTip", (6.8, -0.1, 0.4), (11.6, 2.2, 2.6), atlas, "moss_ridge", rot=(0.0, 0.0, 10.0)),
                            make_box("TailGlowBud", (5.4, 1.9, 0.9), (9.2, 3.9, 2.1), atlas, "lantern_sac", rot=(0.0, 0.0, 22.0), glow=215),
                        ],
                    ),
                ],
            ),
        ],
    )

    # Saddle spans x=5.0..13.4 on Body -> dorsal BackCrest1 (0.8..4.4) & BackCrest2 (13.8..16.2) strictly clear!
    saddle = make_box(
        "Saddle",
        (5.0, 8.6, 0.6),
        (13.4, 10.2, 9.4),
        atlas,
        "saddle_leather",
        attachmentpoints=[
            {"code": "Rider", "posX": "4.2", "posY": "1.9", "posZ": "4.4", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("SaddlePommel", (0.2, 1.2, 1.5), (2.2, 3.4, 7.3), atlas, "saddle_leather", rot=(0.0, 0.0, -14.0)),
            make_box("SaddleCantle", (6.2, 1.2, 1.2), (8.2, 3.6, 7.6), atlas, "saddle_leather", rot=(0.0, 0.0, 16.0)),
            make_box("SaddleBuckleL", (3.6, -3.2, 8.7), (4.8, -1.5, 9.2), atlas, "brass_trim"),
            make_box("SaddleBuckleR", (3.6, -3.2, -0.4), (4.8, -1.5, 0.1), atlas, "brass_trim"),
        ],
    )

    body = make_box(
        "Body",
        (-8.2, 6.2, -5.0),
        (8.4, 14.4, 5.0),
        atlas,
        bog_body,
        pivot=(0.1, 10.3, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "8.3", "posY": "4.1", "posZ": "5.0", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("BackCrest1", (0.8, 7.8, 3.8), (4.4, 10.8, 6.2), atlas, "moss_ridge", rot=(0.0, 0.0, 18.0)),
            make_box("BackCrest2", (13.8, 7.6, 3.9), (16.2, 10.2, 6.1), atlas, "moss_ridge", rot=(0.0, 0.0, 22.0)),
            make_box("GirthStrap", (5.6, -0.35, -0.35), (7.6, 8.4, 10.35), atlas, "saddle_leather"),
            make_swamp_leg("LegFL", 1.4, 7.6, +1),
            make_swamp_leg("LegFR", 1.4, -1.2, -1),
            make_swamp_leg("LegBL", 10.8, 7.4, +1),
            make_swamp_leg("LegBR", 10.8, -1.0, -1),
            saddle,
            neck,
            tail,
        ],
    )

    animations = [
        make_anim("idle", 48, [
            (0,  {"Body": kf(oy=0.0),  "Neck": kf(rz=2.0),  "Tail1": kf(ry=5.0),  "Tail2": kf(ry=-5.0)}),
            (12, {"Body": kf(oy=0.25), "Neck": kf(rz=-3.0), "Tail1": kf(ry=-5.0), "Tail2": kf(ry=5.0)}),
            (24, {"Body": kf(oy=0.0),  "Neck": kf(rz=1.5),  "Tail1": kf(ry=5.0),  "Tail2": kf(ry=-5.0)}),
            (36, {"Body": kf(oy=-0.15),"Neck": kf(rz=-2.0), "Tail1": kf(ry=-5.0), "Tail2": kf(ry=5.0)}),
        ]),
        make_anim("walk", 28, [
            (0,  {"Body": kf(oy=0.0),  "LegFL": kf(rz=22.0),  "LegBR": kf(rz=20.0),  "LegFR": kf(rz=-20.0), "LegBL": kf(rz=-18.0), "Tail1": kf(ry=10.0),  "Tail2": kf(ry=-10.0), "Tail3": kf(ry=8.0)}),
            (7,  {"Body": kf(oy=0.32), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=4.0),   "Tail3": kf(ry=-4.0)}),
            (14, {"Body": kf(oy=0.0),  "LegFL": kf(rz=-20.0), "LegBR": kf(rz=-18.0), "LegFR": kf(rz=22.0),  "LegBL": kf(rz=20.0),  "Tail1": kf(ry=-10.0), "Tail2": kf(ry=10.0),  "Tail3": kf(ry=-8.0)}),
            (21, {"Body": kf(oy=0.32), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=-4.0),  "Tail3": kf(ry=4.0)}),
        ]),
        make_anim("run", 20, [
            (0,  {"Body": kf(oy=0.0, rz=-5.0), "LegFL": kf(rz=32.0),  "LegFR": kf(rz=28.0),  "LegBL": kf(rz=-30.0), "LegBR": kf(rz=-26.0), "Tail1": kf(ry=14.0), "Tail2": kf(ry=-12.0)}),
            (5,  {"Body": kf(oy=0.65, rz=4.0), "LegFL": kf(rz=-14.0), "LegFR": kf(rz=-12.0), "LegBL": kf(rz=16.0),  "LegBR": kf(rz=14.0),  "Tail1": kf(ry=-14.0),"Tail2": kf(ry=12.0)}),
            (10, {"Body": kf(oy=0.1, rz=6.0),  "LegFL": kf(rz=-30.0), "LegFR": kf(rz=-26.0), "LegBL": kf(rz=30.0),  "LegBR": kf(rz=26.0),  "Tail1": kf(ry=-12.0),"Tail2": kf(ry=10.0)}),
            (15, {"Body": kf(oy=0.5, rz=-3.0), "LegFL": kf(rz=14.0),  "LegFR": kf(rz=12.0),  "LegBL": kf(rz=-14.0), "LegBR": kf(rz=-12.0), "Tail1": kf(ry=12.0), "Tail2": kf(ry=-10.0)}),
        ]),
        make_anim("sit", 24, [
            (0,  {"Body": kf(oy=-3.8, rz=6.0), "Neck": kf(rz=-12.0), "Head": kf(rz=10.0), "Tail1": kf(ry=22.0), "Tail2": kf(ry=26.0), "Tail3": kf(ry=22.0), "LegFL": kf(rz=-28.0), "LegFR": kf(rz=-28.0), "LegBL": kf(rz=26.0), "LegBR": kf(rz=26.0)}),
            (12, {"Body": kf(oy=-4.0, rz=7.0), "Neck": kf(rz=-13.0), "Head": kf(rz=11.0), "Tail1": kf(ry=24.0), "Tail2": kf(ry=28.0), "Tail3": kf(ry=24.0), "LegFL": kf(rz=-28.0), "LegFR": kf(rz=-28.0), "LegBL": kf(rz=26.0), "LegBR": kf(rz=26.0)}),
        ]),
        make_anim("attack", 16, [
            (0,  {"Body": kf(), "Neck": kf(), "Head": kf(), "Tail1": kf()}),
            (5,  {"Body": kf(oy=0.8, rz=12.0), "Neck": kf(rz=-16.0), "Head": kf(rz=-14.0), "Tail1": kf(ry=-34.0)}),
            (10, {"Body": kf(oy=-0.3, rz=-10.0), "Neck": kf(rz=18.0), "Head": kf(rz=16.0), "Tail1": kf(ry=40.0)}),
            (15, {"Body": kf(), "Neck": kf(), "Head": kf(), "Tail1": kf()}),
        ], on_end="EaseOut"),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=0.9, rz=-12.0), "Head": kf(rz=-14.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-4.6, rx=92.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "bogstalker", [body], animations)
    out = ASSETS / "shapes" / "entity" / "bogstalker.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


def build_all() -> dict[str, int]:
    builders = [
        ("tidenewt", build_tidenewt),
        ("tempestleviathan", build_tempestleviathan),
        ("mireling", build_mireling),
        ("bogstalker", build_bogstalker),
    ]
    counts: dict[str, int] = {}
    for name, fn in builders:
        doc = fn()
        counts[name] = count_elements(doc["elements"])
        print(f"BUILT {name}: {counts[name]} cuboids, {len(doc['animations'])} animations")
    return counts


if __name__ == "__main__":
    build_all()
