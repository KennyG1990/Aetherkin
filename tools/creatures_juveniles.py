"""Wave 3 Stage I Juvenile Creature Builders & Resonance Item Icon Painter:
  10. cloudling        - Stage I baby jade sky-serpent (ascends -> Aurelung)
  11. quartzhatchling  - Stage I wingless amethyst crystal hatchling (ascends -> Prism Wyvern)
  12. cindernewt       - Stage I fiery-tailed russet salamander (ascends -> Kiln Drake)
  13. silkgrub         - Stage I bioluminescent canopy caterpillar (ascends -> Lumenmoth)
  14. driftray         - Stage I cute hovering baby sky-manta (ascends -> Galewing Manta)
  15. kelppup          - Stage I fluffy coastal sea-otter pup (ascends -> Tidehound)
  16. pebbleshell      - Stage I single-mushroom horned baby tortoise (ascends -> Mossback)
"""
from __future__ import annotations

import json
from typing import Any

from PIL import Image, ImageDraw

from shape_kit import ASSETS, Atlas128, kf, make_anim, make_box, make_shape_doc


def _center_ap(w: float, h: float, d: float) -> list[dict[str, str]]:
    return [{
        "code": "Center",
        "posX": f"{w * 0.5:.2f}",
        "posY": f"{h * 0.5:.2f}",
        "posZ": f"{d * 0.5:.2f}",
        "rotationX": "0.0",
        "rotationY": "0.0",
        "rotationZ": "0.0",
    }]


# ---------------------------------------------------------------------------
# 10. CLOUDLING (Stage I Baby Aurelung — Hovering Jade Serpent Hatchling)
# ---------------------------------------------------------------------------

