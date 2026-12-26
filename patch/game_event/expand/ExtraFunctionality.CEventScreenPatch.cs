using HarmonyLib;
using System;
using SCPlus.plugin;
using System.Linq;

namespace SCPlus.patch.game_event
{
    internal static partial class ExtraFunctionality
    {
        [HarmonyPatch(typeof(CEventScreen))]
        internal static class CEventScreenPatch
        {
            // Backwards compatibility: split into two outcomes (evolveRandomTech + eventLockTech)
            // if coming from an earlier version of the mod, and it includes both effects

            [HarmonyPatch(nameof(CEventScreen.TreeFromXML))]
            [HarmonyPrefix]
            private static void LoadPatch(GameEvent event_)
            {
                if (!Config.expandEventFunctionality.Value)
                {
                    return;
                }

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
