using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class HowtoPreventDialogsFromOpening : Window
    {
        public HowtoPreventDialogsFromOpening()
        {
            this.InitializeComponent();
        }
        class TestWrapper
        {
            // >> radscheduleview-howto-prevent-dialogs-from-opening-block_2-cs
            private void RadScheduleView_ShowDialog(object sender, ShowDialogEventArgs e)
            {
                if (e.DialogViewModel is AppointmentDialogViewModel)
                    e.Cancel = true;
            }
            // << radscheduleview-howto-prevent-dialogs-from-opening-block_2-cs
        }

        // >> radscheduleview-howto-prevent-dialogs-from-opening-block_4-cs
        private void RadScheduleView_ShowDialog(object sender, ShowDialogEventArgs e)
        {
            if (e.DialogViewModel is ConfirmDialogViewModel)
            {
                e.DefaultDialogResult = true;
                e.Cancel = true;
            }
        }
        // << radscheduleview-howto-prevent-dialogs-from-opening-block_4-cs
    }
    class Wrapper2323
    {
        // >> radscheduleview-howto-prevent-dialogs-from-opening-block_6-cs
        private void RadScheduleView_ShowDialog(object sender, ShowDialogEventArgs e)
        {
            var dialogViewModel = e.DialogViewModel as RecurrenceChoiceDialogViewModel;
            if (dialogViewModel != null)
            {
                dialogViewModel.IsSeriesModeSelected = true;
            }
        }
        // << radscheduleview-howto-prevent-dialogs-from-opening-block_6-cs
    }

}