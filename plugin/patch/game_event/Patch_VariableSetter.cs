using HarmonyLib;
using SCPlus.general;
using SCPlus.plugin.func.game_event.expand;

namespace SCPlus.plugin.patch.game_event
{
    internal static class Patch_VariableSetter
    {
        [HarmonyPatch(typeof(VariableSetter), nameof(Initialise))]
        private static class Initialise
        {
            private static void Prefix(VariableSetter __instance, ref object to)
            {
                if (!Config.expandEventFunctionality.Value)
                {
                    return;
                }

                VariableSetterRedirector redirector = __instance.GetComponent<VariableSetterRedirector>();
                if (redirector != null)
                {
                    to = redirector.Apply(to);
                }
            }
        }
    }
}
