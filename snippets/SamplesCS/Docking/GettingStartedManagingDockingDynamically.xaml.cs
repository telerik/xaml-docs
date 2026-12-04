using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class GettingStartedManagingDockingDynamically : Window
    {
        public GettingStartedManagingDockingDynamically()
        {
            this.InitializeComponent();
        }

        // >> raddocking-getting-started-managing-docking-dynamically-block_2-cs
        private void MakeFloatingDockable()
        {
            radPane1.MakeFloatingDockable();
        }
        // << raddocking-getting-started-managing-docking-dynamically-block_2-cs

        // >> raddocking-getting-started-managing-docking-dynamically-block_3-cs
        private void MakeFloatingOnly()
        {
            radPane1.MakeFloatingOnly();
        }
        // << raddocking-getting-started-managing-docking-dynamically-block_3-cs

        // >> raddocking-getting-started-managing-docking-dynamically-block_6-cs
        private void MakeDockable()
        {
            radPane1.MakeDockable();
        }
        // << raddocking-getting-started-managing-docking-dynamically-block_6-cs

        // >> raddocking-getting-started-managing-docking-dynamically-block_8-cs
        public void AddItem(RadPane item, DockPosition dockPosition) { }
        // << raddocking-getting-started-managing-docking-dynamically-block_8-cs

        // >> raddocking-getting-started-managing-docking-dynamically-block_13-cs
        private void PinPane()
        {
            radPane1.IsPinned = true;
        }
        // << raddocking-getting-started-managing-docking-dynamically-block_13-cs

        // >> raddocking-getting-started-managing-docking-dynamically-block_14-cs
        private void UnpinPane()
        {
            radPane1.IsPinned = false;
        }
        // << raddocking-getting-started-managing-docking-dynamically-block_14-cs

        // >> raddocking-getting-started-managing-docking-dynamically-block_16-cs
        private void ClosePane()
        {
            radPane1.IsHidden = true;
        }
        // << raddocking-getting-started-managing-docking-dynamically-block_16-cs

        private void ReopenPane()
        {
            // >> raddocking-getting-started-managing-docking-dynamically-re_opening_a_closed_pane-cs
            radPane1.IsHidden = true;
            // << raddocking-getting-started-managing-docking-dynamically-re_opening_a_closed_pane-cs
        }
    }
}