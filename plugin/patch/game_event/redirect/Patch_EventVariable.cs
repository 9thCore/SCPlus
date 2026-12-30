using HarmonyLib;
using SCPlus.general;
using SCPlus.plugin.func.variable;
using System;

namespace SCPlus.plugin.patch.game_event.redirect
{
    internal static class Patch_EventVariable
    {
        [HarmonyPatch(typeof(EventVariable), nameof(EventVariable.Type), MethodType.Getter)]
        private static class Type_
        {
            private static void Prefix(EventVariable __instance, ref Type __result, ref bool __runOriginal)
            {
                if (!Config.exposeMoreVariables.Value || __instance.PropertyInfo != null || __instance.FieldInfo != null)
                {
                    __runOriginal = true;
                    return;
                }

                __runOriginal = !VariableHelpers.TryGetVariableType(__instance, out __result);
            }
        }

        [HarmonyPatch(typeof(EventVariable), nameof(DeclaringClass), MethodType.Getter)]
        private static class DeclaringClass
        {
            private static void Prefix(EventVariable __instance, ref Type __result, ref bool __runOriginal)
            {
                if (!Config.exposeMoreVariables.Value || __instance.declaringClass != null)
                {
                    __runOriginal = true;
                    return;
                }

                __runOriginal = !VariableHelpers.TryGetDeclaringClass(__instance, out __result);
                if (!__runOriginal)
                {
                    __instance.declaringClass = __result;
                }
            }
        }
    }
}
