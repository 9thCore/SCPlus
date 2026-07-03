using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System.Collections.Generic;
using System.IO;

namespace SCPlus.patch.general_fixes
{
    [HarmonyPatch]
    internal static class CountryExporterPatch
    {
        [HarmonyPatch(typeof(CountryExporter), nameof(CountryExporter.CountryWrite))]
        private static class CountryWrite
        {
            private static void ILManipulator(ILContext ctx)
            {
                // Future-proof
                if (!ShouldApply())
                {
                    return;
                }

                ILCursor cursor = new(ctx);

                cursor
                    .GotoNext(instruction => instruction.MatchLdfld<Country>(nameof(Country.name)))
                    .Emit(OpCodes.Ldarg_0).Emit(OpCodes.Ldloc_1)
                    .EmitDelegate((StringWriter writer, Country country) =>
                    {
                        writer.WriteLine(" continent:{0}", GetContinent(country));
                    });
            }
        }
        private enum Continent
        {
            North_America,
            South_America,
            Europe,
            Africa,
            Asia
        }

        private static Continent GetContinent(Country country)
        {
            string id = country.id;

            if (!CurrentContinent.TryGetValue(id, out var continent)
                && !DefaultContinent.TryGetValue(id, out continent))
            {
                throw new System.Exception($"Could not find continent for {id}");
            }

            return continent;
        }

        private static bool ShouldApply() => typeof(Country).GetProperty("continent") == null;

        private static readonly Dictionary<string, Continent> CurrentContinent = [];

        private static readonly Dictionary<string, Continent> DefaultContinent = new()
        {
            { "usa", Continent.North_America },
            { "canada", Continent.North_America },
            { "greenland", Continent.North_America },
            { "mexico", Continent.North_America },
            { "caribbean", Continent.North_America },
            { "brazil", Continent.South_America },
            { "argentina", Continent.South_America },
            { "central_america_upper", Continent.South_America },
            { "south_america_upper", Continent.South_America },
            { "bolivia", Continent.South_America },
            { "peru", Continent.South_America },
            { "iceland", Continent.Europe },
            { "spain", Continent.Europe },
            { "united_kingdom", Continent.Europe },
            { "france", Continent.Europe },
            { "germany", Continent.Europe },
            { "italy", Continent.Europe },
            { "poland", Continent.Europe },
            { "ukraine", Continent.Europe },
            { "norway", Continent.Europe },
            { "sweden", Continent.Europe },
            { "finland", Continent.Europe },
            { "russia", Continent.Europe },
            { "turkey", Continent.Europe },
            { "balcan_states", Continent.Europe },
            { "baltic_states", Continent.Europe },
            { "central_european_states", Continent.Europe },
            { "madagascar", Continent.Africa },
            { "egypt", Continent.Africa },
            { "east_africa", Continent.Africa },
            { "western_africa", Continent.Africa },
            { "central_africa", Continent.Africa },
            { "morroco", Continent.Africa },
            { "libya", Continent.Africa },
            { "sudan", Continent.Africa },
            { "south_africa", Continent.Africa },
            { "middle_east", Continent.Africa },
            { "soudi_arabia", Continent.Africa },
            { "iraq", Continent.Africa },
            { "botswana", Continent.Africa },
            { "zimbabwe", Continent.Africa },
            { "angola", Continent.Africa },
            { "algeria", Continent.Africa },
            { "indonesia", Continent.Asia },
            { "new_zealand", Continent.Asia },
            { "philipines", Continent.Asia },
            { "south_east_asia", Continent.Asia },
            { "australia", Continent.Asia },
            { "china", Continent.Asia },
            { "india", Continent.Asia },
            { "japan", Continent.Asia },
            { "koreas", Continent.Asia },
            { "central_asia", Continent.Asia },
            { "pakistan", Continent.Asia },
            { "afghanistan", Continent.Asia },
            { "iran", Continent.Asia },
            { "papua", Continent.Asia },
            { "kazakhstan", Continent.Asia }
        };
    }
}
