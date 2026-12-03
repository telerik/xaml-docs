using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class EventsColumnResizeEvent : Window
    {
        public EventsColumnResizeEvent()
        {
            this.InitializeComponent();
            // >> radgridview-events-column-resize-event-example_1_subscribing_to_column_events-cs
            gridView.AutoGeneratingColumn += gridView_AutoGeneratingColumn;
            // << radgridview-events-column-resize-event-example_1_subscribing_to_column_events-cs
        }

        // >> radgridview-events-column-resize-event-example_2_cancelling_the_creation_of_datetime_columns-cs
        private void gridView_AutoGeneratingColumn(object sender, GridViewAutoGeneratingColumnEventArgs e)
        {
            if (e.ItemPropertyInfo.PropertyType == typeof(DateTime))
            {
                e.Cancel = true;
            }
        }
        // << radgridview-events-column-resize-event-example_2_cancelling_the_creation_of_datetime_columns-cs

        // >> radgridview-events-column-resize-event-example_3_disable_decreasing_the_column_width-cs
        void gridView_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            if (e.HorizontalChangeWidth.Value < 0)
            {
                e.Cancel = true;
            }
        }
        // << radgridview-events-column-resize-event-example_3_disable_decreasing_the_column_width-cs
    }
}