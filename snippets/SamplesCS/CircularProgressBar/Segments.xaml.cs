using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.CircularProgressBar
{
    public partial class Segments : Window
    {
        public Segments()
        {
            this.InitializeComponent();
            void FirstMethod()
            {
                // >> radcircularprogressbar-segments-setting_the_segments_count_in_code-cs
                RadCircularProgressBar radCircularProgressBar = new RadCircularProgressBar();
                radCircularProgressBar.Value = 0.7;
                radCircularProgressBar.Segments = 5;
                // << radcircularprogressbar-segments-setting_the_segments_count_in_code-cs
            }


            void Method()
            {
                // >> radcircularprogressbar-segments-rounding_all_segments_in_code-cs
                RadCircularProgressBar radCircularProgressBar = new RadCircularProgressBar();
                radCircularProgressBar.Value = 0.75;
                radCircularProgressBar.Segments = 4;
                radCircularProgressBar.SegmentsDensity = 0.75;
                radCircularProgressBar.UseRoundedSegments = true;
                // << radcircularprogressbar-segments-rounding_all_segments_in_code-cs
            }

        }


    }
}