---
id: aetherkin:galewingmanta
common_name: Galewing Manta
binomial: Mobula aetheria
family: Zephyr Mobulidae
stage: Stage II (Adult Sky-Mount)
affinity: Zephyr / Barometric
habitat_tier: Sky
tameable: true
rideable: true
status: Live Prototype
---

# Galewing Manta (*Mobula aetheria*)

> *A silent crescent of deep twilight blue gliding over valley pines, its cyan wing-veins pulsing slowly beneath a swaying brass sky-lantern.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:galewingmanta` |
| **Scientific Name** | *Mobula aetheria* |
| **Family & Stage** | Zephyr Mobulidae — Stage II (Adult Sky-Mount) |
| **Resonance Affinity** | Zephyr / Barometric |
| **Role** | Long-Range Flying Mount, Aerial Cargo Raft & Night Navigator |
| **Size & Weight Range** | Ranges from `~2.9–4.1` blocks at spawn (`0.92×–1.32×`, `180–440 kg`), maturing up to `~5.4` blocks (`1.75×`, `890 kg`) |
| **Vitality** | `45` HP · Fall Damage Multiplier `0.0` (immune to fall damage) |
| **Procedural Rig** | `AetherRigProfile.GalewingManta()` — 3-segment dihedral wing flex (`Inner/Mid/Tip`), inward turn banking (up to `32°`), climb/dive pitch, `AirbrakeFlare` braking cup, twin tail streamers & pendulum `BrassLantern` |
| **Spawn Climate** | `-20°C` to `38°C` · Rain `0.0–1.0` |
| **Natural Density** | Worldgen `0.04` tries/chunk · Solitary (`groupSize 1`) · Runtime max `5` (chance `0.004`) |
| **Activity Peak** | All-Day & Starlit Nights (rides afternoon ridge thermals and coastal breezes) |
| **Diet** | Aerial plankton, drifting luminous spores, and buoyant [Tideglass Kelp](../flora/tideglass-kelp.md) fronds |
| **Taming Requirement** | *(Planned full-mod loop)* [Tideglass Kelp](../flora/tideglass-kelp.md) Lure Bundle + Tin-Bronze Zephyr Resonance Prism + Sky-Raft Saddle *(currently directly rideable in prototype)* |
| **Ascension Line** | *(Planned Stage I)* Drift Ray → **Galewing Manta** (Stage II) → *(Planned Stage III)* Tempest Sovereign |
| **Implementation Status** | **Live Prototype** (spawns naturally, glides autonomously, rideable with full 3D flight + 5-layer `AetherProceduralRig` verified in VS `1.22`) |

---

## 1. Overview & Field Identification

The **Galewing Manta** is a wide-winged, gentle airborne ray that swims effortlessly through open air as though the sky were a calm midnight sea.

- **Silhouette & Coloration:** Broad, deep twilight-navy dorsal disc patterned with luminous **cyan barometric veins** (`"glow": 225`) tracing three articulated wing segments on each side, paired with twin trailing tail ribbons. Domesticated and saddle-rigged mantas carry a weathered leather **sky-raft saddle**, twin side saddlebags, and a warm glowing **hanging brass lantern** suspended beneath the prow.
- **Vocalizations & Ambient Tells:** Glides peacefully while trailing drifting **bioluminescent starlight motes** off its wingtips, and voices the `zephyr-mobulidae` 6-mood acoustic family — deep whale-like barometric bellows (`random`), warm hollow wind-reed hums (`happy`), booming dive-gust warnings (`angry`), melancholic foghorn sighs (`sad`), sweeping resonant aerial courtship songs (`mating`), and echoing `contact` calls answered by distant [Drift Rays](drift-ray.md) and mantas.
- **Lookalikes:** Unmistakable against Vintage Story's skies; no vanilla bird or drifter approaches its graceful manta wingspan or steady hovering silhouette.

---

## 2. Lore & Ecological Origins

*Mobula aetheria* is living proof that true aerodynamic design thrives from sea cliff to mountain pass (see [World Lore — Atmospheric Flight Physics](../WORLD_LORE.md#5-atmospheric-flight-physics--why-wingless-dragons-can-fly)). Centuries ago, coastal rays grazing dense offshore beds of [Tideglass Kelp](../flora/tideglass-kelp.md) evolved lightweight hollow pectoral struts spanning a massive delta lifting-body wing (`AerodynamicWing`: $S = 62.0\text{ m}^2$, $AR = 5.4$, `170 kg` base dry mass). That **ultra-low wing loading** gives the Galewing Manta the lowest stall airspeed of any heavy mount (`v_stall ≈ 4.31 b/s` wild / `5.18 b/s` mounted; cruise `8.8 b/s`), letting it catch steady sea-cliff and mountain **orographic ridge updrafts** to soar effortlessly while bearing heavy riders, full plate armor, and loaded saddlebags with far less stamina drain than sleeker flyers. Under **Atlas Core** atmospheric laws, headwinds lift a Manta off a ridge almost on the spot, thinning high-altitude air and the top-of-world warm inversion (`y > MapSizeY - 56`) establish its smooth natural ceiling, and shredding its `wings` zone in **Fang & Forge** cuts effective wing area (`0.45 S`) so gravity pulls the wounded ray smoothly down to terrain. Frontier sky-cartographers prize them above faster drakes for long expeditions: their broad lifting-body backs carry freight smoothly without violent jolts, and a single hanging lantern fueled with Tideglass oil turns a manta into a flying lighthouse over uncharted fog.

---

## 3. Anatomy, Motion & Behavior

Built around an aerodynamic 3-segment wing architecture (`WingL/R_Inner` → `Mid` → `Tip`), every movement of a Galewing Manta responds physically to wind speed, turns, and elevation via `AetherProceduralRig`:

- **Anatomical Adaptations:** Three-joint elastic pectoral fins ripple in fluid waves during `hover` and sweep cleanly backward at cruising speed (`fly`); twin trailing tail streamers (`TailL_*`, `TailR_*`) act as yaw rudders.
- **Wild Routine:** Unmounted wild mantas maintain an effortless cruise clearance (`hoverClearance: 3.2` blocks above terrain height) while gliding nose-first along wide, serene sky-circles (`wildGlideSpeed: 0.045`, gentle vertical sine bob).
- **Readable Body Language (Live Procedural Rig):**
  - **Coordinated Turn Banking:** Turning smoothly rolls the entire body inward into the turn (up to `±32°`) while outer wingtips flex elastically under load.
  - **Climb, Dive & Wing Sweep:** Climbing pitches the prow upward and drops wingtips softly; diving pitches downward and sweeps wings sleekly aft.
  - **Aerodynamic `AirbrakeFlare`:** Decelerating abruptly from `Fly` to `Hover` triggers a dramatic `0.55s` **Airbrake Flare** — pitching the body nose-up, cupping all three wing segments forward against the air, and swinging the hanging brass lantern forward from momentum!
  - **Pendulum Brass Lantern:** The prow lantern (`BrassLantern`) operates on a low-damping pendulum spring, trailing backward with airspeed and swaying smoothly through banked turns.
- **Temperament:** Serene, unhurried, and non-aggressive. Wild mantas ignore grounded travelers unless lured downward with [Tideglass Kelp](../flora/tideglass-kelp.md) or startled by arrows.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/galewingmanta.json`:

