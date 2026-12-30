using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.game_event.redirect
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => true;
        protected override IEnumerable<Type> Patches => [typeof(Patch_EventVariable), typeof(Patch_NonNumericExpressionEditorSubpanel)];
    }
}
