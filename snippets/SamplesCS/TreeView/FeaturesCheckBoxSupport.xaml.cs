using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesCheckBoxSupport : Window
    {
        public FeaturesCheckBoxSupport()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-features-check-box-support-block_3-cs
        private void EnableCheckBoxes()
        {
            radTreeView.IsOptionElementsEnabled = true;
        }
        // << radtreeview-features-check-box-support-block_3-cs

        private void SetTriStateMode()
        {
            // >> radtreeview-features-check-box-support-block_6-cs
            radTreeView.IsTriStateMode = true;
            // << radtreeview-features-check-box-support-block_6-cs
        }

        // >> radtreeview-features-check-box-support-block_8-cs
        private void RadTreeViewItem_Checked(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            bool isInitiallyChecked = (e as RadTreeViewCheckEventArgs).IsUserInitiated;
        }
        // << radtreeview-features-check-box-support-block_8-cs

        // >> radtreeview-features-check-box-support-block_10-cs
        private void radTreeView_Checked(object sender, RadRoutedEventArgs e)
        {
            (e.Source as RadTreeViewItem).Foreground = new SolidColorBrush(Colors.Green);
        }
        // << radtreeview-features-check-box-support-block_10-cs


        private void radTreeView_PreviewChecked(object sender, RadRoutedEventArgs e)
        {

        }

        private void radTreeView_PreviewUnchecked(object sender, RadRoutedEventArgs e)
        {

        }

        private void radTreeView_Unchecked(object sender, RadRoutedEventArgs e)
        {

        }
    }
}