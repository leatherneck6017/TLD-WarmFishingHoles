using Il2Cpp;
using UnityEngine;

namespace WarmFishingHoles
{
    internal static class Warmth
    {
        static readonly List<(float heat, float life)> near = new();

        // How many of the next `minutes` the spot stays warm enough. With `fuel` on, a fire only
        // counts until it runs out of fuel; off, every source counts for the whole time.
        internal static float WarmMinutes(Vector3 spot, float minutes, bool fuel)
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
                float heat = hs.GetTempIncrease(spot);
                if (heat <= 0f)
                    continue;
                var fire = hs.GetComponentInParent<Fire>();
                if (fire == null && s.FiresOnly)
                    continue;
                float life = fuel && fire != null && !fire.m_IsPerpetual ? fire.GetRemainingLifeTimeHours() * 60f : float.PositiveInfinity;
                near.Add((heat, life));
                total += heat;
            }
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
    }
}
