using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesRadiwindowmanager : Window
    {
        public FeaturesRadiwindowmanager()
        {
            this.InitializeComponent();
        }

        private void CloseAllWindows()
        {
            // >> radwindow-features-radiwindowmanager-block_1-cs
            RadWindowManager.Current.CloseAllWindows();
            // << radwindow-features-radiwindowmanager-block_1-cs
        }

    }
}