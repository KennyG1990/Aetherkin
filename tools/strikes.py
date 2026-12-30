"""Clips that show an attack: a creature draws back, strikes and recovers.

All of them add to whatever the creature does, so its legs go on walking and its wings go on beating. `attack` is a bite or
a push with the head: it draws back until frame 8 and hits in frame 13, 0.43 seconds after it began, when the damage lands.
`breath` draws the neck back and opens the mouth, and the breath leaves it in frame 21, 0.7 seconds after it began
(`AetherElementalAttacks.WindUp`). `hurt` moves the head only: where the body is pushed depends on where the blow comes from,
and the rig works that out.

The generators call this for every model they build. For a model without a generator:

    python tools/strikes.py assets/aetherkin/shapes/entity/canopystag.json
"""
import json
import math
import sys
from pathlib import Path

BITES = {"tidehound", "kilndrake", "bogstalker"}
RAMS = {"mossback", "quartzback"}
BREATHES = {
    "kilndrake", "tidehound", "sovereignwyrm", "aurelung", "prismwyvern", "glacierstrigid", "quartzback", "borealdragon",
    "siroccodrake", "tempestleviathan", "bogstalker", "pyroclastwyvern", "canopystag",
}

# frame: (body moves by, body, neck, head, mouth). A share of the body's length, then degrees; + is forward and down
BITE = {0: (0, 0, 0, 0, 0), 5: (-0.06, -5, -20, 14, 12), 8: (-0.08, -6, -26, 18, 24), 13: (0.20, 5, 20, -6, 2), 15: (0.18, 4, 16, -4, 0), 24: (0, 0, 0, 0, 0)}
RAM = {0: (0, 0, 0, 0, 0), 5: (-0.08, 3, 12, 16, 0), 8: (-0.11, 4, 16, 22, 0), 13: (0.20, -2, -4, 6, 0), 15: (0.18, -3, -10, -4, 0), 24: (0, 0, 0, 0, 0)}
BREATH = {
    0: (0, 0, 0, 0, 0), 10: (-0.05, -4, -20, 13, 3), 17: (-0.07, -5, -26, 17, 8), 21: (0.05, 2, 9, -2, 26), 25: (0.06, 2, 11, -3, 28),
    30: (0.05, 2, 10, -3, 26), 35: (0.04, 1, 7, -2, 18), 48: (0, 0, 0, 0, 0),
}
NAMES = ("X", "Y", "Z")


def walk_through(elements):
    for e in elements:
        yield e
        yield from walk_through(e.get("children", []))


def pose(x=0.0, y=0.0, z=0.0):
    return {"offsetX": round(x, 2), "offsetY": round(y, 2), "offsetZ": 0.0, "rotationX": 0.0, "rotationY": 0.0, "rotationZ": round(z, 1)}


def clip(shape, code, frames, length):
    parts = {e["name"]: e for e in walk_through(shape["elements"])}
    body = parts["Body"]
    long_ = body["to"][0] - body["from"][0]
    jaw = next((parts[n] for n in ("Jaw", "LowerJaw") if n in parts), None)
    keyframes = []
    for frame, (moves, tips, neck, head, mouth) in frames.items():
        elements = {"Body": pose(-moves * long_, 0, tips), "Neck": pose(z=neck), "Head": pose(z=head)}
        if jaw:
            # The model turns a jaw round its middle. It has to hang on its hinge at the back
            back, angle = jaw["to"][0] - jaw["rotationOrigin"][0], math.radians(mouth)
            elements[jaw["name"]] = pose(back * (1 - math.cos(angle)), -back * math.sin(angle), mouth)
        keyframes.append({"frame": frame, "elements": elements})
    return {"name": code, "code": code, "quantityframes": length, "onActivityStopped": "EaseOut", "onAnimationEnd": "Stop", "keyframes": keyframes}


def strikes(shape):
    species = next(iter(shape["textures"].values())).split("/")[-1]
    clips = {a["code"]: i for i, a in enumerate(shape["animations"])}
    parts = {e["name"] for e in walk_through(shape["elements"])}
    made = []
    if species in BITES | RAMS:
        made.append(clip(shape, "attack", BITE if species in BITES else RAM, 25))
    if species in BREATHES:
        made.append(clip(shape, "breath", BREATH, 49))
    for new in made:
        if new["code"] in clips:
            shape["animations"][clips[new["code"]]] = new
        else:
            shape["animations"].append(new)
    if "hurt" in clips and "Head" in parts:
        for frame in shape["animations"][clips["hurt"]]["keyframes"]:
            tips = frame["elements"].pop("Body", None)
            if tips and "Head" not in frame["elements"]:
                frame["elements"]["Head"] = pose(z=tips.get("rotationZ") or 0)
    return shape


if __name__ == "__main__":
    for name in sys.argv[1:]:
        path = Path(name)
        path.write_text(json.dumps(strikes(json.loads(path.read_text(encoding="utf-8"))), indent=2) + "\n", encoding="utf-8", newline="\n")
        print("strikes for", path.stem)
