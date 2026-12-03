namespace WpfApplication.SamplesCS.DataForm
{
    using Telerik.Windows.Controls;
    using System.Windows;

    public partial class HowToHowtoSelectionchangedComboboxfield : Window
    {
        public HowToHowtoSelectionchangedComboboxfield()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.DataForm
{
    using System.Windows;
    using System.Windows.Controls;
    using RadComboBox = Telerik.Windows.Controls.RadComboBox;

    public class SelectionChangedComboboxfieldSample1 : Window
    {
        public SelectionChangedComboboxfieldSample1()
        {
            // >> raddataform-how-to-howto-selectionchanged-comboboxfield-example_1_adding_event_handler_for_the_selectionchanged_event-cs
            this.AddHandler(RadComboBox.SelectionChangedEvent, new System.Windows.Controls.SelectionChangedEventHandler(OnSelectionChanged));
            // << raddataform-how-to-howto-selectionchanged-comboboxfield-example_1_adding_event_handler_for_the_selectionchanged_event-cs
        }

        // >> raddataform-how-to-howto-selectionchanged-comboboxfield-example_2_check_if_any_items_were_unselected-cs
        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.RemovedItems.Count > 0)
            {
                //your code here
            }
        }
        // << raddataform-how-to-howto-selectionchanged-comboboxfield-example_2_check_if_any_items_were_unselected-cs
    }
}
