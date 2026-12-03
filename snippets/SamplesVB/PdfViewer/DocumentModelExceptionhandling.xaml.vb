Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Fixed
Imports Telerik.Documents.Fixed.Exceptions

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class DocumentModelExceptionhandling
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private pdfViewer As RadPdfViewer

        ' >> radpdfviewer-document-model-exceptionhandling-block_1-vb
        Private Sub LoadFromUri(sender As Object, e As RoutedEventArgs)
            pdfViewer.DocumentSource = New PdfDocumentSource(New Uri("PdfViewerDemo;component/SampleData/Sample.pdf", UriKind.Relative))
            AddHandler pdfViewer.DocumentSource.DocumentUnhandledException, AddressOf DocumentSource_DocumentUnhandledException
        End Sub

        Private Sub DocumentSource_DocumentUnhandledException(sender As Object, e As Telerik.Documents.Fixed.Model.DocumentUnhandledExceptionEventArgs)
            Dim filterException As NotSupportedFilterException = TryCast(e.Exception, NotSupportedFilterException)
            If filterException IsNot Nothing Then
                ' The document contains a filter which is not supported.
            End If
        End Sub
        ' << radpdfviewer-document-model-exceptionhandling-block_1-vb

    End Class
End Namespace
