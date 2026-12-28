---
id: aetherkin:chronofox
common_name: Chronofox
binomial: Vulpes temporalis
family: Temporal Vulpinidae
stage: Stage II (Adult)
affinity: Temporal / Quartz
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Chronofox (*Vulpes temporalis*)

> *Two cyan flame-tails drifting through birch mist — where a Chronofox pauses to listen, the air itself seems to steady.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:chronofox` |
| **Scientific Name** | *Vulpes temporalis* |
| **Family & Stage** | Temporal Vulpinidae — Stage II (Adult) |
| **Resonance Affinity** | Temporal / Quartz |
| **Role** | Tracking Companion, Rift-Calm Partner & Twilight Scout |
| **Size & Weight Range** | Ranges from `~1.3–1.8` blocks at spawn (`0.88×–1.18×`, `9–18 kg`), maturing up to `~2.0` blocks (`1.32×`, `24 kg`) |
| **Vitality** | `18` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.Chronofox()` — twin 4-link spring tails, terrain-slope pitch, gaze anticipation, ear micro-flicks, collar medallion sway, `PlantStop` & `StandUp` bridges |
| **Spawn Climate** | `-25°C` to `34°C` · Rain `0.05–1.0` |
| **Natural Density** | Worldgen `0.045` tries/chunk · Group `1.5 ± 1` · Runtime max `6` (chance `0.004`) · Often spawns with [`aetherkin:glimmerkit`](glimmerkit.md) |
| **Activity Peak** | Crepuscular (dusk, dawn & moonlit clearings; prefers open light level ~18) |
| **Diet** | Omnivorous — fresh meats (`meat`, weight `1.0`), sweet berries/fruits (`fruit`, weight `0.8`), and [Aetherbloom](../flora/aetherbloom.md) nectar |
| **Taming Requirement** | *(Planned full-mod loop)* [Aetherbloom](../flora/aetherbloom.md) Nectar + Brass Temporal Resonance Prism *(currently pettable in prototype)* |
| **Ascension Line** | [Glimmerkit](glimmerkit.md) (Stage I) → **Chronofox** (Stage II) → *(Planned Stage III)* Astral Kitsune |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22` with full 5-layer `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Chronofox** is a slender, warm russet-chestnut woodland fox unmistakable at any hour by its **twin backward-sweeping tails**, whose cream-plumed tips kindle into soft bioluminescent cyan-turquoise flames.

- **Silhouette & Coloration:** Warm russet-amber pelt with crisp ivory cheek ruffs and dark chestnut-brown ear tips and leg stockings, dark-rimmed cyan spirit eyes (`"glow": 220`), and — in bonded or quartz-attuned adults — an antique **brass-and-cyan-quartz temporal collar** resting over the chest.
- **Vocalizations & Ambient Tells:** Emits a bright, slightly higher-pitched fox yip (`pitch 1.15 ± 0.15`) and sheds delicate rising **cyan temporal motes** behind its haunches as it pads across clearings.
- **Lookalikes:** Smaller, single-tailed kits trotting nearby are juvenile [Glimmerkits](glimmerkit.md). Vanilla red and arctic foxes lack twin tails, emissive eyes, and hovering temporal motes.

---

## 2. Lore & Ecological Origins

*Vulpes temporalis* evolved along the margins of **quartz-bearing granite and chalk clearings** where low-intensity Latent Temporal Resonance seeps cleanly into woodland soil (see [World Lore](../WORLD_LORE.md)). Over generations, wild foxes that denned in shallow quartz hollows and grazed on twilight [Aetherbloom](../flora/aetherbloom.md) petals developed bifurcated tail follicles capable of shedding excess temporal static as harmless cyan bioluminescence.

Seraph prospectors originally regarded Chronofoxes as good omens: a den of Chronofoxes almost always indicates a nearby clear-quartz seam — and a pocket of countryside where stray temporal rifts dissipate faster than usual. When a domesticated [Glimmerkit](glimmerkit.md) ascends into adulthood wearing a brass-and-quartz collar, the metal housing stabilizes that natural harmonic field into a steady beacon.

---

## 3. Anatomy, Motion & Behavior

Chronofoxes are alert, fluid quadrupeds whose posture telegraphs every shift in attention and momentum via `AetherProceduralRig`:

- **Anatomical Adaptations:** Dual 4-segment articulated tails (`TailL_*`, `TailR_*`) act as both aerodynamic counterweights during quick turns and bioluminescent lures/mood indicators.
- **Wild Routine:** Patrols temperate woodlands and clearings at a brisk trot (`wander` movespeed `0.008`), pauses periodically to sit and survey open terrain (`sit` idle cycles of `4–14s`), climbs quickly out of cold water (`getoutofwater`), and frequently escorts juvenile [Glimmerkits](glimmerkit.md).
- **Readable Body Language (Live Procedural Rig):**
  - **Gaze Anticipation:** Within `10` blocks inside its forward visual cone (`±82°`), neck and head smoothly turn to track an approaching player while the ears swivel toward the sound.
  - **Independent Ear Micro-Flicks:** Ears twitch asymmetrically every few seconds while listening, and flatten backward during hard sprints (`Run`) or sudden stops (`PlantStop`).
  - **Context-Aware Flow States:** Transitioning from `Sit` to `Walk` triggers a physical `StandUp` rise; braking abruptly from a sprint triggers a front-loaded `PlantStop` recoil while both twin tails and the chest medallion swing forward with inertia.
  - **Slope & Turn Alignment:** Spine curves into turns (head leads, abdomen trails) and pitches cleanly uphill and downhill along terrain slope.
