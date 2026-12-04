using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.StepProgressBar
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radstepprogressbar-events-block_1-cs
        private void RadStepProgressBar_StepClicked(object sender, Telerik.Windows.Controls.StepProgressBar.StepClickedEventArgs e)
        {
            RadStepProgressBarItem clickedItem = e.ClickedItem;
            double newProgress = e.NewProgress;
            bool isSelectionCanceled = e.CancelSelection; // You can set the CancelSelection property to True in order to stop the selection of the step.
        }
        // << radstepprogressbar-events-block_1-cs

        // >> radstepprogressbar-events-block_2-cs
        private void RadStepProgressBar_SelectionChanged(object sender, Telerik.Windows.Controls.StepProgressBar.StepSelectionChangedEventArgs e)
        {
            var stepProgressBar = (RadStepProgressBar)sender;
            object selectedItem = stepProgressBar.SelectedItem; // This can contain a RadStepProgressBarItem if the Items collection is populated, or any other object type if the ItemsSource is used.
            double newProgress = e.NewProgress;
        }
        // << radstepprogressbar-events-block_2-cs

    }
}