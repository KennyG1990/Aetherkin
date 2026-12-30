# Aetherkin Localized Weather-Forcing & Zero-DLL Weather Visualization Bus (`v1.0`)

Elemental and apex Aetherkin creatures physically shape localized atmospheric microclimates around themselves (for example, a **Boreal Frost Dragon** supercooling moist alpine air into a freezing localized **blizzard**, a **Tempest Leviathan** sweeping a coastal monsoon **squall**, a **Bogstalker** exhaling a dense wetland **bog-mist**, a **Sovereign Wyrm** amplifying **thunderstorm** updrafts, a **Sirocco Drake** spinning a dry desert **sandstorm**, and a **Kiln Drake** radiating a volcanic **heatwave**).

Aetherkin deliberately does **not** inject custom volumetric cloud/weather shaders — full atmospheric visualization belongs to dedicated lighting/weather visualization mods (such as **Sunbreak** or a future weather renderer). Instead, Aetherkin publishes a clean, zero-DLL runtime bus on `ICoreServerAPI.ObjectCache` and synced per-entity `WatchedAttributes`.

---

## While another mod makes the weather

WeatherWerks can make the creatures' weather as real weather of the game. Its setting `weatherwerksCreatures` turns that on, and it is off by default. Aetherkin then only tells it what each creature gives off (`aetherkin.weather.sources`, described in `src/AetherWeatherSources.cs`) and makes none of its own. Never both, never neither.

What is different then:

- `aetherkin.weather.influences` is empty and `aetherkin.weather.sample` finds nothing. The values on the creatures (section 2) are cleared.
- **The cold can hurt.** Aetherkin's own chill stops at 33.2 °C of body temperature. Real cold does not. Beside an angry wild Boreal Dragon, in land at 0 °C and without warm clothes, it takes seven to nine minutes until it does damage.
- **Armour** protects only as much as its warmth in the game, 12 °C for a full Boreal set. The protection of up to 85 % belongs to Aetherkin's own chill.
- **A tame creature** gives a quarter of its cold, heat and wind, half of its mist, and no rain or snow, so it does not soak its rider. When it is angry it gives all of it.
- **Aboard a ship** a creature gives no wind, or it would push the ship along with itself.
- It is so in the ordinary world. In other dimensions Aetherkin makes the weather itself as before, and the two calls still answer for them.
- Aetherkin still draws dust, embers, and the snow and rain that are seen from outside a storm.

---

## 1. Zero-DLL `ObjectCache` Contract (Server-Side)

| Key | CLR Type | Description |
|---|---|---|
| `"aetherkin.weather.version"` | `string` (`"1.0"`) | Contract version. |
| `"aetherkin.weather.influences"` | `Func<List<Dictionary<string, object>>>` | Returns a fresh thread-safe snapshot of all active creature weather zones. |
| `"aetherkin.weather.sample"` | `Func<Vec3d, int, Dictionary<string, object>>` | Samples the quadratically blended weather forcing at `(worldPos, dimension)`. |

### Snapshot Entry Fields (`aetherkin.weather.influences`)

| Key | Type | Units / Range |
|---|---|---|
| `entityId` | `long` | Vintage Story `Entity.EntityId` |
| `species` | `string` | Entity code path (`"borealdragon"`, `"sovereignwyrm"`, `"siroccodrake"`, `"kilndrake"`, etc.) |
| `kind` | `string` | `"blizzard"`, `"thunderstorm"`, `"sandstorm"`, `"heatwave"`, or `"squall"` |
| `dimension` | `int` | Entity dimension (`0` = overworld) |
| `x`, `y`, `z` | `double` | World-space center of the disturbance |
| `radius` | `double` | Active falloff radius in blocks (`8.0–76.0`, scales with `aetherScale^0.52` and agitation) |
| `intensity` | `double` | Normalized storm intensity (`0.22–1.0`) |
| `tempDeltaC` | `double` | Local temperature shift in °C (`-42.0` to `+32.0`) |
| `windX`, `windY`, `windZ` | `double` | Swirling horizontal gust + vertical updraft/downdraft (`blocks/sec`) |
| `updraft` | `double` | Vertical air column velocity (`blocks/sec`, positive = updraft) |
| `precipitation` | `double` | Snow/rain/dust density (`0.0–1.0`) |
| `fogDensity` | `double` | Visibility reduction / whiteout / dust-wall density (`0.0–1.0`) |
| `lightningChance` | `double` | Localized storm discharge probability (`0.0–1.0`) |
| `scale` | `float` | Current biological `aetherScale` |

### Blended Sample Fields (`aetherkin.weather.sample(worldPos, dimension)`)

Returns `active` (`bool`), `dominantKind` (`string`), `dominantEntityId` (`long`), `dominantSpecies` (`string`), `sourceCount` (`int`), `intensity` (`double`), `tempDeltaC` (`double`), `windX`, `windY`, `windZ`, `precipitation`, `fogDensity`, `lightningChance`.

---

## 2. Synced Per-Entity `WatchedAttributes` (Client & Server)

External client-side visualizers (e.g., volumetric snow/fog shaders or sky-tint renderers) can inspect loaded Aetherkin entities directly without server packets:

- `aetherWeatherKind` (`string`) — `""` when inactive, else `"blizzard" | "thunderstorm" | "sandstorm" | "heatwave" | "squall"`
- `aetherWeatherRadius` (`float`) — active radius in blocks
- `aetherWeatherIntensity` (`float`) — `0.0–1.0`
- `aetherWeatherTempDeltaC` (`float`) — °C offset
- `aetherWeatherPrecip` (`float`) — `0.0–1.0`
- `aetherWeatherFog` (`float`) — `0.0–1.0`

All attributes clear to `""` / `0` immediately upon entity death or despawn, and `AetherWeatherManager.Clear()` tears down all listeners and `ObjectCache` entries on `AetherkinSystem.Dispose()`.

---

## 3. Built-In Gameplay & Physics Feedback (Standalone)

Even with no weather visualization mod installed, creature weather zones have real physical impact:

1. **Flight Physics Coupling (`AetherAtmosphere.SampleAt`):** `tempDeltaC` feeds directly into the ideal-gas air density equation (`Density(outsideC, aboveSea)`), so a Boreal Frost Dragon's `-24°C` blizzard physically thickens alpine air for stronger wing lift while buffeting nearby aircraft and flyers with swirling crosswinds (`windX/Z`) and updrafts/downdrafts.
2. **Safe Thermal Exposure:** Unshielded players caught inside a Boreal Frost Dragon's blizzard or Tempest Leviathan's cold monsoon squall experience gradual body-temperature chill via `EntityBehaviorBodyTemperature.CurBodyTemperature` (mitigated up to `85%` by cold/storm-resistant Boreal/Glacier/Tempest/Bogveil/Ursine armor); players near a Kiln Drake's heat-dome experience gentle warmth.
3. **Lightweight Local Particles:** Broadcasts bounded vanilla snow, dust, storm-rain, and ember particles inside active radii when players are nearby.
