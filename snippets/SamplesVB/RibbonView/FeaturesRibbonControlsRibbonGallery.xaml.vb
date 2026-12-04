Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesRibbonControlsRibbonGallery
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radribbonview-features-ribbon-controls-ribbon-gallery-block_9-vb
        Private Sub QuickStyles_ActivatePreview(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            ' Grab the RadRibbonGallery object
            Dim gallery As RadRibbonGallery = TryCast(sender, RadRibbonGallery)
            ' Get the selected item
            Dim selectedItem As RadGalleryItem = TryCast(gallery.SelectedItem, RadGalleryItem)
        End Sub
        Private Sub QuickStyles_DeactivatePreview(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            ' Grab the RadRibbonGallery object
            Dim gallery As RadRibbonGallery = TryCast(sender, RadRibbonGallery)
            ' Get the selected item
            Dim selectedItem As RadGalleryItem = TryCast(gallery.SelectedItem, RadGalleryItem)
        End Sub
        ' << radribbonview-features-ribbon-controls-ribbon-gallery-block_9-vb

    End Class
End Namespace
