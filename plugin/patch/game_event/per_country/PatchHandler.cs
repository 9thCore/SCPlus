using SCPlus.general;
using System;
using System.Collections.Generic;

namespace SCPlus.plugin.patch.game_event.per_country
{
    internal class PatchHandler : BasePatchHandler<PatchHandler>
    {
        protected override bool CanApply => Config.perCountryEventFunctionality.Value;
        protected override IEnumerable<Type> Patches => [typeof(Patch_GameItemList), typeof(Patch_CEventScreen), typeof(Patch_ScenarioCreatorAPI)];
    }
}
