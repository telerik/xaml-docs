using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToEnableHorizontalVerticalScrollbar : Window
    {
        public HowToEnableHorizontalVerticalScrollbar()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-enable-horizontal-vertical-scrollbar-block_3-cs
        private void EnableScrollBars()
        {
            ScrollViewer.SetHorizontalScrollBarVisibility(radTreeView, ScrollBarVisibility.Visible);
            ScrollViewer.SetVerticalScrollBarVisibility(radTreeView, ScrollBarVisibility.Visible);
        }
        // << radtreeview-how-to-enable-horizontal-vertical-scrollbar-block_3-cs

    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToEnableHorizontalVerticalScrollbarBlock6
{
    using System.Windows.Controls;
    using Telerik.Windows.Controls;

    public class Block6Scaffold
    {
        private RadTreeView radTreeView;

        // >> radtreeview-how-to-enable-horizontal-vertical-scrollbar-block_6-cs
        private void EnableScrollBars()
        {
            ScrollViewer.SetHorizontalScrollBarVisibility(radTreeView, ScrollBarVisibility.Auto);
            ScrollViewer.SetVerticalScrollBarVisibility(radTreeView, ScrollBarVisibility.Auto);
        }
        // << radtreeview-how-to-enable-horizontal-vertical-scrollbar-block_6-cs
    }
}