using HarmonyLib;
using SCPlus.plugin.func.game_event.expand;
using SCPlus.plugin.func.lang;

namespace SCPlus.plugin.patch.game_event.expand_functionality
{
    internal static class Patch_EventNode
    {
        [HarmonyPatch(typeof(EventNode), nameof(Summary))]
        private static class Summary
        {
            private static bool Prefix(EventNode __instance, ref string __result)
                => TryPatchSummaryList(__instance, ExtraFunctionality.EVOLVE_RANDOM_TECH_ID, "evolve_random_tech", ref __result)
                && TryPatchSummaryList(__instance, ExtraFunctionality.EVOLVE_TECH_ID, "evolve_tech", ref __result)
                && TryPatchSummarySimple(__instance, ExtraFunctionality.DEVOLVE_RANDOM_TECH_ID, "devolve_random_tech", ref __result)
                && TryPatchSummaryList(__instance, ExtraFunctionality.HIDE_TECH_ID, "hide_tech", ref __result)
                && TryPatchSummaryList(__instance, ExtraFunctionality.LOCK_TECH_ID, "lock_tech", ref __result)
                && TryPatchSummaryOperator(TryPatchSummaryList, __instance, ExtraFunctionality.TRANSFER_POPULATION_ID, "transfer_population", ref __result)
                && TryPatchSummaryList(__instance, ExtraFunctionality.AA_MAKE_AVAILABLE_ID, "aa_make_available", ref __result);
        }

        [HarmonyPatch(typeof(EventNode), nameof(EventNode.IsNull), MethodType.Getter)]
        private static class IsNull
        {
            private static bool Prefix(EventNode __instance, ref bool __result)
            {
                if (__instance.Type == ExtraFunctionality.DEVOLVE_RANDOM_TECH_ID)
                {
                    __result = true;
                    return false;
                }

                return true;
            }
        }

        private static bool TryPatchSummaryList(EventNode node, string id, string prefix, ref string result)
        {
            if (node.Type != id) return true;

            var list = general.Util.StringToList(node.Data);

            if (list == null || list.Length == 0)
            {
                result = LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary_null");
                return false;
            }

            if (list.Length == 1)
            {
                result = string.Format(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary_one"), list[0]);
                return false;
            }

            result = string.Format(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary_multiple"), list);
            return false;
        }

        private static bool TryPatchSummarySimple(EventNode node, string id, string prefix, ref string result)
        {
            if (node.Type != id) return true;

            result = LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, $"{prefix}_summary");
            return false;
        }

        private static bool TryPatchSummaryOperator(SummaryPatch call, EventNode node, string id, string prefix, ref string result)
        {
            if (node.Type != "operator" || node.Children.Count < 3) return true;

            var custom = node.Children[2];
            return call(custom, id, prefix, ref result);
        }

        private delegate bool SummaryPatch(EventNode node, string id, string prefix, ref string result);
    }
}
