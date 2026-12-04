Imports System.Windows
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.Merging

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesMergeDocumentsRaddocumentmerger
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateMerger(targetDocument As RadDocument)
            ' >> radrichtextbox-features-merge-documents-raddocumentmerger-block_1-vb

            Dim merger As RadDocumentMerger = New RadDocumentMerger(targetDocument)
            ' << radrichtextbox-features-merge-documents-raddocumentmerger-block_1-vb
        End Sub

    End Class
End Namespace
