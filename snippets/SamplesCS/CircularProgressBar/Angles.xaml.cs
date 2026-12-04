using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.CircularProgressBar
{
    public partial class Angles : Window
    {
        public Angles()
        {
            this.InitializeComponent();
            // >> radcircularprogressbar-angles-setting_start_and_end_angles_in_code-cs
            RadCircularProgressBar radCircularProgressBar = new RadCircularProgressBar();
            radCircularProgressBar.Value = 0.5;
            radCircularProgressBar.SecondaryValue = 0.75;
            radCircularProgressBar.StartAngle = 220;
            radCircularProgressBar.EndAngle = 500;
            // << radcircularprogressbar-angles-setting_start_and_end_angles_in_code-cs
        }


    }
}