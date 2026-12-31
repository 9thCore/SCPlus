using HarmonyLib;
using SCPlus.plugin.func.game_event.expand;
using System;

namespace SCPlus.plugin.patch.game_event.expand_functionality
{
    internal static class Patch_EffectHandle
    {
        [HarmonyPatch(typeof(EffectHandle), nameof(ClickedEditCurrent))]
        private static class ClickedEditCurrent
        {
            private static bool Prefix(EffectHandle __instance)
                    => TryPatch(__instance, ExtraFunctionality.EVOLVE_RANDOM_TECH_ID, ExtraFunctionality.mutateOverlay)
                    && TryPatch(__instance, ExtraFunctionality.EVOLVE_TECH_ID, ExtraFunctionality.OnConfigureEvolveTech)
                    && TryPatch(__instance, ExtraFunctionality.DEVOLVE_RANDOM_TECH_ID)
                    && TryPatch(__instance, ExtraFunctionality.HIDE_TECH_ID, ExtraFunctionality.hideOverlay)
                    && TryPatch(__instance, ExtraFunctionality.LOCK_TECH_ID, ExtraFunctionality.lockOverlay)
                    && TryPatchOperator(__instance, ExtraFunctionality.TRANSFER_POPULATION_ID, ExtraFunctionality.transferPopulationOverlay)
                    && TryPatch(__instance, ExtraFunctionality.AA_MAKE_AVAILABLE_ID, ExtraFunctionality.OnConfigureAAMakeAvailable);
        }

        [HarmonyPatch(typeof(EffectHandle), nameof(ClickedDropdown))]
        private static class ClickedDropdown
        {
            private static void Postfix(EffectHandle __instance)
            {
                ExtraFunctionality.OnClickedEffectHandleDropdown(__instance);
            }
        }

        [HarmonyPatch(typeof(EffectHandle), nameof(XMLFromTree))]
        private static class XMLFromTree
        {
            private static void Prefix(ref EventNode tree)
            {
                if (tree.IsModdedTree())
                {
                    tree = EventNode.Null;
                }
            }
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
    }
}
