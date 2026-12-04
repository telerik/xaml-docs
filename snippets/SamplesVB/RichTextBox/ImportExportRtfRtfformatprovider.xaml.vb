Imports System.Windows
Imports System.IO
Imports Telerik.Windows.Documents.FormatProviders.Rtf
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportRtfRtfformatprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Function CreateRadDocument() As RadDocument
            Return New RadDocument()
        End Function

        Private Sub ImportFromStream()
            ' >> radrichtextbox-import-export-rtf-rtfformatprovider-block_1-vb
            Dim provider As RtfFormatProvider = New RtfFormatProvider()
            Using input As Stream = File.OpenRead("Sample.rtf")
                Dim document = provider.Import(input)
            End Using
            ' << radrichtextbox-import-export-rtf-rtfformatprovider-block_1-vb
        End Sub

        Private Sub ImportFromString(input As String)
            ' >> radrichtextbox-import-export-rtf-rtfformatprovider-block_2-vb
            Dim provider As RtfFormatProvider = New RtfFormatProvider()
            Dim document = provider.Import(input)
            ' << radrichtextbox-import-export-rtf-rtfformatprovider-block_2-vb
        End Sub

        Private Sub ExportToStream()
            ' >> radrichtextbox-import-export-rtf-rtfformatprovider-block_3-vb
            Dim provider As RtfFormatProvider = New RtfFormatProvider()
            Using output As Stream = File.Create("sample.rtf")
                Dim document As RadDocument = CreateRadDocument()
                provider.Export(document, output)
            End Using
            ' << radrichtextbox-import-export-rtf-rtfformatprovider-block_3-vb
        End Sub

        Private Sub ExportToString()
            ' >> radrichtextbox-import-export-rtf-rtfformatprovider-block_4-vb
            Dim provider As RtfFormatProvider = New RtfFormatProvider()
            Dim document As RadDocument = CreateRadDocument()
            Dim output = provider.Export(document)
            ' << radrichtextbox-import-export-rtf-rtfformatprovider-block_4-vb
        End Sub

    End Class
End Namespace
