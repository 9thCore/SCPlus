using SCPlus.general;
using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.tech.expand_functionality
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => Config.expandTraitFunctionality.Value;
        protected override IEnumerable<Type> Patches => [typeof(Patch_TechManagementScreen), typeof(Patch_DiseaseExporter)];
    }
}
