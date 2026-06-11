using HarmonyLib;
using SCPlus.patch.hierarchy;
using SCPlus.patch.lang;
using SCPlus.plugin;
using UnityEngine;

namespace SCPlus.patch.tech
{
    [HarmonyPatch]
    internal static class TechUnrestrict
    {
        [HarmonyPatch(typeof(TechManagementScreen), nameof(TechManagementScreen.Initialise))]
        private static class Initialise
        {
            private static void Postfix(TechManagementScreen __instance)
            {
                if (!Config.liftTechTypeCheck.Value)
                {
                    return;
                }

                foreach (var diseaseObject in __instance.diseaseObjects)
                {
                    diseaseObject.allTypes = true;
                }

                GameObject template = null;
                foreach (var setter in __instance.gameObject.GetComponentsInChildren<StringListSetter>())
                {
                    if (setter.name.ToLowerInvariant().Contains("unlock_aa"))
                    {
                        GameObject.Destroy(setter.gameObject);
                        template = setter.gameObject;

                        __instance.variableSetters.Remove(setter);

                        foreach (var diseaseObject in __instance.diseaseObjects)
                        {
                            diseaseObject.gameObjects.Remove(setter.gameObject);
                        }
                    }
                }

                __instance.aaRemoveButtons.Clear();

                if (template != null)
                {
                    var new_dropdown = GameObject.Instantiate(template);
                    new_dropdown.name = "300 - SCPlus_ActiveAbility";
                    new_dropdown.SetActive(true);
                    new_dropdown.transform.SetParent(template.transform.parent, false);
                    new_dropdown.transform.localPosition = template.transform.localPosition;
                    new_dropdown.transform.localRotation = template.transform.localRotation;
                    new_dropdown.transform.localScale = template.transform.localScale;

                    var setter = new_dropdown.GetComponent<StringListSetter>();
                    setter.list.Clear();
                    setter.list.AddElement("UI_None", value: "0");
                    setter.list.CreateNameListFromEnum(typeof(SCPlus_AbilityTypeDummy), "SCPlus_UI_AA_");
                    __instance.variableSetters.Add(setter);
                    setter.enabled = true;

                    if (!HierarchyHelper.TryFindComponent<UIDropdownPopupList>(new_dropdown.transform, out var list)
                        || !HierarchyHelper.TryFindWithLogging(list.transform, "Remove_Button", out var remove_transform))
                    {
                        return;
                    }

                    var remove_button = remove_transform.GetComponent<UIButton>();
                    EventDelegate.Add(remove_button.onClick, () =>
                    {
                        setter.list.SetByValue("0");
                    });
                }

                LanguageRegister.InitLiftTechTypeCheck();
            }
        }
    }
}
