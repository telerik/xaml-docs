Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Layout
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.Styles

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesStylesStyles
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly editor As RadRichTextBox = New RadRichTextBox()

        Private Sub GetNormalStyle()
            ' >> radrichtextbox-features-styles-styles-block_1-vb
            Dim normalStyle = editor.Document.StyleRepository(RadDocumentDefaultStyles.NormalStyleName)
            ' << radrichtextbox-features-styles-styles-block_1-vb
        End Sub

        Private Sub CreateStyles(table As Table, paragraph As Paragraph)
            ' >> radrichtextbox-features-styles-styles-block_2-vb

            Dim charStyle As StyleDefinition = New StyleDefinition()
            charStyle.Type = StyleType.Character
            charStyle.SpanProperties.FontFamily = New FontFamily("Calibri")
            charStyle.SpanProperties.FontSize = Unit.PointToDip(20)
            charStyle.SpanProperties.ForeColor = Colors.Orange
            charStyle.DisplayName = "charStyle"
            charStyle.Name = "charStyle"

            editor.Document.StyleRepository.Add(charStyle)
            ' << radrichtextbox-features-styles-styles-block_2-vb

            ' >> radrichtextbox-features-styles-styles-block_3-vb
            Dim paragraphStyle As StyleDefinition = New StyleDefinition()
            paragraphStyle.Type = StyleType.Paragraph
            paragraphStyle.ParagraphProperties.Background = Colors.Red
            paragraphStyle.ParagraphProperties.TextAlignment = RadTextAlignment.Center
            paragraphStyle.DisplayName = "paragraphStyle"
            paragraphStyle.Name = "paragraphStyle"

            editor.Document.StyleRepository.Add(paragraphStyle)
            ' << radrichtextbox-features-styles-styles-block_3-vb

            ' >> radrichtextbox-features-styles-styles-block_4-vb
            Dim linkedParagraphStyle As StyleDefinition = New StyleDefinition()
            linkedParagraphStyle.Type = StyleType.Paragraph
            linkedParagraphStyle.ParagraphProperties.Background = Colors.Yellow
            linkedParagraphStyle.DisplayName = "linkedParagraphStyle"
            linkedParagraphStyle.Name = "linkedParagraphStyle"

            Dim linkedCharStyle As StyleDefinition = New StyleDefinition()
            linkedCharStyle.Type = StyleType.Character
            linkedCharStyle.SpanProperties.FontWeight = FontWeights.Bold
            linkedCharStyle.SpanProperties.FontSize = Unit.PointToDip(30)
            linkedCharStyle.SpanProperties.ForeColor = Colors.Purple
            linkedCharStyle.DisplayName = "linkedCharStyle"
            linkedCharStyle.Name = "linkedCharStyle"
            linkedParagraphStyle.LinkedStyle = linkedCharStyle

            editor.Document.StyleRepository.Add(linkedParagraphStyle)
            editor.Document.StyleRepository.Add(linkedCharStyle)
            ' << radrichtextbox-features-styles-styles-block_4-vb

            ' >> radrichtextbox-features-styles-styles-block_5-vb
            editor.ChangeStyleName("linkedParagraphStyle")
            ' << radrichtextbox-features-styles-styles-block_5-vb

            ' >> radrichtextbox-features-styles-styles-block_6-vb

            table.StyleName = RadDocumentDefaultStyles.DefaultTableGridStyleName
            ' << radrichtextbox-features-styles-styles-block_6-vb

            ' >> radrichtextbox-features-styles-styles-block_7-vb

            paragraph.StyleName = RadDocumentDefaultStyles.GetHeadingStyleNameByIndex(1)
            ' << radrichtextbox-features-styles-styles-block_7-vb

            ' >> radrichtextbox-features-styles-styles-block_8-vb
            Dim normalStyle = editor.Document.StyleRepository(RadDocumentDefaultStyles.NormalStyleName)
            normalStyle.ParagraphProperties.AutomaticSpacingAfter = False
            normalStyle.ParagraphProperties.SpacingAfter = 0
            ' << radrichtextbox-features-styles-styles-block_8-vb
        End Sub

    End Class
End Namespace
