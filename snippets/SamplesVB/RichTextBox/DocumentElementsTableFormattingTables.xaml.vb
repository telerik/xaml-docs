Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsTableFormattingTables
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-document-elements-table-formatting-tables-block_1-vb

        Public Sub SetBorders()
            Dim table = New Table(10, 5)

            Dim blackBorder = New Border(2, BorderStyle.Single, Colors.Green)
            Dim grayBorder = New Border(3, BorderStyle.Single, Colors.Gray)
            Dim grayBorder1 = New Border(1, BorderStyle.Single, Colors.Gray)

            Dim rows = table.Rows.ToArray()

            For row = 0 To table.Rows.Count - 1
                Dim currentRow = rows(row)
                currentRow.Height = 50
                Dim cells = currentRow.Cells.ToArray()

                For col = 0 To currentRow.Cells.Count - 1
                    Dim currnetCell = cells(col)
                    currnetCell.TextAlignment = Telerik.Windows.Documents.Layout.RadTextAlignment.Center
                    currnetCell.VerticalAlignment = Telerik.Windows.Documents.Layout.RadVerticalAlignment.Center

                    If row = 0 Then
                        currnetCell.Borders = New TableCellBorders(blackBorder, grayBorder1, blackBorder, grayBorder)
                    Else
                        currnetCell.Borders = New TableCellBorders(blackBorder, grayBorder1, blackBorder, grayBorder1)
                    End If

                    If col Mod 2 = 0 Then
                        currnetCell.Background = Color.FromArgb(117, 220, 220, 220)
                    End If

                Next
            Next

            SetTableData(table)

            Dim editor = New RadDocumentEditor(radRichTextBox.Document)
            editor.InsertTable(table)
        End Sub

        ' << radrichtextbox-document-elements-table-formatting-tables-block_1-vb

        Private Sub ApplyTableStyle()
            ' >> radrichtextbox-document-elements-table-formatting-tables-block_4-vb

            Dim table = New Table(10, 5)
            table.StyleName = RadDocumentDefaultStyles.TableGridLightStyleName

            ' << radrichtextbox-document-elements-table-formatting-tables-block_4-vb
        End Sub


        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Shared Sub SetTableData(table As Table)
            Dim rowNumber = 1
            For Each row In table.Rows
                Dim columnNumber = 1
                For Each cell In row.Cells
                    Dim paragraph = New Paragraph()
                    paragraph.Inlines.Add(New Span($"Row {rowNumber}, column {columnNumber}"))
                    cell.Blocks.Add(paragraph)
                    columnNumber += 1
                Next
                rowNumber += 1
            Next
        End Sub

    End Class
End Namespace
