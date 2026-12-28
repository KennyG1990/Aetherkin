---
id: aetherkin:rimeowlet
common_name: Rime Owlet
binomial: Glaucidium nivale
family: Glacial Strigidae
stage: Stage I (Tundra Fledgling)
affinity: Zephyr / Glacial-Quartz
habitat_tier: Sky
tameable: true
rideable: false
status: Live Prototype
---

# Rime Owlet (*Glaucidium nivale*)

> *A plump drift of living snow gliding silent over frosted scree, its quartz-tipped pinions twinkling like ice-crystals against alpine twilight.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:rimeowlet` |
| **Scientific Name** | *Glaucidium nivale* |
| **Family & Stage** | Glacial Strigidae — Stage I (Tundra Fledgling) |
| **Resonance Affinity** | Zephyr / Glacial-Quartz |
| **Role** | Alpine Scouting Fledgling & Stage I Sky-Mount Starter |
| **Size & Weight Range** | Starts at `~0.73–0.99` blocks (`0.86×–1.16×`, `8–19 kg`) and matures up to `~1.05` blocks (`1.24×`, `23 kg`) · Compact Juvenile Stage (`indeterminate: false`) |
| **Vitality** | `16` HP · Fall Damage Multiplier `0.0` |
| **Procedural Rig** | `AetherRigProfile.RimeOwlet()` — crisp fluttering wing-roll banking, alert owl-head gaze tracking, tufted ear-flick springs, and fanned tail stabilizer |
| **Spawn Climate** | `-38°C` to `8°C` · Rain `0.15–1.0` (Alpine Tundra, Snowy Peaks & Boreal Highlands) |
| **Natural Density** | Worldgen `0.036` tries/chunk · Group `1.2 ± 1` · Runtime max `5` (chance `0.0035`) |
| **Activity Peak** | Crepuscular (most active at alpine dawn and dusk) |
| **Diet** | Raw poultry, game meat, and tundra berries (`meat`, `poultry`, `redmeat`, `berry`, `fruit`) |
| **Taming Requirement** | Hand-feed preferred diet to `40` Trust, then attune with a **Copper or Brass Resonance Prism** |
| **Ascension Line** | **Rime Owlet** (Stage I) → [Glacier Strigid](glacier-strigid.md) (Stage II — via **Tideglass Sky-Harness**) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with full `AetherProceduralRig` + Fang & Forge support) |

---

## 1. Overview & Field Identification

The **Rime Owlet** is a compact, downy snow-white tundra fledgling that hovers effortlessly just above frozen ridges and boreal tree-lines.

- **Silhouette & Coloration:** Plump creamy-white chest down, pale glacial blue-gray dappled wing coverts, dark obsidian hooked beak and tiny talons, expressive oversized **glowing ice-cyan round owl eyes** (`"glow": 235`), frost-tipped feathered ear tufts (`"glow": 185`), and translucent **glacial-quartz primary wingtips and triple tail-fan tips** (`"glow": 185–205`).
- **Vocalizations & Ambient Tells:** Soft muffled wingbeats and faint crisp frost-motes drifting down from its fluttering pinions at dusk.
- **Lookalikes:** Unmistakable against snowy slopes — far rounder and brighter-eyed than a [Cloudling](cloudling.md), and lacking the broad horned griffin haunches and saddle stature of an adult [Glacier Strigid](glacier-strigid.md).

---

## 2. Lore & Ecological Origins

High above the timberline where freezing barometric fronts scour exposed quartz seams, **Glacial Strigidae** evolved specialized feather follicles that accumulate microscopic ice-clear silica needles along their wing and tail margins (see [World Lore](../WORLD_LORE.md)). Even as young fledglings, Rime Owlets carry dense double-layered down that insulates them comfortably down to `-38°C`.

In Vintage Story's boreal frontier, northern trappers treat sighting a pair of Rime Owlets riding evening drafts as a reliable weather sign: when the fledglings drop low into sheltered valleys near [Cloudspire Reed](../flora/cloudspire-reed.md) stands, a hard blizzard is less than a day behind.

---

## 3. Anatomy, Motion & Behavior

Built on a 28-cuboid native avian rig driven by `AetherProceduralRig` and `EntityBehaviorAetherFlight`:

- **Anatomical Adaptations:** Broad 2-segment hovering wings (`WingL/R_Inner`, `WingL/R_Tip`), feathered cold-weather ear tufts (`EarL`, `EarR`), oversized light-gathering nocturnal/crepuscular eyes, and a triple-blade frost-quartz tail fan (`Tail1`).
- **Wild Routine:** Cruises serenely `~2.6` blocks above snowdrifts and rocky outcrops (`wildGlideSpeed: 0.044`), banking smoothly through slow alpine circles while hunting small rodents and plucking frozen tundra berries.
- **Readable Body Language (Live Procedural Rig):**
  - **Owl-Swivel Gaze Lock:** Snaps its round facial disc toward approaching travelers within `12` blocks while its body glides steadily onward.
  - **Tuft & Wingtip Springs:** Feathered ear tufts flick backward when banking sharply into crosswinds; frosted wingtips flex with each buoyant stroke.
- **Temperament:** Curious and cautious around strangers, yet quick to warm up to travelers offering fresh poultry or highland berries.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/rimeowlet.json`:

