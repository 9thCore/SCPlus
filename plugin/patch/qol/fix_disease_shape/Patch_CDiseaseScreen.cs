using HarmonyLib;
using SCPlus.general;
using SCPlus.plugin.func.lang;
using System;
using UnityEngine;

namespace SCPlus.plugin.patch.qol.fix_disease_shape
{
    internal static class Patch_CDiseaseScreen
    {
        [HarmonyPatch(typeof(CDiseaseScreen), nameof(Initialise))]
        private static class Initialise
        {
            private static void Postfix(CDiseaseScreen __instance)
            {
#if (USE_32_COMPAT)
            Plugin.LogWarning($"Cannot apply {nameof(DiseaseShapeFix)}, for the mod has been built on the 32-bit compatibility patch.");
#else
                if (__instance.DiseaseModelTypeList == null
                    || __instance.DiseaseModelTypeList.elements == null)
                {
                    Plugin.LogError($"Could not run patch: {nameof(Config.diseaseShapeNameFix)}");
                    return;
                }

                UIDropdownPopupElement tutorialElement = __instance.DiseaseModelTypeList.elements.Find(
                    element => Enum.TryParse(element.Value, true, out Disease.EDiseaseType type) && type == Disease.EDiseaseType.TUTORIAL);
                if (__instance.DiseaseModelTypeList.elements.Contains(tutorialElement))
                {
                    __instance.DiseaseModelTypeList.elements.Remove(tutorialElement);
                    GameObject.Destroy(tutorialElement.gameObject);
                }

                foreach (UIDropdownPopupElement element in __instance.DiseaseModelTypeList.elements)
                {
                    if (!Enum.TryParse(element.Value, true, out Disease.EDiseaseType type))
                    {
                        Plugin.LogWarning($"{nameof(Config.diseaseShapeNameFix)}: element {element} [{element.Value}] is not part of the enum");
                        continue;
                    }

                    int ordinal = (int)type;
                    element.gameObject.name = $"{ordinal:D4}_{element.gameObject.name}_{LanguageRegister.SCPLUS_TRANSLATION_KEY}";
                }
#endif
            }
        }
    }
}
