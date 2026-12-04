using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-features-selection-block_2-cs
        private void radTabControl_PreviewSelectionChanged(object sender, Telerik.Windows.Controls.RadSelectionChangedEventArgs e)
        {
            e.Handled = true;
        }
        // << radtabcontrol-features-selection-block_2-cs

        // >> radtabcontrol-features-selection-block_5-cs
        private void radTabControl_SelectionChanged(System.Object sender, System.Windows.RoutedEventArgs e)
        {
            RadSelectionChangedEventArgs selectionArgs = (RadSelectionChangedEventArgs)e;
            MessageBox.Show("The selected tab item is " + ((RadTabItem)selectionArgs.AddedItems[0]).Header.ToString());
        }
        // << radtabcontrol-features-selection-block_5-cs

        private void radTabControl_SelectionChanged(object sender, RadSelectionChangedEventArgs e)
        {

        }

    }
}