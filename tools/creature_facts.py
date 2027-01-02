#!/usr/bin/env python3
"""Writes the facts into the bestiary: size, food, climate, taming, breeding, riding, gifts and fights of every creature,
where the plants grow, and the list of creatures in the index.

They come from the entity files and from the tables in src/, so a page can't say anything else than the game.
Everything between `<!-- facts -->`, `<!-- living -->` or `<!-- registry -->` and its end mark is written here. The rest of a page is written by hand.

    python tools/creature_facts.py           writes the pages
    python tools/creature_facts.py --check   changes nothing and fails when a page differs
"""
from __future__ import annotations

import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
BOOK = ROOT / "compendium"
LANG = json.loads((ROOT / "assets/aetherkin/lang/en.json").read_text(encoding="utf-8-sig"))


def source(name: str) -> str:
    return (ROOT / "src" / name).read_text(encoding="utf-8-sig")


GROWTH, AIR, BREED, ECO, STRIKE, WEATHER = (source(f"Aether{n}.cs") for n in ("ElderMorphology", "Atmosphere", "Breeding", "Ecology", "ElementalAttacks", "Weather"))

# How the code's entries read in words. Numbers always come from the code
BREATH = {"kilndrake": "breathes fire", "tidehound": "spits a jet of water", "sovereignwyrm": "strikes with lightning", "aurelung": "strikes with lightning", "prismwyvern": "spits crystal splinters",
          "glacierstrigid": "breathes frost", "quartzback": "throws rock splinters", "borealdragon": "breathes ice-cold air", "siroccodrake": "breathes hot sand", "tempestleviathan": "spits a jet of brine",
          "bogstalker": "spits caustic bile", "pyroclastwyvern": "spits molten cinders", "canopystag": "flings resin and thorns"}
AROUND = {"borealdragon": "whirling snow and bitter cold", "frostling": "a few flakes of snow", "glacierstrigid": "driving snow, and it is cold", "siroccodrake": "flying sand and heat", "duneskink": "a little flying sand",
          "sovereignwyrm": "gusts and flying drops, and it is cool", "aurelung": "wind and flying drops", "kilndrake": "warm air", "tempestleviathan": "gusts and spray", "tidenewt": "a little spray", "bogstalker": "a haze of drops", "mireling": "a little haze",
          "pyroclastwyvern": "heat and embers", "cinderwhelp": "a few embers"}
AWAKE = {"diurnal": "by day", "nocturnal": "at night", "crepuscular": "at dawn and dusk", "all": "day and night"}
GIFT = {"garden_mushrooms": "moss-sporecap", "forge_warmth": "kiln-embercoal", "luminous_silk": "moth-silk", "frost_shed": "boreal-frostscale", "sun_shed": "sirocco-sunscale", "brine_shed": "tempest-seascale",
        "mire_shed": "bog-lanternsac", "pyro_shed": "pyro-basaltscale", "canopy_shed": "canopy-barkscale"}
GIFT_OF = {"sovereignwyrm": "lung-jadescale", "quartzback": "qback-plate", "geodekit": "qback-plate", "prismwyvern": "prism-shard", "quartzhatchling": "prism-shard", "tidehound": "tide-coralfrill", "kelppup": "tide-coralfrill",
           "galewingmanta": "manta-spur", "driftray": "manta-spur", "glacierstrigid": "strigid-plume", "rimeowlet": "strigid-plume", "aurelung": "lung-jadescale", "cloudling": "lung-jadescale"}
FOE = {"wolf-*": "wolves", "bear-*": "bears", "hyena-*": "hyenas", "fox-*": "foxes", "drifter-*": "drifters", "player": "players"}

