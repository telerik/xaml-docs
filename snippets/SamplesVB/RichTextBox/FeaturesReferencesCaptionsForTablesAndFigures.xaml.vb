Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesReferencesCaptionsForTablesAndFigures
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox1 As RadRichTextBox = New RadRichTextBox()
        Private ReadOnly Property editor As RadRichTextBox
            Get
                Return radRichTextBox1
            End Get
        End Property

        ' >> radrichtextbox-features-references-captions-for-tables-and-figures-block_1-vb
        ' << radrichtextbox-features-references-captions-for-tables-and-figures-block_1-vb
        Public Sub InsertCaption(definition As CaptionDefinition, caption As String, includeLabel As Boolean, insertBelow As Boolean)
            radRichTextBox1.InsertCaption(definition, caption, includeLabel, insertBelow)
        End Sub

        Private Sub InsertCaptions()
            ' >> radrichtextbox-features-references-captions-for-tables-and-figures-block_2-vb
            Dim captionDefinition As CaptionDefinition = New CaptionDefinition()
            captionDefinition.Label = "testLabel"
            captionDefinition.NumberingFormat = Fields.NumberingFormat.Arabic
            captionDefinition.SeparatorType = Fields.CaptionSeparatorType.Colon
            radRichTextBox1.InsertCaption(captionDefinition, "captionText", True, True)
            ' << radrichtextbox-features-references-captions-for-tables-and-figures-block_2-vb

            ' >> radrichtextbox-features-references-captions-for-tables-and-figures-block_3-vb
            radRichTextBox1.InsertCaption(editor.Document.CaptionDefinitions("Table"), "captionText", True, True)
            ' << radrichtextbox-features-references-captions-for-tables-and-figures-block_3-vb
        End Sub

    End Class
End Namespace