def build_cloudling() -> dict[str, Any]:
    atlas = Atlas128("cloudling_v1")
    atlas.paint_tile("jade", 0, 0, (124, 212, 192), (52, 134, 122), "scales", accent=(176, 242, 224))
    atlas.paint_tile("jade_deep", 1, 0, (82, 168, 152), (34, 92, 88), "scales")
    atlas.paint_tile("belly", 2, 0, (248, 238, 206), (206, 188, 148), "fur")
    atlas.paint_tile("antler", 3, 0, (234, 188, 96), (146, 98, 38), "bark")
    atlas.paint_tile("mane_glow", 4, 0, (172, 252, 244), (82, 206, 212), "glow")
    atlas.paint_tile("eye_baby", 5, 0, (254, 212, 92), (176, 102, 20), "eye_dragon")
    atlas.save(ASSETS / "textures" / "entity" / "cloudling.png")

    jade_b = {"north": "jade", "east": "jade", "south": "jade", "west": "jade", "up": "jade_deep", "down": "belly"}

    head = make_box(
        "Head",
        (-3.6, 1.4, -0.4),
        (1.4, 5.2, 4.0),
        atlas,
        jade_b,
        pivot=(0.8, 3.0, 1.8),
        rot=(0.0, 0.0, 18.0),
        children=[
            make_box("Snout", (-2.0, 0.4, 0.7), (0.8, 2.6, 3.7), atlas, jade_b),
            make_box("CheekL", (0.8, 0.2, 4.0), (3.4, 1.6, 4.7), atlas, "belly"),
            make_box("CheekR", (0.8, 0.2, -0.3), (3.4, 1.6, 0.4), atlas, "belly"),
            make_box("EyeL", (0.2, 1.4, 4.25), (1.8, 2.7, 4.65), atlas, "eye_baby", glow=210),
            make_box("EyeR", (0.2, 1.4, -0.25), (1.8, 2.7, 0.15), atlas, "eye_baby", glow=210),
            make_box("AntlerL", (2.4, 3.4, 3.1), (3.3, 5.8, 4.0), atlas, "antler", pivot=(2.8, 3.6, 3.5), rot=(18.0, 0.0, 26.0)),
            make_box("AntlerR", (2.4, 3.4, 0.4), (3.3, 5.8, 1.3), atlas, "antler", pivot=(2.8, 3.6, 0.8), rot=(-18.0, 0.0, 26.0)),
            make_box("HeadMane", (3.2, 1.6, 1.1), (6.4, 4.2, 3.3), atlas, "mane_glow", rot=(0.0, 0.0, -14.0), glow=195),
        ],
    )

    neck = make_box(
        "Neck",
        (-3.6, 1.0, 0.7),
        (1.2, 4.8, 4.3),
        atlas,
        jade_b,
        pivot=(0.8, 2.0, 2.5),
        rot=(0.0, 0.0, -22.0),
        children=[head],
    )

    tail = make_box(
        "TailSeg1",
        (8.0, 0.4, 0.5),
        (14.0, 3.6, 4.5),
        atlas,
        jade_b,
        pivot=(8.2, 2.0, 2.5),
        children=[
            make_box("Fin1", (1.0, 3.0, 1.4), (5.2, 4.8, 2.6), atlas, "mane_glow", glow=190),
            make_box(
                "TailSeg2",
                (5.6, 0.3, 0.4),
                (11.2, 2.7, 3.2),
                atlas,
                jade_b,
                pivot=(5.8, 1.5, 1.8),
                children=[
                    make_box("Fin2", (0.8, 2.2, 0.9), (4.8, 3.8, 1.9), atlas, "mane_glow", glow=195),
                    make_box("TailPlume", (5.2, -0.2, 0.2), (10.8, 2.6, 2.6), atlas, "mane_glow", pivot=(5.4, 1.2, 1.4), rot=(0.0, 0.0, 14.0), glow=220),
                ],
            ),
        ],
    )

    body = make_box(
        "Body",
        (-4.2, 6.2, -2.5),
        (4.2, 10.2, 2.5),
        atlas,
        jade_b,
        pivot=(0.0, 8.2, 0.0),
        attachmentpoints=_center_ap(8.4, 4.0, 5.0),
        children=[
            make_box("PawFL", (1.2, -1.8, 4.0), (3.0, 1.2, 5.4), atlas, "jade_deep", rot=(14.0, 0.0, 26.0)),
            make_box("PawFR", (1.2, -1.8, -0.4), (3.0, 1.2, 1.0), atlas, "jade_deep", rot=(-14.0, 0.0, 26.0)),
            make_box("PawBL", (5.6, -1.8, 3.8), (7.4, 1.2, 5.2), atlas, "jade_deep", rot=(14.0, 0.0, 32.0)),
            make_box("PawBR", (5.6, -1.8, -0.2), (7.4, 1.2, 1.2), atlas, "jade_deep", rot=(-14.0, 0.0, 32.0)),
            neck,
            tail,
        ],
    )

    animations = [
        make_anim("hover", 36, [
            (0,  {"Body": kf(oy=0.0, rz=4.0),  "TailSeg1": kf(ry=14.0, rz=-6.0), "TailSeg2": kf(ry=-18.0, rz=8.0),  "TailPlume": kf(ry=16.0)}),
            (9,  {"Body": kf(oy=0.6, rz=-4.0), "TailSeg1": kf(ry=-12.0, rz=6.0), "TailSeg2": kf(ry=16.0, rz=-8.0),  "TailPlume": kf(ry=-16.0)}),
            (18, {"Body": kf(oy=0.1, rz=4.0),  "TailSeg1": kf(ry=-14.0, rz=-5.0),"TailSeg2": kf(ry=18.0, rz=7.0),   "TailPlume": kf(ry=-16.0)}),
            (27, {"Body": kf(oy=-0.5, rz=-4.0),"TailSeg1": kf(ry=12.0, rz=7.0),  "TailSeg2": kf(ry=-16.0, rz=-7.0), "TailPlume": kf(ry=16.0)}),
        ]),
        make_anim("fly", 24, [
            (0,  {"Body": kf(oy=-0.2, rz=6.0), "TailSeg1": kf(ry=18.0, rz=-8.0), "TailSeg2": kf(ry=-22.0, rz=10.0)}),
            (6,  {"Body": kf(oy=0.7, rz=-5.0), "TailSeg1": kf(ry=-16.0, rz=8.0), "TailSeg2": kf(ry=20.0, rz=-10.0)}),
            (12, {"Body": kf(oy=0.2, rz=5.0),  "TailSeg1": kf(ry=-18.0, rz=-6.0),"TailSeg2": kf(ry=22.0, rz=9.0)}),
            (18, {"Body": kf(oy=-0.6, rz=-5.0),"TailSeg1": kf(ry=16.0, rz=8.0),  "TailSeg2": kf(ry=-20.0, rz=-9.0)}),
        ]),
        make_anim("hurt", 10, [(0, {"Body": kf()}), (4, {"Body": kf(oy=0.6, rz=-14.0)}), (9, {"Body": kf()})], on_end="Stop"),
        make_anim("die", 14, [(0, {"Body": kf()}), (12, {"Body": kf(oy=-5.5, rx=95.0)})], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "cloudling", [body], animations)
    out = ASSETS / "shapes" / "entity" / "cloudling.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 11. QUARTZ HATCHLING (Stage I Wingless Amethyst Lizard -> Prism Wyvern)
# ---------------------------------------------------------------------------

def build_quartzhatchling() -> dict[str, Any]:
    atlas = Atlas128("quartzhatchling_v1")
    atlas.paint_tile("slate", 0, 0, (124, 118, 138), (62, 58, 76), "scales")
    atlas.paint_tile("slate_dark", 1, 0, (86, 82, 102), (40, 38, 54), "scales")
    atlas.paint_tile("belly", 2, 0, (194, 188, 206), (138, 132, 154), "fur")
    atlas.paint_tile("amethyst", 3, 0, (232, 178, 255), (132, 66, 212), "crystal")
    atlas.paint_tile("prism_glow", 4, 0, (246, 224, 255), (166, 102, 248), "glow")
    atlas.paint_tile("eye_violet", 5, 0, (244, 162, 255), (134, 34, 206), "eye_dragon")
    atlas.save(ASSETS / "textures" / "entity" / "quartzhatchling.png")

    hatch_b = {"north": "slate", "east": "slate", "south": "slate", "west": "slate", "up": "slate_dark", "down": "belly"}

    def make_leg(name: str, x_pos: float, z_pos: float) -> dict[str, Any]:
        return make_box(name, (x_pos, -2.8, z_pos), (x_pos + 1.9, 1.0, z_pos + 1.8), atlas, "slate_dark", pivot=(x_pos + 0.95, 0.8, z_pos + 0.9))

    head = make_box(
        "Head",
        (-4.4, 0.6, -0.3),
        (0.8, 4.4, 4.3),
        atlas,
        hatch_b,
        pivot=(0.4, 2.2, 2.0),
        children=[
            make_box("Snout", (-1.8, 0.2, 0.6), (0.6, 2.4, 4.0), atlas, "slate"),
            make_box("EyeL", (0.2, 1.5, 4.45), (1.8, 2.9, 4.85), atlas, "eye_violet", glow=230),
            make_box("EyeR", (0.2, 1.5, -0.25), (1.8, 2.9, 0.15), atlas, "eye_violet", glow=230),
            make_box("HeadCrystal1", (2.0, 3.4, 1.5), (3.8, 5.2, 3.1), atlas, "amethyst", rot=(0.0, 0.0, 22.0), glow=215),
        ],
    )

    tail = make_box(
        "Tail1",
        (8.8, 0.5, 1.0),
        (13.8, 3.1, 3.8),
        atlas,
        hatch_b,
        pivot=(9.0, 1.8, 2.4),
        children=[
            make_box(
                "Tail2",
                (4.6, 0.3, 0.4),
                (9.2, 2.2, 2.4),
                atlas,
                "slate_dark",
                pivot=(4.8, 1.2, 1.4),
                children=[
                    make_box("TailBud", (4.2, -0.1, -0.1), (7.2, 2.4, 2.1), atlas, "prism_glow", rot=(0.0, 0.0, 18.0), glow=225),
                ],
            ),
        ],
    )

    body = make_box(
        "Body",
        (-4.5, 2.8, -2.4),
        (4.5, 6.6, 2.4),
        atlas,
        hatch_b,
        pivot=(0.0, 4.7, 0.0),
        attachmentpoints=_center_ap(9.0, 3.8, 4.8),
        children=[
            make_box("BackGem1", (1.6, 3.4, 1.7), (3.4, 5.2, 3.1), atlas, "amethyst", rot=(0.0, 0.0, 16.0), glow=215),
            make_box("BackGem2", (5.0, 3.4, 1.8), (6.8, 5.4, 3.0), atlas, "prism_glow", rot=(0.0, 0.0, 24.0), glow=220),
            make_leg("LegFL", 0.8, 3.8),
            make_leg("LegFR", 0.8, -0.8),
            make_leg("LegBL", 6.2, 3.8),
            make_leg("LegBR", 6.2, -0.8),
            head,
            tail,
        ],
    )

    animations = _quadruped_baby_anims(sit_drop=-1.4)
    doc = make_shape_doc("aetherkin", "quartzhatchling", [body], animations)
    out = ASSETS / "shapes" / "entity" / "quartzhatchling.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 12. CINDER NEWT (Stage I Fiery-Tailed Salamander -> Kiln Drake)
# ---------------------------------------------------------------------------

def build_cindernewt() -> dict[str, Any]:
    atlas = Atlas128("cindernewt_v1")
    atlas.paint_tile("russet", 0, 0, (238, 128, 62), (168, 66, 24), "scales", accent=(76, 46, 34))
    atlas.paint_tile("belly", 1, 0, (248, 224, 178), (212, 168, 118), "fur")
    atlas.paint_tile("basalt_nub", 2, 0, (94, 72, 62), (42, 30, 26), "bark")
    atlas.paint_tile("flame_glow", 3, 0, (255, 228, 108), (236, 94, 18), "glow")
    atlas.paint_tile("eye_warm", 4, 0, (254, 196, 84), (66, 32, 14), "eye_dragon")
    atlas.save(ASSETS / "textures" / "entity" / "cindernewt.png")

    newt_b = {"north": "russet", "east": "russet", "south": "russet", "west": "russet", "up": "russet", "down": "belly"}

    def make_leg(name: str, x_pos: float, z_pos: float) -> dict[str, Any]:
        return make_box(name, (x_pos, -2.5, z_pos), (x_pos + 1.8, 0.9, z_pos + 1.7), atlas, "russet", pivot=(x_pos + 0.9, 0.7, z_pos + 0.85))

    head = make_box(
        "Head",
        (-4.2, 0.5, -0.3),
        (0.9, 4.1, 4.3),
        atlas,
        newt_b,
        pivot=(0.5, 2.0, 2.0),
        children=[
            make_box("Snout", (-1.6, 0.2, 0.6), (0.6, 2.3, 4.0), atlas, newt_b),
            make_box("EyeL", (0.2, 1.4, 4.45), (1.8, 2.8, 4.85), atlas, "eye_warm", glow=215),
            make_box("EyeR", (0.2, 1.4, -0.25), (1.8, 2.8, 0.15), atlas, "eye_warm", glow=215),
        ],
    )

    tail = make_box(
        "Tail1",
        (8.6, 0.4, 1.0),
        (13.6, 2.8, 3.6),
        atlas,
        newt_b,
        pivot=(8.8, 1.6, 2.3),
        children=[
            make_box(
                "Tail2",
                (4.6, 0.2, 0.4),
                (9.2, 2.0, 2.2),
                atlas,
                "russet",
                pivot=(4.8, 1.1, 1.3),
                rot=(0.0, 0.0, 20.0),
                children=[
                    make_box("TailFlame", (4.0, 0.4, -0.2), (6.6, 3.6, 2.0), atlas, "flame_glow", rot=(0.0, 0.0, -14.0), glow=240),
                ],
            ),
        ],
    )

    body = make_box(
        "Body",
        (-4.4, 2.5, -2.3),
        (4.4, 6.1, 2.3),
        atlas,
        newt_b,
        pivot=(0.0, 4.3, 0.0),
        attachmentpoints=_center_ap(8.8, 3.6, 4.6),
        children=[
            make_box("ScaleNub1", (1.6, 3.3, 1.5), (3.4, 4.5, 3.1), atlas, "basalt_nub"),
            make_box("ScaleNub2", (4.6, 3.3, 1.6), (6.4, 4.6, 3.0), atlas, "basalt_nub"),
            make_leg("LegFL", 0.8, 3.6),
            make_leg("LegFR", 0.8, -0.7),
            make_leg("LegBL", 6.0, 3.6),
            make_leg("LegBR", 6.0, -0.7),
            head,
            tail,
        ],
    )

    animations = _quadruped_baby_anims(sit_drop=-1.2)
    doc = make_shape_doc("aetherkin", "cindernewt", [body], animations)
    out = ASSETS / "shapes" / "entity" / "cindernewt.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 13. SILKGRUB (Stage I Bioluminescent Canopy Caterpillar -> Lumenmoth)
# ---------------------------------------------------------------------------

def build_silkgrub() -> dict[str, Any]:
    atlas = Atlas128("silkgrub_v1")
    atlas.paint_tile("aqua", 0, 0, (176, 238, 224), (94, 174, 168), "fur", accent=(238, 248, 198))
    atlas.paint_tile("cream", 1, 0, (244, 242, 214), (192, 206, 176), "fur")
    atlas.paint_tile("glow_dot", 2, 0, (254, 236, 134), (186, 224, 128), "glow")
    atlas.paint_tile("antenna", 3, 0, (238, 192, 92), (154, 108, 38), "fur")
    atlas.paint_tile("eye_moth", 4, 0, (56, 74, 52), (16, 22, 16), "eye_moth")
    atlas.save(ASSETS / "textures" / "entity" / "silkgrub.png")

    seg_b = {"north": "aqua", "east": "aqua", "south": "aqua", "west": "aqua", "up": "cream", "down": "cream"}

    head = make_box(
        "Head",
        (-3.6, 0.2, 0.2),
        (0.4, 4.0, 4.0),
        atlas,
        "cream",
        pivot=(0.2, 2.0, 2.1),
        children=[
            make_box("EyeL", (-0.3, 1.3, 2.8), (1.0, 2.7, 4.0), atlas, "eye_moth", glow=160),
            make_box("EyeR", (-0.3, 1.3, -0.2), (1.0, 2.7, 1.0), atlas, "eye_moth", glow=160),
            make_box("AntennaL_Base", (0.4, 3.6, 2.6), (1.2, 6.0, 3.5), atlas, "antenna", pivot=(0.8, 3.7, 3.0), rot=(22.0, 0.0, -20.0)),
            make_box("AntennaR_Base", (0.4, 3.6, 0.3), (1.2, 6.0, 1.2), atlas, "antenna", pivot=(0.8, 3.7, 0.8), rot=(-22.0, 0.0, -20.0)),
        ],
    )

    seg3 = make_box(
        "Tail3",
        (3.8, 0.1, 0.3),
        (7.2, 3.1, 3.1),
        atlas,
        seg_b,
        pivot=(4.0, 1.5, 1.7),
        children=[
            make_box("GlowDot3", (1.2, 2.9, 1.0), (2.4, 3.5, 2.0), atlas, "glow_dot", glow=215),
        ],
    )
    seg2 = make_box(
        "Tail2",
        (4.0, 0.1, 0.3),
        (8.2, 3.5, 3.7),
        atlas,
        seg_b,
        pivot=(4.2, 1.8, 2.0),
        children=[
            make_box("GlowDot2", (1.5, 3.3, 1.2), (2.8, 3.9, 2.4), atlas, "glow_dot", glow=215),
            seg3,
        ],
    )
    seg1 = make_box(
        "Tail1",
        (4.6, 0.1, 0.2),
        (9.0, 3.9, 4.2),
        atlas,
        seg_b,
        pivot=(4.8, 2.0, 2.2),
        children=[
            make_box("GlowDot1", (1.6, 3.7, 1.4), (3.0, 4.3, 2.6), atlas, "glow_dot", glow=215),
            seg2,
        ],
    )

    body = make_box(
        "Body",
        (-2.4, 1.2, -2.2),
        (2.4, 5.4, 2.2),
        atlas,
        seg_b,
        pivot=(0.0, 3.3, 0.0),
        attachmentpoints=_center_ap(4.8, 4.2, 4.4),
        children=[
            make_box("GlowDot0", (1.6, 4.0, 1.6), (3.2, 4.6, 2.8), atlas, "glow_dot", glow=215),
            make_box("StubL", (1.4, -1.2, 3.2), (3.2, 0.4, 4.2), atlas, "aqua"),
            make_box("StubR", (1.4, -1.2, 0.2), (3.2, 0.4, 1.2), atlas, "aqua"),
            head,
            seg1,
        ],
    )

    animations = [
        make_anim("idle", 40, [
            (0,  {"Body": kf(oy=0.0), "Head": kf(rz=0.0), "Tail1": kf(ry=4.0),  "Tail2": kf(ry=6.0)}),
            (20, {"Body": kf(oy=0.2), "Head": kf(rz=4.0), "Tail1": kf(ry=-4.0), "Tail2": kf(ry=-6.0)}),
        ]),
        make_anim("walk", 24, [
            (0,  {"Body": kf(oy=0.0, rz=-4.0), "Tail1": kf(rz=12.0),  "Tail2": kf(rz=-12.0), "Tail3": kf(rz=8.0)}),
            (12, {"Body": kf(oy=0.4, rz=4.0),  "Tail1": kf(rz=-12.0), "Tail2": kf(rz=12.0),  "Tail3": kf(rz=-8.0)}),
        ]),
        make_anim("run", 16, [
            (0, {"Body": kf(oy=0.0, rz=-7.0), "Tail1": kf(rz=18.0),  "Tail2": kf(rz=-18.0)}),
            (8, {"Body": kf(oy=0.6, rz=7.0),  "Tail1": kf(rz=-18.0), "Tail2": kf(rz=18.0)}),
        ]),
        make_anim("sit", 40, [
            (0,  {"Body": kf(oy=-0.4), "Tail1": kf(ry=22.0), "Tail2": kf(ry=26.0), "Tail3": kf(ry=22.0)}),
            (20, {"Body": kf(oy=-0.5), "Tail1": kf(ry=24.0), "Tail2": kf(ry=28.0), "Tail3": kf(ry=24.0)}),
        ]),
        make_anim("hurt", 10, [(0, {"Body": kf()}), (4, {"Body": kf(oy=0.5, rz=-12.0)}), (9, {"Body": kf()})], on_end="Stop"),
        make_anim("die", 14, [(0, {"Body": kf()}), (12, {"Body": kf(oy=-0.8, rx=165.0)})], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "silkgrub", [body], animations)
    out = ASSETS / "shapes" / "entity" / "silkgrub.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 14. DRIFT RAY (Stage I Cute Hovering Baby Sky-Manta -> Galewing Manta)
# ---------------------------------------------------------------------------

def build_driftray() -> dict[str, Any]:
    atlas = Atlas128("driftray_v1")
    atlas.paint_tile("navy", 0, 0, (74, 118, 168), (34, 56, 98), "scales", accent=(148, 224, 246))
    atlas.paint_tile("belly", 1, 0, (244, 238, 224), (196, 198, 192), "fur")
    atlas.paint_tile("aqua_glow", 2, 0, (148, 250, 252), (42, 196, 218), "glow")
    atlas.paint_tile("eye_cute", 3, 0, (124, 244, 252), (24, 118, 152), "eye_moth")
    atlas.save(ASSETS / "textures" / "entity" / "driftray.png")

    ray_b = {"north": "navy", "east": "navy", "south": "navy", "west": "navy", "up": "navy", "down": "belly"}

    def make_wing(side: str, sign: int) -> dict[str, Any]:
        if sign > 0:
            z0, z1, p1 = 6.4, 13.4, 6.6
            t0, t1, p2 = 6.6, 12.2, 6.8
        else:
            z0, z1, p1 = -7.0, 0.0, -0.2
            t0, t1, p2 = -5.4, 0.2, 0.2
        return make_box(
            f"Wing{side}_Inner",
            (1.2, 0.8, z0),
            (7.4, 2.0, z1),
            atlas,
            ray_b,
            pivot=(3.2, 1.4, p1),
            rot=(-sign * 10.0, sign * 8.0, 0.0),
            children=[
                make_box(f"Wing{side}_Tip", (0.8, 0.1, t0), (6.0, 1.0, t1), atlas, "aqua_glow", pivot=(2.4, 0.55, p2), rot=(-sign * 6.0, sign * 12.0, 0.0), glow=210),
            ],
        )

    body = make_box(
        "Body",
        (-4.4, 5.4, -3.2),
        (4.4, 8.2, 3.2),
        atlas,
        ray_b,
        pivot=(0.0, 6.8, 0.0),
        attachmentpoints=_center_ap(8.8, 2.8, 6.4),
        children=[
            make_box("FaceRound", (-1.4, 0.3, 0.8), (1.0, 2.4, 5.6), atlas, ray_b),
            make_box("EyeL", (-1.1, 1.0, 5.1), (0.6, 2.3, 6.0), atlas, "eye_cute", glow=210),
            make_box("EyeR", (-1.1, 1.0, 0.4), (0.6, 2.3, 1.3), atlas, "eye_cute", glow=210),
            make_wing("L", +1),
            make_wing("R", -1),
            make_box("TailL_Base", (8.2, 0.9, 3.9), (14.4, 1.6, 4.8), atlas, "aqua_glow", pivot=(8.4, 1.25, 4.35), rot=(0.0, -10.0, 0.0), glow=205),
            make_box("TailR_Base", (8.2, 0.9, 1.6), (14.4, 1.6, 2.5), atlas, "aqua_glow", pivot=(8.4, 1.25, 2.05), rot=(0.0, 10.0, 0.0), glow=205),
        ],
    )

    animations = [
        make_anim("hover", 36, [
            (0,  {"Body": kf(oy=0.0),  "WingL_Inner": kf(rx=-14.0), "WingL_Tip": kf(rx=-8.0), "WingR_Inner": kf(rx=14.0),  "WingR_Tip": kf(rx=8.0)}),
            (9,  {"Body": kf(oy=0.5),  "WingL_Inner": kf(rx=10.0),  "WingL_Tip": kf(rx=-12.0),"WingR_Inner": kf(rx=-10.0), "WingR_Tip": kf(rx=12.0)}),
            (18, {"Body": kf(oy=0.1),  "WingL_Inner": kf(rx=18.0),  "WingL_Tip": kf(rx=8.0),  "WingR_Inner": kf(rx=-18.0), "WingR_Tip": kf(rx=-8.0)}),
            (27, {"Body": kf(oy=-0.4), "WingL_Inner": kf(rx=-4.0),  "WingL_Tip": kf(rx=12.0), "WingR_Inner": kf(rx=4.0),   "WingR_Tip": kf(rx=-12.0)}),
        ]),
        make_anim("fly", 24, [
            (0,  {"Body": kf(oy=-0.2, rz=4.0), "WingL_Inner": kf(rx=-22.0), "WingR_Inner": kf(rx=22.0)}),
            (12, {"Body": kf(oy=0.6, rz=-2.0), "WingL_Inner": kf(rx=24.0),  "WingR_Inner": kf(rx=-24.0)}),
        ]),
        make_anim("hurt", 10, [(0, {"Body": kf()}), (4, {"Body": kf(oy=0.6, rz=-12.0)}), (9, {"Body": kf()})], on_end="Stop"),
        make_anim("die", 14, [(0, {"Body": kf()}), (12, {"Body": kf(oy=-4.8, rx=165.0)})], on_end="Hold"),
    ]

    doc = make_shape_doc("aetherkin", "driftray", [body], animations)
    out = ASSETS / "shapes" / "entity" / "driftray.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 15. KELP PUP (Stage I Fluffy Sea-Teal Otter Pup -> Tidehound)
# ---------------------------------------------------------------------------

def build_kelppup() -> dict[str, Any]:
    atlas = Atlas128("kelppup_v1")
    atlas.paint_tile("teal_fur", 0, 0, (92, 192, 202), (38, 122, 142), "fur")
    atlas.paint_tile("belly", 1, 0, (234, 240, 232), (178, 198, 198), "fur")
    atlas.paint_tile("coral", 2, 0, (242, 124, 118), (178, 56, 62), "fur")
    atlas.paint_tile("aqua_glow", 3, 0, (132, 248, 250), (42, 184, 202), "glow")
    atlas.paint_tile("eye_pup", 4, 0, (66, 92, 98), (18, 26, 30), "eye_moth")
    atlas.save(ASSETS / "textures" / "entity" / "kelppup.png")

    pup_b = {"north": "teal_fur", "east": "teal_fur", "south": "teal_fur", "west": "teal_fur", "up": "teal_fur", "down": "belly"}

    def make_leg(name: str, x_pos: float, z_pos: float) -> dict[str, Any]:
        return make_box(name, (x_pos, -3.0, z_pos), (x_pos + 1.8, 0.8, z_pos + 1.8), atlas, "teal_fur", pivot=(x_pos + 0.9, 0.6, z_pos + 0.9), children=[
            make_box(f"{name}_Paw", (-0.6, 0.0, -0.2), (1.9, 0.7, 2.0), atlas, "coral"),
        ])

    head = make_box(
        "Head",
        (-3.6, 1.4, -0.3),
        (1.0, 5.2, 4.3),
        atlas,
        pup_b,
        pivot=(0.6, 2.6, 2.0),
        children=[
            make_box("Muzzle", (-1.4, 0.4, 1.0), (0.6, 2.2, 3.6), atlas, "belly"),
            make_box("EyeL", (0.2, 1.8, 4.45), (1.6, 3.0, 4.85), atlas, "eye_pup", glow=155),
            make_box("EyeR", (0.2, 1.8, -0.25), (1.6, 3.0, 0.15), atlas, "eye_pup", glow=155),
            make_box("EarL", (2.2, 2.4, 4.2), (3.6, 3.8, 5.4), atlas, "coral", pivot=(2.4, 3.0, 4.3), rot=(18.0, -18.0, 0.0)),
            make_box("EarR", (2.2, 2.4, -0.8), (3.6, 3.8, 0.4), atlas, "coral", pivot=(2.4, 3.0, 0.3), rot=(-18.0, 18.0, 0.0)),
        ],
    )

    tail = make_box(
        "Tail1",
        (8.0, 0.8, 1.1),
        (13.2, 3.0, 3.5),
        atlas,
        pup_b,
        pivot=(8.2, 1.9, 2.3),
        children=[
            make_box("Tail2", (4.8, 0.2, 0.4), (9.0, 2.0, 2.0), atlas, "aqua_glow", pivot=(5.0, 1.1, 1.2), glow=195),
        ],
    )

    body = make_box(
        "Body",
        (-4.2, 3.0, -2.3),
        (4.2, 6.8, 2.3),
        atlas,
        pup_b,
        pivot=(0.0, 4.9, 0.0),
        attachmentpoints=_center_ap(8.4, 3.8, 4.6),
        children=[
            make_leg("LegFL", 0.8, 3.4),
            make_leg("LegFR", 0.8, -0.6),
            make_leg("LegBL", 5.8, 3.4),
            make_leg("LegBR", 5.8, -0.6),
            head,
            tail,
        ],
    )

    animations = _quadruped_baby_anims(sit_drop=-1.4)
    doc = make_shape_doc("aetherkin", "kelppup", [body], animations)
    out = ASSETS / "shapes" / "entity" / "kelppup.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


# ---------------------------------------------------------------------------
# 16. PEBBLE SHELL (Stage I Single-Mushroom Baby Tortoise -> Mossback)
# ---------------------------------------------------------------------------

def build_pebbleshell() -> dict[str, Any]:
    atlas = Atlas128("pebbleshell_v1")
    atlas.paint_tile("shell", 0, 0, (122, 102, 72), (62, 50, 34), "bark")
    atlas.paint_tile("moss", 1, 0, (124, 174, 72), (56, 98, 36), "moss", accent=(176, 220, 96))
    atlas.paint_tile("olive", 2, 0, (122, 142, 82), (64, 78, 42), "scales")
    atlas.paint_tile("horn", 3, 0, (202, 160, 92), (104, 72, 36), "bark")
    atlas.paint_tile("shroom_cap", 4, 0, (242, 162, 58), (182, 88, 24), "fur")
    atlas.paint_tile("shroom_glow", 5, 0, (254, 234, 138), (222, 158, 48), "glow")
    atlas.paint_tile("eye_cute", 6, 0, (78, 66, 42), (20, 16, 12), "eye_moth")
    atlas.save(ASSETS / "textures" / "entity" / "pebbleshell.png")

    def make_leg(name: str, x_pos: float, z_pos: float) -> dict[str, Any]:
        return make_box(name, (x_pos, -2.4, z_pos), (x_pos + 1.8, 0.8, z_pos + 1.8), atlas, "olive", pivot=(x_pos + 0.9, 0.6, z_pos + 0.9))

    head = make_box(
        "Head",
        (-3.2, 0.2, 1.3),
        (0.6, 3.2, 4.9),
        atlas,
        "olive",
        pivot=(0.4, 1.7, 3.1),
        children=[
            make_box("EyeL", (0.2, 1.1, 3.45), (1.4, 2.2, 3.85), atlas, "eye_cute", glow=150),
            make_box("EyeR", (0.2, 1.1, -0.25), (1.4, 2.2, 0.15), atlas, "eye_cute", glow=150),
            make_box("HornL", (-0.4, 2.2, 2.5), (0.6, 4.8, 3.4), atlas, "horn", pivot=(0.1, 2.4, 2.9), rot=(20.0, 0.0, -18.0)),
            make_box("HornR", (-0.4, 2.2, 0.2), (0.6, 4.8, 1.1), atlas, "horn", pivot=(0.1, 2.4, 0.6), rot=(-20.0, 0.0, -18.0)),
        ],
    )

    body = make_box(
        "Body",
        (-3.8, 2.4, -3.1),
        (3.8, 6.0, 3.1),
        atlas,
        {"north": "shell", "east": "shell", "south": "shell", "west": "shell", "up": "moss", "down": "olive"},
        pivot=(0.0, 4.2, 0.0),
        attachmentpoints=_center_ap(7.6, 3.6, 6.2),
        children=[
            make_box("ShellCap", (1.0, 3.4, 0.9), (6.6, 5.6, 5.3), atlas, "moss"),
            # Signature single glowing toadstool mushroom on baby shell!
            make_box("ShroomStem", (3.2, 5.4, 2.5), (4.4, 7.6, 3.7), atlas, "shroom_glow", glow=185, children=[
                make_box("ShroomCap", (-1.1, 2.0, -1.1), (2.3, 3.4, 2.3), atlas,
                         {"north": "shroom_cap", "east": "shroom_cap", "south": "shroom_cap", "west": "shroom_cap", "up": "shroom_cap", "down": "shroom_glow"},
                         glow={"down": 225}),
            ]),
            make_leg("LegFL", 0.6, 4.8),
            make_leg("LegFR", 0.6, -0.4),
            make_leg("LegBL", 5.2, 4.8),
            make_leg("LegBR", 5.2, -0.4),
            make_box("Tail", (7.4, 0.4, 2.3), (9.4, 1.8, 3.9), atlas, "olive", pivot=(7.5, 1.1, 3.1)),
            head,
        ],
    )

    animations = _quadruped_baby_anims(sit_drop=-1.3)
    doc = make_shape_doc("aetherkin", "pebbleshell", [body], animations)
    out = ASSETS / "shapes" / "entity" / "pebbleshell.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8", newline="\n")
    return doc


def _quadruped_baby_anims(sit_drop: float = -1.3) -> list[dict[str, Any]]:
    return [
        make_anim("idle", 36, [
            (0,  {"Body": kf(oy=0.0),   "Head": kf(rz=0.0)}),
            (18, {"Body": kf(oy=-0.15), "Head": kf(rz=4.0)}),
        ]),
        make_anim("walk", 20, [
            (0,  {"Body": kf(oy=0.18), "LegFL": kf(rz=-26.0), "LegBR": kf(rz=-26.0), "LegFR": kf(rz=24.0),  "LegBL": kf(rz=24.0)}),
            (5,  {"Body": kf(oy=-0.1), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0)}),
            (10, {"Body": kf(oy=0.18), "LegFL": kf(rz=24.0),  "LegBR": kf(rz=24.0),  "LegFR": kf(rz=-26.0), "LegBL": kf(rz=-26.0)}),
            (15, {"Body": kf(oy=-0.1), "LegFL": kf(rz=0.0),   "LegBR": kf(rz=0.0),   "LegFR": kf(rz=0.0),   "LegBL": kf(rz=0.0)}),
        ]),
        make_anim("run", 14, [
            (0, {"Body": kf(oy=0.45, rz=-5.0), "LegFL": kf(rz=-38.0), "LegFR": kf(rz=-32.0), "LegBL": kf(rz=36.0),  "LegBR": kf(rz=30.0)}),
            (7, {"Body": kf(oy=-0.2, rz=5.0),  "LegFL": kf(rz=36.0),  "LegFR": kf(rz=30.0),  "LegBL": kf(rz=-38.0), "LegBR": kf(rz=-32.0)}),
        ]),
        make_anim("sit", 36, [
            (0,  {"Body": kf(oy=sit_drop, rz=8.0), "LegFL": kf(rz=-12.0), "LegFR": kf(rz=-12.0), "LegBL": kf(rz=-45.0), "LegBR": kf(rz=-45.0), "Head": kf(rz=-6.0)}),
            (18, {"Body": kf(oy=sit_drop - 0.15, rz=8.0), "LegFL": kf(rz=-12.0), "LegFR": kf(rz=-12.0), "LegBL": kf(rz=-45.0), "LegBR": kf(rz=-45.0), "Head": kf(rz=-3.0)}),
        ]),
        make_anim("hurt", 10, [(0, {"Body": kf()}), (4, {"Body": kf(oy=0.45, rz=-12.0)}), (9, {"Body": kf()})], on_end="Stop"),
        make_anim("die", 14, [(0, {"Body": kf()}), (12, {"Body": kf(oy=-2.0, rx=90.0)})], on_end="Hold"),
    ]