- **Terrain & Cover:** `habitat: "Air"` (`tryOnlySurface: true`); spawns cleanly over open air, valleys, tall-grass plains, wildflowers, snowfields, and coastal waters (`insideBlockCodes` includes `game:air` and `game:water-*`).
- **Climate Window:** Wide cold-coastal to warm-valley range (`-20°C` to `38°C`, rainfall `0.0–1.0`), most dramatic along open ridges, mesas, and sea cliffs where unobstructed thermals let them circle visibly overhead.
- **Social Structure:** Solitary drifters (`groupSize: 1`, `TriesPerChunk: 0.04`, runtime cap `5`), preserving a sense of wonder each time one glides into view.

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Skims moisture-laden updrafts and coastal spray for microscopic aero-plankton and floating spores, descending periodically over ocean shelves to graze buoyant [Tideglass Kelp](../flora/tideglass-kelp.md) bladders.
- **Symbiotic Flora:** Deeply dependent on [Tideglass Kelp](../flora/tideglass-kelp.md) — nutrient-rich kelp lipids keep the manta's broad pectoral lifting membranes supple and wind-tight, while refined kelp oil fuels its rider's hanging brass sky-lantern and waterproofs the leather sky-raft harness.
- **Ecological Role:** High-altitude spore disperser and living barometric barometer (wild mantas glide lower just before storm fronts arrive).

---

## 6. Taming & Resonance Bonding

> **Live Bonding Requirement:** Wild Galewing Mantas spawn **untamed** and refuse wild riders — earn Trust with their preferred diet and attune a **Brass Resonance Prism** before mounting (`WASD`, `Space` ascend, `Ctrl` descend, `Shift` dismount, `Sprint`), or ascend a bonded [Drift Ray](drift-ray.md).

