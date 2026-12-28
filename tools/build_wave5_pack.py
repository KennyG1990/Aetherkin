#!/usr/bin/env python3
"""Generates Aetherkin Wave 5's Zero-DLL Fang & Forge + Standalone pack:
  - 8 iconic multi-use materials (4 Tempest Leviathan + 4 Bogstalker — 0 dead-ends!)
  - 2 physical hunter armor sets: Monsoon Tideplate (+3.0 C Tier 4 sea-scale) & Bogveil Scale (+2.0 C Tier 4 heavy bark-scale)
  - 2 physical weapons: Tempest Halberd-Spear & Mire Cleaver-Falx (ZERO player magic!)
  - 2 craftable Trophy Jewels (`aetherkin:jewel-tidestorm` & `aetherkin:jewel-boglantern`) socketable in Fang & Forge
  - Standalone crafting recipes (`recipes/grid/wave5.json`)
  - Zero-DLL Fang & Forge pack manifest (`config/fangforge/packs/aetherkin-wave5.json`)
  - Idempotent updates to `lang/en.json`, `recipes/grid/fangforge-upgrades.json` (preserving indices 0..9, appending 10..11 ONLY!),
    and `patches/fangforge-compat.json` (exact index matching 0..11, zero duplicates!)
"""
from __future__ import annotations

import json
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
    elif shape == "fin":
        draw.polygon([(5, 26), (7, 11), (15, 4), (27, 7), (23, 19), (14, 27)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(7, 24), (16, 9), (25, 8)], fill=ch + (240,), width=2)
        draw.line([(12, 23), (22, 14)], fill=ch + (210,), width=2)
    elif shape == "organ":
        draw.ellipse((5, 7, 27, 26), fill=cm + (255,), outline=cd + (255,))
        draw.ellipse((9, 10, 20, 19), fill=ch + (230,))
        draw.ellipse((11, 11, 15, 15), fill=(255, 255, 255, 225))
    elif shape == "barb":
        draw.polygon([(6, 26), (10, 14), (17, 7), (26, 4), (27, 9), (20, 15), (15, 20), (13, 27)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(10, 22), (18, 11), (25, 6)], fill=ch + (235,), width=2)
    elif shape == "plate":
        draw.polygon([(5, 8), (16, 4), (27, 8), (25, 23), (16, 28), (7, 23)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(10, 7), (10, 24)], fill=cd + (215,), width=2)
        draw.line([(21, 7), (21, 24)], fill=cd + (215,), width=2)
        draw.polygon([(11, 10), (21, 10), (19, 18), (13, 18)], fill=ch + (185,))
    elif shape == "antler":
        draw.polygon([(7, 27), (10, 16), (16, 10), (24, 4), (27, 7), (19, 14), (14, 20), (13, 27)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(14, 14), (9, 6)], fill=cm + (255,), width=3)
        draw.line([(18, 11), (25, 14)], fill=ch + (235,), width=2)
        draw.line([(11, 21), (17, 12), (24, 6)], fill=ch + (220,), width=1)
    elif shape == "jewel":
        draw.polygon([(16, 2), (27, 11), (24, 24), (16, 30), (8, 24), (5, 11)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(16, 6), (23, 13), (16, 25), (9, 13)], fill=ch + (235,))
        draw.polygon([(12, 10), (16, 7), (18, 13), (13, 14)], fill=(255, 255, 255, 235))
    else:
        draw.polygon([(16, 3), (26, 12), (22, 26), (16, 29), (10, 26), (6, 12)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(16, 6), (22, 13), (16, 24), (10, 13)], fill=ch + (235,))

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
    "tempest": [
        ("seascale", "Tempest Sea-Scale", "scale", (74, 166, 178), (22, 66, 92), (168, 250, 248)),
        ("fincrest", "Tempest Fin-Crest", "fin", (128, 236, 236), (34, 118, 146), (224, 254, 252)),
        ("brinegland", "Pressurized Brine-Gland", "organ", (82, 198, 224), (24, 88, 126), (196, 252, 255)),
        ("coralbarb", "Tempest Coral-Barb", "barb", (242, 134, 128), (138, 48, 56), (255, 212, 202)),
    ],
    "bog": [
        ("barkplate", "Bogstalker Bark-Plate", "plate", (112, 98, 66), (44, 38, 24), (146, 180, 86)),
        ("reedantler", "Fen Reed-Antler", "antler", (134, 104, 64), (54, 38, 22), (186, 204, 108)),
        ("lanternsac", "Marsh-Lantern Sac", "organ", (222, 244, 116), (112, 158, 38), (248, 255, 194)),
        ("mirefang", "Bogstalker Mire-Fang", "barb", (94, 108, 64), (36, 44, 24), (218, 242, 126)),
    ],
}

