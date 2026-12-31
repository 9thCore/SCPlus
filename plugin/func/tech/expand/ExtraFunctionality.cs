using SCPlus.general;
using SCPlus.general.access;
using SCPlus.plugin.func.game;
using SCPlus.plugin.func.game_event.expand.tech_overlay;
using SCPlus.plugin.func.lang;
using SCPlus.plugin.func.tech.expand.tech_overlay;
using System;
using UnityEngine;

namespace SCPlus.plugin.func.tech.expand
{
    internal partial class ExtraFunctionality
    {
        internal static void Register(TechManagementScreen screen)
        {
            if (!HierarchyHelper.TryFindWithLogging(screen.transform, "Anchor Right", out Transform anchor)
                || !HierarchyHelper.TryFindWithLogging(anchor, "Bottom", out Transform bottom)
                || !HierarchyHelper.TryFindComponentWithLogging(bottom, out UIPanel bottomPanel)
                || !HierarchyHelper.TryFindWithLogging(bottomPanel.transform, "Table", out Transform bottomTable)
                || !HierarchyHelper.TryFindComponentWithLogging(bottomTable, out UITable bottomTableComponent)
                || !HierarchyHelper.TryFindWithLogging(bottomTable, "45_Header_Tech_Tree", out Transform techTreeHeader)
                || !HierarchyHelper.TryFindComponentWithLogging(techTreeHeader, out UIToggledObjects techTreeHeaderToggle)
                || !HierarchyHelper.TryFindWithLogging(bottomTable, "40_Advanced_Settings_Header", out Transform advancedSettingsHeader)
                || !HierarchyHelper.TryFindComponentWithLogging(advancedSettingsHeader, out UIToggledObjects advancedSettingsHeaderToggle)
                || !HierarchyHelper.TryFindComponentWithLogging(bottomTable, out StringSetter stringSetter)
                || !HierarchyHelper.TryFindComponentWithLogging(bottomTable, out BoolToIntSetter boolToIntSetter)
                || !HierarchyHelper.TryFindComponentWithLogging(bottomTable, out ListSetter listSetter))
            {
                return;
            }

            try
            {
#if (USE_32_COMPAT)
            Plugin.LogWarning($"Could not create tech lock variable, because the mod is on the 32-bit compatibility patch. Switch to the 64-bit Plague Inc build and 64-bit version of the mod to use it.");
#else
                CreateSetter(
                    bottomTableComponent,
                    boolToIntSetter,
                    "EventLocked",
                    "eventLocked",
                    $"40D_{LanguageRegister.SCPLUS_TRANSLATION_KEY}_EventLocked",
                    advancedSettingsHeaderToggle);

                CreateSetter(
                    bottomTableComponent,
                    boolToIntSetter,
                    "PadLocked",
                    "padlocked",
                    $"40E_{LanguageRegister.SCPLUS_TRANSLATION_KEY}_PadLocked",
                    advancedSettingsHeaderToggle);

                if (TryCreateAccessScreen(screen, "ApplyPadlockID", IAccess<Technology, string>.Field("applyPadlockId"), out CTechAccessOverlay padlock))
                {
                    CreateButton(
                        bottomTableComponent,
                        listSetter,
                        "ApplyPadlockID",
                        () =>
                        {
                            CUIManager.instance.ShowOverlay(padlock);
                        },
                        $"40F_{LanguageRegister.SCPLUS_TRANSLATION_KEY}_ApplyPadlockID",
                        advancedSettingsHeaderToggle);
                }

                if (TryCreateAccessScreen(screen, "ApplyDevolveID", IAccess<Technology, string>.Field("applyDevolveIds"), out CTechAccessOverlay devolve))
                {
                    CreateButton(
                        bottomTableComponent,
                        listSetter,
                        "ApplyDevolveID",
                        () =>
                        {
                            CUIManager.instance.ShowOverlay(devolve);
                        },
                        $"40G_{LanguageRegister.SCPLUS_TRANSLATION_KEY}_ApplyDevolveID",
                        advancedSettingsHeaderToggle);
                }

                CreateSetter(
                    bottomTableComponent,
                    boolToIntSetter,
                    "SkipIncreaseTypeCost",
                    "skipIncreaseTypeCost",
                    $"40H_{LanguageRegister.SCPLUS_TRANSLATION_KEY}_SkipIncreaseTypeCost",
                    advancedSettingsHeaderToggle);
#endif

                if (Config.replaceTraitRequirement.Value)
                {
                    ReplaceTechRequirements(screen, techTreeHeaderToggle, bottomTableComponent, listSetter);
                }
            } catch (Exception ex)
            {
                Plugin.LogError($"Caught error while creating {nameof(tech)}.{nameof(ExtraFunctionality)}: {ex}");
                return;
            }
        }