# ---------------------------------------------------------------------------
# Craftable Resonance Prism & Ascension Gear Icons (32x32 painterly pixel art)
# ---------------------------------------------------------------------------

def build_item_icons() -> None:
    out_dir = ASSETS / "textures" / "item"
    out_dir.mkdir(parents=True, exist_ok=True)

    def make_prism(filename: str, metal_hi: tuple[int, int, int], metal_lo: tuple[int, int, int], gem_hi: tuple[int, int, int], gem_lo: tuple[int, int, int]):
        img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        d = ImageDraw.Draw(img)
        # Outer hex housing
        d.polygon([(16, 2), (26, 9), (26, 23), (16, 30), (6, 23), (6, 9)], fill=metal_lo, outline=(36, 24, 16, 255))
        d.polygon([(16, 4), (24, 10), (24, 22), (16, 28), (8, 22), (8, 10)], fill=metal_hi)
        # Cut clear/glowing resonance crystal core
        d.polygon([(16, 6), (22, 11), (22, 21), (16, 26), (10, 21), (10, 11)], fill=gem_lo, outline=(24, 64, 72, 255))
        d.polygon([(16, 8), (20, 12), (20, 20), (16, 24), (12, 20), (12, 12)], fill=gem_hi)
        d.polygon([(16, 9), (18, 14), (16, 19), (14, 14)], fill=(238, 255, 255, 255))
        img.save(out_dir / filename)

    make_prism("resonanceprism-copper.png", (214, 126, 74, 255), (128, 66, 36, 255), (124, 242, 244, 255), (38, 172, 188, 255))
    make_prism("resonanceprism-brass.png", (234, 188, 92, 255), (138, 96, 34, 255), (146, 252, 252, 255), (42, 188, 208, 255))

    # Temporal Brass Collar icon
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.ellipse([4, 7, 28, 25], outline=(108, 66, 36, 255), width=5)
    d.ellipse([6, 9, 26, 23], outline=(224, 178, 86, 255), width=2)
    d.polygon([(16, 17), (21, 22), (16, 29), (11, 22)], fill=(54, 218, 226, 255), outline=(112, 78, 28, 255))
    d.polygon([(16, 19), (19, 22), (16, 26), (13, 22)], fill=(214, 255, 255, 255))
    img.save(out_dir / "temporalcollar.png")

    # Tideglass Sky-Harness icon
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([5, 8, 27, 24], radius=5, fill=(138, 86, 48, 255), outline=(56, 32, 18, 255), width=2)
    d.rectangle([8, 11, 24, 21], fill=(166, 108, 62, 255), outline=(92, 54, 28, 255))
    d.rectangle([13, 5, 19, 27], fill=(218, 174, 82, 255), outline=(96, 66, 24, 255))
    d.ellipse([13, 13, 19, 19], fill=(116, 244, 248, 255), outline=(36, 128, 146, 255))
    img.save(out_dir / "skyharness.png")
