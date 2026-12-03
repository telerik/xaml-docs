using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesOverviewMouseSupport : Window
    {
        public FeaturesOverviewMouseSupport()
        {
            this.InitializeComponent();

            // >> radgridview-features-overview-mouse-support-block_3-cs
            this.radGridView.AddHandler(RadGridView.MouseWheelEvent, new MouseWheelEventHandler(radGridView_MouseWheel), true);
            // << radgridview-features-overview-mouse-support-block_3-cs
        }

        // >> radgridview-features-overview-mouse-support-block_2-cs
        private void radGridView_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            MessageBox.Show("The mouse wheel has changed: " + e.Delta);
        }
        // << radgridview-features-overview-mouse-support-block_2-cs
    }
}