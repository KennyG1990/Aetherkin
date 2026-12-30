---
id: aetherkin-atlas-physics-flight
title: Atlas Core Physics-Respecting Creature Flight & Wingless Dragon Propulsion
category: spec
version: 1.0
status: Implemented. The air matches Atlas Core. Wing areas and gas volumes do not match the models yet (section 0)
---

# Atlas Core Physics-Respecting Flight & Wingless Dragon Propulsion

> *"If something does not fly, we do not cheat. We build a bigger balloon."* — **Atlas Core**
>
> *No Aetherkin should stay airborne simply because a flag says `Controls.IsFlying = true`. Every flying creature must earn its lift from real atmospheric forces — aerodynamic wings for winged fauna, and Archimedes-assisted serpentine aero-swimming for wingless Eastern Lung dragons — inside the exact same atmosphere, gravity, wind, and ceiling laws as **Atlas Core** (`atlasphysics`).*

---

## 0. Known gap: the parts do not match the calculation

Measured from the shipped models on 2026-12-29 at scale 1 (1 block = 1 m):

| Creature | Mass | Wing area used | Wing area of the model |
|---|---|---|---|
| Boreal Dragon | 310 kg | 68 m² | at most 5.5 m² (5.0 m span) |
| Galewing Manta | 170 kg | 62 m² | 2.0 m² |
| Prism Wyvern | 180 kg | 44 m² | 3.2 m² |
| Lumenmoth | 72 kg | 42 m² | 3.2 m² |

With its own wings the Boreal Dragon would stall at about 20 blocks per second. It cruises at 11. The sky serpents need
about 180 to 200 m³ of hydrogen for the share of their weight the calculation gives them. Their bodies hold 0.6 to 1.3 m³.

The rule stays: change the parts, never the physics. Open: larger wings, lighter creatures, or both. Until then, read
"verified" below as "the formulas run", not "these bodies would fly".

---

## 1. The Core Problem & Design Law

Originally, `EntityBehaviorAetherFlight` (`src/AetherCreatures.cs`) set `agent.Controls.IsFlying = true` and lerped `entity.Pos.Motion` directly toward a fixed `cruiseSpeed` / `ascendSpeed`. When Aetherkin runs alongside **Atlas Core** (and **Horizons & Hulls** airships), naive velocity lerping breaks immersion immediately:

- An airship battles real altitude-thinning air (`Air.Metres = 25.0`), wind (`Air.StiffWind = 15.0`), cargo mass, and the top-of-world warm inversion ceiling (`Air.Outside`), while a dragon beside it ignores gravity, wind, stall, rider armor weight, and altitude completely.
- Winged dragons appear to hover effortlessly even with broken wings, while wingless serpentine dragons (`Cloudling` → `Aurelung` → `Sovereign Wyrm`) float with no physical mechanism explaining how a multi-ton reptile stays up.

### Non-Negotiable Physics Laws (Exact Parity with `AtlasCore.Physics.Air`)

Whether `atlasphysics` is installed or Aetherkin runs standalone, Aetherkin's flight integrator mirrors **Atlas Core's exact atmosphere constants** (`AtlasCore/src/Physics/Air.cs`):

