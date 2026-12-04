Imports System.Windows
Imports Telerik.Documents.Fixed.Model.Navigation

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class Bookmarks
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-bookmarks-block_2-vb
            Dim lastBookmarkItem As BookmarkItem = Me.pdfViewer.Document.Bookmarks.LastOrDefault()
            ' << radpdfviewer-bookmarks-block_2-vb

            ' >> radpdfviewer-bookmarks-block_3-vb
            Me.pdfViewer.CommandDescriptors.ActivateBookmarkItemCommandDescriptor.Command.Execute(lastBookmarkItem)
            ' << radpdfviewer-bookmarks-block_3-vb

            ' >> radpdfviewer-bookmarks-block_4-vb
            Me.pdfViewer.CommandDescriptors.SyncCurrentBookmarkItemCommandDescriptor.Command.Execute(Nothing)
            ' << radpdfviewer-bookmarks-block_4-vb
        End Sub



    End Class
End Namespace
