Imports System
Imports System.IO
Imports System.Windows
Imports Telerik.Documents.Fixed.FormatProviders.Pdf
Imports Telerik.Documents.Fixed.FormatProviders.Pdf.Import
Imports Telerik.Windows.Documents.Fixed

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class ShowingAFile
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-showing-a-file-block_5-vb

            Dim pdfFilePath = "Sample.pdf"
            Dim stream As MemoryStream = New MemoryStream()

            Using input As Stream = File.OpenRead(pdfFilePath)
                input.CopyTo(stream)
            End Using

            Dim provider As PdfFormatProvider = New PdfFormatProvider()
            provider.ImportSettings = PdfImportSettings.ReadOnDemand
            Dim doc = provider.Import(stream, Nothing)
            Me.pdfViewer.Document = doc
            ' << radpdfviewer-showing-a-file-block_5-vb
        End Sub

        ' >> radpdfviewer-showing-a-file-block_3-vb

        Private Sub LoadFromStream(sender As Object, e As RoutedEventArgs)
            Dim str As Stream = Application.GetResourceStream(New Uri("PdfViewerDemo;component/SampleData/Sample.pdf", UriKind.Relative)).Stream
            Me.pdfViewer.DocumentSource = New PdfDocumentSource(str)
        End Sub
        ' << radpdfviewer-showing-a-file-block_3-vb

        ' >> radpdfviewer-showing-a-file-block_4-vb

        Private Sub LoadFromUri(sender As Object, e As RoutedEventArgs)
            Me.pdfViewer.DocumentSource = New PdfDocumentSource(New Uri("PdfViewerDemo;component/SampleData/Sample.pdf", UriKind.Relative))
        End Sub
        ' << radpdfviewer-showing-a-file-block_4-vb



        ' >> radpdfviewer-showing-a-file-block_8-vb
        Public Class Context
            Public Property Source As String ' the type here can be also Uri or Stream
        End Class
        ' << radpdfviewer-showing-a-file-block_8-vb
        Private Sub test4()
            ' >> radpdfviewer-showing-a-file-block_10-vb
            Me.pdfViewer.DefaultImportSettings = PdfImportSettings.ReadOnDemand
            ' << radpdfviewer-showing-a-file-block_10-vb

            Dim stream As Stream = Nothing
            ' >> radpdfviewer-showing-a-file-block_11-vb
            Dim source As PdfDocumentSource = New PdfDocumentSource(stream, PdfImportSettings.ReadOnDemand)
            ' << radpdfviewer-showing-a-file-block_11-vb
        End Sub


    End Class
End Namespace
