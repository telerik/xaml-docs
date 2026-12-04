Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Input
Imports System.Windows.Media
Imports Telerik.Windows.Documents
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesPositioning
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub GetCurrentSpanText()
            ' >> radrichtextbox-features-positioning-block_2-vb
            Dim currentSpanText As String = radRichTextBox.Document.CaretPosition.GetCurrentSpan().Text
            ' << radrichtextbox-features-positioning-block_2-vb
        End Sub

        Private Sub SetCaretWidth()
            ' >> radrichtextbox-features-positioning-block_4-vb
            radRichTextBox.CaretWidthScaleFactor = 10
            ' << radrichtextbox-features-positioning-block_4-vb
        End Sub

        Private Sub GetSpanTextAtPosition()
            ' >> radrichtextbox-features-positioning-block_6-vb
            Dim position As DocumentPosition = New DocumentPosition(radRichTextBox.Document)
            Dim currentSpanText As String = position.GetCurrentSpan().Text
            ' << radrichtextbox-features-positioning-block_6-vb
        End Sub

        Private Sub GetCurrentParagraph()
            ' >> radrichtextbox-features-positioning-block_8-vb
            Dim documentPosition = radRichTextBox.Document.CaretPosition
            Dim paragraph As Paragraph = documentPosition.GetCurrentParagraph()

            ' << radrichtextbox-features-positioning-block_8-vb
        End Sub

        Private Sub GetCurrentInline()
            ' >> radrichtextbox-features-positioning-block_10-vb
            Dim documentPosition = radRichTextBox.Document.CaretPosition
            Dim inline As Inline = documentPosition.GetCurrentInline()
            ' << radrichtextbox-features-positioning-block_10-vb
        End Sub

        Private Sub GetCurrentWord()
            ' >> radrichtextbox-features-positioning-block_12-vb
            Dim documentPosition = radRichTextBox.Document.CaretPosition
            Dim word As String = documentPosition.GetCurrentWord()
            ' << radrichtextbox-features-positioning-block_12-vb
        End Sub

        Private Sub GetPositionFromPoint()
            ' >> radrichtextbox-features-positioning-block_14-vb
            Dim position As Point = GetMousePosition()
            Dim documentPosition = radRichTextBox.ActiveEditorPresenter.GetDocumentPositionFromViewPoint(position)
            ' << radrichtextbox-features-positioning-block_14-vb
        End Sub

        Private Sub GetPointFromPosition()
            ' >> radrichtextbox-features-positioning-block_16-vb
            Dim documentPosition = radRichTextBox.Document.CaretPosition
            Dim position = radRichTextBox.ActiveEditorPresenter.GetViewPointFromDocumentPosition(documentPosition)
            ' << radrichtextbox-features-positioning-block_16-vb
        End Sub

        Private Function GetMousePosition() As Point
            Return Mouse.GetPosition(radRichTextBox)
        End Function

        ' >> radrichtextbox-features-positioning-block_18-vb
        Private Sub CaretPosition_LocationChanged(sender As Object, e As EventArgs)
            If radRichTextBox.Document.CaretPosition.IsPositionInsideTable Then
                Dim table As Table = radRichTextBox.Document.CaretPosition.GetCurrentTable()
                table.Background = Colors.Red
            End If
        End Sub
        ' << radrichtextbox-features-positioning-block_18-vb

    End Class
End Namespace
