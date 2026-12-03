using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.SpellChecker
{
    public partial class FeaturesWindowSettings : Window
    {
        public FeaturesWindowSettings()
        {
            this.InitializeComponent();
        }

        // >> radspellchecker-features-window-settings-block_1-cs
        public partial class MainWindow : Window
        {
            static MainWindow()
            {
                RadSpellChecker.WindowSettings.IsAddToDictionaryButtonVisible = false;
                RadSpellChecker.WindowSettings.IsIgnoreAllButtonVisible = false;
                RadSpellChecker.WindowSettings.IsEditCustomDictionaryButtonVisible = false;
            }

            public MainWindow()
            {
                InitializeComponent();
            }

            private void Button_Click(object sender, RoutedEventArgs e)
            {
                RadSpellChecker.Check(this.textBox, SpellCheckingMode.AllAtOnce);
            }
        }
        // << radspellchecker-features-window-settings-block_1-cs

        public partial class MainWindow
        {
            private TextBox textBox = new TextBox();
            private void InitializeComponent() { }
        }

    }
}