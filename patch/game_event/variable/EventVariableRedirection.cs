using HarmonyLib;
using SCPlus.patch.variable;
using SCPlus.plugin;
using System;

namespace SCPlus.patch.game_event.variable
{
    [HarmonyPatch]
    internal static class EventVariableRedirection
    {
        [HarmonyPatch(typeof(EventVariable), nameof(EventVariable.Type), MethodType.Getter)]
        private static class TypePatch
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

        [HarmonyPatch(typeof(EventVariable), nameof(EventVariable.DeclaringClass), MethodType.Getter)]
        private static class DeclaringClassPatch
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
