Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.IO
Imports Telerik.Windows.Documents.FormatProviders.Xaml

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportXamlXamlformatprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ImportFromStream()
            ' >> radrichtextbox-import-export-xaml-xamlformatprovider-block_1-vb
            Dim xamlformatProvider As XamlFormatProvider = New XamlFormatProvider()
            Using inputStream As FileStream = New FileStream("XamlDocument.xaml", FileMode.Open)

                radRichTextBox.Document = xamlformatProvider.Import(inputStream)
            End Using
            ' << radrichtextbox-import-export-xaml-xamlformatprovider-block_1-vb
        End Sub

        Private Sub ExportToStream()
            ' >> radrichtextbox-import-export-xaml-xamlformatprovider-block_2-vb
            Dim provider As XamlFormatProvider = New XamlFormatProvider()
            Using output As FileStream = New FileStream("XamlDocument.xaml", FileMode.OpenOrCreate)
                Dim document = radRichTextBox.Document
                provider.Export(document, output)
            End Using
            ' << radrichtextbox-import-export-xaml-xamlformatprovider-block_2-vb
        End Sub
    End Class
End Namespace
