Imports System.Windows
Imports Telerik.Windows.Documents.FormatProviders
Imports Telerik.Windows.Documents.FormatProviders.Html

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class ImportExportFeaturesDataProviders
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-import-export-features-data-providers-block_5-vb
        Private Sub XamlDataProvider_SetupDocument(sender As Object, e As SetupDocumentEventArgs)
            e.Document.LayoutMode = Telerik.Windows.Documents.Model.DocumentLayoutMode.Paged
        End Sub
        ' << radrichtextbox-import-export-features-data-providers-block_5-vb

        Private Sub RegisterHtmlProvider()
            ' >> radrichtextbox-import-export-features-data-providers-block_8-vb
            Call DocumentFormatProvidersManager.RegisterFormatProvider(New HtmlFormatProvider())
            ' << radrichtextbox-import-export-features-data-providers-block_8-vb
        End Sub

    End Class
End Namespace
