using HarmonyLib;
using SCPlus.patch.lang;
using SCPlus.plugin;

namespace SCPlus.patch.game
{
    internal static class DiseaseColorsExpose
    {
        private static void Register(CScenarioScreen screen)
        {
#if USE_32_COMPAT
            Plugin.LogWarning($"Cannot apply {nameof(DiseaseColorsExpose)}, for the mod has been built on the 32-bit compatibility patch.");
#else
            UIDropdownPopupList dropdown;

            if (screen.colourObjects == null
                || (dropdown = screen.colourObjects.GetComponentInChildren<UIDropdownPopupList>()) == null
                || dropdown.elements == null)
            {
                Plugin.LogError($"Could not run patch: {nameof(Config.exposeMoreDiseaseColors)}");
                return;
            }

            Util.AddElementsSafe(dropdown, new("DiseaseColor_Pink", "pink", true), new("DiseaseColor_Xenolith", "xenolith", true));
#endif
        }

        [HarmonyPatch(typeof(CScenarioScreen), nameof(CScenarioScreen.Initialise))]
        private static class Patch
        {
            private static void Postfix(CScenarioScreen __instance)
            {
                if (!Config.exposeMoreDiseaseColors.Value)
                {
                    return;
                }

                Register(__instance);
                LanguageRegister.InitExposeDiseaseColors();
            }
        }
    }
}
