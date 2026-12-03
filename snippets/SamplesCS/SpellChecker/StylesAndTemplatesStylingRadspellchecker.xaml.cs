using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.SpellChecker
{
    public partial class StylesAndTemplatesStylingRadspellchecker : Window
    {
        public StylesAndTemplatesStylingRadspellchecker()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radspellchecker-styles-and-templates-styling-radspellchecker-block_1-cs
            RadSpellChecker.WindowSettings.Theme = new SummerTheme();
            // << radspellchecker-styles-and-templates-styling-radspellchecker-block_1-cs
        }

    }
}