| Quantity | Formula / Constant | Effect on Flying Creatures |
|---|---|---|
| **Gravity** | $g = 9.81\text{ m/s}^2$ (`1 block = 1 m`) | Real downward acceleration every physics step; flight must continuously counter $m g$. |
| **Air Density** | $\rho(T, h) = \dfrac{101325 \cdot e^{-25 h / 8400}}{287.05 \cdot (T + 273.15)}$ | `1 block` up = `25 m` lapse (`Air.Metres = 25.0`). A mountain peak `100` blocks above sea level has ~26% thinner air — reducing wing lift, flap thrust, AND bladder buoyancy! |
| **Thermal Inversion Ceiling** | $T_{\text{out}} = T_{\text{climate}} + 110 \cdot \text{clamp}\!\left(\frac{y - (H_{\text{world}} - 56)}{32}, 0, 1\right)$ | Mirrors `Air.Outside`: warm air blankets the top of the world so **no creature or airship can climb past the sky ceiling**. |
| **Atmospheric Wind** | $\vec{v}_{\text{wind}} = \text{GetWindSpeedAt}(\vec{p}) \times 15.0\text{ blocks/s}$ | All aerodynamic lift & drag use **true airspeed** $\vec{v}_{\text{air}} = \vec{v}_{\text{entity}} - \vec{v}_{\text{wind}}$. Headwinds give lift on takeoff; tailwinds boost ground speed; gales buffet low-wing-loading moths! |
| **Holding Course** | $|\vec{v}_{\text{air}}| \le 1.4 \times \text{cruise}$ | A wild flyer flies as fast through the air as it takes to get where it wants over the ground. Before the wind reaches that speed (at 90 %) it lands on open, level ground, folds its wings and holds on until the wind has dropped to 65 % for five seconds (`src/AetherLanding.cs`). On the ground, the drag of the folded body against its weight decides whether it stays. With no ground in reach the wind carries it off. Ridden flight is up to the rider. |
| **Payload Mass** | $m_{\text{total}} = m_{\text{creature}}(\text{scale}) + m_{\text{rider}} + m_{\text{gear}}$ | Heavy armor (e.g., Quartzback/Steel plate) or big elders require real extra lift and stamina to climb. |

---

## 2. Propulsion Taxonomy — How Every Flying Species Actually Flies

Every airborne Aetherkin belongs to one of **two physically distinct flight engines** — zero "magic levitation", zero player spells, 100% grounded speculative biology:

### Class I: True Aerodynamic Winged Flyers (`FlightMode.AerodynamicWing`)

**Species (6 Aerodynamic Wing Flyers):**
- **Prism Wyvern** (`prismwyvern`) — swept mid-aspect dragon wings; fast dive-and-climb cruiser, strong forward glide *(its juvenile Stage I `quartzhatchling` is still wingless & terrestrial until Ascension)*.
- **Glacier Strigid** (`glacierstrigid`) & **Rime Owlet** (`rimeowlet`) — wide high-aspect owl-griffin wings (`AR = 7.6`); low induced drag, silent alpine ridge soaring, excels in dense cold tundra air.
- **Galewing Manta** (`galewingmanta`) & **Drift Ray** (`driftray`) — massive delta lifting-body wing (`very low wing loading`); lowest heavy-mount stall speed, best cargo/rider capacity, effortless thermal soaring.
- **Lumenmoth** (`lumenmoth`) — huge ultra-low-wing-loading flutter wings (`high drag, tiny stall speed`); nimble canopy hover, easily pushed off course by strong crosswinds or storms!

**Force Equations (Mirroring `AtlasCore.Physics.WingShape`):**
1. **Wing Lift & Induced Drag (Gliding / Cruising):**
   $$L_{\text{wing}} = \frac{1}{2} \rho v_{\text{air}}^2 S \, C_L(\alpha), \qquad D_{\text{wing}} = \frac{1}{2} \rho v_{\text{air}}^2 S \left(C_{D0} + \frac{C_L^2}{\pi e \, AR}\right)$$
   - **Forward Speed = Free Lift:** At cruise speed, wings carry the creature's weight cleanly with almost zero energy drain.
   - **Stall Behavior:** Below stall airspeed $v_{\text{stall}} = \sqrt{\frac{2 m_{\text{total}} g}{\rho S C_{L,\max}}}$, wing lift drops sharply unless the creature actively spends **Energy/Satiety** on powered flapping downstrokes. If stamina runs dry or the rider stalls nose-high, the mount naturally dips its nose into a gravity-driven dive to recover airspeed!
2. **Powered Flapping Thrust (Takeoff / Climb / Hover):**
   - Wing downstrokes accelerate a disk of local air downward: $F_{\text{flap}} \propto \rho \, S_{\text{eff}} \, f_{\text{flap}}^2$.
   - Heavier mounts (Elder Prism Wyverns, heavy-armored riders) need either a running takeoff jump or ridge drop-off to build airspeed rather than vertical helicopter liftoff — and hovering still drains `Energy` rapidly!
