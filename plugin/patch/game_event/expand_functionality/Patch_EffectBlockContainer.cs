using HarmonyLib;
using SCPlus.general.access;
using SCPlus.plugin.func.game_event.expand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCPlus.plugin.patch.game_event.expand_functionality
{
    internal static class Patch_EffectBlockContainer
    {
        [HarmonyPatch(typeof(EffectBlockContainer), nameof(TreeFromXML))]
        private static class TreeFromXML
        {
            private static void Postfix(EventOutcome outcome, ref EventNode __result)
            {
                if (outcome.diseaseEffect == null) return;

                var effect = outcome.diseaseEffect;

                if (effect.evolveRandomTech)
                {
                    __result.Children.Add(ExtraFunctionality.EvolveRandomTech(effect.randomTech));
                }
                if (effect.deEvolveRandomTech)
                {
                    __result.Children.Add(ExtraFunctionality.DevolveRandomTech());
                }
                if (effect.eventLockTech != null)
                {
                    __result.Children.Add(ExtraFunctionality.HideTech(effect.eventLockTech.Select(ExtraFunctionality.FromEventLock)));
                }
                if (effect.Get(ExtraFunctionality.padlock) != null)
                {
                    __result.Children.Add(ExtraFunctionality.LockTech(effect.Get(ExtraFunctionality.padlock).Select(ExtraFunctionality.FromEventLock)));
                }
                if (effect.Get(ExtraFunctionality.evolve) != null)
                {
                    __result.Children.Add(ExtraFunctionality.EvolveTech(effect.Get(ExtraFunctionality.evolve)));
                }
                if (effect.Get(ExtraFunctionality.aaMakeAvailable) != null)
                {
                    __result.Children.Add(ExtraFunctionality.AAMakeAvailable(effect.Get(ExtraFunctionality.aaMakeAvailable)));
                }
            }
        }
    }
}
