using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ProgressBar
{
    public partial class FeaturesIsindeterminate : Window
    {
        public FeaturesIsindeterminate()
        {
            this.InitializeComponent();
        }

        private void SetDeterminate()
        {
            // >> radprogressbar-features-isindeterminate-block_2-cs
            RadProgressBar progressBar = new RadProgressBar();
            progressBar.IsIndeterminate = false;
            // << radprogressbar-features-isindeterminate-block_2-cs
        }

        private void SetIndeterminate()
        {
            // >> radprogressbar-features-isindeterminate-block_4-cs
            RadProgressBar progressBar = new RadProgressBar();
            progressBar.IsIndeterminate = true;
            // << radprogressbar-features-isindeterminate-block_4-cs
        }

    }
}