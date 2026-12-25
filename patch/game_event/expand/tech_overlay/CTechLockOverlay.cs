using System.Collections.Generic;
using System.Linq;

namespace SCPlus.patch.game_event.expand.tech_overlay
{
    internal class CTechLockOverlay : CTechSelectionOverlay
    {
        protected override EventNode Construct(IEnumerable<string> positive, IEnumerable<string> negative)
            => ExtraFunctionality.HideTech(positive.Concat(negative.Select(ExtraFunctionality.AsNegativeID)));
    }
}
