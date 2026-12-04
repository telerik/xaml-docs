Imports System.Windows
Imports System.IO
Imports Telerik.Windows.Documents.FormatProviders.Txt
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportPlainTextTxtTxtformatprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Function CreateRadDocument() As RadDocument
            Return New RadDocument()
        End Function

        Private Sub ImportFromStream()
            ' >> radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_1-vb
            Dim provider As TxtFormatProvider = New TxtFormatProvider()
            Using input As Stream = File.OpenRead("Sample.txt")
                Dim document = provider.Import(input)
            End Using
            ' << radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_1-vb
        End Sub

        Private Sub ImportFromString(input As String)
            ' >> radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_2-vb
            Dim provider As TxtFormatProvider = New TxtFormatProvider()
            Dim document = provider.Import(input)
            ' << radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_2-vb
        End Sub

        Private Sub ExportToStream()
            ' >> radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_3-vb
            Dim provider As TxtFormatProvider = New TxtFormatProvider()
            Using output As Stream = File.OpenWrite("sample.txt")
                Dim document As RadDocument = CreateRadDocument()
                provider.Export(document, output)
            End Using
            ' << radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_3-vb
        End Sub

        Private Sub ExportToString()
            ' >> radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_4-vb
            Dim provider As TxtFormatProvider = New TxtFormatProvider()
            Dim document As RadDocument = CreateRadDocument()
            Dim output = provider.Export(document)
            ' << radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_4-vb
        End Sub

    End Class
End Namespace
