using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using SCPlus.plugin;
using System;
using System.Linq;

namespace SCPlus.patch.general
{
    [HarmonyPatch]
    internal static class AbilityUnrestrict
    {
        [HarmonyPatch(typeof(CDiseaseScreen), nameof(CDiseaseScreen.SetAAListContents))]
        private static class Patch
        {
            private static void ILManipulator(ILContext ctx)
            {
                if (!Config.allowEditAllAbilities.Value)
                {
                    return;
                }

                ILCursor cursor = new(ctx);

                cursor
                    .GotoNext(instruction => instruction.MatchBrfalse(out _))
                    .EmitDelegate((EAbilityType[] array) => AllTypes);

                cursor
                    .Emit(OpCodes.Stloc_0)
                    .Emit(OpCodes.Ldloc_0);
            }
        }

        private static readonly EAbilityType[] AllTypes = [.. Enum.GetValues(typeof(EAbilityType))
            .Cast<EAbilityType>().Where(type => Enum.TryParse(type.ToString(), ignoreCase: true, out SCPlus_AbilityTypeDummy _))];
    }
}