        private static void ReplaceTechRequirements(TechManagementScreen screen, UIToggledObjects techTreeHeader, UITable table, ListSetter listSetter)
        {
            if (!HierarchyHelper.TryFindWithLogging(table.transform, "45A_Tech_Tree_Dependency", out Transform dependencies)
                || !TryCreateRequirementScreen(screen, "", out CTechRequirementOverlay requirementOverlay)
                || !TryCreateRequirementScreen(screen, "Not", out CTechRequirementNotOverlay requirementNotOverlay))
            {
                Plugin.LogError($"Could not replace tech requirements");
                return;
            }

            GameObject additionalLayer = new()
            {
                name = $"{LanguageRegister.SCPLUS_TRANSLATION_KEY}_{nameof(Config.replaceTraitRequirement)}_ADDITIONAL_LAYER"
            };
            additionalLayer.transform.SetParent(table.transform);
            dependencies.transform.SetParent(additionalLayer.transform);
            additionalLayer.SetActive(false);

            CreateButton(
                table,
                listSetter,
                "Requirement",
                () =>
                {
                    CUIManager.instance.ShowOverlay(requirementOverlay);
                },
                "45A_Tech_Requirements",
                techTreeHeader);

            CreateButton(
                table,
                listSetter,
                "RequirementNot",
                () =>
                {
                    CUIManager.instance.ShowOverlay(requirementNotOverlay);
                },
                "45B_Tech_Requirements_Not",
                techTreeHeader);
        }

        private static GameObject CreateButton(UITable uiTable, ListSetter listSetter, string internalName, EventDelegate.Callback callback, string name, UIToggledObjects uiToggle)
        {
            GameObject result = SetterHelper.CreateButton(uiTable, listSetter, LanguageRegister.LocalizationKey.TechExtraFunc, internalName, callback);
            result.name = name;

            if (!HierarchyHelper.TryFindWithLogging(result.transform, "Remove_Button", out Transform removeButton))
            {
                return result;
            }

            uiToggle.activate.Add(result);
            removeButton.localPosition = BUTTON_POSITION;

            return result;
        }

        private static GameObject CreateSetter(UITable uiTable, BoolToIntSetter template, string internalName, string variable, string name, UIToggledObjects uiToggle)
        {
            GameObject setter = SetterHelper.CreateBoolSetter(uiTable, template, LanguageRegister.LocalizationKey.TechExtraFunc, internalName, variable, false);
            setter.name = name;

            if (!HierarchyHelper.TryFindComponentWithLogging(setter.transform, out ToggleSelector selector)
                || !HierarchyHelper.TryFindWithLogging(selector.transform, "Toggle_No", out Transform toggleNo)
                || !HierarchyHelper.TryFindComponentWithLogging(toggleNo, out UIToggle uiToggleNo)
                || !HierarchyHelper.TryFindWithLogging(selector.transform, "Toggle_Yes", out Transform toggleYes)
                || !HierarchyHelper.TryFindComponentWithLogging(toggleYes, out UIToggle uiToggleYes))
            {
                return setter;
            }

            uiToggle.activate.Add(setter);

            HierarchyHelper.SwitchComponentWithSuper(true, false, setter.GetComponent<BoolToIntSetter>(), out BoolSetter _);

            uiToggleNo.group = toggleGroup;
            uiToggleYes.group = toggleGroup;
            toggleGroup++;

            return setter;
        }

        private static bool TryCreateRequirementScreen<T>(TechManagementScreen screen, string suffix, out T overlay) where T : CTechRequirementOverlay
            => TryCreateArbitraryScreen(screen, $"Requirement{suffix}", out overlay);

        private static bool TryCreateAccessScreen<T>(TechManagementScreen screen, string name,
            IAccess<Technology, string> access, out T overlay) where T : CTechAccessOverlay
        {
            if (!TryCreateArbitraryScreen(screen, name, out overlay)) return false;

            overlay.Set(access);
            return true;
        }

        private static bool TryCreateArbitraryScreen<T>(TechManagementScreen screen, string name, out T overlay) where T : CTechArbitraryOverlay
        {
            if (!TryCreateScreen(name, out overlay))
            {
                return false;
            }

            overlay.screen = screen;
            return true;
        }

        private static bool TryCreateScreen<T>(string name, out T overlay) where T : CTechSelectionOverlay
        {
            if (!SetterHelper.TryCreateTechScreen(LanguageRegister.LocalizationKey.TechExtraFunc, name, out overlay))
            {
                return false;
            }

            return true;
        }

        // Presumably, this should be high enough to where there arent issues LOL
        private static int toggleGroup = 10000000;
        private static readonly Vector3 BUTTON_POSITION = new(1600f, 0f, 0f);
    }
}
