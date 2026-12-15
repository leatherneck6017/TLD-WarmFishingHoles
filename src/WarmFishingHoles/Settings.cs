using System;
using System.IO;
using System.Reflection;
using ModSettings;

namespace WarmFishingHoles
{
    internal class WarmSettings : JsonModSettings
    {
        // keep the json next to the dll in Mods/WarmFishingHoles instead of the Mods root
        public WarmSettings() : base(Path.Combine("WarmFishingHoles", "WarmFishingHoles")) { }

        [Section("Warm Holes")]
        [Name("Enabled")]
        [Description("Keeps ice fishing holes from freezing over while a heat source is close enough to them. Tip-ups count too.")]
        public bool Enabled = true;

        [Name("Heat sources")]
        [Description("Any heat source counts: fires, stoves and heaters. Fires only leaves the others out.")]
        [Choice("Any heat source", "Fires only")]
        public int HeatSources = 0;

        [Name("Minimum heat")]
        [Description("How many degrees the heat sources near a hole have to add together before the hole counts as warm.")]
        [Slider(1f, 50f, 50, NumberFormat = "{0,2:D} C")]
        public int MinHeat = 20;

        [Name("Maximum distance")]
        [Description("Only heat sources this close to the hole count. Ones farther away are ignored, however hot they are.")]
        [Slider(1f, 15f, 15, NumberFormat = "{0,2:D} M")]
        public int MaxDistance = 5;

        [Name("Mode")]
        [Description("Pause stops the ice from growing while it's warm. Thaw also melts the ice back while it's warm.")]
        [Choice("Pause", "Thaw")]
        public int Mode = 0;

        [Name("Thaw rate")]
        [Description("How much of a hole melts in one game hour when it's just warm enough. A bigger or closer fire melts it faster, up to three times this. Only used in Thaw mode.")]
        [Slider(5f, 100f, 20, NumberFormat = "{0,3:D}%")]
        public int ThawRate = 25;

        [Name("Debug log")]
        [Description("Writes a line to the MelonLoader log when a hole starts or stops being warm, and when a saved hole is caught up.")]
        public bool Debug = false;

        internal bool Thaw => Mode == 1;
        internal bool FiresOnly => HeatSources == 1;

        protected override void OnChange(FieldInfo field, object oldValue, object newValue)
        {
            if (field.Name == nameof(Mode))
            {
                RefreshFields((int)newValue == 1);
                RefreshGUI();
            }
        }

        internal void RefreshFields() => RefreshFields(Thaw);

        private void RefreshFields(bool thaw) => SetFieldVisible(nameof(ThawRate), thaw);
    }

    internal static class Settings
    {
        internal static WarmSettings settings;

        public static void OnLoad()
        {
            string dir = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, "WarmFishingHoles");
            Directory.CreateDirectory(dir);
            try
            {
                settings = new WarmSettings();
            }
            catch (Exception e)
            {
                // an unreadable json would leave us with no settings, so start fresh
                MelonLoader.MelonLogger.Warning("Couldn't read WarmFishingHoles.json, resetting to defaults: " + e.GetBaseException().Message);
                if (File.Exists(Path.Combine(dir, "WarmFishingHoles.json")))
                    File.Delete(Path.Combine(dir, "WarmFishingHoles.json"));
                settings = new WarmSettings();
            }
            settings.AddToModSettings("WARM FISHING HOLES");
            settings.RefreshFields();
        }

        // ModSettings reverts unconfirmed fields when the menu closes without calling OnChange,
        // so the thaw rate's visibility is set again whenever the page opens. SetMenuVisible is internal, hence the name patch.
        [HarmonyLib.HarmonyPatch(typeof(ModSettingsBase), "SetMenuVisible")]
        private static class SettingsMenuVisiblePatch
        {
            private static void Postfix(ModSettingsBase __instance)
            {
                if (settings != null && ReferenceEquals(__instance, settings))
                    settings.RefreshFields();
            }
        }
    }
}
