Imports System.Windows
Imports Telerik.Windows.Documents.Layout
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class HowToGuidelinesForPrintingWithRaddocument
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateTable()
            ' >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_1-vb
            Dim table As Table = New Table()
            Dim row1 As TableRow = New TableRow()
            Dim row2 As TableRow = New TableRow()
            Dim cell11 As TableCell = New TableCell() With {
                    .ColumnSpan = 2
                }
            Dim cell12 As TableCell = New TableCell()
            Dim cell21 As TableCell = New TableCell()
            Dim cell22 As TableCell = New TableCell() With {
                    .ColumnSpan = 2
                }

            row1.Cells.Add(cell11)
            row1.Cells.Add(cell12)
            row2.Cells.Add(cell21)
            row2.Cells.Add(cell22)

            table.Rows.Add(row1)
            table.Rows.Add(row2)
            ' << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_1-vb
        End Sub

        Private Sub SetCellWidth(cell As TableCell, width As Double)
            ' >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_2-vb
            cell.PreferredWidth = New TableWidthUnit(TableWidthUnitType.Fixed, width)
            ' << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_2-vb
        End Sub

        Private Sub CreatePaddedCell()
            ' >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_3-vb
            Dim cell11 As TableCell = New TableCell() With {
                    .Padding = New Padding(20)
                }
            ' << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_3-vb
        End Sub

        ' >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_4-vb
        Private Sub AddContentToCell(cell As TableCell)
            Dim paragraph1 As Paragraph = New Paragraph()
            Dim paragraph2 As Paragraph = New Paragraph()
            Dim span1 As Span = New Span("Some text in the first paragraph")
            paragraph1.Inlines.Add(span1)

            cell.Blocks.Add(paragraph1)
            cell.Blocks.Add(paragraph2)
        End Sub
        ' << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_4-vb

        Private Sub AddParagraphs(section As Section)
            ' >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_5-vb
            Dim paragraph As Paragraph = New Paragraph()
            Dim span As Span = New Span("Text in the first paragraph")
            paragraph.Inlines.Add(span)
            Dim emptyParagraph As Paragraph = New Paragraph()

            section.Blocks.Add(paragraph)
            section.Blocks.Add(emptyParagraph)
            ' << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_5-vb
        End Sub

    End Class
End Namespace
