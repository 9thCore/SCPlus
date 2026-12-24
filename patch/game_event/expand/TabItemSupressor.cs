using HarmonyLib;
using UnityEngine;

namespace SCPlus.patch.game_event.expand
{
    [HarmonyPatch]
    internal class TabItemSupressor : MonoBehaviour
    {
        [HarmonyPatch(typeof(TabItem))]
        internal static class TabItemPatch
        {
            [HarmonyPatch(nameof(TabItem.AddEventDelegates))]
            [HarmonyPrefix]
            private static bool Patch(TabItem __instance)
            {
                return !__instance.TryGetComponent<TabItemSupressor>(out _);
            }
        }
    }
}
