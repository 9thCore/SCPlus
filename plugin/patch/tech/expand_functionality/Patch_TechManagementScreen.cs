using HarmonyLib;
using SCPlus.plugin.func.tech.expand;

namespace SCPlus.plugin.patch.tech.expand_functionality
{
    internal static class Patch_TechManagementScreen
    {
        [HarmonyPatch(typeof(TechManagementScreen), nameof(Initialise))]
        private static class Initialise
        {
            private static void Prefix(TechManagementScreen __instance)
            {
                ExtraFunctionality.Register(__instance);
            }
        }

        [HarmonyPatch(typeof(TechManagementScreen), nameof(UpdateRequirementsFromData))]
        private static class UpdateRequirementsFromData
        {
            private static bool Prefix() => false;
        }
    }
}
