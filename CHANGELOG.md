# Changelog

## [1.0.0] - 18-Dec-26

- First version of Warm Fishing Holes: ice fishing holes stop freezing over while a heat source is burning close to them.
- Works for idle holes and holes with a tip-up out. Any heat source counts by default (fires, stoves and heaters), or you can limit it to fires.
- A hole is warm when the heat sources within the maximum distance (5 m by default) add up to the minimum heat (20 C by default).
- Pause mode stops the ice from growing while the hole is warm. Thaw mode also melts it back.
- In Thaw mode, melt speed scales with the heat at the hole. At the minimum heat it melts at the thaw rate (25% per game hour by default), and a bigger or closer fire melts the hole faster, up to three times that rate.
- Time passing is handled: if a fire runs out of fuel during a long sleep or wait, the hole only stays warm until it does.
- A saved hole that's next to a source that's still going when you come back stayed warm the whole time you were away. A fire that burned out while you were away isn't counted, so the hole freezes as normal for that time.
- Leaves the game's own freeze rates alone, so it works with Homestead's fishing huts.
- Settings live in OPTIONS > MOD SETTINGS > WARM FISHING HOLES and are saved to `Mods/WarmFishingHoles/WarmFishingHoles.json` (requires ModSettings).
