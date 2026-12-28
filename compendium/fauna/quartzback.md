---
id: aetherkin:quartzback
common_name: Quartzback Pangolin
binomial: Manis amethystina
family: Cavern Manidae
stage: Stage II (Armored Cavern Mount & Guardian)
affinity: Temporal / Mineral-Quartz
habitat_tier: Cavern
tameable: true
rideable: true
status: Live Prototype
---

# Quartzback Pangolin (*Manis amethystina*)

> *Interlocking slate shingles veined in living amethyst, heavy iron-dark digging claws gripping bedrock as its crystal-spined mace-tail sweeps the dark.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:quartzback` |
| **Scientific Name** | *Manis amethystina* |
| **Family & Stage** | Cavern Manidae — Stage II (Armored Cavern Mount & Guardian) |
| **Resonance Affinity** | Temporal / Mineral-Quartz |
| **Role** | Rideable Heavy Armored Land Mount, Cavern Guardian & Retaliatory Bruiser |
| **Size & Weight Range** | Starts at `~2.44–3.48` blocks (`0.94×–1.34×`, `220–638 kg`) and **grows with age up to `~5.98` blocks** (`2.30×`, `3,225 kg`) · **Indeterminate Elder Growth** (`indeterminate: true`) |
| **Vitality** | `68` HP · Fall Damage Multiplier `0.5` |
| **Procedural Rig** | `AetherRigProfile.Quartzback()` — heavy terrain-slope pitch alignment, 3-link crystal mace-tail spring chain, low armored head-gaze lock, `PlantStop` & `StandUp` weight bridges |
| **Spawn Climate** | `-10°C` to `28°C` · Rain `0.0–0.90` (Limestone Karst, Slate Ridges & Cavern Mouths) |
| **Natural Density** | Worldgen `0.032` tries/chunk · Solitary (`groupSize 1`, companions: `geodekit`) · Runtime max `4` (chance `0.003`) |
| **Activity Peak** | Nocturnal (patrols rocky hollows and cavern ledges after sundown; hunkers down to rest by day) |
| **Diet** | Clear quartz, cave mushrooms, and root vegetables (`clearquartz`, `quartz`, `mushroom`, `vegetable`, `turnip`, `carrot`, `stone`) |
| **Taming Requirement** | Hand-feed to `80` Trust + **Brass Resonance Prism** (wild Quartzbacks are strictly unrideable until bonded!), or ascend a bonded [Geode Kit](geode-kit.md) |
| **Ascension Line** | [Geode Kit](geode-kit.md) (Stage I) → **Quartzback Pangolin** (Stage II / Indeterminate Elder) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with retaliatory `meleeattack`/`seekentity` AI, land riding, `AetherProceduralRig` & Fang & Forge pack) |

---

## 1. Overview & Field Identification

The **Quartzback Pangolin** is the heaviest armored terrestrial mount in Aetherkin — a low-slung subterranean juggernaut plated in overlapping dark slate shingles and glowing geode spines.

- **Silhouette & Coloration:** Massive domed charcoal-slate carapace patterned with overlapping shingle scales, jagged **glowing amethyst and glacial-cyan quartz geode clusters** erupting across its neck, shoulders, flanks, and tail (`"glow": 210–230`), continuous scale-armored pillar legs armed with **three-pronged curved dark-iron excavator fore-claws**, a rustic iron-buckled brown leather saddle, tapering slate pangolin snout with glowing cyan-violet eyes (`"glow": 235`), and a heavy **3-segment crystal-spined mace-tail**.
- **Vocalizations & Ambient Tells:** Deep grinding stone-like rumbles when provoked; sheds subtle amethyst and pale-cyan mineral dust motes around its crystalline carapace ridge.
- **Lookalikes:** Unmistakable beside a [Kiln Drake](kiln-drake.md) or [Mossback](mossback.md) — completely cool amethyst/cyan crystal-plated rather than orange molten basalt or green woodland moss, with a massive sweeping armored tail and low-arched pangolin head.

---

## 2. Lore & Ecological Origins

Deep inside Vintage Story's karst cave systems and slate escarpments, adult **Cavern Manidae** spend decades digesting quartz gravel and mineral-heavy groundwater, steadily extruding thick silica-reinforced dermal shingles and resonant crystalline dorsal ridges (see [World Lore](../WORLD_LORE.md)). When cornered by subterranean drifters or surface predators, a Quartzback braces its curved excavator claws into stone and delivers crushing crystalline tail shockwaves capable of shattering rusted clockwork armor.

Miners and cavern hunters prize Quartzbacks both as steadfast underground pack mounts and as the source of **Quartzback Bastion** Tier 4 shingle-plate armor and heavy **Quartzback Cleaver-Falxes** honed with natural quartz-edge fracture planes.

---

## 3. Anatomy, Motion & Behavior

Built on a 46-cuboid heavy armored quadruped rig driven by `AetherProceduralRig`:

- **Anatomical Adaptations:** Arched overlapping slate carapace (`CarapaceArch`), saddle mount (`Rider` AP), heavy 3-pronged excavating fore-claws (`LegFL/FR_ClawIn/Mid/Out`), low-slung shock-absorbing legs (`fallDamageMultiplier: 0.5`), and a formidable 3-link mace-tail (`Tail1` → `Tail2` → `Tail3` → `TailMaceTip`).
- **Wild Routine & Retaliatory Tactical Combat AI:**
  - Peaceful while unprovoked — lumbers steadily across rocky ridges (`wander` speed `0.006`) and curls into heavy armored resting crouches (`sit` durations `5.5–16s`).
  - **Retaliatory Defender (`aggressiveondamage`):** If struck by a player, wolf, bear, or drifter, `emotionstates` triggers a `28`-second aggressive defense state, activating **`seekentity`** (`movespeed: 0.036`, `seekingRange: 18`) and heavy **`meleeattack`** (`damage: 9`, `damageTier: 2`, dedicated sweeping `attack` tail-slam animation)!
- **Readable Body Language (Live Procedural Rig):**
  - **Heavy Terrain-Slope Alignment:** Pitches smoothly across craggy hills and mine ramps (`SampleHalfLength: 0.86`).
  - **3-Link Mace-Tail Momentum:** Heavy articulated tail swings with tangible inertial lag through turns and sudden `PlantStop` halts.
- **Temperament:** Stoic, calm when respected, and punishingly dangerous if recklessly provoked.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/quartzback.json`:

