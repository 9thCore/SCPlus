using HarmonyLib;
using SCPlus.general;
using SCPlus.plugin.func.lang;

namespace SCPlus.plugin.patch.disease.disease_colors
{
    internal static class Patch_CScenarioScreen
    {
        [HarmonyPatch(typeof(CScenarioScreen), nameof(Initialise))]
        private static class Initialise
        {
            private static void Postfix(CScenarioScreen __instance)
            {
                LanguageRegister.InitExposeDiseaseColors();

                UIDropdownPopupList dropdown;

                if (__instance.colourObjects == null
                    || (dropdown = __instance.colourObjects.GetComponentInChildren<UIDropdownPopupList>()) == null
                    || dropdown.elements == null)
                {
                    Plugin.LogError($"Could not run patch: {nameof(Config.exposeMoreDiseaseColors)}");
                    return;
                }

                Util.AddElementsSafe(dropdown, new("DiseaseColor_Pink", "pink", true), new("DiseaseColor_Xenolith", "xenolith", true));
            }
        }
    }
}
