"""Wave 2 Sky-Mount & Winged Creature Builders:
  4. aurelung     - Feathered jade-and-gold Eastern sky-serpent (Zephyr / Storm, rideable flyer)
  5. prismwyvern  - Crystalline charcoal & glowing amethyst wyvern (Temporal / Quartz, rideable flyer)
  6. lumenmoth    - Giant velvety emerald-and-gold canopy glider moth (Lumen / Sylvan, rideable flyer)
"""
from __future__ import annotations

import json
from typing import Any

from shape_kit import ASSETS, Atlas128, kf, make_anim, make_box, make_shape_doc


# ---------------------------------------------------------------------------
# 4. AURELUNG (Majestic Jade & Gold Eastern Sky-Serpent)
# ---------------------------------------------------------------------------

def build_aurelung() -> dict[str, Any]:
    atlas = Atlas128("aurelung_v1")
    atlas.paint_tile("jade", 0, 0, (112, 198, 178), (44, 118, 108), "scales", accent=(162, 232, 214))
    atlas.paint_tile("jade_deep", 1, 0, (72, 152, 138), (28, 78, 76), "scales")
    atlas.paint_tile("belly", 2, 0, (242, 230, 196), (196, 176, 134), "scales")
    atlas.paint_tile("antler", 3, 0, (226, 178, 88), (138, 92, 34), "bark")
    atlas.paint_tile("mane_glow", 4, 0, (162, 248, 240), (74, 196, 200), "glow")
    atlas.paint_tile("gold_tuft", 5, 0, (242, 196, 92), (168, 114, 38), "fur")
    atlas.paint_tile("eye_gold", 6, 0, (254, 214, 86), (186, 108, 18), "eye_dragon")
    atlas.paint_tile("claw", 7, 0, (92, 74, 52), (38, 30, 22), "metal")
    atlas.paint_tile("leather", 0, 1, (148, 92, 54), (78, 44, 24), "leather")
    atlas.paint_tile("brass", 1, 1, (220, 174, 82), (124, 84, 30), "metal")
    atlas.paint_tile("vial_glow", 2, 1, (132, 250, 250), (36, 188, 214), "glow")
    atlas.save(ASSETS / "textures" / "entity" / "aurelung.png")

    jade_body = {"north": "jade", "east": "jade", "south": "jade", "west": "jade", "up": "jade_deep", "down": "belly"}

    def make_antler(side: str, z_pos: float, tilt_x: float) -> dict[str, Any]:
        return make_box(
            f"Antler{side}",
            (3.6, 3.6, z_pos),
            (4.7, 7.6, z_pos + 1.0),
            atlas,
            "antler",
            pivot=(4.1, 3.8, z_pos + 0.5),
            rot=(tilt_x, 0.0, 34.0),
            children=[
                make_box(f"Antler{side}_Tip", (0.1, 3.6, 0.1), (0.9, 6.4, 0.85), atlas, "antler", pivot=(0.5, 3.8, 0.5), rot=(tilt_x * 0.5, 0.0, 22.0)),
                make_box(f"Antler{side}_Tine", (-0.6, 1.9, 0.15), (0.4, 4.1, 0.85), atlas, "antler", pivot=(0.2, 2.0, 0.5), rot=(0.0, 0.0, -32.0)),
            ],
        )

    def make_whisker(side: str, z_pos: float, sign: int) -> dict[str, Any]:
        if sign > 0:
            return make_box(
                f"Whisker{side}_Base",
                (-2.8, 0.8, z_pos),
                (-2.1, 1.4, z_pos + 3.2),
                atlas,
                "gold_tuft",
                pivot=(-2.45, 1.1, z_pos + 0.1),
                rot=(0.0, -24.0, 8.0),
                children=[
                    make_box(
                        f"Whisker{side}_Tip",
                        (0.0, -0.05, 2.9),
                        (0.65, 0.5, 6.2),
                        atlas,
                        "gold_tuft",
                        pivot=(0.3, 0.22, 3.0),
                        rot=(0.0, -32.0, 6.0),
                    )
                ],
            )
        return make_box(
            f"Whisker{side}_Base",
            (-2.8, 0.8, z_pos - 3.2),
            (-2.1, 1.4, z_pos),
            atlas,
            "gold_tuft",
            pivot=(-2.45, 1.1, z_pos - 0.1),
            rot=(0.0, 24.0, 8.0),
            children=[
                make_box(
                    f"Whisker{side}_Tip",
                    (0.0, -0.05, -3.1),
                    (0.65, 0.5, 0.3),
                    atlas,
                    "gold_tuft",
                    pivot=(0.3, 0.22, 0.1),
                    rot=(0.0, 32.0, 6.0),
                )
            ],
        )

    def make_leg(name: str, x_pos: float, z_pos: float, sign: int) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -1.8, z_pos),
            (x_pos + 2.8, 2.6, z_pos + 2.4),
            atlas,
            "jade",
            pivot=(x_pos + 1.4, 2.2, z_pos + 1.2),
            rot=(sign * 14.0, 0.0, 26.0),
            children=[
                make_box(f"{name}_Tuft", (2.1, 0.2, 0.3), (3.4, 2.0, 2.1), atlas, "gold_tuft", rot=(0.0, 0.0, 18.0)),
                make_box(
                    f"{name}_Fore",
                    (-0.6, -3.2, 0.2),
                    (2.1, 0.4, 2.2),
                    atlas,
                    "jade_deep",
                    pivot=(1.1, 0.2, 1.2),
                    rot=(0.0, 0.0, -32.0),
                    children=[
                        make_box(f"{name}_Paw", (-1.4, -0.9, 0.1), (2.2, 0.6, 2.1), atlas, "claw"),
                    ],
                ),
            ],
        )

    head = make_box(
        "Head",
        (-5.6, 2.6, -0.4),
        (1.6, 6.8, 5.2),
        atlas,
        jade_body,
        pivot=(1.0, 4.2, 2.4),
        rot=(0.0, 0.0, 28.0),
        children=[
            make_box("Snout", (-4.2, 0.8, 0.8), (0.6, 3.4, 4.8), atlas, jade_body),
            make_box("SnoutTip", (-4.8, 1.4, 1.1), (-3.4, 3.6, 4.5), atlas, "jade_deep"),
            make_box("LowerJaw", (-3.8, -0.2, 1.1), (1.0, 1.1, 4.5), atlas, "belly"),
            make_box("Goatee", (-3.2, -2.0, 1.7), (-0.8, 0.1, 3.9), atlas, "gold_tuft", rot=(0.0, 0.0, 18.0)),
            make_box("BrowL", (-0.6, 3.3, 4.5), (2.8, 4.4, 5.7), atlas, "gold_tuft", rot=(10.0, 0.0, -8.0)),
            make_box("BrowR", (-0.6, 3.3, -0.1), (2.8, 4.4, 1.1), atlas, "gold_tuft", rot=(-10.0, 0.0, -8.0)),
            make_box("EyeL", (0.2, 2.1, 5.15), (2.1, 3.4, 5.75), atlas, "eye_gold", glow=220),
            make_box("EyeR", (0.2, 2.1, -0.15), (2.1, 3.4, 0.45), atlas, "eye_gold", glow=220),
            make_box("HeadMane", (3.8, 1.6, 1.1), (9.4, 5.2, 4.5), atlas, "mane_glow", pivot=(4.2, 3.4, 2.8), rot=(0.0, 0.0, -18.0), glow=195),
            make_antler("L", 4.1, 20.0),
            make_antler("R", 0.5, -20.0),
            make_whisker("L", 4.6, +1),
            make_whisker("R", 1.0, -1),
        ],
    )

    neck = make_box(
        "Neck",
        (-6.2, 1.4, 1.0),
        (1.6, 7.2, 5.8),
        atlas,
        jade_body,
        pivot=(1.2, 2.6, 3.4),
        rot=(0.0, 0.0, -30.0),
        children=[
            make_box("NeckMane", (4.4, 1.8, 1.6), (8.2, 6.2, 3.2), atlas, "mane_glow", rot=(0.0, 0.0, -14.0), glow=185),
            head,
        ],
    )

    # 5-segment flowing serpentine tail with glowing dorsal wisps
    tail_plume = make_box(
        "TailPlume",
        (6.8, -0.2, 0.0),
        (14.8, 3.4, 2.6),
        atlas,
        "mane_glow",
        pivot=(7.0, 1.5, 1.3),
        rot=(0.0, 0.0, 10.0),
        glow=215,
        children=[
            make_box("TailPlumeTip", (7.4, 0.6, 0.4), (13.2, 2.8, 2.2), atlas, "mane_glow", rot=(0.0, 0.0, 16.0), glow=230),
        ],
    )
    seg4 = make_box(
        "TailSeg4",
        (7.2, 0.3, 0.4),
        (15.2, 3.5, 3.2),
        atlas,
        jade_body,
        pivot=(7.4, 1.9, 1.8),
        children=[
            make_box("Fin4", (1.0, 3.1, 1.0), (7.0, 5.0, 1.8), atlas, "mane_glow", glow=190),
            tail_plume,
        ],
    )
    seg3 = make_box(
        "TailSeg3",
        (7.8, 0.2, 0.4),
        (16.2, 4.2, 4.2),
        atlas,
        jade_body,
        pivot=(8.0, 2.2, 2.3),
        children=[
            make_box("Fin3", (1.2, 3.8, 1.4), (7.4, 6.0, 2.4), atlas, "mane_glow", glow=185),
            seg4,
        ],
    )
    seg2 = make_box(
        "TailSeg2",
        (8.4, 0.2, 0.4),
        (17.2, 5.0, 5.2),
        atlas,
        jade_body,
        pivot=(8.6, 2.6, 2.8),
        children=[
            make_box("Fin2", (1.4, 4.6, 1.8), (7.8, 7.0, 3.0), atlas, "mane_glow", glow=180),
            make_leg("LegBL", 2.0, 4.2, +1),
            make_leg("LegBR", 2.0, -1.8, -1),
            seg3,
        ],
    )
    seg1 = make_box(
        "TailSeg1",
        (13.2, 0.3, 0.5),
        (22.6, 5.5, 6.3),
        atlas,
        jade_body,
        pivot=(13.6, 2.9, 3.4),
        children=[
            make_box("Fin1", (1.6, 5.0, 2.2), (8.2, 7.4, 3.6), atlas, "mane_glow", glow=180),
            seg2,
        ],
    )

    saddle = make_box(
        "Saddle",
        (2.4, 5.0, -0.3),
        (11.6, 6.6, 7.1),
        atlas,
        "leather",
        attachmentpoints=[
            {"code": "Rider", "posX": "4.6", "posY": "1.9", "posZ": "3.7", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("SaddlePommel", (0.2, 1.4, 1.4), (2.0, 3.4, 6.0), atlas, "leather", rot=(0.0, 0.0, -16.0)),
            make_box("SaddleCantle", (7.2, 1.4, 1.0), (9.2, 3.6, 6.4), atlas, "leather", rot=(0.0, 0.0, 18.0)),
            make_box("VialL", (4.0, -2.6, 6.8), (5.5, 0.2, 8.1), atlas, "vial_glow", glow=230),
            make_box("VialR", (4.0, -2.6, -0.7), (5.5, 0.2, 0.6), atlas, "vial_glow", glow=230),
        ],
    )

    body = make_box(
        "Body",
        (-7.0, 9.0, -3.4),
        (7.4, 14.6, 3.4),
        atlas,
        jade_body,
        pivot=(0.2, 11.8, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "7.2", "posY": "2.8", "posZ": "3.4", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("ChestStrap", (0.8, -0.4, -0.35), (2.8, 5.6, 7.15), atlas, "leather"),
            make_box("ChestBuckle", (0.5, 1.4, 6.8), (2.4, 3.0, 7.5), atlas, "brass"),
            make_leg("LegFL", 2.2, 5.6, +1),
            make_leg("LegFR", 2.2, -1.2, -1),
            saddle,
            neck,
            seg1,
        ],
    )

    animations = [
        make_anim("hover", 48, [
            (0,  {"Body": kf(oy=0.0, rz=4.0),  "Neck": kf(rz=-4.0), "TailSeg1": kf(ry=10.0, rz=-6.0),  "TailSeg2": kf(ry=-14.0, rz=8.0),  "TailSeg3": kf(ry=16.0, rz=4.0),  "TailSeg4": kf(ry=-12.0, rz=-6.0), "TailPlume": kf(ry=10.0)}),
            (12, {"Body": kf(oy=0.9, rz=-3.0), "Neck": kf(rz=4.0),  "TailSeg1": kf(ry=-8.0, rz=6.0),   "TailSeg2": kf(ry=12.0, rz=-6.0),  "TailSeg3": kf(ry=-14.0, rz=-6.0), "TailSeg4": kf(ry=14.0, rz=8.0),   "TailPlume": kf(ry=-12.0)}),
            (24, {"Body": kf(oy=0.2, rz=3.0),  "Neck": kf(rz=-3.0), "TailSeg1": kf(ry=-10.0, rz=-4.0), "TailSeg2": kf(ry=14.0, rz=6.0),   "TailSeg3": kf(ry=-16.0, rz=5.0),  "TailSeg4": kf(ry=12.0, rz=-5.0),  "TailPlume": kf(ry=-10.0)}),
            (36, {"Body": kf(oy=-0.7, rz=-4.0),"Neck": kf(rz=5.0),  "TailSeg1": kf(ry=8.0, rz=7.0),    "TailSeg2": kf(ry=-12.0, rz=-7.0), "TailSeg3": kf(ry=14.0, rz=-5.0),  "TailSeg4": kf(ry=-14.0, rz=7.0),  "TailPlume": kf(ry=12.0)}),
        ]),
        make_anim("fly", 32, [
            (0,  {"Body": kf(oy=-0.3, rz=6.0), "Neck": kf(rz=-6.0), "TailSeg1": kf(ry=14.0, rz=-10.0), "TailSeg2": kf(ry=-18.0, rz=12.0), "TailSeg3": kf(ry=20.0, rz=6.0),  "TailSeg4": kf(ry=-16.0, rz=-8.0), "TailPlume": kf(ry=16.0)}),
            (8,  {"Body": kf(oy=1.0, rz=-5.0), "Neck": kf(rz=6.0),  "TailSeg1": kf(ry=-12.0, rz=10.0), "TailSeg2": kf(ry=16.0, rz=-10.0), "TailSeg3": kf(ry=-18.0, rz=-8.0), "TailSeg4": kf(ry=18.0, rz=10.0),  "TailPlume": kf(ry=-18.0)}),
            (16, {"Body": kf(oy=0.3, rz=5.0),  "Neck": kf(rz=-5.0), "TailSeg1": kf(ry=-14.0, rz=-8.0), "TailSeg2": kf(ry=18.0, rz=10.0),  "TailSeg3": kf(ry=-20.0, rz=8.0),  "TailSeg4": kf(ry=16.0, rz=-8.0),  "TailPlume": kf(ry=-16.0)}),
            (24, {"Body": kf(oy=-0.8, rz=-5.0),"Neck": kf(rz=5.0),  "TailSeg1": kf(ry=12.0, rz=9.0),   "TailSeg2": kf(ry=-16.0, rz=-9.0), "TailSeg3": kf(ry=18.0, rz=-6.0),  "TailSeg4": kf(ry=-18.0, rz=9.0),  "TailPlume": kf(ry=18.0)}),
        ]),
        make_anim("hurt", 12, [
            (0, {"Body": kf()}),
            (5, {"Body": kf(oy=0.9, rz=-14.0), "Head": kf(rz=-16.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0, {"Body": kf()}),
            (14, {"Body": kf(oy=-7.5, rx=95.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "aurelung", [body], animations)
    out = ASSETS / "shapes" / "entity" / "aurelung.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 5. PRISM WYVERN (Crystalline Charcoal & Glowing Amethyst Wyvern)
# ---------------------------------------------------------------------------

def build_prismwyvern() -> dict[str, Any]:
    atlas = Atlas128("prismwyvern_v1")
    atlas.paint_tile("slate", 0, 0, (112, 108, 126), (54, 52, 68), "scales", accent=(168, 148, 212))
    atlas.paint_tile("slate_dark", 1, 0, (76, 72, 92), (34, 32, 46), "scales")
    atlas.paint_tile("belly", 2, 0, (186, 180, 198), (124, 118, 140), "scales")
    atlas.paint_tile("amethyst", 3, 0, (226, 174, 255), (126, 62, 206), "crystal")
    atlas.paint_tile("prism_glow", 4, 0, (246, 224, 255), (162, 98, 246), "glow")
    atlas.paint_tile("eye_violet", 5, 0, (246, 158, 255), (146, 36, 214), "eye_dragon")
    atlas.paint_tile("leather", 6, 0, (144, 88, 52), (76, 44, 26), "leather")
    atlas.paint_tile("talon", 7, 0, (186, 118, 232), (74, 38, 112), "crystal")
    atlas.save(ASSETS / "textures" / "entity" / "prismwyvern.png")

    wyv_body = {"north": "slate", "east": "slate", "south": "slate", "west": "slate", "up": "slate_dark", "down": "belly"}

    def make_crystal_wing(side: str, sign: int) -> dict[str, Any]:
        # Children are relative to parent's `from`:
        # Left (+1): parent extends +Z from attach, so outer joint is at +length;
        # Right (-1): parent extends from (attach - length) to attach, so outer joint is at child z=0!
        if sign > 0:
            z0, z1, p1 = 7.4, 19.4, 7.6
            m0, m1, p2 = 11.4, 23.4, 11.8
            t0, t1, p3 = 11.4, 21.4, 11.8
        else:
            z0, z1, p1 = -12.0, 0.0, -0.2
            m0, m1, p2 = -11.6, 0.4, 0.2
            t0, t1, p3 = -9.6, 0.4, 0.2

        return make_box(
            f"Wing{side}_Inner",
            (1.6, 3.6, z0),
            (8.6, 5.2, z1),
            atlas,
            "slate_dark",
            pivot=(3.4, 4.4, p1),
            rot=(-sign * 14.0, sign * 6.0, 0.0),
            children=[
                make_box(f"Wing{side}_Prism1", (1.8, -0.3, 0.8), (9.4, 0.9, 11.2), atlas, "amethyst", glow=200),
                make_box(
                    f"Wing{side}_Mid",
                    (0.4, 0.1, m0),
                    (6.8, 1.4, m1),
                    atlas,
                    "slate_dark",
                    pivot=(2.4, 0.8, p2),
                    rot=(-sign * 10.0, sign * 10.0, 0.0),
                    children=[
                        make_box(f"Wing{side}_Prism2", (1.6, -0.25, 0.6), (10.6, 0.85, 11.4), atlas, "prism_glow", glow=215),
                        make_box(
                            f"Wing{side}_Tip",
                            (0.6, 0.1, t0),
                            (7.8, 1.0, t1),
                            atlas,
                            "prism_glow",
                            pivot=(2.0, 0.55, p3),
                            rot=(sign * 8.0, sign * 14.0, 0.0),
                            glow=225,
                        ),
                    ],
                ),
            ],
        )

    head = make_box(
        "Head",
        (-5.2, 2.2, -0.4),
        (1.4, 6.2, 4.8),
        atlas,
        wyv_body,
        pivot=(0.8, 3.6, 2.2),
        rot=(0.0, 0.0, 22.0),
        children=[
            make_box("Snout", (-3.8, 0.6, 0.7), (0.6, 3.1, 4.5), atlas, "slate"),
            make_box("Jaw", (-3.2, -0.3, 1.0), (1.0, 0.9, 4.2), atlas, "belly"),
            make_box("EyeL", (0.2, 2.0, 4.75), (2.0, 3.1, 5.35), atlas, "eye_violet", glow=230),
            make_box("EyeR", (0.2, 2.0, -0.15), (2.0, 3.1, 0.45), atlas, "eye_violet", glow=230),
            make_box("HornL", (3.0, 3.2, 3.6), (4.3, 7.6, 4.9), atlas, "prism_glow", pivot=(3.6, 3.5, 4.2), rot=(18.0, 0.0, 42.0), glow=220),
            make_box("HornR", (3.0, 3.2, 0.3), (4.3, 7.6, 1.6), atlas, "prism_glow", pivot=(3.6, 3.5, 1.0), rot=(-18.0, 0.0, 42.0), glow=220),
            make_box("CrownShard", (1.6, 3.6, 1.9), (4.8, 6.2, 3.3), atlas, "amethyst", rot=(0.0, 0.0, 32.0), glow=215),
        ],
    )

    neck = make_box(
        "Neck",
        (-5.2, 2.2, 1.5),
        (1.8, 7.0, 5.9),
        atlas,
        wyv_body,
        pivot=(1.2, 3.2, 3.7),
        rot=(0.0, 0.0, -24.0),
        children=[
            make_box("NeckCrystal", (3.2, 2.2, 1.5), (5.8, 5.4, 2.9), atlas, "amethyst", rot=(0.0, 0.0, 26.0), glow=210),
            head,
        ],
    )

    tail = make_box(
        "Tail1",
        (13.6, 1.4, 1.6),
        (21.4, 4.8, 5.8),
        atlas,
        wyv_body,
        pivot=(14.0, 3.1, 3.7),
        children=[
            make_box(
                "Tail2",
                (7.4, 0.4, 0.6),
                (14.6, 3.0, 3.6),
                atlas,
                wyv_body,
                pivot=(7.6, 1.7, 2.1),
                children=[
                    make_box(
                        "Tail3",
                        (6.8, 0.3, 0.5),
                        (13.4, 2.3, 2.5),
                        atlas,
                        "slate_dark",
                        pivot=(7.0, 1.3, 1.5),
                        children=[
                            make_box("TailCrystal", (6.2, -0.3, -0.3), (11.2, 2.4, 2.3), atlas, "prism_glow", rot=(0.0, 0.0, 14.0), glow=230),
                            make_box("TailCrystalUp", (6.6, 1.4, 0.3), (9.8, 4.2, 1.7), atlas, "amethyst", rot=(0.0, 0.0, 36.0), glow=220),
                        ],
                    )
                ],
            )
        ],
    )

    saddle = make_box(
        "Saddle",
        (2.8, 5.4, 0.2),
        (11.4, 7.0, 7.2),
        atlas,
        "leather",
        attachmentpoints=[
            {"code": "Rider", "posX": "4.2", "posY": "1.9", "posZ": "3.5", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("SaddleBack", (6.8, 1.4, 1.0), (8.6, 3.4, 6.0), atlas, "leather", rot=(0.0, 0.0, 16.0)),
        ],
    )

    body = make_box(
        "Body",
        (-7.0, 8.2, -3.7),
        (7.4, 14.0, 3.7),
        atlas,
        wyv_body,
        pivot=(0.2, 11.1, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "7.2", "posY": "2.9", "posZ": "3.7", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("BackShard1", (1.2, 5.4, 2.8), (4.0, 8.2, 4.6), atlas, "amethyst", rot=(0.0, 0.0, 28.0), glow=215),
            make_box("BackShard2", (10.6, 5.2, 2.9), (13.4, 7.8, 4.5), atlas, "prism_glow", rot=(0.0, 0.0, 34.0), glow=215),
            make_box("LegFL", (1.8, -3.2, 5.6), (4.8, 2.0, 8.0), atlas, "slate_dark", rot=(12.0, 0.0, 28.0), children=[make_box("TalonFL", (-0.8, -1.2, 0.2), (2.4, 0.4, 2.2), atlas, "talon", glow=160)]),
            make_box("LegFR", (1.8, -3.2, -0.6), (4.8, 2.0, 1.8), atlas, "slate_dark", rot=(-12.0, 0.0, 28.0), children=[make_box("TalonFR", (-0.8, -1.2, 0.2), (2.4, 0.4, 2.2), atlas, "talon", glow=160)]),
            make_box("LegBL", (9.6, -3.2, 5.4), (12.8, 2.2, 7.8), atlas, "slate_dark", rot=(12.0, 0.0, 32.0), children=[make_box("TalonBL", (-0.8, -1.2, 0.2), (2.4, 0.4, 2.2), atlas, "talon", glow=160)]),
            make_box("LegBR", (9.6, -3.2, -0.4), (12.8, 2.2, 2.0), atlas, "slate_dark", rot=(-12.0, 0.0, 32.0), children=[make_box("TalonBR", (-0.8, -1.2, 0.2), (2.4, 0.4, 2.2), atlas, "talon", glow=160)]),
            make_crystal_wing("L", +1),
            make_crystal_wing("R", -1),
            saddle,
            neck,
            tail,
        ],
    )

    animations = [
        make_anim("hover", 40, [
            (0,  {"Body": kf(oy=0.0),  "WingL_Inner": kf(rx=-16.0), "WingL_Mid": kf(rx=-10.0), "WingL_Tip": kf(rx=8.0),   "WingR_Inner": kf(rx=16.0),  "WingR_Mid": kf(rx=10.0),  "WingR_Tip": kf(rx=-8.0),  "Tail1": kf(rz=5.0)}),
            (10, {"Body": kf(oy=0.8),  "WingL_Inner": kf(rx=14.0),  "WingL_Mid": kf(rx=-14.0), "WingL_Tip": kf(rx=-12.0), "WingR_Inner": kf(rx=-14.0), "WingR_Mid": kf(rx=14.0),  "WingR_Tip": kf(rx=12.0),  "Tail1": kf(rz=-4.0)}),
            (20, {"Body": kf(oy=0.2),  "WingL_Inner": kf(rx=24.0),  "WingL_Mid": kf(rx=12.0),  "WingL_Tip": kf(rx=-14.0), "WingR_Inner": kf(rx=-24.0), "WingR_Mid": kf(rx=-12.0), "WingR_Tip": kf(rx=14.0),  "Tail1": kf(rz=-7.0)}),
            (30, {"Body": kf(oy=-0.5), "WingL_Inner": kf(rx=-4.0),  "WingL_Mid": kf(rx=14.0),  "WingL_Tip": kf(rx=14.0),  "WingR_Inner": kf(rx=4.0),   "WingR_Mid": kf(rx=-14.0), "WingR_Tip": kf(rx=-14.0), "Tail1": kf(rz=3.0)}),
        ]),
        make_anim("fly", 28, [
            (0,  {"Body": kf(oy=-0.3, rz=5.0), "WingL_Inner": kf(rx=-24.0), "WingL_Mid": kf(rx=-14.0), "WingL_Tip": kf(rx=10.0),  "WingR_Inner": kf(rx=24.0),  "WingR_Mid": kf(rx=14.0),  "WingR_Tip": kf(rx=-10.0)}),
            (7,  {"Body": kf(oy=0.9, rz=2.0),  "WingL_Inner": kf(rx=16.0),  "WingL_Mid": kf(rx=-18.0), "WingL_Tip": kf(rx=-16.0), "WingR_Inner": kf(rx=-16.0), "WingR_Mid": kf(rx=18.0),  "WingR_Tip": kf(rx=16.0)}),
            (14, {"Body": kf(oy=0.3, rz=6.0),  "WingL_Inner": kf(rx=28.0),  "WingL_Mid": kf(rx=16.0),  "WingL_Tip": kf(rx=-14.0), "WingR_Inner": kf(rx=-28.0), "WingR_Mid": kf(rx=-16.0), "WingR_Tip": kf(rx=14.0)}),
            (21, {"Body": kf(oy=-0.5, rz=7.0), "WingL_Inner": kf(rx=-8.0),  "WingL_Mid": kf(rx=16.0),  "WingL_Tip": kf(rx=18.0),  "WingR_Inner": kf(rx=8.0),   "WingR_Mid": kf(rx=-16.0), "WingR_Tip": kf(rx=-18.0)}),
        ]),
        make_anim("hurt", 12, [
            (0, {"Body": kf()}),
            (5, {"Body": kf(oy=0.8, rz=-12.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0, {"Body": kf()}),
            (14, {"Body": kf(oy=-7.0, rx=160.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "prismwyvern", [body], animations)
    out = ASSETS / "shapes" / "entity" / "prismwyvern.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 6. LUMENMOTH (Giant Velvety Emerald & Gold Canopy Glider Moth)
# ---------------------------------------------------------------------------

def build_lumenmoth() -> dict[str, Any]:
    atlas = Atlas128("lumenmoth_v1")
    atlas.paint_tile("fluff", 0, 0, (244, 236, 206), (196, 184, 146), "fur")
    atlas.paint_tile("sage", 1, 0, (154, 188, 152), (88, 124, 92), "fur")
    atlas.paint_tile("wing_teal", 2, 0, (112, 184, 166), (48, 108, 102), "moth_wing", accent=(214, 174, 92))
    atlas.paint_tile("wing_pale", 3, 0, (206, 224, 186), (132, 168, 142), "moth_wing", accent=(218, 178, 94))
    atlas.paint_tile("eyespot", 4, 0, (254, 224, 114), (206, 134, 34), "glow")
    atlas.paint_tile("antenna", 5, 0, (236, 186, 86), (146, 98, 34), "fur")
    atlas.paint_tile("eye_moth", 6, 0, (66, 82, 58), (18, 22, 16), "eye_moth")
    atlas.paint_tile("leather", 7, 0, (146, 92, 52), (78, 44, 24), "leather")
    atlas.save(ASSETS / "textures" / "entity" / "lumenmoth.png")

    def make_antenna(side: str, z_pos: float, sign: int) -> dict[str, Any]:
        return make_box(
            f"Antenna{side}_Base",
            (0.2, 3.2, z_pos),
            (1.2, 7.6, z_pos + 1.4),
            atlas,
            "antenna",
            pivot=(0.7, 3.4, z_pos + 0.7),
            rot=(sign * 26.0, -sign * 14.0, -24.0),
            children=[
                make_box(f"Antenna{side}_Tip", (-0.2, 4.1, -0.3), (1.1, 7.8, 1.8), atlas, "antenna", pivot=(0.5, 4.3, 0.7), rot=(sign * 14.0, 0.0, -16.0)),
            ],
        )

    def make_forewing(side: str, sign: int) -> dict[str, Any]:
        if sign > 0:
            z0, z1, p1 = 7.6, 21.6, 7.8
            o0, o1, p2 = 13.4, 26.0, 13.6
        else:
            z0, z1, p1 = -14.0, 0.0, -0.2
            o0, o1, p2 = -12.0, 0.6, 0.2
        return make_box(
            f"Wing{side}_Inner",
            (-1.2, 3.4, z0),
            (8.6, 4.4, z1),
            atlas,
            "wing_teal",
            pivot=(2.6, 3.9, p1),
            rot=(-sign * 14.0, sign * 6.0, 0.0),
            children=[
                make_box(
                    f"Wing{side}_Outer",
                    (-1.4, -0.1, o0),
                    (8.4, 0.85, o1),
                    atlas,
                    "wing_pale",
                    pivot=(2.4, 0.4, p2),
                    rot=(-sign * 10.0, sign * 12.0, 0.0),
                    children=[
                        make_box(f"EyeSpot{side}", (2.4, -0.12, 4.2), (5.8, 1.0, 8.0), atlas, "eyespot", glow=225),
                    ],
                ),
            ],
        )

    def make_hindwing(side: str, sign: int) -> dict[str, Any]:
        if sign > 0:
            z0, z1, p = 7.2, 21.7, 7.4
            sp0, sp1 = 6.2, 9.2
        else:
            z0, z1, p = -14.1, 0.4, 0.2
            sp0, sp1 = 5.3, 8.3
        return make_box(
            f"HindWing{side}",
            (7.4, 2.8, z0),
            (16.2, 3.6, z1),
            atlas,
            "wing_pale",
            pivot=(8.2, 3.2, p),
            rot=(-sign * 6.0, sign * 18.0, 0.0),
            children=[
                make_box(f"HindSpot{side}", (2.8, -0.1, sp0), (5.6, 0.9, sp1), atlas, "eyespot", glow=210),
            ],
        )

    head = make_box(
        "Head",
        (-4.2, 0.8, 1.5),
        (0.6, 5.2, 6.1),
        atlas,
        "fluff",
        pivot=(0.2, 2.8, 3.8),
        children=[
            make_box("EyeL", (-0.5, 1.1, 3.8), (1.7, 3.3, 5.0), atlas, "eye_moth", glow=165),
            make_box("EyeR", (-0.5, 1.1, -0.4), (1.7, 3.3, 0.8), atlas, "eye_moth", glow=165),
            make_antenna("L", 3.1, +1),
            make_antenna("R", 0.1, -1),
        ],
    )

    abdomen = make_box(
        "Abdomen",
        (10.6, 0.6, 1.0),
        (20.4, 5.4, 6.6),
        atlas,
        {"north": "sage", "east": "sage", "south": "sage", "west": "sage", "up": "sage", "down": "eyespot"},
        pivot=(11.0, 3.0, 3.8),
        rot=(0.0, 0.0, 8.0),
        glow={"down": 180},
        children=[
            make_box("AbdomenTip", (9.4, 0.7, 0.9), (13.6, 4.1, 4.7), atlas, "fluff", rot=(0.0, 0.0, 8.0)),
        ],
    )

    saddle = make_box(
        "Saddle",
        (2.4, 5.6, 0.6),
        (9.4, 7.0, 7.0),
        atlas,
        "leather",
        attachmentpoints=[
            {"code": "Rider", "posX": "3.5", "posY": "1.8", "posZ": "3.2", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
    )

    body = make_box(
        "Body",
        (-5.4, 8.2, -3.8),
        (5.8, 14.2, 3.8),
        atlas,
        "fluff",
        pivot=(0.2, 11.2, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "5.6", "posY": "3.0", "posZ": "3.8", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("FluffCollar", (-1.0, -0.4, -0.5), (3.4, 6.4, 8.1), atlas, "fluff"),
            make_box("Leg1L", (1.6, -2.6, 5.2), (3.0, 0.6, 6.6), atlas, "sage", rot=(14.0, 0.0, -18.0)),
            make_box("Leg1R", (1.6, -2.6, 1.0), (3.0, 0.6, 2.4), atlas, "sage", rot=(-14.0, 0.0, -18.0)),
            make_box("Leg2L", (4.8, -2.8, 5.2), (6.2, 0.6, 6.6), atlas, "sage", rot=(14.0, 0.0, 12.0)),
            make_box("Leg2R", (4.8, -2.8, 1.0), (6.2, 0.6, 2.4), atlas, "sage", rot=(-14.0, 0.0, 12.0)),
            make_box("Leg3L", (7.8, -2.6, 5.0), (9.2, 0.6, 6.4), atlas, "sage", rot=(14.0, 0.0, 26.0)),
            make_box("Leg3R", (7.8, -2.6, 1.2), (9.2, 0.6, 2.6), atlas, "sage", rot=(-14.0, 0.0, 26.0)),
            make_forewing("L", +1),
            make_forewing("R", -1),
            make_hindwing("L", +1),
            make_hindwing("R", -1),
            saddle,
            head,
            abdomen,
        ],
    )

    animations = [
        make_anim("hover", 44, [
            (0,  {"Body": kf(oy=0.0),  "WingL_Inner": kf(rx=-18.0), "WingL_Outer": kf(rx=-10.0), "WingR_Inner": kf(rx=18.0),  "WingR_Outer": kf(rx=10.0),  "HindWingL": kf(rx=-12.0), "HindWingR": kf(rx=12.0)}),
            (11, {"Body": kf(oy=0.7),  "WingL_Inner": kf(rx=14.0),  "WingL_Outer": kf(rx=-12.0), "WingR_Inner": kf(rx=-14.0), "WingR_Outer": kf(rx=12.0),  "HindWingL": kf(rx=10.0),  "HindWingR": kf(rx=-10.0)}),
            (22, {"Body": kf(oy=0.2),  "WingL_Inner": kf(rx=24.0),  "WingL_Outer": kf(rx=12.0),  "WingR_Inner": kf(rx=-24.0), "WingR_Outer": kf(rx=-12.0), "HindWingL": kf(rx=18.0),  "HindWingR": kf(rx=-18.0)}),
            (33, {"Body": kf(oy=-0.5), "WingL_Inner": kf(rx=-6.0),  "WingL_Outer": kf(rx=12.0),  "WingR_Inner": kf(rx=6.0),   "WingR_Outer": kf(rx=-12.0), "HindWingL": kf(rx=-4.0),  "HindWingR": kf(rx=4.0)}),
        ]),
        make_anim("fly", 30, [
            (0,  {"Body": kf(oy=-0.2, rz=4.0), "WingL_Inner": kf(rx=-26.0), "WingL_Outer": kf(rx=-14.0), "WingR_Inner": kf(rx=26.0),  "WingR_Outer": kf(rx=14.0),  "HindWingL": kf(rx=-18.0), "HindWingR": kf(rx=18.0)}),
            (8,  {"Body": kf(oy=0.9, rz=2.0),  "WingL_Inner": kf(rx=18.0),  "WingL_Outer": kf(rx=-16.0), "WingR_Inner": kf(rx=-18.0), "WingR_Outer": kf(rx=16.0),  "HindWingL": kf(rx=14.0),  "HindWingR": kf(rx=-14.0)}),
            (15, {"Body": kf(oy=0.3, rz=5.0),  "WingL_Inner": kf(rx=30.0),  "WingL_Outer": kf(rx=16.0),  "WingR_Inner": kf(rx=-30.0), "WingR_Outer": kf(rx=-16.0), "HindWingL": kf(rx=24.0),  "HindWingR": kf(rx=-24.0)}),
            (23, {"Body": kf(oy=-0.5, rz=6.0), "WingL_Inner": kf(rx=-8.0),  "WingL_Outer": kf(rx=16.0),  "WingR_Inner": kf(rx=8.0),   "WingR_Outer": kf(rx=-16.0), "HindWingL": kf(rx=-6.0),  "HindWingR": kf(rx=6.0)}),
        ]),
        make_anim("hurt", 12, [
            (0, {"Body": kf()}),
            (5, {"Body": kf(oy=0.7, rz=-12.0)}),
            (11, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0, {"Body": kf()}),
            (14, {"Body": kf(oy=-7.0, rx=165.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "lumenmoth", [body], animations)
    out = ASSETS / "shapes" / "entity" / "lumenmoth.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc
