using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace Aetherkin
{
    /// <summary>
    /// Native zero-dependency Vintage Story GuiDialog exposing all player-facing Aetherkin options across 5 tabs:
    /// Spawning, Riding &amp; Mounts, Mount Toggles (14 species), Species Spawns (33 species), and Ecology &amp; World.
    /// Open with Ctrl+Shift+K or .aetherkinconfig (.akconfig).
    /// </summary>
    public sealed class AetherkinConfigGui : GuiDialog
    {
        readonly AetherkinConfigSync sync;
        AetherkinConfig draft = AetherkinConfig.CreateDefault();
        int activeTab;
        int speciesPage;

        public override string ToggleKeyCombinationCode => null;

        public AetherkinConfigGui(ICoreClientAPI capi, AetherkinConfigSync sync) : base(capi)
        {
            this.sync = sync;
            ReloadDraftFromActive();
        }

        public void ReloadDraftFromActive()
        {
            draft = AetherkinConfig.Current.Clone();
        }

        public void RefreshFromActiveConfig()
        {
            ReloadDraftFromActive();
            if (IsOpened()) ComposeDialog();
        }

        public override bool TryOpen()
        {
            bool opened = base.TryOpen();
            if (opened) ComposeDialog();
            return opened;
        }

        void ComposeDialog()
        {
            SingleComposer?.Dispose();

            const double winW = 700;
            const double winH = 540;
            var dialogBounds = ElementBounds.FixedSize(EnumDialogArea.CenterMiddle, winW, winH);
            var bgBounds = ElementBounds.Fixed(0, 0, winW, winH);

            var tabs = new[]
            {
                new GuiTab { Name = "Spawning", DataInt = 0, Active = activeTab == 0 },
                new GuiTab { Name = "Riding",   DataInt = 1, Active = activeTab == 1 },
                new GuiTab { Name = "Mounts",   DataInt = 2, Active = activeTab == 2 },
                new GuiTab { Name = "Species",  DataInt = 3, Active = activeTab == 3 },
                new GuiTab { Name = "Ecology",  DataInt = 4, Active = activeTab == 4 },
            };

            var tabBounds = ElementBounds.Fixed(18, 38, winW - 36, 30);
            var contentInset = ElementBounds.Fixed(18, 74, winW - 36, 392);

            var compo = capi.Gui.CreateCompo("aetherkin-config-dialog", dialogBounds)
                .AddShadedDialogBG(bgBounds)
                .AddDialogTitleBar("Aetherkin Configuration", () => TryClose())
                .BeginChildElements(bgBounds)
                .AddHorizontalTabs(tabs, tabBounds, OnTabSelected,
                    CairoFont.WhiteSmallText(), CairoFont.WhiteSmallText().WithColor(new[] { 0.98, 0.88, 0.50, 1.0 }), "tabs")
                .AddInset(contentInset, 3);

            double x = 32;
            double y = 88;
            double rowH = 38;
            double labelW = 360;
            double sliderX = 408;
            double sliderW = 248;
            double switchX = 626;
            var labelFont = CairoFont.WhiteSmallText();
            var hintFont = CairoFont.WhiteDetailText();

            switch (activeTab)
            {
                case 0: // Spawning
                    AddToggleRow(compo, "sw-spawn-on", "Enable Aetherkin Spawning", draft.EnableSpawning, v => draft.EnableSpawning = v, x, y, labelW, switchX, labelFont);
                    y += rowH;
                    AddPercentSliderRow(compo, "sl-spawn-mult", "Global Spawn Rate Multiplier", draft.SpawnRateMultiplier, 0, 300, 10, v => draft.SpawnRateMultiplier = v / 100f, x, y, labelW, sliderX, sliderW, labelFont);
                    y += rowH;
                    AddPercentSliderRow(compo, "sl-wg-mult", "Worldgen Chunk Spawn Multiplier", draft.WorldgenSpawnMultiplier, 0, 300, 10, v => draft.WorldgenSpawnMultiplier = v / 100f, x, y, labelW, sliderX, sliderW, labelFont);
                    y += rowH;
                    AddPercentSliderRow(compo, "sl-rt-mult", "Runtime Spawn Multiplier", draft.RuntimeSpawnMultiplier, 0, 300, 10, v => draft.RuntimeSpawnMultiplier = v / 100f, x, y, labelW, sliderX, sliderW, labelFont);
                    y += rowH;
                    AddIntSliderRow(compo, "sl-cap", "Global Runtime Cap (All Aetherkin)", draft.MaxGlobalAetherkinRuntimeCap, 0, 60, 2, " creatures", v => draft.MaxGlobalAetherkinRuntimeCap = v, x, y, labelW, sliderX, sliderW, labelFont);
                    y += rowH;
                    AddToggleRow(compo, "sw-juv", "Allow Juvenile Spawns", draft.AllowJuvenileSpawns, v => draft.AllowJuvenileSpawns = v, x, y, labelW, switchX, labelFont);
                    y += rowH;
                    AddToggleRow(compo, "sw-dragons", "Allow Great Dragon & Wyvern Spawns", draft.AllowDragonSpawns, v => draft.AllowDragonSpawns = v, x, y, labelW, switchX, labelFont);
                    y += rowH;
                    AddPercentSliderRow(compo, "sl-rarecoat", "Wild Rare Coat Morph Chance", draft.RareCoatChance, 0, 50, 1, v => draft.RareCoatChance = v / 100f, x, y, labelW, sliderX, sliderW, labelFont);
                    y += rowH + 6;
                    compo.AddStaticText("Tip: Changes to runtime spawns & caps apply immediately. Worldgen applies to newly explored chunks.", hintFont, ElementBounds.Fixed(x, y, winW - 64, 34));
                    break;

                case 1: // Riding & Mounts
                    double rRow = 35;
                    AddToggleRow(compo, "sw-ride", "Allow Riding Aetherkin Mounts (Global)", draft.AllowRiding, v => draft.AllowRiding = v, x, y, labelW, switchX, labelFont, 24);
                    y += rRow;
                    AddToggleRow(compo, "sw-fly", "Allow Flying Mounts", draft.AllowFlyingMounts, v => draft.AllowFlyingMounts = v, x, y, labelW, switchX, labelFont, 24);
                    y += rRow;
                    AddToggleRow(compo, "sw-land", "Allow Land Mounts", draft.AllowLandMounts, v => draft.AllowLandMounts = v, x, y, labelW, switchX, labelFont, 24);
                    y += rRow;
                    AddToggleRow(compo, "sw-bond", "Require Resonance Bond Before Riding", draft.RequireBondToRide, v => draft.RequireBondToRide = v, x, y, labelW, switchX, labelFont, 24);
                    y += rRow;
                    AddTenthSliderRow(compo, "sl-reach", "Max Mount Reach Distance", draft.MaxMountDistanceBlocks, 20, 120, 5, " blocks", v => draft.MaxMountDistanceBlocks = v / 10f, x, y, labelW, sliderX, sliderW, labelFont);
                    y += rRow;
                    AddPercentSliderRow(compo, "sl-speed", "Ridden Mount Speed Multiplier", draft.MountSpeedMultiplier, 50, 200, 5, v => draft.MountSpeedMultiplier = v / 100f, x, y, labelW, sliderX, sliderW, labelFont);
                    y += rRow;
                    AddToggleRow(compo, "sw-mattack", "Allow Rider Mount Attacks (V: Bite / R: Breath)", draft.AllowRiderMountAttack, v => draft.AllowRiderMountAttack = v, x, y, labelW, switchX, labelFont, 24);
                    y += rRow;
                    AddTenthSliderRow(compo, "sl-mcd", "Mount Melee Cooldown", draft.RiderMeleeCooldownSeconds, 6, 100, 2, "s", v => draft.RiderMeleeCooldownSeconds = v / 10f, x, y, labelW, sliderX, sliderW, labelFont);
                    y += rRow;
                    AddIntSliderRow(compo, "sl-acd", "Mount Breath Cooldown", (int)Math.Round(draft.RiderAttackCooldownSeconds), 2, 30, 1, " sec", v => draft.RiderAttackCooldownSeconds = v, x, y, labelW, sliderX, sliderW, labelFont);
                    y += rRow;
                    AddToggleRow(compo, "sw-mpvp", "Allow Mount Attacks to Harm Players (PvP)", draft.AllowMountAttackPvP, v => draft.AllowMountAttackPvP = v, x, y, labelW, switchX, labelFont, 24);
                    y += rRow - 4;
                    compo.AddStaticText("Use the 'Mounts' tab to disable individual mount species. Rebind V / R in Settings / Controls.", hintFont, ElementBounds.Fixed(x, y, winW - 64, 24));
                    break;

                case 2: // Mount Toggles (14 rideable species in 2 columns)
                    compo.AddStaticText("Enable or disable riding for each individual Aetherkin mount:", hintFont, ElementBounds.Fixed(x, y, 420, 24));
                    compo.AddSmallButton("Enable All", () =>
                    {
                        foreach (var sp in AetherkinConfig.RideableSpecies) draft.RideableSpeciesEnabled[sp.Code] = true;
                        ComposeDialog();
                        return true;
                    }, ElementBounds.Fixed(474, y - 4, 90, 24));
                    compo.AddSmallButton("Disable All", () =>
                    {
                        foreach (var sp in AetherkinConfig.RideableSpecies) draft.RideableSpeciesEnabled[sp.Code] = false;
                        ComposeDialog();
                        return true;
                    }, ElementBounds.Fixed(572, y - 4, 90, 24));

                    y += 34;
                    var mounts = AetherkinConfig.RideableSpecies;
                    for (int i = 0; i < mounts.Length; i++)
                    {
                        var sp = mounts[i];
                        int col = i % 2;
                        int row = i / 2;
                        double cx = col == 0 ? 32 : 366;
                        double cy = y + row * 44;
                        bool val = !draft.RideableSpeciesEnabled.TryGetValue(sp.Code, out bool on) || on;
                        string tag = sp.IsFlyer ? " (Sky)" : " (Land)";
                        string code = sp.Code;
                        AddToggleRow(compo, "sw-m-" + code, sp.DisplayName + tag, val, v => draft.RideableSpeciesEnabled[code] = v, cx, cy, 250, cx + 266, labelFont);
                    }
                    break;

                case 3: // Per-species spawning (33 species across 2 clean pages)
                    int perPage = 18;
                    int totalPages = (AetherkinConfig.AllSpecies.Length + perPage - 1) / perPage;
                    speciesPage = Math.Clamp(speciesPage, 0, totalPages - 1);
                    int start = speciesPage * perPage;
                    int end = Math.Min(AetherkinConfig.AllSpecies.Length, start + perPage);

                    compo.AddStaticText($"Per-species spawning ({speciesPage + 1}/{totalPages}):", hintFont, ElementBounds.Fixed(x, y, 250, 24));
                    compo.AddSmallButton(speciesPage == 0 ? "Next: Juveniles" : "Prev: Adults", () =>
                    {
                        speciesPage = (speciesPage + 1) % totalPages;
                        ComposeDialog();
                        return true;
                    }, ElementBounds.Fixed(348, y - 4, 114, 24));
                    compo.AddSmallButton("All On", () =>
                    {
                        foreach (var sp in AetherkinConfig.AllSpecies) draft.SpeciesSpawningEnabled[sp.Code] = true;
                        ComposeDialog();
                        return true;
                    }, ElementBounds.Fixed(474, y - 4, 90, 24));
                    compo.AddSmallButton("All Off", () =>
                    {
                        foreach (var sp in AetherkinConfig.AllSpecies) draft.SpeciesSpawningEnabled[sp.Code] = false;
                        ComposeDialog();
                        return true;
                    }, ElementBounds.Fixed(572, y - 4, 90, 24));

                    y += 32;
                    for (int i = start; i < end; i++)
                    {
                        var sp = AetherkinConfig.AllSpecies[i];
                        int idx = i - start;
                        int col = idx % 2;
                        int row = idx / 2;
                        double cx = col == 0 ? 32 : 366;
                        double cy = y + row * 36;
                        bool val = !draft.SpeciesSpawningEnabled.TryGetValue(sp.Code, out bool on) || on;
                        string code = sp.Code;
                        AddToggleRow(compo, "sw-s-" + code, sp.DisplayName, val, v => draft.SpeciesSpawningEnabled[code] = v, cx, cy, 250, cx + 266, labelFont, 24);
                    }
                    break;

                case 4: // Ecology & World
                    double eRow = 35;
                    AddPercentSliderRow(compo, "sl-trust", "Taming Trust Gain Multiplier", draft.TrustGainMultiplier, 25, 500, 25, v => draft.TrustGainMultiplier = v / 100f, x, y, labelW, sliderX, sliderW, labelFont);
                    y += eRow;
                    AddPercentSliderRow(compo, "sl-growth", "Growth Speed Multiplier", draft.GrowthSpeedMultiplier, 0, 500, 25, v => draft.GrowthSpeedMultiplier = v / 100f, x, y, labelW, sliderX, sliderW, labelFont);
                    y += eRow;
                    AddToggleRow(compo, "sw-indet", "Indeterminate Ancient Dragon Growth", draft.EnableIndeterminateDragonGrowth, v => draft.EnableIndeterminateDragonGrowth = v, x, y, labelW, switchX, labelFont, 24);
                    y += eRow;
                    AddToggleRow(compo, "sw-breed", "Enable Breeding & Clutch Eggs", draft.EnableBreeding, v => draft.EnableBreeding = v, x, y, labelW, switchX, labelFont, 24);
                    y += eRow;
                    AddToggleRow(compo, "sw-inherit", "Enable Rare Coat Genetics Inheritance", draft.EnableRareCoatInheritance, v => draft.EnableRareCoatInheritance = v, x, y, labelW, switchX, labelFont, 24);
                    y += eRow;
                    AddToggleRow(compo, "sw-perks", "Enable Daily Companion Shed Perks", draft.EnableEthicalPerks, v => draft.EnableEthicalPerks = v, x, y, labelW, switchX, labelFont, 24);
                    y += eRow;
                    AddToggleRow(compo, "sw-retal", "Wild Natural Elemental Retaliation", draft.EnableNaturalElementalRetaliation, v => draft.EnableNaturalElementalRetaliation = v, x, y, labelW, switchX, labelFont, 24);
                    y += eRow;
                    AddToggleRow(compo, "sw-weather", "Creature Localized Weather Zones", draft.EnableCreatureWeatherEffects, v => draft.EnableCreatureWeatherEffects = v, x, y, labelW, switchX, labelFont, 24);
                    y += eRow;
                    AddToggleRow(compo, "sw-vocals", "Creature 6-Mood Vocalizations", draft.EnableVocalizations, v => draft.EnableVocalizations = v, x, y, labelW, switchX, labelFont, 24);
                    y += eRow;
                    AddToggleRow(compo, "sw-sleep", "Flyer Night & Storm Perching", draft.EnableFlyerSleep, v => draft.EnableFlyerSleep = v, x, y, labelW, switchX, labelFont, 24);
                    break;
            }

            // Footer bar
            double footerY = 482;
            string roleNote = sync.ClientCanEdit
                ? "Admin / Singleplayer: Save applies live & persists."
                : "Multiplayer Read-Only: Viewing server settings.";
            compo.AddStaticText(roleNote, hintFont, ElementBounds.Fixed(22, footerY + 8, 340, 26));

            if (sync.ClientCanEdit)
            {
                compo.AddSmallButton("Reset Defaults", OnResetDefaults, ElementBounds.Fixed(376, footerY + 2, 118, 32));
                compo.AddSmallButton("Save & Apply", OnSaveAndApply, ElementBounds.Fixed(504, footerY + 2, 108, 32));
            }
            compo.AddSmallButton("Close", () => { TryClose(); return true; }, ElementBounds.Fixed(620, footerY + 2, 62, 32));

            compo.EndChildElements();
            SingleComposer = compo.Compose();

            // Populate initial control values after Compose()
            SingleComposer.GetHorizontalTabs("tabs")?.SetValue(activeTab, false);
            PopulateControlValues();
        }

        void PopulateControlValues()
        {
            if (SingleComposer == null) return;
            switch (activeTab)
            {
                case 0:
                    SetSwitch("sw-spawn-on", draft.EnableSpawning);
                    SetSlider("sl-spawn-mult", (int)Math.Round(draft.SpawnRateMultiplier * 100f), 0, 300, 10, "%");
                    SetSlider("sl-wg-mult", (int)Math.Round(draft.WorldgenSpawnMultiplier * 100f), 0, 300, 10, "%");
                    SetSlider("sl-rt-mult", (int)Math.Round(draft.RuntimeSpawnMultiplier * 100f), 0, 300, 10, "%");
                    SetSlider("sl-cap", draft.MaxGlobalAetherkinRuntimeCap, 0, 60, 2, " max");
                    SetSwitch("sw-juv", draft.AllowJuvenileSpawns);
                    SetSwitch("sw-dragons", draft.AllowDragonSpawns);
                    SetSlider("sl-rarecoat", (int)Math.Round(draft.RareCoatChance * 100f), 0, 50, 1, "%");
                    break;

                case 1:
                    SetSwitch("sw-ride", draft.AllowRiding);
                    SetSwitch("sw-fly", draft.AllowFlyingMounts);
                    SetSwitch("sw-land", draft.AllowLandMounts);
                    SetSwitch("sw-bond", draft.RequireBondToRide);
                    SetTenthSlider("sl-reach", (int)Math.Round(draft.MaxMountDistanceBlocks * 10f), 20, 120, 5, " blocks");
                    SetSlider("sl-speed", (int)Math.Round(draft.MountSpeedMultiplier * 100f), 50, 200, 5, "%");
                    SetSwitch("sw-mattack", draft.AllowRiderMountAttack);
                    SetTenthSlider("sl-mcd", (int)Math.Round(draft.RiderMeleeCooldownSeconds * 10f), 6, 100, 2, "s");
                    SetSlider("sl-acd", (int)Math.Round(draft.RiderAttackCooldownSeconds), 2, 30, 1, "s");
                    SetSwitch("sw-mpvp", draft.AllowMountAttackPvP);
                    break;

                case 2:
                    foreach (var sp in AetherkinConfig.RideableSpecies)
                    {
                        bool val = !draft.RideableSpeciesEnabled.TryGetValue(sp.Code, out bool on) || on;
                        SetSwitch("sw-m-" + sp.Code, val);
                    }
                    break;

                case 3:
                    int perPage = 18;
                    int start = speciesPage * perPage;
                    int end = Math.Min(AetherkinConfig.AllSpecies.Length, start + perPage);
                    for (int i = start; i < end; i++)
                    {
                        var sp = AetherkinConfig.AllSpecies[i];
                        bool val = !draft.SpeciesSpawningEnabled.TryGetValue(sp.Code, out bool on) || on;
                        SetSwitch("sw-s-" + sp.Code, val);
                    }
                    break;

                case 4:
                    SetSlider("sl-trust", (int)Math.Round(draft.TrustGainMultiplier * 100f), 25, 500, 25, "%");
                    SetSlider("sl-growth", (int)Math.Round(draft.GrowthSpeedMultiplier * 100f), 0, 500, 25, "%");
                    SetSwitch("sw-indet", draft.EnableIndeterminateDragonGrowth);
                    SetSwitch("sw-breed", draft.EnableBreeding);
                    SetSwitch("sw-inherit", draft.EnableRareCoatInheritance);
                    SetSwitch("sw-perks", draft.EnableEthicalPerks);
                    SetSwitch("sw-retal", draft.EnableNaturalElementalRetaliation);
                    SetSwitch("sw-weather", draft.EnableCreatureWeatherEffects);
                    SetSwitch("sw-vocals", draft.EnableVocalizations);
                    SetSwitch("sw-sleep", draft.EnableFlyerSleep);
                    break;
            }
        }

        static void AddToggleRow(GuiComposer compo, string key, string label, bool current, Action<bool> onChanged,
            double x, double y, double labelW, double switchX, CairoFont font, double switchSize = 26)
        {
            compo.AddStaticText(label, font, ElementBounds.Fixed(x, y + 3, labelW, 24));
            compo.AddSwitch(onChanged, ElementBounds.Fixed(switchX, y, switchSize, switchSize), key, switchSize, 4);
        }

        static void AddPercentSliderRow(GuiComposer compo, string key, string label, float value, int min, int max, int step,
            Action<int> onChanged, double x, double y, double labelW, double sliderX, double sliderW, CairoFont font)
        {
            compo.AddStaticText(label, font, ElementBounds.Fixed(x, y + 3, labelW, 24));
            compo.AddSlider(v => { onChanged(v); return true; }, ElementBounds.Fixed(sliderX, y + 2, sliderW, 24), key);
        }

        static void AddIntSliderRow(GuiComposer compo, string key, string label, int value, int min, int max, int step, string unit,
            Action<int> onChanged, double x, double y, double labelW, double sliderX, double sliderW, CairoFont font)
        {
            compo.AddStaticText(label, font, ElementBounds.Fixed(x, y + 3, labelW, 24));
            compo.AddSlider(v => { onChanged(v); return true; }, ElementBounds.Fixed(sliderX, y + 2, sliderW, 24), key);
        }

        static void AddTenthSliderRow(GuiComposer compo, string key, string label, float value, int minTenths, int maxTenths, int stepTenths, string unit,
            Action<int> onChanged, double x, double y, double labelW, double sliderX, double sliderW, CairoFont font)
        {
            compo.AddStaticText(label, font, ElementBounds.Fixed(x, y + 3, labelW, 24));
            compo.AddSlider(v => { onChanged(v); return true; }, ElementBounds.Fixed(sliderX, y + 2, sliderW, 24), key);
        }

        void SetSwitch(string key, bool on)
        {
            var sw = SingleComposer?.GetSwitch(key);
            if (sw != null) sw.SetValue(on);
        }

        void SetSlider(string key, int val, int min, int max, int step, string unit)
        {
            var sl = SingleComposer?.GetSlider(key);
            if (sl != null)
            {
                sl.SetValues(Math.Clamp(val, min, max), min, max, step, unit);
            }
        }

        void SetTenthSlider(string key, int valTenths, int minTenths, int maxTenths, int stepTenths, string unit)
        {
            var sl = SingleComposer?.GetSlider(key);
            if (sl != null)
            {
                sl.SetValues(Math.Clamp(valTenths, minTenths, maxTenths), minTenths, maxTenths, stepTenths, "");
                sl.OnSliderTooltip = v => $"{v / 10.0:0.0}{unit}";
            }
        }

        void OnTabSelected(int tabIndex)
        {
            if (tabIndex == activeTab) return;
            activeTab = tabIndex;
            ComposeDialog();
        }

        bool OnResetDefaults()
        {
            draft = AetherkinConfig.CreateDefault();
            ComposeDialog();
            return true;
        }

        bool OnSaveAndApply()
        {
            bool sentToServer = sync.SendClientConfigUpdate(draft.Clone());
            if (!sentToServer)
            {
                capi.ShowChatMessage("[Aetherkin] Configuration saved locally.");
            }
            TryClose();
            return true;
        }

        public override void Dispose()
        {
            SingleComposer?.Dispose();
            base.Dispose();
        }
    }
}
