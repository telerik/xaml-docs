using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class EventsOverview : Window
    {
        public EventsOverview()
        {
            this.InitializeComponent();
        }

        private void SubscribeToDropDownOpened()
        {
            // >> radcombobox-events-overview-example_2_subscribing_to_an_event_in_code-cs
            this.radComboBox.DropDownOpened += RadComboBox_DropDownOpened;
            // << radcombobox-events-overview-example_2_subscribing_to_an_event_in_code-cs
        }

        // >> radcombobox-events-overview-example_3_dropdownopened_event_handler-cs
        private void RadComboBox_DropDownOpened(object sender, EventArgs e)
        {
            var radComboBox = (RadComboBox)sender;
        }
        // << radcombobox-events-overview-example_3_dropdownopened_event_handler-cs

        // >> radcombobox-events-overview-example_4_dropdownclosed_event_handler-cs
        private void RadComboBox_DropDownClosed(object sender, EventArgs e)
        {
            var radComboBox = (RadComboBox)sender;
        }
        // << radcombobox-events-overview-example_4_dropdownclosed_event_handler-cs

        // >> radcombobox-events-overview-example_5_selectionchanged_event_handler-cs
        private void RadComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var radComboBox = (RadComboBox)sender;
            IList selectedItems = e.AddedItems;
            IList unselectedItems = e.RemovedItems;
        }
        // << radcombobox-events-overview-example_5_selectionchanged_event_handler-cs
    }
}