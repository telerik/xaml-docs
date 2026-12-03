using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.CircularProgressBar
{
    public partial class Radiuses : Window
    {
        public Radiuses()
        {
            this.InitializeComponent();
            // >> radcircularprogressbar-radiuses-changing_the_track_and_progress_indicators_radiuses_in_code-cs
            RadCircularProgressBar radCircularProgressBar = new RadCircularProgressBar();
            radCircularProgressBar.Value = 0.5;
            radCircularProgressBar.SecondaryValue = 0.75;

            radCircularProgressBar.UseRoundedSegments = true;

            radCircularProgressBar.IndicatorStartRadius = 0.75;
            radCircularProgressBar.IndicatorEndRadius = 1;

            radCircularProgressBar.TrackStartRadius = 0.85;
            radCircularProgressBar.TrackEndRadius = 0.9;
            // << radcircularprogressbar-radiuses-changing_the_track_and_progress_indicators_radiuses_in_code-cs
        }


    }
}