3. **Ridge Updrafts & Thermals:**
   - Wind blowing against steep terrain slopes (`terrainHeight(pos + windDir*6) > terrainHeight(pos)`) produces real vertical **orographic ridge lift** $w_{\text{updraft}}$, letting Glacier Strigids, Galewing Mantas, and Prism Wyverns soar along mountain ridges effortlessly!
4. **Fang & Forge `wings` Part-Break Physics:**
   - Breaking a winged flyer's `wings` zone dynamically drops effective wing area $S_{\text{eff}} \to 0.45 S$ and caps flapping power below $0.65 \, m g$. Instead of a fake forced downward velocity, the wounded creature **physically loses lift and glides/crashes to terrain under real gravity!**

---

### Class II: Wingless Sky Dragons (`FlightMode.BarometricSerpentine`)

**Species:** **Zephyr Lungidae** — `Cloudling` (Stage I) → `Aurelung` (Stage II) → `Sovereign Wyrm` (Stage III Mountain-Coiler, up to `48.8` blocks).

**The Core Question:** *How does a wingless Eastern serpentine dragon fly inside a real physics world without cheating?*

**The Grounded Biological + Physical Answer — Archimedes-Assisted Serpentine Aero-Swimming (3 Coupled Mechanisms):**

#### 1. Pneumatic Hollow Quartz-Lattice Skeleton + Segmented Lifting-Gas Swim-Bladders (`aetherkin:lung-airbladder`)
- Fish stay effortlessly suspended in water via an internal **swim bladder**. Zephyr Lungidae evolved the exact atmospheric equivalent — already named in Aetherkin's anatomy & drop roster as the **Zephyr Swim-Bladder (`aetherkin:lung-airbladder`)**.
- **Hollow Silica-Honeycomb Bones:** By ingesting clear quartz shards (`clearquartz` diet!), Lung dragons mineralize an ultra-lightweight open-lattice skeleton (lighter per volume than avian pneumatic bone) paired with thin, tough jade keratin scales.
- **Segmented Hydrogen-Thermal Chambers:** Symbiotic hydrogenogenic gut microbes (real-world hydrogenase metabolism fed by water + alpine fruit/honey/meat) generate biological **hydrogen ($\text{H}_2$)** stored in valved, compartmentalized dorsal bladders running along **every single spine segment**.
  - By Archimedes' Principle (`Air.cs`), $\text{H}_2$ ($\rho \approx 0.089\text{ kg/m}^3$) displaces ambient air ($\rho \approx 1.225\text{ kg/m}^3$ at sea level) for **`~1.13 kg/m³`** of real static lift — nearly **4×** more lift per cubic meter than hot air!
  - **Crucially — Near-Neutral, NOT Weightless:** At sea level, segmented bladders + hollow skeleton cancel **`82%–92%`** of dry body weight (`buoyancyFraction`), leaving the dragon **slightly heavier than air** (~8%–18% net apparent weight — identical to how a pelagic shark or sea-snake swims in water!).
  - **Why Indeterminate Elders Grow Longer (`AetherElderMorphology`):** As an Aurelung or Sovereign Wyrm ages from `1.0×` to `6.5×`, growing **longer multi-segment bodies (`10 → 16` segments)** adds new compartmentalized dorsal lifting-gas chambers in proportion to mass, preventing the square-cube law from grounding ancient Elders!

