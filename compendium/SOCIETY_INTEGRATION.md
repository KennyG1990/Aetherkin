---
id: society-integration
title: Kin & Craft and Society Sim Integration
category: integration
version: 1.0
---

# Kin & Craft + Society Sim Integration

> *Aetherkin runs completely standalone — and automatically plugs into **Kin & Craft** and its **Society Sim** economy whenever both mods are installed.*

## 1. Zero-Dependency Plug-In Architecture

You never need to install **Kin & Craft** to play **Aetherkin**, and uninstalling or switching off Aetherkin never breaks a Kin & Craft village:

1. **First-Party Linked Mod Recognition:** Aetherkin registers `"Moshine"` in `modinfo.json` and ships `assets/aetherkin/config/villagerlink.json`. Whenever both mods are enabled, **Kin & Craft** automatically lists **Aetherkin** on its **Linked Mods** page with an admin on/off toggle.
2. **Respects the Village Switch (`villagers.off`):** At server startup (`ExecuteOrder = 0.5`), `AetherkinSystem.Rests(api)` checks `api.ObjectCache["villagers.off"]` — matching `RopeWerks` and `Horizons & Hulls`. If a server admin switches Aetherkin off for a world, Aetherkin rests cleanly without interfering.
3. **Zero Hard DLL Coupling:** `src/AetherSocietyBridge.cs` recognises Kin & Craft by the note it leaves when it starts, whatever its version, with zero compile-time dependency on `Villagers.dll`.

---

## 2. The Prism Wright Villager Profession (`prismwright`)

When **Kin & Craft** is active, `assets/aetherkin/config/villagertrades/prismwright.json` registers a brand-new Society Sim villager profession — the **Prism Wright** (*skill: `"glass"`, doing: `"tuning resonance prisms"`*):

| Crafted Output | Mod ID | Village Stock Target (`keep`) | Gameplay Role |
|---|---|---|---|
| **Copper Resonance Prism** | `aetherkin:resonanceprism-copper` | `4` | Entry-tier quartz-and-copper Prism for Stage I juveniles |
| **Brass Resonance Prism** | `aetherkin:resonanceprism-brass` | `2` | Fine brass-and-quartz Prism for adult companions & sky mounts |
| **Temporal Brass Collar** | `aetherkin:temporalcollar` | `2` | Stage I → Stage II Ascension catalyst (*Glimmerkit → Chronofox*) |
| **Tideglass Sky-Harness** | `aetherkin:skyharness` | `1` | Waterproof oiled-leather harness for sky-faring mounts |

Because all four grid recipes (`assets/aetherkin/recipes/grid/aethergear.json`) use standard Vintage Story materials (`clearquartz`, `ingot-copper`, `ingot-brass`, `leather-normal-*`, `flaxtwine`, `fat`, `beeswax`, `hammer`, `knife`), Kin & Craft's `TradeShelf` automatically teaches villages the full crafting chain:
- Villagers can arrive as **Prism Wrights**, take work orders for Resonance Prisms & Ascension gear, stock village chests, and trade them with players.
- Completed Prism Wright orders enter each villager's permanent **Society Sim witnessed work history** — meaning villagers remember and talk about tuning Resonance Prisms and stitching Sky-Harnesses in conversation.

---

## 3. Two-Way Ecological Behavior Bus & Settlement Awareness

When both mods run together, `AetherSocietyBridge` (`src/AetherSocietyBridge.cs`) runs a full **two-way Society Sim ecological behavior director** (`4000 ms` interval):

### Outbound: Live Creature State & Economy Demand
- **Actor Registry (`ObjectCache["aetherkin.society.actors"]`):** Publishes a `Dictionary<long, ITreeAttribute>` for every loaded Aetherkin with live `species`, `scale`, `sizeTier`, `lengthBlocks`, `indeterminate`, `juvenile`, `diet`, `satiety`, `energy`, `trust`, `bonded`, `owner`, `activity`, and coordinates.
- **Prism Wright Demand (`ObjectCache["aetherkin.society.demand"]`):** Tracks real regional demand for `resonanceprism-copper`, `resonanceprism-brass`, `temporalcollar`, and `skyharness` based on the actual wild juveniles, adults, and sky-mounts currently living around settlements.
- **Village Sighting Bus (`aetherkin:village-sighting` + `ObjectCache["aetherkin.society.snapshot"]`):** Publishes throttled sightings (including size tier, diet, activity, distance, and witnessing villager) whenever Aetherkin roam within `56` blocks of living Kin & Craft residents.

### Inbound & Autonomous: Logical Simulation-Driven Creature Behaviors
- **External Directive Receiver:** External Society Sim modules can steer any Aetherkin creature cleanly by firing event `aetherkin:society-directive` or queuing `ITreeAttribute` commands in `ObjectCache["aetherkin.society.directives"]` (`entityId`, `directive`, `x`, `y`, `z`, `durationHours`).
- **Logical Village-Coupled Directives (`EntityBehaviorAetherEcology` + `EntityBehaviorAetherFlight`):**
  - **`coil_peak`:** Colossal dragons ([Sovereign Wyrm](fauna/sovereign-wyrm.md) and Elder [Aurelungs](fauna/aurelung.md) ≥ `2.2×`) claim the tallest mountain peak outside town and coil around the summit rather than crowding rooftops.
  - **`visit_village_hearth`:** Friendly or bonded land companions walk to the village hearth at dusk and dawn and sit down beside it.
  - **`forage`:** An animal on land walks to the nearest thing it eats around the place it is sent to, lowers its head and eats until it is full. Then it stays about for a while, and the simulation decides anew. It grows by what it eats: only hunger that is stilled counts. Flyers feed on the wing.
  - **`roost`:** An animal on land lies down and rests until the order is over. When the next order is to rest as well, it stays down.
  - **`patrol_perimeter` / `avoid_village`:** Wild sky-mounts (`Aurelung`, `Prism Wyvern`, `Galewing Manta`, `Lumenmoth`) circle settlement ridges well above roofs (`+10` to `+20` blocks clearance scaled to wingspan/body size).
- **What comes first:** Danger, a fight and getting out of the water come before everything else. Then the owner: a bonded companion that follows somebody stays with them while they are near. Then the simulation, and without it the creature's own needs. A companion left behind keeps close to the place where it was told to stay, where its rider left it or where it was last at its owner's side: about ten blocks on land, a few dozen in the air. While somebody rides it, no order counts.

---

## 4. Planned Phase 3 Society Sim Expansions

- **Village Menagerie & Breeder Synergy:** Allow Kin & Craft `breeder` villagers to tend gentle Stage I companions (`Glimmerkit`, `Pebble Shell`, `Kelp Pup`) near village herb gardens.
- **Flora Trade Orders:** Add `Aetherbloom`, `Tideglass Kelp`, `Canopy Glowmoss`, `Cinderwort`, and `Cloudspire Reed` to village gardener and apothecary trade loops once Phase 2 live flora blocks land.
- **Chronicle Rumors:** Feed rare apex sightings (`Sovereign Wyrm`, `Aurelung`, `Prism Wyvern`, `Kiln Drake`) directly into Kin & Craft's village gossip and traveler rumors so villagers can point players toward the exact mountain a Sovereign Wyrm has coiled around!
