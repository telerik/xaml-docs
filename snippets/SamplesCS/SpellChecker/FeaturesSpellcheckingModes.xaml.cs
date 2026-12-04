using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Documents.Proofing;

namespace WpfApplication.SamplesCS.SpellChecker
{
    public partial class FeaturesSpellcheckingModes : Window
    {
        private TextBox textBox1 = new TextBox();

        public FeaturesSpellcheckingModes()
        {
            this.InitializeComponent();
        }

        private class Block1Example
        {
            private TextBox textBox1 = new TextBox();

            // >> radspellchecker-features-spellchecking-modes-block_1-cs
            private void Button_Click(object sender, RoutedEventArgs e)
            {
                RadSpellChecker.Check(this.textBox1, SpellCheckingMode.WordByWord);
            }
            // << radspellchecker-features-spellchecking-modes-block_1-cs
        }

        private class Block2Example
        {
            private TextBox textBox1 = new TextBox();

            // >> radspellchecker-features-spellchecking-modes-block_2-cs
            private void Button_Click(object sender, RoutedEventArgs e)
            {
                RadSpellChecker.Check(this.textBox1, SpellCheckingMode.AllAtOnce);
            }
            // << radspellchecker-features-spellchecking-modes-block_2-cs
        }

        private class MainPage
        {
            private void InitializeComponent() { }

            // >> radspellchecker-features-spellchecking-modes-block_3-cs
            public MainPage()
            {
                InitializeComponent();

                ControlSpellCheckersManager.RegisterControlSpellChecker(new TextBoxSpellChecker());

                ControlSpellCheckersManager.RegisterControlSpellChecker(new RadRichTextBoxSpellChecker());
                IControlSpellChecker controlSpellchecker = ControlSpellCheckersManager.GetControlSpellChecker(typeof(RadRichTextBox));
                ISpellChecker spellChecker = controlSpellchecker.SpellChecker;
                DocumentSpellChecker documentSpellChecker = (DocumentSpellChecker)spellChecker;
                documentSpellChecker.AddDictionary(new RadEn_USDictionary(), new System.Globalization.CultureInfo("en-US"));
            }

            // << radspellchecker-features-spellchecking-modes-block_3-cs
        }

    }
}