- **Terrain & Cover:** Surface rocky plateaus, karst outcrops, and cave entrances (`tryOnlySurface: true`, `insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:flower-*`, `game:snowlayer-*`).
- **Climate Window:** Cool to mild temperate terrain (`-10°C` to `28°C`, rainfall `0.0–0.90`).
- **Social Structure:** Solitary territorial guardians (`TriesPerChunk: 0.032`, `groupSize: 1`, runtime cap `4`) frequently accompanied by a Stage I [Geode Kit](geode-kit.md) companion.

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Mineral-supplemented forager (`clearquartz`, `quartz`, `mushroom`, `vegetable`, `turnip`, `carrot`, `stone`), crushing quartz nodules in its dense **Mineral Geode-Sac** to reinforce new armor plates.
- **Symbiotic Flora:** Grazes around quartz-rooted [Aetherbloom](../flora/aetherbloom.md) glades at night.
- **Ecological Role:** Heavy nocturnal megafauna that clears aggressive wolves and wandering drifters away from rocky hillsides while shielding its young.

---

## 6. Taming & Resonance Bonding

Wild Quartzbacks spawn **untamed** (`rideable` runs strictly AFTER `aetherecology` with no wild `tamed` flag), requiring patient trust-building before mounting:

- **Preparation:** Pack `4` clear quartz shards, mushrooms, or root vegetables and a crafted **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`).
- **Approach & Trust Protocol:**
  1. Approach calmly with hands clear of weapons — never strike a wild Quartzback unless you intend to fight its `aggressiveondamage` counter-charge!
  2. Hand-feed clear quartz, mushrooms, or turnips/carrots (`+22` Trust per feeding) until Trust hits `80/100`.
  3. Hold your **Brass Resonance Prism** and interact to lock the bond (`tamed = true`, `generation = 2`).
- **What Breaks Trust:** Striking the Quartzback (immediately triggers `28`s retaliatory melee charge) or harming its Geode Kit.
- **Bond Confirmation:** Violet-cyan crystal motes rise in a harmonic ring; you may now climb into its armored saddle or sneak + right-click to toggle Follow/Stay.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing:** Bonded Quartzback pairs dig sheltered gravel burrows to rear Stage I [Geode Kits](geode-kit.md).
- **Direct Ascension Alternative:** Bonding a wild [Geode Kit](geode-kit.md) (`40` Trust) and fitting a crafted **Temporal Collar** (`aetherkin:temporalcollar`) ascends it straight into a loyal bonded Quartzback without risking a wild adult's retaliatory fury.
- **Indeterminate Elder Growth:** Continues growing throughout its lifespan (`+0.24/year`, `+0.022/feeding`) up to `2.30×` colossal scale (`~5.98` blocks), producing awe-inspiring **Silver Crown** (`≥ 1.60×`) and **Gold Crown** (`≥ 2.00×`) cavern elders.

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility (Bonded Heavy Armored Mount):**
  - Sure-footed land mount with smooth `walkback` / `idle` / `walk` / `sprint` gaits (`stepHeight: 1.2501`, `fallDamageMultiplier: 0.5`), ideal for hauling travelers across broken rocky highlands and caverns.
  - Emissive amethyst/cyan dorsal spines cast clear visual silhouette markers in dark shafts.
- **Physical Forged Gear (Fang & Forge + Standalone — Zero Player Magic):**
  - **Quartzback Bastion Armor** (`aetherkin:armor-{head,body,legs}-quartzback`): Heavy **Protection Tier 4** (`0.92` relative protection, `1.8` flat damage reduction, `1550` durability) slate-shingle plate armor. With Fang & Forge: 2pc *Cavern Bulwark* (`+12%` melee impact, `+12%` mining speed), 3pc *Geode Juggernaut* (`+20%` melee impact, `+25%` mining speed, `+4%` walk speed).
  - **Quartzback Cleaver-Falx** (`aetherkin:falx-quartzback`): Heavy physical crystal-edged falx forged from excavator claws and heart-geode shards (`5.5` base attack, Tier 4–6 Rank I–IV in Fang & Forge, `+30%` damage vs drifters, shivers, bowtorns & locusts).
  - **Quartzback Resonant Geode-Block** (`aetherkin:wave3trophy-quartzgeode`): carved slate-and-amethyst cavern trophy lantern block (`lightHsv: [48, 5, 16]`) built for lighting mine galleries and guild halls.
- **Combat Profile & Hunting Weaknesses (Fang & Forge):** `68` HP armored juggernaut dealing `9` Tier-2 melee damage on retaliation. Breakable zones: `carapace` (guaranteed *Quartzback Heart-Geode*), `tail` (extra shingle-plates & geode-sacs), `limbs` (*Excavator Ridge-Claws*), `head`. Weak to `blunt` and `pierce` weapons.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Deep-Granite Amethyst Morph* (deep granite regions): rich violet spires over dark speckled granite scales.
  - *Salt-Quartz Cavern Morph* (halite/chalk shelves): translucent ice-white crystal ridges over pale silver-gray shingles.
- **Non-Lethal Forage & Trophy Carves:** Bonded Quartzbacks shed daily mineral crystal shards (`quartz_shed`) via empty-hand interaction when fed. When hunted under Fang & Forge, all 4 materials — *Quartzback Shingle-Plate* (`qback-plate`), *Excavator Ridge-Claw* (`qback-claw`), *Mineral Geode-Sac* (`qback-geodesac`), and Crown-stamped *Quartzback Heart-Geode* (`qback-prismcore`) — craft directly into Bastion armor, the Cleaver-Falx, and Geode-Blocks with zero wasted items.

---

## 10. Field Notes & Cross-References

> *"A drifter swarm ambushed our shaft at depth sixty. Old Shingle didn't budge an inch — dropped her shoulders, swung that crystal tail like a sledgehammer, and cleared the gallery before my torch even guttered. Best mining partner a seraph could ask for."* — Deep-Delver K. Bergstrom

- **Evolution Line:** [Stage I Geode Kit](geode-kit.md) → **Stage II Quartzback Pangolin**
- **Symbiotic Flora:** [Aetherbloom](../flora/aetherbloom.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
