"""Legs that can walk.

Most land creatures were modelled with a leg in one piece. `knees` cuts such a leg into thigh, shin and foot, at the same
size and place, and hands the plates and claws on it to the piece they sit on. The clips then move the body only: where
each foot stands is worked out in the game (src/AetherGait.cs), because it depends on the ground, the speed and the turn.
While a creature walks it keeps its knees a little bent, more so in a run, and when it sits the trunk rests on the ground.

The generators call this for every model they build. For a model without a generator, before lay_down.py:

    python tools/knees.py assets/aetherkin/shapes/entity/bramblekit.json
"""
import copy
import json
import re
import sys
from pathlib import Path

import numpy as np

from lay_down import FAMILIES, LIMB, Part, limits, lowest, settle, solid

WHOLE = re.compile(r"^Leg[FB][LR]$")
LEG = re.compile(r"^(Leg|Paw)")
BENT = {"idle": 0.06, "walk": 0.13, "run": 0.16}  # how far the body comes down, as a share of the leg
BOB = {"idle": 0.03, "walk": 0.03, "run": 0.05}  # how far it rises and falls around that at most


def r(values):
    return [round(float(v), 3) for v in values]


def piece(whole, name, start, size, origin, uv_share):
    """A box cut from the leg. The skin keeps its place on it: a piece shows the part of the picture it was cut from."""
    made = {"name": name, "from": r(start), "to": r(np.add(start, size)), "rotationOrigin": r(origin), "faces": copy.deepcopy(whole["faces"])}
    top, bottom = uv_share
    for side in ("north", "east", "south", "west"):
        face = made["faces"].get(side)
        if face:
            u0, v0, u1, v1 = face["uv"]
            face["uv"] = r([u0, v0 + (v1 - v0) * top, u1, v0 + (v1 - v0) * bottom])
    return made


def cut(leg):
    start = np.array(leg["from"], float)
    width, height, depth = np.array(leg["to"], float) - start
    hip = leg["rotationOrigin"][1] - start[1]
    ankle = min(1.6, max(0.5, 0.2 * height))
    knee = ankle + (hip - ankle) / 2
    thigh_low, shin_low, shin_high = knee - 0.2 * width, ankle * 0.75, knee + 0.28 * width
    # Thin enough that its edge stays over the ground when the shin leans
    slim = min(0.2, max(0.09, 0.5 - ankle / width))

    on_leg = leg.pop("children", [])
    whole = {"faces": leg["faces"]}
    thigh_at = np.array([0, thigh_low, 0])
    shin_at = np.array([slim * width, shin_low, slim * depth])
    foot_at = np.array([0 if on_leg else -0.35 * width, 0, 0])
    middle = np.array([width / 2, 0, depth / 2])

    thigh = piece(whole, leg["name"], start + thigh_at, (width, height - thigh_low, depth), leg["rotationOrigin"], (0, 1 - thigh_low / height))
    shin = piece(whole, leg["name"] + "_Lower", shin_at - thigh_at, (width * (1 - 2 * slim), shin_high - shin_low, depth * (1 - 2 * slim)),
                 middle + [0, knee, 0] - thigh_at, (1 - shin_high / height, 1 - shin_low / height))
    foot = piece(whole, leg["name"] + "_Foot", foot_at - shin_at, (width - foot_at[0], ankle, depth), middle + [0, ankle, 0] - shin_at, (1 - ankle / height, 1))
    for a in FAMILIES:
        if leg.get("rotation" + a):
            thigh["rotation" + a] = leg["rotation" + a]

    for child in on_leg:
        centre = (child["from"][1] + child["to"][1]) / 2
        owner, at = (thigh, thigh_at) if centre > knee or child["to"][1] > knee and centre > ankle + 0.6 * (knee - ankle) else (shin, shin_at) if centre > ankle * 1.3 else (foot, foot_at)
        if owner is not foot:  # a plate would dig into the ground when the leg folds
            ends = knee if owner is thigh else ankle + 0.55 * (knee - ankle)
            child["from"][1] = min(max(child["from"][1], ends), child["to"][1] - 0.35 * (child["to"][1] - child["from"][1]))
        for corner in ("from", "to", "rotationOrigin"):
            if corner in child:
                child[corner] = r(np.array(child[corner], float) - at)
        owner.setdefault("children", []).append(child)
    shin["children"] = shin.get("children", []) + [foot]
    thigh["children"] = thigh.get("children", []) + [shin]
    leg.clear()
    leg.update(thigh)


def walk_through(elements):
    for e in elements:
        yield e
        yield from walk_through(e.get("children") or [])


