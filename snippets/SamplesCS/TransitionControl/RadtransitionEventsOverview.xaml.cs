using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.TransitionControl;

namespace WpfApplication.SamplesCS.TransitionControl
{
    public partial class RadtransitionEventsOverview : Window
    {
        public RadtransitionEventsOverview()
        {
            this.InitializeComponent();
        }

        // >> radtransitioncontrol-radtransition-events-overview-block_1-cs
        private void RadTransitionControl_TriggeringTransition(object sender, TriggeringTransitionEventArgs e)
        {
            // you can specify a condition for cancelling here
            e.Cancel = true;
        }
        // << radtransitioncontrol-radtransition-events-overview-block_1-cs

        // >> radtransitioncontrol-radtransition-events-overview-block_3-cs
        private void RadTransitionControl_TransitionStatusChanged(object sender, TransitionStatusChangedEventArgs e)
        {
            switch (e.Status)
            {
                case TransitionStatus.Started:
                    // The transition has been idle and a new transition is triggered.
                    break;
                case TransitionStatus.Interrupted:
                    // A new transition has started before the old one has completed.
                    break;
                case TransitionStatus.Completed:
                    // The transition has completed and the RadTransitionControl is now idle.
                    break;
                default:
                    break;
            }
        }
        // << radtransitioncontrol-radtransition-events-overview-block_3-cs

    }
}