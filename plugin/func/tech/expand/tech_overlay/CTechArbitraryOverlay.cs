using SCPlus.plugin.func.game_event.expand.tech_overlay;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SCPlus.plugin.func.tech.expand.tech_overlay
{
    internal abstract class CTechArbitraryOverlay : CTechSelectionOverlay
    {
        public override EventNode SyntaxTree
        {
            get => BlankTree;
            set { }
        }

        protected override EventNode Construct(IEnumerable<string> positive, IEnumerable<string> negative)
            => throw new System.NotImplementedException();

        internal TechManagementScreen screen = null;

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

            // Ensure the tech cannot be changed in the tree while this is being edited
            screen.techTree.enabled = false;
        }

        public override void Exit()
        {
            base.Exit();
            screen.techTree.enabled = true;
        }

        internal abstract void SaveData(EventNode techAnd, EventNode techOr, Technology tech);
        internal abstract void CollectData(Technology tech);

        internal void SaveTech(EventNode positive, EventNode negative, out List<string> positiveList, 
            out string positiveString, out List<string> negativeList, out string negativeString)
        {
            positiveList = [.. positive.Children.Select(node => node.Data)];
            negativeList = [.. negative.Children.Select(node => node.Data)];

            positiveString = screen.RequiredTechArrayToString(positiveList);
            negativeString = screen.RequiredTechArrayToString(negativeList);
        }

        protected ParameterCondition CollectConditions(IEnumerable<string> techAnd, IEnumerable<string> techOr)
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

        protected ParameterCondition CollectConditions(IEnumerable<string> combined, Func<string, bool> isPositive, Func<string, string> cleanup)
        {
            List<ParameterCondition> conditionList = [];

            if (combined != null)
            {
                conditionList.AddRange(combined.Select(
                    id => new ParameterCondition() { techTrigger = new() { triggered = isPositive(id), techID = cleanup(id) } }));
            }

            return new() { parameterConditions = [.. conditionList] };
        }

        protected bool Valid()
        {
            return screen != null;
        }
    }
}
