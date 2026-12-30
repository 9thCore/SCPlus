using SCPlus.general;
using static SCPlus.plugin.func.variable.VariableBuilder;

namespace SCPlus.plugin.func.variable
{
    internal class VariableRegister
    {
        internal static void Awake()
        {
            if (!Config.exposeMoreVariables.Value)
            {
                return;
            }

            new VariableBuilder("custom_global_variable_6", "World")
                .Category(CategoryType.CUSTOM)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.SUPER_ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("local_cure_research", "Country")
                .Category(CategoryType.HUMAN_RESPONSE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .Condition()
                .Outcome()
                .Expression()
                .Register();

            new VariableBuilder("transmission_extra_cost", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("transmission_cost_increase", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsBoolean(BoolTypes.UI_True | BoolTypes.UI_False)
                .Register();

            new VariableBuilder("symptom_extra_cost", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("symptom_cost_increase", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsBoolean(BoolTypes.UI_True | BoolTypes.UI_False)
                .Register();

            new VariableBuilder("ability_extra_cost", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("ability_cost_increase", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsBoolean(BoolTypes.UI_True | BoolTypes.UI_False)
                .Register();

            new VariableBuilder("infected_this_turn", "World")
                .Category(CategoryType.POPULATION)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .Condition()
                .Expression()
                .Register();

            new VariableBuilder("dead_this_turn", "World")
                .Category(CategoryType.POPULATION)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .Condition()
                .Expression()
                .Register();

            new VariableBuilder("zombies_this_turn", "World")
                .Category(CategoryType.ZOMBIE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .Condition()
                .Expression()
                .Register();

            new VariableBuilder("infected_apes_this_turn", "World")
                .Category(CategoryType.APE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .Condition()
                .Expression()
                .Register();

            new VariableBuilder("transmission_devolve_cost", "World")
                .Category(CategoryType.GENERAL)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.BASIC)
                .AsNumber()
                .Register();

            new VariableBuilder("transmission_devolve_cost_increase", "World")
                .Category(CategoryType.GENERAL)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.BASIC)
                .AsNumber()
                .Register();

            new VariableBuilder("symptom_devolve_cost", "World")
                .Category(CategoryType.GENERAL)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.BASIC)
                .AsNumber()
                .Register();

            new VariableBuilder("symptom_devolve_cost_increase", "World")
                .Category(CategoryType.GENERAL)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.BASIC)
                .AsNumber()
                .Register();

            new VariableBuilder("ability_devolve_cost", "World")
                .Category(CategoryType.GENERAL)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.BASIC)
                .AsNumber()
                .Register();

            new VariableBuilder("ability_devolve_cost_increase", "World")
                .Category(CategoryType.GENERAL)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.BASIC)
                .AsNumber()
                .Register();

            new VariableBuilder("transmission_random_mutations", "World")
                .Category(CategoryType.DISEASE_EFFECTS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsBoolean(BoolTypes.UI_True | BoolTypes.UI_False)
                .Register();

            new VariableBuilder("ability_random_mutations", "World")
                .Category(CategoryType.DISEASE_EFFECTS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsBoolean(BoolTypes.UI_True | BoolTypes.UI_False)
                .Register();

            new VariableBuilder("aa_cost_modifier", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("Change_fort_state", "Country")
                .Category(CategoryType.GENERAL)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsEnum(typeof(EFortState))
                .Register();

            new VariableBuilder("Change_ape_lab_state", "Country")
                .Category(CategoryType.APE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsEnum(typeof(EApeLabState))
                .Register();

            new VariableBuilder("Change_ape_colony_state", "Country")
                .Category(CategoryType.APE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsEnum(typeof(EApeColonyState))
                .Register();

            new VariableBuilder("country_number", "Country")
                .Category(CategoryType.COUNTRY_DATA)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.SUPER_ADVANCED)
                .Condition()
                .Expression()
                .Register();

            new VariableBuilder("D2ZOverride", "Country")
                .Category(CategoryType.POPULATION)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("I2ZOverride", "Country")
                .Category(CategoryType.POPULATION)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("H2ZOverride", "Country")
                .Category(CategoryType.POPULATION)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("Z2DOverride", "Country")
                .Category(CategoryType.POPULATION)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("H2DOverride", "Country")
                .Category(CategoryType.POPULATION)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("flask_broken", "Country")
                .Category(CategoryType.HUMAN_RESPONSE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("flask_researched", "Country")
                .Category(CategoryType.HUMAN_RESPONSE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("flask_empty", "Country")
                .Category(CategoryType.HUMAN_RESPONSE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("vampire_obituary_count", "Country")
                .Category(CategoryType.VAMPIRE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("global_infectiousness", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("global_severity", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("global_lethality", "World")
                .Category(CategoryType.DISEASE_STATS)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsNumber()
                .Register();

            new VariableBuilder("Change_castle_state", "Country")
                .Category(CategoryType.VAMPIRE)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsEnum(typeof(ECastleState))
                .Register();

            new VariableBuilder("crystal_terrain", "Country")
                .Category(CategoryType.COUNTRY_DATA)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsCustomType(typeof(float), typeof(Country))
                .AsNumber()
                .Register();

            new VariableBuilder("shatter_animation_seconds", "Country")
                .Category(CategoryType.COUNTRY_DATA)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsCustomType(typeof(float), typeof(Country))
                .AsNumber()
                .Register();

            new VariableBuilder("inert_state", "Country")
                .Category(CategoryType.COUNTRY_DATA)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.ADVANCED)
                .AsCustomType(typeof(SCPlus_InertStateDummy), typeof(Country))
                .AsCheckableEnum(typeof(SCPlus_InertStateDummy))
                .Register();

            new VariableBuilder("continent_type", "Country")
                .Category(CategoryType.COUNTRY_DATA)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.BASIC)
                .AsCustomType(typeof(SCPlus_ContinentTypeDummy), typeof(Country))
                .AsCheckableEnum(typeof(SCPlus_ContinentTypeDummy), settable: false)
                .Register();

            new VariableBuilder("is_nexus_continent", "Country")
                .Category(CategoryType.COUNTRY_DATA)
                .DefaultSCPlusTranslation()
                .Complexity(ComplexityType.BASIC)
                .AsCustomType(typeof(bool), typeof(LocalDisease))
                .AsBoolean(BoolTypes.UI_True | BoolTypes.UI_False, settable: false)
                .Register();
        }
    }
}