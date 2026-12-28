#!/usr/bin/env python3
"""Generates Aetherkin's 71 creature materials, Phase 1 Sovereign Stormguard armor & weapons,
conditional Fang & Forge compatibility patches, zero-DLL Fang & Forge pack JSON, recipes & lang keys.
"""
from __future__ import annotations

import json
import math
import random
from pathlib import Path
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent.parent
ASSETS = ROOT / "assets" / "aetherkin"


def draw_icon(path: Path, seed: str, shape: str, cm: tuple[int, int, int], cd: tuple[int, int, int], ch: tuple[int, int, int]):
    rng = random.Random(seed)
    img = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    px = img.load()
    draw = ImageDraw.Draw(img)

    if shape == "scale":
        draw.polygon([(16, 4), (26, 12), (24, 24), (16, 29), (8, 24), (6, 12)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(16, 7), (22, 13), (16, 24), (10, 13)], fill=ch + (185,))
    elif shape == "horn":
        draw.polygon([(6, 25), (9, 16), (14, 10), (21, 5), (27, 7), (23, 12), (17, 16), (13, 25)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(16, 10), (21, 3)], fill=ch + (255,), width=2)
    elif shape == "gem":
        draw.polygon([(16, 3), (26, 13), (21, 27), (16, 29), (11, 27), (6, 13)], fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(16, 6), (22, 14), (16, 23), (10, 14)], fill=ch + (230,))
        draw.ellipse((13, 10, 17, 14), fill=(255, 255, 255, 230))
    elif shape == "organ":
        draw.ellipse((6, 7, 26, 26), fill=cm + (255,), outline=cd + (255,))
        draw.ellipse((10, 10, 19, 18), fill=ch + (225,))
    elif shape == "hide":
        pts = [(7, 5), (12, 7), (20, 7), (25, 5), (27, 11), (24, 16), (27, 25), (21, 27), (16, 24), (11, 27), (5, 25), (8, 16), (5, 11)]
        draw.polygon(pts, fill=cm + (255,), outline=cd + (255,))
        draw.polygon([(10, 10), (22, 10), (21, 22), (11, 22)], fill=ch + (175,))
    elif shape == "wing":
        draw.polygon([(5, 24), (7, 10), (16, 5), (27, 8), (24, 19), (14, 26)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(7, 22), (16, 10), (25, 10)], fill=ch + (220,), width=2)
    else:  # plume / fur / fang
        draw.polygon([(8, 26), (11, 14), (18, 6), (25, 5), (22, 14), (16, 22), (12, 27)], fill=cm + (255,), outline=cd + (255,))
        draw.line([(11, 24), (17, 13), (24, 7)], fill=ch + (240,), width=2)

    for y in range(32):
        for x in range(32):
            r, g, b, a = px[x, y]
            if a > 200:
                j = rng.randint(-9, 9)
                px[x, y] = (max(0, min(255, r + j)), max(0, min(255, g + j)), max(0, min(255, b + j)), a)

    path.parent.mkdir(parents=True, exist_ok=True)
    img.save(path)


