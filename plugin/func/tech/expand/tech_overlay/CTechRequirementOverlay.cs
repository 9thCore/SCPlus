using SCPlus.plugin.func.game_event.expand.tech_overlay;
using System.Collections.Generic;
using System.Linq;

namespace SCPlus.plugin.func.tech.expand.tech_overlay
{
    internal class CTechRequirementOverlay : CTechSelectionOverlay
    {
        public override EventNode SyntaxTree
        {
            get => BlankTree;
            set { }
        }

        protected override EventNode Construct(IEnumerable<string> positive, IEnumerable<string> negative)
            => throw new System.NotImplementedException();

        public override void ClickedApply()
        {
            CUIManager.instance.HideOverlay(this);

            if (!Valid())
            {
                Plugin.LogError($"{nameof(ClickedApply)}: Missing screen");
                return;
            }

            Technology tech = screen.selectedHex?.tech;
            if (tech == null)
            {
                return;
            }

            SaveData(PositiveTech, NegativeTech, tech);
        }

        public override void ClickedClose()
        {
            CUIManager.instance.HideOverlay(this);
        }

        public override void Enter()
        {
            base.Enter();

            if (!Valid())
            {
                Plugin.LogError($"{nameof(Enter)}: Missing screen");
                return;
            }

            Technology tech = screen.selectedHex?.tech;
            if (tech == null)
            {
                return;
            }

            CollectData(tech);

            // Ensure collision on tech tree does not occur while setting up requirements
            screen.techTree.enabled = false;
        }

        public override void Exit()
        {
            base.Exit();

            if (!Valid())
            {
                Plugin.LogError($"{nameof(Exit)}: Missing screen");
                return;
            }

            screen.techTree.enabled = true;
        }

        internal virtual void SaveData(EventNode techAnd, EventNode techOr, Technology tech)
        {
            SaveTech(techAnd, techOr, out tech.requiredTechAND, out tech.techRequirementAnd, out tech.requiredTechOR, out tech.techRequirementOr);
        }

        internal virtual void CollectData(Technology tech)
        {
            SetData(CollectConditions(tech.requiredTechAND, tech.requiredTechOR));
        }

        internal void SaveTech(EventNode techAnd, EventNode techOr, out List<string> techAndList, out string techAndString, out List<string> techOrList, out string techOrString)
        {
            techAndList = [.. techAnd.Children.Select(node => node.Data)];
            techOrList = [.. techOr.Children.Select(node => node.Data)];

            techAndString = screen.RequiredTechArrayToString(techAndList);
            techOrString = screen.RequiredTechArrayToString(techOrList);
        }

        internal ParameterCondition CollectConditions(IEnumerable<string> techAnd, IEnumerable<string> techOr)
        {
            List<ParameterCondition> conditionList = [];

            if (techAnd != null)
            {
                conditionList.AddRange(techAnd.Select(id => new ParameterCondition() { techTrigger = new() { triggered = true, techID = id } }));
            }

            if (techOr != null)
            {
                conditionList.AddRange(techOr.Select(id => new ParameterCondition() { techTrigger = new() { triggered = false, techID = id } }));
            }

            return new() { parameterConditions = [.. conditionList] };
        }

        protected bool Valid()
        {
            return screen != null;
        }

        internal TechManagementScreen screen = null;
    }
}
