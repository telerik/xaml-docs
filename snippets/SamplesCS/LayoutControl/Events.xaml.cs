using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.LayoutControl;

namespace WpfApplication.SamplesCS.LayoutControl
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radlayoutcontrol-events-example_1_setting_allowed_actions-cs
        private void LayoutControl_SelectionChanged(object sender, LayoutControlSelectionChangedEventArgs e)
        {
            e.AllowedActions = LayoutControlAllowedActions.None;
        }
        // << radlayoutcontrol-events-example_1_setting_allowed_actions-cs
    }
}