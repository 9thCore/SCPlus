using HarmonyLib;
using SCPlus.patch.lang;
using SCPlus.plugin;
using System.Collections;
using UnityEngine;

namespace SCPlus.patch.game
{
    internal static class DiseaseColorsExpose
    {
        private static void Register(CScenarioScreen screen)
        {
            UIDropdownPopupList dropdown;

            if (screen.colourObjects == null
                || (dropdown = screen.colourObjects.GetComponentInChildren<UIDropdownPopupList>()) == null
                || dropdown.elements == null)
            {
                Plugin.LogError($"Could not run patch: {nameof(Config.exposeMoreDiseaseColors)}");
                return;
            }

            Util.AddElementsSafe(dropdown, new("DiseaseColor_Pink", "pink", true), new("DiseaseColor_Xenolith", "xenolith", true));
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
