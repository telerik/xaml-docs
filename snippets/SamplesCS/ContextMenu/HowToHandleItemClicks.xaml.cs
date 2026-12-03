using Telerik.Windows.Controls;
using Telerik.Windows;
using System.Windows;

namespace WpfApplication.SamplesCS.ContextMenu
{
    public partial class HowToHandleItemClicks : Window
    {
        public HowToHandleItemClicks()
        {
            this.InitializeComponent();
        }

        // >> radcontextmenu-how-to-handle-item-clicks-block_2-cs
        private void RadMenuItem_Click(object sender, RadRoutedEventArgs e)
        {
            RadMenuItem item = sender as RadMenuItem;
            //implement the logic regarding the instance here.
        }
        // << radcontextmenu-how-to-handle-item-clicks-block_2-cs

        // >> radcontextmenu-how-to-handle-item-clicks-block_4-cs
        private void radContextMenu_ItemClick(object sender, RadRoutedEventArgs e)
        {
            RadMenuItem item = e.OriginalSource as RadMenuItem;
            //implement the logic regarding the instance here.
        }
        // << radcontextmenu-how-to-handle-item-clicks-block_4-cs
    }
}