using SCPlus.general;
using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.qol.edit_all_abilities
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => Config.allowEditAllAbilities.Value;
        protected override IEnumerable<Type> Patches => [typeof(Patch_CDiseaseScreen)];
    }
}
