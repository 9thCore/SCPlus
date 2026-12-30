using HarmonyLib;
using SCPlus.general;
using SCPlus.plugin.func.game_event.per_country;
using System.Collections.Generic;
using System.Linq;

namespace SCPlus.plugin.patch.game_event.per_country
{
    internal static class Patch_ScenarioCreatorAPI
    {
        [HarmonyPatch(typeof(ScenarioCreatorAPI), nameof(ClearScenarioInformation))]
        private static class ClearScenarioInformation
        {
            private static void Postfix()
            {
                PerCountryFunctionality.perCountryEvents.Clear();
                PerCountryFunctionality.subEvents.Clear();
                PerCountryFunctionality.creatingPerCountryEvent = false;
            }
        }

        [HarmonyPatch(typeof(ScenarioCreatorAPI), nameof(LocalImport))]
        private static class LocalImport
        {
            private static void Postfix(ScenarioCreatorAPI __instance)
            {
                List<GameEvent> subEventList = [];
                Dictionary<string, GameEvent> perCountryEventsWithTemplate = [];

                foreach (GameEvent gameEvent in __instance.GameEvents)
                {
                    if (PerCountryFunctionality.IsSubEvent(gameEvent))
                    {
                        subEventList.Add(gameEvent);

                        if (!perCountryEventsWithTemplate.ContainsKey(PerCountryFunctionality.GetSubEventRealName(gameEvent)))
                        {
                            perCountryEventsWithTemplate.Add(PerCountryFunctionality.GetSubEventRealName(gameEvent), gameEvent);
                        }
                    }
                }

                foreach (GameEvent gameEvent in subEventList)
                {
                    __instance.GameEvents.Remove(gameEvent);
                }

                foreach (KeyValuePair<string, GameEvent> pair in perCountryEventsWithTemplate)
                {
                    GameEvent template = pair.Value;

                    GameEvent superEvent = template.Clone();
                    superEvent.name = PerCountryFunctionality.GetSubEventRealName(template);

                    if (superEvent.localCondition != null
                        && superEvent.localCondition.parameterConditions != null
                        && superEvent.localCondition.parameterConditions.Length > 0)
                    {
                        ParameterCondition condition = superEvent.localCondition.parameterConditions.Last();
                        if (PerCountryFunctionality.GetSubEventCountry(superEvent) != null)
                        {
                            superEvent.localCondition.parameterConditions = [.. superEvent.localCondition.parameterConditions.Except([condition])];
                        }
                    }

                    PerCountryFunctionality.perCountryEvents.Add(superEvent);
                    __instance.GameEvents.Add(superEvent);
                }
            }
        }

        [HarmonyPatch(typeof(ScenarioCreatorAPI), nameof(LocalExport))]
        private static class LocalExport
        {
            private static void Prefix(ScenarioCreatorAPI __instance, ref List<GameEvent> __state)
            {
                __state = [];

                foreach (GameEvent gameEvent in PerCountryFunctionality.perCountryEvents)
                {
                    if (!__instance.GameEvents.Contains(gameEvent))
                    {
                        continue;
                    }

                    __instance.GameEvents.Remove(gameEvent);
                    __state.Add(gameEvent);

                    foreach (Country country in __instance.Countries)
                    {
                        GameEvent currentEvent = gameEvent.Clone();

                        currentEvent.localCondition ??= new()
                        {
                            parameterConditions = []
                        };

                        currentEvent.localCondition.parameterConditions = currentEvent.localCondition.parameterConditions.AddToArray(new()
                        {
                            target = EReflectionTarget.COUNTRY,
                            fieldName = nameof(Country.id),
                            comparison = ParameterCondition.EComparison.EQUALS,
                            mapOperation = EMapOp.SELF,
                            sumOperation = EMapOp.SELF,
                            val = country.id
                        });

                        currentEvent.name = PerCountryFunctionality.GetSubEventName(gameEvent, country);
                        __instance.GameEvents.Add(currentEvent);
                        PerCountryFunctionality.subEvents.Add(currentEvent);
                    }
                }
            }

            private static void Postfix(ScenarioCreatorAPI __instance, List<GameEvent> __state)
            {
                foreach (GameEvent gameEvent in PerCountryFunctionality.subEvents)
                {
                    __instance.GameEvents.Remove(gameEvent);
                }

                foreach (GameEvent gameEvent in __state)
                {
                    __instance.GameEvents.Add(gameEvent);
                }

                PerCountryFunctionality.subEvents.Clear();
            }
        }
    }
}