def leg_length(shape):
    """From hip to sole, averaged over the legs."""
    parts = [p for e in shape["elements"] for p in Part(e, None).all()]
    for p in parts:
        if p.parent is None:
            p.again()
    lengths = [p.parent.R[1] @ p.origin + p.parent.t[1] - min(q.world()[:, 1].min() for q in p.all() if q.seen)
               for p in parts if re.match(r"^Leg[FB][LR](_Upper)?$", p.name)]
    return float(np.mean(lengths))


def sit(shape, clip):
    """The chest is up and the head level, the trunk rests on the ground in the lowest of the poses, and the tail lies down."""
    depths = []
    for frame in clip["keyframes"]:
        poses = frame["elements"]
        lean = abs(poses["Body"].get("rotationZ") or 0)
        poses["Body"]["rotationZ"] = -lean
        carriers = [name for name in ("Neck", "Head") if any(e["name"] == name for e in walk_through(shape["elements"]))]
        for name in carriers:
            poses.setdefault(name, {})["rotationZ"] = round(lean / len(carriers), 1)
        roots = [Part(e, None) for e in shape["elements"]]
        parts = [p for root in roots for p in root.all()]
        for p in parts:
            asked = poses.get(p.name) or {}
            p.angle = np.array([asked.get("rotation" + a) or 0 for a in FAMILIES], float)
            p.offset = np.array([asked.get("offset" + a) or 0 for a in FAMILIES], float)
        for root in roots:
            root.again()
        depths.append((lowest([p for p in solid(parts) if not LIMB.match(p.name)]), parts))
    down = min(depth for depth, _ in depths)

    tail = {}
    for frame, (_, parts) in zip(clip["keyframes"], depths):
        poses, body = frame["elements"], next(p for p in parts if p.name == "Body")
        for a, v in zip(FAMILIES, body.R.T @ np.array([0, -down, 0])):
            poses["Body"]["offset" + a] = round(float((poses["Body"].get("offset" + a) or 0) + v), 2)
        links = [p for p in parts if p.name.startswith("Tail") and limits(p.name)]
        if not tail:
            sideways = {p.name: p.angle[1] for p in links}
            for p in links:
                p.angle[:] = 0
                p.again()
            settle(links, [p for p in solid(parts) if not LIMB.match(p.name)], down)
            tail = {p.name: (*p.angle, sideways[p.name]) for p in links}
        for name, (x, y, z, before) in tail.items():
            swing = (poses.get(name, {}).get("rotationY") or 0) - before  # what the tail does from one pose to the next
            poses[name] = {"rotationX": float(x), "rotationY": round(float(y + swing), 1), "rotationZ": float(z)}


def whole(clip):
    """The engine wants all three axes of a turn or a shift, or none."""
    for frame in clip["keyframes"]:
        for pose in frame["elements"].values():
            for kind in ("offset", "rotation"):
                if any(kind + a in pose for a in FAMILIES):
                    for a in FAMILIES:
                        pose[kind + a] = pose.get(kind + a) or 0


def knees(shape):
    clips = {a["code"]: a for a in shape["animations"]}
    legs = [e for e in walk_through(shape["elements"]) if re.match(r"^Leg[FB][LR](_Upper)?$", e["name"])]
    if "walk" not in clips or not legs or not any(LEG.match(name) for frame in clips["walk"]["keyframes"] for name in frame["elements"]):
        return shape  # no land creature, or done before
    length = leg_length(shape)
    for leg in legs:
        if WHOLE.match(leg["name"]):
            cut(leg)
    for code in ("idle", "walk", "run", "sit"):
        frames = clips[code]["keyframes"] if code in clips else []
        for frame in frames:
            frame["elements"] = {name: pose for name, pose in frame["elements"].items() if not LEG.match(name)}
        if code in BENT:
            bodies = [frame["elements"].setdefault("Body", {}) for frame in frames]
            heights = np.array([body.get("offsetY") or 0 for body in bodies], float)
            heights -= (heights.max() + heights.min()) / 2
            heights *= min(1, BOB[code] * length / max(np.abs(heights).max(), 1e-6))
            for body, height in zip(bodies, heights):
                body["offsetY"] = round(float(height - BENT[code] * length), 2)
    if "sit" in clips:
        sit(shape, clips["sit"])
    for code in ("idle", "walk", "run", "sit"):
        if code in clips:
            whole(clips[code])
    return shape


if __name__ == "__main__":
    for name in sys.argv[1:]:
        path = Path(name)
        path.write_text(json.dumps(knees(json.loads(path.read_text(encoding="utf-8"))), indent=2) + "\n", encoding="utf-8", newline="\n")
        print("knees for", path.stem)