# What the hand-written pages and the sentences below rest on. If one of these is gone from the code, the words need another look
RULES = {"Ecology": ["isSymbioticFlora ? 0.50f : 0.38f", "isSymbioticFlora ? 32f : 22f", "NotifyFed(isSymbioticFlora ? 1.35f : 1.0f)", "nowDay - lastDay < 0.85", "GiftSatiety = 0.40f", "restHours = InItsRest = circadian switch", "restHours ? \"roost\"", "itemCode != ascendCatalyst", "stab + 0.12", '"aetherkin:fox-phasetuft", 1'],
         "Breeding": ["BreedCooldownDays = 2.0", "BaseIncubationHours = 12.0", "ecoA.Satiety < 0.78f", "within 14 blocks", "NextDouble() < 0.06", "1.04f, 0.90f, 1.35f", "AttrTrust, 65f"],
         "Errand": ["class AiTaskAetherShy", "player.Controls.Sneak"], "Range": ["Sees = 24"], "Weather": ["Math.Pow(scale, 0.52)", "8.0, 76.0"], "Growth": ["0.85f + 0.35f * scale, 0.85f, 3.0f", "ElderTier * 0.12f"]}


def table(text: str, start: str, line: str) -> dict:
    """The entries of a table in the code, from the line with `start` on."""
    found = dict(re.findall(line, text[text.index(start):].split("};")[0]))
    if not found: raise SystemExit(f"creature_facts: the table '{start}' looks different now")
    return found


def name(code: str) -> str:
    return LANG["item-creature-" + code.split(":")[-1]]


def item(code: str) -> str:
    return LANG["item-" + code.split(":")[-1]]


def one(n: str) -> str:
    return ("an " if n[0] in "AEIOU" else "a ") + n


def listed(words: list[str], last: str = "and") -> str:
    return words[0] if len(words) == 1 else ", ".join(words[:-1]) + f" {last} " + words[-1]


def number(x: float) -> str:
    return f"{x:.1f}".rstrip("0").rstrip(".") if x < 10 else f"{round(x, -1 if x >= 1000 else 0):,.0f}"


def load() -> dict:
    out = {}
    mass = table(AIR, "GetProfile(string speciesPath)", r'"(\w+)" => new\(AetherFlightMode\.\w+, ([\d.]+)')
    flies = table(AIR, "GetProfile(string speciesPath)", r'"(\w+)" => new\(AetherFlightMode\.(\w+)')
    young = {a: (b, c) for a, b, c in re.findall(r'\["(\w+)"\] = \("aetherkin:(\w+)", "(\w+)"\)', BREED)}
    reach = {a: float(b) for a, b in re.findall(r'\["(\w+)"\] = new\(([\d.]+), EnumDamageType', STRIKE)}
    around = {a: float(b) for a, b in re.findall(r'case "(\w+)":\s+(?://[^\n]*\s+)?(?:\w[^\n]*\s+)?profile = new AetherWeatherProfile\("\w+", ([\d.]+)', WEATHER)}
    tiers = {a: [float(x) for x in re.findall(r">= ([\d.]+)f", b)][::-1] for a, b in re.findall(r'"(\w+)" => (scale >= [^\n]+),', GROWTH)}
    forms = {a: re.findall(r'=> "([^"(]+?) \(([^")]+)\)"', b) for a, b in re.findall(r'"(\w+)" => tier switch\s*\{(.*?)\}', GROWTH, re.S)}
    for what, words, code in (("breath", BREATH, reach), ("weather", AROUND, around), ("elder form", forms, tiers)):
        if set(words) != set(code): raise SystemExit(f"creature_facts: {what} doesn't fit the code: {sorted(set(words) ^ set(code))}")
    for f, needed in RULES.items():
        gone = [r for r in needed if r not in source(f"Aether{f}.cs")]
        if gone: raise SystemExit(f"creature_facts: Aether{f}.cs has changed, check what the pages say about it: {gone}")
    for g in [*GIFT.values(), *GIFT_OF.values()]:
        if f'"aetherkin:{g}"' not in ECO: raise SystemExit(f"creature_facts: nobody gives {g} any more")
    for f in (ROOT / "assets/aetherkin/entities").rglob("*.json"):
        d = json.loads(f.read_text(encoding="utf-8-sig")); c = d["code"]; own = d["server"]["behaviors"]; wild = d["server"]["spawnconditions"]["worldgen"]
        tasks = [t for b in own if b["code"] == "taskai" for t in b["aitasks"]]
        out[c] = dict(d["behaviorConfigs"]["aetherecology"], **d["behaviorConfigs"]["aethergrowth"], code=c, wild=wild, tasks=tasks, mass=float(mass[c]), flies=flies[c] != "Terrestrial", rides=any(b["code"] == "aetherride" for b in own),
                      health=next(b["maxhealth"] for b in own if b["code"] == "health"), young=young.get(c), reach=reach.get(c), around=around.get(c), tiers=tiers.get(c, []), forms=forms.get(c, []))
    return out


