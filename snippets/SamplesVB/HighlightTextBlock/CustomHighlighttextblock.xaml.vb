Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports System.Windows.Documents
Imports System.Windows.Media
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.HighlightTextBlock
    Public Partial Class CustomHighlighttextblock
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radhighlighttextblock-custom-highlighttextblock-inheriting_from_the_radhighlighttextblock_class_and_styling_the_matches-vb
        Public Class CustomHighlightTextBlock
            Inherits RadHighlightTextBlock
            Protected Overrides Sub HighlightTextRange(info As HighlightTextInfo)
                MyBase.HighlightTextRange(info)

                info.TextRange.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.SemiBold)
                info.TextRange.ApplyPropertyValue(TextElement.BackgroundProperty, CType(New BrushConverter().ConvertFrom("#F4FFFF"), SolidColorBrush))
                info.TextRange.ApplyPropertyValue(TextElement.ForegroundProperty, CType(New BrushConverter().ConvertFrom("#E60000"), SolidColorBrush))
            End Sub
        End Class
        ' << radhighlighttextblock-custom-highlighttextblock-inheriting_from_the_radhighlighttextblock_class_and_styling_the_matches-vb


    End Class

    ' >> radhighlighttextblock-custom-highlighttextblock-inheriting_from_the_radhighlighttextblock_class_and_removing_a_match-vb
    Public Class CustomHighlightTextBlockType
        Inherits RadHighlightTextBlock
        Protected Overrides Function GetHighlightInfos() As IEnumerable(Of HighlightTextInfo)
            Dim matches As List(Of HighlightTextInfo) = MyBase.GetHighlightInfos().ToList()
            matches.RemoveAt(matches.Count - 1)
            Return matches
        End Function
    End Class
    ' << radhighlighttextblock-custom-highlighttextblock-inheriting_from_the_radhighlighttextblock_class_and_removing_a_match-vb
End Namespace
