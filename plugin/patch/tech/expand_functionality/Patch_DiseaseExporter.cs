using HarmonyLib;
using SCPlus.general.access;

namespace SCPlus.plugin.patch.tech.expand_functionality
{
    internal static class Patch_DiseaseExporter
    {
        [HarmonyPatch(typeof(DiseaseExporter), nameof(WriteDiseaseTechStats))]
        private static class WriteDiseaseTechStats
        {
            private static void Prefix(Disease currentDisease)
            {
                foreach (Technology technology in currentDisease.technologies)
                {
                    technology.Set(padlockID, technology.id);
                    technology.Set(devolveID, technology.id);
                }
            }
        }

        private static IAccess<Technology, string> padlockID = IAccess<Technology, string>.Field("padlockId");
        private static IAccess<Technology, string> devolveID = IAccess<Technology, string>.Field("devolveId");
    }
}
