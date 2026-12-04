using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class EventsSelectionEvents : Window
    {
        public EventsSelectionEvents()
        {
            this.InitializeComponent();
        }

        // >> radgridview-events-selection-events-subscribing_to_the_selectionchanging_event-cs
        private void SelectionChanging(object sender, SelectionChangingEventArgs e)
        {
        }
        // << radgridview-events-selection-events-subscribing_to_the_selectionchanging_event-cs

        // >> radgridview-events-selection-events-subscribing_to_the_selectionchanged_event-cs
        private void SelectionChanged(object sender, SelectionChangeEventArgs e)
        {
        }
        // << radgridview-events-selection-events-subscribing_to_the_selectionchanged_event-cs

        // >> radgridview-events-selection-events-subscribing_to_the_currentcellinfochanged_event-cs
        private void CurrentCellInfoChanged(object sender, GridViewCurrentCellInfoChangedEventArgs e)
        {
        }
        // << radgridview-events-selection-events-subscribing_to_the_currentcellinfochanged_event-cs

        // >> radgridview-events-selection-events-subscribing_to_the_selectedcellschanging_event-cs
        private void SelectedCellsChanging(object sender, GridViewSelectedCellsChangingEventArgs e)
        {
        }
        // << radgridview-events-selection-events-subscribing_to_the_selectedcellschanging_event-cs

        // >> radgridview-events-selection-events-subscribing_to_the_selectedcellschanged_event-cs
        private void SelectedCellsChanged(object sender, GridViewSelectedCellsChangedEventArgs e)
        {
        }
        // << radgridview-events-selection-events-subscribing_to_the_selectedcellschanged_event-cs
    }
}