def length(d: dict, scale: float) -> float:
    return d["baseLengthBlocks"] * scale * (1 + 0.12 * sum(scale >= t for t in d["tiers"]))


def weight(d: dict, scale: float) -> float:
    return d["mass"] * scale ** (2.55 if d["flies"] else 2.85)


def facts(d: dict) -> str:
    lo, hi, top = d["minSpawnScale"], d["maxSpawnScale"], d["maxScale"]; w = d["wild"]
    span = lambda f, a, b: f"{number(f(d, a))} to {number(f(d, b))}"
    size = f"{span(length, lo, hi)} blocks long, {span(weight, lo, hi)} kg. Grows to {number(length(d, top))} {'block' if number(length(d, top)) == '1' else 'blocks'} and {number(weight(d, top))} kg"
    health = d["health"]
    if d["indeterminate"]: health = f"{number(health * min(3, .85 + .35 * lo))} to {number(health * min(3, .85 + .35 * hi))}, up to {number(health * min(3, .85 + .35 * top))} when it is old"
    rain = f"rainfall {w['minRain'] * 100:.0f} to {w['maxRain'] * 100:.0f} %"
    rows = [("Size", size), ("Health", health), ("Eats", f"{d['dietDisplay']}, and what you pick from glowing plants"), ("Climate", f"{w['minTemp']} to {w['maxTemp']} °C, {rain}" + (", in woodland" if w.get("minForest", 0) >= .25 else "")),
            ("Awake", AWAKE[d["circadian"]])]
    if d["around"]:
        near, far = (f"{min(76, max(8, d['around'] * s ** .52)):.0f}" for s in (lo, hi))
        rows.append(("Around it", f"{AROUND[d['code']]}, for {'about ' + near if near == far else near + ' to ' + far} blocks"))
    return "| Field | Value |\n|---|---|\n" + "\n".join(f"| **{a}** | {b} |" for a, b in rows)


