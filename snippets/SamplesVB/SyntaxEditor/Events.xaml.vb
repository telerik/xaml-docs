Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.SyntaxEditor
Imports System.Linq

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private syntaxEditor As RadSyntaxEditor
        ' >> radsyntaxeditor-events-block_1-vb

        Private Sub CompletionListWindow_TextInserting(sender As Object, e As CompletionListTextInsertingEventArgs)
            Dim lineText As String = syntaxEditor.Document.CurrentSnapshot.GetLineFromPosition(syntaxEditor.CaretPosition.Index).GetText()
            Dim splitted = lineText.Split(New Char() {" "c})
            Dim lastWord As String = splitted.Last()
            If e.TextToInsert.ToLower().StartsWith(lastWord.ToLower()) Then
                Dim wordLength = lastWord.Length
                Dim spanEnd = e.SpanToReplace.Start
                e.SpanToReplace = Telerik.Windows.SyntaxEditor.Core.Text.Span.FromBounds(spanEnd - wordLength, spanEnd)
            End If
        End Sub
        ' << radsyntaxeditor-events-block_1-vb

    End Class
End Namespace
