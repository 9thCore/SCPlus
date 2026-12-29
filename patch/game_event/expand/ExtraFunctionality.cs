using HarmonyLib;
using SCPlus.patch.game;
using SCPlus.patch.game_event.expand;
using SCPlus.patch.game_event.expand.expression_editor;
using SCPlus.patch.game_event.expand.tech_overlay;
using SCPlus.patch.game_event.tech_overlay;
using SCPlus.patch.hierarchy;
using SCPlus.patch.lang;
using SCPlus.plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace SCPlus.patch.game_event
{
    internal static partial class ExtraFunctionality
    {
        private static void Register()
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

        internal static string[] IDList(string data)
        {
            if (string.IsNullOrEmpty(data)) { return null; }
            return [.. DataImporter.TechListFromString(data).Select(id => id.Trim())];
        }

        internal static string IDList(IEnumerable<string> data)
        {
            if (data == null) { return ""; }
            return data.Join();
        }

        internal static string TwoPack(string a, string b) => $"{a}:{b}";
        internal static bool TwoPack(string data, out string a, out string b)
        {
            if (string.IsNullOrEmpty(data) || !data.Contains(":"))
            {
                a = null; b = null;
                return false;
            }

            var l = data.Split(':');
            a = l[0]; b = l[1];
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

        private static bool TryPatch(EffectHandle handle, string id, HandleEditorOverlay overlay)
        {
            if (!handle.HasCurrent) return true;

            if (handle.SyntaxTree.Type == id)
            {
                handle.Save();
                handle.OpenEditor(overlay);
                return false;
            }

            return true;
        }

        private static bool TryPatchOperator(EffectHandle handle, string id, HandleEditorOverlay overlay)
        {
            if (!handle.HasCurrent) return true;

            if (handle.SyntaxTree.Type == "operator" && handle.SyntaxTree.Children.Count > 2
                && handle.SyntaxTree.Children[2].Type == id)
            {
                handle.Save();
                handle.OpenEditor(overlay);
                return false;
            }

            return true;
        }

        private static bool TryPatch(EffectHandle handle, string id)
        {
            if (!handle.HasCurrent) return true;

            if (handle.SyntaxTree.Type == id)
            {
                handle.ClickedDropdown();
                return false;
            }

            return true;
        }

        private static bool TryPatch(EffectHandle handle, string id, Action<EffectHandle> callback)
        {
            if (!handle.HasCurrent) return true;

            if (handle.SyntaxTree.Type == id)
            {
                callback(handle);
                return false;
            }

            return true;
        }

        private static bool TryPatchSummaryList(EventNode node, string id, string prefix, ref string result)
        {
            if (node.Type != id) return true;

            var list = IDList(node.Data);
            string tag;

            if (list == null || list.Length == 0)
            {
                tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary_null");
                result = CLocalisationManager.GetText(tag, ignoreErrors: true);
                return false;
            }

            if (list.Length == 1)
            {
                tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary_one");
                result = string.Format(CLocalisationManager.GetText(tag, ignoreErrors: true), list[0]);
                return false;
            }

            tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary_multiple");
            result = CLocalisationManager.GetText(tag, ignoreErrors: true);
            return false;
        }

        private static bool TryPatchSummarySimple(EventNode node, string id, string prefix, ref string result)
        {
            if (node.Type != id) return true;

            string tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary");
            result = CLocalisationManager.GetText(tag, ignoreErrors: true);
            return false;
        }

        private static bool TryPatchSummaryTwo(EventNode node, string id, string prefix, ref string result)
        {
            if (node.Type != id) return true;
            string tag;

            if (!TwoPack(node.Data, out var a, out var b))
            {
                tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary_null");
                result = CLocalisationManager.GetText(tag, ignoreErrors: true);
                return false;
            }

            tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary_two");
            result = string.Format(CLocalisationManager.GetText(tag, ignoreErrors: true), a, b);
            return false;
        }

        private static bool TryPatchSummaryOperator(SummaryPatch call, EventNode node, string id, string prefix, ref string result)
        {
            if (node.Type != "operator" || node.Children.Count < 3) return true;

            var custom = node.Children[2];
            return call(custom, id, prefix, ref result);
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

        internal static EventNode EvolveRandomTech(IEnumerable<string> data) => new(EVOLVE_RANDOM_TECH_ID, IDList(data));
        internal static EventNode EvolveTech(string data) => new(EVOLVE_TECH_ID, data);
        internal static EventNode DevolveRandomTech() => new(DEVOLVE_RANDOM_TECH_ID);
        internal static EventNode HideTech(IEnumerable<string> data) => new(HIDE_TECH_ID, IDList(data));
        internal static EventNode LockTech(IEnumerable<string> data) => new(LOCK_TECH_ID, IDList(data));
        internal static EventNode TransferPopulation(string from, string to) => new(TRANSFER_POPULATION_ID, TwoPack(from, to));

        internal static readonly string EVOLVE_RANDOM_TECH_ID = "SCPLUS_evolve_random_tech";
        internal static readonly string EVOLVE_TECH_ID = "SCPLUS_evolve_tech";
        internal static readonly string DEVOLVE_RANDOM_TECH_ID = "SCPLUS_devolve_random_tech";
        internal static readonly string HIDE_TECH_ID = "SCPLUS_hide_tech";
        internal static readonly string LOCK_TECH_ID = "SCPLUS_lock_tech";
        internal static readonly string TRANSFER_POPULATION_ID = "SCPLUS_transfer_population";
        internal const char NEGATIVE_TECH_PREFIX = '!';

        private static bool IsModdedTree(this EventNode tree) => tree.Type != null && tree.Type.Contains("SCPLUS");
        private static EventNode Effects(this EventNode tree) => tree.Find("effects", false);

        private static CTechRandomOverlay mutateOverlay;
        private static CTechLockOverlay hideOverlay;
        private static CTechLockOverlay lockOverlay;
        private static TriggerList evolveTechTrigger;
        private static TransferPopulationEditorOverlay transferPopulationOverlay;
        private static readonly List<ToggleableTabItem> toggleableTabItems = [];

        private static T With<T, F>(this T instance, IAccess<F> access, F value)
        {
            access.Set(instance, value);
            return instance;
        }

        private static F Get<T, F>(this T instance, IAccess<F> access) => access.Get(instance);

        private static readonly FieldAccess<EventLockTech[]> padlock = new(AccessTools.Field(typeof(DiseaseEffect), "padlockTech"));
        private static readonly FieldAccess<string> evolve = new(AccessTools.Field(typeof(DiseaseEffect), "evolveTech"));

        private interface IAccess<T>
        {
            public T Get(object instance);
            public void Set(object instance, object value);
        }
        private record FieldAccess<T>(FieldInfo Field) : IAccess<T>
        {
            T IAccess<T>.Get(object instance) => (T) Field.GetValue(instance);
            void IAccess<T>.Set(object instance, object value) => Field.SetValue(instance, value);
        }

        private record ToggleableTabItem(TabItem TabItem, Func<BlockContainer, bool> Status);

        private delegate bool SummaryPatch(EventNode node, string id, string prefix, ref string result);

        [HarmonyPatch(typeof(CEventScreen), nameof(CEventScreen.Initialise))]
        private static class Patch
        {
            private static void Postfix()
            {
                if (!Config.expandEventFunctionality.Value)
                {
                    return;
                }

                Register();
            }
        }

        [HarmonyPatch]
        private static class PatchMulti
        {
            [HarmonyPatch(typeof(EffectHandle))]
            private static class Effect
            {
                [HarmonyPatch(nameof(ClickedDropdown)), HarmonyPostfix]
                private static void ClickedDropdown(EffectHandle __instance)
                {
                    var container = __instance.block.Container;
                    foreach (var toggleableTabItem in toggleableTabItems)
                    {
                        toggleableTabItem.TabItem.SetEnabled(toggleableTabItem.Status(container));
                    }
                }
            }

            [HarmonyPatch(typeof(EventNode))]
            private static class Node
            {
                [HarmonyPatch(nameof(EventNode.Summary)), HarmonyPrefix]
                private static bool Summary(EventNode __instance, ref string __result)
                    => TryPatchSummaryList(__instance, EVOLVE_RANDOM_TECH_ID, "evolve_random_tech", ref __result)
                    && TryPatchSummaryList(__instance, EVOLVE_TECH_ID, "evolve_tech", ref __result)
                    && TryPatchSummarySimple(__instance, DEVOLVE_RANDOM_TECH_ID, "devolve_random_tech", ref __result)
                    && TryPatchSummaryList(__instance, HIDE_TECH_ID, "hide_tech", ref __result)
                    && TryPatchSummaryList(__instance, LOCK_TECH_ID, "lock_tech", ref __result)
                    && TryPatchSummaryOperator(TryPatchSummaryTwo, __instance, TRANSFER_POPULATION_ID, "transfer_population", ref __result);

                [HarmonyPatch(nameof(EventNode.IsNull), MethodType.Getter), HarmonyPrefix]
                private static bool IsNull(EventNode __instance, ref bool __result)
                {
                    if (__instance.Type == DEVOLVE_RANDOM_TECH_ID)
                    {
                        __result = true;
                        return false;
                    }

                    return true;
                }
            }

            [HarmonyPatch(typeof(EffectHandle))]
            private static class Handle
            {
                [HarmonyPatch(nameof(EffectHandle.ClickedEditCurrent)), HarmonyPrefix]
                private static bool ClickedEditCurrent(EffectHandle __instance)
                    => TryPatch(__instance, EVOLVE_RANDOM_TECH_ID, mutateOverlay)
                    && TryPatch(__instance, EVOLVE_TECH_ID, OnConfigureEvolveTech)
                    && TryPatch(__instance, DEVOLVE_RANDOM_TECH_ID)
                    && TryPatch(__instance, HIDE_TECH_ID, hideOverlay)
                    && TryPatch(__instance, LOCK_TECH_ID, lockOverlay)
                    && TryPatchOperator(__instance, TRANSFER_POPULATION_ID, transferPopulationOverlay);

                [HarmonyPatch(nameof(EffectHandle.XMLFromTree)), HarmonyPrefix]
                private static void XMLFromTree(ref EventNode tree)
                {
                    if (tree.IsModdedTree())
                    {
                        tree = EventNode.Null;
                    }
                }
            }

            [HarmonyPatch(typeof(EffectBlockContainer))]
            private static class EffectBlock
            {
                [HarmonyPatch(nameof(TreeFromXML)), HarmonyPostfix]
                private static void TreeFromXML(EventOutcome outcome, ref EventNode __result)
                {
                    if (outcome.diseaseEffect == null) return;

                    var effect = outcome.diseaseEffect;

                    if (effect.evolveRandomTech)
                    {
                        __result.Children.Add(EvolveRandomTech(effect.randomTech));
                    }
                    if (effect.deEvolveRandomTech)
                    {
                        __result.Children.Add(DevolveRandomTech());
                    }
                    if (effect.eventLockTech != null)
                    {
                        __result.Children.Add(HideTech(effect.eventLockTech.Select(FromEventLock)));
                    }
                    if (effect.Get(padlock) != null)
                    {
                        __result.Children.Add(LockTech(effect.Get(padlock).Select(FromEventLock)));
                    }
                    if (effect.Get(evolve) != null)
                    {
                        __result.Children.Add(EvolveTech(effect.Get(evolve)));
                    }
                }
            }

            [HarmonyPatch(typeof(OutcomeExpressionEditorOverlay))]
            private static class OutcomeExpressionEditor
            {
                [HarmonyPatch(nameof(TreeFromXML)), HarmonyPostfix]
                private static void TreeFromXML(ParameterEffect effect, ref EventNode __result)
                {
                    if (__result.IsNull) return;

                    if (!string.IsNullOrEmpty(effect.popFromString) && !string.IsNullOrEmpty(effect.popToString))
                    {
                        __result.Children.Add(TransferPopulation(effect.popFromString, effect.popToString));
                    }
                }

                [HarmonyPatch(nameof(XMLFromTree)), HarmonyPostfix]
                private static void XMLFromTree(EventNode tree, ref ParameterEffect __result)
                {
                    if (tree.Children.Count == 3)
                    {
                        var node = tree.Children[2];

                        if (node.Type == TRANSFER_POPULATION_ID && TwoPack(node.Data, out var from, out var to))
                        {
                            __result.target = EReflectionTarget.LOCALDISEASE;
                            __result.op = ParameterEffect.EOperator.SET;
                            __result.popFromString = from;
                            __result.popToString = to;

                            if (__result.parameters == null || __result.parameters.Length < 1)
                            {
                                __result.parameters = [ExpressionEditorSubpanel.XMLFromTree(tree.Children[1])];
                            }
                        }
                    }
                }
            }

            [HarmonyPatch(typeof(OutcomeBlock))]
            private static class Outcome
            {
                [HarmonyPatch(nameof(XMLFromTree)), HarmonyPostfix]
                private static void XMLFromTree(EventNode tree, List<EventOutcome> __result)
                {
                    if (__result == null || __result.Count == 0) return;
                    Apply(tree, __result[0]);
                }

                private static void Apply(EventNode tree, EventOutcome outcome)
                {
                    if (outcome == null) return;

                    var effects = tree.Effects();
                    if (effects == null) return;

                    var diseaseEffect = outcome.diseaseEffect ?? new() { parameterEffects = [] };

                    bool anyApply = false;
                    foreach (var effect in effects.Children)
                    {
                        if (effect.Type == EVOLVE_RANDOM_TECH_ID)
                        {
                            diseaseEffect.evolveRandomTech = true;
                            diseaseEffect.randomTech = Concat(diseaseEffect.randomTech, IDList(effect.Data));
                            anyApply = true;
                        }
                        else if (effect.Type == DEVOLVE_RANDOM_TECH_ID)
                        {
                            diseaseEffect.deEvolveRandomTech = true;
                            anyApply = true;
                        }
                        else if (effect.Type == HIDE_TECH_ID)
                        {
                            diseaseEffect.eventLockTech = Concat(diseaseEffect.eventLockTech, [.. IDList(effect.Data).Select(AsEventLock)]);
                            anyApply = true;
                        }
                        else if (effect.Type == LOCK_TECH_ID)
                        {
                            diseaseEffect = ConcatWith(diseaseEffect, padlock, [.. IDList(effect.Data).Select(AsEventLock)]);
                            anyApply = true;
                        }
                        else if (effect.Type == EVOLVE_TECH_ID)
                        {
                            diseaseEffect = diseaseEffect.With(evolve, effect.Data);
                            anyApply = true;
                        }
                    }

                    if (!anyApply) return;

                    outcome.diseaseEffect = diseaseEffect;
                    
                    if (outcome.localEffect != null && outcome.localEffect.parameterEffects != null)
                    {
                        outcome.localEffect.parameterEffects = [.. outcome.localEffect.parameterEffects
                            .Where(effect => effect.fieldName != null)];

                        if (outcome.localEffect.parameterEffects.Length == 0)
                        {
                            outcome.localEffect = null;
                        }
                    }
                }

                private static T[] Concat<T>(T[] data, T[] extra)
                {
                    return [.. (data ?? []).Concat(extra)];
                }

                private static DiseaseEffect ConcatWith<F>(DiseaseEffect instance, IAccess<F[]> accessor, F[] extra)
                {
                    return instance.With(accessor, Concat(instance.Get(accessor), extra));
                }
            }
        }
    }
}
