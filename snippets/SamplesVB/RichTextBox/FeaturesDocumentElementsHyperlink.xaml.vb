Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports Telerik.Windows.Documents.Layout
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.UI

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesDocumentElementsHyperlink
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub InsertExternalHyperlink()
            ' >> radrichtextbox-features-document-elements-hyperlink-block_1-vb
            Dim info As HyperlinkInfo = New HyperlinkInfo() With {
        .NavigateUri = "https://www.telerik.com/products/wpf/overview.aspx",
        .Target = HyperlinkTargets.Blank,
        .IsAnchor = False,
        .ToolTip = "Telerik UI for WPF website"
    }
            radRichTextBox.InsertHyperlink(info, "RichTextBox demo")
            ' << radrichtextbox-features-document-elements-hyperlink-block_1-vb
        End Sub

        Private Sub InsertBookmarkHyperlink()
            ' >> radrichtextbox-features-document-elements-hyperlink-block_2-vb
            Dim info As HyperlinkInfo = New HyperlinkInfo() With {
            .NavigateUri = "bookmark1",
            .Target = HyperlinkTargets.Self,
            .IsAnchor = True
        }
            radRichTextBox.InsertHyperlink(info, "Link to Bookmark 1")
            ' << radrichtextbox-features-document-elements-hyperlink-block_2-vb
        End Sub

        Private Sub RemoveHyperlink()
            ' >> radrichtextbox-features-document-elements-hyperlink-block_3-vb
            radRichTextBox.RemoveHyperlink()
            ' << radrichtextbox-features-document-elements-hyperlink-block_3-vb
        End Sub

        Private Sub CreateHyperlinkRange()
            ' >> radrichtextbox-features-document-elements-hyperlink-block_4-vb
            ' creating the hyperlink range	
            Dim hyperlinkStart As HyperlinkRangeStart = New HyperlinkRangeStart()
            Dim hyperlinkEnd As HyperlinkRangeEnd = New HyperlinkRangeEnd()
            hyperlinkEnd.PairWithStart(hyperlinkStart)
            Dim hyperlinkInfo As HyperlinkInfo = New HyperlinkInfo() With {
                        .NavigateUri = "http://telerik.com",
                        .Target = HyperlinkTargets.Blank
                    }
            hyperlinkStart.HyperlinkInfo = hyperlinkInfo

            ' document setup
            Dim document As RadDocument = New RadDocument()
            Dim section As Section = New Section()
            Dim paragraph As Paragraph = New Paragraph()
            Dim spanBefore As Span = New Span("Text before the image ")
            Dim image As ImageInline = New ImageInline(New Uri("/Telerik.Windows.Controls.RichTextBoxUI;component/Images/MSOffice/32/Picture.png", UriKind.Relative))
            image.Size = New Size(32, 32)
            Dim spanAfter As Span = New Span(" and some text after the image")

            ' inserting the hyper link range and the content where the hyper links spans
            paragraph.Inlines.Add(hyperlinkStart)
            paragraph.Inlines.Add(spanBefore)
            paragraph.Inlines.Add(image)
            paragraph.Inlines.Add(spanAfter)
            section.Blocks.Add(paragraph)
            Dim anotherParagraph As Paragraph = New Paragraph()
            anotherParagraph.Inlines.Add(New Span("Another paragraph here and still in hyperlink"))
            anotherParagraph.Inlines.Add(hyperlinkEnd)

            section.Blocks.Add(anotherParagraph)
            document.Sections.Add(section)
            radRichTextBox.Document = document
            ' << radrichtextbox-features-document-elements-hyperlink-block_4-vb
        End Sub

        Private Sub ReplaceHyperlinks()
            ' >> radrichtextbox-features-document-elements-hyperlink-block_5-vb
            Dim links As IEnumerable(Of HyperlinkRangeStart) = radRichTextBox.Document.EnumerateChildrenOfType(Of HyperlinkRangeStart)()
            For Each link In links
                radRichTextBox.Document.CaretPosition.MoveToInline(TryCast(link.FirstLayoutBox, InlineLayoutBox), 0)
                radRichTextBox.Document.Selection.SelectAnnotationRange(link)
                radRichTextBox.Delete(False)
                radRichTextBox.Insert("Removed hyperlink")
            Next
            ' << radrichtextbox-features-document-elements-hyperlink-block_5-vb
        End Sub

        ' This region contains XAML rather than executable C#.
        Private Const HyperlinkToolTipMarkup As String = "// >> radrichtextbox-features-document-elements-hyperlink-block_6-cs" & vbCrLf & vbTab & "<telerik:RadRichTextBox HyperlinkToolTipFormatString = ""{}Navigate to '{0}' by pressing {1}"" />" & vbCrLf & "// << radrichtextbox-features-document-elements-hyperlink-block_6-cs"

        Private Sub InsertHyperlinkWithToolTip()
            ' >> radrichtextbox-features-document-elements-hyperlink-block_7-vb
            Dim info As HyperlinkInfo = New HyperlinkInfo() With {
                .NavigateUri = "https://www.telerik.com/products/wpf/overview.aspx",
            .Target = HyperlinkTargets.Blank,
            .IsAnchor = False,
            .ToolTip = "Telerik UI for WPF product page. Use Ctrl+Click to open the page."
                    }
            radRichTextBox.InsertHyperlink(info, "UI for WPF")
            ' << radrichtextbox-features-document-elements-hyperlink-block_7-vb
        End Sub

        ' >> radrichtextbox-features-document-elements-hyperlink-block_8-vb
        Private Sub RadRichTextBox_HyperlinkToolTipShowing(sender As Object, e As HyperlinkToolTipShowingEventArgs)
            Dim hyperlinkAnnotationRangeStart = e.HyperlinkAnnotationMarker
            Dim hyperlinkInfo = hyperlinkAnnotationRangeStart.HyperlinkInfo
            Dim originalToolTip = e.ToolTip

            e.ToolTip = "New tooltip value"

            ' set e.Cancel = true; to cancel the tooltip showing
        End Sub
        ' << radrichtextbox-features-document-elements-hyperlink-block_8-vb

        Private Sub EnableSingleClickNavigation()
            ' >> radrichtextbox-features-document-elements-hyperlink-block_9-vb
            radRichTextBox.HyperlinkNavigationMode = HyperlinkNavigationMode.Click
            ' << radrichtextbox-features-document-elements-hyperlink-block_9-vb
        End Sub

        ' >> radrichtextbox-features-document-elements-hyperlink-block_10-vb
        Private Sub RadRichTextBox_HyperlinkClicked(sender As Object, e As HyperlinkClickedEventArgs)
            Dim link = e.URL
            If link.EndsWith("exe") Then
                e.Handled = True
                Dim Result = MessageBox.Show("You are about to open an executable file. Do you want to proceed", "Possible unsafe link", MessageBoxButton.YesNo, MessageBoxImage.Question)

                If Result = MessageBoxResult.Yes Then
                    Call Process.Start(New ProcessStartInfo() With {
        .FileName = link,
        .UseShellExecute = True
    })
                End If
            End If
        End Sub
        ' << radrichtextbox-features-document-elements-hyperlink-block_10-vb

    End Class
End Namespace
