---
id: society-sim-boundary
title: Aetherkin vs. Society Sim (Kin & Craft) Behavioral Boundary Contract
category: spec
version: 1.0
status: Active Contract (VS 1.22.8+)
---

# Aetherkin ↔ Society Sim Behavioral Boundary

> *The Vintage Story game thread captures world facts and executes immediate physical reflexes; **Society Sim** (`SocietySim.Cli` inside **Kin & Craft**) owns persistent memory, world-scale ecological decisions, long-horizon movement, and settlement relationships.*

This boundary prevents duplicating macro-simulation logic inside **Aetherkin** that belongs in **Society Sim**, while ensuring Aetherkin remains 100% playable standalone when Kin & Craft is not installed.

---

## 1. Strict Ownership Split

| Concern / Behavior | **Aetherkin** (Game Thread — Body & Reflexes) | **Society Sim / Kin & Craft** (Simulation — Mind & World Memory) |
|---|---|---|
| **Locomotion, Physics & Animation** | `AetherProceduralRig` (5-layer springs, banking, slope pitch), `EntityBehaviorAetherFlight`, rider controls, local obstacle avoidance | Never runs per-tick movement or animation |
| **Growth & Morphology** | `EntityBehaviorAetherGrowth` (`aetherScale`, `aetherElderTier`) & `AetherElderMorphology` (`OnTesselation` extra segments/legs/crowns) | Reads `scale`, `sizeTier`, `elderTier` as world facts for chronicles, fear/awe, and Crown bounties |
| **Immediate Tactical Combat AI** | Short-range `taskai` / flight reflexes: retaliate when hit (`meleeattack`/`seekentity`), flee when startled (`fleeentity`), Fang & Forge topple/aerial-grounding response (`fangforgeGroundedUntil`) | Never runs millisecond combat swings or hit-zone physics; receives post-hunt outcomes (`fangforge:crown-carve`, `fangforge:crown-record`, `fangforge:crown-capture`) |
| **Player Direct Stewardship** | Diet hand-feeding, Resonance Prism bonding, Stage I → II Ascension, Follow/Stay, daily ethical sheds | Records bonded companions (`generation = 2`) as trusted village-safe animals |
| **Physiological Needs Telemetry** | Tracks local `satiety`, `energy`, circadian clock & publishes snapshots to `ObjectCache["aetherkin.society.actors"]` | Uses actor state + world conditions to decide long-term priorities |
| **Macro World Ecology & Long-Horizon Movement** | **DO NOT BUILD HERE** (only keep simple stateless local territory roam / peak coil when standalone!) | **OWNS:** Multi-season migration routes, regional herd/pack territory shifts, food-scarcity relocations, ecological equilibrium across unloaded/distant regions |
| **Settlement Coexistence, Rumors & Economy** | Executes short-lived spatial intent directives (`coil_peak`, `visit_village_hearth`, `forage`, `patrol_perimeter`, `avoid_village`, `migrate_toward`) | **OWNS:** Village memory, witness conversations, Crown Elder location rumors, Prism Wright / Hunter Guild commissions & bounty turn-ins |

---

## 2. Clean Data & Directive Interface (Zero Hard DLL Coupling)

- **Aetherkin → Society Sim (Facts Only):**
  - `ObjectCache["aetherkin.society.actors"]`: `Dictionary<long, ITreeAttribute>` (`entityId`, `species`, `scale`, `elderTier`, `sizeTier`, `diet`, `satiety`, `energy`, `trust`, `bonded`, `owner`, `activity`, `x/y/z`).
  - `ObjectCache["aetherkin.society.demand"]`: `Dictionary<string, int>` regional Prism Wright crafting demand.
  - Event `aetherkin:village-sighting`: throttled sighting facts near settlements.
- **Society Sim → Aetherkin (High-Level Spatial Intents):**
  - Event `aetherkin:society-directive` or `ObjectCache["aetherkin.society.directives"]`: `{ entityId, directive, x, y, z, durationHours }`.
  - Supported directives executed physically by Aetherkin: `coil_peak`, `visit_village_hearth`, `forage`, `patrol_perimeter`, `avoid_village`, `migrate_toward`, `roost`.

### How the two find each other

- **Presence:** Kin & Craft writes `ObjectCache["villagers.off"]` before any mod starts, even when nothing is switched off. If the note exists, Kin & Craft is there, whatever its mod ID. A Kin & Craft from before 2026-12-26 leaves no note and counts as absent.
- **Version of this interface:** `ObjectCache["aetherkin.society.contract"]`, an `int`, written by Kin & Craft at the same moment. Without it the version is 1. Below `AetherSocietyBridge.NeededContract` Aetherkin asks for a newer Kin & Craft in the log and stays on its own. Kin & Craft does not write the number yet, and Aetherkin needs no more than 1.
- **Silence:** when creatures without a directive get none for about 6 minutes while somebody plays, the log says so, once for each silence, and the creatures live on their own.
- **Residents** are known by their entity class, which ends in `.Resident`.

## 3. Standalone Guarantee

When Kin & Craft with its Society Sim is **not** installed, Aetherkin uses minimal stateless local heuristics (short-range local wandering, wild grazing, and local 64-block mountain-peak coiling for Elders) with zero background macro simulation threads.
