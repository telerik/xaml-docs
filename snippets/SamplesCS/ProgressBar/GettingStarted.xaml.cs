using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ProgressBar
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private void SetValueRange()
        {
            // >> radprogressbar-getting-started-block_2-cs
            RadProgressBar progressBar = new RadProgressBar();
            progressBar.Minimum = -50;
            progressBar.Maximum = 50;
            progressBar.Value = 10;
            // << radprogressbar-getting-started-block_2-cs
        }

        private void SetOrientation()
        {
            // >> radprogressbar-getting-started-block_4-cs
            RadProgressBar progressBar = new RadProgressBar();
            progressBar.Minimum = -50;
            progressBar.Maximum = 50;
            progressBar.Value = 10;
            progressBar.Width = 8;
            progressBar.Height = 200;
            progressBar.Orientation = Orientation.Vertical;
            // << radprogressbar-getting-started-block_4-cs
        }

        private void SetIndeterminate()
        {
            // >> radprogressbar-getting-started-block_6-cs
            RadProgressBar progressBar = new RadProgressBar();
            progressBar.IsIndeterminate = true;
            // << radprogressbar-getting-started-block_6-cs
        }

    }
}