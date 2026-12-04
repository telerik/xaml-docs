using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ProgressBar
{
    public partial class FeaturesOrientation : Window
    {
        public FeaturesOrientation()
        {
            this.InitializeComponent();
        }

        private void SetHorizontal()
        {
            // >> radprogressbar-features-orientation-block_2-cs
            RadProgressBar progressBar = new RadProgressBar();
            progressBar.Orientation = System.Windows.Controls.Orientation.Horizontal;
            // << radprogressbar-features-orientation-block_2-cs
        }

        private void SetVertical()
        {
            // >> radprogressbar-features-orientation-block_4-cs
            RadProgressBar progressBar = new RadProgressBar();
            progressBar.Orientation = System.Windows.Controls.Orientation.Vertical;
            // << radprogressbar-features-orientation-block_4-cs
        }

    }
}