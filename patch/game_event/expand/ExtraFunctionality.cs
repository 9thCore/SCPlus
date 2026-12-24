using UnityEngine;
using HarmonyLib;
using SCPlus.patch.hierarchy;
using SCPlus.patch.lang;
using System;
using SCPlus.plugin;
using SCPlus.patch.game_event.tech_overlay;
using SCPlus.patch.game;
using SCPlus.patch.game_event.expand;
using System.Linq;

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

        private static bool TryCreateTechLockScreen(out CTechLockOverlay lockOverlay)
        {
            return SetterHelper.TryCreateTechScreen(LanguageRegister.LocalizationKey.ExtraFunc, "Lock", out lockOverlay);
        }

        private static bool TryCreateTechPadLockScreen(out CTechLockOverlay lockOverlay)
        {
            return SetterHelper.TryCreateTechScreen(LanguageRegister.LocalizationKey.ExtraFunc, "PadLock", out lockOverlay);
        }

        internal static string[] IDList(string data)
        {
            if (data == null || data == "*") { return null; }
            return [.. DataImporter.TechListFromString(data).Select(id => id.Trim())];
        }

        internal static string IDList(string[] data)
        {
            if (data == null) { return "*"; }
            return data.Join();
        }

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

        internal static EventNode EvolveRandomTech(string[] data) => new(EVOLVE_RANDOM_TECH_ID, IDList(data));
        internal static EventNode DevolveRandomTech() => new(DEVOLVE_RANDOM_TECH_ID);
        internal static readonly string EVOLVE_RANDOM_TECH_ID = "SCPLUS_evolve_random_tech";
        internal static readonly string DEVOLVE_RANDOM_TECH_ID = "SCPLUS_devolve_random_tech";

        private static EventNode Effects(this EventNode tree) => tree.Find("effects", false);

        private static CTechRandomOverlay mutateOverlay;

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
                {
                    if (__instance.Type == EVOLVE_RANDOM_TECH_ID)
                    {
                        var list = IDList(__instance.Data);
                        string tag;

                        if (list == null || list.Length == 0)
                        {
                            tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_random_tech_summary_any");
                            __result = CLocalisationManager.GetText(tag, ignoreErrors: true);
                            return false;
                        }

                        if (list.Length == 1)
                        {
                            tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_random_tech_summary_one");
                            __result = string.Format(CLocalisationManager.GetText(tag, ignoreErrors: true), list[0]);
                            return false;
                        }

                        tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_random_tech_summary_multiple");
                        __result = CLocalisationManager.GetText(tag, ignoreErrors: true);
                        return false;
                    }
                    else if (__instance.Type == DEVOLVE_RANDOM_TECH_ID)
                    {
                        string tag = LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "devolve_random_tech_summary");
                        __result = CLocalisationManager.GetText(tag, ignoreErrors: true);
                        return false;
                    }

                    return true;
                }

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
                    && TryPatch(__instance, DEVOLVE_RANDOM_TECH_ID);
            }

            [HarmonyPatch(typeof(AlwaysBlock))] private static class Always
            {
                [HarmonyPatch(nameof(AlwaysBlock.XMLFromTree)), HarmonyPrefix] private static bool AlwaysXML(EventNode tree, ref EventOutcome __result)
                    => TryPatch(tree, ref __result, EventOutcome.ELogicalOp.ALWAYS, EVOLVE_RANDOM_TECH_ID,
                        node => new() { evolveRandomTech = true, randomTech = IDList(node.Data) })
                    && TryPatch(tree, ref __result, EventOutcome.ELogicalOp.ALWAYS, DEVOLVE_RANDOM_TECH_ID, node => new() { deEvolveRandomTech = true });

                [HarmonyPatch(nameof(AlwaysBlock.TreeFromXML)), HarmonyPrefix] private static bool AlwaysTree(EventOutcome outcome, ref EventNode __result)
                    => TryPatch(outcome, ref __result, "always", o => o.diseaseEffect.evolveRandomTech, o => EvolveRandomTech(o.diseaseEffect.randomTech))
                    && TryPatch(outcome, ref __result, "always", o => o.diseaseEffect.deEvolveRandomTech, o => DevolveRandomTech());
            }
        }
    }
}
