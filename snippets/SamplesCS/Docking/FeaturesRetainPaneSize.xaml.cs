using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesRetainPaneSize : Window
    {
        public FeaturesRetainPaneSize()
        {
            this.InitializeComponent();
        }

        private void SetRetainPaneSizeMode()
        {
            // >> raddocking-features-retain-pane-size-block_2-cs
            this.radDocking.RetainPaneSizeMode = RetainSizeMode.Floating;
            // << raddocking-features-retain-pane-size-block_2-cs
        }
    }
}