- **Terrain & Cover:** Surface-anchored low-altitude sky spawner (`tryOnlySurface: true`, `habitat: "Air"`); spawns over open snowfields, alpine tundra, and cold grasslands (`game:air`, `game:snowlayer-*`, `game:tallgrass-*`, `game:flower-*`).
- **Climate Window:** Deep sub-zero tundra to cool boreal peaks (`-38°C` to `8°C`, rainfall `0.15–1.0`). Absent from temperate plains and warm deserts.
- **Social Structure:** Often hatches alongside a patrolling adult [Glacier Strigid](glacier-strigid.md) (`companions` pairing) or flutters solo/in sibling pairs (`TriesPerChunk: 0.036`, `groupSize: 1.2 ± 1`, runtime cap `5`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Opportunistic cold-weather omnivore favoring raw poultry, venison/red meat scraps, and frost-sweetened cranberries or alpine berries (`dietKeywords: ["meat", "poultry", "redmeat", "berry", "fruit"]`).
- **Symbiotic Flora:** Roosts near high-altitude [Cloudspire Reed](../flora/cloudspire-reed.md) clumps, which break bitter ridge winds and harbor insects and seed-eating prey.
- **Ecological Role:** Agile alpine predator keeping mountain hares and vermin in check while dispersing berry seeds across rocky moraines.

---

## 6. Taming & Resonance Bonding

- **Preparation:** Pack `2–3` cuts of raw poultry, bushmeat, or tundra berries and a crafted **Copper or Brass Resonance Prism** (a physical brass-and-quartz acoustic tuning instrument).
- **Approach & Trust Protocol:**
  1. Wait until the owlet glides low along a ridge or descends near snow cover at dawn or twilight.
  2. Approach calmly without weapons drawn and hand-feed preferred meat or berries (`+22` Trust per feeding; `2` feedings reach the `40` Trust threshold).
  3. Hold your **Resonance Prism** and interact to establish a lasting bond (`generation = 2`).
- **What Breaks Trust:** Shooting arrows near its roost, striking nearby adult Strigids, or letting it starve during long expeditions.
- **Bond Confirmation:** A crisp cyan chime rings out as frost-motes swirl around the owlet; sneak + right-click toggles Follow/Stay behavior.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing:** Bonded adult [Glacier Strigids](glacier-strigid.md) nest on sheltered alpine ledges lined with soft down and dry reeds; clutches hatch into hardy Rime Owlets ready to glide within days.
- **Juvenile Rearing:** Regular feeding accelerates growth up to `1.24×` maturity and keeps satiety high during harsh winter months.
- **Ascension Protocol (Live In-Game):**
  - Once your **Rime Owlet** is **bonded**, interact with it while holding a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`, consumed on Ascension; a Brass Resonance Prism bonds the owlet first without bypassing its catalyst).
  - The owlet matures directly into a full-grown, rideable bonded [Glacier Strigid](glacier-strigid.md) carrying your ownership and full trust!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility:** Too small to ride (`rideable: false`), but a bonded Rime Owlet faithfully circles overhead as an alert cold-weather trail companion whose bright ice-blue eyes remain visible even through swirling snowstorms.
- **Homestead & Crafting Utility:** Once bonded and well-fed (`satiety ≥ 40%`), empty-hand interaction once per day harvests ethical molted materials (`perkKind: "wind_gift"`).
- **Combat Profile:** Fragile juvenile (`16` HP, zero fall damage) meant for companionship and Ascension rather than frontline fighting.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Whiteout Down Morph* (below `-25°C` glaciers): nearly pure alabaster feathers with faint pale-azure crystal tips.
  - *Boreal Slate Morph* (pine timberlines): darker charcoal-blue barred coverts over bright cyan eyes.
- **Seasonal Adaptation:** Down thickens noticeably during deep winter months, keeping its silhouette visibly rounder in blizzards.
- **Non-Lethal Forage & Fang & Forge Drops:** Bonded grooming yields ethical molts without harm; when Fang & Forge is enabled, wild juveniles yield only common down-plumes (`aetherkin:strigid-plume`) and small talons (`aetherkin:strigid-talon`) — never rare glands or trophy crowns, encouraging hunters to track full-grown adults instead.

---

## 10. Field Notes & Cross-References

> *"If a Rime Owlet circles your campfire at dusk and drops a frosty feather beside your boots, offer it a strip of hare meat. Before winter breaks, you'll have the steadiest pair of wings in the northern peaks."* — Field Journal of Alpine Trapper M. Lindqvist

- **Evolution Line:** **Stage I Rime Owlet** → [Stage II Glacier Strigid](glacier-strigid.md)
- **Symbiotic Flora:** [Cloudspire Reed](../flora/cloudspire-reed.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
