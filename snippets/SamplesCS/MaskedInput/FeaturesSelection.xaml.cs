using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.MaskedInput
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        // >> radmaskedinput-features-selection-block_5-cs
        private void radMaskedTextInput_GotFocus(object sender, RoutedEventArgs e)
        {
            radMaskedTextInput.SelectionStart = 2;
            radMaskedTextInput.SelectionLength = 2;
        }
        // << radmaskedinput-features-selection-block_5-cs

    }
}