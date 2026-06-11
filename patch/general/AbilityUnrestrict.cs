using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using SCPlus.plugin;
using System;
using System.Collections.Generic;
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

#if USE_32_COMPAT
                Plugin.LogWarning($"Could not apply {nameof(AbilityUnrestrict)} patch because the mod is built for 32-bit compatibility.");
                return;
#else
                ILCursor cursor = new(ctx);

                cursor
                    .GotoNext(instruction => instruction.MatchBrfalse(out _))
                    .EmitDelegate((EAbilityType[] array) => AllTypes);

                cursor
                    .Emit(OpCodes.Stloc_0)
                    .Emit(OpCodes.Ldloc_0);
#endif
            }
        }

#if !USE_32_COMPAT
        private static readonly EAbilityType[] AllTypes = [.. Enum.GetValues(typeof(EAbilityType))
            .Cast<EAbilityType>().Where(type => Enum.TryParse(type.ToString(), ignoreCase: true, out SCPlus_AbilityTypeDummy _))];
#endif
    }
}
