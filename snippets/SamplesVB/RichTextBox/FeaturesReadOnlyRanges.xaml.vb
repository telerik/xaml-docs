Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesReadOnlyRanges
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub InsertReadOnlyRange()
            ' >> radrichtextbox-features-read-only-ranges-block_2-vb
            radRichTextBox.InsertReadOnlyRange()
            ' << radrichtextbox-features-read-only-ranges-block_2-vb
        End Sub

        Private Sub CreateReadOnlyRange()
            ' >> radrichtextbox-features-read-only-ranges-block_4-vb
            Dim document As RadDocument = New RadDocument()
            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            Dim span As Span = New Span("Content prior range[")
            Dim span2 As Span = New Span("]Content after range")
            Dim readOnlyContent As Span = New Span("READ ONLY")

            Dim rangeStart As ReadOnlyRangeStart = New ReadOnlyRangeStart()
            Dim rangeEnd As ReadOnlyRangeEnd = New ReadOnlyRangeEnd()
            rangeEnd.PairWithStart(rangeStart)

            paragraph.Inlines.Add(span)
            paragraph.Inlines.Add(rangeStart)
            paragraph.Inlines.Add(readOnlyContent)
            paragraph.Inlines.Add(rangeEnd)
            paragraph.Inlines.Add(span2)

            section.Blocks.Add(paragraph)
            document.Sections.Add(section)
            ' << radrichtextbox-features-read-only-ranges-block_4-vb
        End Sub

        Private Sub DeleteReadOnlyRange()
            ' >> radrichtextbox-features-read-only-ranges-block_6-vb
            radRichTextBox.DeleteReadOnlyRange()
            ' << radrichtextbox-features-read-only-ranges-block_6-vb

            ' >> radrichtextbox-features-read-only-ranges-block_8-vb
            Dim start As ReadOnlyRangeStart = radRichTextBox.Document.EnumerateChildrenOfType(Of ReadOnlyRangeStart)().Where(Function(x) Equals(x.Tag, "ReadOnly")).FirstOrDefault()
            If start IsNot Nothing Then
                radRichTextBox.DeleteReadOnlyRange(start)
            End If
            ' << radrichtextbox-features-read-only-ranges-block_8-vb
        End Sub

    End Class
End Namespace
