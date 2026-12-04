Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media.Imaging

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesTreeviewItemFeautresTreeviewitemItemImages
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-item-images-block_4-vb
        Private Sub radTreeView_ItemPrepared(sender As Object, e As RadTreeViewItemPreparedEventArgs)
            e.PreparedItem.DefaultImageSrc = "/Examples/Common/Images/Vista Icons/Icon1.png"
            e.PreparedItem.ExpandedImageSrc = "/Examples/Common/Images/Vista Icons/Icon2.png"
            e.PreparedItem.SelectedImageSrc = "/Examples/Common/Images/Vista Icons/Icon3.png"
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-item-images-block_4-vb

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.FeaturesTreeviewItemFeautresTreeviewitemItemImagesBlock5

    Public Class ItemPreparedHandler2
        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-item-images-block_6-vb
        Private Sub radTreeView_ItemPrepared(sender As Object, e As RadTreeViewItemPreparedEventArgs)
            Dim defaultImage As BitmapImage = New BitmapImage(New Uri("Icon1.png", UriKind.Relative))
            e.PreparedItem.DefaultImageSrc = defaultImage
            Dim expandedImage As BitmapImage = New BitmapImage(New Uri("Icon2.png", UriKind.Relative))
            e.PreparedItem.ExpandedImageSrc = expandedImage
            Dim selectedImage As BitmapImage = New BitmapImage(New Uri("Icon3.png", UriKind.Relative))
            e.PreparedItem.SelectedImageSrc = selectedImage
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-item-images-block_6-vb
    End Class
End Namespace