def living(d: dict, every: dict) -> str:
    n = name(d["code"]); trust = d["bondTrustNeeded"]; brass = not d["isJuvenile"] and trust >= 80; out = []
    kin = [k for k in every.values() if (k.get("ascendsTo") or "").endswith(":" + d["code"])]
    prism = item("resonanceprism-brass") if brass else f"{item('resonanceprism-copper')} or a {item('resonanceprism-brass')}"
    shy = next((t for t in d["tasks"] if t["code"] == "aethershy"), None)
    text = ("It runs from you while it is wild. Take something that it eats in your hand and sneak up to it: then it lets you come. " if shy else "") + f"Feed it by hand until its trust is at {trust}. Then right-click it with a {prism}. From then on it is yours."
    if kin: text += f" You can also raise a {name(kin[0]['code'])}."
    out.append(("Taming", text))
    if d["isJuvenile"]: out.append(("Growing up", f"Right-click your bonded {n} with a {item(d['ascendCatalyst'])}. It turns into {one(name(d['ascendsTo']))} at once, and the item is used up. It stays yours."))
    if d["rides"]:
        steer = "It flies where you look. `W` flies, `Space` climbs, `Shift` gets you off." if d["flies"] else "`W A S D` steers, `Sprint` runs, `Shift` gets you off."
        out.append(("Riding", f"Only its owner can ride it. Right-click with an empty hand to get on. {steer}"))
    elif not d["isJuvenile"]: out.append(("Riding", "Nobody can ride it."))
    if d["perkKind"] == "rift_calm": gift = f"your temporal stability rises by 12 %, and you get one {item('fox-phasetuft')}"
    else: gift = f"2 × {item(GIFT.get(d['perkKind']) or GIFT_OF[d['code']])}"
    how = "Sneak and right-click it with an empty hand" if d["rides"] else "Right-click it with an empty hand"
    out.append(("Daily gift", f"{how}, about once a day, when it isn't hungry: {gift}."))
    if d["young"]: out.append(("Young", f"Two bonded ones that are well fed lay {one(LANG['block-aetheregg-' + d['young'][1]])}, and {one(name(d['young'][0]))} hatches from it."))
    carries = [FLORA[p] for p in FLORA if d["code"] in lives(p).get("Carriers", [])]
    if carries: out.append(("Pollen", f"It carries the pollen of {listed(carries)} from plant to plant, over up to {pollen('Visits')} blocks."))
    melee = next((t for t in d["tasks"] if t["code"] == "meleeattack"), None); runs = next((t for t in d["tasks"] if t["code"] == "fleeentity"), None); fight = []
    if melee: fight.append(f"It leaves you alone until you hurt it. Then it comes after you, and a blow costs {melee['damage']} health.")
    elif d["reach"]: fight.append("It leaves you alone until you hurt it.")
    if melee and len(melee["entityCodes"]) > 1: fight.append(f"It also turns on {listed([FOE[c] for c in melee['entityCodes'] if c != 'player'])} that hurt it.")
    if d["reach"]: fight.append(f"It {BREATH[d['code']]}, up to {d['reach']:g} blocks far.")
    if shy: fight.append(f"While wild it runs from {listed([FOE[c] for c in shy['entityCodes']])} that come within {shy['seekingRange']} blocks.")
    elif runs: fight.append("It runs away when you hurt it.")
    if not fight: fight.append("It flies away when you hurt it." if d["flies"] else "It never fights back.")
    out.append(("In a fight", " ".join(fight)))
    if d["tiers"]:
        steps = [f"**{f[0]}** from {number(length(d, t))} blocks ({f[1].replace(' · ', ', ')})" for t, f in zip(d["tiers"], d["forms"])]
        out.append(("As it grows", "Its body changes with its size: " + "; ".join(steps) + "."))
    return "\n".join(f"- **{a}:** {b}" for a, b in out)


def lives(code: str) -> dict:
    """The numbers of a plant, as the mod itself uses them."""
    text = (ROOT / "src/AetherPlantKinds.cs").read_text(encoding="utf-8")
    entry = re.search(r'new\(\) \{ Code = "' + code + r'",(.*?)\},', text, re.S)[1]
    lists = {k: re.findall(r'"(\w+)"', v) for k, v in re.findall(r"(\w+) = new\[\] \{(.*?)\}", entry)}
    return lists | {k: v == "true" if v in ("true", "false") else float(v) for k, v in re.findall(r"(\w+) = ([-\w.]+)", re.sub(r"\w+ = new\[\] \{.*?\}", "", entry))}


def pollen(what: str) -> int:
    """How far creatures carry pollen, and how many hours it stays on somebody's hands."""
    return int(re.search(rf"const (?:int|double) {what} = (\d+)", "".join((ROOT / f"src/{f}.cs").read_text(encoding="utf-8") for f in ("AetherPlantKinds", "AetherPlants")))[1])


FLORA = {"aetherbloom": "Aetherbloom", "canopyglowmoss": "Canopy Glowmoss", "cinderwort": "Cinderwort", "cloudspirereed": "Cloudspire Reed", "tideglass": "Tideglass Kelp"}


