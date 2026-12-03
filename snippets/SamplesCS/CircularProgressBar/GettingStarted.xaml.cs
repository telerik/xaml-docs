using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.CircularProgressBar
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
            // >> radcircularprogressbar-getting-started-defining_radcircularprogressbar_in_code-cs
            RadCircularProgressBar radCircularProgressBar = new RadCircularProgressBar();
            radCircularProgressBar.Value = 0.75;
            // << radcircularprogressbar-getting-started-defining_radcircularprogressbar_in_code-cs
        }


    }
}