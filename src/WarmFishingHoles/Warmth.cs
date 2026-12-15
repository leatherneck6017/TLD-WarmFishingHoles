using Il2Cpp;
using UnityEngine;

namespace WarmFishingHoles
{
    internal static class Warmth
    {
        static readonly List<(float heat, float life)> near = new();

        // How many of the next `minutes` the spot stays warm enough. With `fuel` on, a fire only
        // counts until it runs out of fuel; off, every source counts for the whole time.
        // heat is what the nearby sources add up to at the spot right now, in degrees.
        internal static float WarmMinutes(Vector3 spot, float minutes, bool fuel, out float heat)
        {
            var s = Settings.settings;
            var all = GameManager.GetHeatSourceManagerComponent().m_HeatSources;
            near.Clear();
            float total = 0f;
            for (int i = 0; i < all.Count; i++)
            {
                var hs = all[i];
                if (hs == null || Vector3.Distance(hs.transform.position, spot) > s.MaxDistance)
                    continue;
                float h = hs.GetTempIncrease(spot);
                if (h <= 0f)
                    continue;
                var fire = hs.GetComponentInParent<Fire>();
                if (fire == null && s.FiresOnly)
                    continue;
                float life = fuel && fire != null && !fire.m_IsPerpetual ? fire.GetRemainingLifeTimeHours() * 60f : float.PositiveInfinity;
                near.Add((h, life));
                total += h;
            }
            heat = total;
            if (total < s.MinHeat)
                return 0f;
            // the soonest to burn out go first; the spot is warm until the rest can't make the minimum
            near.Sort((a, b) => a.life.CompareTo(b.life));
            foreach (var n in near)
            {
                total -= n.heat;
                if (total < s.MinHeat)
                    return Math.Min(minutes, n.life);
            }
            return minutes;
        }

        // Melt speed is the thaw rate times how warm the hole is compared to the minimum heat,
        // so a hole that just counts as warm melts at the set rate. Kept between a quarter and
        // three times the set rate.
        internal static float ThawPerHour(float heat)
        {
            var s = Settings.settings;
            return s.ThawRate / 100f * Mathf.Clamp(heat / s.MinHeat, 0.25f, 3f);
        }
    }
}
