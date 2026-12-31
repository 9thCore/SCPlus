using HarmonyLib;
using SCPlus.general;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SCPlus.general.access;
using SCPlus.plugin.func.game;
using SCPlus.plugin.func.game_event.expand.expression_editor;
using SCPlus.plugin.func.game_event.expand.tech_overlay;
using SCPlus.plugin.func.lang;

namespace SCPlus.plugin.func.game_event.expand
{
    internal static partial class ExtraFunctionality
    {
        internal static void Register()
        {
            if (!SetterHelper.EventScreenExists()
                || !HierarchyHelper.TryFindWithLogging(SetterHelper.eventScreen.transform, "Edit_Outcome_Tab", out var addOutcomeListRoot)
                || !addOutcomeListRoot.TryGetComponent(out ExpressionMenu menu)
                || !HierarchyHelper.TryFindComponentWithLogging(addOutcomeListRoot, out UIStretchMultiple stretch)
                || !HierarchyHelper.TryFindWithLogging(addOutcomeListRoot, "Table_Position", out var addOutcomeList)
                || !addOutcomeList.TryGetComponent(out UITable table2)
                || !HierarchyHelper.TryFindComponentWithLogging(addOutcomeList, out UIButton buttonTemplate))
            {
                return;
            }

            var template = buttonTemplate.gameObject;

            if (!TryCreateTechRandomScreen(out mutateOverlay)
                || !TryCreateOverlayOutcomeButton(template, menu, table2, stretch, "evolve_random_tech", mutateOverlay, [EVOLVE_RANDOM_TECH_ID], out _))
            {
                Plugin.LogWarning("Could not create tech mutation outcome type");
            }

            if (TryCreateDelegateOutcomeButton(template, menu, table2, stretch, "evolve_tech", handle =>
            {
                handle.Save();
                handle.SyntaxTree = EvolveTech("");
                OnConfigureEvolveTech(handle);
            }, [EVOLVE_TECH_ID], out _))
            {
                evolveTechTrigger = SetterHelper.CreateDropdownLessTriggerList(SetterHelper.eventScreen.transform);
                evolveTechTrigger.name = "SCPLUS_EvolveTechTriggerList";
                evolveTechTrigger.list.transform.localPosition = new Vector3(1.3f, 33f, 0f);
            }
            else
            {
                Plugin.LogWarning("Could not create tech evolve outcome type");
            }

            if (!TryCreateDelegateOutcomeButton(template, menu, table2, stretch, "devolve_random_tech",
                handle =>
                {
                    TabManager.instance.CloseAllTabMenus();
                    handle.Save();
                    handle.SyntaxTree = DevolveRandomTech();
                }, [DEVOLVE_RANDOM_TECH_ID], out _))
            {
                Plugin.LogWarning("Could not create tech devolve outcome type");
            }

            if (!TryCreateTechLockScreen("Hide", HideTech, out hideOverlay)
                || !TryCreateOverlayOutcomeButton(template, menu, table2, stretch, "hide_tech", hideOverlay, [HIDE_TECH_ID], out _))
            {
                Plugin.LogWarning("Could not create tech hiding outcome type");
            }

            if (!TryCreateTechLockScreen("Lock", LockTech, out lockOverlay)
                || !TryCreateOverlayOutcomeButton(template, menu, table2, stretch, "lock_tech", lockOverlay, [LOCK_TECH_ID], out _))
            {
                Plugin.LogWarning("Could not create tech locking outcome type");
            }

            if (!TryCreateTransferPopulationOverlay(out transferPopulationOverlay)
                || !TryCreateOverlayOutcomeButton(template, menu, table2, stretch, "transfer_population", transferPopulationOverlay, null, out _))
            {
                Plugin.LogWarning("Could not create population transfer outcome type");
            }

            if (TryCreateDelegateOutcomeButton(template, menu, table2, stretch, "aa_make_available", handle =>
            {
                handle.Save();
                handle.SyntaxTree = AAMakeAvailable("");
                OnConfigureAAMakeAvailable(handle);
            }, [EVOLVE_TECH_ID], out _))
            {
                aaMakeAvailableTrigger = SetterHelper.CreateDropdownLessTriggerList(SetterHelper.eventScreen.transform);
                aaMakeAvailableTrigger.name = "SCPLUS_AAMakeAvailableTriggerList";
                aaMakeAvailableTrigger.list.transform.localPosition = new Vector3(1.3f, 33f, 0f);
            }
            else
            {
                Plugin.LogWarning("Could not create active ability outcome type");
            }
        }

        private static bool TryCreateOverlayOutcomeButton(GameObject template, ExpressionMenu menu, UITable table, UIStretchMultiple stretch,
            string label, HandleEditorOverlay overlay, string[] incompatibilities, out TabItem tabItem)
        {
            return TryCreateDelegateOutcomeButton(template, menu, table, stretch, label, handle =>
            {
                TabManager.instance.CloseAllTabMenus();
                handle.Save();
                handle.SyntaxTree = EventNode.Null;
                handle.OpenEditor(overlay);
            }, incompatibilities, out tabItem);
        }

