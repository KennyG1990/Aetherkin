"""The pose of a flyer on the ground: it lies low with folded wings and holds on.

Same way of working as lay_down.py, without the roll. The belly comes to the ground, and legs, neck and tail turn, within what
their joints allow, until they lie as low as they can. Wings that have an arm fold back along the body. Those of a ray or a
moth, which are wider than the animal is long, lie flat on the ground.

    python tools/perch.py            all flyers
    python tools/perch.py prismwyvern
"""
import json
import re
import sys
from pathlib import Path

import numpy as np

from lay_down import FAMILIES, Part, limits, lowest, settle, solid, LIMB

ROOT = Path(__file__).resolve().parents[1] / "assets/aetherkin"
FLAT = {"galewingmanta", "driftray", "lumenmoth", "cloudling"}
BREATH = 2.6  # seconds


def fold(body, trunk):
    """Sweeps the inner wing back, then the outer parts forth and back like the sticks of a fan, so that they end beside the body."""
    for wing in [p for p in body.all() if re.match(r"(Hind)?Wing\w+_Inner$", p.name)]:
        side = np.sign(wing.world()[:, 2].mean() - body.world()[:, 2].mean())
        shoulder = wing.world()[:, 0].min() - 1
        links = [wing]
        while True:
            after = [c for c in links[-1].children if re.match(r"(Hind)?Wing\w+_(Mid|Outer|Tip)$", c.name)]
            if not after:
                break
            links.append(after[0])

        def cost():
            wide, total = 0.0, 0.0
            for p in wing.all():
                if not p.seen:
                    continue
                at, w = p.world(), p.volume ** (1 / 3)
                out = (at[:, 2] - body.world()[:, 2].mean()) * side
                wide += w * (np.maximum(out, 0).mean() + 3 * np.maximum(-out, 0).mean() + 0.25 * max(0.0, -out.min()))
                wide += w * 0.5 * np.maximum(shoulder - at[:, 0], 0).mean()  # the head is at the low end of x
                wide += w * 4 * max(0.0, 0.3 + GROUND[0] - at[:, 1].min()) + w * 0.45 * np.maximum(at[:, 1] - body.world()[:, 1].max(), 0).mean()
                for other in trunk:
                    inside = (at - other.t) @ other.R
                    margin = np.abs(other.size) * 0.08
                    wide += w * 1.2 * other.size.max() * np.all((inside > margin) & (inside < other.size - margin), axis=1).mean()
                total += w
            return wide / total + 0.012 * sum(np.abs(l.angle[[0, 2]]).sum() for l in links) + 0.002 * sum(abs(l.angle[1]) for l in links)

        reach = [(0, 40), (1, 85), (2, 35)]
        for _ in range(4):
            for i, link in enumerate(links):
                for axis, most in reach if i == 0 else [(0, 35), (1, 150), (2, 30)]:
                    tried = []
                    for angle in np.arange(-most, most + 1, 5):
                        link.angle[axis] = angle
                        link.again()
                        tried.append((cost(), abs(angle), angle))
                    link.angle[axis] = min(tried)[2]
                    link.again()


GROUND = [0.0]


def perch(shape, flat):
    clips = [a for a in shape["animations"] if a["code"] != "perch"]
    roots = [Part(e, None) for e in shape["elements"]]
    parts = [p for r in roots for p in r.all()]
    body = next(p for p in parts if p.name == "Body")
    for r in roots:
        r.again()
    touching = solid(parts)
    trunk = [p for p in touching if not LIMB.match(p.name)]
    GROUND[0] = lowest(trunk)
    wings = [p for p in body.all() if re.match(r"(Hind)?Wing", p.name) and limits(p.name)]
    if not flat:
        fold(body, trunk)
    # Asleep, not dead: neck and head stay straight and only go up and down, and the face looks level
    face = [p for p in body.all() if re.match(r"(Neck|Head)$", p.name)]
    around = [q for f in face for q in f.all() if q not in face]
    settle([p for p in body.all() if limits(p.name) and p not in face and p not in around and (flat or p not in wings)], trunk, GROUND[0])
    head = next((p for p in face if p.name == "Head"), None)
    if head:
        nod = face[0] if face[0] is not head else None
        tried = []
        for bend in (np.arange(-35, 36, 2.5) if nod else [0.0]):
            if nod:
                nod.angle[2] = bend
                head.angle[2] = -bend
            else:
                head.angle[2] = 0.0
            face[0].again()
            low = min(p.world()[:, 1].min() for p in head.all() if p.seen and p.volume > 0.2 * head.volume)
            tried.append((abs(low - GROUND[0] - 0.4) + 0.01 * abs(bend), bend))
        if nod:
            nod.angle[2] = min(tried)[1]
            head.angle[2] = -nod.angle[2]
        face[0].again()
    above = body.parent.R if body.parent else np.eye(3)
    down = (above @ turn_of(body)).T @ np.array([0, -lowest(touching), 0])

    def pose(breath):
        out = {"Body": {**{"offset" + a: round(float(v), 2) for a, v in zip(FAMILIES, down)}, **{"rotation" + a: 0.0 for a in FAMILIES}}}
        for p in body.all():
            if limits(p.name):
                angle = p.angle.copy()
                if p is head:
                    angle[2] += breath * 2.0
                elif p in wings and p.name.endswith("_Inner"):
                    angle[0] += breath * 1.2 * (-1 if re.search(r"R_Inner$", p.name) else 1)
                out[p.name] = {"rotation" + a: round(float(v), 2) for a, v in zip(FAMILIES, angle)}
        return out

    frames = round(30 * BREATH)
    clips.append({"name": "Perch", "code": "perch", "quantityframes": frames, "onActivityStopped": "EaseOut", "onAnimationEnd": "Repeat",
                  "keyframes": [{"frame": 0, "elements": pose(0)}, {"frame": frames // 2, "elements": pose(1)}, {"frame": frames - 1, "elements": pose(0)}]})
    shape["animations"] = clips
    return shape


def turn_of(part):
    from lay_down import turn
    return turn(*part.rest)


def flyers():
    for path in sorted((ROOT / "entities").glob("*.json")):
        text = path.read_text(encoding="utf-8-sig")
        if '"aetherflight"' in text:
            yield path, ROOT / "shapes" / (json.loads(text)["client"]["shape"]["base"].split(":")[-1] + ".json")


if __name__ == "__main__":
    for path, model in flyers():
        if sys.argv[1:] and path.stem not in sys.argv[1:]:
            continue
        shape = perch(json.loads(model.read_text(encoding="utf-8-sig")), path.stem in FLAT)
        model.write_text(json.dumps(shape, indent=2) + "\n", encoding="utf-8", newline="\n")
        print("on the ground", path.stem)
