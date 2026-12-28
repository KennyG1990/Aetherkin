#!/usr/bin/env python3
"""Wave 4 Gold-Standard Creature Builders (Climate-Shaping Frost & Desert Dragon Families):
  22. frostling     - Stage I frost-maned glacier drakeling (Boreal Draconidae — Blizzard-Maker)
  23. borealdragon  - Stage II/Elder 4-legged winged Frost Dragon sky-mount (Boreal Draconidae)
  24. duneskink     - Stage I copper heat-finned desert drakeling (Sirocco Draconidae — Sandstorm-Maker)
  25. siroccodrake  - Stage II/Elder high-aspect sun-sail Desert Dragon sky-mount (Sirocco Draconidae)

Run directly (`python tools/creatures_wave4.py`) to generate all 4 native VS 1.22.8
JSON shapes and painterly 128x128 RGBA texture atlases.
"""
from __future__ import annotations

import json
import math
from typing import Any

from shape_kit import ASSETS, Atlas128, count_elements, kf, make_anim, make_box, make_shape_doc


def paint_round_frost_eye(
    atlas: Atlas128,
    name: str,
    col: int,
    row: int,
    iris_light: tuple[int, int, int],
    iris_dark: tuple[int, int, int],
) -> None:
    """Expressive luminous round juvenile dragon eye with dark rim & bright specular catchlight."""
    x0, y0 = col * 16, row * 16
    for dy in range(16):
        for dx in range(16):
            r = math.hypot((dx - 7.5) / 6.8, (dy - 7.5) / 6.8)
            if r > 1.02 or dx in (0, 15) or dy in (0, 15):
                atlas.px[x0 + dx, y0 + dy] = (20, 28, 40, 255)
            elif r < 0.36:
                atlas.px[x0 + dx, y0 + dy] = (14, 22, 34, 255)
            else:
                t = max(0.0, min(1.0, (r - 0.36) / 0.64))
                atlas.px[x0 + dx, y0 + dy] = (
                    int(iris_light[0] * (1 - t) + iris_dark[0] * t),
                    int(iris_light[1] * (1 - t) + iris_dark[1] * t),
                    int(iris_light[2] * (1 - t) + iris_dark[2] * t),
                    255,
                )
    for px_i, py_i in ((5, 5), (6, 5), (5, 6), (10, 10)):
        atlas.px[x0 + px_i, y0 + py_i] = (250, 254, 255, 255)
    atlas.tiles[name] = (x0 + 1, y0 + 1, x0 + 15, y0 + 15)


# ---------------------------------------------------------------------------
# 22. FROSTLING (Stage I Frost-Maned Glacier Drakeling)
# ---------------------------------------------------------------------------