- **Temperament:** Observant and cautious rather than hostile; unthreatened adults will watch a crouched traveler curiously before deciding whether to sit or trot away.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/chronofox.json`:

- **Terrain & Cover:** Surface-only (`tryOnlySurface: true`); spawns cleanly in open air, tall grass (`game:tallgrass-*`), snow layers (`game:snowlayer-*`), and wildflower clearings (`game:flower-*`).
- **Climate Window:** Cold-temperate to warm-temperate (`-25°C` to `34°C`) with light-to-heavy precipitation (`0.05–1.0` rain). Avoids bone-dry desert dunes.
- **Social Structure:** Appears solo or in small family groups (`avg 1.5 ± 1`) and explicitly pulls juvenile [Glimmerkits](glimmerkit.md) as worldgen and runtime companions (`companions: ["aetherkin:glimmerkit"]`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Opportunistic omnivore favoring fresh bushmeat/poultry (`meat`, weight `1.0`) and sweet woodland berries (`fruit`, weight `0.8`).
- **Symbiotic Flora:** Strongly tied to [Aetherbloom](../flora/aetherbloom.md). Chronofoxes lick twilight nectar from open Aetherbloom petals to recharge their tail luminescence and inadvertently spread sticky crystalline pollen on their muzzle and tail fur.
- **Ecological Role:** Controls small woodland vermin, disperses Aetherbloom seeds across quartz meadows, and dampens micro-fluctuations in ambient temporal instability around its den.

---

## 6. Taming & Resonance Bonding

> **Prototype Note:** In the current live prototype, wild Chronofoxes include Vintage Story's `pettable` behavior (`minGeneration: 0`) so players can interact with them immediately. The full Resonance Prism ritual below defines the target full-mod gameplay loop.

- **Preparation:** Bring fresh raw poultry or sweet berries, **2–4 [Aetherbloom](../flora/aetherbloom.md) Petals** (or Aetherbloom Nectar), and a **Brass Temporal Resonance Prism** infused with Aetherbloom oil.
- **Approach & Trust Protocol:**
  1. Approach **crouched** during dusk or dawn; stop at `6–8` blocks when the Chronofox's head turns to lock gaze with you.
  2. Watch the ears: **upright, gently flicking ears** signal curiosity; **pinned-back ears** mean you moved too quickly — pause until it relaxes or sits.
  3. Toss or hand-offer berries/meat first, then Aetherbloom nectar once the fox approaches within `3` blocks.
  4. When its twin tails sway evenly and cyan motes brighten, raise the attuned **Temporal Resonance Prism** to complete the bond.
- **What Breaks Trust:** Sprinting directly at the fox, drawing weapons nearby, attacking an accompanying [Glimmerkit](glimmerkit.md), or attempting attunement during an active temporal storm.
- **Bond Confirmation:** A soft harmonic chime sounds, the fox sits briefly before bounding upright, and Follow / Stay / Patrol whistles unlock.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing *(Designed)*:** Requires two bonded Chronofoxes (`Generation ≥ 1` or high trust) housed near a sheltered den bedded with dry grass and at least `2` planted [Aetherbloom](../flora/aetherbloom.md) stems. Feeding both partners Aetherbloom-glazed berries during Spring or Autumn triggers courtship.
- **Nesting & Gestation *(Designed)*:** Gestation lasts `12` in-game days in a warm, dry den (`0°C–28°C`); litters yield `1–2` [Glimmerkits](glimmerkit.md).
- **Juvenile Rearing:** See [Glimmerkit — Breeding, Rearing & Ascension](glimmerkit.md#7-breeding-rearing--ascension) for pup care and the Stage I → II **Temporal Collar** Ascension ritual that matures a Glimmerkit into a Chronofox.
- **Stage III Horizon *(Planned)*:** A deeply bonded Chronofox exposed to a full lunar eclipse with an **Olivine-Brass Astral Catalyst** is planned to ascend into the rare nine-mote *Astral Kitsune*.

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Scouting *(Designed)*:** Too small (`12 kg`) to ride, but an elite exploration partner. Its glowing tails softly illuminate twilight trails, and bonded Chronofoxes alert their owner with a distinct double-yip when approaching clear quartz deposits, ruins, or unstable temporal rifts.
- **Homestead & Rift-Calm Aura *(Designed)*:** While resting inside a homestead, a Chronofox gently slows ambient temporal stability drain in a small radius (`~8` blocks), making basements and cellars calmer during mild rift weather.
- **Combat Profile:** `18` HP agile skirmisher. Prefers evasive hit-and-run distraction rather than tanking heavy hits; automatically disengages and flees to safety below `30%` health if instructed to stay defensive.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Silver-Frost Morph* (rare in sub-zero winters below `-10°C`): pale snow-ivory fur with ice-cyan tail tips.
  - *Midnight-Quartz Morph* (rare near deep slate outcrops): charcoal-indigo coat with vivid turquoise spirit flames.
- **Seasonal Adaptation:** Grows a fuller winter ruff in snow seasons (`< 0°C`), making its cyan tail glow stand out sharply across snowfields.
- **Non-Lethal Forage & Sheds *(Designed)*:** Grooming a bonded Chronofox after a full twilight cycle occasionally yields **Shed Temporal Down** (used to line cold-weather gloves and insulate Prism pouches) without ever harming the fox.

---

## 10. Field Notes & Cross-References

> *"Never chase a Chronofox to make it trust you. Sit beside a quartz outcrop at sundown with crushed Aetherbloom on your palm, and wait for the twin blue lanterns to come inspect your boots."* — Field Journal of Archivist M. Voss

- **Evolution Line:** Stage I [Glimmerkit](glimmerkit.md) → **Stage II Chronofox**
- **Symbiotic Flora:** [Aetherbloom](../flora/aetherbloom.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
