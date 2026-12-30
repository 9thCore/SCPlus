using SCPlus.general;
using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.tech.lift_restriction
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => Config.liftTechTypeCheck.Value;
        protected override IEnumerable<Type> Patches => [typeof(Patch_TechManagementScreen)];
    }
}
