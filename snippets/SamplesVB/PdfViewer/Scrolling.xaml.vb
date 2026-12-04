Imports System
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Documents.Fixed.Model.Navigation
Imports Telerik.Documents.Fixed.Search
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class Scrolling
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-scrolling-block_4-vb

            pdfViewer.VerticalScrollBar.Width = 20
            pdfViewer.VerticalScrollBar.MinHeight = 20
            pdfViewer.VerticalScrollBar.MaxHeight = 200

            pdfViewer.HorizontalScrollBar.Height = 30
            pdfViewer.HorizontalScrollBar.MinWidth = 100
            pdfViewer.HorizontalScrollBar.MaxWidth = 400
            ' << radpdfviewer-scrolling-block_4-vb

            ' >> radpdfviewer-scrolling-block_1-vb

            pdfViewer.ScrollToHorizontalOffset(50)
            ' << radpdfviewer-scrolling-block_1-vb

            ' >> radpdfviewer-scrolling-block_2-vb

            pdfViewer.ScrollToVerticalOffset(50)
            ' << radpdfviewer-scrolling-block_2-vb

            ' >> radpdfviewer-scrolling-block_3-vb

            Dim search = "word"
            Dim document = pdfViewer.Document

            Dim result = pdfViewer.Find(search)

            If result Is Nothing OrElse result Is SearchResult.NotFound Then
                MessageBox.Show("Not Found")
                Return
            End If

            document.Selection.Clear()
            document.CaretPosition.MoveToPosition(result.Range.StartPosition)
            pdfViewer.Select(result.Range)

            Dim page = result.Range.StartPosition.Page
            Dim geometry = document.Selection.GetSelectionGeometry(page)

            Dim top = Double.MaxValue
            For Each figure In geometry.Figures
                top = Math.Min(top, figure.StartPoint.Y)

                Dim polyline = CType(figure.Segments(0), PolyLineSegment)
                For Each point In polyline.Points
                    top = Math.Min(top, point.Y)
                Next
            Next

            Dim location As Location = New Location With {
                .Page = page,
                .Top = top
            }
            pdfViewer.GoToDestination(location)
            ' << radpdfviewer-scrolling-block_3-vb
        End Sub





    End Class
End Namespace
