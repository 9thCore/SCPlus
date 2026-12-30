using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.translation
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => true;
        protected override IEnumerable<Type> Patches => [typeof(Patch_CLocalisationManager)];
    }
}
