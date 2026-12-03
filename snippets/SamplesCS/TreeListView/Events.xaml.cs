using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeListView
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radtreelistview-events-block_1-cs
        private void RadTreeListView_PreviewDragEnded(object sender, RadTreeListViewDragEndedEventArgs e)
        {
            var draggedItems = e.DraggedItems;
        }
        // << radtreelistview-events-block_1-cs

    }
}