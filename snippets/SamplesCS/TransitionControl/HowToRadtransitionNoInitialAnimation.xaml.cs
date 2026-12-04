using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.TransitionControl;

namespace WpfApplication.SamplesCS.TransitionControl
{
    public partial class HowToRadtransitionNoInitialAnimation : Window
    {
        public HowToRadtransitionNoInitialAnimation()
        {
            this.InitializeComponent();
        }

        // >> radtransitioncontrol-how-to-radtransition-no-initial-animation-block_2-cs
        private void RadTransitionControl_TransitionStatusChanged(object sender, TransitionStatusChangedEventArgs e)
        {
            if (e.Status == TransitionStatus.Completed)
            {
                this.TransitionControl.Duration = new TimeSpan(0, 0, 1);
            }
        }
        // << radtransitioncontrol-how-to-radtransition-no-initial-animation-block_2-cs

    }
}