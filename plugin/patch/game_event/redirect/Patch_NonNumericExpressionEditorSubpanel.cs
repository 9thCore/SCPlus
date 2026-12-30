using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Reflection;

namespace SCPlus.plugin.patch.game_event.redirect
{
    internal static class Patch_NonNumericExpressionEditorSubpanel
    {
        [HarmonyPatch(typeof(NonNumericExpressionEditorSubpanel), nameof(UpdateValueOptions))]
        private static class UpdateValueOptions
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
