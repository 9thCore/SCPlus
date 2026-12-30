using SCPlus.general;
using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.qol.fix_lowercase
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => Config.patchTranslationLowercasing.Value;
        protected override IEnumerable<Type> Patches => [typeof(Patch_CLocalisationManager)];
    }
}
