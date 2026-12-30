#!/usr/bin/env python3
"""Generates Aetherkin Wave 3's tight, zero-bloat Fang & Forge + Standalone pack:
  - 8 iconic multi-use materials (4 Glacial Strigid + 4 Quartzback Pangolin — 100% used in real recipes!)
  - 2 physical armor sets: Glacier Down Mantle (high winter warmth +3.5 C) & Quartzback Bastion (heavy Tier 4)
  - 2 physical weapons: Glacier Strigid Lance-Spear & Quartzback Cleaver-Falx (ZERO player magic!)
  - 2 glowing physical trophy/mineral lantern blocks (Glacier Crest-Lantern & Quartzback Geode-Block)
  - Standalone crafting recipes + conditionally enabled Fang & Forge upgrade/socket recipes
  - Zero-DLL Fang & Forge pack manifest (`assets/aetherkin/config/fangforge/packs/aetherkin-wave3.json`)
  - Conditional compatibility patches (`assets/aetherkin/patches/fangforge-wave3.json`)

NOTE: Respects strict one-writer boundary — NEVER mutates `lang/en.json` or any shared Wave 1/2 file!
Run directly (`python tools/build_wave3_pack.py`) to build/verify all Wave 3 gear & pack assets.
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

    if shape == "plume":
        draw.polygon([(6, 27), (9, 16), (17, 6), (26, 4), (24, 14), (17, 23), (11, 28)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(8, 25), (17, 13), (24, 6)], fill=ch + (245,), width=2)
        draw.line([(12, 16), (16, 18)], fill=cd + (180,), width=1)
        draw.line([(15, 11), (20, 13)], fill=cd + (180,), width=1)
    elif shape == "talon":
        draw.polygon([(7, 26), (9, 15), (15, 8), (24, 5), (27, 8), (21, 13), (16, 18), (14, 26)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(10, 22), (16, 12), (24, 7)], fill=ch + (235,), width=2)
    elif shape == "organ":
        draw.ellipse((5, 7, 27, 26), fill=cm + (255,), outline=cd + (255,))
        draw.ellipse((9, 10, 20, 19), fill=ch + (230,))
        draw.ellipse((11, 11, 15, 15), fill=(255, 255, 255, 220))
    elif shape == "crest":
        draw.polygon([(5, 24), (8, 12), (12, 5), (14, 14), (18, 14), (20, 5), (24, 12), (27, 24), (16, 28)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(9, 22), (12, 10), (16, 20), (20, 10), (23, 22), (16, 25)], fill=ch + (225,))
    elif shape == "scale":
        draw.polygon([(16, 4), (26, 11), (24, 24), (16, 29), (8, 24), (6, 11)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(16, 7), (22, 13), (16, 24), (10, 13)], fill=ch + (205,))
        draw.line([(10, 16), (22, 16)], fill=cd + (180,), width=1)
    elif shape == "gem":
        draw.polygon([(16, 3), (26, 12), (22, 26), (16, 29), (10, 26), (6, 12)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(16, 6), (22, 13), (16, 24), (10, 13)], fill=ch + (235,))
        draw.polygon([(12, 11), (16, 8), (17, 14), (13, 15)], fill=(255, 255, 255, 225))
    else:
        draw.rectangle((6, 6, 26, 26), fill=cm + (255,), outline=cd + (255,))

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
    pattern: str = "scale",
) -> None:
    rng = random.Random(seed)
    img = Image.new("RGBA", (64, 64), base + (255,))
    px = img.load()
    for y in range(64):
        for x in range(64):
            j = rng.randint(-9, 9)
            if pattern == "down":
                # Layered snowy down plumage with subtle glacial crystal clasps
                stroke = 0.28 + 0.25 * math.sin(x * 0.45 + y * 0.14) + 0.15 * math.cos(y * 0.35)
                t = max(0.0, min(1.0, stroke))
                r = int(base[0] * (1 - t) + dark[0] * t + j)
                g = int(base[1] * (1 - t) + dark[1] * t + j)
                b = int(base[2] * (1 - t) + dark[2] * t + j)
                if (x % 16 in (7, 8) and y % 16 in (7, 8)):
                    r, g, b = accent
            elif pattern == "geode_block":
                # Framed dark-slate trophy stone inlaid with glowing mineral crystal core
                border = x < 6 or x >= 58 or y < 6 or y >= 58
                inner_frame = (6 <= x < 10 or 54 <= x < 58 or 6 <= y < 10 or 54 <= y < 58)
                dist = math.hypot((x - 31.5) / 22.0, (y - 31.5) / 22.0)
                if border:
                    t = 0.72 + (rng.random() - 0.5) * 0.18
                    r = int(base[0] * (1 - t) + dark[0] * t)
                    g = int(base[1] * (1 - t) + dark[1] * t)
                    b = int(base[2] * (1 - t) + dark[2] * t)
                elif inner_frame:
                    r, g, b = (int(dark[0] * 0.85), int(dark[1] * 0.85), int(dark[2] * 0.85))
                elif dist < 0.72:
                    t = max(0.0, min(1.0, dist / 0.72))
                    r = int(accent[0] * (1 - t * 0.55) + base[0] * (t * 0.55) + j)
                    g = int(accent[1] * (1 - t * 0.55) + base[1] * (t * 0.55) + j)
                    b = int(accent[2] * (1 - t * 0.55) + base[2] * (t * 0.55) + j)
                else:
                    t = 0.45 + 0.25 * math.sin(x * 0.25) * math.cos(y * 0.25)
                    r = int(base[0] * (1 - t) + dark[0] * t + j)
                    g = int(base[1] * (1 - t) + dark[1] * t + j)
                    b = int(base[2] * (1 - t) + dark[2] * t + j)
            else:
                # Overlapping mineral armor shingles with luminous quartz veins
                row_i = y // 8
                shift = 4 if (row_i % 2 == 1) else 0
                sx = ((x + shift) % 8) / 7.0
                sy = (y % 8) / 7.0
                rim = 0.35 if (sy > 0.78 or abs(sx - 0.5) > 0.44) else 0.0
                t = max(0.0, min(1.0, 0.25 + sy * 0.35 + rim))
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
    "strigid": [
        ("plume", "Glacial Down-Plume", "plume", (236, 244, 250), (128, 154, 178), (192, 244, 255)),
        ("talon", "Rime-Hooked Talon", "talon", (74, 80, 96), (26, 30, 40), (178, 238, 252)),
        ("frostgland", "Crystalline Chill-Gland", "organ", (112, 214, 242), (38, 96, 134), (218, 252, 255)),
        ("crestcrown", "Strigid Antler-Crest Crown", "crest", (186, 242, 255), (66, 132, 168), (242, 254, 255)),
    ],
    "qback": [
        ("plate", "Quartzback Shingle-Plate", "scale", (118, 118, 132), (44, 42, 54), (198, 168, 244)),
        ("claw", "Excavator Ridge-Claw", "talon", (86, 88, 102), (30, 32, 42), (174, 232, 248)),
        ("geodesac", "Mineral Geode-Sac", "organ", (166, 128, 224), (66, 44, 118), (178, 246, 255)),
        ("prismcore", "Quartzback Heart-Geode", "gem", (212, 146, 255), (86, 38, 156), (186, 250, 255)),
    ],
}


def build_wave3_pack() -> dict[str, str]:
    lang_entries: dict[str, str] = {
        # Entities
        "item-creature-rimeowlet": "Rime Owlet",
        "item-creature-glacierstrigid": "Glacier Strigid",
        "item-creature-geodekit": "Geode Kit",
        "item-creature-quartzback": "Quartzback Pangolin",
        # Armor & Weapons (100% physical MH-style forged gear!)
        "item-armor-head-strigid": "Glacier Down Mantle Hood",
        "item-armor-body-strigid": "Glacier Down Mantle Coat",
        "item-armor-legs-strigid": "Glacier Down Mantle Greaves",
        "item-armor-head-quartzback": "Quartzback Bastion Helm",
        "item-armor-body-quartzback": "Quartzback Bastion Cuirass",
        "item-armor-legs-quartzback": "Quartzback Bastion Greaves",
        "item-spear-strigid": "Glacier Strigid Lance-Spear",
        "item-falx-quartzback": "Quartzback Cleaver-Falx",
        # Trophy & Mineral Lantern Blocks
        "block-wave3trophy-strigidlantern": "Glacier Strigid Crest-Lantern",
        "block-wave3trophy-quartzgeode": "Quartzback Resonant Geode-Block",
    }

    # 1. Generate all 8 Wave 3 materials + 32x32 painterly icons
    for group, rows in MATERIAL_GROUPS.items():
        states = []
        for part, title, shape, cm, cd, ch in rows:
            states.append(part)
            lang_entries[f"item-{group}-{part}"] = title
            draw_icon(
                ASSETS / "textures" / "item" / "materials" / f"{group}-{part}.png",
                f"ak_w3_{group}_{part}",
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
                "behaviors": [],
                "textures": {"all": {"base": f"aetherkin:item/materials/{group}-{{part}}"}},
                "creativeinventory": {"general": ["*"], "items": ["*"], "aetherkin": ["*"]},
            },
        )

    # 2. Painterly 64x64 armor, weapon & trophy block textures
    draw_tile(ASSETS / "textures" / "entity" / "armor" / "strigid.png", "ak_w3_arm_strigid", (234, 242, 248), (118, 146, 174), (176, 242, 255), pattern="down")
    draw_tile(ASSETS / "textures" / "entity" / "armor" / "quartzback.png", "ak_w3_arm_qback", (108, 108, 122), (40, 38, 50), (206, 152, 252), pattern="scale")
    draw_tile(ASSETS / "textures" / "item" / "weapons" / "strigid-spear.png", "ak_w3_w_strigid", (186, 232, 248), (64, 114, 148), (236, 252, 255), pattern="scale")
    draw_tile(ASSETS / "textures" / "item" / "weapons" / "quartzback-blade.png", "ak_w3_w_qback", (152, 128, 186), (52, 46, 68), (192, 246, 255), pattern="scale")
    draw_tile(ASSETS / "textures" / "block" / "wave3trophy-strigidlantern.png", "ak_w3_blk_strigid", (124, 152, 176), (52, 68, 86), (206, 248, 255), pattern="geode_block")
    draw_tile(ASSETS / "textures" / "block" / "wave3trophy-quartzgeode.png", "ak_w3_blk_qback", (98, 94, 114), (36, 34, 46), (208, 162, 255), pattern="geode_block")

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

    # 3. Glacier Down Mantle Armor (Tier 3 agile alpine fur/down armor, +3.5 C winter warmth per piece!)
    write_json(
        ASSETS / "itemtypes" / "armor" / "strigid.json",
        {
            "code": "armor",
            "heldTpIdleAnimation": "holdunderarm",
            "variantgroups": [
                {"code": "bodypart", "states": ["head", "body", "legs"]},
                {"code": "set", "states": ["strigid"]},
            ],
            "shapeByType": {
                "armor-*": {"base": "game:entity/humanoid/seraph/armor/hide/bear/{bodypart}"},
            },
            "texturesByType": {
                "*": {
                    "seraph": {"base": "game:block/transparent"},
                    "material": {"base": "aetherkin:entity/armor/strigid"},
                }
            },
            "behaviors": [{"name": "Wearable"}],
            "attributes": {
                "visibleDamageEffect": True,
                "footStepSound": "game:wearable/leather*",
                "clothesCategoryByType": {
                    "armor-head-*": "armorhead",
                    "armor-body-*": "armorbody",
                    "armor-legs-*": "armorlegs",
                },
                "warmth": 3.5,
                "attachableToEntity": {
                    "texturePrefixCode": "aetherkin-armor-{bodypart}-{set}",
                    "categoryCodeByType": {
                        "armor-head-*": "armorhead",
                        "armor-body-*": "armorbody",
                        "armor-legs-*": "armorlegs",
                    },
                },
                "protectionModifiers": {
                    "protectionTier": 3,
                    "relativeProtection": 0.84,
                    "flatDamageReduction": 1.25,
                    "perTierRelativeProtectionLoss": [0.02, 0.07],
                    "perTierFlatDamageReductionLoss": [0.02, 0.07],
                },
                "statModifiers": {
                    "rangedWeaponsAcc": 0.0,
                    "healingeffectivness": -0.02,
                    "hungerrate": 0.02,
                    "walkSpeed": 0.03,
                },
            },
            "storageFlags": 128,
            "creativeinventory": {"general": ["*"], "items": ["*"], "clothing": ["*"], "aetherkin": ["*"]},
            "renderAlphaTest": 0.25,
            "durability": 1050,
            "tpHandTransformByType": armor_tp_transforms,
            "guiTransformByType": armor_gui_transforms,
        },
    )

    # 4. Quartzback Bastion Armor (Heavy Protection Tier 4 subterranean pangolin-shingle armor!)
    write_json(
        ASSETS / "itemtypes" / "armor" / "quartzback.json",
        {
            "code": "armor",
            "heldTpIdleAnimation": "holdunderarm",
            "variantgroups": [
                {"code": "bodypart", "states": ["head", "body", "legs"]},
                {"code": "set", "states": ["quartzback"]},
            ],
            "shapeByType": {
                "armor-head-*": {"base": "game:entity/humanoid/seraph/armor/scale/head-steel"},
                "armor-*": {"base": "game:entity/humanoid/seraph/armor/scale/{bodypart}"},
            },
            "texturesByType": {
                "*": {
                    "seraph": {"base": "game:block/transparent"},
                    "material": {"base": "aetherkin:entity/armor/quartzback"},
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
                "warmth": 1.5,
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
                    "flatDamageReduction": 1.8,
                    "perTierRelativeProtectionLoss": [0.015, 0.055],
                    "perTierFlatDamageReductionLoss": [0.015, 0.055],
                },
                "statModifiers": {
                    "rangedWeaponsAcc": -0.04,
                    "healingeffectivness": -0.05,
                    "hungerrate": 0.05,
                    "walkSpeed": -0.03,
                },
            },
            "storageFlags": 128,
            "creativeinventory": {"general": ["*"], "items": ["*"], "clothing": ["*"], "aetherkin": ["*"]},
            "renderAlphaTest": 0.25,
            "durability": 1550,
            "tpHandTransformByType": armor_tp_transforms,
            "guiTransformByType": armor_gui_transforms,
        },
    )

    # 5. Glacier Strigid Lance-Spear (Physical long-reach alpine hunter spear — ZERO spells!)
    write_json(
        ASSETS / "itemtypes" / "weapons" / "strigidspear.json",
        {
            "code": "spear",
            "class": "ItemSpear",
            "tags": ["weapon", "weapon-melee", "weapon-spear"],
            "damagedby": ["attacking"],
            "tool": "spear",
            "variantgroups": [{"code": "branch", "states": ["strigid"]}],
            "behaviors": [{"name": "AnimationAuthoritative"}],
            "shape": {"base": "game:item/tool/spear/metal-steel"},
            "textures": {"steel": {"base": "aetherkin:item/weapons/strigid-spear"}},
            "heldTpIdleAnimation": "spearidle",
            "heldRightReadyAnimation": "spearidle",
            "heldTpHitAnimation": "spearhit",
            "attackRange": 4.1,
            "attackpower": 5.4,
            "durability": 780,
            "tooltier": 4,
            "creativeinventory": {"general": ["*"], "items": ["*"], "tools": ["*"], "aetherkin": ["*"]},
            "attributes": {
                "heldItemPitchFollow": 1,
                "damage": 8.0,
                "spearEntityCode": "game:spear-generic-steel",
            },
            "guiTransform": {"translation": {"x": 0, "y": 0, "z": 0}, "rotation": {"x": -48, "y": 40, "z": -38}, "origin": {"x": 0.5, "y": 0.5, "z": 0.5}, "scale": 1.15},
        },
    )

    # 6. Quartzback Cleaver-Falx (Physical heavy crystal-edged subterranean falx — ZERO spells!)
    write_json(
        ASSETS / "itemtypes" / "weapons" / "quartzbackblade.json",
        {
            "code": "falx",
            "tags": ["weapon", "weapon-melee", "weapon-sword", "tool-sword"],
            "damagedby": ["blockbreaking", "attacking"],
            "tool": "sword",
            "variantgroups": [{"code": "branch", "states": ["quartzback"]}],
            "behaviors": [],
            "shape": {"base": "game:item/tool/blade/falx"},
            "textures": {
                "falxstring": {"base": "game:block/transparent"},
                "thongs": {"base": "game:block/transparent"},
                "woodguard": {"base": "game:block/transparent"},
                "handle": {"base": "game:block/wood/debarked/oak"},
                "falxblade": {"base": "aetherkin:item/weapons/quartzback-blade"},
                "cloth": {"base": "game:block/transparent"},
                "handguard": {"base": "game:block/metal/sheet/iron1"},
                "spinerivet": {"base": "game:block/metal/sheet/iron1"},
                "pips": {"base": "game:block/transparent"},
            },
            "heldTpHitAnimation": "falxhit",
            "attackRange": 2.95,
            "attackpower": 5.5,
            "durability": 760,
            "tooltier": 4,
            "creativeinventory": {"general": ["*"], "items": ["*"], "tools": ["*"], "aetherkin": ["*"]},
            "attributes": {"heldItemPitchFollow": 0.9},
            "guiTransform": {"translation": {"x": 0, "y": 0, "z": 0}, "rotation": {"x": -89, "y": 47, "z": 33}, "origin": {"x": 0.37, "y": 0, "z": 0.48}, "scale": 1.48},
        },
    )

    # 7. Physical Trophy & Luminous Mineral Lantern Blocks
    write_json(
        ASSETS / "blocktypes" / "wave3trophy.json",
        {
            "code": "wave3trophy",
            "variantgroups": [{"code": "kind", "states": ["strigidlantern", "quartzgeode"]}],
            "drawtype": "Cube",
            "blockmaterialByType": {
                "wave3trophy-strigidlantern": "Wood",
                "wave3trophy-quartzgeode": "Stone",
            },
            "resistance": 3.0,
            "lightAbsorption": 99,
            "lightHsvByType": {
                "wave3trophy-strigidlantern": [34, 4, 15],
                "wave3trophy-quartzgeode": [48, 5, 16],
            },
            "textures": {"all": {"base": "aetherkin:block/wave3trophy-{kind}"}},
            "creativeinventory": {"general": ["*"], "decorative": ["*"], "aetherkin": ["*"]},
            "soundsByType": {
                "wave3trophy-strigidlantern": {"place": "game:block/planks", "hit": "game:block/planks", "break": "game:block/planks"},
                "wave3trophy-quartzgeode": {"place": "game:block/rock-hit-pickaxe", "hit": "game:block/rock-hit-pickaxe", "break": "game:block/rock-break-pickaxe"},
            },
        },
    )

    # 8. Standalone Crafting Recipes (ALL 8 materials actively consumed — ZERO dead-end items!)
    standalone_recipes = [
        # Glacier Down Mantle Armor (3pc)
        {
            "ingredientPattern": "PPP,PCP",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:strigid-plume", "quantity": 1},
                "C": {"type": "item", "code": "aetherkin:strigid-crestcrown", "quantity": 1},
            },
            "width": 3, "height": 2,
            "output": {"type": "item", "code": "aetherkin:armor-head-strigid", "quantity": 1},
        },
        {
            "ingredientPattern": "PFP,PPP,PTP",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:strigid-plume", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:strigid-frostgland", "quantity": 1},
                "T": {"type": "item", "code": "aetherkin:strigid-talon", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-body-strigid", "quantity": 1},
        },
        {
            "ingredientPattern": "PPP,P P,T T",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:strigid-plume", "quantity": 1},
                "T": {"type": "item", "code": "aetherkin:strigid-talon", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-legs-strigid", "quantity": 1},
        },
        # Glacier Strigid Lance-Spear
        {
            "ingredientPattern": " CT, FS,S  ",
            "ingredients": {
                "C": {"type": "item", "code": "aetherkin:strigid-crestcrown", "quantity": 1},
                "T": {"type": "item", "code": "aetherkin:strigid-talon", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:strigid-frostgland", "quantity": 1},
                "S": {"type": "item", "code": "game:stick", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:spear-strigid", "quantity": 1},
        },
        # Glacier Strigid Crest-Lantern Block
        {
            "ingredientPattern": "PCP,WFW,WWW",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:strigid-plume", "quantity": 1},
                "C": {"type": "item", "code": "aetherkin:strigid-crestcrown", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:strigid-frostgland", "quantity": 1},
                "W": {"type": "item", "code": "game:plank-*", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "block", "code": "aetherkin:wave3trophy-strigidlantern", "quantity": 2},
        },
        # Quartzback Bastion Armor (3pc)
        {
            "ingredientPattern": "PPP,PMP",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:qback-plate", "quantity": 1},
                "M": {"type": "item", "code": "aetherkin:qback-prismcore", "quantity": 1},
            },
            "width": 3, "height": 2,
            "output": {"type": "item", "code": "aetherkin:armor-head-quartzback", "quantity": 1},
        },
        {
            "ingredientPattern": "PGP,PPP,PCP",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:qback-plate", "quantity": 1},
                "G": {"type": "item", "code": "aetherkin:qback-geodesac", "quantity": 1},
                "C": {"type": "item", "code": "aetherkin:qback-claw", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-body-quartzback", "quantity": 1},
        },
        {
            "ingredientPattern": "PPP,P P,C C",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:qback-plate", "quantity": 1},
                "C": {"type": "item", "code": "aetherkin:qback-claw", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-legs-quartzback", "quantity": 1},
        },
        # Quartzback Cleaver-Falx
        {
            "ingredientPattern": " CM,CGS, S ",
            "ingredients": {
                "C": {"type": "item", "code": "aetherkin:qback-claw", "quantity": 1},
                "M": {"type": "item", "code": "aetherkin:qback-prismcore", "quantity": 1},
                "G": {"type": "item", "code": "aetherkin:qback-geodesac", "quantity": 1},
                "S": {"type": "item", "code": "game:stick", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:falx-quartzback", "quantity": 1},
        },
        # Quartzback Resonant Geode-Block
        {
            "ingredientPattern": "PMP,QGQ,PPP",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:qback-plate", "quantity": 1},
                "M": {"type": "item", "code": "aetherkin:qback-prismcore", "quantity": 1},
                "G": {"type": "item", "code": "aetherkin:qback-geodesac", "quantity": 1},
                "Q": {"type": "item", "code": "game:clearquartz", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "block", "code": "aetherkin:wave3trophy-quartzgeode", "quantity": 2},
        },
    ]
    write_json(ASSETS / "recipes" / "grid" / "wave3.json", standalone_recipes)

    # 9. Fang & Forge Upgrade & Jewel-Socketing Recipes (disabled by default; enabled ONLY when fangforge is installed!)
    ff_recipes = [
        {
            "enabled": False,
            "ingredientPattern": "AS",
            "shapeless": True,
            "ingredients": {
                "A": {"type": "item", "code": "aetherkin:armor-*-strigid", "name": "part"},
                "S": {"type": "item", "code": "fangforge:armorsphere-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:armor-{part}-strigid", "quantity": 1},
        },
        {
            "enabled": False,
            "ingredientPattern": "AS",
            "shapeless": True,
            "ingredients": {
                "A": {"type": "item", "code": "aetherkin:armor-*-quartzback", "name": "part"},
                "S": {"type": "item", "code": "fangforge:armorsphere-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:armor-{part}-quartzback", "quantity": 1},
        },
    ]
    write_json(ASSETS / "recipes" / "grid" / "wave3-fangforge.json", ff_recipes)

    # 10. Zero-DLL Fang & Forge Pack Manifest for Wave 3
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
        "packId": "aetherkin:wave3-tundra-cavern",
        "priority": 105,
        "requiredMods": ["aetherkin"],
        "dropProfiles": [
            {
                "entityPatterns": ["aetherkin:glacierstrigid"],
                "family": "aetherkin:glacial-strigidae",
                "carvePulls": 2,
                "suppressCrownOnBonded": True,
                "scaleConfig": {
                    "scaleAttr": "aetherScale",
                    "minSpawnScale": 0.94,
                    "maxSpawnScale": 1.32,
                    "maxScale": 2.20,
                    "baseLengthBlocks": 2.9,
                    "indeterminate": True,
                    "silverThreshold": 1.55,
                    "goldThreshold": 1.95,
                    "miniThreshold": 0.98,
                },
                "drops": [
                    d("strigid-plume", "common", 2, 4, 1.0),
                    d("strigid-talon", "uncommon", 1, 2, 0.80),
                    d("strigid-frostgland", "rare", 1, 2, 0.50),
                    d("strigid-crestcrown", "mantle", 1, 1, 0.28, min_crown="silver", trophy=True),
                ],
                "partBreakDrops": [d("strigid-talon", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "wings", "tail", "limbs"],
                    "weaknesses": ["pierce", "fire"],
                    "zoneBreakDrops": {
                        "head": [d("strigid-crestcrown", "mantle", 1, 1, 1.0, trophy=True)],
                        "wings": [d("strigid-plume", "common", 2, 4, 1.0), d("strigid-frostgland", "rare", 1, 1, 0.75)],
                        "limbs": [d("strigid-talon", "uncommon", 2, 2, 1.0)],
                    },
                    "captureDrops": [
                        d("strigid-plume", "common", 2, 3, 1.0),
                        d("strigid-frostgland", "rare", 1, 1, 0.65),
                    ],
                },
            },
            {
                "entityPatterns": ["aetherkin:rimeowlet"],
                "family": "aetherkin:glacial-strigidae",
                "carvePulls": 1,
                "suppressCrownOnBonded": True,
                "drops": [
                    d("strigid-plume", "common", 1, 2, 1.0),
                    d("strigid-talon", "common", 1, 1, 0.45),
                ],
            },
            {
                "entityPatterns": ["aetherkin:quartzback"],
                "family": "aetherkin:cavern-manidae",
                "carvePulls": 2,
                "suppressCrownOnBonded": True,
                "scaleConfig": {
                    "scaleAttr": "aetherScale",
                    "minSpawnScale": 0.94,
                    "maxSpawnScale": 1.34,
                    "maxScale": 2.30,
                    "baseLengthBlocks": 2.6,
                    "indeterminate": True,
                    "silverThreshold": 1.60,
                    "goldThreshold": 2.00,
                    "miniThreshold": 0.98,
                },
                "drops": [
                    d("qback-plate", "common", 2, 4, 1.0),
                    d("qback-claw", "uncommon", 1, 2, 0.80),
                    d("qback-geodesac", "rare", 1, 2, 0.50),
                    d("qback-prismcore", "mantle", 1, 1, 0.28, min_crown="silver", trophy=True),
                ],
                "partBreakDrops": [d("qback-claw", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "carapace", "tail", "limbs"],
                    "weaknesses": ["blunt", "pierce"],
                    "zoneBreakDrops": {
                        "carapace": [d("qback-prismcore", "mantle", 1, 1, 1.0, trophy=True)],
                        "tail": [d("qback-plate", "common", 2, 4, 1.0), d("qback-geodesac", "rare", 1, 1, 0.75)],
                        "limbs": [d("qback-claw", "uncommon", 2, 2, 1.0)],
                    },
                    "captureDrops": [
                        d("qback-plate", "common", 2, 3, 1.0),
                        d("qback-geodesac", "rare", 1, 1, 0.65),
                    ],
                },
            },
            {
                "entityPatterns": ["aetherkin:geodekit"],
                "family": "aetherkin:cavern-manidae",
                "carvePulls": 1,
                "suppressCrownOnBonded": True,
                "drops": [
                    d("qback-plate", "common", 1, 2, 1.0),
                    d("qback-claw", "common", 1, 1, 0.45),
                ],
            },
        ],
        "armorSets": [
            {
                "setId": "aetherkin:strigid",
                "displayName": "Glacier Down Mantle",
                "pieces": {
                    "head": "aetherkin:armor-head-strigid",
                    "body": "aetherkin:armor-body-strigid",
                    "legs": "aetherkin:armor-legs-strigid",
                },
                "upgradeParts": {
                    "lv2": "aetherkin:strigid-plume",
                    "lv3": "aetherkin:strigid-talon",
                    "lv4": "aetherkin:strigid-frostgland",
                    "lv5": "aetherkin:strigid-crestcrown",
                },
                "bonus2pc": {
                    "name": "Alpine Stride",
                    "summary": "+7% Walk Speed & +12% Ranged/Spear Precision",
                    "stats": {"walkspeed": 0.07, "rangedWeaponsDamage": 0.12},
                },
                "bonus3pc": {
                    "name": "Glacial Down Insulation",
                    "summary": "+15% Ranged & +12% Melee Damage + Blizzard Thermal Resilience",
                    "stats": {"rangedWeaponsDamage": 0.15, "meleeWeaponsDamage": 0.12},
                    "customHook": "fangforge:ursine_warmth_3pc",
                },
            },
            {
                "setId": "aetherkin:quartzback",
                "displayName": "Quartzback Bastion",
                "pieces": {
                    "head": "aetherkin:armor-head-quartzback",
                    "body": "aetherkin:armor-body-quartzback",
                    "legs": "aetherkin:armor-legs-quartzback",
                },
                "upgradeParts": {
                    "lv2": "aetherkin:qback-plate",
                    "lv3": "aetherkin:qback-claw",
                    "lv4": "aetherkin:qback-geodesac",
                    "lv5": "aetherkin:qback-prismcore",
                },
                "bonus2pc": {
                    "name": "Cavern Bulwark",
                    "summary": "+12% Melee Impact & +12% Mining Speed",
                    "stats": {"meleeWeaponsDamage": 0.12, "miningSpeedMul": 0.12},
                },
                "bonus3pc": {
                    "name": "Geode Juggernaut",
                    "summary": "+20% Melee Impact, +25% Mining Speed & Heavy Footing (+4% Walk Speed)",
                    "stats": {"meleeWeaponsDamage": 0.20, "miningSpeedMul": 0.25, "walkspeed": 0.04},
                },
            },
        ],
        "weaponLines": [
            {
                "code": "aetherkin:spear-strigid",
                "weaponClass": "spear",
                "ranks": [
                    {"rank": 1, "damage": 5.4, "tier": 4, "durability": 780, "sockets": 1, "majorSockets": 0},
                    {"rank": 2, "damage": 6.2, "tier": 4, "durability": 1120, "sockets": 2, "majorSockets": 0},
                    {"rank": 3, "damage": 7.1, "tier": 5, "durability": 1520, "sockets": 2, "majorSockets": 1},
                    {"rank": 4, "damage": 8.1, "tier": 6, "durability": 1960, "sockets": 3, "majorSockets": 2},
                ],
                "innateTraits": [
                    {"type": "bonusDamageVsTags", "tags": ["predator", "rust-creature"], "multiplier": 1.25},
                ],
            },
            {
                "code": "aetherkin:falx-quartzback",
                "weaponClass": "falx",
                "ranks": [
                    {"rank": 1, "damage": 5.5, "tier": 4, "durability": 760, "sockets": 1, "majorSockets": 0},
                    {"rank": 2, "damage": 6.4, "tier": 4, "durability": 1140, "sockets": 2, "majorSockets": 0},
                    {"rank": 3, "damage": 7.3, "tier": 5, "durability": 1580, "sockets": 2, "majorSockets": 1},
                    {"rank": 4, "damage": 8.4, "tier": 6, "durability": 2080, "sockets": 3, "majorSockets": 2},
                ],
                "innateTraits": [
                    {"type": "bonusDamageVsTags", "tags": ["rust-creature", "mechanical"], "multiplier": 1.30},
                ],
            },
        ],
        "trophies": [
            {"itemCode": "aetherkin:strigid-crestcrown", "mountShape": "aetherkin:block/wave3trophy-strigidlantern", "mountScale": 1.0, "offsetY": 0.0},
            {"itemCode": "aetherkin:qback-prismcore", "mountShape": "aetherkin:block/wave3trophy-quartzgeode", "mountScale": 1.0, "offsetY": 0.0},
        ],
    }
    write_json(ASSETS / "config" / "fangforge" / "packs" / "aetherkin-wave3.json", pack)

    # 11. Conditional Fang & Forge Patches (activate ONLY when fangforge is loaded — 0 warnings standalone!)
    patches = []
    for sp in ("rimeowlet", "glacierstrigid", "geodekit", "quartzback"):
        patches.append({
            "file": f"aetherkin:entities/{sp}.json",
            "op": "add",
            "path": "/client/behaviors/-",
            "value": {"code": "harvestable"},
            "dependsOn": [{"modid": "fangforge"}],
        })
        patches.append({
            "file": f"aetherkin:entities/{sp}.json",
            "op": "add",
            "path": "/server/behaviors/-",
            "value": {"code": "harvestable", "duration": 3.5, "fixedweight": True, "drops": []},
            "dependsOn": [{"modid": "fangforge"}],
        })

    patches.extend([
        {"file": "aetherkin:itemtypes/weapons/strigidspear.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgeweapon"}, "dependsOn": [{"modid": "fangforge"}]},
        {"file": "aetherkin:itemtypes/weapons/quartzbackblade.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgeweapon"}, "dependsOn": [{"modid": "fangforge"}]},
        {"file": "aetherkin:itemtypes/armor/strigid.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgearmor"}, "dependsOn": [{"modid": "fangforge"}]},
        {"file": "aetherkin:itemtypes/armor/quartzback.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgearmor"}, "dependsOn": [{"modid": "fangforge"}]},
        {"file": "aetherkin:itemtypes/materials/strigid.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgetrophy"}, "dependsOn": [{"modid": "fangforge"}]},
        {"file": "aetherkin:itemtypes/materials/qback.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgetrophy"}, "dependsOn": [{"modid": "fangforge"}]},
    ])
    for idx in range(len(ff_recipes)):
        patches.append({
            "file": "aetherkin:recipes/grid/wave3-fangforge.json",
            "op": "replace",
            "path": f"/{idx}/enabled",
            "value": True,
            "dependsOn": [{"modid": "fangforge"}],
        })

    write_json(ASSETS / "patches" / "fangforge-wave3.json", patches)

    # Verify zero dead-end materials!
    used_codes = set()
    for r in standalone_recipes:
        for ing in r["ingredients"].values():
            used_codes.add(ing["code"])
    all_mat_codes = {f"aetherkin:{g}-{p}" for g, rows in MATERIAL_GROUPS.items() for p, *_ in rows}
    unused = all_mat_codes - used_codes
    assert not unused, f"Dead-end materials detected: {unused}"

    print(
        f"WAVE3_PACK_OK: {len(all_mat_codes)} materials (0 dead-ends), 2 armor sets, "
        f"2 physical weapons, 2 trophy lantern blocks, {len(standalone_recipes)} standalone recipes, "
        f"{len(ff_recipes)} conditional Fang & Forge recipes, {len(patches)} conditional patches"
    )
    return lang_entries


if __name__ == "__main__":
    build_wave3_pack()