#### 2. *Chrysopelea* Flattened Lifting-Body Ribs + Serpentine Fin Aero-Swimming (`aetherkin:lung-stormfin`)
- Real paradise flying snakes (*Chrysopelea*) flatten their ribs into a concave airfoil cross-section ($C_L \approx 1.8–2.0$) and undulate laterally to glide across rainforest canopies.
- Because the Lung dragon's bladders already trim its apparent weight down to `~8%–18%`, the dragon **swims through the sky like an eel in air**:
  1. **Anguilliform S-Wave Thrust:** Lateral travelling waves down its segmented spine sweep its dorsal **Storm-Crest Fins** (`lung-stormfin`) and flared rib-keels against the surrounding air, generating real forward thrust $T_{\text{wave}} \propto \rho \, A_{\text{fin}} \, (f \cdot A_{\text{wave}})^2$.
  2. **Lifting-Body Climb & Bank:** Flared ribs + forward airspeed easily produce the remaining `8%–18%` dynamic lift needed to climb, hover-tread, bank cleanly around peaks, and carry a rider!
  3. **Venting Dives:** Compressing its dorsal bladder valves (reducing displaced volume temporarily) increases apparent weight instantly, letting a Sovereign Wyrm tuck its fins and drop into a blistering gravity-powered dive without fighting buoyancy!

#### 3. Natural Lore Synergy (Zero Magic Required!)
- **Explains Storm-Arc Breath:** Venting small bursts of metabolic $\text{H}_2$ gas across piezoelectric quartz-lined whiskers (`aetherkin:lung-whisker`) ignites static arc discharges — tying `AetherElementalAttacks` storm breath directly to the dragon's real buoyancy biology!
- **Explains Why Kiln Drakes & Mossbacks Cannot Fly:** Dense basalt carapace armor and heavy mineral organs give Kiln Drakes and Mossbacks `> 4×` higher bulk density than Lung dragons — real gravity keeps them strictly terrestrial!
- **Explains Mountain-Coiling Ecology:** Cold alpine air is significantly **denser** than warm valley air ($\rho \propto 1/T$), AND mountain peaks generate steady orographic updrafts — so colossal Sovereign Wyrms naturally coil around snowy summits where the air supports their multi-ton frames best, and avoid scorching deserts!

---

## 3. Gameplay & Combat Consequences (Player-Readable Physics)

| Situation | Winged Flyers (`AerodynamicWing`) | Wingless Lung Dragons (`BarometricSerpentine`) |
|---|---|---|
| **Cold Alpine Peak vs. Hot Desert** | Denser cold air improves takeoff & load capacity; hot/thin high air raises stall speed. | Denser cold air increases bladder buoyancy AND fin thrust; scorching deserts reduce buoyancy so dragons must undulate harder. |
| **Top of World (`y > MapSizeY - 56`)** | Thin air + warm inversion (`Air.Outside`) reduces lift below $mg$ → natural smooth ceiling. | Warm inversion kills Archimedes lift cleanly → exact same sky ceiling as Atlas Core airships! |
| **Heavy Rider / Full Plate Armor** | Longer takeoff run, slightly higher stall speed, faster stamina drain in vertical climbs. | Apparent weight rises from ~10% to ~20%; rider sees faster S-wave undulation and wider rib-fin flare during climbs. |
| **Storms & High Wind** | Strong headwind gives instant liftoff; Lumenmoths get blown sideways in gales; Strigids soar effortlessly. | Surfs mountain wind currents with minimal energy; fighting straight into a gale requires vigorous S-wave thrust. |
| **Fang & Forge Part Break / Ordnance** | **`wings` break** cuts wing area $S$ & flap thrust → real gravity glide/crash. | **`core`/`carapace` break** or **Concussive Flash-Charge** vents dorsal bladders (`buoyancyFraction` drops `0.90 → 0.35`) → real gravity plunge until chambers re-pressurize! |

---

## 4. Visual Readability in `AetherProceduralRig`

Physics only feels great when the player can **see** it on the creature without reading debug numbers:

1. **Aerodynamic Effort Telemetry (Synced via lightweight `WatchedAttributes` float `aetherFlightEffort` `[0..1]` + `aetherFlightState` enum):**
   - **Winged Flyers:** Flap speed & stroke amplitude scale directly with thrust demand; during glides (`airspeed > 1.25 * v_stall` and `climb <= 0`), wings lock into an outstretched soaring dihedral; near stall (`airspeed < 1.05 * v_stall`), wingtips visibly buffet/shudder.
   - **Wingless Lung Dragons:** S-wave serpentine spine oscillation amplitude & frequency visibly surge during heavy climbs, headwinds, or heavy rider loads; dorsal crest fins (`Fin*` / `Ridge*` bones) flare wider under high lift load and fold sleek during pressure-vent dives; brief white vapor puffs vent from dorsal segments on rapid dives or Fang & Forge bladder-vent stuns!

