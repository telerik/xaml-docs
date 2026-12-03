using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls.TimeBar;

namespace WpfApplication.SamplesCS.TimeBar
{
    public partial class FeaturesCommands : Window
    {
        public FeaturesCommands()
        {
            this.InitializeComponent();
        }
        RadTimeBar radTimeBar;

        // >> radtimebar-features-commands-block_1-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            RoutedUICommand centerSelection = RadTimeBarCommands.CenterSelection as RoutedUICommand;
            centerSelection.Execute(null, this.radTimeBar);
        }
        // << radtimebar-features-commands-block_1-cs

    }
}