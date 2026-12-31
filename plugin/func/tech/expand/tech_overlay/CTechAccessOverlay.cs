using SCPlus.general;
using SCPlus.general.access;
using System.Linq;

namespace SCPlus.plugin.func.tech.expand.tech_overlay
{
    internal class CTechAccessOverlay : CTechArbitraryOverlay
    {
        public void Set(IAccess<Technology, string> access)
        {
            this.access = access;
        }

        internal override void SaveData(EventNode positive, EventNode negative, Technology tech)
        {
            SaveTech(positive, negative, out var positiveList, out _, out var negativeList, out _);
            tech.Set(access, Util.ListToString(positiveList.Concat(negativeList.Select(id => $"-{id}"))));
        }

        internal override void CollectData(Technology tech)
        {
            SetData(CollectConditions(Util.StringToList(tech.Get(access)), id => !id.StartsWith("-"), id => id.TrimStart('-')));
        }

        private IAccess<Technology, string> access;
    }
}
