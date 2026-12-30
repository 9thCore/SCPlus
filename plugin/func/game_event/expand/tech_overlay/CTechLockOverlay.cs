using SCPlus.plugin.func.game_event.expand;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SCPlus.plugin.func.game_event.expand.tech_overlay
{
    internal class CTechLockOverlay : CTechSelectionOverlay
    {
        public Func<IEnumerable<string>, EventNode> Constructor { get; set; }

        protected override EventNode Construct(IEnumerable<string> positive, IEnumerable<string> negative)
            => Constructor(positive.Concat(negative.Select(ExtraFunctionality.AsNegativeID)));
    }
}