        private static bool TryCreateDelegateOutcomeButton(GameObject template, ExpressionMenu menu, UITable table, UIStretchMultiple stretch,
            string label, Action<EffectHandle> @delegate, string[] incompatibilities, out TabItem tabItem)
        {
            if (!TryCreateOutcomeButton(template, menu, table, stretch, label, incompatibilities, out tabItem)
                || tabItem.button == null)
            {
                return false;
            }

            TabItem capture = tabItem;
            tabItem.RemoveEventDelegates();
            tabItem.button.onClick.Add(new EventDelegate(() => @delegate(capture.functionObject as EffectHandle)));
            tabItem.gameObject.AddComponent<TabItemSupressor>();

            return true;
        }

        private static bool TryCreateOutcomeButton(GameObject template, ExpressionMenu menu, UITable table, UIStretchMultiple stretch,
            string label, string[] incompatibilities, out TabItem tabItem)
        {
            var root = table.transform;
            var lastSprite = root.GetChild(root.childCount - 1).GetComponent<UISprite>();

            var instance = GameObject.Instantiate(template, root);
            instance.name = $"Button_{root.childCount:D2}_SCPLUS_{label}";

            var text = instance.transform.Find("Text");
            text.GetComponent<UILabel>().text = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, label);

            tabItem = instance.GetComponent<TabItem>();
            tabItem.requireChanges = false;
            tabItem.requireScenario = false;
            menu.items.Add(tabItem);

            var sprite = instance.GetComponent<UISprite>();
            sprite.topAnchor.absolute = lastSprite.topAnchor.absolute - 50;
            sprite.bottomAnchor.absolute = lastSprite.bottomAnchor.absolute - 50;

            Array.Resize(ref stretch.containers, stretch.containers.Length + 1);
            stretch.containers[stretch.containers.Length - 1] = text.gameObject;

            stretch.GetComponent<UISprite>().height += 50;

            if (incompatibilities != null)
            {
                toggleableTabItems.Add(new(tabItem, container => incompatibilities.All(id => !container.SyntaxTree.FindByType(id))));
            }

            return true;
        }

        private static bool TryCreateTransferPopulationOverlay(out TransferPopulationEditorOverlay overlay)
        {
            if (!SetterHelper.TryCreateExpressionOverlay(LanguageRegister.LocalizationKey.ExtraFunc, "transfer_population", out overlay)
                || !HierarchyHelper.TryFindWithLogging(overlay.expressionContainer.transform, "02_Dummy", out var comparator)
                || !HierarchyHelper.TryFindComponentWithLogging(overlay.transform, out UIDropdownPopupList list))
            {
                return false;
            }

            overlay.variable.gameObject.SetActive(false);
            comparator.gameObject.SetActive(false);

            var fromList = GameObject.Instantiate(list.gameObject, list.transform.parent);
            fromList.transform.localPosition = new Vector3(-733f, 490f, 0f);
            fromList.SetActive(true);

            var toList = GameObject.Instantiate(list.gameObject, list.transform.parent);
            toList.transform.localPosition = new Vector3(67f, 490f, 0f);
            toList.SetActive(true);

            overlay.InitCustom(fromList.GetComponent<UIDropdownPopupList>(), toList.GetComponent<UIDropdownPopupList>());

            return true;
        }

        private static bool TryCreateTechRandomScreen(out CTechRandomOverlay overlay)
        {
            if (!SetterHelper.TryCreateTechScreen(LanguageRegister.LocalizationKey.ExtraFunc, "Random", out overlay)
                || !HierarchyHelper.TryFindComponentWithLogging(overlay.transform, out UITable table)
                || !HierarchyHelper.TryFindWithLogging(table.transform, "03_Header_Event_Not_Triggered", out Transform header)
                || !HierarchyHelper.TryFindWithLogging(table.transform, "04_Table_Events_Not_Triggered", out Transform techList))
            {
                return false;
            }

            header.gameObject.SetActive(false);
            techList.gameObject.SetActive(false);
            return true;
        }

        private static bool TryCreateTechLockScreen(string id, Func<IEnumerable<string>, EventNode> ctor, out CTechLockOverlay lockOverlay)
        {
            if (!SetterHelper.TryCreateTechScreen(LanguageRegister.LocalizationKey.ExtraFunc, id, out lockOverlay))
            {
                return false;
            }

            lockOverlay.Constructor = ctor;
            return true;
        }

        internal static string TwoPack(string a, string b) => Util.ListToString([a, b]);
        internal static bool TwoPack(string data, out string a, out string b)
        {
            var list = Util.StringToList(data);
            if (list == null || list.Length < 2)
            {
                a = b = null;
                return false;
            }

            a = list[0]; b = list[1];
            return true;
        }

