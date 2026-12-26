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
            [HarmonyPatch(nameof(CEventScreen.TreeFromXML))]
            [HarmonyPrefix]
            private static void LoadPatch(GameEvent event_)
            {
                if (event_.eventOutcomes.Length == 0)
                {
                    return;
                }

                EventOutcome last = event_.eventOutcomes.Last();
                DiseaseEffect effect = last.diseaseEffect;

                if (effect == null || !effect.evolveRandomTech
                    || effect.eventLockTech == null || effect.eventLockTech.Length == 0)
                {
                    return;
                }

                // Backwards compatibility: split into two outcomes (evolveRandomTech + eventLockTech)
                // if coming from an earlier version of the mod, and it includes both effects

                Plugin.LogInfo($"[BACKWARDS COMPATIBILITY] Split event settings into outcomes:\n- {nameof(effect.evolveRandomTech)}\n- {nameof(effect.eventLockTech)}");

                EventOutcome[] array = event_.eventOutcomes;
                Array.Resize(ref array, event_.eventOutcomes.Length - 1);

                event_.eventOutcomes = [new() {
                    logicalOp = last.logicalOp,
                    diseaseEffect = new() {
                        evolveRandomTech = effect.evolveRandomTech,
                        randomTech = effect.randomTech
                    }
                }, new() {
                    logicalOp = last.logicalOp,
                    diseaseEffect = new() {
                        eventLockTech = effect.eventLockTech
                    }
                }, ..array];
            }
        }
    }
}
