Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Documents.Fixed.Model
Imports Telerik.Windows.Documents.UI

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class ExportFixedpageToImage
        Inherits Window
        Private radFixedPageInstance As RadFixedPage
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-export-fixedpage-to-image-block_1-vb
            Dim thumbnailFactory As ThumbnailFactory = New ThumbnailFactory()
            Dim imageSource As ImageSource = thumbnailFactory.CreateThumbnail(radFixedPageInstance, New Size(150, 250))
            ' << radpdfviewer-export-fixedpage-to-image-block_1-vb
        End Sub



    End Class
End Namespace
