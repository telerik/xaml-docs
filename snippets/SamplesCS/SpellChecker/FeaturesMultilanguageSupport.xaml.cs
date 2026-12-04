using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System;
using Telerik.Windows.Documents.Proofing;

namespace WpfApplication.SamplesCS.SpellChecker
{
    public partial class FeaturesMultilanguageSupport : Window
    {
        public FeaturesMultilanguageSupport()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radspellchecker-features-multilanguage-support-block_1-cs
            //Here we take the IControlSpellChecker instance for the TextBox Control
            IControlSpellChecker controlSpellchecker = ControlSpellCheckersManager.GetControlSpellChecker(typeof(TextBox));
            //We get the SpellChecker property and cast it to DocumentSpellChecker (which inherits from ISpellChecker) 
            DocumentSpellChecker documentSpellChecker = (DocumentSpellChecker)controlSpellchecker.SpellChecker;
            //Then we set the SpellCheckingCulture of DocumentSpellChecker to Spanish
            documentSpellChecker.SpellCheckingCulture = new System.Globalization.CultureInfo("es-ES");
            // << radspellchecker-features-multilanguage-support-block_1-cs
        }

        private void Block2Method()
        {
            // >> radspellchecker-features-multilanguage-support-block_2-cs
            //Here we take the IControlSpellChecker instance for the TextBoxControl
            IControlSpellChecker controlSpellchecker = ControlSpellCheckersManager.GetControlSpellChecker(typeof(TextBox));
            //We get the SpellChecker property and cast it to DocumentSpellChecker(which inherits from ISpellChecker) 
            DocumentSpellChecker documentSpellChecker = (DocumentSpellChecker)controlSpellchecker.SpellChecker;
            //Then we add the class deriving from RadDictionary and the Culture info to the DocumentSpellChecker(we are using Spanish again for the example)
            documentSpellChecker.AddDictionary(new RadEs_ESDictionary(), new System.Globalization.CultureInfo("es-ES"));
            // << radspellchecker-features-multilanguage-support-block_2-cs
        }

        // >> radspellchecker-features-multilanguage-support-block_3-cs
        public class RadEs_ESDictionary : RadDictionary
        {
            public RadEs_ESDictionary()
            {
            }
            protected override void EnsureDictionaryLoadedOverride()
            {
                Stream stream = Application.GetResourceStream(new Uri("SpellCheckingInSpanishRRTB;component/es-ES.tdf", UriKind.Relative)).Stream;
                this.Load(stream);
            }
        }
        // << radspellchecker-features-multilanguage-support-block_3-cs

    }
}