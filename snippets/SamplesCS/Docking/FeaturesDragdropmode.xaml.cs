using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesDragdropmode : Window
    {
        public FeaturesDragdropmode()
        {
            this.InitializeComponent();
        }

        private void SetDragDropMode()
        {
            // >> raddocking-features-dragdropmode-block_2-cs
            radDocking.DragDropMode = DockingDragDropMode.Deferred;
            // << raddocking-features-dragdropmode-block_2-cs
        }
    }
}