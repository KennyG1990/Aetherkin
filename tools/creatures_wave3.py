#!/usr/bin/env python3
"""Wave 3 Gold-Standard Creature Builders (Alpine Tundra & Deep Cavern Families):
  18. rimeowlet      - Stage I fluffy snowy frost-quartz owlet fledgling (Zephyr / Glacial-Quartz)
  19. glacierstrigid - Stage II rideable horned frost-owl griffin & Elder (Zephyr / Glacial-Quartz)
  20. geodekit       - Stage I compact limestone & quartz cave pangolin pup (Temporal / Mineral)
  21. quartzback     - Stage II rideable armored crystal-plated cavern pangolin & Elder (Temporal / Mineral)

Run directly (`python tools/creatures_wave3.py`) to generate all 4 native VS 1.22.8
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
    rim: tuple[int, int, int] = (24, 30, 42),
) -> None:
    """Paint a crisp expressive round owl/cavern-dweller eye with dark pupil & bright catchlight."""
    x0, y0 = col * 16, row * 16
    for dy in range(16):
        for dx in range(16):
            cx = (dx - 7.5) / 6.8
            cy = (dy - 7.5) / 6.8
            r = math.hypot(cx, cy)
            if r > 1.02 or dx in (0, 15) or dy in (0, 15):
                atlas.px[x0 + dx, y0 + dy] = (rim[0], rim[1], rim[2], 255)
            elif r > 0.84:
                # Soft dark-tinted iris rim
                atlas.px[x0 + dx, y0 + dy] = (
                    int(iris_dark[0] * 0.65),
                    int(iris_dark[1] * 0.65),
                    int(iris_dark[2] * 0.72),
                    255,
                )
            elif r < 0.36:
                # Deep obsidian pupil
                atlas.px[x0 + dx, y0 + dy] = (18, 22, 32, 255)
            else:
                t = max(0.0, min(1.0, (r - 0.36) / 0.48))
                cr = int(iris_light[0] * (1.0 - t) + iris_dark[0] * t)
                cg = int(iris_light[1] * (1.0 - t) + iris_dark[1] * t)
                cb = int(iris_light[2] * (1.0 - t) + iris_dark[2] * t)
                atlas.px[x0 + dx, y0 + dy] = (cr, cg, cb, 255)
    # Bright specular catchlights
    for px_i, py_i in ((5, 5), (6, 5), (5, 6), (10, 10)):
        atlas.px[x0 + px_i, y0 + py_i] = (250, 254, 255, 255)
    atlas.tiles[name] = (x0 + 1, y0 + 1, x0 + 15, y0 + 15)


# ---------------------------------------------------------------------------
# 18. RIME OWLET (Stage I Tundra Frost-Quartz Fledgling)
# ---------------------------------------------------------------------------

def build_rimeowlet() -> dict[str, Any]:
    atlas = Atlas128("rimeowlet_v1")
    atlas.paint_tile("snow_down", 0, 0, (244, 248, 252), (192, 208, 224), "fur")
    atlas.paint_tile("frost_covert", 1, 0, (188, 214, 232), (112, 146, 176), "fur", accent=(238, 248, 255))
    atlas.paint_tile("belly_down", 2, 0, (252, 252, 255), (214, 226, 238), "fur")
    atlas.paint_tile("ice_quartz", 3, 0, (206, 250, 255), (84, 198, 236), "crystal")
    atlas.paint_tile("ice_glow", 4, 0, (226, 252, 255), (104, 224, 250), "glow")
    atlas.paint_tile("beak_slate", 5, 0, (74, 80, 92), (30, 34, 42), "metal")
    atlas.paint_tile("face_disc", 6, 0, (250, 252, 255), (206, 224, 238), "fur")
    paint_round_eye(atlas, "eye_ice", 7, 0, (196, 248, 255), (46, 174, 232))
    atlas.save(ASSETS / "textures" / "entity" / "rimeowlet.png")

    owl_body = {
        "north": "snow_down",
        "east": "snow_down",
        "south": "snow_down",
        "west": "belly_down",
        "up": "frost_covert",
        "down": "belly_down",
    }

    def make_wing(side: str, sign: int) -> dict[str, Any]:
        # Body width in Z = 6.8 (from -3.4 to +3.4).
        # Left (+1): attaches at z=6.6, extends +6.0 outward -> z in [6.6, 12.6].
        # Right (-1): attaches at z=0.2, extends -6.0 outward -> z in [-5.8, 0.2].
        if sign > 0:
            z0, z1, p1 = 6.5, 12.5, 6.7
            t0, t1, p2 = 5.4, 10.6, 5.7
            tip_q0, tip_q1 = 1.0, 5.1
        else:
            z0, z1, p1 = -5.7, 0.3, 0.1
            t0, t1, p2 = -4.6, 0.6, 0.3
            tip_q0, tip_q1 = 0.1, 4.2

        return make_box(
            f"Wing{side}_Inner",
            (1.4, 2.4, z0),
            (6.4, 3.8, z1),
            atlas,
            "frost_covert",
            pivot=(2.6, 3.1, p1),
            rot=(-sign * 14.0, sign * 10.0, 0.0),
            children=[
                make_box(f"Wing{side}_FeatherRow", (2.8, -0.25, 0.4), (6.0, 0.9, 5.6), atlas, "snow_down"),
                make_box(
                    f"Wing{side}_Tip",
                    (0.6, 0.05, t0),
                    (5.6, 1.15, t1),
                    atlas,
                    "frost_covert",
                    pivot=(2.0, 0.6, p2),
                    rot=(-sign * 8.0, sign * 14.0, 0.0),
                    children=[
                        make_box(f"Wing{side}_Quartz", (2.2, -0.15, tip_q0), (6.4, 0.85, tip_q1), atlas, "ice_quartz", glow=205),
                    ],
                ),
            ],
        )

    head = make_box(
        "Head",
        (-2.8, 4.6, 0.4),
        (3.4, 10.0, 6.4),
        atlas,
        {"north": "snow_down", "east": "frost_covert", "south": "snow_down", "west": "face_disc", "up": "frost_covert", "down": "belly_down"},
        pivot=(1.2, 5.4, 3.4),
        children=[
            make_box("FaceDisc", (-0.55, 0.7, 0.55), (0.35, 4.7, 5.45), atlas, "face_disc"),
            make_box("BeakUpper", (-1.85, 1.8, 2.35), (-0.35, 3.1, 3.65), atlas, "beak_slate"),
            make_box("BeakHook", (-2.15, 1.35, 2.55), (-1.15, 2.35, 3.45), atlas, "beak_slate", rot=(0.0, 0.0, -24.0)),
            make_box("EyeL", (-0.78, 2.25, 3.85), (0.15, 4.15, 5.35), atlas, "eye_ice", glow=235),
            make_box("EyeR", (-0.78, 2.25, 0.65), (0.15, 4.15, 2.15), atlas, "eye_ice", glow=235),
            make_box("EarL", (1.2, 4.6, 4.5), (3.0, 7.2, 6.1), atlas, "frost_covert", pivot=(2.0, 4.8, 5.1), rot=(22.0, 0.0, 26.0), children=[
                make_box("EarL_Tip", (0.2, 1.9, 0.3), (1.4, 3.3, 1.3), atlas, "ice_glow", glow=185),
            ]),
            make_box("EarR", (1.2, 4.6, -0.1), (3.0, 7.2, 1.5), atlas, "frost_covert", pivot=(2.0, 4.8, 0.9), rot=(-22.0, 0.0, 26.0), children=[
                make_box("EarR_Tip", (0.2, 1.9, 0.3), (1.4, 3.3, 1.3), atlas, "ice_glow", glow=185),
            ]),
        ],
    )

    tail = make_box(
        "Tail1",
        (7.4, 0.9, 1.5),
        (11.4, 2.4, 5.3),
        atlas,
        "frost_covert",
        pivot=(7.8, 1.65, 3.4),
        rot=(0.0, 0.0, -14.0),
        children=[
            make_box("TailTip", (3.2, 0.05, 0.7), (5.6, 1.15, 3.1), atlas, "ice_quartz", glow=195),
            make_box("TailFanL", (1.6, 0.0, 3.0), (5.0, 1.0, 4.4), atlas, "ice_quartz", pivot=(1.8, 0.5, 3.2), rot=(0.0, -18.0, 0.0), glow=185),
            make_box("TailFanR", (1.6, 0.0, -0.6), (5.0, 1.0, 0.8), atlas, "ice_quartz", pivot=(1.8, 0.5, 0.6), rot=(0.0, 18.0, 0.0), glow=185),
        ],
    )

    def make_foot(side: str, z_pos: float) -> dict[str, Any]:
        return make_box(
            f"Leg{side}",
            (2.8, -2.5, z_pos),
            (5.2, 0.8, z_pos + 2.0),
            atlas,
            "snow_down",
            pivot=(4.0, 0.4, z_pos + 1.0),
            rot=(0.0, 0.0, 14.0),
            children=[
                make_box(f"Claw{side}", (-1.0, -0.6, 0.25), (1.9, 0.5, 1.75), atlas, "beak_slate"),
            ],
        )

    body = make_box(
        "Body",
        (-4.0, 5.2, -3.4),
        (4.2, 10.6, 3.4),
        atlas,
        owl_body,
        pivot=(0.1, 7.9, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "4.1", "posY": "2.7", "posZ": "3.4", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("ChestFluff", (-0.8, 0.5, 0.7), (1.6, 4.4, 6.1), atlas, "belly_down"),
            head,
            make_wing("L", +1),
            make_wing("R", -1),
            make_foot("L", 4.1),
            make_foot("R", 0.7),
            tail,
        ],
    )

    animations = [
        make_anim("hover", 32, [
            (0,  {"Body": kf(oy=0.0, rz=-4.0), "WingL_Inner": kf(rx=-22.0), "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=22.0),  "WingR_Tip": kf(rx=12.0),  "Tail1": kf(rz=6.0)}),
            (8,  {"Body": kf(oy=0.7, rz=-2.0), "WingL_Inner": kf(rx=18.0),  "WingL_Tip": kf(rx=-14.0), "WingR_Inner": kf(rx=-18.0), "WingR_Tip": kf(rx=14.0),  "Tail1": kf(rz=-5.0)}),
            (16, {"Body": kf(oy=0.2, rz=-3.0), "WingL_Inner": kf(rx=28.0),  "WingL_Tip": kf(rx=12.0),  "WingR_Inner": kf(rx=-28.0), "WingR_Tip": kf(rx=-12.0), "Tail1": kf(rz=-7.0)}),
            (24, {"Body": kf(oy=-0.4, rz=-5.0),"WingL_Inner": kf(rx=-8.0),  "WingL_Tip": kf(rx=16.0),  "WingR_Inner": kf(rx=8.0),   "WingR_Tip": kf(rx=-16.0), "Tail1": kf(rz=4.0)}),
        ]),
        make_anim("fly", 24, [
            (0,  {"Body": kf(oy=-0.2, rz=6.0), "WingL_Inner": kf(rx=-26.0), "WingL_Tip": kf(rx=-16.0), "WingR_Inner": kf(rx=26.0),  "WingR_Tip": kf(rx=16.0),  "Tail1": kf(rz=8.0)}),
            (6,  {"Body": kf(oy=0.8, rz=4.0),  "WingL_Inner": kf(rx=20.0),  "WingL_Tip": kf(rx=-16.0), "WingR_Inner": kf(rx=-20.0), "WingR_Tip": kf(rx=16.0),  "Tail1": kf(rz=-4.0)}),
            (12, {"Body": kf(oy=0.3, rz=5.0),  "WingL_Inner": kf(rx=32.0),  "WingL_Tip": kf(rx=14.0),  "WingR_Inner": kf(rx=-32.0), "WingR_Tip": kf(rx=-14.0), "Tail1": kf(rz=-8.0)}),
            (18, {"Body": kf(oy=-0.5, rz=7.0), "WingL_Inner": kf(rx=-10.0), "WingL_Tip": kf(rx=18.0),  "WingR_Inner": kf(rx=10.0),  "WingR_Tip": kf(rx=-18.0), "Tail1": kf(rz=5.0)}),
        ]),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=0.8, rz=-15.0), "Head": kf(rz=-12.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-4.5, rx=92.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "rimeowlet", [body], animations)
    out = ASSETS / "shapes" / "entity" / "rimeowlet.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 19. GLACIER STRIGID (Stage II Rideable Horned Frost-Owl Griffin)
# ---------------------------------------------------------------------------

def build_glacierstrigid() -> dict[str, Any]:
    atlas = Atlas128("glacierstrigid_v1")
    atlas.paint_tile("snow_plumage", 0, 0, (244, 248, 252), (184, 202, 220), "fur")
    atlas.paint_tile("glacial_covert", 1, 0, (172, 200, 222), (94, 126, 156), "scales", accent=(236, 246, 255))
    atlas.paint_tile("frost_quartz", 2, 0, (198, 248, 255), (72, 192, 236), "crystal")
    atlas.paint_tile("ice_glow", 3, 0, (226, 252, 255), (102, 226, 252), "glow")
    atlas.paint_tile("beak_talon", 4, 0, (70, 74, 86), (26, 30, 38), "metal")
    atlas.paint_tile("saddle_leather", 5, 0, (148, 92, 54), (76, 44, 24), "leather")
    atlas.paint_tile("brass_trim", 6, 0, (224, 184, 96), (124, 86, 32), "metal")
    paint_round_eye(atlas, "owl_eye", 7, 0, (198, 250, 255), (42, 170, 232))
    atlas.paint_tile("belly_snow", 0, 1, (250, 252, 255), (206, 222, 236), "fur")
    atlas.save(ASSETS / "textures" / "entity" / "glacierstrigid.png")

    body_tex = {
        "north": "snow_plumage",
        "east": "snow_plumage",
        "south": "snow_plumage",
        "west": "belly_snow",
        "up": "glacial_covert",
        "down": "belly_snow",
    }

    def make_griffin_wing(side: str, sign: int) -> dict[str, Any]:
        # Body Z spans [-4.2, +4.2] (width 8.4).
        # Left (+1): attaches at z=8.2, extends +11.6 -> [8.2, 19.8].
        # Right (-1): attaches at z=0.2, extends -11.6 -> [-11.4, 0.2].
        if sign > 0:
            z0, z1, p1 = 8.2, 19.8, 8.4
            m0, m1, p2 = 11.0, 23.0, 11.4
            t0, t1, p3 = 11.4, 21.8, 11.8
            tip_q0, tip_q1 = 1.6, 10.2
        else:
            z0, z1, p1 = -11.4, 0.2, 0.0
            m0, m1, p2 = -11.6, 0.4, 0.2
            t0, t1, p3 = -10.0, 0.4, 0.2
            tip_q0, tip_q1 = 0.2, 8.8

        return make_box(
            f"Wing{side}_Inner",
            (1.6, 4.4, z0),
            (9.2, 6.2, z1),
            atlas,
            "glacial_covert",
            pivot=(3.2, 5.3, p1),
            rot=(-sign * 14.0, sign * 8.0, 0.0),
            children=[
                make_box(f"Wing{side}_Coverts1", (3.8, -0.35, 0.6), (11.6, 1.0, 11.0), atlas, "snow_plumage"),
                make_box(f"Wing{side}_Rim1", (9.2, -0.45, 1.0), (12.8, 0.65, 10.6), atlas, "frost_quartz", glow=185),
                make_box(
                    f"Wing{side}_Mid",
                    (0.4, 0.15, m0),
                    (7.6, 1.6, m1),
                    atlas,
                    "glacial_covert",
                    pivot=(2.4, 0.9, p2),
                    rot=(-sign * 10.0, sign * 11.0, 0.0),
                    children=[
                        make_box(f"Wing{side}_Coverts2", (3.6, -0.3, 0.6), (11.8, 0.9, 11.4), atlas, "snow_plumage"),
                        make_box(f"Wing{side}_Quartz2", (8.8, -0.4, 0.8), (13.4, 0.65, 11.2), atlas, "frost_quartz", glow=205),
                        make_box(
                            f"Wing{side}_Tip",
                            (0.6, 0.1, t0),
                            (7.2, 1.25, t1),
                            atlas,
                            "snow_plumage",
                            pivot=(2.2, 0.65, p3),
                            rot=(sign * 8.0, sign * 14.0, 0.0),
                            children=[
                                make_box(f"Wing{side}_PrimaryBlade", (3.4, -0.25, tip_q0), (11.6, 0.75, tip_q1), atlas, "ice_glow", glow=225),
                            ],
                        ),
                    ],
                ),
            ],
        )

    def make_antler(side: str, sign: int) -> dict[str, Any]:
        # Head width in Z = 6.4 (0..6.4)
        z_base = 4.6 if sign > 0 else 0.4
        return make_box(
            f"Ear{side}",
            (2.2, 4.4, z_base),
            (4.0, 8.8, z_base + 1.4),
            atlas,
            "frost_quartz",
            pivot=(3.1, 4.6, z_base + 0.7),
            rot=(sign * 26.0, 0.0, 26.0),
            glow=205,
            children=[
                make_box(
                    f"Antler{side}_Fork",
                    (-0.6, 2.2, 0.15),
                    (1.0, 5.8, 1.25),
                    atlas,
                    "ice_glow",
                    pivot=(0.2, 2.4, 0.7),
                    rot=(sign * 14.0, 0.0, -24.0),
                    glow=220,
                ),
                make_box(
                    f"Antler{side}_BackTine",
                    (0.8, 2.8, 0.2),
                    (2.2, 6.2, 1.2),
                    atlas,
                    "ice_glow",
                    pivot=(1.2, 3.0, 0.7),
                    rot=(sign * 18.0, 0.0, 22.0),
                    glow=225,
                ),
            ],
        )

    head = make_box(
        "Head",
        (-4.2, 3.6, -0.5),
        (2.4, 9.2, 5.9),
        atlas,
        {"north": "snow_plumage", "east": "glacial_covert", "south": "snow_plumage", "west": "belly_snow", "up": "glacial_covert", "down": "belly_snow"},
        pivot=(1.4, 4.8, 2.7),
        rot=(0.0, 0.0, 14.0),
        children=[
            make_box("FacialDisc", (-0.65, 0.7, 0.55), (0.45, 4.9, 5.85), atlas, "belly_snow"),
            make_box("BeakUpper", (-2.4, 1.8, 2.45), (-0.35, 3.3, 3.95), atlas, "beak_talon"),
            make_box("BeakHook", (-2.9, 0.95, 2.65), (-1.45, 2.35, 3.75), atlas, "beak_talon", rot=(0.0, 0.0, -26.0)),
            make_box("EyeL", (-0.88, 2.45, 4.05), (0.2, 4.35, 5.65), atlas, "owl_eye", glow=235),
            make_box("EyeR", (-0.88, 2.45, 0.75), (0.2, 4.35, 2.35), atlas, "owl_eye", glow=235),
            make_antler("L", +1),
            make_antler("R", -1),
        ],
    )

    neck = make_box(
        "Neck",
        (-3.6, 2.8, 1.5),
        (2.4, 8.8, 6.9),
        atlas,
        body_tex,
        pivot=(1.6, 3.8, 4.2),
        rot=(0.0, 0.0, -14.0),
        children=[
            make_box("NeckRuff", (-0.6, 0.8, -0.35), (3.8, 5.2, 5.75), atlas, "snow_plumage"),
            head,
        ],
    )

    tail = make_box(
        "Tail1",
        (14.2, 2.6, 2.0),
        (21.4, 4.8, 6.4),
        atlas,
        "glacial_covert",
        pivot=(14.6, 3.7, 4.2),
        rot=(0.0, 0.0, -8.0),
        children=[
            make_box(
                "Tail2",
                (6.8, 0.15, 0.35),
                (13.8, 1.65, 4.05),
                atlas,
                "snow_plumage",
                pivot=(7.0, 0.9, 2.2),
                children=[
                    make_box("TailFanCenter", (5.8, -0.1, 0.4), (9.6, 1.1, 3.3), atlas, "frost_quartz", glow=205),
                    make_box("TailFanL", (2.8, -0.1, 3.2), (8.8, 1.0, 5.2), atlas, "frost_quartz", pivot=(3.0, 0.45, 3.4), rot=(0.0, -18.0, 0.0), glow=195),
                    make_box("TailFanR", (2.8, -0.1, -1.5), (8.8, 1.0, 0.5), atlas, "frost_quartz", pivot=(3.0, 0.45, 0.3), rot=(0.0, 18.0, 0.0), glow=195),
                ],
            ),
        ],
    )

    saddle = make_box(
        "Saddle",
        (3.6, 6.1, -0.2),
        (12.2, 7.6, 8.6),
        atlas,
        "saddle_leather",
        attachmentpoints=[
            {"code": "Rider", "posX": "4.3", "posY": "1.9", "posZ": "4.4", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("SaddlePommel", (0.2, 1.2, 1.6), (2.2, 3.4, 7.2), atlas, "saddle_leather", rot=(0.0, 0.0, -14.0)),
            make_box("SaddleCantle", (6.6, 1.2, 1.2), (8.6, 3.6, 7.6), atlas, "saddle_leather", rot=(0.0, 0.0, 16.0)),
            make_box("SaddleBuckleL", (3.6, -2.8, 8.5), (5.0, -1.2, 9.1), atlas, "brass_trim"),
            make_box("SaddleBuckleR", (3.6, -2.8, -0.3), (5.0, -1.2, 0.3), atlas, "brass_trim"),
        ],
    )

    def make_raptor_foreleg(side: str, z_pos: float, sign: int) -> dict[str, Any]:
        return make_box(
            f"LegF{side}",
            (1.2, -5.8, z_pos),
            (4.6, 1.8, z_pos + 2.8),
            atlas,
            "snow_plumage",
            pivot=(2.9, 1.2, z_pos + 1.4),
            rot=(sign * 8.0, 0.0, 16.0),
            children=[
                make_box(f"TalonFootF{side}", (-1.8, -1.4, 0.25), (2.8, 0.4, 2.55), atlas, "beak_talon"),
                make_box(f"TalonClawF{side}", (-2.8, -1.9, 0.55), (-1.2, -0.6, 2.25), atlas, "beak_talon", rot=(0.0, 0.0, -28.0)),
            ],
        )

    def make_lynx_hindleg(side: str, z_pos: float, sign: int) -> dict[str, Any]:
        return make_box(
            f"LegB{side}",
            (9.8, -5.8, z_pos),
            (13.8, 2.4, z_pos + 2.8),
            atlas,
            "snow_plumage",
            pivot=(11.8, 1.4, z_pos + 1.4),
            rot=(sign * 6.0, 0.0, 16.0),
            children=[
                make_box(f"PawB{side}", (-1.4, -1.2, 0.15), (3.1, 0.65, 2.65), atlas, "belly_snow"),
                make_box(f"PawClawB{side}", (-2.1, -1.35, 0.45), (-0.8, -0.35, 2.35), atlas, "beak_talon"),
            ],
        )

    body = make_box(
        "Body",
        (-7.4, 8.6, -4.2),
        (7.4, 15.0, 4.2),
        atlas,
        body_tex,
        pivot=(0.0, 11.8, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "7.4", "posY": "3.2", "posZ": "4.2", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("ChestStrap", (0.8, -0.35, -0.35), (2.8, 6.2, 8.75), atlas, "saddle_leather"),
            make_box("ChestRing", (-0.5, 1.8, 3.4), (0.9, 3.4, 5.0), atlas, "brass_trim"),
            make_raptor_foreleg("L", 5.8, +1),
            make_raptor_foreleg("R", -0.2, -1),
            make_lynx_hindleg("L", 5.6, +1),
            make_lynx_hindleg("R", 0.0, -1),
            make_griffin_wing("L", +1),
            make_griffin_wing("R", -1),
            saddle,
            neck,
            tail,
        ],
    )

    animations = [
        make_anim("hover", 40, [
            (0,  {"Body": kf(oy=0.0),  "WingL_Inner": kf(rx=-18.0), "WingL_Mid": kf(rx=-12.0), "WingL_Tip": kf(rx=8.0),   "WingR_Inner": kf(rx=18.0),  "WingR_Mid": kf(rx=12.0),  "WingR_Tip": kf(rx=-8.0),  "Tail1": kf(rz=6.0)}),
            (10, {"Body": kf(oy=0.9),  "WingL_Inner": kf(rx=16.0),  "WingL_Mid": kf(rx=-14.0), "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-16.0), "WingR_Mid": kf(rx=14.0),  "WingR_Tip": kf(rx=12.0),  "Tail1": kf(rz=-4.0)}),
            (20, {"Body": kf(oy=0.2),  "WingL_Inner": kf(rx=26.0),  "WingL_Mid": kf(rx=14.0),  "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-26.0), "WingR_Mid": kf(rx=-14.0), "WingR_Tip": kf(rx=12.0),  "Tail1": kf(rz=-8.0)}),
            (30, {"Body": kf(oy=-0.6), "WingL_Inner": kf(rx=-6.0),  "WingL_Mid": kf(rx=14.0),  "WingL_Tip": kf(rx=14.0),  "WingR_Inner": kf(rx=6.0),   "WingR_Mid": kf(rx=-14.0), "WingR_Tip": kf(rx=-14.0), "Tail1": kf(rz=4.0)}),
        ]),
        make_anim("fly", 28, [
            (0,  {"Body": kf(oy=-0.3, rz=5.0), "Neck": kf(rz=-5.0), "WingL_Inner": kf(rx=-24.0), "WingL_Mid": kf(rx=-16.0), "WingL_Tip": kf(rx=10.0),  "WingR_Inner": kf(rx=24.0),  "WingR_Mid": kf(rx=16.0),  "WingR_Tip": kf(rx=-10.0), "Tail1": kf(rz=8.0)}),
            (7,  {"Body": kf(oy=1.0, rz=2.0),  "Neck": kf(rz=-2.0), "WingL_Inner": kf(rx=20.0),  "WingL_Mid": kf(rx=-16.0), "WingL_Tip": kf(rx=-14.0), "WingR_Inner": kf(rx=-20.0), "WingR_Mid": kf(rx=16.0),  "WingR_Tip": kf(rx=14.0),  "Tail1": kf(rz=-4.0)}),
            (14, {"Body": kf(oy=0.3, rz=4.0),  "Neck": kf(rz=-4.0), "WingL_Inner": kf(rx=30.0),  "WingL_Mid": kf(rx=16.0),  "WingL_Tip": kf(rx=-14.0), "WingR_Inner": kf(rx=-30.0), "WingR_Mid": kf(rx=-16.0), "WingR_Tip": kf(rx=14.0),  "Tail1": kf(rz=-9.0)}),
            (21, {"Body": kf(oy=-0.7, rz=6.0), "Neck": kf(rz=-6.0), "WingL_Inner": kf(rx=-8.0),  "WingL_Mid": kf(rx=16.0),  "WingL_Tip": kf(rx=16.0),  "WingR_Inner": kf(rx=8.0),   "WingR_Mid": kf(rx=-16.0), "WingR_Tip": kf(rx=-16.0), "Tail1": kf(rz=5.0)}),
        ]),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=1.0, rz=-14.0), "Head": kf(rz=-16.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-7.8, rx=94.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "glacierstrigid", [body], animations)
    out = ASSETS / "shapes" / "entity" / "glacierstrigid.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 20. GEODE KIT (Stage I Limestone & Quartz Cavern Pangolin Pup)
# ---------------------------------------------------------------------------

def build_geodekit() -> dict[str, Any]:
    atlas = Atlas128("geodekit_v1")
    atlas.paint_tile("limestone_scale", 0, 0, (192, 184, 168), (116, 108, 96), "scales", accent=(224, 218, 204))
    atlas.paint_tile("slate_scale", 1, 0, (134, 130, 136), (68, 66, 74), "scales")
    atlas.paint_tile("belly_hide", 2, 0, (202, 188, 166), (138, 122, 104), "fur")
    atlas.paint_tile("quartz_cyan", 3, 0, (176, 246, 255), (86, 182, 232), "crystal")
    atlas.paint_tile("amethyst_bud", 4, 0, (224, 174, 255), (124, 68, 212), "crystal")
    atlas.paint_tile("claw_slate", 5, 0, (86, 86, 94), (36, 36, 44), "metal")
    atlas.paint_tile("snout_pale", 6, 0, (198, 184, 164), (124, 112, 98), "fur")
    paint_round_eye(atlas, "eye_cyan", 7, 0, (186, 248, 255), (42, 164, 224))
    atlas.save(ASSETS / "textures" / "entity" / "geodekit.png")

    pang_body = {
        "north": "limestone_scale",
        "east": "limestone_scale",
        "south": "limestone_scale",
        "west": "limestone_scale",
        "up": "slate_scale",
        "down": "belly_hide",
    }

    def make_leg(name: str, x_pos: float, z_pos: float, is_front: bool) -> dict[str, Any]:
        claw_len = -1.35 if is_front else -0.85
        return make_box(
            name,
            (x_pos, -2.8, z_pos),
            (x_pos + 2.2, 1.2, z_pos + 1.9),
            atlas,
            "limestone_scale",
            pivot=(x_pos + 1.1, 0.9, z_pos + 0.95),
            children=[
                make_box(f"{name}_Claw", (claw_len, -0.2, 0.25), (1.9, 0.8, 1.65), atlas, "claw_slate"),
            ],
        )

    head = make_box(
        "Head",
        (-3.6, 0.4, 1.2),
        (1.0, 3.6, 5.2),
        atlas,
        {"north": "limestone_scale", "east": "limestone_scale", "south": "limestone_scale", "west": "snout_pale", "up": "limestone_scale", "down": "belly_hide"},
        pivot=(0.6, 2.0, 3.2),
        rot=(0.0, 0.0, 10.0),
        children=[
            make_box("Snout", (-2.6, 0.35, 0.7), (0.6, 2.35, 3.3), atlas, "snout_pale"),
            make_box("NoseTip", (-3.2, 0.45, 1.1), (-2.1, 1.75, 2.9), atlas, "claw_slate"),
            make_box("EyeL", (0.6, 1.45, 3.72), (2.0, 2.75, 4.25), atlas, "eye_cyan", glow=225),
            make_box("EyeR", (0.6, 1.45, -0.25), (2.0, 2.75, 0.28), atlas, "eye_cyan", glow=225),
            make_box("EarL", (2.6, 2.2, 3.6), (3.8, 3.4, 4.4), atlas, "snout_pale", pivot=(3.2, 2.6, 3.8), rot=(18.0, 0.0, 0.0)),
            make_box("EarR", (2.6, 2.2, -0.4), (3.8, 3.4, 0.4), atlas, "snout_pale", pivot=(3.2, 2.6, 0.2), rot=(-18.0, 0.0, 0.0)),
        ],
    )

    tail = make_box(
        "Tail1",
        (8.6, 0.4, 1.4),
        (13.8, 3.4, 5.0),
        atlas,
        pang_body,
        pivot=(9.0, 1.9, 3.2),
        rot=(0.0, 0.0, -10.0),
        children=[
            make_box("TailBud1", (1.6, 2.8, 1.2), (3.6, 4.4, 2.4), atlas, "quartz_cyan", rot=(0.0, 0.0, 18.0), glow=200),
            make_box(
                "Tail2",
                (4.8, 0.2, 0.65),
                (9.8, 2.2, 2.95),
                atlas,
                "slate_scale",
                pivot=(5.0, 1.2, 1.8),
                rot=(0.0, 0.0, -8.0),
                children=[
                    make_box("TailTipCrys", (3.8, 0.3, 0.55), (6.0, 1.8, 1.75), atlas, "amethyst_bud", rot=(0.0, 0.0, 16.0), glow=215),
                ],
            ),
        ],
    )

    body = make_box(
        "Body",
        (-4.5, 2.9, -3.2),
        (4.7, 7.6, 3.2),
        atlas,
        pang_body,
        pivot=(0.1, 5.2, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "4.6", "posY": "2.3", "posZ": "3.2", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("BackArch", (1.4, 4.2, 0.7), (7.8, 5.6, 5.7), atlas, "limestone_scale"),
            make_box("GeodeBud1", (2.2, 5.1, 2.4), (4.4, 7.2, 4.0), atlas, "quartz_cyan", rot=(0.0, 0.0, 22.0), glow=215),
            make_box("GeodeBud2", (4.8, 5.1, 1.6), (7.0, 7.0, 3.0), atlas, "amethyst_bud", rot=(14.0, 0.0, 28.0), glow=220),
            make_box("GeodeBud3", (4.8, 5.1, 3.4), (7.0, 7.0, 4.8), atlas, "amethyst_bud", rot=(-14.0, 0.0, 28.0), glow=220),
            make_leg("LegFL", 1.2, 5.1, True),
            make_leg("LegFR", 1.2, -0.6, True),
            make_leg("LegBL", 5.8, 5.0, False),
            make_leg("LegBR", 5.8, -0.5, False),
            head,
            tail,
        ],
    )

    animations = [
        make_anim("idle", 40, [
            (0,  {"Body": kf(oy=0.0),  "Head": kf(rz=2.0),  "Tail1": kf(ry=5.0)}),
            (10, {"Body": kf(oy=0.2),  "Head": kf(rz=-3.0), "Tail1": kf(ry=-5.0)}),
            (20, {"Body": kf(oy=0.0),  "Head": kf(rz=1.0),  "Tail1": kf(ry=4.0)}),
            (30, {"Body": kf(oy=-0.1), "Head": kf(rz=-2.0), "Tail1": kf(ry=-4.0)}),
        ]),
        make_anim("walk", 24, [
            (0,  {"Body": kf(oy=0.0),  "LegFL": kf(rz=26.0),  "LegBR": kf(rz=24.0),  "LegFR": kf(rz=-24.0), "LegBL": kf(rz=-22.0), "Tail1": kf(ry=10.0),  "Tail2": kf(ry=-8.0)}),
            (6,  {"Body": kf(oy=0.35), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=4.0)}),
            (12, {"Body": kf(oy=0.0),  "LegFL": kf(rz=-24.0), "LegBR": kf(rz=-22.0), "LegFR": kf(rz=26.0),  "LegBL": kf(rz=24.0),  "Tail1": kf(ry=-10.0), "Tail2": kf(ry=8.0)}),
            (18, {"Body": kf(oy=0.35), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=-4.0)}),
        ]),
        make_anim("run", 16, [
            (0,  {"Body": kf(oy=0.0, rz=-6.0), "LegFL": kf(rz=38.0),  "LegFR": kf(rz=32.0),  "LegBL": kf(rz=-36.0), "LegBR": kf(rz=-32.0), "Tail1": kf(rz=10.0)}),
            (4,  {"Body": kf(oy=0.7, rz=5.0),  "LegFL": kf(rz=-16.0), "LegFR": kf(rz=-14.0), "LegBL": kf(rz=18.0),  "LegBR": kf(rz=16.0),  "Tail1": kf(rz=-6.0)}),
            (8,  {"Body": kf(oy=0.1, rz=8.0),  "LegFL": kf(rz=-34.0), "LegFR": kf(rz=-30.0), "LegBL": kf(rz=34.0),  "LegBR": kf(rz=30.0),  "Tail1": kf(rz=-10.0)}),
            (12, {"Body": kf(oy=0.5, rz=-4.0), "LegFL": kf(rz=16.0),  "LegFR": kf(rz=14.0),  "LegBL": kf(rz=-16.0), "LegBR": kf(rz=-14.0), "Tail1": kf(rz=6.0)}),
        ]),
        make_anim("sit", 20, [
            # Curled defensive pebble-ball rest!
            (0,  {"Body": kf(oy=-1.8, rz=12.0), "Head": kf(rz=-28.0), "Tail1": kf(rz=-26.0, ry=24.0), "Tail2": kf(ry=32.0), "LegFL": kf(rz=-36.0), "LegFR": kf(rz=-36.0), "LegBL": kf(rz=32.0), "LegBR": kf(rz=32.0)}),
            (10, {"Body": kf(oy=-1.9, rz=14.0), "Head": kf(rz=-30.0), "Tail1": kf(rz=-28.0, ry=26.0), "Tail2": kf(ry=34.0), "LegFL": kf(rz=-36.0), "LegFR": kf(rz=-36.0), "LegBL": kf(rz=32.0), "LegBR": kf(rz=32.0)}),
        ]),
        make_anim("hurt", 12, [
            (0,  {"Body": kf()}),
            (5,  {"Body": kf(oy=0.8, rz=-14.0), "Head": kf(rz=-12.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0,  {"Body": kf()}),
            (14, {"Body": kf(oy=-2.4, rx=92.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "geodekit", [body], animations)
    out = ASSETS / "shapes" / "entity" / "geodekit.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 21. QUARTZBACK PANGOLIN (Stage II Heavy Armored Cavern Mount & Guardian)
# ---------------------------------------------------------------------------

def build_quartzback() -> dict[str, Any]:
    atlas = Atlas128("quartzback_v1")
    atlas.paint_tile("slate_shingle", 0, 0, (124, 122, 134), (48, 46, 58), "scales", accent=(168, 152, 208))
    atlas.paint_tile("limestone_trim", 1, 0, (172, 166, 154), (96, 92, 84), "scales")
    atlas.paint_tile("amethyst_crys", 2, 0, (218, 152, 255), (108, 48, 198), "crystal")
    atlas.paint_tile("cyan_geode", 3, 0, (178, 246, 255), (84, 174, 232), "crystal")
    atlas.paint_tile("geode_glow", 4, 0, (226, 196, 255), (104, 218, 248), "glow")
    atlas.paint_tile("claw_iron", 5, 0, (82, 84, 96), (28, 30, 38), "metal")
    atlas.paint_tile("saddle_leather", 6, 0, (140, 84, 48), (68, 38, 20), "leather")
    paint_round_eye(atlas, "eye_geode", 7, 0, (186, 248, 255), (118, 72, 224))
    atlas.paint_tile("iron_buckle", 0, 1, (132, 136, 148), (52, 56, 66), "metal")
    atlas.paint_tile("snout_slate", 1, 1, (146, 142, 146), (76, 74, 82), "fur")
    atlas.save(ASSETS / "textures" / "entity" / "quartzback.png")

    armor_body = {
        "north": "slate_shingle",
        "east": "slate_shingle",
        "south": "slate_shingle",
        "west": "slate_shingle",
        "up": "slate_shingle",
        "down": "limestone_trim",
    }

    def make_excavator_leg(name: str, x_pos: float, z_pos: float, is_front: bool) -> dict[str, Any]:
        leg_h = 6.2
        children = [
            make_box(f"{name}_ShinPlate", (-0.25, 1.4, -0.25), (4.25, 4.4, 3.85), atlas, "slate_shingle"),
        ]
        if is_front:
            # 3-pronged heavy curved digging claws!
            children.extend([
                make_box(f"{name}_ClawOut", (-2.6, -0.3, 0.2), (2.2, 1.3, 1.15), atlas, "claw_iron", rot=(0.0, 0.0, -16.0)),
                make_box(f"{name}_ClawMid", (-3.1, -0.4, 1.3), (2.4, 1.5, 2.3), atlas, "claw_iron", rot=(0.0, 0.0, -18.0)),
                make_box(f"{name}_ClawIn",  (-2.5, -0.3, 2.45), (2.2, 1.3, 3.4), atlas, "claw_iron", rot=(0.0, 0.0, -16.0)),
            ])
        else:
            children.append(make_box(f"{name}_RearClaw", (-1.5, -0.1, 0.35), (3.4, 1.5, 3.25), atlas, "claw_iron"))

        return make_box(
            name,
            (x_pos, -leg_h, z_pos),
            (x_pos + 4.0, 2.0, z_pos + 3.6),
            atlas,
            "slate_shingle",
            pivot=(x_pos + 2.0, 1.3, z_pos + 1.8),
            children=children,
        )

    head = make_box(
        "Head",
        (-5.6, 0.4, -0.2),
        (1.6, 5.0, 5.4),
        atlas,
        {"north": "slate_shingle", "east": "slate_shingle", "south": "slate_shingle", "west": "snout_slate", "up": "slate_shingle", "down": "limestone_trim"},
        pivot=(1.2, 2.6, 2.6),
        rot=(0.0, 0.0, 8.0),
        children=[
            make_box("BrowPlate", (0.2, 3.4, 0.4), (5.8, 5.2, 5.2), atlas, "slate_shingle", rot=(0.0, 0.0, -8.0)),
            make_box("HeadCrystal", (2.8, 4.2, 1.9), (5.6, 6.6, 3.7), atlas, "cyan_geode", rot=(0.0, 0.0, 22.0), glow=220),
            make_box("Snout", (-3.8, 0.4, 0.85), (0.6, 3.0, 4.75), atlas, "snout_slate"),
            make_box("NosePad", (-4.8, 0.55, 1.45), (-3.2, 2.2, 4.15), atlas, "claw_iron"),
            make_box("EyeL", (0.5, 1.9, 5.25), (2.3, 3.3, 5.85), atlas, "eye_geode", glow=235),
            make_box("EyeR", (0.5, 1.9, -0.25), (2.3, 3.3, 0.35), atlas, "eye_geode", glow=235),
        ],
    )

    neck = make_box(
        "Neck",
        (-4.6, 1.4, 2.5),
        (2.4, 7.2, 7.7),
        atlas,
        armor_body,
        pivot=(1.8, 4.0, 5.1),
        rot=(0.0, 0.0, 14.0),
        children=[
            make_box("NeckCrystalL", (1.8, 4.8, 3.2), (5.0, 7.8, 4.8), atlas, "amethyst_crys", rot=(14.0, 0.0, 24.0), glow=215),
            make_box("NeckCrystalR", (1.8, 4.8, 0.4), (5.0, 7.8, 2.0), atlas, "amethyst_crys", rot=(-14.0, 0.0, 24.0), glow=215),
            head,
        ],
    )

    tail = make_box(
        "Tail1",
        (15.2, 1.2, 2.1),
        (23.8, 6.4, 8.1),
        atlas,
        armor_body,
        pivot=(15.6, 3.8, 5.1),
        rot=(0.0, 0.0, -10.0),
        children=[
            make_box("TailSpire1", (2.2, 4.6, 2.1), (6.0, 7.4, 3.9), atlas, "amethyst_crys", rot=(0.0, 0.0, 24.0), glow=215),
            make_box(
                "Tail2",
                (8.0, 0.35, 0.85),
                (16.2, 4.2, 5.15),
                atlas,
                armor_body,
                pivot=(8.2, 2.25, 3.0),
                rot=(0.0, 0.0, -8.0),
                children=[
                    make_box("TailSpire2", (2.0, 3.4, 1.45), (5.6, 5.9, 2.85), atlas, "cyan_geode", rot=(0.0, 0.0, 22.0), glow=220),
                    make_box(
                        "Tail3",
                        (7.6, 0.25, 0.65),
                        (15.0, 3.0, 3.65),
                        atlas,
                        "slate_shingle",
                        pivot=(7.8, 1.6, 2.15),
                        rot=(0.0, 0.0, -6.0),
                        children=[
                            make_box("TailMaceTip", (6.6, -0.2, 0.3), (11.4, 2.6, 2.7), atlas, "geode_glow", rot=(0.0, 0.0, 14.0), glow=230),
                            make_box("TailMaceSpire", (5.2, 2.1, 0.85), (9.2, 4.9, 2.15), atlas, "amethyst_crys", rot=(0.0, 0.0, 32.0), glow=225),
                        ],
                    ),
                ],
            ),
        ],
    )

    saddle = make_box(
        "Saddle",
        (5.4, 9.2, 0.8),
        (13.8, 10.8, 9.4),
        atlas,
        "saddle_leather",
        attachmentpoints=[
            {"code": "Rider", "posX": "4.2", "posY": "1.9", "posZ": "4.3", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("SaddlePommel", (0.2, 1.2, 1.5), (2.2, 3.5, 7.1), atlas, "saddle_leather", rot=(0.0, 0.0, -14.0)),
            make_box("SaddleCantle", (6.2, 1.2, 1.1), (8.4, 3.8, 7.5), atlas, "saddle_leather", rot=(0.0, 0.0, 16.0)),
            make_box("SaddleBuckleL", (3.6, -3.4, 8.6), (5.0, -1.6, 9.2), atlas, "iron_buckle"),
            make_box("SaddleBuckleR", (3.6, -3.4, -0.6), (5.0, -1.6, 0.0), atlas, "iron_buckle"),
        ],
    )

    body = make_box(
        "Body",
        (-8.0, 6.2, -5.1),
        (8.2, 14.6, 5.1),
        atlas,
        armor_body,
        pivot=(0.1, 10.4, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "8.1", "posY": "4.2", "posZ": "5.1", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            # Domed pangolin carapace ridge & crystal geode clusters!
            make_box("CarapaceArch", (1.2, 7.6, 0.9), (14.8, 9.6, 9.3), atlas, "slate_shingle"),
            make_box("ShoulderGeodeCenter", (1.0, 8.8, 3.8), (5.0, 12.6, 6.4), atlas, "amethyst_crys", rot=(0.0, 0.0, 22.0), glow=225),
            make_box("ShoulderGeodeL", (2.0, 7.8, 7.2), (5.4, 11.2, 9.2), atlas, "cyan_geode", rot=(24.0, 0.0, 24.0), glow=215),
            make_box("ShoulderGeodeR", (2.0, 7.8, 1.0), (5.4, 11.2, 3.0), atlas, "cyan_geode", rot=(-24.0, 0.0, 24.0), glow=215),
            make_box("FlankCrystalL", (9.2, 6.2, 8.6), (13.0, 9.0, 10.4), atlas, "amethyst_crys", rot=(28.0, 0.0, 28.0), glow=210),
            make_box("FlankCrystalR", (9.2, 6.2, -0.2), (13.0, 9.0, 1.6), atlas, "amethyst_crys", rot=(-28.0, 0.0, 28.0), glow=210),
            make_box("GirthStrap", (5.8, -0.35, -0.35), (7.8, 8.8, 10.55), atlas, "saddle_leather"),
            make_excavator_leg("LegFL", 1.4, 7.8, True),
            make_excavator_leg("LegFR", 1.4, -1.2, True),
            make_excavator_leg("LegBL", 10.6, 7.6, False),
            make_excavator_leg("LegBR", 10.6, -1.0, False),
            saddle,
            neck,
            tail,
        ],
    )

    animations = [
        make_anim("idle", 48, [
            (0,  {"Body": kf(oy=0.0),  "Neck": kf(rz=2.0),  "Tail1": kf(ry=4.0),  "Tail2": kf(ry=-4.0)}),
            (12, {"Body": kf(oy=0.25), "Neck": kf(rz=-3.0), "Tail1": kf(ry=-4.0), "Tail2": kf(ry=5.0)}),
            (24, {"Body": kf(oy=0.0),  "Neck": kf(rz=1.5),  "Tail1": kf(ry=4.0),  "Tail2": kf(ry=-4.0)}),
            (36, {"Body": kf(oy=-0.15),"Neck": kf(rz=-2.0), "Tail1": kf(ry=-4.0), "Tail2": kf(ry=4.0)}),
        ]),
        make_anim("walk", 28, [
            (0,  {"Body": kf(oy=0.0),  "LegFL": kf(rz=22.0),  "LegBR": kf(rz=20.0),  "LegFR": kf(rz=-20.0), "LegBL": kf(rz=-18.0), "Tail1": kf(ry=8.0),  "Tail2": kf(ry=-8.0), "Tail3": kf(ry=6.0)}),
            (7,  {"Body": kf(oy=0.35), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),  "Tail2": kf(ry=4.0),  "Tail3": kf(ry=-4.0)}),
            (14, {"Body": kf(oy=0.0),  "LegFL": kf(rz=-20.0), "LegBR": kf(rz=-18.0), "LegFR": kf(rz=22.0),  "LegBL": kf(rz=20.0),  "Tail1": kf(ry=-8.0), "Tail2": kf(ry=8.0),  "Tail3": kf(ry=-6.0)}),
            (21, {"Body": kf(oy=0.35), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0),  "Tail2": kf(ry=-4.0), "Tail3": kf(ry=4.0)}),
        ]),
        make_anim("run", 20, [
            (0,  {"Body": kf(oy=0.0, rz=-5.0), "LegFL": kf(rz=32.0),  "LegFR": kf(rz=28.0),  "LegBL": kf(rz=-30.0), "LegBR": kf(rz=-26.0), "Tail1": kf(rz=10.0), "Tail2": kf(rz=6.0)}),
            (5,  {"Body": kf(oy=0.7, rz=4.0),  "LegFL": kf(rz=-14.0), "LegFR": kf(rz=-12.0), "LegBL": kf(rz=16.0),  "LegBR": kf(rz=14.0),  "Tail1": kf(rz=-6.0), "Tail2": kf(rz=-4.0)}),
            (10, {"Body": kf(oy=0.1, rz=6.0),  "LegFL": kf(rz=-30.0), "LegFR": kf(rz=-26.0), "LegBL": kf(rz=30.0),  "LegBR": kf(rz=26.0),  "Tail1": kf(rz=-8.0), "Tail2": kf(rz=-6.0)}),
            (15, {"Body": kf(oy=0.5, rz=-3.0), "LegFL": kf(rz=14.0),  "LegFR": kf(rz=12.0),  "LegBL": kf(rz=-14.0), "LegBR": kf(rz=-12.0), "Tail1": kf(rz=6.0),  "Tail2": kf(rz=4.0)}),
        ]),
        make_anim("sit", 24, [
            # Heavy hunkered armored pangolin resting posture
            (0,  {"Body": kf(oy=-3.8, rz=10.0), "Neck": kf(rz=-22.0), "Head": kf(rz=-18.0), "Tail1": kf(rz=-16.0, ry=20.0), "Tail2": kf(ry=26.0), "Tail3": kf(ry=24.0), "LegFL": kf(rz=-32.0), "LegFR": kf(rz=-32.0), "LegBL": kf(rz=28.0), "LegBR": kf(rz=28.0)}),
            (12, {"Body": kf(oy=-4.0, rz=11.0), "Neck": kf(rz=-24.0), "Head": kf(rz=-18.0), "Tail1": kf(rz=-17.0, ry=22.0), "Tail2": kf(ry=28.0), "Tail3": kf(ry=26.0), "LegFL": kf(rz=-32.0), "LegFR": kf(rz=-32.0), "LegBL": kf(rz=28.0), "LegBR": kf(rz=28.0)}),
        ]),
        make_anim("attack", 16, [
            # Heavy sweeping mace-tail slam & excavator fore-claw swipe!
            (0,  {"Body": kf(oy=0.0, rz=0.0),   "LegFL": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=0.0)}),
            (5,  {"Body": kf(oy=1.0, rz=14.0),  "LegFL": kf(rz=42.0),  "LegFR": kf(rz=36.0),  "Tail1": kf(ry=-36.0), "Tail2": kf(ry=-32.0)}),
            (10, {"Body": kf(oy=-0.4, rz=-12.0),"LegFL": kf(rz=-36.0), "LegFR": kf(rz=-32.0), "Tail1": kf(ry=44.0),  "Tail2": kf(ry=38.0)}),
            (15, {"Body": kf(oy=0.0, rz=0.0),   "LegFL": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "Tail1": kf(ry=0.0),   "Tail2": kf(ry=0.0)}),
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

    doc = make_shape_doc("aetherkin", "quartzback", [body], animations)
    out = ASSETS / "shapes" / "entity" / "quartzback.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


def build_all() -> dict[str, int]:
    builders = [
        ("rimeowlet", build_rimeowlet),
        ("glacierstrigid", build_glacierstrigid),
        ("geodekit", build_geodekit),
        ("quartzback", build_quartzback),
    ]
    counts: dict[str, int] = {}
    for name, fn in builders:
        doc = fn()
        counts[name] = count_elements(doc["elements"])
        print(f"BUILT {name}: {counts[name]} cuboids, {len(doc['animations'])} animations")
    return counts


if __name__ == "__main__":
    build_all()
