using System;
using System.Collections.Generic;
using System.Linq;
using SCPlus.general;
using SCPlus.plugin.func.game;
using SCPlus.plugin.func.game_event.expand;

namespace SCPlus.plugin.func.game_event.expand.tech_overlay
{
    internal abstract class CTechSelectionOverlay : CTechTriggerOverlay
    {
        public string tooltipPositiveText = "";
        public string tooltipNegativeText = "";

        public override EventNode SyntaxTree
        {
            get
            {
                List<string> result = [];

                var positive = PositiveTech.Children.Select(tech => tech.Data);
                var negative = NegativeTech.Children.Select(tech => tech.Data);

                return Construct(positive, negative);
            }
            set
            {
                if (value.IsNull)
                {
                    base.SyntaxTree = BlankTree;
                    return;
                }

                var node = BlankTree;
                var ids = Util.StringToList(value.Data);
                var positiveIDs = ids.Where(id => !ExtraFunctionality.IsNegativeID(id));
                var negativeIDs = ids.Where(ExtraFunctionality.IsNegativeID);
                node.Children[0].Children = [.. positiveIDs.Select(AsEventNode)];
                node.Children[1].Children = [.. negativeIDs.Select(ExtraFunctionality.ExtractID).Select(AsEventNode)];
                base.SyntaxTree = node;
            }
        }

        public override void NewTrigger(bool isTriggered, UITable table, ParameterCondition root, List<TriggerList> list)
        {
            base.NewTrigger(isTriggered, table, root, list);

            TriggerList component = list.Last();
            if (component == null)
            {
                Plugin.LogWarning($"Invalid: no last {nameof(TriggerList)} in list");
                return;
            }

            EditDescription(component, isTriggered);
        }

        public override void ExistingTrigger(bool isTriggered, UITable table, ParameterCondition cond, List<TriggerList> list)
        {
            base.ExistingTrigger(isTriggered, table, cond, list);

            TriggerList component = list.Last();
            if (component == null)
            {
                Plugin.LogWarning($"Invalid: no last {nameof(TriggerList)} in list");
                return;
            }

            EditDescription(component, isTriggered);
        }

        protected abstract EventNode Construct(IEnumerable<string> positive, IEnumerable<string> negative);

        protected EventNode BaseSyntaxTree
        {
            get => base.SyntaxTree;
            set => base.SyntaxTree = value;
        }
        protected EventNode PositiveTech => base.SyntaxTree.Children[0];
        protected EventNode NegativeTech => base.SyntaxTree.Children[1];
        protected static EventNode AsEventNode(string id) => new("tech", id);

        private void EditDescription(TriggerList component, bool isPositive)
        {
            if (!HierarchyHelper.TryFindComponentWithLogging(component.transform, out TooltipObject tooltip))
            {
                Plugin.LogError($"Could not edit description of {component}");
                return;
            }

            tooltip.localisationTag = isPositive ? tooltipPositiveText : tooltipNegativeText;
        }
    }
}
