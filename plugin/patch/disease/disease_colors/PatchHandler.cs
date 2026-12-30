using SCPlus.general;
using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.disease.disease_colors
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => Config.exposeMoreDiseaseColors.Value;
        protected override IEnumerable<Type> Patches => [typeof(Patch_CScenarioScreen)];
    }
}
