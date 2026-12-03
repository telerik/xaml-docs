Imports System.Windows
Imports System.IO
Imports Telerik.Windows.Documents.FormatProviders.Html
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportHtmlHtmlformatprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Function CreateRadDocument() As RadDocument
            Return New RadDocument()
        End Function

        Private Sub ImportFromStream()
            ' >> radrichtextbox-import-export-html-htmlformatprovider-block_1-vb
            Using input As Stream = File.OpenRead("Sample.html")
                Dim provider As HtmlFormatProvider = New HtmlFormatProvider()
                Dim document = provider.Import(input)
            End Using
            ' << radrichtextbox-import-export-html-htmlformatprovider-block_1-vb
        End Sub

        Private Sub ImportFromString()
            ' >> radrichtextbox-import-export-html-htmlformatprovider-block_2-vb
            Dim html = "<p>hello world!</p>"
            Dim provider As HtmlFormatProvider = New HtmlFormatProvider()
            Dim document = provider.Import(html)
            ' << radrichtextbox-import-export-html-htmlformatprovider-block_2-vb
        End Sub

        Private Sub ExportToStream()
            ' >> radrichtextbox-import-export-html-htmlformatprovider-block_3-vb
            Dim provider As HtmlFormatProvider = New HtmlFormatProvider()
            Using output As Stream = File.Create("Sample.html")
                Dim document As RadDocument = CreateRadDocument()
                provider.Export(document, output)
            End Using
            ' << radrichtextbox-import-export-html-htmlformatprovider-block_3-vb
        End Sub

        Private Sub ExportToString()
            ' >> radrichtextbox-import-export-html-htmlformatprovider-block_4-vb
            Dim document As RadDocument = CreateRadDocument()
            Dim provider As HtmlFormatProvider = New HtmlFormatProvider()
            Dim html = provider.Export(document)
            ' << radrichtextbox-import-export-html-htmlformatprovider-block_4-vb
        End Sub

    End Class
End Namespace