def build_frostling() -> dict[str, Any]:
    atlas = Atlas128("frostling_v1")
    atlas.paint_tile("ice_scale", 0, 0, (196, 224, 240), (112, 152, 184), "scales", accent=(238, 250, 255))
    atlas.paint_tile("ice_deep", 1, 0, (144, 182, 210), (74, 112, 146), "scales")
    atlas.paint_tile("snow_mane", 2, 0, (248, 250, 254), (204, 218, 232), "fur")
    atlas.paint_tile("belly_cream", 3, 0, (238, 244, 248), (186, 206, 222), "scales")
    atlas.paint_tile("frost_crystal", 4, 0, (206, 250, 255), (86, 202, 242), "crystal")
    atlas.paint_tile("frost_glow", 5, 0, (226, 252, 255), (102, 226, 254), "glow")
    atlas.paint_tile("claw_slate", 6, 0, (78, 92, 112), (32, 40, 54), "metal")
    paint_round_frost_eye(atlas, "eye_frost", 7, 0, (186, 248, 255), (36, 162, 230))
    atlas.save(ASSETS / "textures" / "entity" / "frostling.png")

    drake_body = {
        "north": "ice_scale",
        "east": "ice_scale",
        "south": "ice_scale",
        "west": "snow_mane",
        "up": "ice_deep",
        "down": "belly_cream",
    }

    def make_leg(name: str, x_pos: float, z_pos: float) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -3.0, z_pos),
            (x_pos + 2.0, 1.2, z_pos + 1.8),
            atlas,
            "ice_scale",
            pivot=(x_pos + 1.0, 0.9, z_pos + 0.9),
            children=[
                make_box(f"{name}_Paw", (-0.75, -0.15, 0.15), (1.85, 0.85, 1.65), atlas, "claw_slate"),
            ],
        )

    def make_wing_bud(side: str, sign: int) -> dict[str, Any]:
        # Body Z spans [-2.8, +2.8] -> width 5.6
        if sign > 0:
            z0, z1, p1 = 5.4, 8.8, 5.5
            t0, t1 = 1.4, 3.2
        else:
            z0, z1, p1 = -3.2, 0.2, 0.1
            t0, t1 = 0.2, 2.0
        return make_box(
            f"Wing{side}_Inner",
            (2.2, 3.2, z0),
            (5.8, 4.4, z1),
            atlas,
            "ice_deep",
            pivot=(2.8, 3.8, p1),
            rot=(-sign * 34.0, sign * 24.0, 16.0),
            children=[
                make_box(f"Wing{side}_BudMembrane", (1.6, -1.2, t0), (5.2, 0.6, t1), atlas, "frost_crystal", glow=175),
            ],
        )

    head = make_box(
        "Head",
        (-3.6, 2.2, 0.7),
        (1.4, 6.2, 4.9),
        atlas,
        {"north": "ice_scale", "east": "ice_deep", "south": "ice_scale", "west": "ice_scale", "up": "ice_deep", "down": "belly_cream"},
        pivot=(0.8, 3.0, 2.8),
        rot=(0.0, 0.0, 8.0),
        children=[
            make_box("Snout", (-2.1, 0.4, 0.85), (0.6, 2.5, 3.35), atlas, "ice_scale"),
            make_box("Jaw", (-1.8, -0.25, 1.05), (0.8, 0.65, 3.15), atlas, "belly_cream"),
            make_box("EyeL", (0.15, 1.7, 3.85), (1.75, 3.15, 4.4), atlas, "eye_frost", glow=235),
            make_box("EyeR", (0.15, 1.7, -0.2), (1.75, 3.15, 0.35), atlas, "eye_frost", glow=235),
            make_box("AntlerL", (2.2, 3.6, 2.95), (3.4, 6.2, 3.95), atlas, "frost_glow", pivot=(2.8, 3.8, 3.45), rot=(22.0, 0.0, 28.0), glow=215),
            make_box("AntlerR", (2.2, 3.6, 0.25), (3.4, 6.2, 1.25), atlas, "frost_glow", pivot=(2.8, 3.8, 0.75), rot=(-22.0, 0.0, 28.0), glow=215),
            make_box("HeadCrest", (1.8, 3.7, 1.65), (4.2, 5.2, 2.55), atlas, "snow_mane", rot=(0.0, 0.0, 18.0)),
        ],
    )

    tail = make_box(
        "Tail1",
        (8.0, 0.9, 1.3),
        (13.2, 3.5, 4.3),
        atlas,
        drake_body,
        pivot=(8.4, 2.2, 2.8),
        rot=(0.0, 0.0, 6.0),
        children=[
            make_box("TailSpire1", (1.6, 2.3, 1.0), (3.8, 3.9, 2.0), atlas, "frost_crystal", rot=(0.0, 0.0, 24.0), glow=200),
            make_box(
                "Tail2",
                (4.8, 0.25, 0.55),
                (9.6, 2.15, 2.45),
                atlas,
                "ice_deep",
                pivot=(5.0, 1.2, 1.5),
                rot=(0.0, 0.0, 14.0),
                children=[
                    make_box("TailTipFrost", (4.0, 0.1, 0.25), (6.6, 1.8, 1.65), atlas, "frost_glow", rot=(0.0, 0.0, 22.0), glow=220),
                ],
            ),
        ],
    )

    body = make_box(
        "Body",
        (-4.2, 3.1, -2.8),
        (4.4, 7.6, 2.8),
        atlas,
        drake_body,
        pivot=(0.1, 5.35, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "4.3", "posY": "2.25", "posZ": "2.8", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            # Fluffy snowy neck ruff/mane framing its adorable head!
            make_box("SnowManeRuff", (-0.9, 0.4, -0.45), (2.8, 4.8, 6.05), atlas, "snow_mane"),
            make_box("BackRidge1", (3.2, 4.2, 2.2), (6.2, 5.8, 3.4), atlas, "frost_crystal", rot=(0.0, 0.0, 24.0), glow=200),
            make_leg("LegFL", 1.1, 4.4),
            make_leg("LegFR", 1.1, -0.6),
            make_leg("LegBL", 5.6, 4.3),
            make_leg("LegBR", 5.6, -0.5),
            make_wing_bud("L", +1),
            make_wing_bud("R", -1),
            head,
            tail,
        ],
    )

    animations = [
        make_anim("idle", 40, [
            (0,  {"Body": kf(oy=0.0),  "Head": kf(rz=2.0),  "Tail1": kf(ry=6.0),  "WingL_Inner": kf(rx=-4.0), "WingR_Inner": kf(rx=4.0)}),
            (10, {"Body": kf(oy=0.22), "Head": kf(rz=-3.0), "Tail1": kf(ry=-6.0), "WingL_Inner": kf(rx=5.0),  "WingR_Inner": kf(rx=-5.0)}),
            (20, {"Body": kf(oy=0.0),  "Head": kf(rz=1.5),  "Tail1": kf(ry=5.0),  "WingL_Inner": kf(rx=-3.0), "WingR_Inner": kf(rx=3.0)}),
            (30, {"Body": kf(oy=-0.1), "Head": kf(rz=-2.0), "Tail1": kf(ry=-5.0), "WingL_Inner": kf(rx=4.0),  "WingR_Inner": kf(rx=-4.0)}),
        ]),
        make_anim("walk", 24, [
            (0,  {"Body": kf(oy=0.0),  "LegFL": kf(rz=26.0),  "LegBR": kf(rz=24.0),  "LegFR": kf(rz=-24.0), "LegBL": kf(rz=-22.0), "Tail1": kf(ry=12.0),  "Tail2": kf(ry=-10.0)}),
            (6,  {"Body": kf(oy=0.35), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=5.0)}),
            (12, {"Body": kf(oy=0.0),  "LegFL": kf(rz=-24.0), "LegBR": kf(rz=-22.0), "LegFR": kf(rz=26.0),  "LegBL": kf(rz=24.0),  "Tail1": kf(ry=-12.0), "Tail2": kf(ry=10.0)}),
            (18, {"Body": kf(oy=0.35), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=-5.0)}),
        ]),
        make_anim("run", 16, [
            (0,  {"Body": kf(oy=0.0, rz=-7.0), "LegFL": kf(rz=38.0),  "LegFR": kf(rz=32.0),  "LegBL": kf(rz=-36.0), "LegBR": kf(rz=-30.0), "WingL_Inner": kf(rx=-16.0), "WingR_Inner": kf(rx=16.0)}),
            (4,  {"Body": kf(oy=0.75, rz=5.0), "LegFL": kf(rz=-16.0), "LegFR": kf(rz=-14.0), "LegBL": kf(rz=18.0),  "LegBR": kf(rz=16.0),  "WingL_Inner": kf(rx=14.0),  "WingR_Inner": kf(rx=-14.0)}),
            (8,  {"Body": kf(oy=0.1, rz=7.0),  "LegFL": kf(rz=-34.0), "LegFR": kf(rz=-30.0), "LegBL": kf(rz=34.0),  "LegBR": kf(rz=30.0),  "WingL_Inner": kf(rx=-12.0), "WingR_Inner": kf(rx=12.0)}),
            (12, {"Body": kf(oy=0.5, rz=-4.0), "LegFL": kf(rz=16.0),  "LegFR": kf(rz=14.0),  "LegBL": kf(rz=-16.0), "LegBR": kf(rz=-14.0), "WingL_Inner": kf(rx=10.0),  "WingR_Inner": kf(rx=-10.0)}),
        ]),
        make_anim("sit", 24, [
            (0,  {"Body": kf(oy=-1.9, rz=-14.0), "Head": kf(rz=10.0), "Tail1": kf(ry=24.0, rz=-10.0), "Tail2": kf(ry=28.0), "LegFL": kf(rz=26.0), "LegFR": kf(rz=26.0), "LegBL": kf(rz=-42.0), "LegBR": kf(rz=-42.0)}),
            (12, {"Body": kf(oy=-1.8, rz=-15.0), "Head": kf(rz=12.0), "Tail1": kf(ry=20.0, rz=-10.0), "Tail2": kf(ry=24.0), "LegFL": kf(rz=26.0), "LegFR": kf(rz=26.0), "LegBL": kf(rz=-42.0), "LegBR": kf(rz=-42.0)}),
        ]),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=0.8, rz=-15.0), "Head": kf(rz=-12.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-2.6, rx=92.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "frostling", [body], animations)
    out = ASSETS / "shapes" / "entity" / "frostling.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 23. BOREAL DRAGON (Stage II / Indeterminate Elder 4-Legged Frost Dragon)
# ---------------------------------------------------------------------------

