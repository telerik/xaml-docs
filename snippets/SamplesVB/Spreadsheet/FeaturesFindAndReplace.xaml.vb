Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Documents.Spreadsheet.Model

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesFindAndReplace
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspreadsheet-features-find-and-replace-block_2-vb
        Private Sub OnReplaceButtonClicked(sender As Object, e As RoutedEventArgs)
            Dim activeWorksheet As Worksheet = Me.spreadsheet.ActiveWorksheet

            Dim options As ReplaceOptions = New ReplaceOptions() With {
    .StartCell = New WorksheetCellIndex(activeWorksheet, 0, 0),
    .FindBy = FindBy.Rows,
    .FindWhat = Me.replaceWhatWatermarkTextBox.Text.ToString(),
    .ReplaceWith = Me.replaceWithWatermarkTextBox.Text.ToString(),
    .FindWithin = FindWithin.Sheet
}

            If activeWorksheet.ReplaceAll(options) > 0 Then
                RadWindow.Alert("Replace was successful!")
            End If
        End Sub
        ' << radspreadsheet-features-find-and-replace-block_2-vb

    End Class
End Namespace
