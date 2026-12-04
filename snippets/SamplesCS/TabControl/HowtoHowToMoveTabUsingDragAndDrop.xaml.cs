using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class HowtoHowToMoveTabUsingDragAndDrop : Window
    {
        public HowtoHowToMoveTabUsingDragAndDrop()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-howto-how-to-move-tab-using-drag-and-drop-block_2-cs
        private void EnableReordering()
        {
            radTabControl.AllowDragReorder = true;
        }
        // << radtabcontrol-howto-how-to-move-tab-using-drag-and-drop-block_2-cs

    }
}