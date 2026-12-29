"""The pose a dead body comes to rest in.

A dying clip used to roll the body and nothing else: the legs stayed stiff, one wing went into the ground and the other
one stood up in the air. `lay` keeps the roll and works out the rest from the model: every limb, the neck and the tail
turn, within what their joints allow, until they lie as low as they can without going into the ground or through the
trunk. The wing on the side it falls to folds towards the back and never the other way round: it would sweep through under
the body and throw it up. The body moves so that it touches the ground, at the end and on the way there. The fall takes as
long as a thing of this height needs to tip over.

The generators call this for every model they build. For a model without a generator:

    python tools/lay_down.py assets/aetherkin/shapes/entity/canopystag.json
"""
import json
import re
import sys
from pathlib import Path

import numpy as np

# Which parts may turn, and how far around x (out from the body), y (sideways) and z (up and down, back and forth)
JOINTS = [
    (r"(Hind)?Wing\w+_Inner$|(Hind)?Wing(Bud)?[LR]$", (100, 35, 20)),
    (r"Wing\w+_(Mid|Outer|Tip)$", (75, 30, 15)),
    (r"Leg\w+_(Lower|Fore)$", (0, 0, 80)),
    (r"Leg\w+_Foot$|Paw\w+$|Talon\w+$", (15, 10, 30)),
    (r"Leg([FBM]?[LR]|\d[LR])(_Upper)?$", (45, 20, 60)),
    (r"Neck$", (10, 25, 20)),
    (r"Head$", (30, 25, 25)),
    (r"Tail[LR]_(Base|Mid|Tip)$", (15, 20, 25)),
    (r"(Tail|TailSeg|Seg)\d+$|Tail\w*_(Base|Mid|Tip)$|Abdomen$", (12, 16, 14)),
    (r"(Whisker|Antenna|Ribbon)\w*_(Base|Tip|Seg\d+)$|Barbel[LR]$", (30, 45, 45)),
    (r"Ear[LR]$|Tail$|Tail\w*_(Flame|Glow)$|CollarMedallion$", (20, 20, 25)),
]
LIMB = re.compile(r"^(Leg|Paw|Talon|Wing|HindWing|Tail|Neck|Head|Whisker|Antenna|Ribbon|Seg|Ear|Fin_Seg)")
FAMILIES = ("X", "Y", "Z")


def limits(name):
    return next((lim for pattern, lim in JOINTS if re.match(pattern, name)), None)


def turn(rx, ry, rz):
    x, y, z = np.radians((rx, ry, rz))
    cx, sx, cy, sy, cz, sz = np.cos(x), np.sin(x), np.cos(y), np.sin(y), np.cos(z), np.sin(z)
    return (np.array([[1, 0, 0], [0, cx, -sx], [0, sx, cx]])
            @ np.array([[cy, 0, sy], [0, 1, 0], [-sy, 0, cy]])
            @ np.array([[cz, -sz, 0], [sz, cz, 0], [0, 0, 1]]))


class Part:
    def __init__(self, element, parent):
        self.name, self.parent, self.children = element["name"], parent, []
        self.start = np.array(element["from"], float)
        self.size = np.array(element["to"], float) - self.start
        self.origin = np.array(element.get("rotationOrigin") or (0, 0, 0), float)
        self.rest = np.array([element.get("rotation" + a) or 0 for a in FAMILIES], float)
        faces = element.get("faces") or {}
        self.seen = bool(np.any(np.abs(self.size) > 0.01)) and any(f.get("enabled", True) for f in faces.values())
        self.volume = float(np.prod(np.maximum(np.abs(self.size), 0.4))) if self.seen else 0.0
        self.angle, self.offset = np.zeros(3), np.zeros(3)
        steps = np.array([[i, j, k] for i in (0, .5, 1) for j in (0, .5, 1) for k in (0, .5, 1)])
        self.points = steps * self.size
        for child in element.get("children") or []:
            self.children.append(Part(child, self))

    def place(self, rotation, position):
        """The engine's own order: to the joint, turn, back from the joint to the corner."""
        self.R = rotation @ turn(*(self.rest + self.angle))
        self.t = position + rotation @ self.origin + self.R @ (self.start + self.offset - self.origin)
        for child in self.children:
            child.place(self.R, self.t)

    def all(self):
        yield self
        for child in self.children:
            yield from child.all()

    def world(self):
        return self.points @ self.R.T + self.t

    def again(self):
        if self.parent is None:
            self.place(np.eye(3), np.zeros(3))
        else:
            self.place(self.parent.R, self.parent.t)


