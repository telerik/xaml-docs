Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Text.RegularExpressions
Imports System.Windows.Media
Imports Telerik.Windows.Documents
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.TextSearch

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesSearch
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        ' >> radrichtextbox-features-search-block_2-vb
        Private Sub SelectAllMatches(toSearch As String)
            radRichTextBox.Document.Selection.Clear() ' this clears the selection before processing
            Dim search As DocumentTextSearch = New DocumentTextSearch(radRichTextBox.Document)
            For Each textRange In search.FindAll(toSearch)
                radRichTextBox.Document.Selection.AddSelectionStart(textRange.StartPosition)
                radRichTextBox.Document.Selection.AddSelectionEnd(textRange.EndPosition)
            Next
        End Sub
        ' << radrichtextbox-features-search-block_2-vb

        Private Sub EscapeSearchText(toSearch As String)
            ' >> radrichtextbox-features-search-block_4-vb
            toSearch = Regex.Escape(toSearch)
            ' << radrichtextbox-features-search-block_4-vb
        End Sub

        Private Sub FormatSelection()
            ' >> radrichtextbox-features-search-block_6-vb
            radRichTextBox.ChangeTextHighlightColor(Colors.LightGray)  ' will highlight all selected words in LightGray
            radRichTextBox.ChangeFontSize(Unit.PointToDip(32))   ' will increase the font size of the words to 30 DIP
            radRichTextBox.ChangeFontFamily(New FontFamily("Comic Sans MS")) ' will change the font family of the spans, containing these words.
            ' << radrichtextbox-features-search-block_6-vb

            ' >> radrichtextbox-features-search-block_8-vb
            radRichTextBox.Document.Selection.Clear()
            ' << radrichtextbox-features-search-block_8-vb
        End Sub

        ' >> radrichtextbox-features-search-block_10-vb
        Private Sub ReplaceAllMatches(toSearch As String, toReplaceWith As String)
            radRichTextBox.Document.Selection.Clear() ' this clears the selection before processing
            Dim search As DocumentTextSearch = New DocumentTextSearch(radRichTextBox.Document)
            Dim rangesTrackingDocumentChanges As List(Of TextRange) = New List(Of TextRange)()
            For Each textRange In search.FindAll(toSearch)
                Dim newRange As TextRange = New TextRange(New DocumentPosition(textRange.StartPosition, True), New DocumentPosition(textRange.EndPosition, True))
                rangesTrackingDocumentChanges.Add(newRange)
            Next
            For Each textRange In rangesTrackingDocumentChanges
                radRichTextBox.Document.Selection.AddSelectionStart(textRange.StartPosition)
                radRichTextBox.Document.Selection.AddSelectionEnd(textRange.EndPosition)
                radRichTextBox.Insert(toReplaceWith)
                textRange.StartPosition.Dispose()
                textRange.EndPosition.Dispose()
            Next
        End Sub
        ' << radrichtextbox-features-search-block_10-vb

    End Class
End Namespace
