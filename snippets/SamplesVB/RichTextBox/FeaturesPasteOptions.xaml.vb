Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesPasteOptions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub PasteWithMergeFormatting()
            ' >> radrichtextbox-features-paste-options-block_2-vb
            Me.radRichTextBox.Paste(PasteOption.MergeFormatting)
            ' << radrichtextbox-features-paste-options-block_2-vb
        End Sub

    End Class
End Namespace
