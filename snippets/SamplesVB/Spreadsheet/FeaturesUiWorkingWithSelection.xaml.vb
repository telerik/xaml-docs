Imports System
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Documents.Spreadsheet.Model

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesUiWorkingWithSelection
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet
        Private spreadsheet As RadSpreadsheet
        Private start As CellIndex
        Private [end] As CellIndex
        Private worksheet As Worksheet

        Private Sub Selection_SelectionChanged(sender As Object, e As EventArgs)
        End Sub

        Public Sub New()
            Me.InitializeComponent()

            ' >> radspreadsheet-features-ui-working-with-selection-block_17-vb
            ' << radspreadsheet-features-ui-working-with-selection-block_17-vb

            AddHandler radSpreadsheet.ActiveWorksheetEditor.Selection.SelectionChanged, AddressOf Selection_SelectionChanged
        End Sub



        Private Sub Block1Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_2-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection
            selection.ActiveCellMode = Telerik.Windows.Controls.Spreadsheet.Worksheets.ActiveCellMode.Edit
            ' << radspreadsheet-features-ui-working-with-selection-block_2-vb
        End Sub

        Private Sub Wrapper()
            ' >> radspreadsheet-features-ui-working-with-selection-block_3-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.spreadsheet.ActiveWorksheetEditor.Selection
            Dim selectedCells As Telerik.Documents.Spreadsheet.Model.CellRange = selection.ActiveRange.SelectedCellRange
            Dim startIndex As Telerik.Documents.Spreadsheet.Model.CellIndex = selectedCells.FromIndex
            Dim endIndex As Telerik.Documents.Spreadsheet.Model.CellIndex = selectedCells.ToIndex

            For column As Integer = startIndex.ColumnIndex To endIndex.ColumnIndex
                For row As Integer = startIndex.RowIndex To endIndex.RowIndex
                    Dim value As Object = Me.worksheet.Cells(row, column).GetValue().Value.RawValue
                    ' execute your logic here
                Next
            Next
            ' << radspreadsheet-features-ui-working-with-selection-block_3-vb
        End Sub

        Private Sub Block4Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_5-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection
            selection.[Select](New Telerik.Documents.Spreadsheet.Model.CellIndex(0, 0), False)
            ' << radspreadsheet-features-ui-working-with-selection-block_5-vb
        End Sub

        Private Sub Block6Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_7-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection
            selection.[Select](New Telerik.Documents.Spreadsheet.Model.CellRange(0, 0, 2, 2))
            ' << radspreadsheet-features-ui-working-with-selection-block_7-vb
        End Sub

        Private Sub Block8Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_9-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection
            selection.Select(6, 1, 2, 4)
            ' << radspreadsheet-features-ui-working-with-selection-block_9-vb
        End Sub

        Private Sub Block10Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_11-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection

            Dim image As Telerik.Documents.Spreadsheet.Model.Shapes.FloatingImage = TryCast(Me.radSpreadsheet.ActiveWorksheet.Images.First(), Telerik.Documents.Spreadsheet.Model.Shapes.FloatingImage)
            selection.[Select](image)
            ' << radspreadsheet-features-ui-working-with-selection-block_11-vb
        End Sub

        Private Sub Block12Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_13-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection

            Dim image2 As Telerik.Documents.Spreadsheet.Model.Shapes.FloatingImage = TryCast(Me.radSpreadsheet.ActiveWorksheet.Images.ElementAt(1), Telerik.Documents.Spreadsheet.Model.Shapes.FloatingImage)
            selection.[Select](image2, True)
            ' << radspreadsheet-features-ui-working-with-selection-block_13-vb
        End Sub

        Private Sub Block14Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_15-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection
            selection.SelectAll()

            Dim usedRange As Telerik.Documents.Spreadsheet.Model.CellRange = Me.radSpreadsheet.ActiveWorksheet.UsedCellRange
            selection.[Select](usedRange)
            ' << radspreadsheet-features-ui-working-with-selection-block_15-vb
        End Sub

        Private Sub Block18Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_19-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection
            selection.BeginUpdate()

            selection.[Select](New Telerik.Documents.Spreadsheet.Model.CellRange(4, 3, 8, 5))
            selection.[Select](New Telerik.Documents.Spreadsheet.Model.CellRange(5, 2, 3, 3), clearSelection:=False)
            selection.[Select](New Telerik.Documents.Spreadsheet.Model.CellIndex(2, 1), clearSelection:=False)

            selection.EndUpdate()
            ' << radspreadsheet-features-ui-working-with-selection-block_19-vb
        End Sub

        Private Sub Block20Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_21-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection
            selection.[Select](New Telerik.Documents.Spreadsheet.Model.CellRange(4, 3, 8, 5))

            Dim selectionState As Telerik.Documents.Spreadsheet.Model.SelectionState = selection.CreateSelectionState()

            selection.[Select](New Telerik.Documents.Spreadsheet.Model.CellRange(5, 2, 3, 3), clearSelection:=False)
            selection.[Select](New Telerik.Documents.Spreadsheet.Model.CellIndex(2, 1), clearSelection:=False)

            selection.RestoreSelectionState(selectionState)
            ' << radspreadsheet-features-ui-working-with-selection-block_21-vb
        End Sub

        Private Sub Block22Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_23-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection

            Dim fillSelection As Telerik.Windows.Controls.Spreadsheet.Worksheets.FillSelection = selection.FillSelection
            fillSelection.IsEnabled = False
            ' << radspreadsheet-features-ui-working-with-selection-block_23-vb
        End Sub

        Private Sub Block24Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_24-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection
            Dim currentRegion As Telerik.Documents.Spreadsheet.Model.CellRange = selection.CurrentRegion
            ' << radspreadsheet-features-ui-working-with-selection-block_24-vb
        End Sub

        Private Sub Block25Method()
            ' >> radspreadsheet-features-ui-working-with-selection-block_25-vb
            Dim selection As Telerik.Windows.Controls.Spreadsheet.Worksheets.Selection = Me.radSpreadsheet.ActiveWorksheetEditor.Selection
            Dim activePosition As Telerik.Windows.Controls.Spreadsheet.Worksheets.CellPosition = selection.ActiveRange.ActivePosition

            Dim result As Boolean = activePosition.SelectCurrentRegion()
            'or
            selection.[Select](selection.CurrentRegion)
            ' << radspreadsheet-features-ui-working-with-selection-block_25-vb
        End Sub
    End Class
End Namespace