def season(year: float) -> str:
    """A part of the year in words. It begins in the middle of winter, and the seasons begin where the game begins them."""
    names = ("winter", "spring", "summer", "autumn", "winter"); starts = (-0.0274, 0.2164, 0.4685, 0.726, 0.9726, 1.2164)
    i = max(k for k in range(5) if year >= starts[k]); part = (year - starts[i]) / (starts[i + 1] - starts[i])
    return ("early " if part < 1 / 3 else "the middle of " if part < 2 / 3 else "late ") + names[i]


def plant(code: str) -> str:
    """Where a plant grows and what you get from it."""
    grows = next(p for p in json.loads((ROOT / "assets/aetherkin/worldgen/blockpatches/aetherflora.json").read_text(encoding="utf-8")) if p["blockCodes"][0].split("-")[-1] == code)
    kelp = code == "tideglass"; kind = json.loads((ROOT / f"assets/aetherkin/blocktypes/{'aetherkelp' if kelp else 'aetherflora'}.json").read_text(encoding="utf-8")); drops = kind["drops"] if "drops" in kind else kind["dropsByType"]["*"]
    where = f"under sea water, {grows['minWaterDepth']} to {grows['maxWaterDepth']} blocks deep" if kelp else "high ground, with little wood" if "minY" in grows else "woods" if grows["minForest"] > .3 else "open country, with little wood" if grows["maxForest"] < .5 else "open country and light woods"
    if drops[0]["quantity"]["avg"] - drops[0]["quantity"]["var"] < .9 or drops[0]["quantity"]["avg"] + drops[0]["quantity"]["var"] > 2.5: raise SystemExit(f"creature_facts: {code} gives something else now")
    rows = [("Grows in", where), ("Climate", f"{grows['minTemp']} to {grows['maxTemp']} °C, rainfall {grows['minRain'] * 100:.0f} to {grows['maxRain'] * 100:.0f} %"),
            ]
    k = lives(code); seed = "spores" if k.get("NeedsRain") or kelp else "seeds"; wilts = k.get("Wilts", True); low, high = int(k.get("Lowest", 1)), int(k.get("Highest", 1))
    needs = [f"{k['Coldest']:.0f} to {k['Warmest']:.0f} °C while it grows"]
    if "Driest" in k: needs.append(f"rainfall over {k['Driest'] * 100:.0f} %, or wet farmland")
    if "Wettest" in k: needs.append(f"rainfall under {k['Wettest'] * 100:.0f} %")
    needs.append("salt water" if kelp else "shade" if "Brightest" in k else "daylight")
    size = "never higher than a block" if not k.get("Large") else "a bush of a block and a half" if high == 1 else f"{low} to {high} blocks"
    if k.get("Large"): size += " from its second year on" + ("" if k["Large"] == 1 else f": every one on farmland, and about one in {round(1 / k['Large'])} in the wild")
    if kelp: size += ", and never higher than a block below the surface"
    far = int(k["Pollen"]); blown = int(k.get("Blown", 0)); reach = f"from up to {far} blocks" + (f", and up to {far + blown} with the wind" if blown else "") + (", when it rains" if k.get("NeedsRain") else "")
    rows += [("Grows on", "sand, gravel and soil" if kelp else "soil, farmland, gravel and sand"), ("Needs", ", ".join(needs)),
             ("Its year", f"grows from {season(k['Wakes'])}, blooms from {season(k['BloomsFrom'])} to {season(k['BloomsTo'])}, and has {seed} until {season(k['Rests'])}. " + ("Then it wilts, and comes back from its root" if kelp else "Then it wilts, and comes back from its root. Under a roof or a tree it keeps its leaves" if wilts else "It stays green in winter")),
             ("Size", size), ("Male and female", f"about half and half. You see which it is when it blooms. A female one has {seed} once pollen gets to it, {reach}" + (f". With {listed([one(name(c)) for c in k['Carriers']], 'or')} within {pollen('Visits')} blocks, it also comes from up to {pollen('Visits')} blocks" if k.get("Carriers") else "")),
             ("Pollen by hand", f"right-click a male one in bloom with an empty hand, and then a female one. The pollen stays on your hands for {pollen('Lasts')} hours of the game" + (". The moss has to be wet" if k.get("NeedsRain") else "")),
             ("Spreads", f"up to {int(k['Throws'])} block{'s' if k['Throws'] > 1 else ''} far" + (", farther with the wind" if k.get("Drifts") else "") + ", in patches of land that suit it. Farmland, paths and floors stay free. The world setting \"Aetherkin plants spread\" turns it off"),
             ("When you cut it", f"{item('botanical-' + ('tideglasskelp' if kelp else code))}, most of it in bloom, and {seed} when it is ripe. The root stays and grows again. Cut that away too, and the plant is gone"),
             ("When you dig it out", "with a shovel at the ground you get the whole plant, to set it elsewhere"), ("When you sow it", f"{seed} need no farmland. Where many stand, one in three does not come back after winter" + ("" if kelp else ". On farmland every one does"))]
    return "| Field | Value |\n|---|---|\n" + "\n".join(f"| **{a}** | {b} |" for a, b in rows)


