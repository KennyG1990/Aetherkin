---
id: society-sim-boundary
title: Aetherkin vs. Society Sim (Kin & Craft) Behavioral Boundary Contract
category: spec
version: 1.1
status: Active Contract (VS 1.22.8+)
---

# Aetherkin ↔ Society Sim Behavioral Boundary

> *Society Sim decides what a creature wants, where it goes and with whom. Kin & Craft passes facts and decisions between the two. Aetherkin has the body, and knows what each species is like.*

There are three parties:

- **Society Sim** is an engine of rules and memory. It ships inside Kin & Craft. It knows no species, no predators, no seasons and no temperature, and it never decides who wins a fight.
- **Kin & Craft** is the translator. It reports to the engine what the game has measured, and sends the decision back as an order.
- **Aetherkin** has everything that belongs to the body and to a species: movement, animation, reflexes, diet, hunting, fighting, play, and the description of each species.

Aetherkin stays fully playable when Kin & Craft is not installed.

---

## 1. Strict Ownership Split

| Concern | **Aetherkin** (body and nature) | **Society Sim, through Kin & Craft** (wishes and memory) |
|---|---|---|
| **Locomotion, Physics & Animation** | `AetherProceduralRig` (5-layer springs, banking, slope pitch), `EntityBehaviorAetherFlight`, rider controls, local obstacle avoidance | Never runs per-tick movement or animation |
| **Growth & Morphology** | `EntityBehaviorAetherGrowth` (`aetherScale`, `aetherElderTier`) & `AetherElderMorphology` (`OnTesselation` extra segments/legs/crowns) | Reads `scale`, `sizeTier`, `elderTier` as world facts for chronicles, fear/awe, and Crown bounties |
| **Immediate Tactical Combat AI** | Short-range `taskai` / flight reflexes: retaliate when hit (`meleeattack`/`seekentity`), flee when startled (`fleeentity`), Fang & Forge topple/aerial-grounding response (`fangforgeGroundedUntil`) | Never runs millisecond combat swings or hit-zone physics; receives post-hunt outcomes (`fangforge:crown-carve`, `fangforge:crown-record`, `fangforge:crown-capture`) |
| **Player Direct Stewardship** | Diet hand-feeding, Resonance Prism bonding, Stage I → II Ascension, Follow/Stay, daily ethical sheds | Records bonded companions (`generation = 2`) as trusted village-safe animals |
| **Physiological Needs Telemetry** | Tracks local `satiety`, `energy`, circadian clock & publishes snapshots to `ObjectCache["aetherkin.society.actors"]` | Uses actor state + world conditions to decide long-term priorities |
| **Company and herds** | Walks beside the others, waits, calls. The young run to a grown one of their family (a reflex, always here) | Who belongs together, who likes whom, who goes along |
| **Quarrels** | Threat display, fight, and the report of who won | Who insists, who gives way, what they remember of it |
| **Hunting** | What a species hunts; stalk, chase, kill and meal | Whether hunger is worth the danger |
| **Play** | What it looks like | When, and with whom |
| **Seasons and long journeys** | What a species needs (temperature, food, cover) and the journey itself, while the creature is loaded | Which of the known places suits best, also for land that is not loaded; how many live where |
| **Settlement Coexistence, Rumors & Economy** | Executes short-lived spatial intent directives (`coil_peak`, `visit_village_hearth`, `forage`, `patrol_perimeter`, `avoid_village`, `roost`) | **OWNS:** Village memory, witness conversations, Crown Elder location rumors, Prism Wright / Hunter Guild commissions & bounty turn-ins |

---

## 2. Clean Data & Directive Interface (Zero Hard DLL Coupling)

- **Aetherkin → Society Sim (Facts Only):**
  - `ObjectCache["aetherkin.society.actors"]`: `Dictionary<long, ITreeAttribute>` (`entityId`, `species`, `scale`, `elderTier`, `sizeTier`, `diet`, `satiety`, `energy`, `trust`, `bonded`, `owner`, `activity`, `x/y/z`).
    - When the last order carried a number: `order` (`long`, that number) and `orderState` (`going`, `there`, `done`, `refused` or `broken`). The number is not saved, so after loading both are missing until the next order (`src/AetherOrder.cs`).
  - `ObjectCache["aetherkin.society.demand"]`: `Dictionary<string, int>` regional Prism Wright crafting demand.
  - Event `aetherkin:village-sighting`: throttled sighting facts near settlements.
- **Society Sim → Aetherkin (High-Level Spatial Intents):**
  - Event `aetherkin:society-directive` or `ObjectCache["aetherkin.society.directives"]`: `{ entityId, directive, x, y, z, durationHours, order }`.
  - Carried out today: `coil_peak`, `visit_village_hearth`, `forage`, `patrol_perimeter`, `avoid_village`, `roost`. An unknown word is a walk to the place that came with it.
  - Planned for number 2 of this interface, not built (AK-SPEC-34 on the board): `gather`, `play`, `hunt`, `challenge`, `give_way`, `migrate_toward`, a report of how each order ended, and `ObjectCache["aetherkin.nature"]` with the description of each species.

### How the two find each other

- **Presence:** Kin & Craft writes `ObjectCache["villagers.off"]` before any mod starts, even when nothing is switched off. If the note exists, Kin & Craft is there, whatever its mod ID. A Kin & Craft from before 2026-12-26 leaves no note and counts as absent.
- **Version of this interface:** `ObjectCache["aetherkin.society.contract"]`, an `int`, written by Kin & Craft at the same moment. Without it the version is 1. Below `AetherSocietyBridge.NeededContract` Aetherkin asks for a newer Kin & Craft in the log and stays on its own. Kin & Craft does not write the number yet, and Aetherkin needs no more than 1.
- **Silence:** when creatures without a directive get none for about 6 minutes while somebody plays, the log says so, once for each silence, and the creatures live on their own.
- **Residents** are known by their entity class, which ends in `.Resident`.

## 3. Without the simulation

Without Kin & Craft, or when it has been silent for about 6 minutes, creatures live by simple rules in Aetherkin. These keep no memory and start no threads.

- **Since 0.7.1:** a creature under half its satiety looks for food, animals lie down in their hours of rest (the same hours as in Kin & Craft), and elders coil on a peak within 64 blocks. Otherwise they wander. The body carries this out in the same way as an order from the simulation (`Decide` in `src/AetherEcology.cs`). Flyers do so since 0.8.0: they fly on until they come past open, level ground, and lie down there (AK-SPEC-32). The families that live on land also keep together, and those of Chronofox, Tidehound and Kiln Drake play (`src/AetherCompany.cs`). A page in `compendium/nature/` says in `in_game` which of its habits work, and `tools/check_nature.py` compares that with the entity files.
- **Planned, not built (AK-SPEC-34):** simple versions of company, play, hunting, quarrels and leaving with the season. They read the same description of each species as the simulation does, so a species has the same nature either way. The descriptions are in `compendium/nature/`.

The simple rules rest while the simulation sends orders. Nothing is lost in either direction when it comes or goes.
