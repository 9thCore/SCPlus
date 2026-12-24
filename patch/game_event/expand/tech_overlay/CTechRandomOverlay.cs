using System.Linq;

namespace SCPlus.patch.game_event.tech_overlay
{
    internal class CTechRandomOverlay : CTechSelectionOverlay
    {
        public bool evolve = true;

        public override EventNode SyntaxTree
        {
            get
            {
                if (NegativeTech.Children.Count > 0)
                {
                    Plugin.LogWarning($"{nameof(CTechRandomOverlay)} has tech in the \"negative\" list. They will be ignored");
                }

                if (evolve)
                {
                    var ids = PositiveTech.Children.Select(node => node.Data);
                    return ExtraFunctionality.EvolveRandomTech([.. ids]);
                }

                return ExtraFunctionality.DevolveRandomTech();
            }
            set
            {
                if (value.IsNull)
                {
                    base.SyntaxTree = value;
                    return;
                }

                if (value.Type != ExtraFunctionality.EVOLVE_RANDOM_TECH_ID
                    && value.Type != ExtraFunctionality.DEVOLVE_RANDOM_TECH_ID)
                {
                    Plugin.LogWarning($"Invalid node {value}, expected null or of type {ExtraFunctionality.EVOLVE_RANDOM_TECH_ID} or {ExtraFunctionality.DEVOLVE_RANDOM_TECH_ID}");
                    base.SyntaxTree = value;
                    return;
                }

                if (!evolve)
                {
                    base.SyntaxTree = BlankTree;
                    return;
                }

                var node = BlankTree;
                var ids = ExtraFunctionality.IDList(value.Data);
                node.Children[0].Children = [.. ids.Select(id => new EventNode("tech", id))];
                base.SyntaxTree = node;
            }
        }
    }
}
