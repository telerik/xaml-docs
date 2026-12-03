using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesTreeviewItemFeautresTreeviewitemItemImages : Window
    {
        public FeaturesTreeviewItemFeautresTreeviewitemItemImages()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-item-images-block_3-cs
        private void radTreeView_ItemPrepared(object sender, RadTreeViewItemPreparedEventArgs e)
        {
            e.PreparedItem.DefaultImageSrc = "/Examples/Common/Images/Vista Icons/Icon1.png";
            e.PreparedItem.ExpandedImageSrc = "/Examples/Common/Images/Vista Icons/Icon2.png";
            e.PreparedItem.SelectedImageSrc = "/Examples/Common/Images/Vista Icons/Icon3.png";
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-item-images-block_3-cs

    }
}

namespace WpfApplication.SamplesCS.TreeView.FeaturesTreeviewItemFeautresTreeviewitemItemImagesBlock5
{
    using System;
    using System.Windows.Media.Imaging;
    using Telerik.Windows.Controls;

    public class ItemPreparedHandler2
    {
        // >> radtreeview-features-treeview-item-feautres-treeviewitem-item-images-block_5-cs
        private void radTreeView_ItemPrepared(object sender, RadTreeViewItemPreparedEventArgs e)
        {
            BitmapImage defaultImage = new BitmapImage(new Uri("Icon1.png", UriKind.Relative));
            e.PreparedItem.DefaultImageSrc = defaultImage;
            BitmapImage expandedImage = new BitmapImage(new Uri("Icon2.png", UriKind.Relative));
            e.PreparedItem.ExpandedImageSrc = expandedImage;
            BitmapImage selectedImage = new BitmapImage(new Uri("Icon3.png", UriKind.Relative));
            e.PreparedItem.SelectedImageSrc = selectedImage;
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-item-images-block_5-cs
    }
}