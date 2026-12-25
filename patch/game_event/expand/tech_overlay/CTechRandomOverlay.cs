using System.Collections.Generic;

namespace SCPlus.patch.game_event.tech_overlay
{
    internal class CTechRandomOverlay : CTechSelectionOverlay
    {
        protected override EventNode Construct(IEnumerable<string> positive, IEnumerable<string> negative)
            => ExtraFunctionality.EvolveRandomTech(positive);
    }
}
