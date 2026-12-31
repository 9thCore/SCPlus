using SCPlus.general;
using SCPlus.plugin.func.lang;

namespace SCPlus.plugin.func.lang.localization
{
    [LocalizationHandler(
        language: LANGUAGE,
        moreVariables: nameof(MoreVariableTranslations),
        extraFunctionality: nameof(ExtraFunctionalityTranslations),
        perCountry: nameof(PerCountryTranslations),
        techExtraFunctionality: nameof(TechExtraFunctionalityTranslations),
        patchedVariables: nameof(PatchedVariableNamesTranslations),
        widenedAccess: nameof(WidenedAccessVariableTranslations),
        describeVariableType: nameof(DescribeVariableTypeTranslations),
        exposeDiseaseColors: nameof(ExposeDiseaseColorsTranslations),
        liftTechTypeCheck: nameof(LiftTechTypeCheckTranslations))]
    internal static class LocalizationEnglish
    {
        private const string LANGUAGE = "English";

        internal static void MoreVariableTranslations()
        {
            LanguageRegister.RegisterSCPlusVariableFromExisting(
                LANGUAGE,
                "custom_global_variable_6");

            LanguageRegister.RegisterSCPlusVariableFromExisting(
                LANGUAGE,
                "local_cure_research",
                tooltipSuffix: $"\n{LanguageRegister.SCPLUS_PREFIX} Gets reset every turn, changes will not be kept");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "transmission_extra_cost",
                "Transmission extra cost",
                "Additional cost of Transmission traits. Increases for every Transmission trait evolved, unless the gene [Trans-Stasis] is used.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "transmission_cost_increase",
                "Transmission cost increase",
                "Whether Transmissions will increase in cost after being bought. False if the gene [Trans-Stasis] is used, true otherwise.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "symptom_extra_cost",
                "Symptom extra cost",
                "Additional cost of Symptom traits. Increases for every Symptom trait evolved, unless the gene [Sympto-Stasis] is used.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "symptom_cost_increase",
                "Symptom cost increase",
                "Whether Symptoms will increase in cost after being bought. False if the gene [Sympto-Stasis] is used, true otherwise.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "ability_extra_cost",
                "Ability extra cost",
                "Additional cost of Ability traits. Increases for every Ability trait evolved, unless the gene [Patho-Stasis] is used.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "ability_cost_increase",
                "Ability cost increase",
                "Whether Ability will increase in cost after being bought. False if the gene [Patho-Stasis] is used, true otherwise.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "infected_this_turn",
                "Infected last turn",
                "Number of new infected humans last turn (one turn behind Daily Infections in Disease Overview).");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "dead_this_turn",
                "Dead last turn",
                "Number of new dead humans last turn (one turn behind Daily Deaths in Disease Overview).");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "zombies_this_turn",
                "Zombies last turn",
                "Number of new zombies last turn.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "infected_apes_this_turn",
                "Infected apes last turn",
                "Number of new infected apes last turn.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "transmission_devolve_cost",
                "Transmission devolve cost",
                "Cost penalty applied when trying to devolve Transmission trait. Increases by [Transmission devolve cost increase] on Transmission trait devolve.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "transmission_devolve_cost_increase",
                "Transmission devolve cost increase",
                "How much the cost penalty increases on Transmission trait devolve. Defaults to 1, or 0 if the gene [Translesion +] is used.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "symptom_devolve_cost",
                "Symptom devolve cost",
                "Cost penalty applied when trying to devolve Symptom trait. Increases by [Symptom devolve cost increase] on Symptom trait devolve.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "symptom_devolve_cost_increase",
                "Symptom devolve cost increase",
                "How much the cost penalty increases on Symptom trait devolve. Defaults to 1, or 0 if the gene [Translesion +] is used.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "ability_devolve_cost",
                "Ability devolve cost",
                "Cost penalty applied when trying to devolve Ability trait. Increases by [Ability devolve cost increase] on Ability trait devolve.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "ability_devolve_cost_increase",
                "Ability devolve cost increase",
                "How much the cost penalty increases on Ability trait devolve. Defaults to 1, or 0 if the gene [Translesion +] is used.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "transmission_random_mutations",
                "Transmission random mutations",
                "Whether Transmission traits can randomly mutate like Symptom traits. False by default, true if the gene [Base Oxidisation] is used.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "ability_random_mutations",
                "Ability random mutations",
                "Whether Ability traits can randomly mutate like Symptom traits. False by default, true if the gene [Base Hydrolysis] is used.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "aa_cost_modifier",
                "AA cost modifier",
                "Extra value applied to Active Ability costs. Positive values decrease cost, negative values increase. Cost cannot go below 1.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "Change_fort_state",
                "Change Fort State",
                "Activate, destroy or remove the Z Com/Templar fort in the country.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "Change_ape_lab_state",
                "Change Ape Lab State",
                "Activate, deactivate, destroy or remove the ape lab in the country.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "Change_ape_colony_state",
                "Change Ape Colony State",
                "Activate, destroy or remove the ape colony in the country.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "country_number",
                "Country ID",
                "Numerical ID used to represent the current country.\nUseful for reliably picking a country randomly, by rolling a number between 1 and 58 (and checking equality with this variable).");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "D2ZOverride",
                "Additional zombies (dead)",
                "Extra number of people that will be moved from dead population to zombie population in a country that turn. Does nothing if plague is not Necroa");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "I2ZOverride",
                "Additional zombies (infected)",
                "Extra number of people that will be moved from infected population to zombie population in a country that turn.  Does nothing if plague is not Necroa");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "H2ZOverride",
                "Additional zombies (healthy)",
                "Extra number of people that will be moved from healthy population to zombie population in a country that turn.  Does nothing if plague is not Necroa");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "Z2DOverride",
                "Additional deaths (zombie)",
                "Extra number of people that will be moved from zombie population to dead population in a country that turn. Does nothing if plague is not Necroa");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "H2DOverride",
                "Additional deaths (healthy)",
                "Extra number of people that will be moved from healthy population to dead population in a country that turn");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "flask_broken",
                "Broken flasks",
                "Number of broken research flasks in the country. In the range [0, 10]. Gets set every turn.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "flask_researched",
                "Active flasks",
                "Number of active research flasks in the country. In the range [0, 10]. Gets set every turn.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "flask_empty",
                "Inactive flasks",
                "Number of inactive research flasks in the country. In the range [0, 10]. Gets set every turn.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "vampire_obituary_count",
                "Vampire obituary count",
                "Local vampire death count. Increases by 1 when a vampire dies, but gets reset to 0 by a main-game event and causes a pop-up (cannot be disabled). A custom event that resets this should run before the main-game event, though");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "global_infectiousness",
                "Real Infectivity",
                "The actual infectivity value, as can be seen in the trend graph. May exceed the \"Infectivity\" value for up to a day, after which it is limited, as it acts as a \"maximum\" value. Otherwise, will trend towards the aforementioned maximum, in a roughly exponential manner.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "global_severity",
                "Real Severity",
                "The actual severity value, as can be seen in the trend graph. May exceed the \"Severity\" value for up to a day, after which it is limited, as it acts as a \"maximum\" value. Otherwise, will trend towards the aforementioned maximum, in a roughly exponential manner.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "global_lethality",
                "Real Lethality",
                "The actual lethality value, as can be seen in the trend graph. May exceed the \"Lethality\" value for up to a day, after which it is limited, as it acts as a \"maximum\" value. Otherwise, will trend towards the aforementioned maximum, in a roughly exponential manner.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "Change_castle_state",
                "Change Vampire Lair/Castle State",
                "Activate, destroy or remove the vampire lair in the country.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "crystal_terrain",
                "Crystal terrain",
                "How much the terrain in this country should be Xenolith crystallized, in the range [0, 1]. 0 is normal, 1 is completely crystallised.\n" +
                "Does nothing besides the visual effect, and will not update by itself, if not on the Xenolith disease type.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "shatter_animation_seconds",
                "Shatter days left",
                "How many days left the shatter active ability has in this country. Can be set to a positive value to display the visual effect.\n" +
                "Does nothing besides the visual effect, and will not update by itself, if not on the Xenolith disease type.");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "inert_state",
                "Inert state",
                "Whether the country is currently inert from Xenolith meteors. Can be set to be enabled to display the visual effect.\n" +
                "Does nothing besides the visual effect, and will not update by itself, if not on the Xenolith disease type.");

            LanguageRegister.RegisterLine(LANGUAGE, "UI_Enum_IS_INERT", $"{LanguageRegister.SCPLUS_PREFIX} Inert");
            LanguageRegister.RegisterLine(LANGUAGE, "UI_Enum_NOT_INERT", $"{LanguageRegister.SCPLUS_PREFIX} Not inert");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "continent_type",
                "Continent",
                "What continent the country is part of");

            LanguageRegister.RegisterLine(LANGUAGE, "UI_Enum_NORTH_AMERICA", $"{LanguageRegister.SCPLUS_PREFIX} North America");
            LanguageRegister.RegisterLine(LANGUAGE, "UI_Enum_SOUTH_AMERICA", $"{LanguageRegister.SCPLUS_PREFIX} South America");
            LanguageRegister.RegisterLine(LANGUAGE, "UI_Enum_AFRICA", $"{LanguageRegister.SCPLUS_PREFIX} Africa");
            LanguageRegister.RegisterLine(LANGUAGE, "UI_Enum_EUROPE", $"{LanguageRegister.SCPLUS_PREFIX} Europe");
            LanguageRegister.RegisterLine(LANGUAGE, "UI_Enum_ASIA", $"{LanguageRegister.SCPLUS_PREFIX} Asia");

            LanguageRegister.RegisterSCPlusVariable(
                LANGUAGE,
                "is_nexus_continent",
                "In origin continent",
                "Whether the country is part of the same continent as the starting country");
        }

        internal static void ExtraFunctionalityTranslations()
        {
            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_random_tech"),
                $"{LanguageRegister.SCPLUS_PREFIX} Mutate Random Technology");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_random_tech_summary_null"),
                $"{LanguageRegister.SCPLUS_PREFIX} Mutate Random Technology (Any)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_random_tech_summary_one"),
                $"{LanguageRegister.SCPLUS_PREFIX} Mutate Technology ({{0}})");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_random_tech_summary_multiple"),
                $"{LanguageRegister.SCPLUS_PREFIX} Mutate Random Technology (Multiple)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "devolve_random_tech"),
                $"{LanguageRegister.SCPLUS_PREFIX} Devolve Random Technology");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "devolve_random_tech_summary"),
                $"{LanguageRegister.SCPLUS_PREFIX} Devolve Random Technology (Any)");

            LanguageRegister.RegisterTechScreen(
                LANGUAGE,
                LanguageRegister.LocalizationKey.ExtraFunc,
                "Random",
                "Random Trait List",
                new()
                {
                    title = "Trait List",
                    instruction = "One of the following traits will be mutated when this event fires, if it can.\nIf left empty, will mutate any trait, instead.",
                    help = "Possible trait that will be mutated."
                });

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "hide_tech"),
                $"{LanguageRegister.SCPLUS_PREFIX} Hide Technology");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "hide_tech_summary_null"),
                $"{LanguageRegister.SCPLUS_PREFIX} Hide Technology (None)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "hide_tech_summary_one"),
                $"{LanguageRegister.SCPLUS_PREFIX} Hide Technology ({{0}})");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "hide_tech_summary_multiple"),
                $"{LanguageRegister.SCPLUS_PREFIX} Hide Technology (Multiple)");

            LanguageRegister.RegisterTechScreen(
                LANGUAGE,
                LanguageRegister.LocalizationKey.ExtraFunc,
                "Hide",
                "Trait \"Event Hide\" Settings",
                new()
                {
                    title = "Hide Traits",
                    instruction = "The following traits will be \"event hidden\" when this event fires.",
                    help = "Existing trait(s) that will be \"event hidden\"."
                },
                new()
                {
                    title = "Show Traits",
                    instruction = "The following traits will be \"event unhidden\" when this event fires.",
                    help = "Existing trait(s) that will be \"event unhidden\"."
                });

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "lock_tech"),
                $"{LanguageRegister.SCPLUS_PREFIX} Lock Technology");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "lock_tech_summary_null"),
                $"{LanguageRegister.SCPLUS_PREFIX} Lock Technology (None)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "lock_tech_summary_one"),
                $"{LanguageRegister.SCPLUS_PREFIX} Lock Technology ({{0}})");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "lock_tech_summary_multiple"),
                $"{LanguageRegister.SCPLUS_PREFIX} Lock Technology (Multiple)");

            LanguageRegister.RegisterTechScreen(
                LANGUAGE,
                LanguageRegister.LocalizationKey.ExtraFunc,
                "Lock",
                "Trait \"Event Lock\" Settings",
                new()
                {
                    title = "Lock Traits",
                    instruction = "The following traits will be locked when this event fires.",
                    help = "Existing trait(s) that will be locked."
                },
                new()
                {
                    title = "Unlock Traits",
                    instruction = "The following traits will be unlocked when this event fires.",
                    help = "Existing trait(s) that will be unlocked."
                });

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_tech"),
                $"{LanguageRegister.SCPLUS_PREFIX} Evolve Technology");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_tech_summary_null"),
                $"{LanguageRegister.SCPLUS_PREFIX} Evolve Technology (None)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "evolve_tech_summary_one"),
                $"{LanguageRegister.SCPLUS_PREFIX} Evolve Technology ({{0}})");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "transfer_population"),
                $"{LanguageRegister.SCPLUS_PREFIX} Transfer Population");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "transfer_population_summary_null"),
                $"{LanguageRegister.SCPLUS_PREFIX} Transfer Population (Null)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "transfer_population_summary_multiple"),
                $"{LanguageRegister.SCPLUS_PREFIX} {{0}} -> {{1}}");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "transfer_population_overlay"),
                $"{LanguageRegister.SCPLUS_PREFIX} {{0}} -> {{1}}: {{2}}");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "transfer_population_overlay_summary"),
                $"{LanguageRegister.SCPLUS_PREFIX} Whatever the result of the equation will be, will be how much of the population will be transferred " +
                "from the first selection to the second. Choosing \"None\" as the first population type will have the effect of creating population " +
                "of the second type from thin air, while choosing as the second population type will have the effect of removing population of the " +
                "first type. A negative value reverses the process.\n" +
                "\"Immune\" and \"Susceptible\" seem to only be used by the original game in the Simian Flu, and will cause the country screen's " +
                "population information to no longer match up otherwise." +
                "\n(You might have to click multiple times to bring up the menu for the equation dropdowns. No idea why lol)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_none"),
                $"{LanguageRegister.SCPLUS_PREFIX} None");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_healthy"),
                $"{LanguageRegister.SCPLUS_PREFIX} Healthy");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_infected"),
                $"{LanguageRegister.SCPLUS_PREFIX} Infected");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_dead"),
                $"{LanguageRegister.SCPLUS_PREFIX} Dead");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_zombie"),
                $"{LanguageRegister.SCPLUS_PREFIX} Zombie/Vampire");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_ape_healthy"),
                $"{LanguageRegister.SCPLUS_PREFIX} Healthy (Ape)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_ape_infected"),
                $"{LanguageRegister.SCPLUS_PREFIX} Infected (Ape)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_ape_dead"),
                $"{LanguageRegister.SCPLUS_PREFIX} Dead (Ape)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_healthy_immune"),
                $"{LanguageRegister.SCPLUS_PREFIX} Healthy (Immune)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "population_healthy_susceptible"),
                $"{LanguageRegister.SCPLUS_PREFIX} Healthy (Susceptible)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "aa_make_available"),
                $"{LanguageRegister.SCPLUS_PREFIX} Activate Ability");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "aa_make_available_summary_null"),
                $"{LanguageRegister.SCPLUS_PREFIX} Activate Ability (None)");

            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.ExtraFunc, "aa_make_available_summary_one"),
                $"{LanguageRegister.SCPLUS_PREFIX} Activate Ability ({{0}})");
        }

        internal static void PerCountryTranslations()
        {
            LanguageRegister.RegisterLine(
                LANGUAGE,
                LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.PerCountry, "Button"),
                $"{LanguageRegister.SCPLUS_PREFIX} Create \"Per-Country\"");
        }

        internal static void TechExtraFunctionalityTranslations()
        {
            LanguageRegister.RegisterSetter(
                LANGUAGE,
                LanguageRegister.LocalizationKey.TechExtraFunc,
                "EventLocked",
                $"{LanguageRegister.SCPLUS_PREFIX} Event Hidden",
                $"Determines whether a trait is event hidden on start.\nWill not be visible or evolvable until shown through an event.{(Config.expandEventFunctionality.Value ? "\nCheck expanded event functionality for more information." : "\nEnable expanded event functionality for the ability to do that through the UI.")}");

            LanguageRegister.RegisterSetter(
                LANGUAGE,
                LanguageRegister.LocalizationKey.TechExtraFunc,
                "Padlocked",
                $"{LanguageRegister.SCPLUS_PREFIX} Lock",
                $"Determines whether the trait is locked on start.\nWill be visible, but not evolvable as it will show up as \"Locked\", until unlocked through an event.{(Config.expandEventFunctionality.Value ? "\nCheck expanded event functionality for more information." : "\nEnable expanded event functionality for the ability to do that through the UI.")}");

            LanguageRegister.RegisterStringSetter(
                LANGUAGE,
                LanguageRegister.LocalizationKey.TechExtraFunc,
                "PadlockID",
                $"{LanguageRegister.SCPLUS_PREFIX} Padlock Group",
                "Non-unique identifier that allows locking this trait by evolving another trait. See \"Padlock Groups\" for more information.",
                "Group ID");

            LanguageRegister.RegisterSetter(
                LANGUAGE,
                LanguageRegister.LocalizationKey.TechExtraFunc,
                "SkipIncreaseTypeCost",
                $"{LanguageRegister.SCPLUS_PREFIX} Skip Increase Type Cost",
                "Determines whether to skip increasing the cost of all traits in its category.");

            LanguageRegister.RegisterSetter(
                    LANGUAGE,
                    LanguageRegister.LocalizationKey.TechExtraFunc,
                    "ApplyPadlockID",
                    $"{LanguageRegister.SCPLUS_PREFIX} Lock & Unlock Traits",
                    "Traits which will be locked, or unlocked, when this trait is evolved.");

            LanguageRegister.RegisterLine(
                    LANGUAGE,
                    LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.TechExtraFunc, "ApplyPadlockID_Button"),
                    "Configure");

            LanguageRegister.RegisterTechScreen(
                    LANGUAGE,
                    LanguageRegister.LocalizationKey.TechExtraFunc,
                    "ApplyPadlockID",
                    "Lock Traits",
                    new()
                    {
                        title = "Lock traits",
                        instruction = "Every following trait will be locked after this one is evolved, if it was not already. The inverse is not true, it won't unlock anything after devolving!",
                        help = "Trait which will be locked after this one is evolved."
                    },
                    new()
                    {
                        title = "Unlock traits",
                        instruction = "Every following trait will be unlocked after this one is evolved, if it was not already. The inverse is not true, it won't lock anything after devolving!",
                        help = "Trait which will be unlocked after this one is evolved."
                    });

            LanguageRegister.RegisterSetter(
                    LANGUAGE,
                    LanguageRegister.LocalizationKey.TechExtraFunc,
                    "ApplyDevolveID",
                    $"{LanguageRegister.SCPLUS_PREFIX} Devolve & Evolve Traits",
                    "Traits which will be devolved, or evolved, when this trait is evolved.");

            LanguageRegister.RegisterLine(
                    LANGUAGE,
                    LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.TechExtraFunc, "ApplyDevolveID_Button"),
                    "Configure");

            LanguageRegister.RegisterTechScreen(
                    LANGUAGE,
                    LanguageRegister.LocalizationKey.TechExtraFunc,
                    "ApplyDevolveID",
                    "Devolve Traits",
                    new()
                    {
                        title = "Devolve traits",
                        instruction = "Every following trait will be devolved after this one is evolved, if it was evolved. The inverse is not true, it won't evolve anything after devolving!",
                        help = "Trait which will be devolved after this one is evolved."
                    },
                    new()
                    {
                        title = "Evolve traits",
                        instruction = "Every following trait will be evolved after this one is evolved, if it was not evolved. The inverse is not true, it won't devolve anything after devolving!",
                        help = "Trait which will be evolved after this one is evolved."
                    });

            if (Config.replaceTraitRequirement.Value)
            {
                LanguageRegister.RegisterSetter(
                    LANGUAGE,
                    LanguageRegister.LocalizationKey.TechExtraFunc,
                    "Requirement",
                    $"{LanguageRegister.SCPLUS_PREFIX} Requirements",
                    $"Traits that have to be evolved before this trait becomes available.\nCombines the \"And\" and \"Or\" lists.");

                LanguageRegister.RegisterLine(
                    LANGUAGE,
                    LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.TechExtraFunc, "Requirement_Button"),
                    "Configure");

                LanguageRegister.RegisterTechScreen(
                    LANGUAGE,
                    LanguageRegister.LocalizationKey.TechExtraFunc,
                    "Requirement",
                    "Tech Requirement Configuration",
                    new()
                    {
                        title = "Requires all of",
                        instruction = "Every following trait must be evolved before this trait becomes available.",
                        help = "Required trait before this trait becomes available."
                    },
                    new()
                    {
                        title = "Requires either",
                        instruction = "One of the following traits must be evolved before this trait becomes available.",
                        help = "One of the required traits before this trait becomes available."
                    });

                LanguageRegister.RegisterSetter(
                    LANGUAGE,
                    LanguageRegister.LocalizationKey.TechExtraFunc,
                    "RequirementNot",
                    $"{LanguageRegister.SCPLUS_PREFIX} Inverted Requirements",
                    $"Traits that have to not be evolved before this trait becomes available.\nCombines the \"And\" and \"Or\" lists.");

                LanguageRegister.RegisterLine(
                    LANGUAGE,
                    LanguageRegister.GetLocalizationTag(LanguageRegister.LocalizationKey.TechExtraFunc, "RequirementNot_Button"),
                    "Configure");

                LanguageRegister.RegisterTechScreen(
                    LANGUAGE,
                    LanguageRegister.LocalizationKey.TechExtraFunc,
                    "RequirementNot",
                    "Tech Requirement Configuration",
                    new()
                    {
                        title = "Requires none of",
                        instruction = "Every following trait must not be evolved before this trait becomes available.",
                        help = "Required to be unevolved trait before this trait becomes available."
                    },
                    new()
                    {
                        title = "Requires neither",
                        instruction = "One of the following traits must not be evolved before this trait becomes available.",
                        help = "One of the required traits to be unevolved before this trait becomes available."
                    });
            }
        }

        internal static void PatchedVariableNamesTranslations()
        {
            LanguageRegister.RegisterVariable(
                    LANGUAGE,
                    "Event_Variable_wealthy_country",
                    "Is wealthy country",
                    "Whether the country is wealthy");

            LanguageRegister.RegisterVariable(
                    LANGUAGE,
                    "Event_Variable_poverty_country",
                    "Is poor country",
                    "Whether the country is poor");

            LanguageRegister.RegisterVariable(
                    LANGUAGE,
                    "Event_Variable_urban_country",
                    "Is urban country",
                    "Whether the country is urban");

            LanguageRegister.RegisterVariable(
                    LANGUAGE,
                    "Event_Variable_rural_country",
                    "Is rural country",
                    "Whether the country is rural");

            LanguageRegister.RegisterVariable(
                    LANGUAGE,
                    "Event_Variable_hot_country",
                    "Is hot country",
                    "Whether the country is hot");

            LanguageRegister.RegisterVariable(
                    LANGUAGE,
                    "Event_Variable_cold_country",
                    "Is cold country",
                    "Whether the country is cold");

            LanguageRegister.RegisterVariable(
                    LANGUAGE,
                    "Event_Variable_humid_country",
                    "Is humid country",
                    "Whether the country is humid");

            LanguageRegister.RegisterVariable(
                    LANGUAGE,
                    "Event_Variable_arid_country",
                    "Is arid country",
                    "Whether the country is arid");
        }

        internal static void WidenedAccessVariableTranslations()
        {
            LanguageRegister.DefaultWidenAccess(LANGUAGE);
        }

        internal static void DescribeVariableTypeTranslations()
        {
            LanguageRegister.DefaultDescribeVariableTypes(LANGUAGE);
        }

        internal static void ExposeDiseaseColorsTranslations()
        {
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "DiseaseColor_Pink", $"{LanguageRegister.SCPLUS_PREFIX} Pink");
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "DiseaseColor_Xenolith", $"{LanguageRegister.SCPLUS_PREFIX} Xenolith");
        }

        internal static void LiftTechTypeCheckTranslations()
        {
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "UI_AA_reanimate", $"{LanguageRegister.SCPLUS_PREFIX} Zombie reanimate");
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "UI_AA_zombie_horde", $"{LanguageRegister.SCPLUS_PREFIX} Zombie horde");
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "UI_AA_rampage", $"{LanguageRegister.SCPLUS_PREFIX} Ape rampage");
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "UI_AA_move", $"{LanguageRegister.SCPLUS_PREFIX} Ape travel");
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "UI_AA_create_colony", $"{LanguageRegister.SCPLUS_PREFIX} Ape colony");
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "UI_AA_bloodrage", $"{LanguageRegister.SCPLUS_PREFIX} Blood rage");
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "UI_AA_vampiretravel", $"{LanguageRegister.SCPLUS_PREFIX} Vampire travel");
            LanguageRegister.RegisterSCPlusLine(LANGUAGE, "UI_AA_castle", $"{LanguageRegister.SCPLUS_PREFIX} Vampire lair");
        }
    }
}
