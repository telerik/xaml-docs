Imports System.Windows
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.Merging

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesMergeDocumentsMerge
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub InsertDocument(merger As RadDocumentMerger, sourceDocument As RadDocument)
            ' >> radrichtextbox-features-merge-documents-merge-block_1-vb

            Dim options As InsertDocumentOptions = New InsertDocumentOptions()
            options.ConflictingStylesResolutionMode = ConflictingStylesResolutionMode.UseTargetStyle
            options.InsertLastParagraphMarker = False

            merger.InsertDocument(sourceDocument, options)
            ' << radrichtextbox-features-merge-documents-merge-block_1-vb
        End Sub

    End Class
End Namespace
