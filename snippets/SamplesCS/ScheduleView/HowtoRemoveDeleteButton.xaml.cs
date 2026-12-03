using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class HowtoRemoveDeleteButton : Window
    {
        public HowtoRemoveDeleteButton()
        {
            this.InitializeComponent();
        }



        // >> radscheduleview-howto-remove-delete-button-block_7-cs
        private void ScheduleView_ShowDialog(object sender, Telerik.Windows.Controls.ShowDialogEventArgs e)
        {
            if (e.DialogViewModel is ConfirmDialogViewModel)
            {
                e.DefaultDialogResult = false;
                e.Cancel = true;
            }
        }
        // << radscheduleview-howto-remove-delete-button-block_7-cs

    }
    // >> radscheduleview-howto-remove-delete-button-block_2-cs
    public class CustomAppointmentStyleSelector : OrientedAppointmentItemStyleSelector
    {
        public Style CustomHorizontalStyle { get; set; }

        public Style CustomVerticalStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container, ViewDefinitionBase activeViewDefinition)
        {
            if (activeViewDefinition.GetOrientation() == Orientation.Horizontal)
            {
                return this.CustomHorizontalStyle;
            }
            else if (activeViewDefinition.GetOrientation() == Orientation.Vertical)
            {
                return this.CustomVerticalStyle;
            }

            return base.SelectStyle(item, container, activeViewDefinition);
        }
    }
    // << radscheduleview-howto-remove-delete-button-block_2-cs
}