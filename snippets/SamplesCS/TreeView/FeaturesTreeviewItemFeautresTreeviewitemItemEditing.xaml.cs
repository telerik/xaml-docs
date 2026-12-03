using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    internal static class RadTreeViewItemExtensions
    {
        public static void CommitEidt(this RadTreeViewItem item)
        {
        }
    }

    public partial class FeaturesTreeviewItemFeautresTreeviewitemItemEditing : Window
    {
        private RadTreeViewItem radTreeViewItem;

        public FeaturesTreeviewItemFeautresTreeviewitemItemEditing()
        {
            this.InitializeComponent();
        }

        private void SetEditableMethod()
        {
            // >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_3-cs
            radTreeView.IsEditable = true;
            // << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_3-cs
        }

        private void EnterEditModeMethod()
        {
            // >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_5-cs
            radTreeViewItem.IsInEditMode = true;
            // << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_5-cs
        }

        private void ExitEditModeMethod()
        {
            // >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_7-cs
            radTreeViewItem.IsInEditMode = false;
            // << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_7-cs
        }

        private void CommitEditMethod()
        {
            // >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_9-cs
            radTreeViewItem.CommitEidt();
            // << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_9-cs
        }

        private void CancelEditMethod()
        {
            // >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_11-cs
            radTreeViewItemFutsal.CancelEdit();
            // << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_11-cs
        }

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_14-cs
        private void radTreeView_PreviewEditStarted(object sender, RadRoutedEventArgs e)
        {
            RadTreeViewItem targetItem = e.Source as RadTreeViewItem;
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_14-cs

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_16-cs
        private void radTreeView_Edited(object sender, RadTreeViewItemEditedEventArgs e)
        {
            (e.Source as RadTreeViewItem).Background = new SolidColorBrush(Colors.Red);
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_16-cs


        private void radTreeView_EditStarted(object sender, RadTreeViewItemEditedEventArgs e)
        {

        }

        private void radTreeView_PreviewEditStarted(object sender, RadTreeViewItemEditedEventArgs e)
        {

        }

        private void radTreeView_PreviewEdited(object sender, RadTreeViewItemEditedEventArgs e)
        {

        }

        private void radTreeView_EditCanceled(object sender, RadTreeViewItemEditedEventArgs e)
        {

        }
    }
}