- **Preparation:** Harvest `6–8` buoyant [Tideglass Kelp](../flora/tideglass-kelp.md) fronds (bundled into a **Luminous Kelp Lure**), craft a **Tin-Bronze Zephyr Resonance Prism** infused with Tideglass oil, and assemble a **Leather Sky-Raft Saddle** (cured leather + oiled linen + brass lantern).
- **Approach & Trust Protocol *(Designed)*:**
  1. Climb to an open hilltop, tower, or coastal cliff beneath a circling manta.
  2. Hold aloft a **Luminous Kelp Lure** (or light a kelp-oil brazier at dusk); the manta will notice the glow, bank inward, and execute an `AirbrakeFlare` to descend within reach.
  3. Feed `3–4` kelp bundles calmly as it hovers; avoid jumping onto its back before its wing-veins pulse in steady synchronization with your **Zephyr Resonance Prism**.
  4. Once attuned, equip the **Sky-Raft Saddle** to unlock full controlled flight.
- **What Breaks Trust:** Shooting projectiles to "force it down," attempting to mount without bonding, or taming inside cramped forest canopies where its wings clip branches.
- **Bond Confirmation:** Wing veins brighten in a single ripple from prow to tail streamers, and the manta settles into a low `2`-block hover awaiting its rider.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing *(Designed)*:** Two bonded Galewing Mantas fed fresh [Tideglass Kelp](../flora/tideglass-kelp.md) during warm breezy days (`> 10°C`) above open water or elevated landing perches perform a synchronized spiral glide.
- **Nesting & Hatching *(Designed)*:** Releases a single buoyant, translucent **Zephyr Egg-Sac** that must be tethered over clean water or a kelp-lined wooden cradle for `14` in-game days until a Stage I *Drift Ray* hatches.
- **Juvenile Rearing & Ascension *(Planned)*:** Raise a *Drift Ray* on crushed kelp bladders and open-sky gliding sessions; equipping a crafted **Tideglass Sky-Harness** during coastal rain ascends it into a full-size rideable **Galewing Manta**.

---

## 8. Partner Utility, Riding & Combat

- **Live Flight Controls (`EntityBehaviorAetherFlight`):**
  - **Mount:** Right-click any seat (`interactMountAnySeat: true`, `Rider` AP with `bodyYawLimit: 1.8`).
  - **Steer:** `W / A / S / D` steers smoothly along rider view yaw (forward cruise speed `0.28`, sprint boost `1.45×` = `0.406`).
  - **Altitude:** `Space` ascends (`0.15`), `Ctrl` descends (`0.14`, while `Shift` dismounts cleanly); releasing altitude controls settles into a low-sink aerodynamic soar at cruise airspeed (or a brief stamina-powered hover in calm air).
  - **Fall Safety:** `fallDamageMultiplier: 0.0` — zero crash/fall damage during controlled descents.
- **Expedition & Cargo Utility *(Designed)*:** Dual side saddlebags provide mobile overland inventory storage, and the hanging **Brass Sky-Lantern** (fueled by [Tideglass Kelp](../flora/tideglass-kelp.md) oil) casts warm light down over dark canyons during nocturnal flights.
- **Combat Profile:** Sturdy `45` HP peaceful mount. Designed for graceful evasion, vertical escape, and scouting rather than aerial brawling; riders should keep ranged threats below maximum climb range.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Aurora Manta* (rare over northern snow coastlines below `-5°C`): emerald-violet pulsing wing veins mirroring winter auroras.
  - *Abyssal Gold Manta* (rare far out over deep oceans): midnight-indigo hide with warm amber-gold veins.
- **Seasonal Adaptation:** Flies higher in warm summer thermals and hugs sheltered coastal cliffs during winter gales.
- **Non-Lethal Forage & Sheds *(Designed)*:** Combing the wing margins after long flights yields trace **Barometric Salt Dust** (used in wind-chime beacons and Zephyr Prism polishing).

---

## 10. Field Notes & Cross-References

> *"The first time a Galewing Manta flared its wings over our cliffside tower, the hanging lantern swung out across the mist and every man on the parapet fell silent. You do not tame the wind — you ask the manta to carry you through it."* — Sky-Cartographer's Almanac, Vol. III

- **Evolution Line:** *(Planned Stage I)* Drift Ray → **Stage II Galewing Manta**
- **Symbiotic Flora:** [Tideglass Kelp](../flora/tideglass-kelp.md) · secondary Prism alchemy with [Aetherbloom](../flora/aetherbloom.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
