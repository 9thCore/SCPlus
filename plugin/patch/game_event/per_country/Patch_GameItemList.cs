using HarmonyLib;
using SCPlus.general;
using SCPlus.plugin.func.game_event.per_country;

namespace SCPlus.plugin.patch.game_event.per_country
{
    internal static class Patch_GameItemList
    {
        [HarmonyPatch(typeof(GameItemList), nameof(AddElement))]
        private static class AddElement
        {
            private static void Postfix(GameItemList __instance, GameItemElement element)
            {
                if (!Config.perCountryEventFunctionality.Value
                    || __instance is not EventList
                    || element is not EventListElement eventElement)
                {
                    return;
                }

                if (PerCountryFunctionality.creatingPerCountryEvent || PerCountryFunctionality.perCountryEvents.Contains(eventElement.Event))
                {
                    PerCountryFunctionality.EmphasizeEvent(eventElement);
                }
                else
                {
                    PerCountryFunctionality.DeEmphasizeEvent(eventElement);
                }

                if (PerCountryFunctionality.creatingPerCountryEvent)
                {
                    PerCountryFunctionality.perCountryEvents.Add(eventElement.Event);
                    PerCountryFunctionality.creatingPerCountryEvent = false;
                }
            }
        }
    }
}
