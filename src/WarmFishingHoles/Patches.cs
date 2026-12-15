using HarmonyLib;
using Il2Cpp;
using UnityEngine;

namespace WarmFishingHoles
{
    internal static class Patches
    {
        static readonly HashSet<int> warm = new();

        // Idle and tip-up holes both freeze in here, from the frame's share of game time
        [HarmonyPatch(typeof(IceFishingHole), "Update")]
        private static class UpdatePatch
        {
            private static void Prefix(IceFishingHole __instance, out bool __state)
            {
                __state = false;
                // somebody else (Homestead while it builds a hole) has the freeze paused, so leave it be
                if (!WarmFishingHolesMod.Enabled || GameManager.m_IsPaused || GameManager.s_IsGameplaySuspended || __instance.PauseFreezing)
                    return;
                var s = Settings.settings;
                // a frozen-over hole the player cut is removed by the game, let it be
                if (!s.Thaw && __instance.m_FrozenPercent >= 100)
                    return;
                float minutes = GameManager.GetTimeOfDayComponent().GetTODMinutes(Time.deltaTime);
                float warmMinutes = Warmth.WarmMinutes(__instance.transform.position, minutes, true, out float heat);
                Note(__instance, warmMinutes > 0f);
                if (warmMinutes <= 0f)
                    return;
                if (s.Thaw && __instance.NormalizedFrozen > 0f)
                    __instance.SetNormalizedFrozen(__instance.NormalizedFrozen - warmMinutes / 60f * Warmth.ThawPerHour(heat));
                // the fire died partway through a long frame: the rest of it freezes as normal
                if (warmMinutes < minutes)
                    __instance.UpdateFrozenState(minutes - warmMinutes);
                __instance.PauseFreezing = true;
                __state = true;
            }

            private static void Postfix(IceFishingHole __instance, bool __state)
            {
                if (__state)
                    __instance.PauseFreezing = false;
            }
        }

        // The game freezes a saved hole for the whole time you were away. Fires are already back by now,
        // so a source that's still going was going the whole time. One that burned out while you were away
        // isn't known any more, so that time freezes as normal.
        [HarmonyPatch(typeof(IceFishingHole), "Deserialize")]
        private static class DeserializePatch
        {
            private static void Prefix(IceFishingHole __instance, IceFishingHoleSaveData saveData, out bool __state)
            {
                __state = false;
                if (!WarmFishingHolesMod.Enabled || __instance.PauseFreezing)
                    return;
                float away = (GameManager.GetTimeOfDayComponent().GetHoursPlayedNotPaused() - saveData.m_HoursPlayed) * 60f;
                if (away <= 0f || Warmth.WarmMinutes(saveData.m_Position, away, false, out float heat) <= 0f)
                    return;
                var s = Settings.settings;
                if (s.Thaw)
                    // we can't know the heat while you were away, so melt at the speed the heat gives right now
                    saveData.m_NormalizedFrozen = Mathf.Max(0f, saveData.m_NormalizedFrozen - away / 60f * Warmth.ThawPerHour(heat));
                // paused, the game skips its freezing for the whole time away
                __instance.PauseFreezing = true;
                __state = true;
                WarmFishingHolesMod.Debug($"Hole at {saveData.m_Position} was warm for the {away:0} minutes you were away");
            }

            private static void Postfix(IceFishingHole __instance, bool __state)
            {
                if (__state)
                    __instance.PauseFreezing = false;
            }
        }

        static void Note(IceFishingHole hole, bool isWarm)
        {
            if (isWarm ? warm.Add(hole.GetInstanceID()) : warm.Remove(hole.GetInstanceID()))
                WarmFishingHolesMod.Debug($"Hole at {hole.transform.position} is {(isWarm ? "warm, its ice is held" : "cold again")}");
        }
    }
}
