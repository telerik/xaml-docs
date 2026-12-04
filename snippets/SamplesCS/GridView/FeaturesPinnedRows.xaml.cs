using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesPinnedRows : Window
    {
        private RadGridView radGridView;

        public FeaturesPinnedRows()
        {
            this.InitializeComponent();

            // >> radgridview-features-pinned-rows-example_1_setting_the_pinnedrowsposition_property-cs
            this.radGridView.PinnedRowsPosition = GridViewPinnedRowsPosition.Top;
            // << radgridview-features-pinned-rows-example_1_setting_the_pinnedrowsposition_property-cs

            // >> radgridview-features-pinned-rows-example_3_using_the_togglepinnedrowstate_command-cs
            var togglePinnedStateCommand = RadGridViewCommands.TogglePinnedRowState as RoutedUICommand;
            togglePinnedStateCommand.Execute(this.radGridView.Items[0], this.radGridView);
            // << radgridview-features-pinned-rows-example_3_using_the_togglepinnedrowstate_command-cs
        }


    }
}