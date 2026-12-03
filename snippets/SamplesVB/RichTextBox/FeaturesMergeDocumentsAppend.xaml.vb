Imports System.Windows
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.Merging

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesMergeDocumentsAppend
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub AppendDocument(merger As RadDocumentMerger, sourceDocument As RadDocument)
            ' >> radrichtextbox-features-merge-documents-append-block_1-vb

            Dim options As AppendDocumentOptions = New AppendDocumentOptions()
            options.ConflictingStylesResolutionMode = ConflictingStylesResolutionMode.UseTargetStyle
            options.FirstSourceSectionPropertiesResolutionMode = SectionPropertiesResolutionMode.Target

            merger.AppendDocument(sourceDocument, options)
            ' << radrichtextbox-features-merge-documents-append-block_1-vb
        End Sub

    End Class
End Namespace
