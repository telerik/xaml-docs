using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToCustomizeTreeviewdragvisual : Window
    {
        public HowToCustomizeTreeviewdragvisual()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-customize-treeviewdragvisual-block_1-cs
        public class CustomTreeView : RadTreeView
        {
            protected override object CreateDragVisualContent(IList<object> draggedItems)
            {
                string text = string.Format("Dragging {0} items", draggedItems.Count);
                return new TextBlock() { Text = text, Margin = new Thickness(5) };
            }
        }
        // << radtreeview-how-to-customize-treeviewdragvisual-block_1-cs

    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToCustomizeTreeviewdragvisualBlock2
{
    using Telerik.Windows.Controls;
    using System.Collections.Generic;

    // >> radtreeview-how-to-customize-treeviewdragvisual-block_2-cs
    public class CustomTreeView : RadTreeView
    {
        protected override object CreateDragVisualContent(IList<object> draggedItems)
        {
            List<string> headersList = new List<string>();
            foreach (var item in draggedItems)
            {
                RadTreeViewItem treeItem = item as RadTreeViewItem;
                if (item != null)
                {
                    headersList.Add(treeItem.Header.ToString());
                }
            }
            return headersList;
        }
    }
    // << radtreeview-how-to-customize-treeviewdragvisual-block_2-cs
}