def build_borealdragon() -> dict[str, Any]:
    atlas = Atlas128("borealdragon_v1")
    atlas.paint_tile("glacier_scale", 0, 0, (194, 218, 236), (96, 132, 166), "scales", accent=(238, 250, 255))
    atlas.paint_tile("glacier_deep", 1, 0, (124, 158, 188), (52, 82, 114), "scales")
    atlas.paint_tile("belly_ivory", 2, 0, (242, 246, 250), (186, 204, 222), "scales")
    atlas.paint_tile("wing_ice", 3, 0, (218, 240, 252), (126, 174, 212), "gradient_v")
    atlas.paint_tile("frost_crystal", 4, 0, (206, 250, 255), (78, 198, 240), "crystal")
    atlas.paint_tile("frost_glow", 5, 0, (230, 254, 255), (108, 230, 255), "glow")
    atlas.paint_tile("eye_ice", 6, 0, (206, 252, 255), (38, 174, 236), "eye_dragon")
    atlas.paint_tile("claw_obsidian", 7, 0, (74, 88, 108), (26, 34, 48), "metal")
    atlas.paint_tile("saddle_leather", 0, 1, (126, 84, 58), (62, 38, 24), "leather")
    atlas.paint_tile("fur_trim", 1, 1, (246, 248, 252), (192, 206, 222), "fur")
    atlas.save(ASSETS / "textures" / "entity" / "borealdragon.png")

    dragon_body = {
        "north": "glacier_scale",
        "east": "glacier_scale",
        "south": "glacier_scale",
        "west": "belly_ivory",
        "up": "glacier_deep",
        "down": "belly_ivory",
    }

    def make_frost_wing(side: str, sign: int) -> dict[str, Any]:
        # Body Z spans [-4.6, +4.6] -> width 9.2
        # Left (+1): attaches at z=9.0, extends +14.0 -> [9.0, 23.0]
        # Right (-1): attaches at z=0.2, extends -14.0 -> [-13.8, 0.2]
        if sign > 0:
            z0, z1, p1 = 9.0, 23.0, 9.2
            m0, m1, p2 = 13.4, 27.8, 13.8
            t0, t1, p3 = 13.8, 25.8, 14.2
            spur_z0, spur_z1 = 12.2, 14.4
            tip_q0, tip_q1 = 1.6, 11.8
        else:
            z0, z1, p1 = -13.8, 0.2, 0.0
            m0, m1, p2 = -14.0, 0.4, 0.2
            t0, t1, p3 = -11.6, 0.4, 0.2
            spur_z0, spur_z1 = -0.4, 1.8
            tip_q0, tip_q1 = 0.2, 10.4

        return make_box(
            f"Wing{side}_Inner",
            (1.6, 5.2, z0),
            (7.4, 7.2, z1),
            atlas,
            "glacier_deep",
            pivot=(3.2, 6.2, p1),
            rot=(-sign * 15.0, sign * 6.0, 0.0),
            children=[
                make_box(f"Wing{side}_Sail1", (3.6, -0.35, 0.6), (14.4, 0.75, 13.4), atlas, "wing_ice", glow=150),
                make_box(f"Wing{side}_IceEdge1", (12.8, -0.45, 1.0), (15.8, 0.55, 13.0), atlas, "frost_crystal", glow=190),
                make_box(
                    f"Wing{side}_Mid",
                    (0.2, 0.2, m0),
                    (5.6, 1.7, m1),
                    atlas,
                    "glacier_deep",
                    pivot=(2.0, 0.95, p2),
                    rot=(-sign * 10.0, sign * 10.0, 0.0),
                    children=[
                        make_box(f"Wing{side}_ThumbClaw", (-2.6, 0.35, spur_z0), (0.8, 1.55, spur_z1), atlas, "frost_glow", rot=(0.0, 0.0, -18.0), glow=215),
                        make_box(f"Wing{side}_Sail2", (3.0, -0.3, 0.6), (14.8, 0.7, 13.8), atlas, "wing_ice", glow=165),
                        make_box(f"Wing{side}_IceEdge2", (13.0, -0.4, 0.8), (16.4, 0.55, 13.6), atlas, "frost_crystal", glow=205),
                        make_box(
                            f"Wing{side}_Tip",
                            (0.4, 0.1, t0),
                            (5.0, 1.25, t1),
                            atlas,
                            "glacier_scale",
                            pivot=(1.8, 0.65, p3),
                            rot=(sign * 8.0, sign * 14.0, 0.0),
                            children=[
                                make_box(f"Wing{side}_TipSail", (2.6, -0.25, tip_q0), (12.6, 0.65, tip_q1), atlas, "frost_glow", glow=220),
                            ],
                        ),
                    ],
                ),
            ],
        )

    def make_frost_antler(side: str, sign: int) -> dict[str, Any]:
        # Head width in Z = 6.2
        z_base = 4.6 if sign > 0 else 0.2
        return make_box(
            f"Antler{side}",
            (3.4, 4.0, z_base),
            (5.0, 9.8, z_base + 1.4),
            atlas,
            "frost_crystal",
            pivot=(4.2, 4.2, z_base + 0.7),
            rot=(sign * 24.0, 0.0, 36.0),
            glow=220,
            children=[
                make_box(
                    f"Antler{side}_FrontTine",
                    (-1.0, 2.2, 0.2),
                    (0.4, 5.8, 1.2),
                    atlas,
                    "frost_glow",
                    pivot=(-0.2, 2.4, 0.7),
                    rot=(sign * 10.0, 0.0, -28.0),
                    glow=230,
                ),
                make_box(
                    f"Antler{side}_CrownTine",
                    (0.6, 3.4, 0.2),
                    (1.9, 7.6, 1.2),
                    atlas,
                    "frost_glow",
                    pivot=(1.0, 3.6, 0.7),
                    rot=(sign * 16.0, 0.0, 18.0),
                    glow=235,
                ),
            ],
        )

    head = make_box(
        "Head",
        (-5.8, 4.8, -0.6),
        (1.6, 9.8, 5.6),
        atlas,
        {"north": "glacier_scale", "east": "glacier_deep", "south": "glacier_scale", "west": "glacier_scale", "up": "glacier_deep", "down": "belly_ivory"},
        pivot=(1.0, 6.2, 2.5),
        rot=(0.0, 0.0, 24.0),
        children=[
            make_box("Snout", (-4.4, 1.0, 0.8), (0.8, 3.8, 5.4), atlas, "glacier_scale"),
            make_box("SnoutHorn", (-3.8, 3.4, 2.5), (-1.4, 5.0, 3.7), atlas, "frost_crystal", rot=(0.0, 0.0, 22.0), glow=210),
            make_box("Jaw", (-4.0, -0.35, 1.1), (1.0, 1.1, 5.1), atlas, "belly_ivory"),
            make_box("EyeL", (0.2, 2.4, 5.7), (2.2, 3.6, 6.35), atlas, "eye_ice", glow=240),
            make_box("EyeR", (0.2, 2.4, -0.15), (2.2, 3.6, 0.5), atlas, "eye_ice", glow=240),
            make_box("CheekSpireL", (2.8, 0.6, 5.8), (6.4, 2.2, 7.0), atlas, "frost_crystal", rot=(14.0, -14.0, 8.0), glow=195),
            make_box("CheekSpireR", (2.8, 0.6, -0.8), (6.4, 2.2, 0.4), atlas, "frost_crystal", rot=(-14.0, 14.0, 8.0), glow=195),
            make_frost_antler("L", +1),
            make_frost_antler("R", -1),
        ],
    )

    neck = make_box(
        "Neck",
        (-5.4, 3.0, 2.1),
        (2.4, 10.6, 7.1),
        atlas,
        dragon_body,
        pivot=(1.6, 4.4, 4.6),
        rot=(0.0, 0.0, -26.0),
        children=[
            make_box("NeckSpire1", (4.6, 2.2, 1.7), (7.8, 5.8, 3.3), atlas, "frost_crystal", rot=(0.0, 0.0, 22.0), glow=210),
            make_box("NeckSpire2", (4.8, 5.4, 1.8), (7.6, 8.4, 3.2), atlas, "frost_glow", rot=(0.0, 0.0, 26.0), glow=220),
            head,
        ],
    )

    # 4-segment sweeping frost-spined dragon tail
    tail4 = make_box(
        "Tail4",
        (6.6, 0.25, 0.45),
        (13.4, 2.45, 2.75),
        atlas,
        "glacier_deep",
        pivot=(6.8, 1.35, 1.6),
        children=[
            make_box("TailPlume", (6.0, -0.3, -0.2), (12.2, 2.4, 2.5), atlas, "frost_glow", rot=(0.0, 0.0, 16.0), glow=230),
            make_box("TailSpire4", (3.0, 2.0, 0.5), (6.8, 4.4, 1.8), atlas, "frost_crystal", rot=(0.0, 0.0, 32.0), glow=220),
        ],
    )
    tail3 = make_box(
        "Tail3",
        (7.4, 0.3, 0.55),
        (14.6, 3.2, 3.75),
        atlas,
        dragon_body,
        pivot=(7.6, 1.75, 2.15),
        children=[
            make_box("TailSpire3", (2.0, 2.6, 1.0), (5.6, 5.2, 2.2), atlas, "frost_crystal", rot=(0.0, 0.0, 28.0), glow=215),
            tail4,
        ],
    )
    tail2 = make_box(
        "Tail2",
        (8.2, 0.35, 0.65),
        (16.2, 4.2, 4.95),
        atlas,
        dragon_body,
        pivot=(8.4, 2.3, 2.8),
        children=[
            make_box("TailSpire2", (2.2, 3.5, 1.4), (6.0, 6.4, 2.9), atlas, "frost_crystal", rot=(0.0, 0.0, 26.0), glow=210),
            tail3,
        ],
    )
    tail1 = make_box(
        "Tail1",
        (15.6, 1.8, 1.8),
        (24.4, 6.4, 7.4),
        atlas,
        dragon_body,
        pivot=(16.0, 4.1, 4.6),
        children=[
            make_box("TailSpire1", (2.4, 4.2, 2.0), (6.4, 7.4, 3.6), atlas, "frost_crystal", rot=(0.0, 0.0, 24.0), glow=210),
            tail2,
        ],
    )

    def make_dragon_leg(name: str, x_pos: float, z_pos: float, sign: int, is_front: bool) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -6.2, z_pos),
            (x_pos + 4.0, 2.4, z_pos + 3.2),
            atlas,
            "glacier_scale",
            pivot=(x_pos + 2.0, 1.6, z_pos + 1.6),
            rot=(sign * 8.0, 0.0, 20.0 if is_front else 24.0),
            children=[
                make_box(f"{name}_FrostSpur", (2.8, 1.8, 0.8), (5.4, 4.2, 2.4), atlas, "frost_crystal", rot=(0.0, 0.0, 26.0), glow=195),
                make_box(f"{name}_Claw", (-1.8, -1.3, 0.25), (3.0, 0.5, 2.95), atlas, "claw_obsidian"),
            ],
        )

    saddle = make_box(
        "Saddle",
        (4.4, 7.0, 0.2),
        (13.2, 8.6, 9.0),
        atlas,
        "saddle_leather",
        attachmentpoints=[
            {"code": "Rider", "posX": "4.4", "posY": "1.9", "posZ": "4.4", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("SaddleFurTrim", (-0.3, 0.2, -0.3), (9.1, 1.4, 9.1), atlas, "fur_trim"),
            make_box("SaddlePommel", (0.2, 1.4, 1.8), (2.2, 3.6, 7.0), atlas, "saddle_leather", rot=(0.0, 0.0, -14.0)),
            make_box("SaddleCantle", (6.6, 1.4, 1.4), (8.6, 3.8, 7.4), atlas, "saddle_leather", rot=(0.0, 0.0, 16.0)),
        ],
    )

    body = make_box(
        "Body",
        (-8.0, 9.2, -4.6),
        (8.4, 16.4, 4.6),
        atlas,
        dragon_body,
        pivot=(0.2, 12.8, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "8.2", "posY": "3.6", "posZ": "4.6", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("BackRidge1", (1.2, 6.8, 3.6), (4.6, 10.6, 5.6), atlas, "frost_crystal", rot=(0.0, 0.0, 24.0), glow=215),
            make_box("BackRidge2", (12.6, 6.6, 3.7), (15.8, 9.8, 5.5), atlas, "frost_crystal", rot=(0.0, 0.0, 28.0), glow=215),
            make_box("ChestStrap", (1.0, -0.35, -0.35), (3.0, 7.0, 9.55), atlas, "saddle_leather"),
            make_dragon_leg("LegFL", 1.6, 6.6, +1, True),
            make_dragon_leg("LegFR", 1.6, -0.6, -1, True),
            make_dragon_leg("LegBL", 11.2, 6.4, +1, False),
            make_dragon_leg("LegBR", 11.2, -0.4, -1, False),
            make_frost_wing("L", +1),
            make_frost_wing("R", -1),
            saddle,
            neck,
            tail1,
        ],
    )

    animations = [
        make_anim("hover", 44, [
            (0,  {"Body": kf(oy=0.0),  "WingL_Inner": kf(rx=-18.0), "WingL_Mid": kf(rx=-12.0), "WingL_Tip": kf(rx=8.0),   "WingR_Inner": kf(rx=18.0),  "WingR_Mid": kf(rx=12.0),  "WingR_Tip": kf(rx=-8.0),  "Tail1": kf(rz=6.0),  "Tail2": kf(ry=8.0)}),
            (11, {"Body": kf(oy=1.0),  "WingL_Inner": kf(rx=16.0),  "WingL_Mid": kf(rx=-14.0), "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-16.0), "WingR_Mid": kf(rx=14.0),  "WingR_Tip": kf(rx=12.0),  "Tail1": kf(rz=-4.0), "Tail2": kf(ry=-8.0)}),
            (22, {"Body": kf(oy=0.2),  "WingL_Inner": kf(rx=26.0),  "WingL_Mid": kf(rx=14.0),  "WingL_Tip": kf(rx=-14.0), "WingR_Inner": kf(rx=-26.0), "WingR_Mid": kf(rx=-14.0), "WingR_Tip": kf(rx=14.0),  "Tail1": kf(rz=-8.0), "Tail2": kf(ry=-6.0)}),
            (33, {"Body": kf(oy=-0.6), "WingL_Inner": kf(rx=-6.0),  "WingL_Mid": kf(rx=14.0),  "WingL_Tip": kf(rx=14.0),  "WingR_Inner": kf(rx=6.0),   "WingR_Mid": kf(rx=-14.0), "WingR_Tip": kf(rx=-14.0), "Tail1": kf(rz=4.0),  "Tail2": kf(ry=6.0)}),
        ]),
        make_anim("fly", 32, [
            (0,  {"Body": kf(oy=-0.3, rz=5.0), "Neck": kf(rz=-5.0), "WingL_Inner": kf(rx=-24.0), "WingL_Mid": kf(rx=-16.0), "WingL_Tip": kf(rx=10.0),  "WingR_Inner": kf(rx=24.0),  "WingR_Mid": kf(rx=16.0),  "WingR_Tip": kf(rx=-10.0), "Tail1": kf(rz=8.0),  "Tail2": kf(ry=10.0)}),
            (8,  {"Body": kf(oy=1.1, rz=2.0),  "Neck": kf(rz=-2.0), "WingL_Inner": kf(rx=20.0),  "WingL_Mid": kf(rx=-16.0), "WingL_Tip": kf(rx=-14.0), "WingR_Inner": kf(rx=-20.0), "WingR_Mid": kf(rx=16.0),  "WingR_Tip": kf(rx=14.0),  "Tail1": kf(rz=-4.0), "Tail2": kf(ry=-10.0)}),
            (16, {"Body": kf(oy=0.3, rz=4.0),  "Neck": kf(rz=-4.0), "WingL_Inner": kf(rx=30.0),  "WingL_Mid": kf(rx=16.0),  "WingL_Tip": kf(rx=-14.0), "WingR_Inner": kf(rx=-30.0), "WingR_Mid": kf(rx=-16.0), "WingR_Tip": kf(rx=14.0),  "Tail1": kf(rz=-9.0), "Tail2": kf(ry=-8.0)}),
            (24, {"Body": kf(oy=-0.8, rz=6.0), "Neck": kf(rz=-6.0), "WingL_Inner": kf(rx=-8.0),  "WingL_Mid": kf(rx=16.0),  "WingL_Tip": kf(rx=16.0),  "WingR_Inner": kf(rx=8.0),   "WingR_Mid": kf(rx=-16.0), "WingR_Tip": kf(rx=-16.0), "Tail1": kf(rz=5.0),  "Tail2": kf(ry=8.0)}),
        ]),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=1.1, rz=-14.0), "Head": kf(rz=-16.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-8.4, rx=94.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "borealdragon", [body], animations)
    out = ASSETS / "shapes" / "entity" / "borealdragon.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 24. DUNE SKINK (Stage I Copper Heat-Finned Desert Drakeling)
# ---------------------------------------------------------------------------

def build_duneskink() -> dict[str, Any]:
    atlas = Atlas128("duneskink_v1")
    atlas.paint_tile("ochre_scale", 0, 0, (226, 174, 88), (144, 92, 38), "scales", accent=(246, 212, 132))
    atlas.paint_tile("terracotta", 1, 0, (194, 114, 58), (108, 54, 24), "scales")
    atlas.paint_tile("sand_belly", 2, 0, (242, 224, 176), (188, 158, 108), "scales")
    atlas.paint_tile("copper_fin", 3, 0, (248, 166, 62), (176, 74, 22), "gradient_v")
    atlas.paint_tile("amber_glow", 4, 0, (255, 216, 98), (228, 122, 26), "glow")
    atlas.paint_tile("horn_bronze", 5, 0, (132, 92, 54), (56, 36, 20), "metal")
    atlas.paint_tile("eye_amber", 6, 0, (255, 226, 102), (218, 108, 18), "eye_dragon")
    atlas.paint_tile("claw_dark", 7, 0, (92, 64, 42), (38, 24, 16), "metal")
    atlas.save(ASSETS / "textures" / "entity" / "duneskink.png")

    skink_body = {
        "north": "ochre_scale",
        "east": "ochre_scale",
        "south": "ochre_scale",
        "west": "ochre_scale",
        "up": "terracotta",
        "down": "sand_belly",
    }

    def make_leg(name: str, x_pos: float, z_pos: float, sign: int) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -2.5, z_pos),
            (x_pos + 1.8, 1.1, z_pos + 1.6),
            atlas,
            "ochre_scale",
            pivot=(x_pos + 0.9, 0.85, z_pos + 0.8),
            rot=(sign * 10.0, 0.0, 0.0),
            children=[
                make_box(f"{name}_Claw", (-0.85, -0.15, 0.15), (1.65, 0.7, 1.45), atlas, "claw_dark"),
            ],
        )

    head = make_box(
        "Head",
        (-3.6, 1.2, 0.8),
        (1.0, 4.4, 4.4),
        atlas,
        {"north": "ochre_scale", "east": "terracotta", "south": "ochre_scale", "west": "ochre_scale", "up": "terracotta", "down": "sand_belly"},
        pivot=(0.6, 2.2, 2.6),
        rot=(0.0, 0.0, 6.0),
        children=[
            make_box("Snout", (-2.2, 0.35, 0.7), (0.6, 2.25, 2.9), atlas, "ochre_scale"),
            make_box("Jaw", (-1.9, -0.2, 0.9), (0.8, 0.6, 2.7), atlas, "sand_belly"),
            make_box("EyeL", (0.15, 1.45, 3.35), (1.65, 2.65, 3.85), atlas, "eye_amber", glow=235),
            make_box("EyeR", (0.15, 1.45, -0.25), (1.65, 2.65, 0.25), atlas, "eye_amber", glow=235),
            make_box("HornL", (2.4, 2.6, 2.6), (4.6, 4.0, 3.4), atlas, "horn_bronze", pivot=(2.6, 3.0, 3.0), rot=(14.0, 0.0, 26.0)),
            make_box("HornR", (2.4, 2.6, 0.2), (4.6, 4.0, 1.0), atlas, "horn_bronze", pivot=(2.6, 3.0, 0.6), rot=(-14.0, 0.0, 26.0)),
            make_box("JawFrillL", (2.0, 0.4, 3.3), (4.4, 1.6, 4.0), atlas, "copper_fin", rot=(16.0, -14.0, 0.0), glow=165),
            make_box("JawFrillR", (2.0, 0.4, -0.4), (4.4, 1.6, 0.3), atlas, "copper_fin", rot=(-16.0, 14.0, 0.0), glow=165),
        ],
    )

    tail = make_box(
        "Tail1",
        (8.6, 0.6, 1.2),
        (14.4, 2.9, 4.0),
        atlas,
        skink_body,
        pivot=(9.0, 1.75, 2.6),
        rot=(0.0, 0.0, -4.0),
        children=[
            make_box("TailFin1", (1.2, 2.1, 1.05), (5.0, 3.7, 1.75), atlas, "copper_fin", rot=(0.0, 0.0, 12.0), glow=185),
            make_box(
                "Tail2",
                (5.4, 0.2, 0.55),
                (11.4, 1.75, 2.25),
                atlas,
                "terracotta",
                pivot=(5.6, 0.95, 1.4),
                rot=(0.0, 0.0, -2.0),
                children=[
                    make_box("TailTipAmber", (4.6, 0.1, 0.3), (7.6, 1.5, 1.4), atlas, "amber_glow", rot=(0.0, 0.0, 10.0), glow=205),
                ],
            ),
        ],
    )

    body = make_box(
        "Body",
        (-4.5, 2.6, -2.6),
        (4.7, 6.2, 2.6),
        atlas,
        skink_body,
        pivot=(0.1, 4.4, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "4.6", "posY": "1.8", "posZ": "2.6", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            # Iconic fanned copper-amber desert heat-fins along spine!
            make_box("HeatFin1", (1.2, 3.2, 2.2), (3.8, 6.2, 3.0), atlas, "copper_fin", rot=(0.0, 0.0, 14.0), glow=195),
            make_box("HeatFin2", (3.8, 3.2, 2.2), (6.6, 6.6, 3.0), atlas, "amber_glow", rot=(0.0, 0.0, 18.0), glow=210),
            make_box("HeatFin3", (6.4, 3.1, 2.25), (8.8, 5.6, 2.95), atlas, "copper_fin", rot=(0.0, 0.0, 22.0), glow=195),
            make_leg("LegFL", 1.2, 4.1, +1),
            make_leg("LegFR", 1.2, -0.5, -1),
            make_leg("LegBL", 6.2, 4.0, +1),
            make_leg("LegBR", 6.2, -0.4, -1),
            head,
            tail,
        ],
    )

    animations = [
        make_anim("idle", 36, [
            (0,  {"Body": kf(oy=0.0),  "Head": kf(rz=2.0),  "Tail1": kf(ry=8.0),  "Tail2": kf(ry=-6.0)}),
            (9,  {"Body": kf(oy=0.18), "Head": kf(rz=-3.0), "Tail1": kf(ry=-8.0), "Tail2": kf(ry=8.0)}),
            (18, {"Body": kf(oy=0.0),  "Head": kf(rz=1.0),  "Tail1": kf(ry=7.0),  "Tail2": kf(ry=-7.0)}),
            (27, {"Body": kf(oy=-0.1), "Head": kf(rz=-2.0), "Tail1": kf(ry=-7.0), "Tail2": kf(ry=7.0)}),
        ]),
        make_anim("walk", 22, [
            (0,  {"Body": kf(oy=0.0),  "LegFL": kf(rz=28.0),  "LegBR": kf(rz=26.0),  "LegFR": kf(rz=-26.0), "LegBL": kf(rz=-24.0), "Tail1": kf(ry=14.0),  "Tail2": kf(ry=-14.0)}),
            (6,  {"Body": kf(oy=0.3),  "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=6.0)}),
            (11, {"Body": kf(oy=0.0),  "LegFL": kf(rz=-26.0), "LegBR": kf(rz=-24.0), "LegFR": kf(rz=28.0),  "LegBL": kf(rz=26.0),  "Tail1": kf(ry=-14.0), "Tail2": kf(ry=14.0)}),
            (17, {"Body": kf(oy=0.3),  "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=-6.0)}),
        ]),
        make_anim("run", 14, [
            (0,  {"Body": kf(oy=0.0, rz=-6.0), "LegFL": kf(rz=40.0),  "LegFR": kf(rz=34.0),  "LegBL": kf(rz=-38.0), "LegBR": kf(rz=-32.0), "Tail1": kf(ry=16.0)}),
            (4,  {"Body": kf(oy=0.65, rz=4.0), "LegFL": kf(rz=-16.0), "LegFR": kf(rz=-14.0), "LegBL": kf(rz=18.0),  "LegBR": kf(rz=16.0),  "Tail1": kf(ry=-16.0)}),
            (7,  {"Body": kf(oy=0.1, rz=6.0),  "LegFL": kf(rz=-36.0), "LegFR": kf(rz=-32.0), "LegBL": kf(rz=36.0),  "LegBR": kf(rz=32.0),  "Tail1": kf(ry=-14.0)}),
            (11, {"Body": kf(oy=0.45, rz=-4.0),"LegFL": kf(rz=16.0),  "LegFR": kf(rz=14.0),  "LegBL": kf(rz=-16.0), "LegBR": kf(rz=-14.0), "Tail1": kf(ry=14.0)}),
        ]),
        make_anim("sit", 24, [
            (0,  {"Body": kf(oy=-1.5, rz=-6.0), "Head": kf(rz=8.0), "Tail1": kf(ry=26.0), "Tail2": kf(ry=30.0), "LegFL": kf(rz=22.0), "LegFR": kf(rz=22.0), "LegBL": kf(rz=-34.0), "LegBR": kf(rz=-34.0)}),
            (12, {"Body": kf(oy=-1.4, rz=-7.0), "Head": kf(rz=9.0), "Tail1": kf(ry=22.0), "Tail2": kf(ry=26.0), "LegFL": kf(rz=22.0), "LegFR": kf(rz=22.0), "LegBL": kf(rz=-34.0), "LegBR": kf(rz=-34.0)}),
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

    doc = make_shape_doc("aetherkin", "duneskink", [body], animations)
    out = ASSETS / "shapes" / "entity" / "duneskink.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 25. SIROCCO DRAKE (Stage II / Indeterminate Elder Thermal Sun-Sail Dragon)
# ---------------------------------------------------------------------------

def build_siroccodrake() -> dict[str, Any]:
    atlas = Atlas128("siroccodrake_v1")
    atlas.paint_tile("terracotta", 0, 0, (206, 118, 56), (116, 54, 24), "scales", accent=(248, 194, 96))
    atlas.paint_tile("canyon_dark", 1, 0, (148, 76, 38), (74, 34, 16), "scales")
    atlas.paint_tile("sand_belly", 2, 0, (244, 222, 166), (192, 152, 92), "scales")
    atlas.paint_tile("sunsail", 3, 0, (254, 206, 98), (218, 118, 34), "gradient_v")
    atlas.paint_tile("amber_glow", 4, 0, (255, 224, 116), (236, 134, 28), "glow")
    atlas.paint_tile("horn_bronze", 5, 0, (144, 98, 56), (58, 36, 18), "metal")
    atlas.paint_tile("eye_sun", 6, 0, (255, 234, 112), (224, 102, 16), "eye_dragon")
    atlas.paint_tile("saddle_leather", 7, 0, (132, 74, 40), (66, 34, 18), "leather")
    atlas.paint_tile("brass_trim", 0, 1, (232, 190, 94), (132, 92, 30), "metal")
    atlas.save(ASSETS / "textures" / "entity" / "siroccodrake.png")

    drake_body = {
        "north": "terracotta",
        "east": "terracotta",
        "south": "terracotta",
        "west": "sand_belly",
        "up": "canyon_dark",
        "down": "sand_belly",
    }

    def make_sunsail_wing(side: str, sign: int) -> dict[str, Any]:
        # High-aspect soaring desert sun-sail wings! Body Z spans [-3.8, +3.8] -> width 7.6
        if sign > 0:
            z0, z1, p1 = 7.4, 21.8, 7.6
            m0, m1, p2 = 13.8, 28.6, 14.2
            t0, t1, p3 = 14.2, 26.8, 14.6
            spur_z0, spur_z1 = 12.6, 14.8
            tip_q0, tip_q1 = 1.4, 12.4
        else:
            z0, z1, p1 = -14.2, 0.2, 0.0
            m0, m1, p2 = -14.4, 0.4, 0.2
            t0, t1, p3 = -12.2, 0.4, 0.2
            spur_z0, spur_z1 = -0.4, 1.8
            tip_q0, tip_q1 = 0.2, 11.2

        return make_box(
            f"Wing{side}_Inner",
            (1.4, 4.4, z0),
            (6.4, 6.0, z1),
            atlas,
            "canyon_dark",
            pivot=(3.0, 5.2, p1),
            rot=(-sign * 13.0, sign * 5.0, 0.0),
            children=[
                make_box(f"Wing{side}_Sail1", (3.2, -0.3, 0.5), (14.2, 0.65, 13.9), atlas, "sunsail", glow=175),
                make_box(
                    f"Wing{side}_Mid",
                    (0.2, 0.15, m0),
                    (5.0, 1.4, m1),
                    atlas,
                    "canyon_dark",
                    pivot=(1.8, 0.8, p2),
                    rot=(-sign * 8.0, sign * 9.0, 0.0),
                    children=[
                        make_box(f"Wing{side}_ThumbSpur", (-2.4, 0.3, spur_z0), (0.6, 1.3, spur_z1), atlas, "horn_bronze", rot=(0.0, 0.0, -18.0)),
                        make_box(f"Wing{side}_Sail2", (2.6, -0.25, 0.5), (14.4, 0.6, 14.3), atlas, "sunsail", glow=195),
                        make_box(
                            f"Wing{side}_Tip",
                            (0.4, 0.1, t0),
                            (4.4, 1.05, t1),
                            atlas,
                            "terracotta",
                            pivot=(1.6, 0.55, p3),
                            rot=(sign * 8.0, sign * 13.0, 0.0),
                            children=[
                                make_box(f"Wing{side}_SunEdge", (2.2, -0.2, tip_q0), (11.8, 0.55, tip_q1), atlas, "amber_glow", glow=215),
                            ],
                        ),
                    ],
                ),
            ],
        )

    head = make_box(
        "Head",
        (-5.4, 3.6, -0.4),
        (1.6, 8.0, 4.8),
        atlas,
        {"north": "terracotta", "east": "canyon_dark", "south": "terracotta", "west": "terracotta", "up": "canyon_dark", "down": "sand_belly"},
        pivot=(1.0, 5.0, 2.2),
        rot=(0.0, 0.0, 20.0),
        children=[
            make_box("Snout", (-4.2, 0.7, 0.7), (0.8, 3.2, 4.5), atlas, "terracotta"),
            make_box("Jaw", (-3.8, -0.3, 1.0), (1.0, 0.9, 4.2), atlas, "sand_belly"),
            make_box("EyeL", (0.2, 2.0, 4.85), (2.0, 3.15, 5.45), atlas, "eye_sun", glow=240),
            make_box("EyeR", (0.2, 2.0, -0.25), (2.0, 3.15, 0.35), atlas, "eye_sun", glow=240),
            make_box("HornL", (3.2, 3.2, 3.6), (4.6, 8.4, 4.8), atlas, "horn_bronze", pivot=(3.8, 3.6, 4.2), rot=(18.0, 0.0, 44.0)),
            make_box("HornR", (3.2, 3.2, 0.4), (4.6, 8.4, 1.6), atlas, "horn_bronze", pivot=(3.8, 3.6, 1.0), rot=(-18.0, 0.0, 44.0)),
            make_box("SunCrest", (1.6, 3.8, 2.0), (5.6, 5.8, 3.2), atlas, "sunsail", rot=(0.0, 0.0, 24.0), glow=195),
        ],
    )

    neck = make_box(
        "Neck",
        (-5.6, 2.6, 1.6),
        (2.0, 8.2, 6.0),
        atlas,
        drake_body,
        pivot=(1.4, 3.8, 3.8),
        rot=(0.0, 0.0, -22.0),
        children=[
            make_box("NeckSail1", (4.0, 1.8, 1.6), (7.0, 5.0, 2.8), atlas, "sunsail", rot=(0.0, 0.0, 20.0), glow=190),
            make_box("NeckSail2", (4.2, 4.6, 1.7), (6.8, 7.2, 2.7), atlas, "amber_glow", rot=(0.0, 0.0, 24.0), glow=205),
            head,
        ],
    )

    # 4-segment whip-like thermal-rudder desert tail
    tail4 = make_box(
        "Tail4",
        (6.4, 0.2, 0.4),
        (13.2, 2.0, 2.2),
        atlas,
        "canyon_dark",
        pivot=(6.6, 1.1, 1.3),
        children=[
            make_box("TailSail", (5.8, -0.35, -0.3), (12.4, 2.0, 2.1), atlas, "amber_glow", rot=(0.0, 0.0, 10.0), glow=215),
        ],
    )
    tail3 = make_box(
        "Tail3",
        (7.2, 0.25, 0.45),
        (14.4, 2.65, 3.05),
        atlas,
        drake_body,
        pivot=(7.4, 1.45, 1.75),
        children=[
            make_box("TailCrest3", (1.6, 2.2, 0.9), (5.4, 4.2, 1.7), atlas, "sunsail", rot=(0.0, 0.0, 22.0), glow=190),
            tail4,
        ],
    )
    tail2 = make_box(
        "Tail2",
        (7.8, 0.3, 0.55),
        (15.6, 3.5, 4.05),
        atlas,
        drake_body,
        pivot=(8.0, 1.9, 2.3),
        children=[
            make_box("TailCrest2", (1.8, 2.9, 1.2), (5.8, 5.2, 2.3), atlas, "sunsail", rot=(0.0, 0.0, 20.0), glow=190),
            tail3,
        ],
    )
    tail1 = make_box(
        "Tail1",
        (14.6, 1.4, 1.5),
        (23.0, 5.2, 6.1),
        atlas,
        drake_body,
        pivot=(15.0, 3.3, 3.8),
        children=[
            make_box("TailCrest1", (2.0, 3.4, 1.8), (6.0, 6.0, 2.8), atlas, "sunsail", rot=(0.0, 0.0, 20.0), glow=190),
            tail2,
        ],
    )

    saddle = make_box(
        "Saddle",
        (3.4, 5.8, 0.1),
        (11.8, 7.3, 7.5),
        atlas,
        "saddle_leather",
        attachmentpoints=[
            {"code": "Rider", "posX": "4.2", "posY": "1.9", "posZ": "3.7", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("SaddlePommel", (0.2, 1.2, 1.4), (2.0, 3.2, 6.0), atlas, "saddle_leather", rot=(0.0, 0.0, -14.0)),
            make_box("SaddleCantle", (6.4, 1.2, 1.1), (8.2, 3.4, 6.3), atlas, "saddle_leather", rot=(0.0, 0.0, 16.0)),
            make_box("SaddleBuckleL", (3.6, -2.6, 7.4), (4.8, -1.2, 7.9), atlas, "brass_trim"),
            make_box("SaddleBuckleR", (3.6, -2.6, -0.5), (4.8, -1.2, 0.0), atlas, "brass_trim"),
        ],
    )

    body = make_box(
        "Body",
        (-7.4, 8.8, -3.8),
        (7.8, 14.8, 3.8),
        atlas,
        drake_body,
        pivot=(0.2, 11.8, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "7.6", "posY": "3.0", "posZ": "3.8", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("BackSail1", (1.0, 5.6, 3.1), (4.2, 8.8, 4.5), atlas, "sunsail", rot=(0.0, 0.0, 22.0), glow=200),
            make_box("BackSail2", (11.6, 5.4, 3.2), (14.6, 8.2, 4.4), atlas, "amber_glow", rot=(0.0, 0.0, 26.0), glow=205),
            make_box("ChestStrap", (0.8, -0.3, -0.3), (2.6, 5.8, 7.9), atlas, "saddle_leather"),
            make_box("LegFL", (1.8, -3.4, 5.8), (4.8, 1.8, 8.2), atlas, "canyon_dark", rot=(12.0, 0.0, 32.0), children=[make_box("TalonFL", (-1.0, -1.2, 0.2), (2.4, 0.4, 2.2), atlas, "horn_bronze")]),
            make_box("LegFR", (1.8, -3.4, -0.6), (4.8, 1.8, 1.8), atlas, "canyon_dark", rot=(-12.0, 0.0, 32.0), children=[make_box("TalonFR", (-1.0, -1.2, 0.2), (2.4, 0.4, 2.2), atlas, "horn_bronze")]),
            make_box("LegBL", (10.0, -3.6, 5.6), (13.2, 2.0, 8.0), atlas, "canyon_dark", rot=(12.0, 0.0, 34.0), children=[make_box("TalonBL", (-1.0, -1.2, 0.2), (2.4, 0.4, 2.2), atlas, "horn_bronze")]),
            make_box("LegBR", (10.0, -3.6, -0.4), (13.2, 2.0, 2.0), atlas, "canyon_dark", rot=(-12.0, 0.0, 34.0), children=[make_box("TalonBR", (-1.0, -1.2, 0.2), (2.4, 0.4, 2.2), atlas, "horn_bronze")]),
            make_sunsail_wing("L", +1),
            make_sunsail_wing("R", -1),
            saddle,
            neck,
            tail1,
        ],
    )

    animations = [
        make_anim("hover", 40, [
            (0,  {"Body": kf(oy=0.0),  "WingL_Inner": kf(rx=-16.0), "WingL_Mid": kf(rx=-10.0), "WingL_Tip": kf(rx=8.0),   "WingR_Inner": kf(rx=16.0),  "WingR_Mid": kf(rx=10.0),  "WingR_Tip": kf(rx=-8.0),  "Tail1": kf(rz=5.0),  "Tail2": kf(ry=10.0)}),
            (10, {"Body": kf(oy=0.8),  "WingL_Inner": kf(rx=14.0),  "WingL_Mid": kf(rx=-12.0), "WingL_Tip": kf(rx=-10.0), "WingR_Inner": kf(rx=-14.0), "WingR_Mid": kf(rx=12.0),  "WingR_Tip": kf(rx=10.0),  "Tail1": kf(rz=-4.0), "Tail2": kf(ry=-10.0)}),
            (20, {"Body": kf(oy=0.2),  "WingL_Inner": kf(rx=22.0),  "WingL_Mid": kf(rx=12.0),  "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-22.0), "WingR_Mid": kf(rx=-12.0), "WingR_Tip": kf(rx=12.0),  "Tail1": kf(rz=-7.0), "Tail2": kf(ry=-8.0)}),
            (30, {"Body": kf(oy=-0.5), "WingL_Inner": kf(rx=-5.0),  "WingL_Mid": kf(rx=12.0),  "WingL_Tip": kf(rx=12.0),  "WingR_Inner": kf(rx=5.0),   "WingR_Mid": kf(rx=-12.0), "WingR_Tip": kf(rx=-12.0), "Tail1": kf(rz=3.0),  "Tail2": kf(ry=8.0)}),
        ]),
        make_anim("fly", 28, [
            (0,  {"Body": kf(oy=-0.2, rz=4.0), "Neck": kf(rz=-4.0), "WingL_Inner": kf(rx=-20.0), "WingL_Mid": kf(rx=-14.0), "WingL_Tip": kf(rx=10.0),  "WingR_Inner": kf(rx=20.0),  "WingR_Mid": kf(rx=14.0),  "WingR_Tip": kf(rx=-10.0), "Tail1": kf(rz=7.0),  "Tail2": kf(ry=12.0)}),
            (7,  {"Body": kf(oy=0.9, rz=2.0),  "Neck": kf(rz=-2.0), "WingL_Inner": kf(rx=18.0),  "WingL_Mid": kf(rx=-14.0), "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-18.0), "WingR_Mid": kf(rx=14.0),  "WingR_Tip": kf(rx=12.0),  "Tail1": kf(rz=-3.0), "Tail2": kf(ry=-12.0)}),
            (14, {"Body": kf(oy=0.3, rz=3.0),  "Neck": kf(rz=-3.0), "WingL_Inner": kf(rx=26.0),  "WingL_Mid": kf(rx=14.0),  "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-26.0), "WingR_Mid": kf(rx=-14.0), "WingR_Tip": kf(rx=12.0),  "Tail1": kf(rz=-8.0), "Tail2": kf(ry=-10.0)}),
            (21, {"Body": kf(oy=-0.6, rz=5.0), "Neck": kf(rz=-5.0), "WingL_Inner": kf(rx=-6.0),  "WingL_Mid": kf(rx=14.0),  "WingL_Tip": kf(rx=14.0),  "WingR_Inner": kf(rx=6.0),   "WingR_Mid": kf(rx=-14.0), "WingR_Tip": kf(rx=-14.0), "Tail1": kf(rz=4.0),  "Tail2": kf(ry=10.0)}),
        ]),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=1.0, rz=-14.0), "Head": kf(rz=-16.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-8.0, rx=94.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "siroccodrake", [body], animations)
    out = ASSETS / "shapes" / "entity" / "siroccodrake.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


def build_all() -> dict[str, int]:
    builders = [
        ("frostling", build_frostling),
        ("borealdragon", build_borealdragon),
        ("duneskink", build_duneskink),
        ("siroccodrake", build_siroccodrake),
    ]
    counts: dict[str, int] = {}
    for name, fn in builders:
        doc = fn()
        counts[name] = count_elements(doc["elements"])
        print(f"BUILT {name}: {counts[name]} cuboids, {len(doc['animations'])} animations")
    return counts


if __name__ == "__main__":
    build_all()
