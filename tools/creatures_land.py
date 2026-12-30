"""Wave 2 Land & Amphibious Creature Builders:
  7. kilndrake   - Heavy basalt & molten-ember forge drake (Pyroclastic / Kiln)
  8. tidehound   - Sleek sea-teal & coral-finned coastal hound (Tidal / Haline)
  9. mossback    - Armored rhino-horned living-garden forest tortoise (Lumen / Sylvan)
"""
from __future__ import annotations

import json
from typing import Any

from shape_kit import ASSETS, Atlas128, kf, make_anim, make_box, make_shape_doc


# ---------------------------------------------------------------------------
# 7. KILN DRAKE (Heavy Basalt & Molten-Ember Forge Drake)
# ---------------------------------------------------------------------------

def build_kilndrake() -> dict[str, Any]:
    atlas = Atlas128("kilndrake_v1")
    atlas.paint_tile("basalt", 0, 0, (98, 86, 82), (42, 34, 34), "magma", accent=(238, 126, 36))
    atlas.paint_tile("basalt_dark", 1, 0, (68, 58, 56), (26, 22, 22), "scales")
    atlas.paint_tile("ember_glow", 2, 0, (255, 206, 82), (232, 86, 18), "glow")
    atlas.paint_tile("wing_ember", 3, 0, (254, 186, 72), (196, 72, 20), "gradient_v")
    atlas.paint_tile("iron_plate", 4, 0, (124, 108, 98), (56, 48, 44), "metal", accent=(212, 124, 52))
    atlas.paint_tile("horn_ember", 5, 0, (246, 134, 38), (52, 34, 28), "gradient_v")
    atlas.paint_tile("eye_fire", 6, 0, (255, 226, 98), (228, 72, 14), "eye_dragon")
    atlas.paint_tile("leather", 7, 0, (132, 78, 44), (66, 36, 20), "leather")
    atlas.save(ASSETS / "textures" / "entity" / "kilndrake.png")

    drake_body = {"north": "basalt", "east": "basalt", "south": "basalt", "west": "basalt", "up": "basalt_dark", "down": "ember_glow"}

    def make_leg(name: str, x_pos: float, z_pos: float) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -6.2, z_pos),
            (x_pos + 3.8, 1.4, z_pos + 3.4),
            atlas,
            "basalt",
            pivot=(x_pos + 1.9, 1.0, z_pos + 1.7),
            children=[
                make_box(f"{name}_Vambrace", (-0.2, 1.8, -0.2), (4.0, 4.4, 3.6), atlas, "iron_plate"),
                make_box(f"{name}_Claw", (-1.2, 0.0, 0.2), (3.8, 1.6, 3.2), atlas, "basalt_dark"),
            ],
        )

    def make_folded_wing(side: str, sign: int) -> dict[str, Any]:
        if sign > 0:
            z0, z1, p = 9.8, 15.0, 10.0
        else:
            z0, z1, p = -5.2, 0.0, -0.2
        return make_box(
            f"Wing{side}_Inner",
            (2.2, 4.0, z0),
            (11.6, 6.2, z1),
            atlas,
            "basalt_dark",
            pivot=(3.2, 5.0, p),
            rot=(-sign * 34.0, sign * 24.0, 18.0),
            children=[
                make_box(f"Wing{side}_Membrane", (1.2, -3.6, 0.4), (10.8, 1.4, 4.6), atlas, "wing_ember", glow=215),
                make_box(
                    f"Wing{side}_Tip",
                    (8.4, -2.0, 0.3),
                    (16.6, 2.2, 4.7),
                    atlas,
                    "wing_ember",
                    pivot=(8.8, 0.4, 2.5),
                    rot=(-sign * 12.0, sign * 16.0, 12.0),
                    glow=220,
                ),
            ],
        )

    head = make_box(
        "Head",
        (-5.6, 1.4, -0.4),
        (1.6, 6.2, 5.6),
        atlas,
        "basalt",
        pivot=(1.0, 3.4, 2.6),
        rot=(0.0, 0.0, 14.0),
        children=[
            make_box("Snout", (-3.8, 0.8, 0.6), (0.8, 3.8, 5.4), atlas, "basalt_dark"),
            make_box("JawEmber", (-3.4, -0.3, 0.9), (1.0, 1.0, 5.1), atlas, "ember_glow", glow=235),
            make_box("EyeL", (0.2, 2.4, 5.55), (2.2, 3.7, 6.15), atlas, "eye_fire", glow=240),
            make_box("EyeR", (0.2, 2.4, -0.15), (2.2, 3.7, 0.45), atlas, "eye_fire", glow=240),
            make_box("HornL", (3.2, 3.6, 4.1), (4.6, 8.2, 5.5), atlas, "horn_ember", pivot=(3.9, 3.8, 4.8), rot=(16.0, 0.0, 40.0), glow=190),
            make_box("HornR", (3.2, 3.6, 0.5), (4.6, 8.2, 1.9), atlas, "horn_ember", pivot=(3.9, 3.8, 1.2), rot=(-16.0, 0.0, 40.0), glow=190),
        ],
    )

    neck = make_box(
        "Neck",
        (-4.8, 2.4, 2.3),
        (2.4, 7.6, 7.5),
        atlas,
        {"north": "basalt", "east": "basalt", "south": "basalt", "west": "ember_glow", "up": "basalt_dark", "down": "ember_glow"},
        pivot=(1.8, 3.8, 4.9),
        rot=(0.0, 0.0, -16.0),
        glow={"west": 230, "down": 230},
        children=[head],
    )

    tail = make_box(
        "Tail1",
        (14.8, 1.4, 2.2),
        (22.4, 5.8, 7.6),
        atlas,
        drake_body,
        pivot=(15.2, 3.6, 4.9),
        children=[
            make_box(
                "Tail2",
                (7.2, 0.4, 0.7),
                (14.4, 3.8, 4.7),
                atlas,
                drake_body,
                pivot=(7.4, 2.1, 2.7),
                children=[
                    make_box(
                        "Tail3",
                        (6.8, 0.4, 0.6),
                        (13.4, 2.8, 3.4),
                        atlas,
                        "basalt_dark",
                        pivot=(7.0, 1.6, 2.0),
                        children=[
                            make_box("TailSpike", (6.2, 0.0, 0.2), (10.6, 2.6, 2.6), atlas, "horn_ember", rot=(0.0, 0.0, 18.0), glow=210),
                        ],
                    )
                ],
            )
        ],
    )

    body = make_box(
        "Body",
        (-7.8, 6.2, -4.9),
        (7.8, 13.8, 4.9),
        atlas,
        drake_body,
        pivot=(0.0, 10.0, 0.0),
        glow={"down": 240},
        attachmentpoints=[
            {"code": "Center", "posX": "7.8", "posY": "3.8", "posZ": "4.9", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("FurnaceChest", (-0.6, 0.4, 1.4), (3.4, 5.2, 8.4), atlas, "ember_glow", glow=240),
            make_box("ChestHarness", (1.2, -0.3, -0.3), (4.6, 7.2, 10.1), atlas, "iron_plate"),
            make_box("Saddle", (4.8, 7.2, 1.2), (12.4, 8.6, 8.6), atlas, "leather",
                attachmentpoints=[{"code": "Rider", "posX": "3.9", "posY": "1.7", "posZ": "3.7", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}],
                children=[
                    make_box("SaddlePommel", (0.2, 1.0, 1.4), (1.8, 2.9, 6.0), atlas, "leather", rot=(0.0, 0.0, -14.0)),
                    make_box("SaddleCantle", (6.0, 1.0, 1.1), (7.6, 3.1, 6.3), atlas, "leather", rot=(0.0, 0.0, 16.0)),
                ]),
            make_box("EmberVentL", (1.8, 3.8, 9.6), (5.2, 5.8, 10.3), atlas, "ember_glow", glow=235),
            make_box("EmberVentR", (1.8, 3.8, -0.5), (5.2, 5.8, 0.2), atlas, "ember_glow", glow=235),
            make_box("BackRidge1", (1.4, 7.2, 3.8), (4.6, 9.4, 6.0), atlas, "basalt_dark", rot=(0.0, 0.0, 18.0)),
            make_box("BackRidge2", (12.4, 6.8, 3.9), (15.2, 9.0, 5.9), atlas, "basalt_dark", rot=(0.0, 0.0, 22.0)),
            make_leg("LegFL", 1.2, 7.2),
            make_leg("LegFR", 1.2, -0.8),
            make_leg("LegBL", 10.6, 7.0),
            make_leg("LegBR", 10.6, -0.6),
            make_folded_wing("L", +1),
            make_folded_wing("R", -1),
            neck,
            tail,
        ],
    )

    animations = [
        make_anim("idle", 48, [
            (0,  {"Body": kf(oy=0.0),   "Head": kf(rz=0.0),  "WingL_Inner": kf(rx=0.0),  "WingR_Inner": kf(rx=0.0),  "Tail1": kf(ry=4.0)}),
            (24, {"Body": kf(oy=-0.25), "Head": kf(rz=3.0),  "WingL_Inner": kf(rx=-4.0), "WingR_Inner": kf(rx=4.0),  "Tail1": kf(ry=-4.0)}),
        ]),
        make_anim("walk", 28, [
            (0,  {"Body": kf(oy=0.2),  "LegFL": kf(rz=-22.0), "LegBR": kf(rz=-22.0), "LegFR": kf(rz=20.0),  "LegBL": kf(rz=20.0),  "Tail1": kf(ry=-8.0)}),
            (7,  {"Body": kf(oy=-0.2), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0)}),
            (14, {"Body": kf(oy=0.2),  "LegFL": kf(rz=20.0),  "LegBR": kf(rz=20.0),  "LegFR": kf(rz=-22.0), "LegBL": kf(rz=-22.0), "Tail1": kf(ry=8.0)}),
            (21, {"Body": kf(oy=-0.2), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0)}),
        ]),
        make_anim("run", 18, [
            (0,  {"Body": kf(oy=0.6, rz=-4.0), "LegFL": kf(rz=-34.0), "LegFR": kf(rz=-28.0), "LegBL": kf(rz=32.0),  "LegBR": kf(rz=26.0),  "WingL_Inner": kf(rx=-12.0), "WingR_Inner": kf(rx=12.0)}),
            (9,  {"Body": kf(oy=-0.3, rz=4.0), "LegFL": kf(rz=32.0),  "LegFR": kf(rz=26.0),  "LegBL": kf(rz=-34.0), "LegBR": kf(rz=-28.0), "WingL_Inner": kf(rx=6.0),   "WingR_Inner": kf(rx=-6.0)}),
        ]),
        make_anim("sit", 40, [
            (0,  {"Body": kf(oy=-3.4, rz=8.0), "LegFL": kf(rz=-12.0), "LegFR": kf(rz=-12.0), "LegBL": kf(rz=-55.0), "LegBR": kf(rz=-55.0), "Head": kf(rz=-6.0), "Tail1": kf(ry=14.0)}),
            (20, {"Body": kf(oy=-3.6, rz=8.0), "LegFL": kf(rz=-12.0), "LegFR": kf(rz=-12.0), "LegBL": kf(rz=-55.0), "LegBR": kf(rz=-55.0), "Head": kf(rz=-3.0), "Tail1": kf(ry=18.0)}),
        ]),
        make_anim("hurt", 10, [
            (0, {"Body": kf()}),
            (4, {"Body": kf(oy=0.5, rz=-10.0)}),
            (9, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0, {"Body": kf()}),
            (14, {"Body": kf(oy=-5.2, rx=85.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "kilndrake", [body], animations)
    out = ASSETS / "shapes" / "entity" / "kilndrake.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 8. TIDEHOUND (Sleek Sea-Teal & Coral-Finned Amphibious Coastal Hound)
# ---------------------------------------------------------------------------

def build_tidehound() -> dict[str, Any]:
    atlas = Atlas128("tidehound_v1")
    atlas.paint_tile("teal", 0, 0, (74, 178, 192), (24, 98, 122), "scales", accent=(144, 232, 238))
    atlas.paint_tile("teal_deep", 1, 0, (44, 132, 152), (16, 62, 84), "scales")
    atlas.paint_tile("belly", 2, 0, (238, 234, 218), (186, 184, 168), "fur")
    atlas.paint_tile("coral", 3, 0, (242, 114, 108), (168, 44, 52), "gradient_v")
    atlas.paint_tile("aqua_fin", 4, 0, (124, 246, 248), (38, 178, 196), "glow")
    atlas.paint_tile("eye_sea", 5, 0, (132, 248, 246), (22, 134, 164), "eye_dragon")
    atlas.paint_tile("leather", 6, 0, (144, 90, 52), (76, 44, 24), "leather")
    atlas.save(ASSETS / "textures" / "entity" / "tidehound.png")

    hound_body = {"north": "teal", "east": "teal", "south": "teal", "west": "teal", "up": "teal_deep", "down": "belly"}

    def make_leg(name: str, x_pos: float, z_pos: float) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -5.4, z_pos),
            (x_pos + 2.2, 0.8, z_pos + 2.1),
            atlas,
            "teal",
            pivot=(x_pos + 1.1, 0.5, z_pos + 1.05),
            children=[
                make_box(f"{name}_WebPaw", (-1.1, 0.0, -0.35), (2.4, 0.9, 2.45), atlas, "coral"),
            ],
        )

    head = make_box(
        "Head",
        (-4.2, 1.4, -0.3),
        (1.2, 4.8, 3.9),
        atlas,
        hound_body,
        pivot=(0.6, 2.8, 1.8),
        rot=(0.0, 0.0, 18.0),
        children=[
            make_box("Snout", (-3.2, 0.4, 0.6), (0.6, 2.5, 3.6), atlas, hound_body),
            make_box("EyeL", (0.2, 1.6, 3.85), (1.7, 2.6, 4.35), atlas, "eye_sea", glow=215),
            make_box("EyeR", (0.2, 1.6, -0.15), (1.7, 2.6, 0.35), atlas, "eye_sea", glow=215),
            make_box("HeadCrest", (1.6, 2.8, 1.6), (6.4, 6.2, 2.6), atlas, "coral", rot=(0.0, 0.0, 26.0)),
            make_box("HeadCrestGlow", (2.2, 3.4, 1.75), (5.6, 5.2, 2.45), atlas, "aqua_fin", rot=(0.0, 0.0, 26.0), glow=195),
            make_box("EarL", (2.4, 1.2, 3.8), (5.2, 3.6, 5.2), atlas, "coral", pivot=(2.6, 2.4, 4.0), rot=(20.0, -24.0, 10.0)),
            make_box("EarR", (2.4, 1.2, -1.0), (5.2, 3.6, 0.4), atlas, "coral", pivot=(2.6, 2.4, 0.2), rot=(-20.0, 24.0, 10.0)),
        ],
    )

    neck = make_box(
        "Neck",
        (-3.6, 2.0, 1.4),
        (1.6, 5.8, 5.0),
        atlas,
        hound_body,
        pivot=(1.0, 2.8, 3.2),
        rot=(0.0, 0.0, -22.0),
        children=[
            make_box("NeckFin", (2.8, 1.8, 1.3), (6.2, 5.4, 2.3), atlas, "coral", rot=(0.0, 0.0, 18.0)),
            head,
        ],
    )

    tail = make_box(
        "Tail1",
        (11.8, 1.4, 1.6),
        (17.6, 4.2, 4.8),
        atlas,
        hound_body,
        pivot=(12.2, 2.8, 3.2),
        children=[
            make_box(
                "Tail2",
                (5.4, 0.3, 0.4),
                (10.8, 2.5, 2.8),
                atlas,
                hound_body,
                pivot=(5.6, 1.4, 1.6),
                children=[
                    make_box(
                        "Tail3",
                        (5.0, 0.2, 0.4),
                        (9.8, 2.0, 2.0),
                        atlas,
                        "teal_deep",
                        pivot=(5.2, 1.1, 1.2),
                        children=[
                            make_box("TailFin", (4.4, -1.4, 0.3), (9.6, 3.6, 1.3), atlas, "coral", rot=(0.0, 0.0, 8.0)),
                            make_box("TailFinGlow", (5.2, -0.4, 0.45), (8.8, 2.4, 1.15), atlas, "aqua_fin", glow=200),
                        ],
                    )
                ],
            )
        ],
    )

    body = make_box(
        "Body",
        (-6.2, 5.4, -3.2),
        (6.2, 10.6, 3.2),
        atlas,
        hound_body,
        pivot=(0.0, 8.0, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "6.2", "posY": "2.6", "posZ": "3.2", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            make_box("DorsalFin", (8.4, 4.8, 2.8), (12.8, 7.2, 3.6), atlas, "coral", rot=(0.0, 0.0, 16.0)),
            make_leg("LegFL", 1.2, 4.6),
            make_leg("LegFR", 1.2, -0.3),
            make_leg("LegBL", 8.8, 4.6),
            make_leg("LegBR", 8.8, -0.3),
            neck,
            tail,
        ],
    )

    animations = [
        make_anim("idle", 40, [
            (0,  {"Body": kf(oy=0.0),  "Tail1": kf(ry=6.0),  "Tail2": kf(ry=8.0)}),
            (20, {"Body": kf(oy=-0.2), "Tail1": kf(ry=-6.0), "Tail2": kf(ry=-8.0)}),
        ]),
        make_anim("walk", 24, [
            (0,  {"Body": kf(oy=0.2),  "LegFL": kf(rz=-26.0), "LegBR": kf(rz=-26.0), "LegFR": kf(rz=24.0),  "LegBL": kf(rz=24.0),  "Tail1": kf(ry=-10.0)}),
            (6,  {"Body": kf(oy=-0.1), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0)}),
            (12, {"Body": kf(oy=0.2),  "LegFL": kf(rz=24.0),  "LegBR": kf(rz=24.0),  "LegFR": kf(rz=-26.0), "LegBL": kf(rz=-26.0), "Tail1": kf(ry=10.0)}),
            (18, {"Body": kf(oy=-0.1), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0),   "Tail1": kf(ry=0.0)}),
        ]),
        make_anim("run", 16, [
            (0,  {"Body": kf(oy=0.7, rz=-5.0), "LegFL": kf(rz=-42.0), "LegFR": kf(rz=-36.0), "LegBL": kf(rz=40.0),  "LegBR": kf(rz=34.0),  "Tail1": kf(rz=-6.0)}),
            (8,  {"Body": kf(oy=-0.3, rz=5.0), "LegFL": kf(rz=40.0),  "LegFR": kf(rz=34.0),  "LegBL": kf(rz=-42.0), "LegBR": kf(rz=-36.0), "Tail1": kf(rz=6.0)}),
        ]),
        make_anim("sit", 40, [
            (0,  {"Body": kf(oy=-2.6, rz=16.0), "LegFL": kf(rz=-16.0), "LegFR": kf(rz=-16.0), "LegBL": kf(rz=-62.0), "LegBR": kf(rz=-62.0), "Head": kf(rz=-12.0), "Tail1": kf(ry=18.0)}),
            (20, {"Body": kf(oy=-2.8, rz=16.0), "LegFL": kf(rz=-16.0), "LegFR": kf(rz=-16.0), "LegBL": kf(rz=-62.0), "LegBR": kf(rz=-62.0), "Head": kf(rz=-9.0),  "Tail1": kf(ry=24.0)}),
        ]),
        make_anim("hurt", 10, [
            (0, {"Body": kf()}),
            (4, {"Body": kf(oy=0.5, rz=-12.0)}),
            (9, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0, {"Body": kf()}),
            (14, {"Body": kf(oy=-4.4, rx=88.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "tidehound", [body], animations)
    out = ASSETS / "shapes" / "entity" / "tidehound.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 9. MOSSBACK (Armored Living-Garden Rhino-Horned Forest Tortoise)
# ---------------------------------------------------------------------------

def build_mossback() -> dict[str, Any]:
    atlas = Atlas128("mossback_v1")
    atlas.paint_tile("shell_bark", 0, 0, (124, 96, 66), (62, 46, 30), "bark")
    atlas.paint_tile("moss", 1, 0, (118, 166, 68), (54, 94, 34), "moss", accent=(168, 212, 92))
    atlas.paint_tile("fern", 2, 0, (132, 188, 76), (52, 106, 38), "moss")
    atlas.paint_tile("skin_olive", 3, 0, (114, 128, 76), (58, 70, 38), "scales")
    atlas.paint_tile("horn", 4, 0, (194, 152, 86), (98, 68, 34), "bark")
    atlas.paint_tile("shroom_cap", 5, 0, (238, 158, 56), (176, 86, 22), "fur")
    atlas.paint_tile("shroom_glow", 6, 0, (254, 232, 134), (218, 156, 46), "glow")
    atlas.paint_tile("wicker", 7, 0, (184, 138, 86), (112, 76, 42), "wicker")
    atlas.paint_tile("eye_warm", 0, 1, (226, 178, 88), (62, 40, 18), "eye_dragon")
    atlas.save(ASSETS / "textures" / "entity" / "mossback.png")

    def make_leg(name: str, x_pos: float, z_pos: float) -> dict[str, Any]:
        return make_box(
            name,
            (x_pos, -4.4, z_pos),
            (x_pos + 3.8, 1.4, z_pos + 3.8),
            atlas,
            "skin_olive",
            pivot=(x_pos + 1.9, 1.0, z_pos + 1.9),
            children=[
                make_box(f"{name}_MossBand", (-0.2, 2.2, -0.2), (4.0, 4.2, 4.0), atlas, "moss"),
                make_box(f"{name}_Claw", (-0.8, 0.0, 0.3), (3.8, 1.2, 3.5), atlas, "horn"),
            ],
        )

    def make_mushroom(name: str, x: float, y: float, z: float, scale: float) -> dict[str, Any]:
        sw = 1.0 * scale
        sh = 2.0 * scale
        cw = 2.8 * scale
        ch = 1.3 * scale
        return make_box(
            f"{name}_Stem",
            (x, y, z),
            (x + sw, y + sh, z + sw),
            atlas,
            "shroom_glow",
            glow=175,
            children=[
                make_box(
                    f"{name}_Cap",
                    (-0.9 * scale, sh - 0.1, -0.9 * scale),
                    (sw + 0.9 * scale, sh + ch, sw + 0.9 * scale),
                    atlas,
                    {"north": "shroom_cap", "east": "shroom_cap", "south": "shroom_cap", "west": "shroom_cap", "up": "shroom_cap", "down": "shroom_glow"},
                    glow={"down": 220},
                )
            ],
        )

    head = make_box(
        "Head",
        (-4.8, 0.4, 0.0),
        (1.0, 4.6, 5.2),
        atlas,
        "skin_olive",
        pivot=(0.6, 2.4, 2.6),
        children=[
            make_box("SnoutArmor", (-2.2, 0.2, 0.6), (0.8, 3.0, 4.6), atlas, "shell_bark"),
            make_box("EyeL", (0.4, 1.8, 5.15), (1.9, 2.9, 5.55), atlas, "eye_warm", glow=155),
            make_box("EyeR", (0.4, 1.8, -0.35), (1.9, 2.9, 0.05), atlas, "eye_warm", glow=155),
            # Signature rhino-stag beetle horns matching concept art!
            make_box("HornCenter", (-4.4, 1.6, 2.0), (-1.2, 6.2, 3.2), atlas, "horn", pivot=(-1.6, 2.0, 2.6), rot=(0.0, 0.0, -34.0)),
            make_box("HornL", (-0.8, 3.2, 4.0), (0.6, 7.6, 5.2), atlas, "horn", pivot=(-0.1, 3.5, 4.6), rot=(22.0, 0.0, -18.0)),
            make_box("HornR", (-0.8, 3.2, 0.0), (0.6, 7.6, 1.2), atlas, "horn", pivot=(-0.1, 3.5, 0.6), rot=(-22.0, 0.0, -18.0)),
        ],
    )

    neck = make_box(
        "Neck",
        (-3.0, 0.8, 3.6),
        (1.6, 5.0, 8.8),
        atlas,
        "skin_olive",
        pivot=(1.2, 2.9, 6.2),
        children=[head],
    )

    body = make_box(
        "Body",
        (-7.6, 4.4, -6.2),
        (7.6, 10.6, 6.2),
        atlas,
        {"north": "shell_bark", "east": "shell_bark", "south": "shell_bark", "west": "shell_bark", "up": "moss", "down": "skin_olive"},
        pivot=(0.0, 7.5, 0.0),
        attachmentpoints=[
            {"code": "Center", "posX": "7.6", "posY": "3.1", "posZ": "6.2", "rotationX": "0.0", "rotationY": "0.0", "rotationZ": "0.0"}
        ],
        children=[
            # Stepped domed living-garden carapace
            make_box("ShellDome1", (1.2, 5.8, 1.0), (14.0, 9.6, 11.4), atlas, {"north": "shell_bark", "east": "shell_bark", "south": "shell_bark", "west": "shell_bark", "up": "moss", "down": "shell_bark"}),
            make_box("ShellDome2", (2.8, 9.2, 2.2), (12.4, 11.4, 10.2), atlas, "moss"),
            # Lush garden ferns & glowing golden toadstools
            make_box("Fern1", (3.2, 11.0, 3.2), (4.6, 15.2, 4.6), atlas, "fern", rot=(24.0, 12.0, -28.0)),
            make_box("Fern2", (4.8, 11.0, 7.4), (6.2, 14.8, 8.8), atlas, "fern", rot=(-22.0, -14.0, -18.0)),
            make_box("Fern3", (9.2, 10.8, 4.6), (10.6, 14.2, 6.0), atlas, "fern", rot=(16.0, 0.0, 26.0)),
            make_mushroom("ShroomBig", 7.6, 11.0, 6.6, 1.15),
            make_mushroom("ShroomMed", 5.2, 11.0, 4.4, 0.85),
            make_mushroom("ShroomSmall", 9.6, 10.6, 8.2, 0.72),
            # Woven wicker homestead pack baskets strapped to flanks
            make_box("BasketL", (4.8, 2.8, 11.6), (11.2, 7.6, 14.8), atlas, "wicker", rot=(12.0, 0.0, 0.0)),
            make_box("BasketR", (4.8, 2.8, -2.4), (11.2, 7.6, 0.8), atlas, "wicker", rot=(-12.0, 0.0, 0.0)),
            # Pillar legs & short tail
            make_leg("LegFL", 1.0, 9.2),
            make_leg("LegFR", 1.0, -0.6),
            make_leg("LegBL", 10.4, 9.0),
            make_leg("LegBR", 10.4, -0.4),
            make_box("Tail", (14.8, 0.8, 4.8), (18.8, 3.2, 7.6), atlas, "skin_olive", pivot=(15.0, 2.0, 6.2), rot=(0.0, 0.0, 12.0)),
            neck,
        ],
    )

    animations = [
        make_anim("idle", 52, [
            (0,  {"Body": kf(oy=0.0),   "Head": kf(rz=0.0)}),
            (26, {"Body": kf(oy=-0.2),  "Head": kf(rz=3.0)}),
        ]),
        make_anim("walk", 36, [
            (0,  {"Body": kf(oy=0.15, rx=2.5),  "LegFL": kf(rz=-16.0), "LegBR": kf(rz=-16.0), "LegFR": kf(rz=14.0),  "LegBL": kf(rz=14.0)}),
            (9,  {"Body": kf(oy=-0.1, rx=0.0),  "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0)}),
            (18, {"Body": kf(oy=0.15, rx=-2.5), "LegFL": kf(rz=14.0),  "LegBR": kf(rz=14.0),  "LegFR": kf(rz=-16.0), "LegBL": kf(rz=-16.0)}),
            (27, {"Body": kf(oy=-0.1, rx=0.0),  "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0)}),
        ]),
        make_anim("run", 24, [
            (0,  {"Body": kf(oy=0.25, rx=3.5),  "LegFL": kf(rz=-22.0), "LegBR": kf(rz=-22.0), "LegFR": kf(rz=20.0),  "LegBL": kf(rz=20.0)}),
            (12, {"Body": kf(oy=0.25, rx=-3.5), "LegFL": kf(rz=20.0),  "LegBR": kf(rz=20.0),  "LegFR": kf(rz=-22.0), "LegBL": kf(rz=-22.0)}),
        ]),
        make_anim("sit", 48, [
            (0,  {"Body": kf(oy=-2.6), "LegFL": kf(rz=-28.0), "LegFR": kf(rz=-28.0), "LegBL": kf(rz=28.0), "LegBR": kf(rz=28.0), "Head": kf(ox=1.8)}),
            (24, {"Body": kf(oy=-2.8), "LegFL": kf(rz=-28.0), "LegFR": kf(rz=-28.0), "LegBL": kf(rz=28.0), "LegBR": kf(rz=28.0), "Head": kf(ox=1.8, rz=2.0)}),
        ]),
        make_anim("hurt", 10, [
            (0, {"Body": kf()}),
            (4, {"Body": kf(oy=-0.6), "Head": kf(ox=1.6)}),
            (9, {"Body": kf()}),
        ], on_end="Stop"),
        make_anim("die", 16, [
            (0, {"Body": kf()}),
            (14, {"Body": kf(oy=-3.8, rx=8.0)}),
        ], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "mossback", [body], animations)
    out = ASSETS / "shapes" / "entity" / "mossback.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc
