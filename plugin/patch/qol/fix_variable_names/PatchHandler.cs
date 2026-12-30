using SCPlus.general;
using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.qol.fix_variable_names
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => Config.patchVariableName.Value;
        protected override IEnumerable<Type> Patches => [typeof(Patch_CEventScreen)];
    }
}
