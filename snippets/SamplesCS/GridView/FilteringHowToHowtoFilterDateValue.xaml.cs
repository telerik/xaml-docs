using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoFilterDateValue : Window
    {
        public FilteringHowToHowtoFilterDateValue()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-howto-filter-date-value-example_1_change_the_inputmode_of_the_raddatetimepicker_filter_editor_to_datetimepicker-cs
        private void GridView_FieldFilterEditorCreated(object sender, Telerik.Windows.Controls.GridView.EditorCreatedEventArgs e)
        {
            if (e.Column.UniqueName == "HireDate")
            {
                Telerik.Windows.Controls.RadDateTimePicker picker = e.Editor as Telerik.Windows.Controls.RadDateTimePicker;
                if (picker != null)
                {
                    picker.InputMode = Telerik.Windows.Controls.InputMode.DateTimePicker;
                }
            }
        }
        // << radgridview-filtering-how-to-howto-filter-date-value-example_1_change_the_inputmode_of_the_raddatetimepicker_filter_editor_to_datetimepicker-cs
    }
}