#!/usr/bin/env python3
"""Checks compendium/nature: every species has one page, the pages agree with each other, and hunters can eat what they hunt."""
from __future__ import annotations

import json
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[1]
# Animals of the base game (assets/survival/entities/animal) and what they are to a hunter's diet
GAME = {"hare": "meat", "goat": "meat", "elk": "meat", "moose": "meat", "deer": "meat", "bear": "meat", "gazelle": "meat", "hyena": "meat", "pig": "meat", "sheep": "meat", "raccoon": "meat",
        "chicken": "poultry", "freshwater fish": "fish", "saltwater fish": "fish", "reef fish": "fish"}
FOOD = {"meat": ("meat", "bushmeat", "redmeat", "venison"), "poultry": ("poultry", "meat"), "fish": ("fish",)}
SECTIONS = ("Company", "Through the year", "Food and enemies", "Quarrels", "Play")


def main() -> int:
    diet, live = {}, {}
    for f in (ROOT / "assets/aetherkin/entities").rglob("*.json"):
        d = json.loads(f.read_text(encoding="utf-8-sig"))
        eco = d["behaviorConfigs"]["aetherecology"]; live[d["code"]] = {k for k, on in (("company", eco.get("keepsTogether")), ("play", eco.get("plays"))) if on}
        if eco.get("family"): live[d["code"]].add("family " + eco["family"])
        diet[d["code"]] = next((b["dietKeywords"] for b in [*d["server"]["behaviors"], *d.get("behaviorConfigs", {}).values()] if "dietKeywords" in b), None)
    wrong, page, facts = [], {}, {}
    for f in sorted((ROOT / "compendium/nature").glob("*.md")):
        if f.stem == "README": continue
        head, body = f.read_text(encoding="utf-8").split("---\n", 2)[1:]
        d = yaml.safe_load(head)
        if d["id"] != f.stem: wrong.append(f"{f.name}: its id is {d['id']}")
        wrong += [f"{f.name}: no section '{s}'" for s in SECTIONS if f"\n## {s}\n" not in body]
        for s in d["adult"] + d["young"]:
            if s in page: wrong.append(f"{s}: on two pages")
            page[s] = d; facts[s] = {k: d.get(k, {}).get(s, []) for k in ("hunts", "hunted_by", "rivals", "gives_way", "mobs", "friends")}
    for s, d in page.items():
        says = set(d["in_game"] or []) | ({"family " + d["id"]} if d["in_game"] else set())  # `no` in the files that describe what isn't built yet
        # Only the young have to play, and a grown one that lives alone keeps no company
        needs = says - ({"play"} if s in d["adult"] else set()) - ({"company"} if s in d["adult"] and d["company"] == "alone" else set())
        if not needs <= live.get(s, set()) <= says: wrong.append(f"{s}: the page says {sorted(says) or 'nothing'} is in the game, its entity file says {sorted(live.get(s, [])) or 'nothing'}")
    wrong += [f"{s}: has no page" for s in diet.keys() - page.keys()] + [f"{s}: isn't in the game" for s in page.keys() - diet.keys()]
    for s, own in facts.items():
        for key, others in own.items():
            for o in others:
                if o == "own kind" and key == "rivals": continue
                if o in GAME and key == "hunts":
                    if not any(w == k or w in k for w in FOOD[GAME[o]] for k in diet.get(s) or []): wrong.append(f"{s}: hunts {o}, but doesn't eat {GAME[o]}")
                    continue
                if o not in facts: wrong.append(f"{s}: {key} names {o}, which nobody knows"); continue
                back = {"hunts": "hunted_by", "hunted_by": "hunts", "rivals": "rivals", "friends": "friends"}.get(key)
                if back and s not in facts[o][back]: wrong.append(f"{s}: {key} {o}, but {o} doesn't say so")
    for line in sorted(wrong): print("WRONG", line)
    print(f"NATURE_OK: {len(page)} species" if not wrong else f"{len(wrong)} mistakes")
    return bool(wrong)


if __name__ == "__main__":
    raise SystemExit(main())
