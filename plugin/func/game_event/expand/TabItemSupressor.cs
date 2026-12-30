using HarmonyLib;
using UnityEngine;

namespace SCPlus.plugin.func.game_event.expand
{
    [HarmonyPatch]
    internal class TabItemSupressor : MonoBehaviour
    {
        [HarmonyPatch(typeof(TabItem))]
        internal static class TabItemPatch
        {
            
        }
    }
}
