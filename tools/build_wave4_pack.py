#!/usr/bin/env python3
"""Generates Aetherkin Wave 4's Zero-DLL Fang & Forge + Standalone pack:
  - 8 iconic multi-use materials (4 Boreal Frost Dragon + 4 Sirocco Desert Dragon — 0 dead-ends!)
  - 2 physical hunter armor sets: Boreal Frostguard (+4.0 C Tier 4 arctic plate) & Sirocco Sunscale (agile Tier 4 desert plate)
  - 2 physical weapons: Boreal Frost-Falx & Sirocco Sand-Lance (ZERO player magic!)
  - 2 craftable Trophy Jewels (`aetherkin:jewel-glacierfang` & `aetherkin:jewel-siroccosun`) socketable in Fang & Forge
  - Standalone crafting recipes (`recipes/grid/wave4.json`)
  - Zero-DLL Fang & Forge pack manifest (`config/fangforge/packs/aetherkin-wave4.json`)
  - Idempotent updates to `lang/en.json`, `recipes/grid/fangforge-upgrades.json` (preserving indices 0..5),
    and `patches/fangforge-compat.json` (exact index matching, zero duplicates!)
"""
from __future__ import annotations

import json
import math
import random
from pathlib import Path

from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent.parent
ASSETS = ROOT / "assets" / "aetherkin"


def draw_icon(
    path: Path,
    seed: str,
    shape: str,
    cm: tuple[int, int, int],
    cd: tuple[int, int, int],
    ch: tuple[int, int, int],
) -> None:
    rng = random.Random(seed)
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    px = img.load()
    draw = ImageDraw.Draw(img)

    if shape == "scale":
        draw.polygon([(16, 4), (26, 11), (24, 24), (16, 29), (8, 24), (6, 11)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(16, 7), (22, 13), (16, 24), (10, 13)], fill=ch + (210,))
    elif shape == "horn":
        draw.polygon([(5, 25), (8, 15), (14, 9), (22, 4), (27, 7), (22, 13), (16, 17), (13, 26)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(10, 21), (16, 12), (24, 6)], fill=ch + (240,), width=2)
        draw.line([(14, 11), (13, 5)], fill=ch + (230,), width=2)
    elif shape == "organ":
        draw.ellipse((5, 7, 27, 26), fill=cm + (255,), outline=cd + (255,))
        draw.ellipse((9, 10, 20, 19), fill=ch + (230,))
        draw.ellipse((11, 11, 15, 15), fill=(255, 255, 255, 225))
    elif shape == "claw":
        draw.polygon([(7, 26), (10, 15), (16, 8), (25, 5), (27, 9), (21, 14), (16, 19), (14, 26)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(11, 22), (17, 12), (25, 7)], fill=ch + (235,), width=2)
    elif shape == "wing":
        draw.polygon([(5, 25), (7, 10), (16, 4), (27, 8), (24, 19), (14, 27)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(7, 23), (16, 9), (25, 9)], fill=ch + (230,), width=2)
        draw.line([(12, 22), (21, 15)], fill=ch + (185,), width=1)
    elif shape == "jewel":
        draw.polygon([(16, 2), (27, 11), (24, 24), (16, 30), (8, 24), (5, 11)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(16, 6), (23, 13), (16, 25), (9, 13)], fill=ch + (235,))
        draw.polygon([(12, 10), (16, 7), (18, 13), (13, 14)], fill=(255, 255, 255, 235))
    else:  # gem / heart
        draw.polygon([(16, 3), (26, 12), (22, 26), (16, 29), (10, 26), (6, 12)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(16, 6), (22, 13), (16, 24), (10, 13)], fill=ch + (235,))
        draw.ellipse((12, 9, 16, 13), fill=(255, 255, 255, 230))

    for y in range(32):
        for x in range(32):
            r, g, b, a = px[x, y]
            if a > 200:
                j = rng.randint(-8, 8)
                px[x, y] = (max(0, min(255, r + j)), max(0, min(255, g + j)), max(0, min(255, b + j)), a)

    path.parent.mkdir(parents=True, exist_ok=True)
    img.save(path)


def draw_tile(
    path: Path,
    seed: str,
    base: tuple[int, int, int],
    dark: tuple[int, int, int],
    accent: tuple[int, int, int],
) -> None:
    rng = random.Random(seed)
    img = Image.new("RGBA", (64, 64), base + (255,))
    px = img.load()
    for y in range(64):
        for x in range(64):
            row_i = y // 8
            shift = 4 if (row_i % 2 == 1) else 0
            sx = ((x + shift) % 8) / 7.0
            sy = (y % 8) / 7.0
            rim = 0.34 if (sy > 0.78 or abs(sx - 0.5) > 0.44) else 0.0
            j = rng.randint(-9, 9)
            t = max(0.0, min(1.0, 0.25 + sy * 0.34 + rim))
            r = int(base[0] * (1 - t) + dark[0] * t + j)
            g = int(base[1] * (1 - t) + dark[1] * t + j)
            b = int(base[2] * (1 - t) + dark[2] * t + j)
            if (x + shift) % 16 in (3, 4) and y % 16 in (2, 3):
                r, g, b = accent
            px[x, y] = (max(0, min(255, r)), max(0, min(255, g)), max(0, min(255, b)), 255)
    path.parent.mkdir(parents=True, exist_ok=True)
    img.save(path)


