using System.Collections.Generic;

namespace SCPlus.plugin.func.tech.expand.tech_overlay
{
    internal class CTechRequirementOverlay : CTechArbitraryOverlay
    {
        protected override EventNode Construct(IEnumerable<string> positive, IEnumerable<string> negative)
            => throw new System.NotImplementedException();

        internal override void SaveData(EventNode techAnd, EventNode techOr, Technology tech)
        {
            SaveTech(techAnd, techOr, out tech.requiredTechAND, out tech.techRequirementAnd, out tech.requiredTechOR, out tech.techRequirementOr);
        }

        internal override void CollectData(Technology tech)
        {
            SetData(CollectConditions(tech.requiredTechAND, tech.requiredTechOR));
        }
    }
}
