using HarmonyLib;
using SCPlus.patch.game;
using SCPlus.patch.game_event.expand;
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
                || !TryCreateOverlayOutcomeButton(template, menu, table2, stretch, "evolve_random_tech", mutateOverlay, out _))
            {
                Plugin.LogWarning("Could not create tech mutation outcome type");
            }

            if (!TryCreateDelegateOutcomeButton(template, menu, table2, stretch, "devolve_random_tech",
                handle =>
                {
                    TabManager.instance.CloseAllTabMenus();
                    handle.Save();
                    handle.SyntaxTree = DevolveRandomTech();
                }, out _))
            {
                Plugin.LogWarning("Could not create tech devolve outcome type");
            }

            if (!TryCreateTechLockScreen("Hide", HideTech, out hideOverlay)
                || !TryCreateOverlayOutcomeButton(template, menu, table2, stretch, "hide_tech", hideOverlay, out _))
            {
                Plugin.LogWarning("Could not create tech hiding outcome type");
            }

            if (!TryCreateTechLockScreen("Lock", LockTech, out lockOverlay)
                || !TryCreateOverlayOutcomeButton(template, menu, table2, stretch, "lock_tech", lockOverlay, out _))
            {
                Plugin.LogWarning("Could not create tech locking outcome type");
            }
        }

        private static bool TryCreateOverlayOutcomeButton(GameObject template, ExpressionMenu menu, UITable table, UIStretchMultiple stretch,
            string label, HandleEditorOverlay overlay, out TabItem tabItem)
        {
            return TryCreateDelegateOutcomeButton(template, menu, table, stretch, label, handle =>
            {
                TabManager.instance.CloseAllTabMenus();
                handle.Save();
                handle.SyntaxTree = EventNode.Null;
                handle.OpenEditor(overlay);
            }, out tabItem);
        }

        private static bool TryCreateDelegateOutcomeButton(GameObject template, ExpressionMenu menu, UITable table, UIStretchMultiple stretch,
            string label, Action<EffectHandle> @delegate, out TabItem tabItem)
        {
            if (!TryCreateOutcomeButton(template, menu, table, stretch, label, out tabItem)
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
            string label, out TabItem tabItem)
        {
            var root = table.transform;
            var lastSprite = root.GetChild(root.childCount - 1).GetComponent<UISprite>();

            var instance = GameObject.Instantiate(template, root);
            instance.name = $"Button_{root.childCount:D2}_SCPLUS_{label}";

            var text = instance.transform.Find("Text");
            text.GetComponent<UILabel>().text = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, label);

            tabItem = instance.GetComponent<TabItem>();
            menu.items.Add(tabItem);

            var sprite = instance.GetComponent<UISprite>();
            sprite.topAnchor.absolute = lastSprite.topAnchor.absolute - 50;
            sprite.bottomAnchor.absolute = lastSprite.bottomAnchor.absolute - 50;

            Array.Resize(ref stretch.containers, stretch.containers.Length + 1);
            stretch.containers[stretch.containers.Length - 1] = text.gameObject;

            stretch.GetComponent<UISprite>().height += 50;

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
            if (data == null || data == "*") { return null; }
            return [.. DataImporter.TechListFromString(data).Select(id => id.Trim())];
        }

        internal static string IDList(IEnumerable<string> data)
        {
            if (data == null) { return "*"; }
            return data.Join();
        }

        internal static string AsNegativeID(string id) => $"{NEGATIVE_TECH_PREFIX}{id}";
        internal static bool IsNegativeID(string id) => id[0] == NEGATIVE_TECH_PREFIX;
        internal static string ExtractID(string id) => id.TrimStart(NEGATIVE_TECH_PREFIX);
        internal static EventLockTech AsEventLock(string id) => new() { id = ExtractID(id), locked = !IsNegativeID(id) };
        internal static string FromEventLock(EventLockTech lockTech) => lockTech.locked ? lockTech.id : AsNegativeID(lockTech.id);

        private static bool TryFind(EventNode root, string id, out EventNode node)
        {
            var effects = root.Effects();
            if (effects == null || effects.Children == null || effects.Children.Count == 0) { node = null; return false; }
            node = effects.Children[0];

            return node.Type == id;
        }

        private static bool TryPatch(EventNode root, ref EventOutcome outcome, EventOutcome.ELogicalOp op, string id, Func<EventNode, DiseaseEffect> ctor)
        {
            if (TryFind(root, id, out var node))
            {
                outcome = new() { logicalOp = op, diseaseEffect = ctor(node) };
                return false;
            }

            return true;
        }

        private static bool TryPatch(EventOutcome outcome, ref EventNode tree, string condition, Func<EventOutcome, bool> decider, Func<EventOutcome, EventNode> ctor)
        {
            if (!decider(outcome))
            {
                return true;
            }

            tree = new EventNode("conditional", condition, [new EventNode("do", "effects", [ctor(outcome)], "effects")]);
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

        internal static EventNode EvolveRandomTech(IEnumerable<string> data) => new(EVOLVE_RANDOM_TECH_ID, IDList(data));
        internal static EventNode DevolveRandomTech() => new(DEVOLVE_RANDOM_TECH_ID);
        internal static EventNode HideTech(IEnumerable<string> data) => new(HIDE_TECH_ID, IDList(data));
        internal static EventNode LockTech(IEnumerable<string> data) => new(LOCK_TECH_ID, IDList(data));

        internal static readonly string EVOLVE_RANDOM_TECH_ID = "SCPLUS_evolve_random_tech";
        internal static readonly string DEVOLVE_RANDOM_TECH_ID = "SCPLUS_devolve_random_tech";
        internal static readonly string HIDE_TECH_ID = "SCPLUS_hide_tech";
        internal static readonly string LOCK_TECH_ID = "SCPLUS_lock_tech";
        internal const char NEGATIVE_TECH_PREFIX = '!';

        private static EventNode Effects(this EventNode tree) => tree.Find("effects", false);

        private static CTechRandomOverlay mutateOverlay;
        private static CTechLockOverlay hideOverlay;
        private static CTechLockOverlay lockOverlay;

        private static T With<T, F>(this T instance, IAccess<F> access, F value)
        {
            access.Set(instance, value);
            return instance;
        }

        private static F Get<T, F>(this T instance, IAccess<F> access) => access.Get(instance);

        private static readonly FieldAccess<EventLockTech[]> padlock = new(AccessTools.Field(typeof(DiseaseEffect), "padlockTech"));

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
            [HarmonyPatch(typeof(EventNode))] private static class Node
            {
                [HarmonyPatch(nameof(EventNode.Summary)), HarmonyPrefix] private static bool Summary(EventNode __instance, ref string __result)
                    => TryPatchSummaryList(__instance, EVOLVE_RANDOM_TECH_ID, "evolve_random_tech", ref __result)
                    && TryPatchSummarySimple(__instance, DEVOLVE_RANDOM_TECH_ID, "devolve_random_tech", ref __result)
                    && TryPatchSummaryList(__instance, HIDE_TECH_ID, "hide_tech", ref __result)
                    && TryPatchSummaryList(__instance, LOCK_TECH_ID, "lock_tech", ref __result);

                [HarmonyPatch(nameof(EventNode.IsNull), MethodType.Getter), HarmonyPrefix] private static bool IsNull(EventNode __instance, ref bool __result)
                {
                    if (__instance.Type == DEVOLVE_RANDOM_TECH_ID)
                    {
                        __result = true;
                        return false;
                    }

                    return true;
                }
            }

            [HarmonyPatch(typeof(EffectHandle))] private static class Handle
            {
                [HarmonyPatch(nameof(EffectHandle.ClickedEditCurrent)), HarmonyPrefix] private static bool EditCurrent(EffectHandle __instance)
                    => TryPatch(__instance, EVOLVE_RANDOM_TECH_ID, mutateOverlay)
                    && TryPatch(__instance, DEVOLVE_RANDOM_TECH_ID)
                    && TryPatch(__instance, HIDE_TECH_ID, hideOverlay)
                    && TryPatch(__instance, LOCK_TECH_ID, lockOverlay);
            }

            [HarmonyPatch(typeof(AlwaysBlock))] private static class Always
            {
                [HarmonyPatch(nameof(AlwaysBlock.XMLFromTree)), HarmonyPrefix] private static bool AlwaysXML(EventNode tree, ref EventOutcome __result)
                    => TryPatch(tree, ref __result, EventOutcome.ELogicalOp.ALWAYS, EVOLVE_RANDOM_TECH_ID,
                        node => new() { evolveRandomTech = true, randomTech = IDList(node.Data) })
                    && TryPatch(tree, ref __result, EventOutcome.ELogicalOp.ALWAYS, DEVOLVE_RANDOM_TECH_ID, node => new() { deEvolveRandomTech = true })
                    && TryPatch(tree, ref __result, EventOutcome.ELogicalOp.ALWAYS, HIDE_TECH_ID,
                        node => new() { eventLockTech = [.. IDList(node.Data).Select(AsEventLock)] })
                    && TryPatch(tree, ref __result, EventOutcome.ELogicalOp.ALWAYS, LOCK_TECH_ID,
                        node => new DiseaseEffect().With(padlock, [.. IDList(node.Data).Select(AsEventLock)]));

                [HarmonyPatch(nameof(AlwaysBlock.TreeFromXML)), HarmonyPrefix] private static bool AlwaysTree(EventOutcome outcome, ref EventNode __result)
                => TryPatch(outcome, ref __result, "always", o => o.diseaseEffect?.evolveRandomTech ?? false, o => EvolveRandomTech(o.diseaseEffect.randomTech))
                && TryPatch(outcome, ref __result, "always", o => o.diseaseEffect?.deEvolveRandomTech ?? false, o => DevolveRandomTech())
                && TryPatch(outcome, ref __result, "always", o => o.diseaseEffect?.eventLockTech?.Length > 0,
                    o => HideTech(o.diseaseEffect.eventLockTech.Select(FromEventLock)))
                && TryPatch(outcome, ref __result, "always", o => o.diseaseEffect?.Get(padlock)?.Length > 0,
                    o => LockTech(o.diseaseEffect.Get(padlock).Select(FromEventLock)));
            }
        }
    }
}