def write_json(path: Path, obj: object) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(obj, indent=2) + "\n", encoding="utf-8", newline="\n")


MATERIAL_GROUPS = {
    "boreal": [
        ("frostscale", "Boreal Frost-Scale", "scale", (184, 224, 244), (68, 114, 152), (236, 252, 255)),
        ("glacierhorn", "Boreal Glacier Crown-Horn", "horn", (196, 246, 255), (62, 134, 178), (244, 254, 255)),
        ("cryogland", "Cryogenic Frost-Gland", "organ", (118, 220, 248), (34, 98, 146), (224, 254, 255)),
        ("frostclaw", "Boreal Glacial Claw", "claw", (86, 108, 134), (28, 38, 54), (196, 246, 255)),
    ],
    "sirocco": [
        ("sunscale", "Sirocco Sun-Scale", "scale", (214, 126, 62), (104, 48, 20), (254, 214, 108)),
        ("sailmembrane", "Sirocco Sail-Membrane", "wing", (248, 194, 88), (168, 86, 26), (255, 238, 158)),
        ("sandfang", "Sirocco Sand-Fang", "claw", (156, 106, 60), (62, 36, 18), (248, 212, 134)),
        ("amberheart", "Sirocco Amber-Heart", "gem", (252, 174, 54), (144, 56, 16), (255, 242, 176)),
    ],
}

TROPHY_JEWELS = [
    ("glacierfang", "Glacier-Fang Trophy Jewel", (142, 232, 252), (44, 108, 156), (236, 254, 255)),
    ("siroccosun", "Sirocco-Sun Trophy Jewel", (252, 182, 64), (146, 64, 18), (255, 244, 178)),
]


