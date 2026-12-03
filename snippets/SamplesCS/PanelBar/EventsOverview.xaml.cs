using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PanelBar
{
    public partial class EventsOverview : Window
    {
        public EventsOverview()
        {
            this.InitializeComponent();
        }

        // >> radpanelbar-events-overview-block_1-cs
        private void RadPanelBar_PreviewDragEnded(object sender, RadTreeViewDragEndedEventArgs e)
        {
            e.Handled = true;
        }
        // << radpanelbar-events-overview-block_1-cs

    }
}