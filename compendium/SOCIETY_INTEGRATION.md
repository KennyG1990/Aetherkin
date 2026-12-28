---
id: society-integration
title: Kin & Craft and Society Sim Integration
category: integration
version: 1.0
---

# Kin & Craft + Society Sim Integration

> *Aetherkin runs completely standalone — and automatically plugs into **Kin & Craft (`villagersample`)** and its **Society Sim** economy whenever both mods are installed.*

## 1. Zero-Dependency Plug-In Architecture

You never need to install **Kin & Craft** to play **Aetherkin**, and uninstalling or switching off Aetherkin never breaks a Kin & Craft village:

1. **First-Party Linked Mod Recognition:** Aetherkin registers `"Moshine"` in `modinfo.json` and ships `assets/aetherkin/config/villagerlink.json`. Whenever both mods are enabled, **Kin & Craft** automatically lists **Aetherkin** on its **Linked Mods** page with an admin on/off toggle.
2. **Respects the Village Switch (`villagers.off`):** At server startup (`ExecuteOrder = 0.5`), `AetherkinSystem.Rests(api)` checks `api.ObjectCache["villagers.off"]` — matching `RopeWerks` and `Horizons & Hulls`. If a server admin switches Aetherkin off for a world, Aetherkin rests cleanly without interfering.
3. **Zero Hard DLL Coupling:** `src/AetherSocietyBridge.cs` detects `api.ModLoader.IsModEnabled("villagersample")` at runtime with zero compile-time dependency on `Villagers.dll`.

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

## 3. Live Settlement Awareness & Sighting Event Bus

When both mods run together, `AetherSocietyBridge` activates a lightweight server monitor (`4000 ms` interval):

- **Safe Village Classification:** All 16 Aetherkin species carry clean Vintage Story entity tags (`animal`, `aetherkin`, `juvenile` / `habitat-*`) without `ferocious` or `rust-creature`, so Kin & Craft villagers never panic-flee from friendly Chronofoxes, Mossbacks, Glimmerkits, or Lumenmoths near town.
- **Courteous High-Altitude Sky Clearance:** Unmounted giant wild flyers (`Aurelung`, `Prism Wyvern`, `Galewing Manta`) gently lift above village rooftops (`+9.5` blocks above nearby residents) so they glide overhead dramatically without colliding with cottages.
- **Village Sighting Snapshot & Event Bus:** Whenever Aetherkin roam within `48` blocks of living residents, `AetherSocietyBridge` updates `api.ObjectCache["aetherkin.society.snapshot"]` and publishes throttled `aetherkin:village-sighting` events (containing `species`, `entityCode`, `juvenile`, `distance`, coordinates, `witnessName`, and calendar `hour`) ready for Society Sim witnesses, chronicles, and town boards.

---

## 4. Planned Phase 3 Society Sim Expansions

- **Village Menagerie & Breeder Synergy:** Allow Kin & Craft `breeder` villagers to tend gentle Stage I companions (`Glimmerkit`, `Pebble Shell`, `Kelp Pup`) near village herb gardens.
- **Flora Trade Orders:** Add `Aetherbloom`, `Tideglass Kelp`, `Canopy Glowmoss`, `Cinderwort`, and `Cloudspire Reed` to village gardener and apothecary trade loops once Phase 2 live flora blocks land.
- **Chronicle Rumors:** Feed rare apex sightings (`Aurelung`, `Prism Wyvern`, `Kiln Drake`) directly into Kin & Craft's village gossip and traveler rumors so villagers can tell players which valley holds a wild dragon!
