using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class HowToFreezeTheLayout : Window
    {
        public HowToFreezeTheLayout()
        {
            this.InitializeComponent();
        }

        // >> raddocking-how-to-freeze-the-layout-block_5-cs
        private void DisableMenu()
        {
            radPane1.ContextMenuTemplate = null;
            radPane2.ContextMenuTemplate = null;
            radPane3.ContextMenuTemplate = null;
            radPane4.ContextMenuTemplate = null;
        }
        // << raddocking-how-to-freeze-the-layout-block_5-cs
    }
}