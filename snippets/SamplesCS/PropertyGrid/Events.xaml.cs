using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radpropertygrid-events-block_1-cs
        private void PropertyGrid_Filtering(object sender, Telerik.Windows.Controls.Data.PropertyGrid.PropertyGridFilteringEventArgs e)
        {
            e.Cancel = true;
        }
        // << radpropertygrid-events-block_1-cs

        // >> radpropertygrid-events-block_2-cs
        private void PropertyGrid_BeginningEdit(object sender, Telerik.Windows.Controls.Data.PropertyGrid.PropertyGridBeginningEditEventArgs e)
        {
            e.Field.Content = "Test";
        }
        // << radpropertygrid-events-block_2-cs

        // >> radpropertygrid-events-block_3-cs
        private void PropertyGrid_EditEnded(object sender, Telerik.Windows.Controls.Data.PropertyGrid.PropertyGridEditEndedEventArgs e)
        {
            if (e.EditAction == Telerik.Windows.Controls.Data.PropertyGrid.PropertyGridEditEndedAction.Commit)
            {
                // submit changes to database
            }
        }
        // << radpropertygrid-events-block_3-cs

        // >> radpropertygrid-events-block_4-cs
        private void RadPropertyGrid_PropertySetValueChanged(object sender, Telerik.Windows.Controls.Data.PropertyGrid.PropertySetValueChangedEventArgs e)
        {
            var items = e.Items;
            var name = e.PropertyName;
            var newValue = e.Value;
        }
        // << radpropertygrid-events-block_4-cs

    }
}