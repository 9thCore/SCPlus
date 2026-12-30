using SCPlus.general;
using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.game_event.expand_functionality
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => Config.expandEventFunctionality.Value;
        protected override IEnumerable<Type> Patches => [typeof(Patch_CEventScreen), typeof(Patch_EffectBlockContainer), typeof(Patch_EffectHandle),
        typeof(Patch_EventNode), typeof(Patch_OutcomeBlock), typeof(Patch_OutcomeExpressionEditorOverlay), typeof(Patch_TabItem)];
    }
}
