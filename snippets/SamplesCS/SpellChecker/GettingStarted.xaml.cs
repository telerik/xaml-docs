using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.SpellChecker
{
    public partial class GettingStarted : Window
    {
        private System.Windows.Controls.TextBox textBox1 = new System.Windows.Controls.TextBox();

        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radspellchecker-getting-started-block_1-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            RadSpellChecker.Check(this.textBox1, SpellCheckingMode.WordByWord);
        }
        // << radspellchecker-getting-started-block_1-cs

    }
}