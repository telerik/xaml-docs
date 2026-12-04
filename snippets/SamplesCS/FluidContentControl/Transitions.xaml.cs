using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.TransitionEffects;

namespace WpfApplication.SamplesCS.FluidContentControl
{
    public partial class Transitions : Window
    {
        public Transitions()
        {
            this.InitializeComponent();

            // >> radfluidcontentcontrol-transitions-example_2_setting_transition_in_code-cs
            this.radFluidContentControl.Transition = new MotionBlurredZoomTransition();
            this.radFluidContentControl.TransitionDuration = TimeSpan.FromMilliseconds(500);
            // << radfluidcontentcontrol-transitions-example_2_setting_transition_in_code-cs
        }

    }
}