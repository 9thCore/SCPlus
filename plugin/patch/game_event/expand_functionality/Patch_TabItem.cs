using HarmonyLib;
using SCPlus.plugin.func.game_event.expand;

namespace SCPlus.plugin.patch.game_event.expand_functionality
{
    internal static class Patch_TabItem
    {
        [HarmonyPatch(typeof(TabItem), nameof(AddEventDelegates))]
        private static class AddEventDelegates
        {
            private static bool Prefix(TabItem __instance) => !__instance.TryGetComponent<TabItemSupressor>(out _);
        }
    }
}
