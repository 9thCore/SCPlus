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
            
        }
    }
}
