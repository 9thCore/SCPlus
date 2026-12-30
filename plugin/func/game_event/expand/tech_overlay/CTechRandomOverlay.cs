using SCPlus.plugin.func.game_event.expand;
using System.Collections.Generic;

namespace SCPlus.plugin.func.game_event.expand.tech_overlay
{
    internal class CTechRandomOverlay : CTechSelectionOverlay
    {
        protected override EventNode Construct(IEnumerable<string> positive, IEnumerable<string> negative)
            => ExtraFunctionality.EvolveRandomTech(positive);
    }
}
