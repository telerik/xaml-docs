using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.SpellChecker
{
    public partial class FeaturesSpellcheckingGridcell : Window
    {
        public FeaturesSpellcheckingGridcell()
        {
            this.InitializeComponent();
        }

        // >> radspellchecker-features-spellchecking-gridcell-block_2-cs
        private void spellcheckBButton_Click(object sender, RoutedEventArgs e)
        {
            RadGridViewSpellCheckHelper.CheckChildControl(this.radGridView, "textBox1");
        }
        // << radspellchecker-features-spellchecking-gridcell-block_2-cs

        private void spellcheckTBButton_Click(object sender, RoutedEventArgs e)
        {
        }

    }
}