TROPHY_JEWELS = [
    ("tidestorm", "Tidestorm Trophy Jewel", (96, 232, 236), (24, 98, 132), (218, 254, 252)),
    ("boglantern", "Bog-Lantern Trophy Jewel", (214, 244, 102), (82, 126, 32), (248, 255, 194)),
]


def build_wave5_pack() -> None:
    lang_path = ASSETS / "lang" / "en.json"
    lang = json.loads(lang_path.read_text(encoding="utf-8"))

    wave5_lang = {
        "item-creature-tidenewt": "Tide Newt",
        "item-creature-tempestleviathan": "Tempest Leviathan",
        "item-creature-mireling": "Mireling",
        "item-creature-bogstalker": "Bogstalker",
        "item-dead-creature-tidenewt": "Dead Tide Newt",
        "item-dead-creature-tempestleviathan": "Dead Tempest Leviathan",
        "item-dead-creature-mireling": "Dead Mireling",
        "item-dead-creature-bogstalker": "Dead Bogstalker",
        "aetherkin:entity-tidenewt": "Tide Newt",
        "aetherkin:entity-tempestleviathan": "Tempest Leviathan",
        "aetherkin:entity-mireling": "Mireling",
        "aetherkin:entity-bogstalker": "Bogstalker",
        "item-armor-head-tempest": "Monsoon Tideplate Helm",
        "item-armor-body-tempest": "Monsoon Tideplate Cuirass",
        "item-armor-legs-tempest": "Monsoon Tideplate Greaves",
        "item-armor-head-bogveil": "Bogveil Scale Helm",
        "item-armor-body-bogveil": "Bogveil Scale Cuirass",
        "item-armor-legs-bogveil": "Bogveil Scale Greaves",
        "item-spear-tempest": "Tempest Halberd-Spear",
        "item-falx-mire": "Mire Cleaver-Falx",
    }

    # 1. Generate 8 distinct materials + 32x32 painterly icons
    for group, rows in MATERIAL_GROUPS.items():
        states = []
        for part, title, shape, cm, cd, ch in rows:
            states.append(part)
            wave5_lang[f"item-{group}-{part}"] = title
            draw_icon(
                ASSETS / "textures" / "item" / "materials" / f"{group}-{part}.png",
                f"ak_w5_{group}_{part}",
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

    # 2. Generate 2 craftable Trophy Jewels (`aetherkin:jewel-tidestorm` & `aetherkin:jewel-boglantern`)
    jewel_states = []
    for trait, title, cm, cd, ch in TROPHY_JEWELS:
        jewel_states.append(trait)
        wave5_lang[f"item-jewel-{trait}"] = title
        draw_icon(
            ASSETS / "textures" / "item" / "upgrades" / f"jewel-{trait}.png",
            f"ak_w5_jewel_{trait}",
            "jewel",
            cm,
            cd,
            ch,
        )

    write_json(
        ASSETS / "itemtypes" / "materials" / "wave5jewel.json",
        {
            "code": "jewel",
            "maxstacksize": 16,
            "variantgroups": [{"code": "trait", "states": jewel_states}],
            "textures": {"all": {"base": "aetherkin:item/upgrades/jewel-{trait}"}},
            "creativeinventory": {"general": ["*"], "items": ["*"], "aetherkin": ["*"]},
        },
    )

    # 3. Painterly 64x64 armor & weapon textures
    draw_tile(ASSETS / "textures" / "entity" / "armor" / "tempest.png", "ak_w5_arm_tempest", (66, 152, 168), (20, 56, 82), (168, 250, 248))
    draw_tile(ASSETS / "textures" / "entity" / "armor" / "bogveil.png", "ak_w5_arm_bogveil", (108, 118, 64), (44, 48, 26), (224, 246, 118))
    draw_tile(ASSETS / "textures" / "item" / "weapons" / "tempest-spear.png", "ak_w5_w_tempest", (102, 214, 224), (24, 82, 112), (246, 152, 142))
    draw_tile(ASSETS / "textures" / "item" / "weapons" / "mire-blade.png", "ak_w5_w_mire", (128, 158, 76), (46, 54, 28), (236, 252, 128))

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

    # 4. Monsoon Tideplate Armor (Tier 4 storm-sealed coastal sea-scale armor, +3.0 C warmth)
    write_json(
        ASSETS / "itemtypes" / "armor" / "tempest.json",
        {
            "code": "armor",
            "heldTpIdleAnimation": "holdunderarm",
            "variantgroups": [
                {"code": "bodypart", "states": ["head", "body", "legs"]},
                {"code": "set", "states": ["tempest"]},
            ],
            "shapeByType": {
                "armor-head-*": {"base": "game:entity/humanoid/seraph/armor/scale/head-steel"},
                "armor-*": {"base": "game:entity/humanoid/seraph/armor/scale/{bodypart}"},
            },
            "texturesByType": {
                "*": {
                    "seraph": {"base": "game:block/transparent"},
                    "material": {"base": "aetherkin:entity/armor/tempest"},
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
                "warmth": 3.0,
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
                    "relativeProtection": 0.90,
                    "flatDamageReduction": 1.65,
                    "perTierRelativeProtectionLoss": [0.015, 0.055],
                    "perTierFlatDamageReductionLoss": [0.015, 0.055],
                },
                "statModifiers": {
                    "rangedWeaponsAcc": 0.0,
                    "healingeffectivness": -0.02,
                    "hungerrate": 0.02,
                    "walkSpeed": 0.01,
                },
            },
            "storageFlags": 128,
            "creativeinventory": {"general": ["*"], "items": ["*"], "clothing": ["*"], "aetherkin": ["*"]},
            "renderAlphaTest": 0.25,
            "durability": 1460,
            "tpHandTransformByType": armor_tp_transforms,
            "guiTransformByType": armor_gui_transforms,
        },
    )

    # 5. Bogveil Scale Armor (Tier 4 heavy mossy bark-plate bog hunter armor, +2.0 C warmth)
    write_json(
        ASSETS / "itemtypes" / "armor" / "bogveil.json",
        {
            "code": "armor",
            "heldTpIdleAnimation": "holdunderarm",
            "variantgroups": [
                {"code": "bodypart", "states": ["head", "body", "legs"]},
                {"code": "set", "states": ["bogveil"]},
            ],
            "shapeByType": {
                "armor-head-*": {"base": "game:entity/humanoid/seraph/armor/scale/head-steel"},
                "armor-*": {"base": "game:entity/humanoid/seraph/armor/scale/{bodypart}"},
            },
            "texturesByType": {
                "*": {
                    "seraph": {"base": "game:block/transparent"},
                    "material": {"base": "aetherkin:entity/armor/bogveil"},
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
                "warmth": 2.0,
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
                    "relativeProtection": 0.92,
                    "flatDamageReduction": 1.75,
                    "perTierRelativeProtectionLoss": [0.015, 0.052],
                    "perTierFlatDamageReductionLoss": [0.015, 0.052],
                },
                "statModifiers": {
                    "rangedWeaponsAcc": -0.02,
                    "healingeffectivness": -0.02,
                    "hungerrate": 0.02,
                    "walkSpeed": -0.01,
                },
            },
            "storageFlags": 128,
            "creativeinventory": {"general": ["*"], "items": ["*"], "clothing": ["*"], "aetherkin": ["*"]},
            "renderAlphaTest": 0.25,
            "durability": 1520,
            "tpHandTransformByType": armor_tp_transforms,
            "guiTransformByType": armor_gui_transforms,
        },
    )

    # 6. Tempest Halberd-Spear (Physical long-reach coral-barbed maritime spear — ZERO player magic!)
    write_json(
        ASSETS / "itemtypes" / "weapons" / "tempestspear.json",
        {
            "code": "spear",
            "class": "ItemSpear",
            "tags": ["weapon", "weapon-melee", "weapon-spear"],
            "damagedby": ["attacking"],
            "tool": "spear",
            "variantgroups": [{"code": "branch", "states": ["tempest"]}],
            "behaviors": [{"name": "AnimationAuthoritative"}],
            "shape": {"base": "game:item/tool/spear/metal-steel"},
            "textures": {"ingot": {"base": "aetherkin:item/weapons/tempest-spear"}},
            "heldTpIdleAnimation": "spearidle",
            "heldRightReadyAnimation": "spearidle",
            "heldTpHitAnimation": "spearhit",
            "attackRange": 4.25,
            "attackpower": 5.7,
            "durability": 860,
            "tooltier": 5,
            "creativeinventory": {"general": ["*"], "items": ["*"], "tools": ["*"], "aetherkin": ["*"]},
            "attributes": {
                "heldItemPitchFollow": 1,
                "damage": 8.6,
                "spearEntityCode": "game:spear-generic-steel",
            },
            "guiTransform": {"translation": {"x": 0, "y": 0, "z": 0}, "rotation": {"x": -48, "y": 40, "z": -38}, "origin": {"x": 0.5, "y": 0.5, "z": 0.5}, "scale": 1.15},
        },
    )

    # 7. Mire Cleaver-Falx (Physical heavy serrated bog-fang hunter falx — ZERO player magic!)
    write_json(
        ASSETS / "itemtypes" / "weapons" / "mirefalx.json",
        {
            "code": "falx",
            "tags": ["weapon", "weapon-melee", "weapon-sword", "tool-sword"],
            "damagedby": ["blockbreaking", "attacking"],
            "tool": "sword",
            "variantgroups": [{"code": "branch", "states": ["mire"]}],
            "behaviors": [],
            "shape": {"base": "game:item/tool/blade/falx"},
            "textures": {
                "falxstring": {"base": "game:block/transparent"},
                "thongs": {"base": "game:block/transparent"},
                "woodguard": {"base": "game:block/transparent"},
                "handle": {"base": "game:block/wood/debarked/oak"},
                "falxblade": {"base": "aetherkin:item/weapons/mire-blade"},
                "cloth": {"base": "game:block/transparent"},
                "handguard": {"base": "game:block/metal/sheet/steel1"},
                "spinerivet": {"base": "game:block/metal/sheet/steel1"},
                "pips": {"base": "game:block/transparent"},
            },
            "heldTpHitAnimation": "falxhit",
            "attackRange": 3.05,
            "attackpower": 5.8,
            "durability": 840,
            "tooltier": 5,
            "creativeinventory": {"general": ["*"], "items": ["*"], "tools": ["*"], "aetherkin": ["*"]},
            "attributes": {"heldItemPitchFollow": 0.9},
            "guiTransform": {"translation": {"x": 0, "y": 0, "z": 0}, "rotation": {"x": -89, "y": 47, "z": 33}, "origin": {"x": 0.37, "y": 0, "z": 0.48}, "scale": 1.48},
        },
    )

    # 8. Standalone Wave 5 Crafting Recipes (ALL 8 materials consumed — ZERO dead-ends!)
    standalone_recipes = [
        # Monsoon Tideplate Armor (3pc)
        {
            "ingredientPattern": "SSS,SFS",
            "ingredients": {
                "S": {"type": "item", "code": "aetherkin:tempest-seascale", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:tempest-fincrest", "quantity": 1},
            },
            "width": 3, "height": 2,
            "output": {"type": "item", "code": "aetherkin:armor-head-tempest", "quantity": 1},
        },
        {
            "ingredientPattern": "SGS,SSS,SBS",
            "ingredients": {
                "S": {"type": "item", "code": "aetherkin:tempest-seascale", "quantity": 1},
                "G": {"type": "item", "code": "aetherkin:tempest-brinegland", "quantity": 1},
                "B": {"type": "item", "code": "aetherkin:tempest-coralbarb", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-body-tempest", "quantity": 1},
        },
        {
            "ingredientPattern": "SSS,S S,B B",
            "ingredients": {
                "S": {"type": "item", "code": "aetherkin:tempest-seascale", "quantity": 1},
                "B": {"type": "item", "code": "aetherkin:tempest-coralbarb", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-legs-tempest", "quantity": 1},
        },
        # Tempest Halberd-Spear
        {
            "ingredientPattern": " BF, GW,W  ",
            "ingredients": {
                "B": {"type": "item", "code": "aetherkin:tempest-coralbarb", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:tempest-fincrest", "quantity": 1},
                "G": {"type": "item", "code": "aetherkin:tempest-brinegland", "quantity": 1},
                "W": {"type": "item", "code": "game:stick", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:spear-tempest", "quantity": 1},
        },
        # Tidestorm Trophy Jewel
        {
            "ingredientPattern": " G ,FQF, G ",
            "ingredients": {
                "G": {"type": "item", "code": "aetherkin:tempest-brinegland", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:tempest-fincrest", "quantity": 1},
                "Q": {"type": "item", "code": "game:clearquartz", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:jewel-tidestorm", "quantity": 1},
        },
        # Bogveil Scale Armor (3pc)
        {
            "ingredientPattern": "PPP,PAP",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:bog-barkplate", "quantity": 1},
                "A": {"type": "item", "code": "aetherkin:bog-reedantler", "quantity": 1},
            },
            "width": 3, "height": 2,
            "output": {"type": "item", "code": "aetherkin:armor-head-bogveil", "quantity": 1},
        },
        {
            "ingredientPattern": "PLP,PPP,PFP",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:bog-barkplate", "quantity": 1},
                "L": {"type": "item", "code": "aetherkin:bog-lanternsac", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:bog-mirefang", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-body-bogveil", "quantity": 1},
        },
        {
            "ingredientPattern": "PPP,P P,F F",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:bog-barkplate", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:bog-mirefang", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-legs-bogveil", "quantity": 1},
        },
        # Mire Cleaver-Falx
        {
            "ingredientPattern": " FA,FLW, W ",
            "ingredients": {
                "F": {"type": "item", "code": "aetherkin:bog-mirefang", "quantity": 1},
                "A": {"type": "item", "code": "aetherkin:bog-reedantler", "quantity": 1},
                "L": {"type": "item", "code": "aetherkin:bog-lanternsac", "quantity": 1},
                "W": {"type": "item", "code": "game:stick", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:falx-mire", "quantity": 1},
        },
        # Bog-Lantern Trophy Jewel
        {
            "ingredientPattern": " L ,AQA, L ",
            "ingredients": {
                "L": {"type": "item", "code": "aetherkin:bog-lanternsac", "quantity": 1},
                "A": {"type": "item", "code": "aetherkin:bog-reedantler", "quantity": 1},
                "Q": {"type": "item", "code": "game:clearquartz", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:jewel-boglantern", "quantity": 1},
        },
    ]
    write_json(ASSETS / "recipes" / "grid" / "wave5.json", standalone_recipes)

    # 9. Zero-DLL Fang & Forge Wave 5 Pack Manifest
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
        "packId": "aetherkin:wave5-monsoon-bog-families",
        "priority": 107,
        "requiredMods": ["aetherkin"],
        "dropProfiles": [
            {
                "entityPatterns": ["aetherkin:tempestleviathan"],
                "family": "aetherkin:maelstrom-draconidae",
                "carvePulls": 3,
                "suppressCrownOnBonded": True,
                "scaleConfig": {
                    "scaleAttr": "aetherScale",
                    "minSpawnScale": 0.96,
                    "maxSpawnScale": 1.40,
                    "maxScale": 4.20,
                    "baseLengthBlocks": 4.4,
                    "indeterminate": True,
                    "silverThreshold": 2.05,
                    "goldThreshold": 3.20,
                    "miniThreshold": 1.00,
                },
                "drops": [
                    d("tempest-seascale", "common", 2, 4, 1.0),
                    d("tempest-coralbarb", "uncommon", 1, 2, 0.82),
                    d("tempest-brinegland", "rare", 1, 2, 0.54),
                    d("tempest-fincrest", "mantle", 1, 1, 0.30, min_crown="silver", trophy=True),
                ],
                "partBreakDrops": [d("tempest-coralbarb", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "wings", "tail", "limbs"],
                    "weaknesses": ["pierce", "frost"],
                    "zoneBreakDrops": {
                        "head": [d("tempest-fincrest", "mantle", 1, 1, 1.0, trophy=True)],
                        "wings": [d("tempest-seascale", "common", 2, 4, 1.0), d("tempest-brinegland", "rare", 1, 1, 0.80)],
                        "tail": [d("tempest-seascale", "common", 2, 3, 1.0), d("tempest-coralbarb", "uncommon", 1, 2, 0.85)],
                    },
                    "captureDrops": [
                        d("tempest-seascale", "common", 2, 4, 1.0),
                        d("tempest-brinegland", "rare", 1, 1, 0.72),
                    ],
                },
            },
            {
                "entityPatterns": ["aetherkin:tidenewt"],
                "family": "aetherkin:maelstrom-draconidae",
                "carvePulls": 1,
                "suppressCrownOnBonded": True,
                "drops": [
                    d("tempest-seascale", "common", 1, 2, 1.0),
                    d("tempest-coralbarb", "common", 1, 1, 0.45),
                ],
            },
            {
                "entityPatterns": ["aetherkin:bogstalker"],
                "family": "aetherkin:fen-basiliscidae",
                "carvePulls": 3,
                "suppressCrownOnBonded": True,
                "scaleConfig": {
                    "scaleAttr": "aetherScale",
                    "minSpawnScale": 0.94,
                    "maxSpawnScale": 1.35,
                    "maxScale": 2.80,
                    "baseLengthBlocks": 2.9,
                    "indeterminate": True,
                    "silverThreshold": 1.70,
                    "goldThreshold": 2.25,
                    "miniThreshold": 0.98,
                },
                "drops": [
                    d("bog-barkplate", "common", 2, 4, 1.0),
                    d("bog-mirefang", "uncommon", 1, 2, 0.82),
                    d("bog-lanternsac", "rare", 1, 2, 0.56),
                    d("bog-reedantler", "mantle", 1, 1, 0.30, min_crown="silver", trophy=True),
                ],
                "partBreakDrops": [d("bog-mirefang", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "back", "tail", "limbs"],
                    "weaknesses": ["fire", "slash"],
                    "zoneBreakDrops": {
                        "head": [d("bog-reedantler", "mantle", 1, 1, 1.0, trophy=True), d("bog-mirefang", "uncommon", 1, 2, 0.90)],
                        "back": [d("bog-barkplate", "common", 2, 4, 1.0)],
                        "tail": [d("bog-lanternsac", "rare", 1, 2, 0.85)],
                    },
                    "captureDrops": [
                        d("bog-barkplate", "common", 2, 4, 1.0),
                        d("bog-lanternsac", "rare", 1, 2, 0.75),
                    ],
                },
            },
            {
                "entityPatterns": ["aetherkin:mireling"],
                "family": "aetherkin:fen-basiliscidae",
                "carvePulls": 1,
                "suppressCrownOnBonded": True,
                "drops": [
                    d("bog-barkplate", "common", 1, 2, 1.0),
                    d("bog-lanternsac", "common", 1, 1, 0.50),
                ],
            },
        ],
        "armorSets": [
            {
                "setId": "aetherkin:tempest",
                "displayName": "Monsoon Tideplate",
                "pieces": {
                    "head": "aetherkin:armor-head-tempest",
                    "body": "aetherkin:armor-body-tempest",
                    "legs": "aetherkin:armor-legs-tempest",
                },
                "upgradeParts": {
                    "lv2": "aetherkin:tempest-seascale",
                    "lv3": "aetherkin:tempest-coralbarb",
                    "lv4": "aetherkin:tempest-brinegland",
                    "lv5": "aetherkin:tempest-fincrest",
                },
                "bonus2pc": {
                    "name": "Storm-Scale Stride",
                    "summary": "+14% Ranged/Spear Power & +8% Walk Speed",
                    "stats": {"rangedWeaponsDamage": 0.14, "walkspeed": 0.08},
                },
                "bonus3pc": {
                    "name": "Monsoon Squall Guard",
                    "summary": "+20% Ranged/Spear & +16% Melee Power + Physical Storm-Sealed Sea-Scale Insulation",
                    "stats": {"rangedWeaponsDamage": 0.20, "meleeWeaponsDamage": 0.16},
                    "customHook": "aetherkin:tempest_3pc",
                },
            },
            {
                "setId": "aetherkin:bogveil",
                "displayName": "Bogveil Scale",
                "pieces": {
                    "head": "aetherkin:armor-head-bogveil",
                    "body": "aetherkin:armor-body-bogveil",
                    "legs": "aetherkin:armor-legs-bogveil",
                },
                "upgradeParts": {
                    "lv2": "aetherkin:bog-barkplate",
                    "lv3": "aetherkin:bog-mirefang",
                    "lv4": "aetherkin:bog-lanternsac",
                    "lv5": "aetherkin:bog-reedantler",
                },
                "bonus2pc": {
                    "name": "Mire Bastion",
                    "summary": "+16% Melee Power & +6% Walk Speed",
                    "stats": {"meleeWeaponsDamage": 0.16, "walkspeed": 0.06},
                },
                "bonus3pc": {
                    "name": "Fen-Walker Plate",
                    "summary": "+22% Melee & +12% Ranged Power + Physical Wax-Sealed Bog Warmth",
                    "stats": {"meleeWeaponsDamage": 0.22, "rangedWeaponsDamage": 0.12},
                    "customHook": "aetherkin:bogveil_3pc",
                },
            },
        ],
        "weaponLines": [
            {
                "code": "aetherkin:spear-tempest",
                "weaponClass": "spear",
                "ranks": [
                    {"rank": 1, "damage": 5.7, "tier": 5, "durability": 860, "sockets": 1, "majorSockets": 0},
                    {"rank": 2, "damage": 6.6, "tier": 5, "durability": 1260, "sockets": 2, "majorSockets": 0},
                    {"rank": 3, "damage": 7.6, "tier": 6, "durability": 1720, "sockets": 2, "majorSockets": 1},
                    {"rank": 4, "damage": 8.7, "tier": 6, "durability": 2250, "sockets": 3, "majorSockets": 2},
                ],
                "innateTraits": [
                    {"type": "bonusDamageVsTags", "tags": ["animal", "drifter", "bowtorn", "shiver"], "multiplier": 1.27},
                ],
            },
            {
                "code": "aetherkin:falx-mire",
                "weaponClass": "falx",
                "ranks": [
                    {"rank": 1, "damage": 5.8, "tier": 5, "durability": 840, "sockets": 1, "majorSockets": 0},
                    {"rank": 2, "damage": 6.7, "tier": 5, "durability": 1240, "sockets": 2, "majorSockets": 0},
                    {"rank": 3, "damage": 7.7, "tier": 6, "durability": 1700, "sockets": 2, "majorSockets": 1},
                    {"rank": 4, "damage": 8.8, "tier": 6, "durability": 2240, "sockets": 3, "majorSockets": 2},
                ],
                "innateTraits": [
                    {"type": "bonusDamageVsTags", "tags": ["drifter", "shiver", "wolf", "bear"], "multiplier": 1.28},
                ],
            },
        ],
        "jewels": [
            {
                "code": "aetherkin:jewel-tidestorm",
                "slotSize": "major",
                "displayLabel": "Tidestorm",
                "traits": [{"type": "bonusDamageVsTags", "tags": ["animal", "bowtorn", "drifter", "locust"], "multiplier": 1.22}],
            },
            {
                "code": "aetherkin:jewel-boglantern",
                "slotSize": "major",
                "displayLabel": "Bog-Lantern",
                "traits": [{"type": "bonusDamageVsTags", "tags": ["drifter", "shiver", "bear", "wolf"], "multiplier": 1.22}],
            },
        ],
        "trophies": [
            {"itemCode": "aetherkin:tempest-fincrest", "mountShape": "aetherkin:block/wave3trophy-strigidlantern", "mountScale": 1.0, "offsetY": 0.0},
            {"itemCode": "aetherkin:bog-reedantler", "mountShape": "aetherkin:block/wave3trophy-quartzgeode", "mountScale": 1.0, "offsetY": 0.0},
        ],
    }
    write_json(ASSETS / "config" / "fangforge" / "packs" / "aetherkin-wave5.json", pack)

    # 10. Lesson D: Preserve indices 0..9 verbatim; ONLY append indices 10..11 for Wave 5 Armor Spheres!
    upgrades_path = ASSETS / "recipes" / "grid" / "fangforge-upgrades.json"
    upgrades = json.loads(upgrades_path.read_text(encoding="utf-8"))
    assert len(upgrades) >= 10, f"Expected >= 10 base fangforge-upgrades recipes, got {len(upgrades)}"
    assert upgrades[5]["output"]["code"] == "fangforge:harpoonbolt-elder", "Unexpected fangforge-upgrades.json[5]!"
    assert upgrades[8]["ingredients"]["J"]["code"] == "aetherkin:jewel-*", "Unexpected fangforge-upgrades.json[8]!"
    assert upgrades[9]["ingredients"]["J"]["code"] == "aetherkin:jewel-*", "Unexpected fangforge-upgrades.json[9]!"

    wave5_upgrades = [
        {
            "enabled": False,
            "ingredientPattern": "AS",
            "shapeless": True,
            "ingredients": {
                "A": {"type": "item", "code": "aetherkin:armor-*-tempest", "name": "part"},
                "S": {"type": "item", "code": "fangforge:armorsphere-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:armor-{part}-tempest", "quantity": 1},
        },
        {
            "enabled": False,
            "ingredientPattern": "AS",
            "shapeless": True,
            "ingredients": {
                "A": {"type": "item", "code": "aetherkin:armor-*-bogveil", "name": "part"},
                "S": {"type": "item", "code": "fangforge:armorsphere-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:armor-{part}-bogveil", "quantity": 1},
        },
    ]

    upgrades = upgrades[:10] + wave5_upgrades
    write_json(upgrades_path, upgrades)

    # 11. Idempotently extend `patches/fangforge-compat.json` with exact indices 10..11!
    compat_path = ASSETS / "patches" / "fangforge-compat.json"
    compat = json.loads(compat_path.read_text(encoding="utf-8"))

    w5_files = {
        "aetherkin:entities/tidenewt.json",
        "aetherkin:entities/tempestleviathan.json",
        "aetherkin:entities/mireling.json",
        "aetherkin:entities/bogstalker.json",
        "aetherkin:itemtypes/weapons/tempestspear.json",
        "aetherkin:itemtypes/weapons/mirefalx.json",
        "aetherkin:itemtypes/armor/tempest.json",
        "aetherkin:itemtypes/armor/bogveil.json",
        "aetherkin:itemtypes/materials/tempest.json",
        "aetherkin:itemtypes/materials/bog.json",
    }
    compat = [
        p for p in compat
        if p.get("file") not in w5_files
        and not (
            p.get("file") == "aetherkin:recipes/grid/fangforge-upgrades.json"
            and int(p["path"].split("/")[1]) >= 10
        )
    ]

    dep = [{"modid": "fangforge"}]
    for sp in ("tempestleviathan", "tidenewt", "bogstalker", "mireling"):
        compat.append({"file": f"aetherkin:entities/{sp}.json", "op": "add", "path": "/client/behaviors/-", "value": {"code": "harvestable"}, "dependsOn": dep})
        compat.append({"file": f"aetherkin:entities/{sp}.json", "op": "add", "path": "/server/behaviors/-", "value": {"code": "harvestable", "duration": 3.5, "fixedweight": True, "drops": []}, "dependsOn": dep})

    compat.extend([
        {"file": "aetherkin:itemtypes/weapons/tempestspear.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgeweapon"}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/weapons/mirefalx.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgeweapon"}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/armor/tempest.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgearmor"}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/armor/bogveil.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgearmor"}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/materials/tempest.json", "op": "add", "path": "/behaviorsByType", "value": {"@.*(fincrest)$": [{"name": "fangforgetrophy"}]}, "dependsOn": dep},
        {"file": "aetherkin:itemtypes/materials/bog.json", "op": "add", "path": "/behaviorsByType", "value": {"@.*(reedantler)$": [{"name": "fangforgetrophy"}]}, "dependsOn": dep},
    ])
    for idx in range(10, len(upgrades)):
        compat.append({
            "file": "aetherkin:recipes/grid/fangforge-upgrades.json",
            "op": "replace",
            "path": f"/{idx}/enabled",
            "value": True,
            "dependsOn": dep,
        })
    write_json(compat_path, compat)

    # 12. Update lang/en.json cleanly
    lang.update(wave5_lang)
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
        f"WAVE5_PACK_OK: {len(all_mat_codes)} materials (0 dead-ends), 2 armor sets, "
        f"2 physical weapons, 2 Trophy Jewels, {len(standalone_recipes)} standalone recipes, "
        f"{len(upgrades)} total fangforge-upgrades recipes (indices 0..{len(upgrades)-1} matched 1:1 in fangforge-compat.json)"
    )


if __name__ == "__main__":
    build_wave5_pack()
