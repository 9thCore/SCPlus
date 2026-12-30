using HarmonyLib;
using SCPlus.general;
using SCPlus.plugin.func.game_event.per_country;

namespace SCPlus.plugin.patch.game_event.per_country
{
    internal static class Patch_CEventScreen
    {
        [HarmonyPatch(typeof(CEventScreen), nameof(CurrentEventIsLocal))]
        private static class CurrentEventIsLocal
        {
            private static void Postfix(CEventScreen __instance, ref bool __result)
            {
                __result = __result || PerCountryFunctionality.perCountryEvents.Contains(__instance.currentEvent);
            }
        }

        [HarmonyPatch(typeof(CEventScreen), nameof(Initialise))]
        private static class Initialise
        {
            private static void Postfix()
            {
                PerCountryFunctionality.Register();
            }
        }
    }
}
