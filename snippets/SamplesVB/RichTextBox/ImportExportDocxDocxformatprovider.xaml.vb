Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.IO
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportDocxDocxformatprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Function CreateRadDocument() As RadDocument
            Return New RadDocument()
        End Function

        Private Sub ImportFromStream()
            ' >> radrichtextbox-import-export-docx-docxformatprovider-block_1-vb
            Dim provider As Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider = New Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider()
            Using inputStream As FileStream = New FileStream("Sample.docx", FileMode.Open)

                radRichTextBox.Document = provider.Import(inputStream)
            End Using
            ' << radrichtextbox-import-export-docx-docxformatprovider-block_1-vb
        End Sub

        Private Sub ImportFromBytes(input As Byte())
            ' >> radrichtextbox-import-export-docx-docxformatprovider-block_2-vb
            Dim provider As Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider = New Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider()
            Dim document = provider.Import(input)
            ' << radrichtextbox-import-export-docx-docxformatprovider-block_2-vb
        End Sub

        Private Sub ExportToStream()
            ' >> radrichtextbox-import-export-docx-docxformatprovider-block_3-vb
            Dim provider As Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider = New Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider()
            Using output As FileStream = New FileStream("Sample.docx", FileMode.OpenOrCreate)
                Dim document = radRichTextBox.Document
                provider.Export(document, output)
            End Using
            ' << radrichtextbox-import-export-docx-docxformatprovider-block_3-vb
        End Sub

        Private Sub ExportToBytes()
            ' >> radrichtextbox-import-export-docx-docxformatprovider-block_4-vb
            Dim provider As Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider = New Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider()
            Dim document As RadDocument = CreateRadDocument()
            Dim output = provider.Export(document)
            ' << radrichtextbox-import-export-docx-docxformatprovider-block_4-vb
        End Sub
    End Class
End Namespace
