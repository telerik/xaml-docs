Imports Telerik.Windows.Controls
Imports System.Windows

Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsTableApi
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureTable()
            ' >> radrichtextbox-document-elements-table-api-block_2-vb
            Dim table As Table = New Table()
            table.LayoutMode = TableLayoutMode.AutoFit
            table.CellPadding = New Telerik.Windows.Documents.Layout.Padding(5)
            table.CellSpacing = 10
            ' << radrichtextbox-document-elements-table-api-block_2-vb
        End Sub


        Private Sub AddTableRows()
            ' >> radrichtextbox-document-elements-table-api-block_4-vb
            Dim table As Table = New Table()

            Dim row = table.AddRow()
            Dim row2 = table.AddRowAtIndex(5)
            ' << radrichtextbox-document-elements-table-api-block_4-vb
        End Sub


        Private Sub ModifyTable(table As Table)
            ' >> radrichtextbox-document-elements-table-api-block_6-vb
            radRichTextBox.DeleteTable()
            radRichTextBox.InsertTable(table)
            ' << radrichtextbox-document-elements-table-api-block_6-vb

            ' >> radrichtextbox-document-elements-table-api-block_8-vb
            radRichTextBox.UnmergeTableCells()
            radRichTextBox.ChangeTableLayoutMode(table, TableLayoutMode.AutoFit)
            ' << radrichtextbox-document-elements-table-api-block_8-vb
        End Sub


        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

    End Class
End Namespace
