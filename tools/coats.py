"""Writes the mean colour of each creature's drawing to assets/aetherkin/config/coats.json.

The renderer needs it to pull a rare variant towards its own colour, whatever the creature looks like.
Run it after a drawing has changed. With --check it writes nothing and fails when the file is out of date,
or when a variant can hardly be told from the plain creature or from another variant.
"""
import json
import re
import sys
from pathlib import Path

import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
FILE = ROOT / "assets/aetherkin/config/coats.json"


def painted(path):
    """The pixels of a drawing without the unused ground of the sheet"""
    a = np.asarray(Image.open(path).convert("RGBA")).reshape(-1, 4).astype(float)
    a = a[(a[:, 3] > 40) & (a[:, :3].max(1) > 0)][:, :3]
    u, n = np.unique(a, axis=0, return_counts=True)
    return a[~(a == u[n.argmax()]).all(1)] if n.max() > 0.2 * len(a) else a


def lab(c):
    c = np.clip(np.asarray(c, float) / 255, 0, 1)
    c = np.where(c > .04045, ((c + .055) / 1.055) ** 2.4, c / 12.92)
    x = c @ np.array([[.4124, .3576, .1805], [.2126, .7152, .0722], [.0193, .1192, .9505]]).T / np.array([.9505, 1, 1.089])
    f = np.where(x > .008856, np.cbrt(x), 7.787 * x + 16 / 116)
    return np.stack([116 * f[..., 1] - 16, 500 * (f[..., 0] - f[..., 1]), 200 * (f[..., 1] - f[..., 2])], -1)


def variants():
    """The colours as they stand in the code"""
    code = (ROOT / "src/AetherCoat.cs").read_text(encoding="utf-8")
    return {m[0]: [float(v) for v in m[1:]] for m in re.findall(r'\["(\w+)"\] = new\((\d+), (\d+), (\d+), ([\d.]+)f?, ([\d.]+)f?\)', code)}


def factor(mean, v):
    """The same sum as AetherCoat.For"""
    t = np.array(v[:3]); light = lambda c: np.dot(c, (.3, .59, .11))
    want = mean * (1 - v[4]) + t * light(mean) * v[3] / light(t) * v[4]
    want = want * min(1, 225 / want.max())
    return np.clip(want / np.maximum(mean, 1), .2, 3.2)


def main():
    drawings = sorted((ROOT / "assets/aetherkin/textures/entity").glob("*.png"))
    pixels = {p.stem: painted(p) for p in drawings}
    text = json.dumps({k: [round(x) for x in v.mean(0)] for k, v in pixels.items()}, indent=2)
    text = re.sub(r"\[\s+(\d+),\s+(\d+),\s+(\d+)\s+\]", r"[\1, \2, \3]", text) + "\n"
    if "--check" not in sys.argv:
        FILE.write_text(text, encoding="utf-8", newline="\n")
        print("written:", len(pixels), "drawings"); return 0
    bad = [] if FILE.exists() and FILE.read_text(encoding="utf-8") == text else ["coats.json is out of date, run tools/coats.py"]
    kinds = variants(); least = {}
    for name, a in pixels.items():
        a = a[::max(1, len(a) // 2000)]; mean = np.round(pixels[name].mean(0))
        look = {"plain": lab(a), **{k: lab(a * factor(mean, v)) for k, v in kinds.items()}}; keys = list(look)
        for i, x in enumerate(keys):
            for y in keys[i + 1:]:
                far = np.linalg.norm(look[x] - look[y], axis=1).mean(); least[x, y] = min(least.get((x, y), (999, "")), (far, name))
    for (x, y), (far, name) in sorted(least.items(), key=lambda e: e[1])[:5]:
        print(f"{x} and {y}: {far:.1f} apart on {name}")
    # A difference of 2 is just seen side by side, 10 is seen at a glance
    bad += [f"{x} and {y} look alike on {name} ({far:.1f})" for (x, y), (far, name) in least.items() if far < 8]
    print("\n".join(bad) if bad else f"PASS: {len(kinds)} variants on {len(pixels)} drawings", flush=True)
    return 1 if bad or len(kinds) != 5 else 0


if __name__ == "__main__":
    sys.exit(main())
