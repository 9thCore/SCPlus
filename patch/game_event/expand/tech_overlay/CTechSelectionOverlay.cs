using System;
using SCPlus.patch.hierarchy;
using System.Collections.Generic;
using System.Linq;

namespace SCPlus.patch.game_event
{
    internal class CTechSelectionOverlay : CTechTriggerOverlay
    {
        public override EventNode SyntaxTree
        {
            get => base.SyntaxTree;
            set => base.SyntaxTree = value.IsNull ? BlankTree : value;
        }

        public string tooltipPositiveText = "";
        public string tooltipNegativeText = "";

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

        protected EventNode PositiveTech => base.SyntaxTree.Children[0];
        protected EventNode NegativeTech => base.SyntaxTree.Children[1];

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
