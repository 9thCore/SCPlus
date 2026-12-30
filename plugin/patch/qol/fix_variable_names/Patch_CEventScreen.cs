using HarmonyLib;
using SCPlus.plugin.func.game_event.patch_name;
using SCPlus.plugin.func.lang;

namespace SCPlus.plugin.patch.qol.fix_variable_names
{
    internal class Patch_CEventScreen
    {
        [HarmonyPatch(typeof(CEventScreen), nameof(Initialise))]
        private static class Initialise
        {
            private static void Postfix()
            {
                VariableNamePatcher.Register();
                LanguageRegister.InitSuffixes();
            }
        }
    }
}
