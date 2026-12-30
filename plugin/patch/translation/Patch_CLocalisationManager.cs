using HarmonyLib;
using SCPlus.plugin.func.lang;

namespace SCPlus.plugin.patch.translation
{
    internal class Patch_CLocalisationManager
    {
        [HarmonyPatch(typeof(CLocalisationManager), nameof(InitialiseLanguage))]
        internal static class InitialiseLanguage
        {
            private static void Postfix(string languageName)
            {
                LanguageRegister.Init(languageName);
            }
        }
    }
}
