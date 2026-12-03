Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Spreadsheet.Worksheets
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class HowtoGetCellFromPoint
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspreadsheet-howto-get-cell-from-point-block_1-vb

        Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs)
            Dim worksheetEditor = radSpreadsheet.ActiveWorksheetEditor
            If worksheetEditor IsNot Nothing Then
                Dim presenter = TryCast(worksheetEditor.ActivePresenter, NormalWorksheetEditorPresenter)
                AddHandler presenter.PreviewMouseMove, AddressOf Presenter_PreviewMouseMove
            End If
        End Sub

        Private Sub Presenter_PreviewMouseMove(sender As Object, e As MouseEventArgs)
            Dim presenter = TryCast(sender, NormalWorksheetEditorPresenter)
            Dim position = e.GetPosition(presenter)

            Dim clickedCellIndex = presenter.GetCellIndexFromViewPoint(position)
            Dim clickValue = String.Format("Hovered!")
            radSpreadsheet.ActiveWorksheet.Cells(clickedCellIndex).SetValue(clickValue)
        End Sub

        ' << radspreadsheet-howto-get-cell-from-point-block_1-vb

    End Class
End Namespace
