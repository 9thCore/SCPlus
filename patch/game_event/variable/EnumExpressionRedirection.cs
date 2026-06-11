using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Reflection;

namespace SCPlus.patch.game_event.variable
{
    [HarmonyPatch]
    internal static class EnumExpressionRedirection
    {
        [HarmonyPatch(typeof(NonNumericExpressionEditorSubpanel), nameof(NonNumericExpressionEditorSubpanel.UpdateValueOptions))]
        private static class UpdateValueOptionsPatch
        {
            private static void ILManipulator(ILContext ctx)
            {
                ILCursor cursor = new(ctx);

                cursor
                    .GotoNext(instruction => instruction.MatchStloc(1))
                    .Emit(OpCodes.Ldarg_0)
                    .EmitDelegate((Type type, NonNumericExpressionEditorSubpanel instance) =>
                    {
                        if (type != null)
                        {
                            return type;
                        }

                        return CurrentAssembly.GetType(instance.eventVariable.outcomeListData);
                    });
            }
        }

        private static readonly Assembly CurrentAssembly = Assembly.GetExecutingAssembly();
    }
}
