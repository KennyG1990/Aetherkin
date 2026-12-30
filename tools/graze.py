"""The clip `eat`: an animal on land lowers its head until its mouth touches the ground, eats, and looks up again.

The angles come from the model. Body, neck and head bend further and further down, each up to its limit, until the lowest
point of the head is on the ground. The feet stay where they are; the steps of the rig see to that. The clip adds to
whatever the animal does otherwise, and repeats for as long as it eats.

The generators call this for every model they build. For a model without a generator, and to see how far each mouth gets:

    python tools/graze.py assets/aetherkin/shapes/entity/bogstalker.json
"""
import json
import math
import sys
from pathlib import Path

LAND = {
    "bogstalker", "bramblekit", "chronofox", "cindernewt", "cinderwhelp", "duneskink", "frostling", "geodekit", "glimmerkit", "kelppup",
    "kilndrake", "mireling", "mossback", "pebbleshell", "quartzback", "quartzhatchling", "silkgrub", "tidehound", "tidenewt",
}
# How far body, neck and head bend at most (degrees, + is down), and how far the body sinks (a share of its height over the ground)
WITH_NECK, WITHOUT = (11, 62, 34, 0.12), (17, 0, 42, 0.30)
LONG_LEGS = {"chronofox": (20, 72, 34, 0.30)}
# frame: (how far down, the head nods by, the mouth opens by)
MEAL = {
    0: (0, 0, 0), 9: (0.45, 0, 0), 20: (1, 0, 0), 27: (0.95, -5, 14), 33: (1, 2, 2), 40: (0.94, -5, 14), 46: (1, 2, 2), 58: (0.90, -3, 10),
    65: (1, 1, 2), 72: (0.95, -5, 14), 78: (1, 2, 2), 88: (0.80, 0, 6), 102: (0.12, -3, 8), 110: (0.08, -2, 2), 118: (0.09, -2, 7), 128: (0.06, 0, 0), 140: (0, 0, 0),
}


def walk_through(elements, above=()):
    for e in elements:
        yield e, above
        yield from walk_through(e.get("children", []), above + (e,))


def times(a, b):
    return [[sum(a[i][k] * b[k][j] for k in range(4)) for j in range(4)] for i in range(4)]


def moved(x, y, z):
    return [[1, 0, 0, x], [0, 1, 0, y], [0, 0, 1, z], [0, 0, 0, 1]]


def turned(axis, degrees):
    c, s = math.cos(math.radians(degrees)), math.sin(math.radians(degrees))
    return {"X": [[1, 0, 0, 0], [0, c, -s, 0], [0, s, c, 0], [0, 0, 0, 1]], "Y": [[c, 0, s, 0], [0, 1, 0, 0], [-s, 0, c, 0], [0, 0, 0, 1]],
            "Z": [[c, -s, 0, 0], [s, c, 0, 0], [0, 0, 1, 0], [0, 0, 0, 1]]}[axis]


def lowest(chain, bend):
    """The lowest corner of the last part, when the parts named in `bend` turn (degrees) and move (offset) by that much."""
    m = moved(0, 0, 0)
    for e in chain:
        rise, turn = bend.get(e["name"], (0, 0))
        o = e.get("rotationOrigin") or [0, 0, 0]
        m = times(m, moved(o[0], o[1] + rise, o[2]))
        for axis in "XYZ":
            m = times(m, turned(axis, (e.get("rotation" + axis) or 0) + (turn if axis == "Z" else 0)))
        m = times(m, moved(e["from"][0] - o[0], e["from"][1] - o[1], e["from"][2] - o[2]))
    size = [chain[-1]["to"][i] - chain[-1]["from"][i] for i in range(3)]
    return min(m[1][0] * x * size[0] + m[1][1] * y * size[1] + m[1][2] * z * size[2] + m[1][3] for x in (0, 1) for y in (0, 1) for z in (0, 1))


def graze(shape):
    species = next(iter(shape["textures"].values())).split("/")[-1]
    if species not in LAND:
        return shape
    parts = {e["name"]: (e, above) for e, above in walk_through(shape["elements"])}
    body = parts["Body"][0]
    ground = min(lowest(above + (e,), {}) for e, above in parts.values())
    necked = "Neck" in parts
    tips, neck, head, sinks = LONG_LEGS.get(species) or (WITH_NECK if necked else WITHOUT)
    sinks *= lowest(parts["Body"][1] + (body,), {}) - ground
    face = [above + (e,) for e, above in parts.values() if e["name"] == "Head" or any(a["name"] == "Head" for a in above)]

    def bent(s):
        return {"Body": (-sinks * s, tips * s), "Neck": (0, neck * s), "Head": (0, head * s)}

    def over(s):
        return min(lowest(part, bent(s)) for part in face) - ground

    far = next((k / 200 for k in range(201) if over(k / 200) < 0.35), 1.0)
    jaw = next((parts[n][0] for n in ("Jaw", "LowerJaw", "JawEmber") if n in parts), None)
    keyframes = []
    for frame, (down, nod, opens) in MEAL.items():
        s = far * down
        elements = {"Body": pose(-sinks * s, tips * s), "Head": pose(0, head * s + nod * min(1, far * 2))}
        if necked:
            elements["Neck"] = pose(0, neck * s)
        if jaw:
            back, angle = jaw["to"][0] - jaw["rotationOrigin"][0], math.radians(opens)
            elements[jaw["name"]] = pose(-back * math.sin(angle), opens, back * (1 - math.cos(angle)))
        keyframes.append({"frame": frame, "elements": elements})
    clip = {"name": "eat", "code": "eat", "quantityframes": 141, "onActivityStopped": "EaseOut", "onAnimationEnd": "Repeat", "keyframes": keyframes}
    shape["animations"] = [a for a in shape["animations"] if a["code"] != "eat"] + [clip]
    graze.report = f"{species:16} bends {far:.0%} of the way, its head comes to {over(far) / 16:.2f} blocks over the ground"
    return shape


def pose(y=0.0, z=0.0, x=0.0):
    return {"offsetX": round(x, 2), "offsetY": round(y, 2), "offsetZ": 0.0, "rotationX": 0.0, "rotationY": 0.0, "rotationZ": round(z, 1)}


if __name__ == "__main__":
    for name in sys.argv[1:]:
        path = Path(name)
        graze.report = f"{path.stem:16} does not eat on the ground"
        path.write_text(json.dumps(graze(json.loads(path.read_text(encoding="utf-8"))), indent=2) + "\n", encoding="utf-8", newline="\n")
        print(graze.report)
