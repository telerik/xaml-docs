using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToDragAndDropDisableDropSpecificLocation : Window
    {
        RadTreeViewItem radTreeViewItemTennis;
        public HowToDragAndDropDisableDropSpecificLocation()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-drag-and-drop-disable-drop-specific-location-block_2-cs
        private void DisableDropOnSpecificItem()
        {
            radTreeViewItemTennis.IsDropAllowed = false;
        }
        // << radtreeview-how-to-drag-and-drop-disable-drop-specific-location-block_2-cs

    }
}