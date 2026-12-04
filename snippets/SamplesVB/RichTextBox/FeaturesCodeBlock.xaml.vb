Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.Code
Imports Telerik.Windows.Documents.Model.Styles

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesCodeBlock
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub InsertCodeBlock()
            ' >> radrichtextbox-features-code-block-block_1-vb
            Dim code = "this.IsCodeBlock = true;" & vbLf & "this.IsCodeBlock = false;" & vbLf & "this.IsCodeBlock = true;"
            Dim formattingSettings As CodeFormattingSettings = New CodeFormattingSettings(CodeLanguages.CSharp)
            formattingSettings.IsLineNumberingEnabled = True
            formattingSettings.IsAlternatingLinesEnabled = True

            radRichTextBox.InsertCodeBlock(code, formattingSettings)
            ' << radrichtextbox-features-code-block-block_1-vb
        End Sub

        Private Sub DeleteCodeBlock(codeBlockRangeStart As CodeAnnotationRangeStart)
            ' >> radrichtextbox-features-code-block-block_2-vb
            radRichTextBox.DeleteCodeBlock(codeBlockRangeStart)
            ' << radrichtextbox-features-code-block-block_2-vb
        End Sub

        Private Sub RegisterCommentStyle()
            ' >> radrichtextbox-features-code-block-block_3-vb
            Dim commentJS As StyleDefinition = New StyleDefinition("CommentJS", StyleType.Character)
            commentJS.SpanProperties.ForeColor = Colors.Gray
            commentJS.IsCustom = False
            commentJS.IsPrimary = False

            radRichTextBox.Document.CodeFormatter.RegisterClassificationType(ClassificationTypes.Comment, CodeLanguages.JavaScript, commentJS)
            ' << radrichtextbox-features-code-block-block_3-vb
        End Sub

    End Class
End Namespace