---

## 5. Zero-DLL Integration with Atlas Core (`AetherAtlasBridge`)

Aetherkin stays **100% standalone-safe** (zero hard reference to `AtlasCore.dll`), and plugs into **`atlasphysics`** dynamically whenever both mods are installed:

1. **Shared Atmosphere & Wind:** Standalone uses `AetherAtmosphere` with the exact constants from `AtlasCore.Physics.Air` (`Gravity = 9.81`, `Metres = 25.0`, `Cooler = 0.158`, `StiffWind = 15.0`, `Outside` inversion); when `atlasphysics` is loaded, both systems agree to the decimal place.
2. **Moving Airship Decks (`IAtlasPhysicsApi.Aboard` / `aetherMassKg`):**
   - When landed or perched aboard a moving **Horizons & Hulls** airship (carried by Atlas Core's native `DeckWalk` physics), `AetherAtlasBridge.TryGetAboardShip(entity)` inherits the ship's exact live `AirDensity` and `Wind` field so takeoff from a moving deck matches the ship's atmosphere.
   - `AetherAtlasBridge.SyncBiologicalMass(entity)` publishes each creature's real dynamic biological mass (`WatchedAttributes["atlasMassKg"]` + `WatchedAttributes["aetherMassKg"]` + `ObjectCache["aetherkin.entityMassKg"]`, scaled by `scale^2.55` for hollow flyers and `scale^2.85` for dense terrestrial fauna) so Atlas Core / Fang & Forge / companion mods read exact scale-adjusted mass.
3. **Harpoon Tether & RopeWerks Physics Tug-of-War (`vs-atlas-core#81` & `FangAndForge`):**
   - `AetherAtlasBridge.TryReadExternalTetherForce(entity)` reads live Newton tether pull vectors from Atlas Core `#81` (`atlasTetherForceX/Y/Z`) or Fang & Forge (`fangforgeTetherForceX/Y/Z`) and injects $\vec{F}_{\text{tether}} / m$ directly into both `AerodynamicWing` and `BarometricSerpentine` flight solvers.
   - Light flyers (`72 kg` Lumenmoth, `180 kg` Prism Wyvern) harpooned from a heavy ship are physically dragged and reeled in, while colossal Elder Sovereign Wyrms (`8,739–26,614 kg`) visibly thrash on `AetherProceduralRig` (`aetherTetherStrain`), emit angry vocalizations, and physically drag lighter unanchored vessels across the sky until the boat anchors, breaks the line, or rips the harpoon free!

---

## 6. Per-Species Physics Profile Matrix (Live Calibrated Parameters)

| Species | Flight Class | Base Dry Mass (`1.0×`) | Effective Lift Area $S$ / Bladder Trim | Sea-Level Buoyancy Trim | Computed `v_stall` (Wild / Mounted) or Wave Cruise | Special Trait |
|---|---|---|---|---|---|---|
| `prismwyvern` | `AerodynamicWing` | `180 kg` | $S = 44.0\text{ m}^2$, $AR = 6.2$, $C_{L,\max}=2.25$ | `0%` | `v_stall = 5.44 / 6.48 b/s` · Cruise `10.5 b/s` | High-speed dive & zoom glider |
| `glacierstrigid` | `AerodynamicWing` | `155 kg` | $S = 46.0\text{ m}^2$, $AR = 7.6$, $C_{L,\max}=2.35$ | `0%` | `v_stall = 4.83 / 5.89 b/s` · Cruise `9.8 b/s` | Best high-altitude cold-air ridge soarer |
| `galewingmanta` | `AerodynamicWing` | `170 kg` | $S = 62.0\text{ m}^2$, $AR = 5.4$, $C_{L,\max}=2.40$ | `0%` | `v_stall = 4.31 / 5.18 b/s` · Cruise `8.8 b/s` | Ultra-low wing loading; heavy cargo/rider carrier |
| `lumenmoth` | `AerodynamicWing` | `72 kg` | $S = 42.0\text{ m}^2$, $AR = 4.0$, $C_{L,\max}=2.45$ | `0%` | `v_stall = 3.37 / 4.84 b/s` · Cruise `6.8 b/s` | Nimble hover; buffeted by strong storm winds |
| `rimeowlet` / `driftray` | `AerodynamicWing` | `12–14 kg` | $S = 5.5–7.2\text{ m}^2$ | `0%` | `v_stall = 3.67–3.97 b/s` · Cruise `5.6–6.0 b/s` | Agile low-altitude fluttering gliders |
| `cloudling` | `BarometricSerpentine` | `14 kg` | $S_{\text{rib}} = 1.8\text{ m}^2$ | `90%` | Wave cruise `5.2 b/s` | Buoyant downy juvenile drift-swimmer |
| `aurelung` | `BarometricSerpentine` | `260 kg` | $S_{\text{rib}} = 14.5\text{ m}^2$ (segmented) | `89%` | Wave cruise `10.2 b/s` | Agile serpentine climber; vents for sharp dives |
| `sovereignwyrm` | `BarometricSerpentine` | `225 kg` (`1,680 kg` @ `2.2×` → `8,739 kg` @ `4.2×` → `26,614 kg` @ `6.5×`) | Multi-segment chambers (`10–16` segs) | `90%` | Wave cruise `12.0 b/s` | Colossal alpine storm-swimmer; dominates cold high peaks |

---

## 7. Implementation Status & Verification Gates

| Phase | Deliverable | Status & Verification Gate (Workflow v4 Full Lane) |
|---|---|---|
| **Phase 1 — Core Physics Flight Engine** | Implemented in `src/AetherAtmosphere.cs` (exact `AtlasCore.Physics.Air` parity) + physics-integrated `EntityBehaviorAetherFlight` (`AerodynamicWing` & `BarometricSerpentine` force integration, real rider/armor mass, wind, thermal inversion ceiling, stall, and Fang & Forge wing-shred / bladder-vent gravity drops). | **Implemented & Live-Verified:** Mounted `Lumenmoth` & `Glacier Strigid` climb cleanly and reach steady `"gliding"`; wing-shred causes physical gravity stall/drop; `Sovereign Wyrm` hits warm top-of-world inversion ceiling (`MapSizeY - 56`) and plunges under gravity when bladders vent. |
| **Phase 2 — Procedural Rig Physics Telemetry** | Implemented in `src/AetherProceduralRig.cs` + `EntitySovereignWyrm` / `EntityAurelung` / `EntityCloudling`: wing flap effort, glide dihedral sweep, stall buffet shudder, serpentine S-wave effort scaling, and venting dive dorsal vapor puffs. | **Implemented & Verified** across all winged & wingless flying rigs. |
| **Phase 3 — Zero-DLL Atlas Core Bridge** | Implemented in `src/AetherAtlasBridge.cs` querying `ObjectCache["atlasphysics.api"]` when `atlasphysics` is loaded (`Aboard`, `IsOnRope`, live `atlasMassKg` + `aetherMassKg` publication). | **Implemented & Live-Verified** co-enabled with `AtlasCore` (`atlasphysics.api = true`) + `Kin & Craft` + `Fang & Forge` (`0` warnings/errors). |
| **Phase 4 — Harpoon Tether Tug-of-War (`AK-SPEC-13`)** | Integrated external tether force vectors (`atlasTetherForce*` / `fangforgeTetherForce*`) into both flight solvers, added `aetherTetherStrain` thrashing on `AetherProceduralRig`, angry retaliation vocalizations, and optional Fang & Forge Elder Harpoon Bolt recipe (`wyrm-jadeplate` + `lung-stormfin`). | **Implemented & Live-Verified** with `AtlasCore 0.3.0-rc.9` + `Fang & Forge` + `Kin & Craft` (Elder Sovereign Wyrm drags light skiff; heavy ship reels light Lumenmoth; `0` warnings/errors). |