def draw_tile(path: Path, seed: str, base: tuple[int, int, int], dark: tuple[int, int, int], accent: tuple[int, int, int]):
    rng = random.Random(seed)
    img = Image.new("RGBA", (64, 64), base + (255,))
    px = img.load()
    for y in range(64):
        for x in range(64):
            t = 0.3 + 0.3 * math.sin(x * 0.25) * math.cos(y * 0.25)
            j = rng.randint(-10, 10)
            r = max(0, min(255, int(base[0] * (1 - t) + dark[0] * t + j)))
            g = max(0, min(255, int(base[1] * (1 - t) + dark[1] * t + j)))
            b = max(0, min(255, int(base[2] * (1 - t) + dark[2] * t + j)))
            if (x % 12 == 0 and (y + (x // 12) * 4) % 12 == 0):
                r, g, b = accent
            px[x, y] = (r, g, b, 255)
    path.parent.mkdir(parents=True, exist_ok=True)
    img.save(path)


# All 71 Aetherkin Creature Materials matching MATERIAL_DROPS_SKY.md & MATERIAL_DROPS_LAND.md
MATERIAL_GROUPS: dict[str, list[tuple[str, str, str, tuple[int, int, int], tuple[int, int, int], tuple[int, int, int]]]] = {
    "lung": [
        ("jadescale", "Lung Jade Scale", "scale", (76, 178, 162), (24, 78, 76), (156, 244, 232)),
        ("cloudwhisker", "Golden Cloud-Whisker", "plume", (236, 194, 88), (128, 86, 24), (255, 236, 158)),
        ("stormfin", "Storm-Crest Fin", "wing", (128, 234, 232), (42, 118, 128), (206, 255, 252)),
        ("antlerspur", "Golden Antler Spur", "horn", (226, 182, 82), (118, 78, 24), (254, 228, 146)),
        ("barobladder", "Barometric Swim-Bladder", "organ", (142, 212, 224), (56, 104, 124), (218, 246, 255)),
        ("cloudmane", "Luminous Cloud-Mane", "plume", (176, 248, 240), (68, 146, 152), (234, 255, 254)),
        ("jadegem", "Aurelung Sky-Jade Gem", "gem", (86, 228, 196), (24, 98, 86), (196, 255, 240)),
        ("imperialplate", "Imperial Jade Mantle-Plate", "scale", (56, 148, 138), (18, 62, 66), (242, 206, 102)),
    ],
    "wyrm": [
        ("jadeplate", "Sovereign Royal Jade-Plate", "scale", (46, 142, 138), (16, 56, 62), (246, 212, 108)),
        ("antlercrown", "Sovereign Tempest Antler Crown", "horn", (246, 204, 96), (134, 88, 22), (255, 246, 178)),
        ("skygem", "Sovereign Skygem", "gem", (104, 248, 244), (28, 118, 134), (218, 255, 254)),
        ("coiler-mantle", "Mountain-Coiler Ancient Mantle", "hide", (58, 158, 152), (18, 64, 72), (248, 216, 114)),
        ("stormheart", "Sovereign Storm-Pearl Heartstone", "gem", (146, 254, 250), (42, 128, 156), (255, 240, 162)),
    ],
    "prism": [
        ("shard", "Amethyst Prism Shard", "gem", (184, 112, 232), (76, 36, 118), (236, 194, 255)),
        ("slatescale", "Wyvern Slate Scale", "scale", (96, 92, 118), (42, 38, 56), (164, 148, 198)),
        ("wingblade", "Crystalline Wing-Blade", "wing", (196, 126, 246), (82, 42, 128), (244, 208, 255)),
        ("talonglass", "Wyvern Talonglass", "horn", (146, 118, 178), (58, 42, 78), (218, 192, 246)),
        ("carapace", "Prismatic Carapace", "scale", (134, 96, 176), (52, 34, 78), (212, 176, 248)),
        ("lens", "Refraction Eye-Lens", "organ", (214, 146, 252), (96, 48, 146), (252, 228, 255)),
        ("marrow", "Crystal Wyvern Marrow", "organ", (166, 98, 218), (72, 34, 112), (228, 182, 255)),
        ("mantle", "Violet Prism Mantle", "hide", (148, 86, 204), (56, 28, 92), (236, 188, 255)),
        ("heartstone", "Amethyst Prism Heartstone", "gem", (222, 134, 255), (96, 34, 146), (255, 234, 255)),
    ],
    "manta": [
        ("hide", "Bioluminescent Manta Hide", "hide", (58, 128, 156), (22, 54, 78), (118, 234, 242)),
        ("membrane", "Galewing Sail-Membrane", "wing", (82, 162, 188), (32, 72, 96), (162, 244, 248)),
        ("spur", "Starlight Fin-Spur", "horn", (112, 224, 236), (38, 102, 118), (204, 254, 255)),
        ("cartilage", "Buoyant Sky-Cartilage", "scale", (152, 196, 212), (68, 98, 114), (218, 242, 248)),
        ("ozonesac", "Sea-Ozone Sac", "organ", (96, 212, 228), (34, 96, 118), (192, 252, 255)),
        ("ribbon", "Luminous Tail-Ribbon", "plume", (88, 228, 238), (32, 108, 124), (196, 255, 255)),
        ("mantle", "Starlight Galewing Mantle", "hide", (64, 146, 186), (24, 62, 94), (168, 246, 255)),
        ("skypearl", "Manta Sky-Pearl", "gem", (166, 244, 250), (62, 138, 156), (242, 255, 255)),
    ],
    "moth": [
        ("silk", "Luminous Moth-Silk", "plume", (236, 230, 192), (146, 138, 104), (255, 252, 228)),
        ("wingscale", "Velvet Emerald Wing-Scale", "scale", (102, 178, 152), (42, 96, 86), (222, 198, 118)),
        ("pollen", "Golden Lantern Pollen", "organ", (248, 216, 104), (168, 116, 28), (255, 246, 186)),
        ("antenna", "Feathered Gold Antenna", "horn", (228, 178, 82), (124, 82, 26), (254, 226, 146)),
        ("chitin", "Sylvan Glow-Chitin", "scale", (134, 174, 138), (58, 92, 64), (206, 232, 184)),
        ("nectargland", "Canopy Nectar-Gland", "organ", (236, 198, 86), (138, 92, 24), (255, 238, 162)),
        ("eyespot", "Radiant Eyespot-Crest", "wing", (248, 214, 96), (148, 98, 24), (255, 248, 192)),
        ("sunmantle", "Sun-Silk Canopy Mantle", "hide", (138, 196, 158), (56, 108, 88), (252, 224, 118)),
    ],
    "fox": [
        ("pelt", "Chronofox Temporal Pelt", "hide", (212, 128, 72), (112, 56, 28), (248, 224, 188)),
        ("phasetuft", "Phase-Tuft Fur", "plume", (96, 232, 238), (34, 112, 124), (198, 255, 255)),
        ("fang", "Quartz-Veined Fang", "horn", (232, 226, 208), (112, 102, 86), (146, 248, 252)),
        ("tailplume", "Twin-Tail Flame Plume", "plume", (82, 236, 244), (28, 112, 128), (208, 255, 255)),
        ("chronogland", "Chrono-Resonance Gland", "organ", (74, 214, 228), (24, 96, 118), (186, 252, 255)),
        ("dewclaw", "Starlit Fox Dewclaw", "horn", (196, 184, 164), (86, 76, 62), (242, 236, 222)),
        ("hourglass", "Hourglass Quartz Shard", "gem", (112, 244, 248), (36, 118, 134), (222, 255, 255)),
        ("heartstone", "Rift-Calm Heartstone", "gem", (68, 244, 250), (22, 112, 134), (214, 255, 255)),
    ],
    "kiln": [
        ("basaltplate", "Basalt Armor-Plate", "scale", (84, 78, 82), (36, 32, 36), (238, 124, 42)),
        ("embercoal", "Ember-Core Coal", "organ", (236, 118, 38), (82, 34, 18), (255, 208, 96)),
        ("slagclaw", "Slag-Iron Claw", "horn", (118, 108, 104), (48, 42, 42), (236, 146, 62)),
        ("obsidianfang", "Obsidian Forge-Fang", "horn", (58, 52, 66), (22, 18, 28), (232, 118, 42)),
        ("furnacesac", "Furnace-Throat Sac", "organ", (246, 116, 36), (118, 36, 16), (255, 214, 104)),
        ("marrow", "Volcanic Drake Marrow", "organ", (218, 88, 34), (98, 28, 14), (255, 178, 84)),
        ("ventcrest", "Pyroclastic Vent-Crest", "scale", (102, 72, 62), (42, 26, 22), (255, 152, 48)),
        ("magmamantle", "Kiln Magma Mantle", "hide", (92, 54, 46), (38, 20, 18), (255, 156, 48)),
        ("hearthruby", "Hearth-Ruby Gem", "gem", (236, 64, 48), (112, 18, 18), (255, 198, 118)),
    ],
    "tide": [
        ("pelt", "Sea-Teal Waterproof Pelt", "hide", (58, 146, 152), (24, 68, 76), (138, 222, 224)),
        ("coralfrill", "Coral Ear-Frill", "wing", (236, 126, 114), (128, 52, 48), (255, 194, 178)),
        ("tidefang", "Tideglass Fang", "horn", (166, 228, 232), (62, 114, 124), (232, 254, 255)),
        ("webclaw", "Webbed Coastal Dewclaw", "horn", (82, 152, 156), (34, 72, 78), (156, 226, 228)),
        ("brinegill", "Brine-Filter Gill", "organ", (218, 108, 102), (108, 42, 44), (252, 176, 166)),
        ("kelpgland", "Kelp-Oil Gland", "organ", (74, 168, 142), (28, 82, 68), (162, 236, 206)),
        ("fincrest", "Reef-Runner Fin-Crest", "wing", (86, 196, 198), (34, 94, 102), (236, 148, 134)),
        ("abysspearl", "Abyssal Tide-Pearl", "gem", (108, 232, 238), (34, 108, 124), (218, 255, 255)),
    ],
    "moss": [
        ("scute", "Living Moss-Scute", "scale", (96, 148, 84), (42, 74, 38), (178, 222, 128)),
        ("carapace", "Ancient Carapace Slab", "scale", (104, 96, 78), (48, 44, 34), (146, 184, 108)),
        ("sporecap", "Glow-Spore Cap Cluster", "organ", (222, 228, 104), (124, 128, 38), (252, 255, 178)),
        ("resinsap", "Amber Carapace Resin", "organ", (228, 166, 54), (124, 76, 18), (255, 224, 132)),
        ("bogclaw", "Bog-Iron Tortoise Claw", "horn", (112, 92, 72), (52, 42, 32), (168, 146, 118)),
        ("rootplate", "Root-Bound Shell Plate", "scale", (108, 118, 76), (48, 56, 32), (178, 198, 124)),
        ("barkmantle", "Elder Grove-Shell Mantle", "hide", (82, 126, 74), (36, 62, 34), (222, 232, 118)),
        ("heartgem", "Heartwood Shell-Gem", "gem", (142, 224, 112), (48, 108, 42), (234, 255, 178)),
    ],
}

TROPHY_PARTS = {
    "wyrm-antlercrown", "wyrm-stormheart", "prism-heartstone", "kiln-hearthruby",
    "fox-heartstone", "moss-heartgem", "manta-skypearl", "tide-abysspearl", "moth-sunmantle"
}


def write_json(path: Path, obj):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(obj, indent=2) + "\n", encoding="utf-8", newline="\n")


def main():
    lang_path = ASSETS / "lang" / "en.json"
    lang = json.loads(lang_path.read_text(encoding="utf-8"))

    # 1. Generate all 71 material items + 32x32 painterly icons
    total_mats = 0
    for group, rows in MATERIAL_GROUPS.items():
        states = []
        for part, title, shape, cm, cd, ch in rows:
            states.append(part)
            lang[f"item-{group}-{part}"] = title
            draw_icon(ASSETS / "textures" / "item" / "materials" / f"{group}-{part}.png", f"ak_{group}_{part}", shape, cm, cd, ch)
            total_mats += 1

        write_json(ASSETS / "itemtypes" / "materials" / f"{group}.json", {
            "code": group,
            "maxstacksize": 64,
            "variantgroups": [{"code": "part", "states": states}],
            "textures": {"all": {"base": f"aetherkin:item/materials/{group}-{{part}}"}},
            "creativeinventory": {"general": ["*"], "items": ["*"], "aetherkin": ["*"]},
        })

    # 2. Phase 1 Sovereign Stormguard Armor & Aetherkin Weapons (standalone-safe base; Fang & Forge patch upgrades them!)
    draw_tile(ASSETS / "textures" / "entity" / "armor" / "sovereign.png", "ak_sov_arm", (54, 148, 142), (18, 62, 68), (246, 208, 98))
    draw_tile(ASSETS / "textures" / "item" / "weapons" / "chrono-blade.png", "ak_chrono_w", (86, 224, 232), (28, 96, 114), (218, 255, 255))
    draw_tile(ASSETS / "textures" / "item" / "weapons" / "sovereign-spear.png", "ak_sov_w", (74, 186, 178), (24, 76, 82), (248, 212, 102))

    lang["item-armor-head-sovereign"] = "Sovereign Stormguard Helm"
    lang["item-armor-body-sovereign"] = "Sovereign Stormguard Cuirass"
    lang["item-armor-legs-sovereign"] = "Sovereign Stormguard Greaves"
    lang["item-falx-chrono"] = "Chrono-Edge Falx"
    lang["item-spear-sovereign"] = "Sovereign Storm-Glaive"

    write_json(ASSETS / "itemtypes" / "armor" / "sovereign.json", {
        "code": "armor",
        "heldTpIdleAnimation": "holdunderarm",
        "variantgroups": [
            {"code": "bodypart", "states": ["head", "body", "legs"]},
            {"code": "set", "states": ["sovereign"]},
        ],
        "shapeByType": {
            "armor-head-*": {"base": "game:entity/humanoid/seraph/armor/scale/head-steel"},
            "armor-*": {"base": "game:entity/humanoid/seraph/armor/scale/{bodypart}"},
        },
        "texturesByType": {
            "*": {
                "seraph": {"base": "game:block/transparent"},
                "material": {"base": "aetherkin:entity/armor/sovereign"},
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
                "relativeProtection": 0.90,
                "flatDamageReduction": 1.6,
                "perTierRelativeProtectionLoss": [0.015, 0.06],
                "perTierFlatDamageReductionLoss": [0.015, 0.06],
            },
            "statModifiers": {"rangedWeaponsAcc": -0.01, "healingeffectivness": -0.02, "hungerrate": 0.02, "walkSpeed": 0.02},
        },
        "storageFlags": 128,
        "creativeinventory": {"general": ["*"], "items": ["*"], "clothing": ["*"], "aetherkin": ["*"]},
        "renderAlphaTest": 0.25,
        "durability": 1400,
    })

    write_json(ASSETS / "itemtypes" / "weapons" / "aetherblade.json", {
        "code": "falx",
        "tags": ["weapon", "weapon-melee", "weapon-sword", "tool-sword"],
        "damagedby": ["blockbreaking", "attacking"],
        "tool": "sword",
        "variantgroups": [{"code": "branch", "states": ["chrono"]}],
        "behaviors": [],
        "shape": {"base": "game:item/tool/blade/falx"},
        "textures": {
            "falxstring": {"base": "game:block/transparent"},
            "thongs": {"base": "game:block/transparent"},
            "woodguard": {"base": "game:block/transparent"},
            "handle": {"base": "game:block/wood/debarked/birch"},
            "falxblade": {"base": "aetherkin:item/weapons/chrono-blade"},
            "cloth": {"base": "game:block/transparent"},
            "handguard": {"base": "game:block/metal/sheet/brass1"},
            "spinerivet": {"base": "game:block/metal/sheet/brass1"},
            "pips": {"base": "game:block/transparent"},
        },
        "heldTpHitAnimation": "falxhit",
        "attackRange": 2.85,
        "attackpower": 5.0,
        "durability": 520,
        "tooltier": 4,
        "creativeinventory": {"general": ["*"], "items": ["*"], "tools": ["*"], "aetherkin": ["*"]},
        "attributes": {"heldItemPitchFollow": 0.9},
        "guiTransform": {"translation": {"x": 0, "y": 0, "z": 0}, "rotation": {"x": -89, "y": 47, "z": 33}, "origin": {"x": 0.37, "y": 0, "z": 0.48}, "scale": 1.48},
    })

    write_json(ASSETS / "itemtypes" / "weapons" / "aetherspear.json", {
        "code": "spear",
        "class": "ItemSpear",
        "tags": ["weapon", "weapon-melee", "weapon-spear"],
        "damagedby": ["attacking"],
        "tool": "spear",
        "variantgroups": [{"code": "branch", "states": ["sovereign"]}],
        "behaviors": [{"name": "AnimationAuthoritative"}],
        "shape": {"base": "game:item/tool/spear/metal-steel"},
        "textures": {"ingot": {"base": "aetherkin:item/weapons/sovereign-spear"}},
        "heldTpIdleAnimation": "spearidle",
        "heldRightReadyAnimation": "spearidle",
        "heldTpHitAnimation": "spearhit",
        "attackRange": 4.0,
        "attackpower": 5.8,
        "durability": 880,
        "tooltier": 5,
        "creativeinventory": {"general": ["*"], "items": ["*"], "tools": ["*"], "aetherkin": ["*"]},
        "attributes": {"heldItemPitchFollow": 1, "damage": 8.5, "spearEntityCode": "game:spear-generic-steel"},
        "guiTransform": {"translation": {"x": 0, "y": 0, "z": 0}, "rotation": {"x": -48, "y": 40, "z": -38}, "origin": {"x": 0.5, "y": 0.5, "z": 0.5}, "scale": 1.15},
    })

    # 3. Crafting recipes for Sovereign Stormguard, Chrono-Edge Falx & Sovereign Storm-Glaive
    write_json(ASSETS / "recipes" / "grid" / "aetherforge.json", [
        {
            "ingredientPattern": "PPP,GAG",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:wyrm-jadeplate", "quantity": 1},
                "G": {"type": "item", "code": "aetherkin:lung-cloudwhisker", "quantity": 1},
                "A": {"type": "item", "code": "aetherkin:wyrm-antlercrown", "quantity": 1},
            },
            "width": 3, "height": 2,
            "output": {"type": "item", "code": "aetherkin:armor-head-sovereign", "quantity": 1},
        },
        {
            "ingredientPattern": "PMP,PSP,PPP",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:wyrm-jadeplate", "quantity": 1},
                "M": {"type": "item", "code": "aetherkin:lung-cloudmane", "quantity": 1},
                "S": {"type": "item", "code": "aetherkin:wyrm-skygem", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-body-sovereign", "quantity": 1},
        },
        {
            "ingredientPattern": "PMP,P P,F F",
            "ingredients": {
                "P": {"type": "item", "code": "aetherkin:wyrm-jadeplate", "quantity": 1},
                "M": {"type": "item", "code": "aetherkin:lung-cloudwhisker", "quantity": 1},
                "F": {"type": "item", "code": "aetherkin:lung-stormfin", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:armor-legs-sovereign", "quantity": 1},
        },
        {
            "ingredientPattern": " FH,FTB, B ",
            "ingredients": {
                "F": {"type": "item", "code": "aetherkin:fox-fang", "quantity": 1},
                "H": {"type": "item", "code": "aetherkin:fox-hourglass", "quantity": 1},
                "T": {"type": "item", "code": "aetherkin:fox-phasetuft", "quantity": 1},
                "B": {"type": "item", "code": "game:ingot-brass", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:falx-chrono", "quantity": 1},
        },
        {
            "ingredientPattern": "  A, G ,P  ",
            "ingredients": {
                "A": {"type": "item", "code": "aetherkin:wyrm-antlercrown", "quantity": 1},
                "G": {"type": "item", "code": "aetherkin:wyrm-skygem", "quantity": 1},
                "P": {"type": "item", "code": "aetherkin:wyrm-jadeplate", "quantity": 1},
            },
            "width": 3, "height": 3,
            "output": {"type": "item", "code": "aetherkin:spear-sovereign", "quantity": 1},
        },
    ])

    # 4. Zero-DLL Fang & Forge Pack Manifest covering ALL 17 Aetherkin species!
    def d(code, rarity, qmin, qmax, chance, min_crown="none", min_scale=0.0, trophy=False):
        o = {"code": f"aetherkin:{code}", "rarity": rarity, "qtyMin": qmin, "qtyMax": qmax, "chance": chance}
        if min_crown != "none": o["minCrown"] = min_crown
        if min_scale > 0: o["minScale"] = min_scale
        if trophy: o["stampTrophyRecord"] = True
        return o

    pack = {
        "packId": "aetherkin:full-roster",
        "priority": 100,
        "requiredMods": ["aetherkin"],
        "dropProfiles": [
            {
                "entityPatterns": ["aetherkin:sovereignwyrm"],
                "family": "aetherkin:zephyr-lungidae",
                "carvePulls": 6,
                "suppressCrownOnBonded": True,
                "scaleConfig": {"scaleAttr": "aetherScale", "minSpawnScale": 2.2, "maxSpawnScale": 4.0, "maxScale": 6.5, "baseLengthBlocks": 7.5, "indeterminate": True, "silverThreshold": 3.6, "goldThreshold": 4.2, "miniThreshold": 2.28},
                "drops": [
                    d("lung-jadescale", "common", 2, 4, 1.0),
                    d("lung-cloudwhisker", "uncommon", 1, 2, 0.70),
                    d("lung-stormfin", "uncommon", 1, 2, 0.65),
                    d("wyrm-jadeplate", "rare", 1, 2, 0.85),
                    d("wyrm-antlercrown", "mantle", 1, 1, 0.40, trophy=True),
                    d("wyrm-skygem", "mantle", 1, 1, 0.22, min_crown="silver"),
                    d("wyrm-coiler-mantle", "ancient", 1, 1, 0.30, min_scale=2.8),
                    d("wyrm-stormheart", "ancient", 1, 1, 0.35, min_crown="gold", trophy=True),
                ],
                "partBreakDrops": [d("wyrm-antlercrown", "mantle", 1, 1, 1.0, trophy=True)],
                "combatProfile": {
                    "breakableZones": ["head", "tail", "wings", "carapace", "limbs", "core"],
                    "weaknesses": ["pierce", "temporal"],
                    "zoneBreakDrops": {
                        "head": [d("wyrm-antlercrown", "mantle", 1, 1, 1.0, trophy=True)],
                        "tail": [d("lung-stormfin", "uncommon", 2, 3, 1.0), d("wyrm-jadeplate", "rare", 1, 2, 0.85)],
                    },
                },
            },
            {
                "entityPatterns": ["aetherkin:aurelung"],
                "family": "aetherkin:zephyr-lungidae",
                "carvePulls": 2,
                "suppressCrownOnBonded": True,
                "scaleConfig": {"scaleAttr": "aetherScale", "minSpawnScale": 0.95, "maxSpawnScale": 1.48, "maxScale": 3.80, "baseLengthBlocks": 4.8, "indeterminate": True, "silverThreshold": 1.80, "goldThreshold": 2.80, "miniThreshold": 0.99},
                "drops": [
                    d("lung-jadescale", "common", 2, 4, 1.0),
                    d("lung-cloudwhisker", "common", 1, 2, 0.85),
                    d("lung-stormfin", "uncommon", 1, 2, 0.70),
                    d("lung-antlerspur", "uncommon", 1, 2, 0.60),
                    d("lung-barobladder", "rare", 1, 1, 0.40),
                    d("lung-cloudmane", "rare", 1, 1, 0.35),
                    d("lung-jadegem", "mantle", 1, 1, 0.18, min_crown="silver"),
                    d("lung-imperialplate", "ancient", 1, 1, 0.22, min_crown="gold"),
                ],
                "partBreakDrops": [d("lung-antlerspur", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "tail", "wings", "limbs", "core"],
                    "weaknesses": ["pierce"],
                    "zoneBreakDrops": {
                        "head": [d("lung-antlerspur", "uncommon", 2, 2, 1.0)],
                        "tail": [d("lung-cloudmane", "rare", 1, 1, 1.0)],
                    },
                },
            },
            {
                "entityPatterns": ["aetherkin:prismwyvern"],
                "family": "aetherkin:quartz-draconidae",
                "carvePulls": 2,
                "suppressCrownOnBonded": True,
                "scaleConfig": {"scaleAttr": "aetherScale", "minSpawnScale": 0.95, "maxSpawnScale": 1.38, "maxScale": 2.80, "baseLengthBlocks": 3.4, "indeterminate": True, "silverThreshold": 1.65, "goldThreshold": 2.30, "miniThreshold": 0.99},
                "drops": [
                    d("prism-shard", "common", 2, 4, 1.0),
                    d("prism-slatescale", "common", 2, 3, 0.90),
                    d("prism-wingblade", "uncommon", 1, 2, 0.72),
                    d("prism-talonglass", "uncommon", 1, 2, 0.65),
                    d("prism-carapace", "rare", 1, 1, 0.45),
                    d("prism-lens", "rare", 1, 1, 0.38),
                    d("prism-marrow", "rare", 1, 1, 0.32),
                    d("prism-mantle", "mantle", 1, 1, 0.18, min_crown="silver"),
                    d("prism-heartstone", "ancient", 1, 1, 0.22, min_crown="gold", trophy=True),
                ],
                "partBreakDrops": [d("prism-wingblade", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "wings", "tail", "carapace", "core"],
                    "weaknesses": ["blunt"],
                    "zoneBreakDrops": {
                        "head": [d("prism-lens", "rare", 1, 1, 0.85)],
                        "tail": [d("prism-shard", "common", 2, 4, 1.0)],
                    },
                },
            },
            {
                "entityPatterns": ["aetherkin:galewingmanta"],
                "family": "aetherkin:zephyr-mobulidae",
                "carvePulls": 2,
                "suppressCrownOnBonded": True,
                "scaleConfig": {"scaleAttr": "aetherScale", "minSpawnScale": 0.92, "maxSpawnScale": 1.32, "maxScale": 1.75, "baseLengthBlocks": 3.1, "indeterminate": False, "silverThreshold": 1.24, "goldThreshold": 1.30, "miniThreshold": 0.95},
                "drops": [
                    d("manta-hide", "common", 2, 3, 1.0),
                    d("manta-membrane", "common", 1, 3, 0.90),
                    d("manta-spur", "uncommon", 1, 2, 0.72),
                    d("manta-cartilage", "uncommon", 1, 2, 0.65),
                    d("manta-ozonesac", "rare", 1, 1, 0.40),
                    d("manta-ribbon", "rare", 1, 1, 0.35),
                    d("manta-mantle", "mantle", 1, 1, 0.18, min_crown="silver"),
                    d("manta-skypearl", "ancient", 1, 1, 0.22, min_crown="gold", trophy=True),
                ],
                "partBreakDrops": [d("manta-spur", "uncommon", 2, 2, 1.0)],
            },
            {
                "entityPatterns": ["aetherkin:lumenmoth"],
                "family": "aetherkin:sylvan-saturniidae",
                "carvePulls": 2,
                "suppressCrownOnBonded": True,
                "scaleConfig": {"scaleAttr": "aetherScale", "minSpawnScale": 0.92, "maxSpawnScale": 1.28, "maxScale": 1.65, "baseLengthBlocks": 2.6, "indeterminate": False, "silverThreshold": 1.20, "goldThreshold": 1.26, "miniThreshold": 0.95},
                "drops": [
                    d("moth-silk", "common", 2, 4, 1.0),
                    d("moth-wingscale", "common", 2, 3, 0.90),
                    d("moth-pollen", "uncommon", 1, 2, 0.75),
                    d("moth-antenna", "uncommon", 1, 2, 0.65),
                    d("moth-chitin", "rare", 1, 2, 0.45),
                    d("moth-nectargland", "rare", 1, 1, 0.38),
                    d("moth-eyespot", "mantle", 1, 1, 0.20, min_crown="silver"),
                    d("moth-sunmantle", "ancient", 1, 1, 0.22, min_crown="gold", trophy=True),
                ],
                "partBreakDrops": [d("moth-antenna", "uncommon", 2, 2, 1.0)],
            },
            {
                "entityPatterns": ["aetherkin:chronofox"],
                "family": "aetherkin:temporal-vulpinidae",
                "carvePulls": 1,
                "suppressCrownOnBonded": True,
                "scaleConfig": {"scaleAttr": "aetherScale", "minSpawnScale": 0.88, "maxSpawnScale": 1.18, "maxScale": 1.32, "baseLengthBlocks": 1.5, "indeterminate": False, "silverThreshold": 1.12, "goldThreshold": 1.16, "miniThreshold": 0.91},
                "drops": [
                    d("fox-pelt", "common", 1, 3, 1.0),
                    d("fox-phasetuft", "common", 1, 2, 0.92),
                    d("fox-fang", "uncommon", 1, 2, 0.75),
                    d("fox-tailplume", "uncommon", 1, 2, 0.65),
                    d("fox-chronogland", "rare", 1, 1, 0.42),
                    d("fox-dewclaw", "uncommon", 1, 2, 0.60),
                    d("fox-hourglass", "mantle", 1, 1, 0.22, min_crown="silver"),
                    d("fox-heartstone", "ancient", 1, 1, 0.25, min_crown="gold", trophy=True),
                ],
                "partBreakDrops": [d("fox-tailplume", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "tail", "limbs"],
                    "weaknesses": ["slash"],
                    "zoneBreakDrops": {
                        "head": [d("fox-fang", "uncommon", 2, 2, 1.0)],
                        "tail": [d("fox-tailplume", "uncommon", 1, 2, 1.0)],
                    },
                },
            },
            {
                "entityPatterns": ["aetherkin:kilndrake"],
                "family": "aetherkin:pyroclastic-draconidae",
                "carvePulls": 2,
                "suppressCrownOnBonded": True,
                "scaleConfig": {"scaleAttr": "aetherScale", "minSpawnScale": 0.94, "maxSpawnScale": 1.35, "maxScale": 2.40, "baseLengthBlocks": 2.5, "indeterminate": True, "silverThreshold": 1.60, "goldThreshold": 2.10, "miniThreshold": 0.98},
                "drops": [
                    d("kiln-basaltplate", "common", 2, 4, 1.0),
                    d("kiln-embercoal", "common", 2, 4, 0.95),
                    d("kiln-slagclaw", "uncommon", 1, 2, 0.75),
                    d("kiln-obsidianfang", "uncommon", 1, 2, 0.68),
                    d("kiln-furnacesac", "rare", 1, 1, 0.42),
                    d("kiln-marrow", "rare", 1, 1, 0.36),
                    d("kiln-ventcrest", "rare", 1, 1, 0.32),
                    d("kiln-magmamantle", "mantle", 1, 1, 0.20, min_crown="silver"),
                    d("kiln-hearthruby", "ancient", 1, 1, 0.24, min_crown="gold", trophy=True),
                ],
                "partBreakDrops": [d("kiln-slagclaw", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "tail", "carapace", "limbs", "core"],
                    "weaknesses": ["blunt", "tidal"],
                    "zoneBreakDrops": {
                        "head": [d("kiln-obsidianfang", "uncommon", 2, 2, 1.0)],
                        "tail": [d("kiln-basaltplate", "common", 2, 3, 1.0)],
                    },
                },
            },
            {
                "entityPatterns": ["aetherkin:tidehound"],
                "family": "aetherkin:haline-canidae",
                "carvePulls": 1,
                "suppressCrownOnBonded": True,
                "scaleConfig": {"scaleAttr": "aetherScale", "minSpawnScale": 0.88, "maxSpawnScale": 1.22, "maxScale": 1.38, "baseLengthBlocks": 1.6, "indeterminate": False, "silverThreshold": 1.15, "goldThreshold": 1.20, "miniThreshold": 0.91},
                "drops": [
                    d("tide-pelt", "common", 1, 3, 1.0),
                    d("tide-coralfrill", "common", 1, 2, 0.90),
                    d("tide-tidefang", "uncommon", 1, 2, 0.72),
                    d("tide-webclaw", "uncommon", 1, 2, 0.65),
                    d("tide-brinegill", "rare", 1, 1, 0.40),
                    d("tide-kelpgland", "rare", 1, 1, 0.38),
                    d("tide-fincrest", "mantle", 1, 1, 0.22, min_crown="silver"),
                    d("tide-abysspearl", "ancient", 1, 1, 0.24, min_crown="gold", trophy=True),
                ],
                "partBreakDrops": [d("tide-coralfrill", "uncommon", 2, 2, 1.0)],
            },
            {
                "entityPatterns": ["aetherkin:mossback"],
                "family": "aetherkin:sylvan-testudinidae",
                "carvePulls": 2,
                "suppressCrownOnBonded": True,
                "scaleConfig": {"scaleAttr": "aetherScale", "minSpawnScale": 0.90, "maxSpawnScale": 1.35, "maxScale": 1.95, "baseLengthBlocks": 2.0, "indeterminate": True, "silverThreshold": 1.50, "goldThreshold": 1.80, "miniThreshold": 0.94},
                "drops": [
                    d("moss-scute", "common", 2, 4, 1.0),
                    d("moss-carapace", "common", 1, 3, 0.92),
                    d("moss-sporecap", "uncommon", 2, 3, 0.80),
                    d("moss-resinsap", "uncommon", 1, 2, 0.70),
                    d("moss-bogclaw", "uncommon", 1, 2, 0.62),
                    d("moss-rootplate", "rare", 1, 1, 0.42),
                    d("moss-barkmantle", "mantle", 1, 1, 0.20, min_crown="silver"),
                    d("moss-heartgem", "ancient", 1, 1, 0.24, min_crown="gold", trophy=True),
                ],
                "partBreakDrops": [d("moss-carapace", "uncommon", 2, 2, 1.0)],
                "combatProfile": {
                    "breakableZones": ["head", "carapace", "limbs"],
                    "weaknesses": ["blunt", "fire"],
                    "zoneBreakDrops": {
                        "head": [d("moss-resinsap", "uncommon", 1, 2, 1.0)],
                        "carapace": [d("moss-rootplate", "rare", 1, 1, 1.0)],
                    },
                },
            },
            # Stage I Juveniles (Common/Uncommon only — never Rare/Mantle/Ancient!)
            {"entityPatterns": ["aetherkin:cloudling"], "family": "aetherkin:zephyr-lungidae", "carvePulls": 1, "drops": [d("lung-jadescale", "common", 1, 2, 1.0), d("lung-cloudwhisker", "common", 1, 1, 0.55)]},
            {"entityPatterns": ["aetherkin:quartzhatchling"], "family": "aetherkin:quartz-draconidae", "carvePulls": 1, "drops": [d("prism-shard", "common", 1, 2, 1.0), d("prism-slatescale", "common", 1, 1, 0.55)]},
            {"entityPatterns": ["aetherkin:driftray"], "family": "aetherkin:zephyr-mobulidae", "carvePulls": 1, "drops": [d("manta-hide", "common", 1, 2, 1.0), d("manta-membrane", "common", 1, 1, 0.55)]},
            {"entityPatterns": ["aetherkin:silkgrub"], "family": "aetherkin:sylvan-saturniidae", "carvePulls": 1, "drops": [d("moth-silk", "common", 1, 2, 1.0), d("moth-chitin", "common", 1, 1, 0.50)]},
            {"entityPatterns": ["aetherkin:glimmerkit"], "family": "aetherkin:temporal-vulpinidae", "carvePulls": 1, "drops": [d("fox-pelt", "common", 1, 2, 1.0), d("fox-phasetuft", "common", 1, 1, 0.60)]},
            {"entityPatterns": ["aetherkin:cindernewt"], "family": "aetherkin:pyroclastic-draconidae", "carvePulls": 1, "drops": [d("kiln-embercoal", "common", 1, 2, 1.0), d("kiln-basaltplate", "common", 1, 1, 0.55)]},
            {"entityPatterns": ["aetherkin:kelppup"], "family": "aetherkin:haline-canidae", "carvePulls": 1, "drops": [d("tide-pelt", "common", 1, 2, 1.0), d("tide-coralfrill", "common", 1, 1, 0.55)]},
            {"entityPatterns": ["aetherkin:pebbleshell"], "family": "aetherkin:sylvan-testudinidae", "carvePulls": 1, "drops": [d("moss-scute", "common", 1, 2, 1.0), d("moss-sporecap", "common", 1, 1, 0.55)]},
        ],
        "armorSets": [
            {
                "setId": "aetherkin:sovereign",
                "displayName": "Sovereign Stormguard",
                "pieces": {
                    "head": "aetherkin:armor-head-sovereign",
                    "body": "aetherkin:armor-body-sovereign",
                    "legs": "aetherkin:armor-legs-sovereign",
                },
                "upgradeParts": {
                    "lv2": "aetherkin:lung-jadescale",
                    "lv3": "aetherkin:wyrm-jadeplate",
                    "lv4": "aetherkin:wyrm-skygem",
                    "lv5": "aetherkin:wyrm-coiler-mantle",
                },
                "bonus2pc": {
                    "name": "Mountain-Coiler's Poise",
                    "summary": "+8% Walk Speed & +15% Ranged/Melee Power",
                    "stats": {"walkspeed": 0.08, "meleeWeaponsDamage": 0.15},
                },
                "bonus3pc": {
                    "name": "Sovereign of the Storm",
                    "summary": "+20% Melee & Ranged Damage + Passive Temporal Calm",
                    "stats": {"meleeWeaponsDamage": 0.20, "rangedWeaponsDamage": 0.20},
                    "customHook": "aetherkin:sovereign_3pc",
                },
            }
        ],
        "weaponLines": [
            {
                "code": "aetherkin:falx-chrono",
                "weaponClass": "falx",
                "ranks": [
                    {"rank": 1, "damage": 5.0, "tier": 4, "durability": 520, "sockets": 1, "majorSockets": 0},
                    {"rank": 2, "damage": 5.9, "tier": 4, "durability": 880, "sockets": 2, "majorSockets": 0},
                    {"rank": 3, "damage": 6.8, "tier": 5, "durability": 1350, "sockets": 2, "majorSockets": 1},
                    {"rank": 4, "damage": 7.8, "tier": 6, "durability": 1820, "sockets": 3, "majorSockets": 2},
                ],
                "innateTraits": [
                    {"type": "bonusDamageVsTags", "tags": ["rust-creature", "mechanical"], "multiplier": 1.30},
                    {"type": "customHook", "hookId": "aetherkin:temporal_stability_on_kill", "value": 0.02},
                ],
            },
            {
                "code": "aetherkin:spear-sovereign",
                "weaponClass": "spear",
                "ranks": [
                    {"rank": 1, "damage": 5.8, "tier": 5, "durability": 880, "sockets": 2, "majorSockets": 1},
                    {"rank": 2, "damage": 6.6, "tier": 5, "durability": 1240, "sockets": 2, "majorSockets": 1},
                    {"rank": 3, "damage": 7.5, "tier": 6, "durability": 1680, "sockets": 3, "majorSockets": 2},
                    {"rank": 4, "damage": 8.6, "tier": 6, "durability": 2200, "sockets": 3, "majorSockets": 2},
                ],
                "innateTraits": [
                    {"type": "customHook", "hookId": "aetherkin:sovereign_storm_burst", "value": 0.03},
                ],
            },
        ],
    }
    write_json(ASSETS / "config" / "fangforge" / "packs" / "aetherkin.json", pack)

    # 5. Conditional JSON patches (activate ONLY when fangforge is enabled — 0 warnings standalone!)
    species = [
        "sovereignwyrm", "aurelung", "prismwyvern", "galewingmanta", "lumenmoth",
        "chronofox", "kilndrake", "tidehound", "mossback",
        "cloudling", "quartzhatchling", "driftray", "silkgrub",
        "glimmerkit", "cindernewt", "kelppup", "pebbleshell",
    ]
    patches = []
    for sp in species:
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
        {"file": "aetherkin:itemtypes/weapons/aetherblade.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgeweapon"}, "dependsOn": [{"modid": "fangforge"}]},
        {"file": "aetherkin:itemtypes/weapons/aetherspear.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgeweapon"}, "dependsOn": [{"modid": "fangforge"}]},
        {"file": "aetherkin:itemtypes/armor/sovereign.json", "op": "add", "path": "/behaviors/-", "value": {"name": "fangforgearmor"}, "dependsOn": [{"modid": "fangforge"}]},
    ])

    # Attach fangforgetrophy behavior to all 9 trophy-eligible Aetherkin materials when Fang & Forge is enabled!
    trophy_by_group: dict[str, list[str]] = {}
    for tp in sorted(TROPHY_PARTS):
        grp, part = tp.split("-", 1)
        trophy_by_group.setdefault(grp, []).append(part)
    for grp, parts in trophy_by_group.items():
        patches.append({
            "file": f"aetherkin:itemtypes/materials/{grp}.json",
            "op": "add",
            "path": "/behaviorsByType",
            "value": {"@.*(" + "|".join(parts) + ")$": [{"name": "fangforgetrophy"}]},
            "dependsOn": [{"modid": "fangforge"}],
        })

    # Conditional Fang & Forge upgrade & jewel-socket grid recipes for Aetherkin weapons & Sovereign Stormguard armor!
    # Stored disabled by default so standalone Aetherkin logs zero warnings; enabled via conditional patches when fangforge loads.
    ff_upgrades = [
        {
            "enabled": False,
            "ingredientPattern": "WS",
            "shapeless": True,
            "ingredients": {
                "W": {"type": "item", "code": "aetherkin:falx-*", "name": "branch"},
                "S": {"type": "item", "code": "fangforge:armorsphere-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:falx-{branch}", "quantity": 1},
        },
        {
            "enabled": False,
            "ingredientPattern": "WJ",
            "shapeless": True,
            "ingredients": {
                "W": {"type": "item", "code": "aetherkin:falx-*", "name": "branch"},
                "J": {"type": "item", "code": "fangforge:jewel-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:falx-{branch}", "quantity": 1},
        },
        {
            "enabled": False,
            "ingredientPattern": "WS",
            "shapeless": True,
            "ingredients": {
                "W": {"type": "item", "code": "aetherkin:spear-*", "name": "branch"},
                "S": {"type": "item", "code": "fangforge:armorsphere-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:spear-{branch}", "quantity": 1},
        },
        {
            "enabled": False,
            "ingredientPattern": "WJ",
            "shapeless": True,
            "ingredients": {
                "W": {"type": "item", "code": "aetherkin:spear-*", "name": "branch"},
                "J": {"type": "item", "code": "fangforge:jewel-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:spear-{branch}", "quantity": 1},
        },
        {
            "enabled": False,
            "ingredientPattern": "AS",
            "shapeless": True,
            "ingredients": {
                "A": {"type": "item", "code": "aetherkin:armor-*-sovereign", "name": "part"},
                "S": {"type": "item", "code": "fangforge:armorsphere-*"},
            },
            "width": 2, "height": 1,
            "output": {"type": "item", "code": "aetherkin:armor-{part}-sovereign", "quantity": 1},
        },
    ]
    write_json(ASSETS / "recipes" / "grid" / "fangforge-upgrades.json", ff_upgrades)
    for idx in range(len(ff_upgrades)):
        patches.append({
            "file": "aetherkin:recipes/grid/fangforge-upgrades.json",
            "op": "replace",
            "path": f"/{idx}/enabled",
            "value": True,
            "dependsOn": [{"modid": "fangforge"}],
        })

    write_json(ASSETS / "patches" / "fangforge-compat.json", patches)

    # Write updated lang/en.json
    write_json(lang_path, lang)
    print(f"AETHERKIN_FANGFORGE_PACK_OK: {total_mats} materials, 17 drop profiles, {len(patches)} conditional patches, Sovereign Stormguard set & 2 weapons")


if __name__ == "__main__":
    main()
