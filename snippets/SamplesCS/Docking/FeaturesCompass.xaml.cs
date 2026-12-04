using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesCompass : Window
    {
        public FeaturesCompass()
        {
            this.InitializeComponent();
        }
    }

    public class CompassSample : Window
    {
        private RadDocking radDocking = new RadDocking();

        private void InitializeComponent()
        {
        }

        // >> raddocking-features-compass-example_1_handling_the_previewshowcompass_event-cs

        public CompassSample()
        {
            InitializeComponent();

            this.radDocking.PreviewShowCompass += new EventHandler<Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs>(radDocking_PreviewShowCompass);
        }

        private void radDocking_PreviewShowCompass(object sender, Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs e)
        {
            // The Compass property of the event arguments allows you to check whether the event is thrown for the Compass or the RootCompass
            if (e.Compass is RootCompass)
            {
                e.Compass.IsLeftIndicatorVisible = false;
                e.Compass.IsRightIndicatorVisible = false;
            }
        }
        // << raddocking-features-compass-example_1_handling_the_previewshowcompass_event-cs
    }
}