using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class EventsOverview : Window
    {
        public EventsOverview()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-events-overview-block_1-cs
        private void ScheduleView_DialogClosing(object sender, CancelRoutedEventArgs e)
        {
            // cast to CloseDialogEventArgs
            var eventArgs = e as CloseDialogEventArgs;

            // you can get the DialogViewModel
            var currentDialogViewModel = eventArgs.DialogViewModel;

            // you can also cancel the event
            eventArgs.Cancel = true;
        }
        // << radscheduleview-events-overview-block_1-cs

    }
}