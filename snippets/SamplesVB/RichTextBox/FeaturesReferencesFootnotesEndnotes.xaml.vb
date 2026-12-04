Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Model.Notes

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesReferencesFootnotesEndnotes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichtextBox As RadRichTextBox = New RadRichTextBox()

        Public Interface DummyInterface1

            ' >> radrichtextbox-features-references-footnotes-endnotes-block_1-vb
            Sub InsertFootnote()

            Sub InsertFootnote(footnote As Note)

            Sub InsertEndnote()

            Sub InsertEndnote(endnote As Note)
            ' << radrichtextbox-features-references-footnotes-endnotes-block_1-vb
        End Interface

        Public MustInherit Class DummyAbstractClass2
            ' >> radrichtextbox-features-references-footnotes-endnotes-block_2-vb
            Public Shared Function CreateCustomMarkFootnote(symbol As String, Optional fontFamily As FontFamily = Nothing) As Note
                Return Nothing
            End Function

            Public Shared Function CreateCustomMarkEndnote(symbol As String, Optional fontFamily As FontFamily = Nothing) As Note
                Return Nothing
            End Function

            Public Shared Function CreateDefaultFootnote() As Note
                Return Nothing
            End Function

            Public Shared Function CreateDefaultEndnote() As Note
                Return Nothing
            End Function
            ' << radrichtextbox-features-references-footnotes-endnotes-block_2-vb
        End Class

        Private Sub InsertCustomFootnote()
            ' >> radrichtextbox-features-references-footnotes-endnotes-block_3-vb
            Dim note As Note = Note.CreateCustomMarkFootnote("$", New FontFamily("Calibri"))
            radRichtextBox.InsertFootnote(note)
            ' << radrichtextbox-features-references-footnotes-endnotes-block_3-vb
        End Sub

        Public Interface DummyInterface3
            ' >> radrichtextbox-features-references-footnotes-endnotes-block_4-vb
            Sub GoToNextFootnote()

            Sub GoToPreviousFootnote()

            Sub GoToNextEndnote()

            Sub GoToPreviousEndnote()
            ' << radrichtextbox-features-references-footnotes-endnotes-block_4-vb
        End Interface

        Private Sub ScrollToEndnote()
            ' >> radrichtextbox-features-references-footnotes-endnotes-block_5-vb
            Dim noteRangeStart As EndnoteRangeStart = radRichtextBox.Document.EnumerateChildrenOfType(Of EndnoteRangeStart)().FirstOrDefault()

            If noteRangeStart IsNot Nothing Then
                radRichtextBox.ScrollToNote(noteRangeStart.Note)
            End If
            ' << radrichtextbox-features-references-footnotes-endnotes-block_5-vb
        End Sub

    End Class
End Namespace
