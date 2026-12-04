using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsHowToSelectionchangedComboboxcolumn : Window
    {
        private RadGridView radGridView = new RadGridView();

        public ColumnsHowToSelectionchangedComboboxcolumn()
        {
            this.InitializeComponent();

            // >> radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_1_add_a_handler_for_the_selectionchanged_event-cs
            this.radGridView.AddHandler(RadComboBox.SelectionChangedEvent, new SelectionChangedEventHandler(OnSelectionChanged));
            // << radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_1_add_a_handler_for_the_selectionchanged_event-cs

        }


        // >> radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_2_handle_the_selectionchanged_event-cs
        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.RemovedItems.Count > 0)
            {
                //your code here
            }
        }
        // << radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_2_handle_the_selectionchanged_event-cs

        // >> radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_1_add_a_handler_for_the_selectionchanged_event-cs
        //this.radGridView.AddHandler(RadComboBox.SelectionChangedEvent, new Telerik.Windows.Controls.SelectionChangedEventHandler(OnSelectionChanged));
        // << radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_1_add_a_handler_for_the_selectionchanged_event-cs

        // >> radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_2_handle_the_selectionchanged_event-cs
        //private void OnSelectionChanged(object sender, Telerik.Windows.Controls.SelectionChangedEventArgs e)
        //{
        //    if (e.RemovedItems.Count > 0)
        //    {
        //        //your code here
        //    }
        //}
        // << radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_2_handle_the_selectionchanged_event-cs
    }
}