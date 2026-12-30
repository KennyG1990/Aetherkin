"""Draws the stages of the five plants and writes their shapes, blocks and seeds.

The grown plants of today are left alone: picture, shape and block keep their names, so old worlds and recipes stay as they are.

    python tools/build_plants.py
"""
import json
import math
import random
from pathlib import Path

from PIL import Image

ASSETS = Path(__file__).resolve().parent.parent / "assets" / "aetherkin"
SMALL = ("sprout", "young", "male", "female", "seeds", "wilted")
CROWNS = ("crown", "male", "female", "seeds")


# ---- Pictures ----

class Sheet:
    """A picture with its own dice, so that it comes out the same every time. Row 0 is at the top."""

    def __init__(self, name, wide=32, high=32):
        self.name, self.w, self.h = name, wide, high
        self.image = Image.new("RGBA", (wide, high), (0, 0, 0, 0))
        self.dice = random.Random(name)

    def dot(self, x, y, colour, rough=7):
        x, y = math.floor(x + 0.5), math.floor(y + 0.5)
        if 0 <= x < self.w and 0 <= y < self.h:
            r = self.dice.randint(-rough, rough)
            self.image.putpixel((x, y), tuple(max(0, min(255, c + r)) for c in colour) + (255,))

    def line(self, x1, y1, x2, y2, colour, thick=1, shade=None):
        n = int(max(abs(x2 - x1), abs(y2 - y1), 1))
        for i in range(n + 1):
            x, y = x1 + (x2 - x1) * i / n, y1 + (y2 - y1) * i / n
            for k in range(thick):
                self.dot(x + k - (thick - 1) // 2, y, shade if shade and k == 0 else colour)

    def disc(self, x, y, rx, ry, colour, edge=None):
        for py in range(int(y - ry - 1), int(y + ry + 2)):
            for px in range(int(x - rx - 1), int(x + rx + 2)):
                d = ((px - x) / max(rx, 0.1)) ** 2 + ((py - y) / max(ry, 0.1)) ** 2
                if d <= 1:
                    self.dot(px, py, edge if edge and d > 0.55 else colour)

    def leaf(self, x, y, dx, dy, colour, dark):
        """A leaf that starts at the stem and ends in a point."""
        n = int(max(abs(dx), abs(dy), 1))
        for i in range(n + 1):
            t = i / n
            wide = round(1.6 * math.sin(math.pi * min(1, t * 0.9 + 0.1)))
            for k in range(-wide, wide + 1):
                self.dot(x + dx * t, y + dy * t + k, dark if k == wide else colour)

    def save(self):
        path = ASSETS / "textures" / "block" / "flora" / f"{self.name}.png"
        path.parent.mkdir(parents=True, exist_ok=True)
        self.image.save(path)


BROWN, BROWN_DARK = (128, 104, 74), (92, 74, 54)
GREEN, GREEN_DARK = (66, 128, 100), (44, 94, 74)
BLUE, BLUE_DARK, PALE = (112, 172, 232), (76, 128, 196), (206, 248, 255)
GOLD, GOLD_DARK = (252, 214, 96), (214, 160, 52)
BARK, BARK_LIGHT, EMBER, EMBER_DARK = (44, 36, 36), (72, 58, 54), (255, 184, 66), (226, 86, 30)
STALK, STALK_DARK, PLUME, PLUME_PALE = (168, 184, 204), (108, 122, 146), (255, 240, 166), (240, 244, 252)
KELP, KELP_DARK, BEAD = (42, 160, 148), (20, 102, 98), (128, 255, 240)


def aetherbloom():
    for stage in SMALL:
        s = Sheet(f"aetherbloom-{stage}")
        if stage == "sprout":
            s.line(16, 31, 16, 26, GREEN); s.leaf(16, 27, -5, -3, GREEN, GREEN_DARK); s.leaf(16, 26, 5, -4, GREEN, GREEN_DARK)
        elif stage == "young":
            s.line(15, 31, 15, 14, GREEN, 2, GREEN_DARK)
            for y, d in ((28, -1), (25, 1), (21, -1), (18, 1)): s.leaf(15, y, 7 * d, -4, GREEN, GREEN_DARK)
            s.disc(15.5, 12, 2, 3, BLUE_DARK, GREEN)
        elif stage == "wilted":
            s.line(15, 31, 15, 19, BROWN, 2, BROWN_DARK); s.line(15, 19, 20, 15, BROWN, 2, BROWN_DARK); s.line(20, 15, 23, 19, BROWN)
            s.disc(23, 21, 2.5, 3, (110, 120, 138), BROWN); s.dot(23, 21, BLUE)
            for y, d in ((28, -1), (24, 1)): s.line(15, y, 15 + 6 * d, y + 3, BROWN)
        else:
            s.line(15, 31, 15, 12, GREEN, 2, GREEN_DARK)
            for y, d in ((27, -1), (23, 1), (19, -1)): s.leaf(15, y, 8 * d, -4, GREEN, GREEN_DARK)
            if stage == "male":  # open, with threads full of dust
                s.disc(15.5, 9, 7, 5, BLUE, BLUE_DARK); s.disc(15.5, 8, 3, 2, PALE)
                for x in (9, 12, 15, 18, 21): s.line(15.5, 7, x, 2 + abs(x - 15) // 3, PALE); s.disc(x, 2 + abs(x - 15) // 3, 1, 1, GOLD)
            elif stage == "female":  # petals hang, and a knot swells in the middle
                for d in (-1, 1): s.leaf(15.5, 8, 8 * d, 5, BLUE, BLUE_DARK); s.leaf(15.5, 7, 7 * d, 1, BLUE, BLUE_DARK)
                s.disc(15.5, 6, 3.5, 3.5, (64, 196, 176), GREEN_DARK); s.dot(15, 5, PALE); s.dot(16, 2, PALE)
            else:  # a globe of seeds that wait for the wind
                for i in range(16):
                    a = i * math.pi / 8; x, y = 15.5 + 7.5 * math.cos(a), 9 + 7 * math.sin(a)
                    s.line(15.5, 9, x, y, (150, 186, 214)); s.disc(x, y, 1, 1, PALE)
                s.disc(15.5, 9, 1.5, 1.5, BROWN)
        s.save()

    s = Sheet("aetherbloom-stem")
    s.line(14, 0, 14, 31, GREEN, 4, GREEN_DARK); s.line(17, 0, 17, 31, (92, 156, 122))
    s.leaf(15, 25, -13, -8, GREEN, GREEN_DARK); s.leaf(16, 20, 13, -9, GREEN, GREEN_DARK); s.leaf(15, 11, -10, -7, GREEN, GREEN_DARK); s.leaf(16, 6, 10, -5, GREEN, GREEN_DARK)
    s.save()
    for stage in CROWNS:
        s = Sheet(f"aetherbloom-tall-{stage}")
        s.line(15, 14 if stage != "seeds" else 18, 15, 31, GREEN, 3, GREEN_DARK)
        if stage == "crown":
            s.disc(15.5, 12, 7, 11, BLUE_DARK, GREEN); s.disc(15.5, 9, 4, 8, BLUE); s.line(15, 1, 15, 14, PALE, 2)
        elif stage == "male":
            s.disc(15.5, 16, 6, 3, BLUE_DARK)
            for x in range(3, 30, 4): s.line(15.5, 15, x, 3 + abs(x - 15) // 3, PALE); s.disc(x, 3 + abs(x - 15) // 3, 1.4, 1.8, GOLD, GOLD_DARK)
        elif stage == "female":
            s.disc(15.5, 11, 8, 9, (64, 196, 176), GREEN_DARK); s.disc(13, 8, 2, 3, (150, 240, 220)); s.line(15, 0, 15, 3, PALE, 2)
        else:
            for i in range(26):
                a = i * 2 * math.pi / 26; x, y = 15.5 + 13.5 * math.cos(a), 14.5 + 12.5 * math.sin(a)
                s.line(15.5, 14, x, y, (150, 186, 214)); s.disc(x, y, 1.4, 1.4, PALE)
            s.disc(15.5, 14, 3, 3, BROWN, BROWN_DARK)
        s.save()
    s = Sheet("aetherbloom-petal")  # one petal from above: the root is below, the point above
    for y in range(32):
        t = 1 - y / 31; wide = 13 * math.sin(math.pi * (0.12 + 0.80 * (1 - t) ** 0.8)) if y > 0 else 1
        for x in range(32):
            d = abs(x - 15.5)
            if d <= wide: s.dot(x, y, PALE if d < 1.2 or (int(d) % 5 == 4 and y % 3) else BLUE_DARK if d > wide - 1.6 else BLUE)
    s.save()


def cinderwort():
    def branch(s, x, y, dx, dy, tip):
        s.line(x, y, x + dx, y + dy, BARK, 1); s.dot(x + dx, y + dy + 1, BARK_LIGHT)
        if tip: bud(s, x + dx, y + dy, tip)

    def bud(s, x, y, kind):
        if kind == "closed": s.disc(x, y, 1, 1.5, EMBER_DARK)
        elif kind == "open": s.disc(x, y, 2, 2, EMBER); [s.dot(x + a, y + b, EMBER_DARK) for a, b in ((-3, 0), (3, 0), (0, -3), (0, 3))]
        elif kind == "male": s.disc(x, y, 2, 2, EMBER, EMBER_DARK); [s.dot(x + a, y - 3 - abs(a) % 2, GOLD) for a in (-2, -1, 0, 1, 2)]
        elif kind == "female": s.disc(x, y, 2.6, 2.6, (184, 44, 40), (120, 24, 30)); s.dot(x - 1, y - 1, EMBER)
        elif kind == "seeds": s.disc(x, y, 2.4, 2.4, (92, 74, 60), BARK); [s.dot(x + a, y + b, EMBER) for a, b in ((-1, 0), (1, -1), (0, 1))]

    for stage in SMALL:
        s = Sheet(f"cinderwort-{stage}")
        if stage == "sprout":
            s.line(16, 31, 16, 27, BARK); s.leaf(16, 29, -4, -3, BARK_LIGHT, BARK); s.leaf(16, 28, 4, -3, BARK_LIGHT, BARK); s.dot(16, 26, EMBER_DARK)
        elif stage == "young":
            s.line(15, 31, 15, 20, BARK, 2, BARK_LIGHT)
            for x, y, dx, dy in ((15, 27, -6, -5), (16, 25, 6, -5), (15, 21, -3, -5), (16, 21, 3, -4)): branch(s, x, y, dx, dy, "closed")
        elif stage == "wilted":
            grey, dark = (104, 98, 94), (74, 68, 66)
            s.line(15, 31, 15, 22, dark, 3, grey)
            for x, y, dx, dy in ((15, 28, -7, -3), (16, 26, 7, -3), (15, 23, -4, -6), (16, 23, 3, -5)): s.line(x, y, x + dx, y + dy, dark); s.dot(x + dx, y + dy, grey)
            s.dot(15, 24, EMBER_DARK); s.dot(16, 27, EMBER_DARK)
        else:
            s.line(14, 31, 14, 14, BARK, 3, BARK_LIGHT); s.line(15, 14, 15, 7, BARK, 2)
            for x, y, dx, dy in ((15, 7, 0, -2), (14, 22, -8, -4), (17, 21, 8, -3), (14, 16, -7, -6), (17, 15, 7, -5)): branch(s, x, y, dx, dy, stage)
        s.save()
    for stage in CROWNS:  # a bush, one block and a half high
        s = Sheet(f"cinderwort-tall-{stage}", 48, 48); kind = "open" if stage == "crown" else stage
        s.line(22, 47, 22, 26, BARK, 5, BARK_LIGHT); s.line(23, 26, 24, 12, BARK, 3, BARK_LIGHT)
        for x, y, dx, dy in ((22, 42, -14, -7), (26, 41, 14, -8), (22, 36, -17, -10), (26, 34, 17, -9), (22, 28, -13, -12), (25, 27, 13, -12), (23, 20, -7, -11), (25, 19, 7, -10), (24, 12, 0, -7)):
            s.line(x, y, x + dx * 0.6, y + dy * 0.6, BARK, 2, BARK_LIGHT); branch(s, x + dx * 0.6, y + dy * 0.6, dx * 0.4, dy * 0.4, kind)
            branch(s, x + dx * 0.5, y + dy * 0.5, dx * 0.1, -5, kind)
        s.save()


def cloudspirereed():
    def plume(s, x, y, kind, big=1.0):
        if kind == "closed": s.line(x, y, x, y - 4 * big, STALK, 2, STALK_DARK)
        elif kind == "open": s.disc(x, y - 3 * big, 1.8, 4 * big, PLUME, STALK)
        elif kind == "male":
            s.disc(x, y - 3 * big, 1.8, 4 * big, GOLD, GOLD_DARK)
            for i in range(int(4 * big)): s.dot(x + (3 if i % 2 else -3), y - 1 - 2 * i, GOLD)
        elif kind == "female":
            s.disc(x, y - 3 * big, 2.2, 4 * big, (196, 150, 190), (142, 98, 142))
            for i in range(int(2 * big)): s.dot(x, y - 1 - 3 * i, PLUME_PALE)
        else:
            for i in range(int(26 * big)): s.dot(x + s.dice.uniform(-3.4, 3.4), y - 3 * big + s.dice.uniform(-5, 5) * big, PLUME_PALE)
            s.line(x, y, x, y - 6 * big, STALK_DARK)

    for stage in SMALL:
        s = Sheet(f"cloudspirereed-{stage}")
        if stage == "sprout":
            for x, h in ((13, 5), (16, 8), (19, 6)): s.line(x, 31, x, 31 - h, STALK, 1); s.dot(x, 31 - h, PLUME_PALE)
        elif stage == "young":
            for x, h in ((10, 13), (16, 18), (22, 14)): s.line(x, 31, x, 31 - h, STALK, 2, STALK_DARK); plume(s, x, 31 - h, "closed")
        elif stage == "wilted":
            straw, dark = (176, 158, 116), (130, 112, 80)
            for x, h, d in ((9, 12, -4), (15, 17, 4), (21, 10, 5)): s.line(x, 31, x, 31 - h, straw, 2, dark); s.line(x, 31 - h, x + d, 28 - h, straw); s.line(x + d, 28 - h, x + d * 1.6, 31 - h, straw)
            s.dot(18, 12, PLUME)
        else:
            for x, h in ((9, 19), (16, 22), (23, 18)): s.line(x, 31, x, 31 - h, STALK, 2, STALK_DARK); plume(s, x, 31 - h, stage)
        s.save()
    stalks = (4, 10, 16, 22, 28)
    s = Sheet("cloudspirereed-stem")
    for i, x in enumerate(stalks):
        s.line(x, 0, x, 31, STALK, 2, STALK_DARK); s.line(x - 1, 6 + 5 * i, x + 1, 6 + 5 * i, PLUME_PALE)
    s.leaf(10, 26, -8, -12, (140, 176, 160), (100, 136, 122)); s.leaf(22, 18, 8, -13, (140, 176, 160), (100, 136, 122))
    s.save()
    for stage in CROWNS:
        s = Sheet(f"cloudspirereed-tall-{stage}")
        for x, h in zip(stalks, (12, 17, 20, 15, 10)): s.line(x, 31, x, 31 - h, STALK, 2, STALK_DARK); plume(s, x, 31 - h, "open" if stage == "crown" else stage, 1.4)
        s.save()


def tideglass():
    def frond(s, top, beads, colour=KELP, dark=KELP_DARK, swing=5.0, bead=BEAD):
        # The way of the band repeats every 32 rows, so that pieces fit on each other
        for y in range(top, 32):
            x = 15.5 + swing * math.sin(y * 2 * math.pi / 32)
            for k in range(-3, 4): s.dot(x + k, y, dark if abs(k) == 3 else colour)
        for i, y in enumerate(range(top + 2, 31, beads)) if beads else ():
            x = 15.5 + swing * math.sin(y * 2 * math.pi / 32) + (5 if i % 2 else -5); s.disc(x, y, 2, 1.6, bead)

    def ends(s, y):
        x = 15.5 + 5 * math.sin(y * 2 * math.pi / 32)
        for k in range(5): s.line(x - 3 + k, y - k, x + 3 - k // 2, y - k, KELP)

    for stage in SMALL:
        s = Sheet(f"tideglasskelp-{stage}")
        if stage == "sprout": frond(s, 24, 0, swing=2); s.disc(16, 23, 1.5, 1.5, BEAD)
        elif stage == "young": frond(s, 13, 9); ends(s, 13)
        elif stage == "wilted": frond(s, 23, 0, (104, 116, 84), (72, 82, 60), 3); s.dot(16, 25, BEAD)
        else:
            frond(s, 4, 6, bead={"male": GOLD, "female": (240, 132, 168), "seeds": BEAD}[stage]); ends(s, 4)
            if stage == "seeds":
                for i in range(24): s.dot(s.dice.uniform(3, 29), s.dice.uniform(1, 28), BEAD)
        s.save()
    s = Sheet("tideglasskelp-stem"); frond(s, 0, 8); s.save()
    for stage in CROWNS:
        s = Sheet(f"tideglasskelp-tall-{stage}"); frond(s, 6, 5, bead={"crown": BEAD, "male": GOLD, "female": (240, 132, 168), "seeds": BEAD}[stage]); ends(s, 6)
        if stage == "seeds":
            for i in range(40): s.dot(s.dice.uniform(1, 31), s.dice.uniform(0, 30), BEAD)
        s.save()


def canopyglowmoss():
    for stage in ("male", "female", "seeds"):  # what stands on the cushion
        s = Sheet(f"canopyglowmoss-{stage}")
        for i, x in enumerate((4, 9, 13, 18, 23, 28)):
            h = 9 + (i * 5) % 7; s.line(x, 31, x, 31 - h, (150, 178, 70) if stage != "seeds" else (150, 120, 70))
            if stage == "male": s.line(x - 2, 29 - h, x + 2, 29 - h, GOLD); s.line(x - 1, 30 - h, x + 1, 30 - h, GOLD_DARK)
            elif stage == "female": s.disc(x + 1, 30 - h, 1.6, 2.2, (214, 92, 60), (150, 56, 44))
            else: s.disc(x + 1, 30 - h, 1.6, 2, (190, 150, 90), (130, 96, 58)); [s.dot(x + s.dice.uniform(-3, 4), 27 - h - s.dice.uniform(0, 6), (232, 255, 140)) for _ in range(5)]
        s.save()


# ---- Shapes ----

def face(rows, wide, glow, mode, foot):
    """The two sides of an upright picture. Where it stands on the ground it does not move."""
    north = [0, mode, mode, 0] if foot else [mode] * 4
    south = [0, 0, mode, mode] if foot else [mode] * 4
    return {side: {"texture": "#flora", "uv": [0, rows[0], wide, rows[1]], "glow": glow, "windMode": m} for side, m in (("north", north), ("south", south))}


def crossed(high, split, glow, mode=2, foot=True, wide=13.0, sheet=32, low_glow=15, bottom=0.0, steps=1):
    """Two upright pictures that cross. Below the row "split" is the stem, which glows less. In several steps the picture can bend by itself."""
    a = 8 - wide / 2
    parts = []
    for name, turn in (("A", 45.0), ("B", -45.0)):
        cut = round(bottom + high * (1 - split / sheet), 3)
        pieces = [("Stem", bottom, cut, (split, sheet), low_glow, foot), ("Head", cut, bottom + high, (0, split), glow, False)] if 0 < split < sheet else [("Leaf", bottom, bottom + high, (0, sheet), glow, foot)]
        if steps > 1: pieces = [(f"Leaf{i}", round(bottom + high * i / steps, 3), round(bottom + high * (i + 1) / steps, 3), (sheet - sheet * (i + 1) / steps, sheet - sheet * i / steps), glow, foot and i == 0) for i in range(steps)]
        for piece, low, top, rows, shine, stands in pieces:
            parts.append({"name": f"Blade{name}{piece}", "from": [a, low, 7.9], "to": [16 - a, top, 8.1], "rotationOrigin": [8.0, 0.0, 8.0], "rotationY": turn, "faces": face(rows, sheet, shine, mode, stands)})
    return parts


def petals(texture, y, glow):
    """A blossom three blocks wide. Each petal rises a little to the outside, and is turned after that."""
    parts = []
    for i in range(4):
        parts.append({"name": f"Petal{i}", "from": [8.0, y, -3.0], "to": [31.0, y + 0.05, 19.0], "rotationOrigin": [8.0, y, 8.0], "rotationY": 90.0 * i + 20, "rotationZ": 16.0,
                      "faces": {"up": {"texture": "#" + texture, "uv": [0, 0, 32, 32], "glow": glow, "windMode": [5] * 4, "rotation": 270},
                                "down": {"texture": "#" + texture, "uv": [0, 0, 32, 32], "glow": glow, "windMode": [5] * 4}}})
    return parts


def shape(name, elements, size=32, **textures):
    path = ASSETS / "shapes" / "block" / "flora" / f"{name}.json"
    body = {"textureWidth": size, "textureHeight": size, "textures": {k: f"aetherkin:block/flora/{v}" for k, v in textures.items()}, "elements": elements}
    path.write_text(json.dumps(body, indent=2) + "\n", encoding="utf-8", newline="\n")
    return sum(len(e["faces"]) for e in elements)


def shapes():
    faces = {}
    # Seen in the game at noon with Sunbreak: at 90 a pale blossom is one white patch, at 20 a stem as pale as that shows its drawing
    heads = {"aetherbloom": (14, 25), "cinderwort": (22, 90), "cloudspirereed": (14, 25)}
    for code, (split, bright) in heads.items():
        for stage in SMALL:
            small = stage in ("sprout", "young", "wilted")
            faces[f"{code}-{stage}"] = shape(f"{code}-{stage}", crossed(14.5, 32 if small else split, {"sprout": 10, "young": 20, "wilted": 25}.get(stage, bright)), flora=f"{code}-{stage}")
    for stage in SMALL + ("",):  # the last one is the grown kelp of before
        parts = crossed(15.5, 32, 60, mode=11, steps=2)
        for e in parts:
            for f in e["faces"].values(): f["windData"] = [2 if m else 0 for m in f["windMode"]]
        name = f"tideglasskelp-{stage}".rstrip("-"); faces[name] = shape(name, parts, flora=name)

    for code, mode, glow in (("aetherbloom", 5, 15), ("cloudspirereed", 5, 15), ("tideglasskelp", 11, 60)):
        faces[f"{code}-stem"] = shape(f"{code}-stem", crossed(16.0, 32, glow, mode, foot=False, steps=2 if mode == 11 else 1), flora=f"{code}-stem")
    for stage in CROWNS:
        faces[f"cloudspirereed-tall-{stage}"] = shape(f"cloudspirereed-tall-{stage}", crossed(16.0, 22, 25, 5, foot=False), flora=f"cloudspirereed-tall-{stage}")
        faces[f"tideglasskelp-tall-{stage}"] = shape(f"tideglasskelp-tall-{stage}", crossed(16.0, 32, 60, 11, foot=False, steps=2), flora=f"tideglasskelp-tall-{stage}")
        faces[f"cinderwort-tall-{stage}"] = shape(f"cinderwort-tall-{stage}", crossed(24.0, 34, 90, 5, foot=False, wide=22.0, sheet=48), 48, flora=f"cinderwort-tall-{stage}")
        head = crossed(20.0, 32, 25, 5, foot=False, wide=20.0)
        if stage in ("male", "female"):
            faces[f"aetherbloom-tall-{stage}"] = shape(f"aetherbloom-tall-{stage}", head + petals("petal", 8.5, 25), flora=f"aetherbloom-tall-{stage}", petal="aetherbloom-petal")
        else: faces[f"aetherbloom-tall-{stage}"] = shape(f"aetherbloom-tall-{stage}", head, flora=f"aetherbloom-tall-{stage}")

    def cushion(boxes, glow=50):
        return [{"name": f"Moss{i}", "from": [x1, y1, z1], "to": [x2, y2, z2], "faces": {side: {"texture": "#moss", "uv": [0, 0, 32, 32], "glow": glow} for side in ("up", "north", "south", "east", "west")}} for i, (x1, y1, z1, x2, y2, z2) in enumerate(boxes)]
    faces["canopyglowmoss-sprout"] = shape("canopyglowmoss-sprout", cushion([(5, 0, 6, 9, 0.8, 10)], 25), moss="canopyglowmoss")
    faces["canopyglowmoss-young"] = shape("canopyglowmoss-young", cushion([(3, 0, 3.5, 12, 1.1, 12.5), (5, 1.1, 5, 8, 1.8, 8)], 35), moss="canopyglowmoss")
    for stage in ("male", "female", "seeds"):
        stalks = crossed(9.0, 32, 50, 2, foot=True, wide=14.0)
        for e in stalks: e["from"][1] += 1.4; e["to"][1] += 1.4
        faces[f"canopyglowmoss-{stage}"] = shape(f"canopyglowmoss-{stage}", cushion([(0.5, 0, 0.5, 15.5, 1.4, 15.5)]) + stalks, moss="canopyglowmoss", flora=f"canopyglowmoss-{stage}")
    return faces


# ---- Blocks and seeds ----

LAND = ("aetherbloom", "canopyglowmoss", "cinderwort", "cloudspirereed")
LIGHT = {"aetherbloom": (35, 5, 10), "canopyglowmoss": (18, 6, 9), "cinderwort": (5, 7, 11), "cloudspirereed": (10, 4, 9), "tideglass": (31, 6, 10)}
GLOWS = {"sprout": 0.3, "young": 0.5, "male": 1.2, "female": 1.2, "seeds": 1.0, "wilted": 0.4, "stem": 0.4, "crown": 1.3}
GIVES = {"male": 2.4, "female": 2.4, "seeds": 1.0, "crown": 1.6}  # pieces of the plant, on average


def art(code):
    return "tideglasskelp" if code == "tideglass" else code


def light(code, part, tall):
    hue, much, bright = LIGHT[code]
    return [hue, much, min(16, max(2, round(bright * GLOWS[part] * (1.15 if tall and part in ("male", "female", "seeds") else 1))))]


def drops(code, part, tall):
    found = []
    avg = 0.8 if part == "stem" else GIVES.get(part, 0) * (1.5 if tall else 1)
    if avg: found.append({"type": "item", "code": f"aetherkin:botanical-{art(code)}", "quantity": {"avg": round(avg, 2), "var": 0.6}})
    if part == "seeds": found.append({"type": "item", "code": f"aetherkin:aetherseed-{code}", "quantity": {"avg": 4 if tall else 2, "var": 1}})
    return found


def box(code, part, tall):
    if code == "canopyglowmoss": return {"sprout": [0.3, 0, 0.35, 0.6, 0.1, 0.65], "young": [0.15, 0, 0.2, 0.8, 0.12, 0.8]}.get(part, [0.05, 0, 0.05, 0.95, 0.6, 0.95])
    high = {"sprout": 0.3, "young": 0.6, "wilted": 0.5}.get(part, 1.0 if tall or code == "tideglass" else 0.9)
    return [0.15, 0, 0.15, 0.85, high, 0.85]


def block(code, sea, tall, species, parts, skip=()):
    every = [(k, p) for k in species for p in parts if f"{k}-{p}" not in skip]
    def by(make): return {f"*-{k}-{p}": make(k, p) for k, p in every}
    def corners(b): return dict(zip(("x1", "y1", "z1", "x2", "y2", "z2"), b))
    def picture(k, p): return f"{art(k)}-stem" if p == "stem" else f"{art(k)}-tall-{p}" if tall else f"{art(k)}-{p}"
    body = {
        "code": code, "class": "BlockAetherKelp" if sea else "BlockAetherPlant",
        "variantgroups": [{"code": "species", "states": list(species)}, {"code": "tall" if tall else "stage", "states": list(parts)}],
        "shapeByType": by(lambda k, p: {"base": f"aetherkin:block/flora/{picture(k, p)}"}),
        "drawtype": "JSONAndWater" if sea else "JSON", "renderpass": "liquid" if sea else "OpaqueNoCull", "blockmaterial": "Plant",
        "sideopaque": {"all": False}, "sidesolid": {"all": False}, "replaceable": 3000, "lightAbsorption": 0, "resistance": 0.4,
        "lightHsvByType": by(lambda k, p: light(k, p, tall)),
        "collisionbox": None, "selectionboxByType": by(lambda k, p: corners(box(k, p, tall))),
        "dropsByType": by(lambda k, p: drops(k, p, tall)),
        "sounds": {"place": "game:block/plant", "break": "game:block/plant", "hit": "game:block/plant"},
        "creativeinventory": {"aetherkin": ["*"]},
    }
    # A little gold dust over the male ones, where there is air. It shows from afar which they are
    dust = {f"*-{k}-male": [{
        "hsvaColor": [{"avg": 32, "var": 3}, {"avg": 150, "var": 20}, {"avg": 240, "var": 15}, {"avg": 170, "var": 40}], "opacityEvolve": {"transform": "quadratic", "factor": -12},
        "gravityEffect": {"avg": 0.004}, "posOffset": [{"avg": 0, "var": 0.35}, {"avg": -0.35, "var": 0.3}, {"avg": 0, "var": 0.35}], "velocity": [{"avg": 0, "var": 0.06}, {"avg": 0.02, "var": 0.04}, {"avg": 0, "var": 0.06}],
        "quantity": {"avg": 0.012}, "size": {"avg": 0.12, "var": 0.05}, "particleModel": "Quad", "lifeLength": {"avg": 3, "var": 1}, "vertexFlags": 60, "windAffectednes": 0.6}]
        for k in species if not sea and "male" in parts and f"{k}-male" not in skip}
    if dust: body["particlePropertiesByType"] = dust
    if skip: body["skipVariants"] = [f"{code}-{s}" for s in skip]
    # The game mixes the block's own wind mode into every corner, so the corners of the shape carry it alone
    if sea: body.update({"faceCullMode": "liquid", "materialDensity": 1100})
    if not tall: body.update({"randomizeRotations": True, "randomDrawOffset": True})
    write("blocktypes", code, body)
    return [f"{code}-{k}-{p}" for k, p in every]


def write(kind, name, body):
    path = ASSETS / kind / f"{name}.json"
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(body, indent=2) + "\n", encoding="utf-8", newline="\n")


def seeds():
    """One picture for each kind of seed, as an item is drawn."""
    looks = {"aetherbloom": (BLUE, PALE), "canopyglowmoss": ((150, 178, 70), (232, 255, 140)), "cinderwort": (BARK_LIGHT, EMBER), "cloudspirereed": (STALK, PLUME_PALE), "tideglass": (KELP, BEAD)}
    for code, (body, shine) in looks.items():
        s = Sheet(f"seed-{code}")
        for x, y in ((10, 12), (20, 10), (15, 19), (23, 20), (8, 22)):
            s.disc(x, y, 2.6, 3.2, body, tuple(int(c * 0.7) for c in body)); s.dot(x - 1, y - 1, shine); s.dot(x, y - 1, shine)
            if code in ("aetherbloom", "cloudspirereed"): [s.line(x, y - 3, x + d, y - 7, shine) for d in (-2, 0, 2)]
        path = ASSETS / "textures" / "item" / "flora" / f"seed-{code}.png"
        s.image.save(path)
    write("itemtypes/flora", "aetherseed", {
        "code": "aetherseed", "class": "ItemAetherSeed", "maxstacksize": 64, "variantgroups": [{"code": "species", "states": list(looks)}],
        "texture": {"base": "aetherkin:item/flora/seed-{species}"}, "creativeinventory": {"general": ["*"], "items": ["*"], "aetherkin": ["*"]}})


STAGE_NAMES = {"sprout": "sprout", "young": "young", "male": "in bloom, male", "female": "in bloom, female", "seeds": "with seeds", "wilted": "wilted", "stem": "stem", "crown": "tall"}
NAMES = {"aetherbloom": "Aetherbloom", "canopyglowmoss": "Canopy Glowmoss", "cinderwort": "Cinderwort", "cloudspirereed": "Cloudspire Reed", "tideglass": "Tideglass Kelp"}
SPORES = ("canopyglowmoss", "tideglass")
TEXTS = {
    "plant-winter": "Its year is over.", "plant-wilted": "Rests. The root lives, and grows again in spring.", "plant-wakes": "It will grow again soon.",
    "plant-seeds": "Ripe.", "plant-pollen": "It has pollen, and will set seed.", "plant-alone": "No pollen reaches it. No male plant blooms near enough.", "plant-rain": "Waits for rain, and for a male plant near it.",
    "plant-grows": "Grows.", "plant-male": "Gives pollen.", "plant-blooms": "Grown. It has yet to bloom this year.", "plant-done": "Grown. It has bloomed this year.",
    "plant-lacks-cold": "Too cold for it now.", "plant-lacks-hot": "Too hot for it now.", "plant-lacks-dry": "Too dry for it.", "plant-lacks-wet": "Too much rain for it.",
    "plant-lacks-dark": "Too dark for it.", "plant-lacks-bright": "Too bright for it. It needs shade.", "plant-lacks-salt": "It needs salt water.",
    "sow-ground": "Nothing grows on that ground.", "sow-room": "Something stands there already.", "sow-water": "It only grows under water.",
}


def blocks():
    made = block("aetherplant", False, False, LAND, SMALL, ("canopyglowmoss-wilted",))
    made += block("aetherseaplant", True, False, ("tideglass",), SMALL)
    made += block("aethertall", False, True, ("aetherbloom", "cinderwort", "cloudspirereed"), ("stem",) + CROWNS, ("cinderwort-stem",))
    made += block("aetherseatall", True, True, ("tideglass",), ("stem",) + CROWNS)
    texts = {}
    for code in made:
        _, kind, part = code.split("-")
        name = "with spores" if part == "seeds" and kind in SPORES else STAGE_NAMES[part]
        texts[f"block-{code}"] = f"{NAMES[kind]} ({'tall, ' if 'tall' in code.split('-')[0] and part not in ('stem', 'crown') else ''}{name})"
    for kind, name in NAMES.items(): texts[f"item-aetherseed-{kind}"] = f"{name} {'Spores' if kind in SPORES else 'Seeds'}"
    texts.update(TEXTS)
    path = ASSETS / "lang" / "en.json"
    raw = path.read_text(encoding="utf-8")
    keep = [line for line in raw.splitlines() if not any(line.lstrip().startswith(f'"{k}":') for k in texts)]
    at = next(i for i, line in enumerate(keep) if '"block-aetherkelp-tideglass"' in line)
    keep[at + 1:at + 1] = [f"  {json.dumps(k)}: {json.dumps(v, ensure_ascii=False)}," for k, v in texts.items()]
    path.write_text("\n".join(keep) + "\n", encoding="utf-8", newline="\n")
    json.loads(path.read_text(encoding="utf-8"))
    # The grown plants of before: the same blocks, with a life
    for name, kind in (("aetherflora", "BlockAetherPlant"), ("aetherkelp", "BlockAetherKelp")):
        old = json.loads((ASSETS / "blocktypes" / f"{name}.json").read_text(encoding="utf-8"))
        old["class"] = kind; old.pop("behaviors", None); old.pop("vertexFlags" if name == "aetherkelp" else "behaviors", None)
        write("blocktypes", name, old)
    # In new land they come only on their own ground, so there are as many more tries, and as many plants as before
    path = ASSETS / "worldgen" / "blockpatches" / "aetherflora.json"
    patches = json.loads(path.read_text(encoding="utf-8"))
    before = {"aetherbloom": (0.08, 0.03), "tideglass": (0.45, 0.12), "canopyglowmoss": (0.12, 0.018), "cinderwort": (0.09, 0.03), "cloudspirereed": (0.1, 0.014)}
    for patch in patches:
        chance, own = before[patch["blockCodes"][0].split("-")[-1]]
        patch["chance"] = round(chance / own, 2)
    path.write_text(json.dumps(patches, indent=2) + "\n", encoding="utf-8", newline="\n")
    return made


if __name__ == "__main__":
    for draw in (aetherbloom, cinderwort, cloudspirereed, tideglass, canopyglowmoss):
        draw()
    seeds()
    count = shapes()
    print(len(blocks()), "blocks")
    print(len(count), "shapes, the most faces in one:", max(count.values()), "in", max(count, key=count.get))
