using MelonLoader;

namespace WarmFishingHoles
{
    internal class WarmFishingHolesMod : MelonMod
    {
        internal static bool Enabled => Settings.settings != null && Settings.settings.Enabled;

        public override void OnInitializeMelon()
        {
            Settings.OnLoad();
        }

        internal static void Debug(string message)
        {
            if (Settings.settings != null && Settings.settings.Debug)
                MelonLogger.Msg(message);
        }
    }
}