def build_wave4_pack() -> None:
    lang_path = ASSETS / "lang" / "en.json"
    lang = json.loads(lang_path.read_text(encoding="utf-8"))

    wave4_lang = {
        "item-creature-frostling": "Frostling",
        "item-creature-borealdragon": "Boreal Dragon",
        "item-creature-duneskink": "Dune Skink",
        "item-creature-siroccodrake": "Sirocco Drake",
        "item-dead-creature-frostling": "Dead Frostling",
        "item-dead-creature-borealdragon": "Dead Boreal Dragon",
        "item-dead-creature-duneskink": "Dead Dune Skink",
        "item-dead-creature-siroccodrake": "Dead Sirocco Drake",
        "aetherkin:entity-frostling": "Frostling",
        "aetherkin:entity-borealdragon": "Boreal Dragon",
        "aetherkin:entity-duneskink": "Dune Skink",
        "aetherkin:entity-siroccodrake": "Sirocco Drake",
        "item-armor-head-boreal": "Boreal Frostguard Helm",
        "item-armor-body-boreal": "Boreal Frostguard Cuirass",
        "item-armor-legs-boreal": "Boreal Frostguard Greaves",
        "item-armor-head-sirocco": "Sirocco Sunscale Helm",
        "item-armor-body-sirocco": "Sirocco Sunscale Cuirass",
        "item-armor-legs-sirocco": "Sirocco Sunscale Greaves",
        "item-falx-boreal": "Boreal Frost-Falx",
        "item-spear-sirocco": "Sirocco Sand-Lance",
    }

    # 1. Generate 8 distinct materials + 32x32 painterly icons
    for group, rows in MATERIAL_GROUPS.items():
        states = []
        for part, title, shape, cm, cd, ch in rows:
            states.append(part)
            wave4_lang[f"item-{group}-{part}"] = title
            draw_icon(
                ASSETS / "textures" / "item" / "materials" / f"{group}-{part}.png",
                f"ak_w4_{group}_{part}",
                shape,
                cm,
                cd,
                ch,
            )

        write_json(
            ASSETS / "itemtypes" / "materials" / f"{group}.json",
            {
                "code": group,
                "maxstacksize": 64,
                "variantgroups": [{"code": "part", "states": states}],
                "textures": {"all": {"base": f"aetherkin:item/materials/{group}-{{part}}"}},
                "creativeinventory": {"general": ["*"], "items": ["*"], "aetherkin": ["*"]},
            },
        )

    # 2. Generate 2 craftable Trophy Jewels (`aetherkin:jewel-glacierfang` & `aetherkin:jewel-siroccosun`)
    jewel_states = []
    for trait, title, cm, cd, ch in TROPHY_JEWELS:
        jewel_states.append(trait)
        wave4_lang[f"item-jewel-{trait}"] = title
        draw_icon(
            ASSETS / "textures" / "item" / "upgrades" / f"jewel-{trait}.png",
            f"ak_w4_jewel_{trait}",
            "jewel",
            cm,
            cd,
            ch,
        )

    write_json(
        ASSETS / "itemtypes" / "materials" / "wave4jewel.json",
        {
            "code": "jewel",
            "maxstacksize": 16,
            "variantgroups": [{"code": "trait", "states": jewel_states}],
            "textures": {"all": {"base": "aetherkin:item/upgrades/jewel-{trait}"}},
            "creativeinventory": {"general": ["*"], "items": ["*"], "aetherkin": ["*"]},
        },
    )

    # 3. Painterly 64x64 armor & weapon textures
    draw_tile(ASSETS / "textures" / "entity" / "armor" / "boreal.png", "ak_w4_arm_boreal", (166, 206, 232), (56, 94, 134), (226, 252, 255))
    draw_tile(ASSETS / "textures" / "entity" / "armor" / "sirocco.png", "ak_w4_arm_sirocco", (208, 122, 58), (94, 44, 18), (254, 218, 112))
    draw_tile(ASSETS / "textures" / "item" / "weapons" / "boreal-blade.png", "ak_w4_w_boreal", (176, 234, 252), (56, 114, 158), (242, 254, 255))
    draw_tile(ASSETS / "textures" / "item" / "weapons" / "sirocco-spear.png", "ak_w4_w_sirocco", (236, 166, 72), (124, 58, 22), (255, 236, 148))

    armor_tp_transforms = {
        "armor-head-*": {"translation": {"x": -0.82, "y": -2.2, "z": -0.5}, "rotation": {"x": 18, "y": 169, "z": 30}, "origin": {"x": 0.5, "y": 1.7, "z": 0.5}, "scale": 0.64},
        "armor-body-*": {"translation": {"x": -1.0, "y": -1.9, "z": -0.5}, "rotation": {"x": 97, "y": -168, "z": 94}, "origin": {"x": 0.5, "y": 1.5, "z": 0.5}, "scale": 0.67},
        "armor-legs-*": {"translation": {"x": -0.7, "y": -0.6, "z": -0.4}, "rotation": {"x": 95, "y": -20, "z": -91}, "origin": {"x": 0.5, "y": 0.7, "z": 0.5}, "scale": 0.74},
    }
    armor_gui_transforms = {
        "armor-head-*": {"translation": {"x": 0, "y": 0, "z": 0}, "rotation": {"x": -26, "y": -46, "z": -180}, "origin": {"x": 0.6, "y": 1.72, "z": 0.5}, "scale": 2.0},
        "armor-body-*": {"translation": {"x": 3, "y": 0, "z": 0}, "rotation": {"x": -26, "y": -46, "z": -180}, "origin": {"x": 0.5, "y": 1.11, "z": 0.5}, "scale": 1.37},
        "armor-legs-*": {"translation": {"x": 1, "y": 0, "z": 0}, "rotation": {"x": -26, "y": -46, "z": -180}, "origin": {"x": 0.5, "y": 0.37, "z": 0.53}, "scale": 2.14},
    }

    # 4. Boreal Frostguard Armor (Heavy Tier 4 arctic dragon-scale plate, +4.0 C warmth per piece!)
    write_json(
        ASSETS / "itemtypes" / "armor" / "boreal.json",
        {
            "code": "armor",
            "heldTpIdleAnimation": "holdunderarm",
            "variantgroups": [
                {"code": "bodypart", "states": ["head", "body", "legs"]},
                {"code": "set", "states": ["boreal"]},
            ],
            "shapeByType": {
                "armor-head-*": {"base": "game:entity/humanoid/seraph/armor/scale/head-steel"},
                "armor-*": {"base": "game:entity/humanoid/seraph/armor/scale/{bodypart}"},
            },
            "texturesByType": {
                "*": {
                    "seraph": {"base": "game:block/transparent"},
                    "material": {"base": "aetherkin:entity/armor/boreal"},
                }
            },
            "behaviors": [{"name": "Wearable"}],
            "attributes": {
                "visibleDamageEffect": True,
                "footStepSound": "game:wearable/scale*",
                "clothesCategoryByType": {
                    "armor-head-*": "armorhead",
                    "armor-body-*": "armorbody",
                    "armor-legs-*": "armorlegs",
                },
                "warmth": 4.0,
                "attachableToEntity": {
                    "texturePrefixCode": "aetherkin-armor-{bodypart}-{set}",
                    "categoryCodeByType": {
                        "armor-head-*": "armorhead",
                        "armor-body-*": "armorbody",
                        "armor-legs-*": "armorlegs",
                    },
                },
                "protectionModifiers": {
                    "protectionTier": 4,
                    "relativeProtection": 0.91,
                    "flatDamageReduction": 1.7,
                    "perTierRelativeProtectionLoss": [0.015, 0.055],
                    "perTierFlatDamageReductionLoss": [0.015, 0.055],
                },
                "statModifiers": {
                    "rangedWeaponsAcc": -0.02,
                    "healingeffectivness": -0.03,
                    "hungerrate": 0.03,
                    "walkSpeed": 0.0,
                },
            },
            "storageFlags": 128,
            "creativeinventory": {"general": ["*"], "items": ["*"], "clothing": ["*"], "aetherkin": ["*"]},
            "renderAlphaTest": 0.25,
            "durability": 1480,
            "tpHandTransformByType": armor_tp_transforms,
            "guiTransformByType": armor_gui_transforms,
        },
    )

    # 5. Sirocco Sunscale Armor (Agile Tier 4 heat-vented desert hunter scale armor!)
    write_json(
        ASSETS / "itemtypes" / "armor" / "sirocco.json",
        {
            "code": "armor",
            "heldTpIdleAnimation": "holdunderarm",
            "variantgroups": [
                {"code": "bodypart", "states": ["head", "body", "legs"]},
                {"code": "set", "states": ["sirocco"]},
            ],
            "shapeByType": {
                "armor-head-*": {"base": "game:entity/humanoid/seraph/armor/scale/head-steel"},
                "armor-*": {"base": "game:entity/humanoid/seraph/armor/scale/{bodypart}"},
            },
            "texturesByType": {
                "*": {
                    "seraph": {"base": "game:block/transparent"},
                    "material": {"base": "aetherkin:entity/armor/sirocco"},
                }
            },
            "behaviors": [{"name": "Wearable"}],
            "attributes": {
                "visibleDamageEffect": True,
                "footStepSound": "game:wearable/scale*",
                "clothesCategoryByType": {
                    "armor-head-*": "armorhead",
                    "armor-body-*": "armorbody",
                    "armor-legs-*": "armorlegs",
                },
                "warmth": 0.5,
                "attachableToEntity": {
                    "texturePrefixCode": "aetherkin-armor-{bodypart}-{set}",
                    "categoryCodeByType": {
                        "armor-head-*": "armorhead",
                        "armor-body-*": "armorbody",
                        "armor-legs-*": "armorlegs",
                    },
                },
                "protectionModifiers": {
                    "protectionTier": 4,
                    "relativeProtection": 0.87,
                    "flatDamageReduction": 1.45,
                    "perTierRelativeProtectionLoss": [0.015, 0.06],
                    "perTierFlatDamageReductionLoss": [0.015, 0.06],
                },
                "statModifiers": {
                    "rangedWeaponsAcc": 0.0,
                    "healingeffectivness": -0.02,
                    "hungerrate": 0.01,
                    "walkSpeed": 0.04,
                },
            },
            "storageFlags": 128,
            "creativeinventory": {"general": ["*"], "items": ["*"], "clothing": ["*"], "aetherkin": ["*"]},
            "renderAlphaTest": 0.25,
            "durability": 1320,
            "tpHandTransformByType": armor_tp_transforms,
            "guiTransformByType": armor_gui_transforms,
        },
    )

    # 6. Boreal Frost-Falx (Physical heavy serrated frost-scale falx — ZERO player magic!)
    write_json(
        ASSETS / "itemtypes" / "weapons" / "borealfalx.json",
        {
            "code": "falx",
            "tags": ["weapon", "weapon-melee", "weapon-sword", "tool-sword"],
            "damagedby": ["blockbreaking", "attacking"],
            "tool": "sword",
            "variantgroups": [{"code": "branch", "states": ["boreal"]}],
            "behaviors": [],
            "shape": {"base": "game:item/tool/blade/falx"},
            "textures": {
                "falxstring": {"base": "game:block/transparent"},
                "thongs": {"base": "game:block/transparent"},
                "woodguard": {"base": "game:block/transparent"},
                "handle": {"base": "game:block/wood/debarked/birch"},
                "falxblade": {"base": "aetherkin:item/weapons/boreal-blade"},
                "cloth": {"base": "game:block/transparent"},
                "handguard": {"base": "game:block/metal/sheet/steel1"},
                "spinerivet": {"base": "game:block/metal/sheet/steel1"},
                "pips": {"base": "game:block/transparent"},
            },
            "heldTpHitAnimation": "falxhit",
            "attackRange": 3.0,
            "attackpower": 5.7,
            "durability": 820,
            "tooltier": 5,
            "creativeinventory": {"general": ["*"], "items": ["*"], "tools": ["*"], "aetherkin": ["*"]},
            "attributes": {"heldItemPitchFollow": 0.9},
            "guiTransform": {"translation": {"x": 0, "y": 0, "z": 0}, "rotation": {"x": -89, "y": 47, "z": 33}, "origin": {"x": 0.37, "y": 0, "z": 0.48}, "scale": 1.48},
        },
    )

    # 7. Sirocco Sand-Lance (Physical long-reach desert hunting spear — ZERO player magic!)
    write_json(
        ASSETS / "itemtypes" / "weapons" / "siroccospear.json",
        {
            "code": "spear",
            "class": "ItemSpear",
            "tags": ["weapon", "weapon-melee", "weapon-spear"],
            "damagedby": ["attacking"],
            "tool": "spear",
            "variantgroups": [{"code": "branch", "states": ["sirocco"]}],
            "behaviors": [{"name": "AnimationAuthoritative"}],
            "shape": {"base": "game:item/tool/spear/metal-steel"},
            "textures": {"steel": {"base": "aetherkin:item/weapons/sirocco-spear"}},
            "heldTpIdleAnimation": "spearidle",
            "heldRightReadyAnimation": "spearidle",
            "heldTpHitAnimation": "spearhit",
            "attackRange": 4.2,
            "attackpower": 5.6,
            "durability": 840,
            "tooltier": 5,
            "creativeinventory": {"general": ["*"], "items": ["*"], "tools": ["*"], "aetherkin": ["*"]},
            "attributes": {
                "heldItemPitchFollow": 1,
                "damage": 8.4,
                "spearEntityCode": "game:spear-generic-steel",
            },
            "guiTransform": {"translation": {"x": 0, "y": 0, "z": 0}, "rotation": {"x": -48, "y": 40, "z": -38}, "origin": {"x": 0.5, "y": 0.5, "z": 0.5}, "scale": 1.15},
        },
    )

    # 8. Standalone Wave 4 Crafting Recipes (ALL 8 materials used — ZERO dead-ends!)
    standalone_recipes = [
        # Boreal Frostguard Armor (3pc)
        {
            "ingredientPattern": "SSS,SHS",
            "ingredients": {
                "S": {"type": "item", "code": "aetherkin:boreal-frostscale", "quantity": 1},
                "H": {"type": "item", "code": "aetherkin:boreal-glacierhorn", "quantity": 1},
            },
            "width": 3, "height": 2,
            "output": {"type": "item", "code": "aetherkin:armor-head-boreal", "quantity": 1},
        },
        {
            "ingredientPattern": "SGS,SSS,SCS",
            "ingredients": {
                "S": {"type": "item", "code": "aetherkin:boreal-frostscale", "quantity": 1},
                "G": {"type": "item", "code": "aetherkin:boreal-cryogland", "quantity": 1},
                "C": {"type": "item", "code": "aetherkin:boreal-frostclaw", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-body-boreal", "quantity": 1},
        },
        {
            "ingredientPattern": "SSS,S S,C C",
            "ingredients": {
                "S": {"type": "item", "code": "aetherkin:boreal-frostscale", "quantity": 1},
                "C": {"type": "item", "code": "aetherkin:boreal-frostclaw", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-legs-boreal", "quantity": 1},
        },
        # Boreal Frost-Falx
        {
            "ingredientPattern": " CH,CGW, W ",
            "ingredients": {
                "C": {"type": "item", "code": "aetherkin:boreal-frostclaw", "quantity": 1},
                "H": {"type": "item", "code": "aetherkin:boreal-glacierhorn", "quantity": 1},
                "G": {"type": "item", "code": "aetherkin:boreal-cryogland", "quantity": 1},
                "W": {"type": "item", "code": "game:stick", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:falx-boreal", "quantity": 1},
        },
        # Glacier-Fang Trophy Jewel
        {
            "ingredientPattern": " G ,HQH, G ",
            "ingredients": {
                "G": {"type": "item", "code": "aetherkin:boreal-cryogland", "quantity": 1},
                "H": {"type": "item", "code": "aetherkin:boreal-glacierhorn", "quantity": 1},
                "Q": {"type": "item", "code": "game:clearquartz", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:jewel-glacierfang", "quantity": 1},
        },
        # Sirocco Sunscale Armor (3pc)
        {
            "ingredientPattern": "SSS,SAS",
            "ingredients": {
                "S": {"type": "item", "code": "aetherkin:sirocco-sunscale", "quantity": 1},
                "A": {"type": "item", "code": "aetherkin:sirocco-amberheart", "quantity": 1},
            },
            "width": 3, "height": 2,
            "output": {"type": "item", "code": "aetherkin:armor-head-sirocco", "quantity": 1},
        },
        {
            "ingredientPattern": "SMS,SSS,SFS",
            "ingredients": {
                "S": {"type": "item", "code": "aetherkin:sirocco-sunscale", "quantity": 1},
                "M": {"type": "item", "code": "aetherkin:sirocco-sailmembrane", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:sirocco-sandfang", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-body-sirocco", "quantity": 1},
        },
        {
            "ingredientPattern": "SSS,M M,F F",
            "ingredients": {
                "S": {"type": "item", "code": "aetherkin:sirocco-sunscale", "quantity": 1},
                "M": {"type": "item", "code": "aetherkin:sirocco-sailmembrane", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:sirocco-sandfang", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-legs-sirocco", "quantity": 1},
        },
        # Sirocco Sand-Lance
        {
            "ingredientPattern": " FA, MW,W  ",
            "ingredients": {
                "F": {"type": "item", "code": "aetherkin:sirocco-sandfang", "quantity": 1},
                "A": {"type": "item", "code": "aetherkin:sirocco-amberheart", "quantity": 1},
                "M": {"type": "item", "code": "aetherkin:sirocco-sailmembrane", "quantity": 1},
                "W": {"type": "item", "code": "game:stick", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:spear-sirocco", "quantity": 1},
        },
        # Sirocco-Sun Trophy Jewel
        {
            "ingredientPattern": " F ,AQA, F ",
            "ingredients": {
                "F": {"type": "item", "code": "aetherkin:sirocco-sandfang", "quantity": 1},
                "A": {"type": "item", "code": "aetherkin:sirocco-amberheart", "quantity": 1},
                "Q": {"type": "item", "code": "game:clearquartz", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:jewel-siroccosun", "quantity": 1},
        },
    ]
    write_json(ASSETS / "recipes" / "grid" / "wave4.json", standalone_recipes)

    # 9. Zero-DLL Fang & Forge Wave 4 Pack Manifest
    def d(code: str, rarity: str, qmin: int, qmax: int, chance: float, min_crown: str = "none", min_scale: float = 0.0, trophy: bool = False) -> dict:
        o: dict = {"code": f"aetherkin:{code}", "rarity": rarity, "qtyMin": qmin, "qtyMax": qmax, "chance": chance}
        if min_crown != "none":
            o["minCrown"] = min_crown
        if min_scale > 0:
            o["minScale"] = min_scale
        if trophy:
            o["stampTrophyRecord"] = True
        return o

    pack = {
        "packId": "aetherkin:wave4-frost-desert-dragons",
        "priority": 106,
        "requiredMods": ["aetherkin"],
        "dropProfiles": [
            {
                "entityPatterns": ["aetherkin:borealdragon"],
                "family": "aetherkin:boreal-draconidae",
                "carvePulls": 3,
                "suppressCrownOnBonded": True,
                "scaleConfig": {
                    "scaleAttr": "aetherScale",
                    "minSpawnScale": 0.96,
                    "maxSpawnScale": 1.40,
                    "maxScale": 4.00,
                    "baseLengthBlocks": 4.2,
                    "indeterminate": True,
                    "silverThreshold": 2.00,
                    "goldThreshold": 3.10,
                    "miniThreshold": 1.00,
                },
                "drops": [
                    d("boreal-frostscale", "common", 2, 4, 1.0),
                    d("boreal-frostclaw", "uncommon", 1, 2, 0.80),
                    d("boreal-cryogland", "rare", 1, 2, 0.52),
                    d("boreal-glacierhorn", "mantle", 1, 1, 0.30, min_crown="silver", trophy=True),
                ],
                "partBreakDrops": [d("boreal-frostclaw", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "wings", "tail", "limbs"],
                    "weaknesses": ["fire", "blunt"],
                    "zoneBreakDrops": {
                        "head": [d("boreal-glacierhorn", "mantle", 1, 1, 1.0, trophy=True)],
                        "wings": [d("boreal-frostscale", "common", 2, 4, 1.0), d("boreal-cryogland", "rare", 1, 1, 0.80)],
                        "tail": [d("boreal-frostscale", "common", 2, 3, 1.0), d("boreal-frostclaw", "uncommon", 1, 2, 0.85)],
                    },
                    "captureDrops": [
                        d("boreal-frostscale", "common", 2, 4, 1.0),
                        d("boreal-cryogland", "rare", 1, 1, 0.70),
                    ],
                },
            },
            {
                "entityPatterns": ["aetherkin:frostling"],
                "family": "aetherkin:boreal-draconidae",
                "carvePulls": 1,
                "suppressCrownOnBonded": True,
                "drops": [
                    d("boreal-frostscale", "common", 1, 2, 1.0),
                    d("boreal-frostclaw", "common", 1, 1, 0.45),
                ],
            },
            {
                "entityPatterns": ["aetherkin:siroccodrake"],
                "family": "aetherkin:sirocco-draconidae",
                "carvePulls": 3,
                "suppressCrownOnBonded": True,
                "scaleConfig": {
                    "scaleAttr": "aetherScale",
                    "minSpawnScale": 0.95,
                    "maxSpawnScale": 1.36,
                    "maxScale": 3.20,
                    "baseLengthBlocks": 3.6,
                    "indeterminate": True,
                    "silverThreshold": 1.85,
                    "goldThreshold": 2.55,
                    "miniThreshold": 0.99,
                },
                "drops": [
                    d("sirocco-sunscale", "common", 2, 4, 1.0),
                    d("sirocco-sailmembrane", "uncommon", 1, 2, 0.82),
                    d("sirocco-sandfang", "rare", 1, 2, 0.55),
                    d("sirocco-amberheart", "mantle", 1, 1, 0.30, min_crown="silver", trophy=True),
                ],
                "partBreakDrops": [d("sirocco-sandfang", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "wings", "tail", "limbs"],
                    "weaknesses": ["pierce", "frost"],
                    "zoneBreakDrops": {
                        "head": [d("sirocco-sandfang", "rare", 1, 2, 1.0), d("sirocco-amberheart", "mantle", 1, 1, 0.65, trophy=True)],
                        "wings": [d("sirocco-sailmembrane", "uncommon", 2, 3, 1.0)],
                        "tail": [d("sirocco-sunscale", "common", 2, 4, 1.0)],
                    },
                    "captureDrops": [
                        d("sirocco-sunscale", "common", 2, 4, 1.0),
                        d("sirocco-sailmembrane", "uncommon", 1, 2, 0.75),
                    ],
                },
            },
            {
                "entityPatterns": ["aetherkin:duneskink"],
                "family": "aetherkin:sirocco-draconidae",
                "carvePulls": 1,
                "suppressCrownOnBonded": True,
                "drops": [
                    d("sirocco-sunscale", "common", 1, 2, 1.0),
                    d("sirocco-sandfang", "common", 1, 1, 0.45),
                ],
            },
        ],
        "armorSets": [
            {
                "setId": "aetherkin:boreal",
                "displayName": "Boreal Frostguard",
                "pieces": {
                    "head": "aetherkin:armor-head-boreal",
                    "body": "aetherkin:armor-body-boreal",
                    "legs": "aetherkin:armor-legs-boreal",
                },
                "upgradeParts": {
                    "lv2": "aetherkin:boreal-frostscale",
                    "lv3": "aetherkin:boreal-frostclaw",
                    "lv4": "aetherkin:boreal-cryogland",
                    "lv5": "aetherkin:boreal-glacierhorn",
                },
                "bonus2pc": {
                    "name": "Glacier Bulwark",
                    "summary": "+14% Melee Power & +6% Walk Speed on Ice/Snow",
                    "stats": {"meleeWeaponsDamage": 0.14, "walkspeed": 0.06},
                },
                "bonus3pc": {
                    "name": "Boreal Blizzard Guard",
                    "summary": "+20% Melee & +14% Ranged Power + Physical Blizzard Thermal Insulation",
                    "stats": {"meleeWeaponsDamage": 0.20, "rangedWeaponsDamage": 0.14},
                    "customHook": "aetherkin:boreal_3pc",
                },
            },
            {
                "setId": "aetherkin:sirocco",
                "displayName": "Sirocco Sunscale",
                "pieces": {
                    "head": "aetherkin:armor-head-sirocco",
                    "body": "aetherkin:armor-body-sirocco",
                    "legs": "aetherkin:armor-legs-sirocco",
                },
                "upgradeParts": {
                    "lv2": "aetherkin:sirocco-sunscale",
                    "lv3": "aetherkin:sirocco-sailmembrane",
                    "lv4": "aetherkin:sirocco-sandfang",
                    "lv5": "aetherkin:sirocco-amberheart",
                },
                "bonus2pc": {
                    "name": "Desert Strider",
                    "summary": "+10% Walk Speed & +14% Ranged/Spear Power",
                    "stats": {"walkspeed": 0.10, "rangedWeaponsDamage": 0.14},
                },
                "bonus3pc": {
                    "name": "Sirocco Thermal Runner",
                    "summary": "+20% Ranged & +16% Melee Power + Physical Desert Heat-Venting",
                    "stats": {"rangedWeaponsDamage": 0.20, "meleeWeaponsDamage": 0.16},
                    "customHook": "aetherkin:sirocco_3pc",
                },
            },
        ],
        "weaponLines": [
            {
                "code": "aetherkin:falx-boreal",
                "weaponClass": "falx",
                "ranks": [
                    {"rank": 1, "damage": 5.7, "tier": 5, "durability": 820, "sockets": 1, "majorSockets": 0},
                    {"rank": 2, "damage": 6.6, "tier": 5, "durability": 1220, "sockets": 2, "majorSockets": 0},
                    {"rank": 3, "damage": 7.6, "tier": 6, "durability": 1680, "sockets": 2, "majorSockets": 1},
                    {"rank": 4, "damage": 8.7, "tier": 6, "durability": 2200, "sockets": 3, "majorSockets": 2},
                ],
                "innateTraits": [
                    {"type": "bonusDamageVsTags", "tags": ["drifter", "shiver", "bowtorn", "bear"], "multiplier": 1.28},
                ],
            },
            {
                "code": "aetherkin:spear-sirocco",
                "weaponClass": "spear",
                "ranks": [
                    {"rank": 1, "damage": 5.6, "tier": 5, "durability": 840, "sockets": 1, "majorSockets": 0},
                    {"rank": 2, "damage": 6.5, "tier": 5, "durability": 1240, "sockets": 2, "majorSockets": 0},
                    {"rank": 3, "damage": 7.5, "tier": 6, "durability": 1700, "sockets": 2, "majorSockets": 1},
                    {"rank": 4, "damage": 8.6, "tier": 6, "durability": 2220, "sockets": 3, "majorSockets": 2},
                ],
                "innateTraits": [
                    {"type": "bonusDamageVsTags", "tags": ["animal", "hyena", "locust", "bowtorn"], "multiplier": 1.26},
                ],
            },
        ],
        "jewels": [
            {
                "code": "aetherkin:jewel-glacierfang",
                "slotSize": "major",
                "displayLabel": "Glacier-Fang",
                "traits": [{"type": "bonusDamageVsTags", "tags": ["drifter", "shiver", "wolf", "bear"], "multiplier": 1.22}],
            },
            {
                "code": "aetherkin:jewel-siroccosun",
                "slotSize": "major",
                "displayLabel": "Sirocco-Sun",
                "traits": [{"type": "bonusDamageVsTags", "tags": ["hyena", "locust", "bowtorn", "animal"], "multiplier": 1.22}],
            },
        ],
        "trophies": [
            {"itemCode": "aetherkin:boreal-glacierhorn", "mountShape": "aetherkin:block/wave3trophy-strigidlantern", "mountScale": 1.0, "offsetY": 0.0},
            {"itemCode": "aetherkin:sirocco-amberheart", "mountShape": "aetherkin:block/wave3trophy-quartzgeode", "mountScale": 1.0, "offsetY": 0.0},
        ],
    }
    write_json(ASSETS / "config" / "fangforge" / "packs" / "aetherkin-wave4.json", pack)

    # 10. Idempotently extend `recipes/grid/fangforge-upgrades.json` (PRESERVING indices 0..5!)
    upgrades_path = ASSETS / "recipes" / "grid" / "fangforge-upgrades.json"
    upgrades = json.loads(upgrades_path.read_text(encoding="utf-8"))
    assert len(upgrades) >= 6 and upgrades[5]["output"]["code"] == "fangforge:harpoonbolt-elder", "Unexpected fangforge-upgrades.json[5]!"

    wave4_upgrades = [
        {
            "enabled": False,
            "ingredientPattern": "AS",
            "shapeless": True,
            "ingredients": {
                "A": {"type": "item", "code": "aetherkin:armor-*-boreal", "name": "part"},
                "S": {"type": "item", "code": "fangforge:armorsphere-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:armor-{part}-boreal", "quantity": 1},
        },
        {
            "enabled": False,
            "ingredientPattern": "AS",
            "shapeless": True,
            "ingredients": {
                "A": {"type": "item", "code": "aetherkin:armor-*-sirocco", "name": "part"},
                "S": {"type": "item", "code": "fangforge:armorsphere-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:armor-{part}-sirocco", "quantity": 1},
        },
        {
            "enabled": False,
            "ingredientPattern": "WJ",
            "shapeless": True,
            "ingredients": {
                "W": {"type": "item", "code": "aetherkin:falx-*", "name": "branch"},
                "J": {"type": "item", "code": "aetherkin:jewel-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:falx-{branch}", "quantity": 1},
        },
        {
            "enabled": False,
            "ingredientPattern": "WJ",
            "shapeless": True,
            "ingredients": {
                "W": {"type": "item", "code": "aetherkin:spear-*", "name": "branch"},
                "J": {"type": "item", "code": "aetherkin:jewel-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:spear-{branch}", "quantity": 1},
        },
    ]

    # Replace tail cleanly after index 5 so re-running never creates duplicate recipes!
    upgrades = upgrades[:6] + wave4_upgrades
    write_json(upgrades_path, upgrades)

    # 11. Idempotently extend `patches/fangforge-compat.json` with exact indices matching fangforge-upgrades.json!
    compat_path = ASSETS / "patches" / "fangforge-compat.json"
    compat = json.loads(compat_path.read_text(encoding="utf-8"))

    # Strip any prior Wave 4 patch entries or recipe enable indices >= 6 so re-running stays 100% deduplicated
    w4_files = {
        "aetherkin:entities/frostling.json",
        "aetherkin:entities/borealdragon.json",
        "aetherkin:entities/duneskink.json",
        "aetherkin:entities/siroccodrake.json",
        "aetherkin:itemtypes/weapons/borealfalx.json",
        "aetherkin:itemtypes/weapons/siroccospear.json",
        "aetherkin:itemtypes/armor/boreal.json",
        "aetherkin:itemtypes/armor/sirocco.json",
        "aetherkin:itemtypes/materials/boreal.json",
        "aetherkin:itemtypes/materials/sirocco.json",
    }
    compat = [
        p for p in compat
        if p.get("file") not in w4_files
        and not (
            p.get("file") == "aetherkin:recipes/grid/fangforge-upgrades.json"
            and int(p["path"].split("/")[1]) >= 6
        )
    ]

    dep = [{"modid": "fangforge"}]
    for sp in ("borealdragon", "frostling", "siroccodrake", "duneskink"):
        compat.append({"file": f"aetherkin:entities/{sp}.json", "op": "add", "path": "/client/behaviors/-", "value": {"code": "harvestable"}, "dependsOn": dep})
        compat.append({"file": f"aetherkin:entities/{sp}.json", "op": "add", "path": "/server/behaviors/-", "value": {"code": "harvestable", "duration": 3.5, "fixedweight": True, "drops": []}, "dependsOn": dep})

    compat.extend([
        {"file": "aetherkin:itemtypes/weapons/borealfalx.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgeweapon"}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/weapons/siroccospear.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgeweapon"}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/armor/boreal.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgearmor"}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/armor/sirocco.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgearmor"}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/materials/boreal.json", "op": "add", "path": "/behaviorsByType", "value": {"@.*(glacierhorn)$": [{"name": "fangforgetrophy"}]}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/materials/sirocco.json", "op": "add", "path": "/behaviorsByType", "value": {"@.*(amberheart)$": [{"name": "fangforgetrophy"}]}, "dependsOn": dep},
    ])
    for idx in range(6, len(upgrades)):
        compat.append({
            "file": "aetherkin:recipes/grid/fangforge-upgrades.json",
            "op": "replace",
            "path": f"/{idx}/enabled",
            "value": True,
            "dependsOn": dep,
        })
    write_json(compat_path, compat)

    # 12. Update lang/en.json cleanly
    lang.update(wave4_lang)
    write_json(lang_path, lang)

    # Verify zero dead-end materials!
    used_codes = set()
    for r in standalone_recipes:
        for ing in r["ingredients"].values():
            used_codes.add(ing["code"])
    all_mat_codes = {f"aetherkin:{g}-{p}" for g, rows in MATERIAL_GROUPS.items() for p, *_ in rows}
    unused = all_mat_codes - used_codes
    assert not unused, f"Dead-end materials detected: {unused}"

    print(
        f"WAVE4_PACK_OK: {len(all_mat_codes)} materials (0 dead-ends), 2 armor sets, "
        f"2 physical weapons, 2 Trophy Jewels, {len(standalone_recipes)} standalone recipes, "
        f"{len(upgrades)} total fangforge-upgrades recipes (indices 0..{len(upgrades)-1} matched 1:1 in fangforge-compat.json)"
    )


if __name__ == "__main__":
    build_wave4_pack()
