using HarmonyLib;
using SCPlus.general;
using SCPlus.plugin.func.game_event.expand;
using System;
using System.Linq;

namespace SCPlus.plugin.patch.game_event.expand_functionality
{
    internal static class Patch_CEventScreen
    {
        [HarmonyPatch(typeof(CEventScreen), nameof(Initialise))]
        internal static class Initialise
        {
            private static void Postfix()
            {
                ExtraFunctionality.Register();
            }
        }

        // Backwards compatibility: split into two outcomes (evolveRandomTech + eventLockTech)
        // if coming from an earlier version of the mod, and it includes both effects

        [HarmonyPatch(typeof(CEventScreen), nameof(TreeFromXML))]
        private static class TreeFromXML
        {
            private static void Prefix(GameEvent event_)
            {
                if (event_.eventOutcomes.Length == 0)
                {
                    return;
                }

                EventOutcome last = event_.eventOutcomes.Last();
                DiseaseEffect effect = last.diseaseEffect;

                // Under normal conditions, "Always" outcome blocks cannot ever have multiple of these
                // it's only  the advanced blocks that have combined properties.
                // Conveniently, the event settings are the only situation of such an "Always" block!
                // (Barring external event editing)
                if (last.logicalOp != EventOutcome.ELogicalOp.ALWAYS
                    || effect == null || !effect.evolveRandomTech
                    || effect.eventLockTech == null || effect.eventLockTech.Length == 0)
                {
                    return;
                }

                Plugin.LogInfo($"[BACKWARDS COMPATIBILITY] Split event settings into outcomes:\n- {nameof(effect.evolveRandomTech)}\n- {nameof(effect.eventLockTech)}");

                EventOutcome[] array = event_.eventOutcomes;
                Array.Resize(ref array, event_.eventOutcomes.Length - 1);

                event_.eventOutcomes = [..array, new() {
                    logicalOp = EventOutcome.ELogicalOp.ALWAYS,
                    diseaseEffect = new() {
                        evolveRandomTech = effect.evolveRandomTech,
                        randomTech = effect.randomTech,
                        parameterEffects = []
                    }
                }, new() {
                    logicalOp = EventOutcome.ELogicalOp.ALWAYS,
                    diseaseEffect = new() {
                        eventLockTech = effect.eventLockTech,
                        parameterEffects = []
                    }
                }];
            }
        }
    }
}