        internal static string AsNegativeID(string id) => $"{NEGATIVE_TECH_PREFIX}{id}";
        internal static bool IsNegativeID(string id) => id[0] == NEGATIVE_TECH_PREFIX;
        internal static string ExtractID(string id) => id.TrimStart(NEGATIVE_TECH_PREFIX);
        internal static EventLockTech AsEventLock(string id) => new() { id = ExtractID(id), locked = !IsNegativeID(id) };
        internal static string FromEventLock(EventLockTech lockTech) => lockTech.locked ? lockTech.id : AsNegativeID(lockTech.id);

        private static bool FindByType(this EventNode node, string type)
        {
            if (node.Type == type) return true;

            foreach (var child in node.Children)
            {
                if (FindByType(child, type)) return true;
            }

            return false;
        }

        internal static void OnConfigureEvolveTech(EffectHandle handle)
        {
            TabManager.instance.CloseAllTabMenus();

            evolveTechTrigger.transform.position = handle.menuAnchor.position;

            evolveTechTrigger.list.SetTech(includeNone: true);
            evolveTechTrigger.list.DisableElements([handle.SyntaxTree.Data]);
            evolveTechTrigger.onSelect = (id, _) =>
            {
                handle.Save();
                handle.SyntaxTree = EvolveTech(id);
            };

            UICamera.currentDropdown = evolveTechTrigger.list;
            evolveTechTrigger.list.SetActive(true);
        }

        internal static void OnConfigureAAMakeAvailable(EffectHandle handle)
        {
            TabManager.instance.CloseAllTabMenus();

            aaMakeAvailableTrigger.transform.position = handle.menuAnchor.position;

            aaMakeAvailableTrigger.list.SetAA();
            aaMakeAvailableTrigger.list.DisableElements([handle.SyntaxTree.Data]);
            aaMakeAvailableTrigger.onSelect = (id, _) =>
            {
                handle.Save();
                handle.SyntaxTree = AAMakeAvailable(id);
            };

            UICamera.currentDropdown = aaMakeAvailableTrigger.list;
            aaMakeAvailableTrigger.list.SetActive(true);
        }

        internal static void OnClickedEffectHandleDropdown(EffectHandle handle)
        {
            var container = handle.block.Container;
            foreach (var toggleableTabItem in toggleableTabItems)
            {
                toggleableTabItem.TabItem.SetEnabled(toggleableTabItem.Status(container));
            }
        }

        internal static EventNode EvolveRandomTech(IEnumerable<string> data) => new(EVOLVE_RANDOM_TECH_ID, Util.ListToString(data));
        internal static EventNode EvolveTech(string data) => new(EVOLVE_TECH_ID, data);
        internal static EventNode DevolveRandomTech() => new(DEVOLVE_RANDOM_TECH_ID);
        internal static EventNode HideTech(IEnumerable<string> data) => new(HIDE_TECH_ID, Util.ListToString(data));
        internal static EventNode LockTech(IEnumerable<string> data) => new(LOCK_TECH_ID, Util.ListToString(data));
        internal static EventNode TransferPopulation(string from, string to) => new(TRANSFER_POPULATION_ID, TwoPack(from, to));
        internal static EventNode AAMakeAvailable(string aa) => new(AA_MAKE_AVAILABLE_ID, aa);

        internal static readonly string EVOLVE_RANDOM_TECH_ID = "SCPLUS_evolve_random_tech";
        internal static readonly string EVOLVE_TECH_ID = "SCPLUS_evolve_tech";
        internal static readonly string DEVOLVE_RANDOM_TECH_ID = "SCPLUS_devolve_random_tech";
        internal static readonly string HIDE_TECH_ID = "SCPLUS_hide_tech";
        internal static readonly string LOCK_TECH_ID = "SCPLUS_lock_tech";
        internal static readonly string TRANSFER_POPULATION_ID = "SCPLUS_transfer_population";
        internal static readonly string AA_MAKE_AVAILABLE_ID = "SCPLUS_aa_make_available";
        internal const char NEGATIVE_TECH_PREFIX = '!';

        internal static readonly IAccess<DiseaseEffect, EventLockTech[]> padlock = IAccess<DiseaseEffect, EventLockTech[]>.Property("padlockTech");
        internal static readonly IAccess<DiseaseEffect, string> evolve = IAccess<DiseaseEffect, string>.Property("evolveTech");
        internal static readonly IAccess<DiseaseEffect, string> aaMakeAvailable = IAccess<DiseaseEffect, string>.Property("aaMakeAvailable");

        internal static bool IsModdedTree(this EventNode tree) => tree.Type != null && tree.Type.Contains("SCPLUS");
        internal static EventNode Effects(this EventNode tree) => tree.Find("effects", false);

        internal static CTechRandomOverlay mutateOverlay;
        internal static CTechLockOverlay hideOverlay;
        internal static CTechLockOverlay lockOverlay;
        internal static TriggerList evolveTechTrigger;
        internal static TriggerList aaMakeAvailableTrigger;
        internal static TransferPopulationEditorOverlay transferPopulationOverlay;

        private static readonly List<ToggleableTabItem> toggleableTabItems = [];
        private record ToggleableTabItem(TabItem TabItem, Func<BlockContainer, bool> Status);
    }
}