def solid(parts):
    """The parts a body rests on. Crystals, ferns and spines may press into the ground."""
    heavy = 0.12 * max(p.volume for p in parts)
    return [p for p in parts if p.seen and (p.volume >= heavy or LIMB.match(p.name))]


def lowest(parts):
    return min(p.world()[:, 1].min() for p in parts)


def settle(moving, trunk, ground, one_way={}):
    """Turns each part, within what its joint allows, until it and all it carries lie as low as they can.

    The parts in `one_way` turn around x to one side only: 1 or -1.
    """
    def cost(limb):
        total, weight = 0.0, 0.0
        for p in limb.all():
            if not p.seen:
                continue
            w = p.volume ** (1 / 3)
            at = p.world()
            height = at[:, 1] - ground
            total += w * (height.mean() + 40 * np.square(np.minimum(height, 0)).mean() + 6 * max(0.0, -height.min()))
            for other in trunk:
                inside = (at - other.t) @ other.R
                margin = np.abs(other.size) * 0.12
                total += w * 0.35 * other.size.max() * np.all((inside > margin) & (inside < other.size - margin), axis=1).mean()
            weight += w
        return total / max(weight, 1e-6) + 0.004 * np.abs(limb.angle).sum()

    for _ in range(3):
        for limb in moving:
            for axis, limit in enumerate(limits(limb.name)):
                tried = []
                for angle in np.arange(-limit, limit + 0.1, 5 if limit > 20 else 4):
                    if axis == 0 and angle * one_way.get(limb.name, angle) < 0:
                        continue
                    limb.angle[axis] = angle
                    limb.again()
                    tried.append((cost(limb), abs(angle), angle))
                limb.angle[axis] = min(tried)[2]
                limb.again()


def lay(shape):
    clip = next((a for a in shape["animations"] if a["code"] == "die"), None)
    if clip is None:
        return shape
    roots = [Part(e, None) for e in shape["elements"]]
    parts = [p for r in roots for p in r.all()]
    body = next(p for p in parts if p.name == "Body")
    last = clip["keyframes"][-1]
    roll = np.array([last["elements"]["Body"].get("rotation" + a) or 0 for a in FAMILIES], float)
    touching = solid(parts)
    trunk = [p for p in touching if not LIMB.match(p.name)]
    moving = [p for p in body.all() if limits(p.name)]
    for r in roots:
        r.again()
    above = body.parent.R if body.parent else np.eye(3)
    height = body.world()[:, 1].mean() / 16
    frames = max(12, round(30 * 2.6 * np.sqrt(height / 9.81)))

    def fall(share):
        body.angle, body.offset = roll * share, np.zeros(3)
        for r in roots:
            r.again()

    fall(1)
    middle = body.world()[:, 1].mean()
    low_wings = {p.name: -np.sign(roll[0]) for p in moving if re.match(r"(Hind)?Wing", p.name) and p.world()[:, 1].mean() < middle}
    settle(moving, trunk, lowest(trunk), low_wings if abs(roll[0]) > 45 else {})
    end = {p.name: p.angle.copy() for p in moving}

    def key(share):
        eased = 3 * share ** 2 - 2 * share ** 3  # as AetherClips joins two poses
        for p in moving:
            p.angle = end[p.name] * eased
        fall(eased)
        offset = (above @ turn(*(body.rest + body.angle))).T @ np.array([0, -lowest(touching), 0])
        return {"offset" + a: round(float(v), 2) for a, v in zip(FAMILIES, offset)}

    poses = [clip["keyframes"][0]]
    for frame in (round(frames / 4), round(frames / 2), round(frames * 3 / 4)):
        poses.append({"frame": frame, "elements": {"Body": key(frame / frames)}})
    fallen = {"Body": {**key(1), **{"rotation" + a: float(v) for a, v in zip(FAMILIES, roll)}}}
    for p in moving:
        # Also the parts that keep still: the engine moves a part on its own only if some clip names it, and the rig moves them all
        fallen[p.name] = {"rotation" + a: float(v) for a, v in zip(FAMILIES, end[p.name])}
    clip["keyframes"] = poses + [{"frame": frames, "elements": fallen}]
    clip["quantityframes"] = frames + 2
    return shape


if __name__ == "__main__":
    for name in sys.argv[1:]:
        path = Path(name)
        path.write_text(json.dumps(lay(json.loads(path.read_text(encoding="utf-8"))), indent=2) + "\n", encoding="utf-8", newline="\n")
        print("laid down", path.stem)
