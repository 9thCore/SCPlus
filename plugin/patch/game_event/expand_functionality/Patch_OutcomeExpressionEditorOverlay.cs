using HarmonyLib;
using SCPlus.plugin.func.game_event.expand;

namespace SCPlus.plugin.patch.game_event.expand_functionality
{
    internal static class Patch_OutcomeExpressionEditorOverlay
    {
        [HarmonyPatch(typeof(OutcomeExpressionEditorOverlay), nameof(TreeFromXML))]
        private static class TreeFromXML
        {
            private static void Postfix(ParameterEffect effect, ref EventNode __result)
            {
                if (__result.IsNull) return;

                if (!string.IsNullOrEmpty(effect.popFromString) && !string.IsNullOrEmpty(effect.popToString))
                {
                    __result.Children.Add(ExtraFunctionality.TransferPopulation(effect.popFromString, effect.popToString));
                }
            }
        }

        [HarmonyPatch(typeof(OutcomeExpressionEditorOverlay), nameof(XMLFromTree))]
        private static class XMLFromTree
        {
            private static void Postfix(EventNode tree, ref ParameterEffect __result)
            {
                if (tree.Children.Count == 3)
                {
                    var node = tree.Children[2];

                    if (node.Type == ExtraFunctionality.TRANSFER_POPULATION_ID
                        && ExtraFunctionality.TwoPack(node.Data, out var from, out var to))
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
    }
}
