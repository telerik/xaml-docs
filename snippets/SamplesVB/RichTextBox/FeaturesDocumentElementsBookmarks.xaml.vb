Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq
Imports Telerik.Windows.Documents
Imports Telerik.Windows.Documents.Layout
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesDocumentElementsBookmarks
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()
        Private ReadOnly bookmarksToContent As Dictionary(Of String, String) = New Dictionary(Of String, String)()

        ' >> radrichtextbox-features-document-elements-bookmarks-block_1-vb
        Private Sub ReplaceContentOfBookmark(bookmarkName As String)
            Dim bookmark = radRichTextBox.Document.GetBookmarkByName(bookmarkName)
            radRichTextBox.Document.Selection.SelectAnnotationRange(bookmark)
            radRichTextBox.Delete(False)
            radRichTextBox.Insert(bookmarksToContent(bookmarkName))
        End Sub
        ' << radrichtextbox-features-document-elements-bookmarks-block_1-vb

        ' >> radrichtextbox-features-document-elements-bookmarks-block_2-vb
        Private Sub ChangeAllBookmarks(radRichTextBox As RadRichTextBox)
            Dim bookmarks As BookmarkRangeStart() = Me.radRichTextBox.Document.GetAllBookmarks().ToArray()
            Dim start As DocumentPosition = New DocumentPosition(radRichTextBox.Document)
            Dim [end] As DocumentPosition = New DocumentPosition(radRichTextBox.Document)
            For Each item In bookmarks
                radRichTextBox.Document.GoToBookmark(item)

                start.MoveToInline(TryCast(item.FirstLayoutBox, InlineLayoutBox), 0)
                [end].MoveToInline(TryCast(item.End.FirstLayoutBox, InlineLayoutBox), 0)
                start.MoveToNextInline()
                radRichTextBox.Document.Selection.SetSelectionStart(start)
                radRichTextBox.Document.Selection.AddSelectionEnd([end])

                radRichTextBox.Delete(False)

                radRichTextBox.Insert(bookmarksToContent(item.Name))
            Next
        End Sub
        ' << radrichtextbox-features-document-elements-bookmarks-block_2-vb

    End Class
End Namespace
