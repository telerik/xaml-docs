Imports Telerik.Windows.Controls
Imports System.Windows

Imports System
Imports System.Linq
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsTableWorkingWithTables
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateTableDocument()
            ' >> radrichtextbox-document-elements-table-working-with-tables-block_2-vb
            Dim document As RadDocument = New RadDocument()
            Dim section As Section = New Section()

            Dim table As Table = New Table()
            table.StyleName = RadDocumentDefaultStyles.DefaultTableGridStyleName

            Dim row1 As TableRow = New TableRow()

            Dim cell1 As TableCell = New TableCell()
            Dim p1 As Paragraph = New Paragraph()
            Dim s1 As Span = New Span()
            s1.Text = "Cell 1"
            p1.Inlines.Add(s1)
            cell1.Blocks.Add(p1)
            row1.Cells.Add(cell1)

            Dim cell2 As TableCell = New TableCell()
            Dim p2 As Paragraph = New Paragraph()
            Dim s2 As Span = New Span()
            s2.Text = "Cell 2"
            p2.Inlines.Add(s2)
            cell2.Blocks.Add(p2)
            row1.Cells.Add(cell2)
            table.Rows.Add(row1)

            Dim row2 As TableRow = New TableRow()

            Dim cell3 As TableCell = New TableCell()
            cell3.ColumnSpan = 2
            Dim p3 As Paragraph = New Paragraph()
            Dim s3 As Span = New Span()
            s3.Text = "Cell 3"
            p3.Inlines.Add(s3)
            cell3.Blocks.Add(p3)
            row2.Cells.Add(cell3)
            table.Rows.Add(row2)

            section.Blocks.Add(New Paragraph())
            section.Blocks.Add(table)
            section.Blocks.Add(New Paragraph())
            document.Sections.Add(section)

            radRichTextBox.Document = document
            ' << radrichtextbox-document-elements-table-working-with-tables-block_2-vb
        End Sub


        Private Sub InsertTableWithHeaders()
            ' >> radrichtextbox-document-elements-table-working-with-tables-block_4-vb
            Dim table As Table = New Table()
            table.StyleName = RadDocumentDefaultStyles.DefaultTableGridStyleName

            'add header
            Dim headerRow1 As TableRow = New TableRow()

            Dim cell = CreateCellWithText("Customer Contanct")
            cell.ColumnSpan = 3
            cell.RowSpan = 2
            headerRow1.Cells.Add(cell)

            cell = CreateCellWithText("Details")
            cell.ColumnSpan = 5
            headerRow1.Cells.Add(cell)

            Dim headerRow2 As TableRow = New TableRow()

            cell = CreateCellWithText("Address")
            cell.ColumnSpan = 3
            headerRow2.Cells.Add(cell)


            cell = CreateCellWithText("Contact")
            cell.ColumnSpan = 2
            headerRow2.Cells.Add(cell)

            Dim headerRow3 As TableRow = New TableRow()

            cell = CreateCellWithText("Comapny Name")
            headerRow3.Cells.Add(cell)

            cell = CreateCellWithText("Contanct Name")
            headerRow3.Cells.Add(cell)

            cell = CreateCellWithText("Contanct Title")
            headerRow3.Cells.Add(cell)

            cell = CreateCellWithText("Address")
            headerRow3.Cells.Add(cell)

            cell = CreateCellWithText("City")
            headerRow3.Cells.Add(cell)

            cell = CreateCellWithText("Country")
            headerRow3.Cells.Add(cell)

            cell = CreateCellWithText("Phone")
            headerRow3.Cells.Add(cell)

            cell = CreateCellWithText("Fax")
            headerRow3.Cells.Add(cell)

            table.Rows.Add(headerRow1)
            table.Rows.Add(headerRow2)
            table.Rows.Add(headerRow3)

            'add data rows
            For i = 0 To 2
                Dim row As TableRow = New TableRow()
                For j = 0 To 7
                    row.Cells.Add(New TableCell())

                Next
                table.Rows.Add(row)
            Next

            radRichTextBox.InsertTable(table)
            ' << radrichtextbox-document-elements-table-working-with-tables-block_4-vb
        End Sub


        Private Sub EnumerateTables()
            ' >> radrichtextbox-document-elements-table-working-with-tables-block_6-vb
            Dim tables = radRichTextBox.Document.EnumerateChildrenOfType(Of Table)()
            ' << radrichtextbox-document-elements-table-working-with-tables-block_6-vb
        End Sub


        Private Sub PrintTableContents()
            ' >> radrichtextbox-document-elements-table-working-with-tables-block_8-vb
            Dim table = radRichTextBox.Document.EnumerateChildrenOfType(Of Table)().FirstOrDefault()

            If table IsNot Nothing Then
                For Each row In table.Rows
                    For Each cell In row.Cells
                        Dim content = cell.EnumerateChildrenOfType(Of Span)().FirstOrDefault()
                        If content IsNot Nothing Then
                            Console.WriteLine(content.Text)
                        End If

                    Next
                Next
            End If
            ' << radrichtextbox-document-elements-table-working-with-tables-block_8-vb
        End Sub


        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Shared Function CreateCellWithText(text As String) As TableCell
            Dim cell = New TableCell()
            Dim paragraph = New Paragraph()
            paragraph.Inlines.Add(New Span(text))
            cell.Blocks.Add(paragraph)
            Return cell
        End Function

    End Class
End Namespace
