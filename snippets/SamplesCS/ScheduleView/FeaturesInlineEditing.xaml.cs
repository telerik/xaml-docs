using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesInlineEditing : Window
    {
        public FeaturesInlineEditing()
        {
            this.InitializeComponent();
        }

        private RadScheduleView scheduleView = new RadScheduleView();

        private void ConfigureInlineEditing()
        {
            // >> radscheduleview-features-inline-editing-block_2-cs
            scheduleView.IsInlineEditingEnabled = false;
            // << radscheduleview-features-inline-editing-block_2-cs
        }

    }
}