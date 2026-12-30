using SCPlus.general;
using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.qol.fix_disease_shape
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => Config.diseaseShapeNameFix.Value;
        protected override IEnumerable<Type> Patches => [typeof(Patch_CDiseaseScreen)];
    }
}
