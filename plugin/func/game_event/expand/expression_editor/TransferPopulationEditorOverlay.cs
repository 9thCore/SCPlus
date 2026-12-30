using SCPlus.plugin.func.game_event.expand;
using SCPlus.plugin.func.lang;

namespace SCPlus.plugin.func.game_event.expand.expression_editor
{
    internal class TransferPopulationEditorOverlay : OutcomeExpressionEditorOverlay
    {
        public override EventNode SyntaxTree
        {
            get => new("operator", "=", [new("variable", label: EReflectionTarget.LOCALDISEASE.ToString()),
                expression.SyntaxTree, ExtraFunctionality.TransferPopulation(From, To)]);
            set
            {
                base.SyntaxTree = value;

                if (value.IsNull || value.Children.Count < 3
                    || !ExtraFunctionality.TwoPack(value.Children[2].Data, out var fromString, out var toString))
                {
                    from.SetByValue(ValueNone);
                    to.SetByValue(ValueNone);
                    return;
                }

                from.SetByValue(fromString);
                to.SetByValue(toString);
            }
        }

        public void InitCustom(UIDropdownPopupList from, UIDropdownPopupList to)
        {
            this.from = from;
            this.to = to;

            InitList(from);
            InitList(to);
        }

        public override void Refresh()
        {
            base.Refresh();

            okButton.isEnabled = expression.SyntaxTree.Valid;

            expression.table.repositionNow = true;
            preview.text = string.Format(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "transfer_population_overlay"),
                From, To, expression.SyntaxTree.Summary(true));
        }

        public string From => from.thisCurrent?.Value ?? ValueNone;
        public string To => to.thisCurrent?.Value ?? ValueNone;

        private UIDropdownPopupList from;
        private UIDropdownPopupList to;

        private void InitList(UIDropdownPopupList list)
        {
            list.Clear();
            list.contents.Clear();

            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_none"),
                value: Country.EPopulationType.NONE.ToString(), sortByData: false);
            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_healthy"),
                value: Country.EPopulationType.HEALTHY.ToString(), sortByData: false);
            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_infected"),
                value: Country.EPopulationType.INFECTED.ToString(), sortByData: false);
            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_dead"),
                value: Country.EPopulationType.DEAD.ToString(), sortByData: false);
            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_zombie"),
                value: Country.EPopulationType.ZOMBIE.ToString(), sortByData: false);
            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_ape_healthy"),
                value: Country.EPopulationType.APE_HEALTHY.ToString(), sortByData: false);
            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_ape_infected"),
                value: Country.EPopulationType.APE_INFECTED.ToString(), sortByData: false);
            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_ape_dead"),
                value: Country.EPopulationType.APE_DEAD.ToString(), sortByData: false);
            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_healthy_immune"),
                value: Country.EPopulationType.HEALTHY_IMMUNE.ToString(), sortByData: false);
            list.AddElement(LanguageRegister.GetText(LanguageRegister.LocalizationKey.ExtraFunc, "population_healthy_susceptible"),
                value: Country.EPopulationType.HEALTHY_SUSCEPTIBLE.ToString(), sortByData: false);
        }

        private static readonly string ValueNone = Country.EPopulationType.NONE.ToString();
    }
}