def registry(every: dict, page: dict) -> str:
    """The list for the index: each young one with what it becomes."""
    link = lambda c: f"[{name(c)}](fauna/{page[c]})"; rows = []
    for d in sorted((d for d in every.values() if d["isJuvenile"]), key=lambda d: name(d["code"])):
        up = every[d["ascendsTo"].split(":")[-1]]
        rows.append(f"- {link(d['code'])} grows into {link(up['code'])}" + (", which you can ride" + (" through the air" if up["flies"] else "") if up["rides"] else ""))
    alone = [d for d in every.values() if not d["isJuvenile"] and not any((k.get("ascendsTo") or "").endswith(":" + d["code"]) for k in every.values())]
    return "\n".join(rows + [f"- {link(d['code'])}, the largest of all, " + ("which you can ride through the air" if d["rides"] else "") for d in alone])


def main() -> int:
    check = "--check" in sys.argv[1:]; every = load(); old = []
    fauna = {re.search(r"^id: aetherkin:(\w+)$", f.read_text(encoding="utf-8"), re.M)[1]: f for f in sorted((BOOK / "fauna").glob("*.md"))}
    parts = [(f, [("facts", facts(every[c])), ("living", living(every[c], every))]) for c, f in fauna.items() if c in every]
    parts += [(f, [("facts", plant(f.stem.replace("-", "") if f.stem != "tideglass-kelp" else "tideglass"))]) for f in sorted((BOOK / "flora").glob("*.md"))]
    parts += [(BOOK / "INDEX.md", [("registry", registry(every, {c: f.name for c, f in fauna.items()}))])]
    seen = set(fauna)
    for f, marks in parts:
        text = new = f.read_text(encoding="utf-8")
        for mark, words in marks:
            new, n = re.subn(rf"(<!-- {mark} -->\n).*?(<!-- /{mark} -->)", lambda m: m[1] + words + "\n" + m[2], new, flags=re.S)
            if n != 1: raise SystemExit(f"creature_facts: {f.name} needs one place marked '{mark}'")
        if new != text:
            old.append(f.name)
            if not check: f.write_text(new, encoding="utf-8", newline="\n")
    if seen != set(every): raise SystemExit(f"creature_facts: without a page or without a creature: {sorted(seen ^ set(every))}")
    if check and old: print("FACTS_DIFFER:", ", ".join(old), "(run python tools/creature_facts.py)"); return 1
    print(f"FACTS_OK: {len(seen)} creatures, {len(parts)} pages" + (f", {len(old)} pages rewritten" if old else ""))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
